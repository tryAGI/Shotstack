
#nullable enable

namespace Shotstack
{
    /// <summary>
    /// The privacy status of the video. Options are: &lt;ul&gt;<br/>
    ///   &lt;li&gt;`public` - video is visible to everyone&lt;/li&gt;<br/>
    ///   &lt;li&gt;`unlisted` - video is visible to anyone with the link&lt;/li&gt;<br/>
    ///   &lt;li&gt;`private` - video is only visible to you&lt;/li&gt;<br/>
    /// &lt;/ul&gt;<br/>
    /// Default Value: private
    /// </summary>
    public enum YoutubeDestinationOptionsPrivacy
    {
        /// <summary>
        ///
        /// </summary>
        Private,
        /// <summary>
        ///
        /// </summary>
        Public,
        /// <summary>
        ///
        /// </summary>
        Unlisted,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class YoutubeDestinationOptionsPrivacyExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this YoutubeDestinationOptionsPrivacy value)
        {
            return value switch
            {
                YoutubeDestinationOptionsPrivacy.Private => "private",
                YoutubeDestinationOptionsPrivacy.Public => "public",
                YoutubeDestinationOptionsPrivacy.Unlisted => "unlisted",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static YoutubeDestinationOptionsPrivacy? ToEnum(string value)
        {
            return value switch
            {
                "private" => YoutubeDestinationOptionsPrivacy.Private,
                "public" => YoutubeDestinationOptionsPrivacy.Public,
                "unlisted" => YoutubeDestinationOptionsPrivacy.Unlisted,
                _ => null,
            };
        }
    }
}