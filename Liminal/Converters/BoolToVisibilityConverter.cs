using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Liminal.Converters;

public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var invert = parameter is string s && s == "Invert";
        var visible = value is bool b && b;
        if (invert) visible = !visible;
        return visible ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class NullToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var invert = parameter is string s && s == "Invert";
        var hasValue = value != null && (value is not string str || !string.IsNullOrEmpty(str));
        if (invert) hasValue = !hasValue;
        return hasValue ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class MoodToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var mood = value as string ?? "Okay";
        return mood switch
        {
            "Heavy" => Application.Current.FindResource("MoodHeavyBrush"),
            "Low" => Application.Current.FindResource("MoodLowBrush"),
            "Okay" => Application.Current.FindResource("MoodOkayBrush"),
            "Good" => Application.Current.FindResource("MoodGoodBrush"),
            "Great" => Application.Current.FindResource("MoodGreatBrush"),
            _ => Application.Current.FindResource("MoodOkayBrush")
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class StringMatchConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.ToString() == parameter?.ToString();
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class EntryCountToMilestoneConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not int index) return "";
        return index switch
        {
            0 => "\U0001F331",   // First entry
            4 => "\u2728",       // 5 entries
            9 => "\U0001F31F",   // 10 entries
            _ => ""
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class IdMatchConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length == 2 && values[0] is string id1 && values[1] is string id2)
            return id1 == id2;
        return false;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

public class MoodToSolidColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var mood = value as string ?? "Okay";
        return mood switch
        {
            "Heavy" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#9E9EC4")),
            "Low" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C4A87A")),
            "Okay" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A0A090")),
            "Good" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#7AAE8A")),
            "Great" => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#C4907A")),
            _ => new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A0A090"))
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
