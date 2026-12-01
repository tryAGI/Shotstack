
#nullable enable

namespace Shotstack
{
    /// <summary>
    /// Pass additional options to control how YouTube publishes video, including title, description, tags and privacy settings.
    /// </summary>
    public sealed partial class YoutubeDestinationOptions
    {
        /// <summary>
        /// A title for the video that will be displayed on YouTube. Defaults to the rendered file's name without its extension.<br/>
        /// Example: My product launch video
        /// </summary>
        /// <example>My product launch video</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        /// A description of the video that will be displayed on YouTube. YouTube limits the description to 5000 bytes, which is fewer than 5000 characters if the text includes multi-byte characters such as emoji.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// A list of tags for the video.<br/>
        /// Example: [product, launch]
        /// </summary>
        /// <example>[product, launch]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.IList<string>? Tags { get; set; }

        /// <summary>
        /// The privacy status of the video. Options are: &lt;ul&gt;<br/>
        ///   &lt;li&gt;`public` - video is visible to everyone&lt;/li&gt;<br/>
        ///   &lt;li&gt;`unlisted` - video is visible to anyone with the link&lt;/li&gt;<br/>
        ///   &lt;li&gt;`private` - video is only visible to you&lt;/li&gt;<br/>
        /// &lt;/ul&gt;<br/>
        /// Default Value: private
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("privacy")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Shotstack.JsonConverters.YoutubeDestinationOptionsPrivacyJsonConverter))]
        public global::Shotstack.YoutubeDestinationOptionsPrivacy? Privacy { get; set; }

        /// <summary>
        /// Declare whether the video is made for kids. This sets the audience setting of the video on YouTube.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("madeForKids")]
        public bool? MadeForKids { get; set; }

        /// <summary>
        /// Disclose that the video contains realistic altered or synthetic content.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("containsSyntheticMedia")]
        public bool? ContainsSyntheticMedia { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="YoutubeDestinationOptions" /> class.
        /// </summary>
        /// <param name="title">
        /// A title for the video that will be displayed on YouTube. Defaults to the rendered file's name without its extension.<br/>
        /// Example: My product launch video
        /// </param>
        /// <param name="description">
        /// A description of the video that will be displayed on YouTube. YouTube limits the description to 5000 bytes, which is fewer than 5000 characters if the text includes multi-byte characters such as emoji.
        /// </param>
        /// <param name="tags">
        /// A list of tags for the video.<br/>
        /// Example: [product, launch]
        /// </param>
        /// <param name="privacy">
        /// The privacy status of the video. Options are: &lt;ul&gt;<br/>
        ///   &lt;li&gt;`public` - video is visible to everyone&lt;/li&gt;<br/>
        ///   &lt;li&gt;`unlisted` - video is visible to anyone with the link&lt;/li&gt;<br/>
        ///   &lt;li&gt;`private` - video is only visible to you&lt;/li&gt;<br/>
        /// &lt;/ul&gt;<br/>
        /// Default Value: private
        /// </param>
        /// <param name="madeForKids">
        /// Declare whether the video is made for kids. This sets the audience setting of the video on YouTube.
        /// </param>
        /// <param name="containsSyntheticMedia">
        /// Disclose that the video contains realistic altered or synthetic content.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public YoutubeDestinationOptions(
            string? title,
            string? description,
            global::System.Collections.Generic.IList<string>? tags,
            global::Shotstack.YoutubeDestinationOptionsPrivacy? privacy,
            bool? madeForKids,
            bool? containsSyntheticMedia)
        {
            this.Title = title;
            this.Description = description;
            this.Tags = tags;
            this.Privacy = privacy;
            this.MadeForKids = madeForKids;
            this.ContainsSyntheticMedia = containsSyntheticMedia;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="YoutubeDestinationOptions" /> class.
        /// </summary>
        public YoutubeDestinationOptions()
        {
        }

    }
}