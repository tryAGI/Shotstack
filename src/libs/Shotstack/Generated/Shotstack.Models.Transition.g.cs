
#nullable enable

namespace Shotstack
{
    /// <summary>
    /// In and out transitions for a clip - i.e. fade in and fade out
    /// </summary>
    public sealed partial class Transition
    {
        /// <summary>
        /// The transition in. Available transitions are:<br/>
        ///   &lt;ul&gt;<br/>
        ///     &lt;li&gt;`fade` - fade in&lt;/li&gt;<br/>
        ///     &lt;li&gt;`reveal` - reveal from left to right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`wipeLeft` - fade across screen to the left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`wipeRight` - fade across screen to the right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideLeft` - move slightly left and fade in&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideRight` - move slightly right and fade in&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideUp` - move slightly up and fade in&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideDown` - move slightly down and fade in&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselLeft` - slide in from right to left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselRight` - slide in from left to right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselUp` - slide in from bottom to top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselDown` - slide in from top to bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleTopRight` - rotate in from top right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleRightTop` - rotate in from right top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleRightBottom` - rotate in from right bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleBottomRight` - rotate in from bottom right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleBottomLeft` - rotate in from bottom left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleLeftBottom` - rotate in from left bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleLeftTop` - rotate in from left top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleTopLeft` - rotate in from top left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`zoom` - fast zoom in&lt;/li&gt;<br/>
        ///   &lt;/ul&gt;<br/>
        /// The transition speed can also be controlled by appending `Fast` or `Slow` to any transition except `zoom`, e.g. `fadeFast` or `carouselLeftSlow`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("in")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Shotstack.JsonConverters.TransitionInJsonConverter))]
        public global::Shotstack.TransitionIn? In { get; set; }

        /// <summary>
        /// The transition out. Available transitions are:<br/>
        ///   &lt;ul&gt;<br/>
        ///     &lt;li&gt;`fade` - fade out&lt;/li&gt;<br/>
        ///     &lt;li&gt;`reveal` - reveal from right to left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`wipeLeft` - fade across screen to the left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`wipeRight` - fade across screen to the right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideLeft` - move slightly left and fade out&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideRight` - move slightly right and fade out&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideUp` - move slightly up and fade out&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideDown` - move slightly down and fade out&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselLeft` - slide out from right to left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselRight` - slide out from left to right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselUp` - slide out from bottom to top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselDown` - slide out from top  to bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleTopRight` - rotate out from top right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleRightTop` - rotate out from right top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleRightBottom` - rotate out from right bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleBottomRight` - rotate out from bottom right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleBottomLeft` - rotate out from bottom left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleLeftBottom` - rotate out from left bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleLeftTop` - rotate out from left top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleTopLeft` - rotate out from top left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`zoom` - fast zoom out&lt;/li&gt;<br/>
        ///   &lt;/ul&gt;<br/>
        /// The transition speed can also be controlled by appending `Fast` or `Slow` to any transition except `zoom`, e.g. `fadeFast` or `carouselLeftSlow`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("out")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Shotstack.JsonConverters.TransitionOutJsonConverter))]
        public global::Shotstack.TransitionOut? Out { get; set; }

        /// <summary>
        /// **Beta: this may still change.** How long the transition in takes, in seconds. Replaces the speed set by the transition name, and is limited to the length of the Clip.<br/>
        /// Example: 0.5F
        /// </summary>
        /// <example>0.5F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("inLength")]
        public double? InLength { get; set; }

        /// <summary>
        /// **Beta: this may still change.** How long the transition out takes, in seconds. Replaces the speed set by the transition name, and is limited to the length of the Clip.<br/>
        /// Example: 0.5F
        /// </summary>
        /// <example>0.5F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("outLength")]
        public double? OutLength { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Transition" /> class.
        /// </summary>
        /// <param name="in">
        /// The transition in. Available transitions are:<br/>
        ///   &lt;ul&gt;<br/>
        ///     &lt;li&gt;`fade` - fade in&lt;/li&gt;<br/>
        ///     &lt;li&gt;`reveal` - reveal from left to right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`wipeLeft` - fade across screen to the left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`wipeRight` - fade across screen to the right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideLeft` - move slightly left and fade in&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideRight` - move slightly right and fade in&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideUp` - move slightly up and fade in&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideDown` - move slightly down and fade in&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselLeft` - slide in from right to left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselRight` - slide in from left to right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselUp` - slide in from bottom to top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselDown` - slide in from top to bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleTopRight` - rotate in from top right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleRightTop` - rotate in from right top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleRightBottom` - rotate in from right bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleBottomRight` - rotate in from bottom right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleBottomLeft` - rotate in from bottom left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleLeftBottom` - rotate in from left bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleLeftTop` - rotate in from left top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleTopLeft` - rotate in from top left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`zoom` - fast zoom in&lt;/li&gt;<br/>
        ///   &lt;/ul&gt;<br/>
        /// The transition speed can also be controlled by appending `Fast` or `Slow` to any transition except `zoom`, e.g. `fadeFast` or `carouselLeftSlow`.
        /// </param>
        /// <param name="out">
        /// The transition out. Available transitions are:<br/>
        ///   &lt;ul&gt;<br/>
        ///     &lt;li&gt;`fade` - fade out&lt;/li&gt;<br/>
        ///     &lt;li&gt;`reveal` - reveal from right to left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`wipeLeft` - fade across screen to the left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`wipeRight` - fade across screen to the right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideLeft` - move slightly left and fade out&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideRight` - move slightly right and fade out&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideUp` - move slightly up and fade out&lt;/li&gt;<br/>
        ///     &lt;li&gt;`slideDown` - move slightly down and fade out&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselLeft` - slide out from right to left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselRight` - slide out from left to right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselUp` - slide out from bottom to top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`carouselDown` - slide out from top  to bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleTopRight` - rotate out from top right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleRightTop` - rotate out from right top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleRightBottom` - rotate out from right bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleBottomRight` - rotate out from bottom right&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleBottomLeft` - rotate out from bottom left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleLeftBottom` - rotate out from left bottom&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleLeftTop` - rotate out from left top&lt;/li&gt;<br/>
        ///     &lt;li&gt;`shuffleTopLeft` - rotate out from top left&lt;/li&gt;<br/>
        ///     &lt;li&gt;`zoom` - fast zoom out&lt;/li&gt;<br/>
        ///   &lt;/ul&gt;<br/>
        /// The transition speed can also be controlled by appending `Fast` or `Slow` to any transition except `zoom`, e.g. `fadeFast` or `carouselLeftSlow`.
        /// </param>
        /// <param name="inLength">
        /// **Beta: this may still change.** How long the transition in takes, in seconds. Replaces the speed set by the transition name, and is limited to the length of the Clip.<br/>
        /// Example: 0.5F
        /// </param>
        /// <param name="outLength">
        /// **Beta: this may still change.** How long the transition out takes, in seconds. Replaces the speed set by the transition name, and is limited to the length of the Clip.<br/>
        /// Example: 0.5F
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Transition(
            global::Shotstack.TransitionIn? @in,
            global::Shotstack.TransitionOut? @out,
            double? inLength,
            double? outLength)
        {
            this.In = @in;
            this.Out = @out;
            this.InLength = inLength;
            this.OutLength = outLength;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Transition" /> class.
        /// </summary>
        public Transition()
        {
        }

    }
}