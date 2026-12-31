
#nullable enable

namespace Shotstack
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
    public enum EffectFilterType
    {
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
        Mono,
        /// <summary>
        ///
        /// </summary>
        Noir,
        /// <summary>
        ///
        /// </summary>
        Sepia,
        /// <summary>
        ///
        /// </summary>
        Silver,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class EffectFilterTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this EffectFilterType value)
        {
            return value switch
            {
                EffectFilterType.Dusk => "dusk",
                EffectFilterType.Faded => "faded",
                EffectFilterType.Mono => "mono",
                EffectFilterType.Noir => "noir",
                EffectFilterType.Sepia => "sepia",
                EffectFilterType.Silver => "silver",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static EffectFilterType? ToEnum(string value)
        {
            return value switch
            {
                "dusk" => EffectFilterType.Dusk,
                "faded" => EffectFilterType.Faded,
                "mono" => EffectFilterType.Mono,
                "noir" => EffectFilterType.Noir,
                "sepia" => EffectFilterType.Sepia,
                "silver" => EffectFilterType.Silver,
                _ => null,
            };
        }
    }
}