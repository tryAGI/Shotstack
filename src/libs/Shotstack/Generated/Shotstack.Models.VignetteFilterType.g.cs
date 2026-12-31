
#nullable enable

namespace Shotstack
{
    /// <summary>
    /// The filter type - set to `vignette`.
    /// </summary>
    public enum VignetteFilterType
    {
        /// <summary>
        ///
        /// </summary>
        Vignette,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class VignetteFilterTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this VignetteFilterType value)
        {
            return value switch
            {
                VignetteFilterType.Vignette => "vignette",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static VignetteFilterType? ToEnum(string value)
        {
            return value switch
            {
                "vignette" => VignetteFilterType.Vignette,
                _ => null,
            };
        }
    }
}