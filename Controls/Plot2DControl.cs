
using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using GeoLike.ViewModels;

namespace GeoLike.Controls
{
    public class Plot2DControl : Control
    {
        // 1️⃣ Поля состояния (пан / зум)
        double _scale = 40;
        Vector _offset = Vector.Zero;
        Point? _last;
        Point2DViewModel? _dragPoint;
        bool _dragScene;       

       ToolTip? _toolTip;

        public bool ShowCoordinates { get; set; } = true;
        // 2️⃣ StyledProperty Scene
        public Scene2DViewModel? Scene
        {
            get => GetValue(SceneProperty);
            set => SetValue(SceneProperty, value);
        }
        public static readonly StyledProperty<IBrush> BackgroundProperty =
            AvaloniaProperty.Register<Plot2DControl, IBrush>(nameof(Background));

        public IBrush Background
        {
            get => GetValue(BackgroundProperty);
            set => SetValue(BackgroundProperty, value);
        }

        public static readonly StyledProperty<Scene2DViewModel?> SceneProperty =
            AvaloniaProperty.Register<Plot2DControl, Scene2DViewModel?>(nameof(Scene));

        // 3️⃣ Конструктор
        public Plot2DControl()
        {
            Focusable = true;
            _toolTip = new ToolTip();
          

            ToolTip.SetTip(this, _toolTip);
            PointerEntered += (_, __) => { if (ShowCoordinates) ToolTip.SetIsOpen(this, true); };
            PointerExited  += (_, __) => { if (ShowCoordinates) ToolTip.SetIsOpen(this, false); };

            this.PropertyChanged += (sender, e) =>
            {
                if (e.Property == SceneProperty)
                    OnSceneChanged((Scene2DViewModel?)e.NewValue);
            };



            PointerPressed += OnPointerPressed;
            PointerReleased += OnPointerReleased;
            PointerMoved += OnPointerMoved;
            PointerWheelChanged += OnPointerWheelChanged;
        }
        void OnSceneChanged(Scene2DViewModel? scene)
        {
            if (scene == null)
                return;

          // Подписка на точки
          scene.Points.CollectionChanged += (_, __) => InvalidateVisual();
          foreach (var pt in scene.Points)
                pt.PropertyChanged += (_, __) => InvalidateVisual();


            scene.Functions.CollectionChanged += (_, e) =>
            {
                if (e.NewItems != null)
                    foreach (Function2DViewModel f in e.NewItems)
                    {
                        f.PropertyChanged += (_, __) => InvalidateVisual();

                        f.Parameters.CollectionChanged += (_, pe) =>
                        {
                            if (pe.NewItems != null)
                                foreach (ParameterViewModel p in pe.NewItems)
                                    p.PropertyChanged += (_, __) => InvalidateVisual();

                            InvalidateVisual();
                        };

                        foreach (var p in f.Parameters)
                            p.PropertyChanged += (_, __) => InvalidateVisual();
                    }

                InvalidateVisual();
            };
        }
        
        
        
        Point2DViewModel? HitTestPoint(Point screen, double radius = 6)
        {
            if (Scene == null) return null;

            foreach (var p in Scene.Points)
            {
                var sp = WorldToScreen(new Point(p.X, p.Y));
                var dx = sp.X - screen.X;
                var dy = sp.Y - screen.Y;

                if (Math.Sqrt(dx * dx + dy * dy) <= radius)
                    return p;
            }
            return null;
        }



        // 4️⃣ ОБРАБОТЧИКИ МЫШИ
        void OnPointerPressed(object? sender, PointerPressedEventArgs e)
        {
            Focus();

            var pos = e.GetPosition(this);
            var point = e.GetCurrentPoint(this);

            _dragPoint = HitTestPoint(pos);

            // ПКМ → удалить точку
            if (point.Properties.IsRightButtonPressed)
            {
                if (_dragPoint != null)
                {
                    Scene?.Points.Remove(_dragPoint);
                    _dragPoint = null;
                    InvalidateVisual();
                }
                return;
            }

            // Ctrl + ЛКМ → добавить точку
            if (point.Properties.IsLeftButtonPressed &&
                e.KeyModifiers.HasFlag(KeyModifiers.Control))
            {
                var world = ScreenToWorld(pos);
                Scene?.Points.Add(new Point2DViewModel(){ X = world.X, Y = world.Y });
                InvalidateVisual();
                return;
            }

            // ЛКМ по точке → drag точки
            if (point.Properties.IsLeftButtonPressed && _dragPoint != null)
            {
                _dragScene = false;
                return;
            }

            // ЛКМ по пустому → pan сцены
            if (point.Properties.IsLeftButtonPressed)
            {
                _dragScene = true;
                _last = pos;
            }
        }



