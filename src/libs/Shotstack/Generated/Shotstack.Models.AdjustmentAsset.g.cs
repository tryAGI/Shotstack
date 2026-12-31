
#nullable enable

namespace Shotstack
{
    /// <summary>
    /// **Beta: this may still change.** The AdjustmentAsset is an empty layer with no media of its own, like an adjustment layer in a video editor. Its picture is everything on the tracks below it, so one filter on the Clip changes the whole scene. The `filters`, `opacity`, `scale`, `offset`, `transform` and `transition` of the Clip work as they do for any other asset. Tracks above it are not affected.
    /// </summary>
    public sealed partial class AdjustmentAsset
    {
        /// <summary>
        /// The type of asset - set to `adjustment` for adjustment layers.<br/>
        /// Default Value: adjustment<br/>
        /// Example: adjustment
        /// </summary>
        /// <default>global::Shotstack.AdjustmentAssetType.Adjustment</default>
        /// <example>adjustment</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Shotstack.JsonConverters.AdjustmentAssetTypeJsonConverter))]
        public global::Shotstack.AdjustmentAssetType Type { get; set; } = global::Shotstack.AdjustmentAssetType.Adjustment;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AdjustmentAsset" /> class.
        /// </summary>
        /// <param name="type">
        /// The type of asset - set to `adjustment` for adjustment layers.<br/>
        /// Default Value: adjustment<br/>
        /// Example: adjustment
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AdjustmentAsset(
            global::Shotstack.AdjustmentAssetType type = global::Shotstack.AdjustmentAssetType.Adjustment)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AdjustmentAsset" /> class.
        /// </summary>
        public AdjustmentAsset()
        {
        }

    }
}