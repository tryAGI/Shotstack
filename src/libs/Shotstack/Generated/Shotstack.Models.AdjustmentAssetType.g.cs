
#nullable enable

namespace Shotstack
{
    /// <summary>
    /// The type of asset - set to `adjustment` for adjustment layers.<br/>
    /// Default Value: adjustment<br/>
    /// Example: adjustment
    /// </summary>
    public enum AdjustmentAssetType
    {
        /// <summary>
        ///
        /// </summary>
        Adjustment,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class AdjustmentAssetTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this AdjustmentAssetType value)
        {
            return value switch
            {
                AdjustmentAssetType.Adjustment => "adjustment",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static AdjustmentAssetType? ToEnum(string value)
        {
            return value switch
            {
                "adjustment" => AdjustmentAssetType.Adjustment,
                _ => null,
            };
        }
    }
}