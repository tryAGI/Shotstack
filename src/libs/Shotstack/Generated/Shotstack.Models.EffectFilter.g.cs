
#nullable enable

namespace Shotstack
{
    /// <summary>
    /// **Beta: this may still change.** Gives the clip a ready-made look. It has no properties other than `type` and cannot be animated. For a lighter version of a look, use it on a clip with an `adjustment` asset and lower the `opacity` of that clip.
    /// </summary>
    public sealed partial class EffectFilter
    {
        /// <summary>
        /// The look to apply. &lt;ul&gt;<br/>
        ///   &lt;li&gt;`dusk` - muted color with plum shadows&lt;/li&gt;<br/>
        ///   &lt;li&gt;`faded` - washed-out color with deep blacks&lt;/li&gt;<br/>
        ///   &lt;li&gt;`mono` - neutral black and white&lt;/li&gt;<br/>
        ///   &lt;li&gt;`noir` - black and white with strong contrast&lt;/li&gt;<br/>
        ///   &lt;li&gt;`sepia` - warm, brown-toned black and white&lt;/li&gt;<br/>
        ///   &lt;li&gt;`silver` - soft black and white with gray in place of black&lt;/li&gt;<br/>
        /// &lt;/ul&gt;
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Shotstack.JsonConverters.EffectFilterTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Shotstack.EffectFilterType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EffectFilter" /> class.
        /// </summary>
        /// <param name="type">
        /// The look to apply. &lt;ul&gt;<br/>
        ///   &lt;li&gt;`dusk` - muted color with plum shadows&lt;/li&gt;<br/>
        ///   &lt;li&gt;`faded` - washed-out color with deep blacks&lt;/li&gt;<br/>
        ///   &lt;li&gt;`mono` - neutral black and white&lt;/li&gt;<br/>
        ///   &lt;li&gt;`noir` - black and white with strong contrast&lt;/li&gt;<br/>
        ///   &lt;li&gt;`sepia` - warm, brown-toned black and white&lt;/li&gt;<br/>
        ///   &lt;li&gt;`silver` - soft black and white with gray in place of black&lt;/li&gt;<br/>
        /// &lt;/ul&gt;
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EffectFilter(
            global::Shotstack.EffectFilterType type)
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EffectFilter" /> class.
        /// </summary>
        public EffectFilter()
        {
        }

    }
}