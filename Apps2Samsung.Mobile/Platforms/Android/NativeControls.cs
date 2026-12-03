using Microsoft.Maui.Handlers;

namespace Apps2Samsung.Mobile;

/// <summary>
/// Lets the Material 3 theme draw the native controls on Android instead of the app's own styling.
/// The app's look for text fields, pickers, switches, sliders and progress bars is set both in
/// Styles.xaml (implicit styles, removed in <see cref="RemoveImplicitStyles"/>) and inline in the
/// pages (OnColor, ProgressColor, BackgroundColor="Transparent" ...); the handler mappings below
/// ignore those colours, so a control looks like it does in any other Material 3 app. iOS keeps
/// the styles.
/// </summary>
internal static class NativeControls
{
    // Implicit styles in Styles.xaml whose only job is to restyle a native control.
    private static readonly Type[] NativeTypes =
    {
        typeof(ActivityIndicator), typeof(CheckBox), typeof(DatePicker), typeof(Editor), typeof(Entry),
        typeof(Picker), typeof(ProgressBar), typeof(RadioButton), typeof(RefreshView), typeof(SearchBar),
        typeof(SearchHandler), typeof(Slider), typeof(Switch), typeof(TimePicker),
    };

    public static void RemoveImplicitStyles(ResourceDictionary resources)
    {
        foreach (var dictionary in resources.MergedDictionaries.Prepend(resources))
            foreach (var type in NativeTypes)
                dictionary.Remove(type.FullName!);
    }

    public static void UseThemeColors()
    {
        static void Ignore<THandler, TView>(IPropertyMapper<TView, THandler> mapper, params string[] keys)
            where THandler : IElementHandler where TView : IElement
        {
            foreach (var key in keys)
                mapper.ModifyMapping(key, (_, _, _) => { });
        }

        Ignore(SwitchHandler.Mapper, nameof(ISwitch.TrackColor), nameof(ISwitch.ThumbColor));
        Ignore(CheckBoxHandler.Mapper, nameof(ICheckBox.Foreground));
        Ignore(SliderHandler.Mapper, nameof(ISlider.MinimumTrackColor), nameof(ISlider.MaximumTrackColor), nameof(ISlider.ThumbColor));
        Ignore(ProgressBarHandler.Mapper, nameof(IProgress.ProgressColor), nameof(IView.Background));
        Ignore(ActivityIndicatorHandler.Mapper, nameof(IActivityIndicator.Color));

        // Text fields and pickers: keep the native Material 3 field background (outline / fill).
        Ignore(EntryHandler.Mapper, nameof(IView.Background));
        Ignore(EditorHandler.Mapper, nameof(IView.Background));
        Ignore(PickerHandler.Mapper, nameof(IView.Background));
        Ignore(DatePickerHandler.Mapper, nameof(IView.Background));
        Ignore(TimePickerHandler.Mapper, nameof(IView.Background));
        Ignore(SearchBarHandler.Mapper, nameof(IView.Background));

        // Material 3 lists don't draw a hairline between rows or an iOS disclosure chevron (">") on a
        // row that opens a page. Both are drawn the same way everywhere: a 1-high BoxView, and a Path
        // with the chevron's data, so hide those two shapes wherever they are.
        ShapeViewHandler.Mapper.AppendToMapping("NativeLists", (_, view) =>
        {
            if (view is BoxView { HeightRequest: 1 } divider)
                divider.IsVisible = false;
            else if (view is Microsoft.Maui.Controls.Shapes.Path { Data: Microsoft.Maui.Controls.Shapes.PathGeometry geometry } path
                     && IsChevron(geometry))
                path.IsVisible = false;
        });

        // The pages put each field in a rounded, filled Border of their own; with the native field
        // drawing its outline that's a box in a box, so a Border that only wraps a field goes plain.
        BorderHandler.Mapper.AppendToMapping("NativeField", (_, view) =>
        {
            if (view is Border { Content: InputView or Picker or DatePicker or TimePicker } border)
            {
                border.Stroke = null;
                border.StrokeThickness = 0;
                border.StrokeShape = new Microsoft.Maui.Controls.Shapes.Rectangle(); // no rounded clip on the field's outline
                border.Background = null;
                border.BackgroundColor = null;
                border.Padding = new Thickness(0);
            }
        });
    }

    // "M1,1 L7,6.5 L1,12", the row chevron every list uses.
    private static bool IsChevron(Microsoft.Maui.Controls.Shapes.PathGeometry geometry)
    {
        if (geometry.Figures.Count != 1)
            return false;
        var figure = geometry.Figures[0];
        var points = new List<Point> { figure.StartPoint };
        foreach (var segment in figure.Segments)
        {
            if (segment is Microsoft.Maui.Controls.Shapes.LineSegment line)
                points.Add(line.Point);
            else if (segment is Microsoft.Maui.Controls.Shapes.PolyLineSegment poly)
                points.AddRange(poly.Points);
            else
                return false;
        }
        return points.Count == 3 && points[0] == new Point(1, 1) && points[1] == new Point(7, 6.5) && points[2] == new Point(1, 12);
    }
}
