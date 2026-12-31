
#nullable enable

namespace Shotstack
{
    /// <summary>
    ///
    /// </summary>
    public enum FilterDiscriminatorType
    {
        /// <summary>
        ///
        /// </summary>
        Blur,
        /// <summary>
        ///
        /// </summary>
        Brightness,
        /// <summary>
        ///
        /// </summary>
        Contrast,
        /// <summary>
        ///
        /// </summary>
        Dusk,
        /// <summary>
        ///
        /// </summary>
        Faded,
        /// <summary>
        ///
        /// </summary>
        Grade,
        /// <summary>
        ///
        /// </summary>
        Hue,
        /// <summary>
        ///
        /// </summary>
        Mono,
        /// <summary>
        ///
        /// </summary>
        Negative,
        /// <summary>
        ///
        /// </summary>
        Noir,
        /// <summary>
        ///
        /// </summary>
        Pixelate,
        /// <summary>
        ///
        /// </summary>
        RgbSplit,
        /// <summary>
        ///
        /// </summary>
        Saturation,
        /// <summary>
        ///
        /// </summary>
        Sepia,
        /// <summary>
        ///
        /// </summary>
        Sharpen,
        /// <summary>
        ///
        /// </summary>
        Silver,
        /// <summary>
        ///
        /// </summary>
        Vignette,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class FilterDiscriminatorTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this FilterDiscriminatorType value)
        {
            return value switch
            {
                FilterDiscriminatorType.Blur => "blur",
                FilterDiscriminatorType.Brightness => "brightness",
                FilterDiscriminatorType.Contrast => "contrast",
                FilterDiscriminatorType.Dusk => "dusk",
                FilterDiscriminatorType.Faded => "faded",
                FilterDiscriminatorType.Grade => "grade",
                FilterDiscriminatorType.Hue => "hue",
                FilterDiscriminatorType.Mono => "mono",
                FilterDiscriminatorType.Negative => "negative",
                FilterDiscriminatorType.Noir => "noir",
                FilterDiscriminatorType.Pixelate => "pixelate",
                FilterDiscriminatorType.RgbSplit => "rgbSplit",
                FilterDiscriminatorType.Saturation => "saturation",
                FilterDiscriminatorType.Sepia => "sepia",
                FilterDiscriminatorType.Sharpen => "sharpen",
                FilterDiscriminatorType.Silver => "silver",
                FilterDiscriminatorType.Vignette => "vignette",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static FilterDiscriminatorType? ToEnum(string value)
        {
            return value switch
            {
                "blur" => FilterDiscriminatorType.Blur,
                "brightness" => FilterDiscriminatorType.Brightness,
                "contrast" => FilterDiscriminatorType.Contrast,
                "dusk" => FilterDiscriminatorType.Dusk,
                "faded" => FilterDiscriminatorType.Faded,
                "grade" => FilterDiscriminatorType.Grade,
                "hue" => FilterDiscriminatorType.Hue,
                "mono" => FilterDiscriminatorType.Mono,
                "negative" => FilterDiscriminatorType.Negative,
                "noir" => FilterDiscriminatorType.Noir,
                "pixelate" => FilterDiscriminatorType.Pixelate,
                "rgbSplit" => FilterDiscriminatorType.RgbSplit,
                "saturation" => FilterDiscriminatorType.Saturation,
                "sepia" => FilterDiscriminatorType.Sepia,
                "sharpen" => FilterDiscriminatorType.Sharpen,
                "silver" => FilterDiscriminatorType.Silver,
                "vignette" => FilterDiscriminatorType.Vignette,
                _ => null,
            };
        }
    }
}