                void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
                {
                    _dragPoint = null;
                    _dragScene = false;
                    _last = null;
                }


               void OnPointerMoved(object? sender, PointerEventArgs e)
                {
                    var pos = e.GetPosition(this);

                    var world = ScreenToWorld(pos);
                    if (ShowCoordinates)
                    {
                        _toolTip!.Content = $"X = {world.X:F2}\nY = {world.Y:F2}";
                    }

              
                   
                    InvalidateVisual();
                    // drag точки
                    if (_dragPoint != null)
                    {
                       
                        _dragPoint.X = world.X;
                        _dragPoint.Y = world.Y;
                        InvalidateVisual();
                        return;
                    }

                    // pan сцены
                    if (_dragScene && _last.HasValue)
                    {
                        _offset += pos - _last.Value;
                        _last = pos;
                        InvalidateVisual();
                    }

                    if (Scene?.SelectedFunction != null)
                    {
                        var y = Scene.SelectedFunction.Evaluate(world.X);
                        _toolTip!.Content =
                            $"X = {world.X:F2}\nY = {world.Y:F2}\nF(X) = {y:F2}";
                    }
                                    }


        void OnPointerWheelChanged(object? sender, PointerWheelEventArgs e)
        {
            var mouse = e.GetPosition(this);
            var before = ScreenToWorld(mouse);

            _scale *= e.Delta.Y > 0 ? 1.1 : 0.9;

            var after = ScreenToWorld(mouse);
            _offset += (after - before) * _scale;

            InvalidateVisual();
        }

        // 5️⃣ КООРДИНАТНЫЕ ПРЕОБРАЗОВАНИЯ  ⬅⬅⬅ ВОТ ОНИ
        Point WorldToScreen(Point p)
        {
            var center = Bounds.Center;
            return new Point(
                center.X + _offset.X + p.X * _scale,
                center.Y + _offset.Y - p.Y * _scale
            );
        }

        Point ScreenToWorld(Point p)
        {
            var center = Bounds.Center;
            return new Point(
                (p.X - center.X - _offset.X) / _scale,
                -(p.Y - center.Y - _offset.Y) / _scale
            );
        }

        // 6️⃣ Render
        public override void Render(DrawingContext context)
        {
            base.Render(context);
            if (Scene == null) return;
            using (context.PushClip(Bounds))
            {
                context.FillRectangle(Brushes.White, Bounds);
                DrawAxes(context);
                DrawFunctions(context);
                foreach (var pt in Scene.Points)
                    {
                        var screen = WorldToScreen(new Point(pt.X, pt.Y));
                        context.DrawEllipse(Brushes.Red, null, screen, 6, 6);
                    }
            }
          
        }

      
        private void DrawFunctions(DrawingContext ctx)
        {

            
            if (Scene == null) return;

            

            foreach (var f in Scene.Functions)
            {
                if (!f.IsVisible)
                    continue;

                var pen = new Pen(f.ColorPen, 2);
                Point? prev = null;

                for (double x = f.XMin; x <= f.XMax; x += f.Step)
                {
                    var y = f.Evaluate(x);
                    if (double.IsNaN(y) || double.IsInfinity(y))
                    {
                        prev = null;
                        continue;
                    }

                    var p = WorldToScreen(new Point(x, y));
                    if (prev != null)
                        ctx.DrawLine(pen, prev.Value, p);

                    prev = p;
                }
            }
        }

        // 7️⃣ Оси и сетка
        void DrawAxes(DrawingContext ctx)
        {
            var penAxis = new Pen(Brushes.Black, 2);
            var penGrid = new Pen(Brushes.LightGray, 1);

            for (int i = -100; i <= 100; i++)
            {
                ctx.DrawLine(penGrid,
                    WorldToScreen(new Point(i, -100)),
                    WorldToScreen(new Point(i, 100)));

                ctx.DrawLine(penGrid,
                    WorldToScreen(new Point(-100, i)),
                    WorldToScreen(new Point(100, i)));
            }

            ctx.DrawLine(penAxis,
                WorldToScreen(new Point(0, -100)),
                WorldToScreen(new Point(0, 100)));

            ctx.DrawLine(penAxis,
                WorldToScreen(new Point(-100, 0)),
                WorldToScreen(new Point(100, 0)));
        }
    }
}
