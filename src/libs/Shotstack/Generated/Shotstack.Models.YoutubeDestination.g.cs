
#nullable enable

namespace Shotstack
{
    /// <summary>
    /// Send videos to YouTube. YouTube is in beta and is enabled on request. Connect your YouTube channel in the [dashboard](https://app.shotstack.io/integrations), not in the request.
    /// </summary>
    public sealed partial class YoutubeDestination
    {
        /// <summary>
        /// The destination to send video to - set to `youtube` for YouTube.<br/>
        /// Default Value: youtube<br/>
        /// Example: youtube
        /// </summary>
        /// <default>"youtube"</default>
        /// <example>youtube</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("provider")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Provider { get; set; } = "youtube";

        /// <summary>
        /// Pass additional options to control how YouTube publishes video, including title, description, tags and privacy settings.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("options")]
        public global::Shotstack.YoutubeDestinationOptions? Options { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="YoutubeDestination" /> class.
        /// </summary>
        /// <param name="provider">
        /// The destination to send video to - set to `youtube` for YouTube.<br/>
        /// Default Value: youtube<br/>
        /// Example: youtube
        /// </param>
        /// <param name="options">
        /// Pass additional options to control how YouTube publishes video, including title, description, tags and privacy settings.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public YoutubeDestination(
            string provider,
            global::Shotstack.YoutubeDestinationOptions? options)
        {
            this.Provider = provider ?? throw new global::System.ArgumentNullException(nameof(provider));
            this.Options = options;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="YoutubeDestination" /> class.
        /// </summary>
        public YoutubeDestination()
        {
        }

    }
}