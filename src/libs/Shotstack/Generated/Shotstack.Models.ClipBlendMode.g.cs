
#nullable enable

namespace Shotstack
{
    /// <summary>
    /// **Beta: this may still change.** How the colors of the Clip mix with the tracks below it. The values are the same as the CSS `mix-blend-mode` property. &lt;ul&gt;<br/>
    ///   &lt;li&gt;`normal` &lt;b&gt;(default)&lt;/b&gt; - cover what is below&lt;/li&gt;<br/>
    ///   &lt;li&gt;`multiply` - darken, so white disappears&lt;/li&gt;<br/>
    ///   &lt;li&gt;`screen` - lighten, so black disappears&lt;/li&gt;<br/>
    ///   &lt;li&gt;`overlay` - multiply the dark areas and screen the light areas&lt;/li&gt;<br/>
    ///   &lt;li&gt;`darken` - keep the darker color&lt;/li&gt;<br/>
    ///   &lt;li&gt;`lighten` - keep the lighter color&lt;/li&gt;<br/>
    ///   &lt;li&gt;`color-dodge` - brighten what is below to reflect the Clip&lt;/li&gt;<br/>
    ///   &lt;li&gt;`color-burn` - darken what is below to reflect the Clip&lt;/li&gt;<br/>
    ///   &lt;li&gt;`hard-light` - like `overlay`, decided by the colors of the Clip&lt;/li&gt;<br/>
    ///   &lt;li&gt;`soft-light` - a softer `hard-light`&lt;/li&gt;<br/>
    ///   &lt;li&gt;`difference` - subtract the darker color from the lighter one&lt;/li&gt;<br/>
    ///   &lt;li&gt;`exclusion` - like `difference` with less contrast&lt;/li&gt;<br/>
    ///   &lt;li&gt;`plus-lighter` - add the colors together&lt;/li&gt;<br/>
    /// &lt;/ul&gt;<br/>
    /// Example: multiply
    /// </summary>
    public enum ClipBlendMode
    {
        /// <summary>
        ///
        /// </summary>
        ColorBurn,
        /// <summary>
        ///
        /// </summary>
        ColorDodge,
        /// <summary>
        ///
        /// </summary>
        Darken,
        /// <summary>
        ///
        /// </summary>
        Difference,
        /// <summary>
        ///
        /// </summary>
        Exclusion,
        /// <summary>
        ///
        /// </summary>
        HardLight,
        /// <summary>
        ///
        /// </summary>
        Lighten,
        /// <summary>
        ///
        /// </summary>
        Multiply,
        /// <summary>
        ///
        /// </summary>
        Normal,
        /// <summary>
        ///
        /// </summary>
        Overlay,
        /// <summary>
        ///
        /// </summary>
        PlusLighter,
        /// <summary>
        ///
        /// </summary>
        Screen,
        /// <summary>
        ///
        /// </summary>
        SoftLight,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ClipBlendModeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ClipBlendMode value)
        {
            return value switch
            {
                ClipBlendMode.ColorBurn => "color-burn",
                ClipBlendMode.ColorDodge => "color-dodge",
                ClipBlendMode.Darken => "darken",
                ClipBlendMode.Difference => "difference",
                ClipBlendMode.Exclusion => "exclusion",
                ClipBlendMode.HardLight => "hard-light",
                ClipBlendMode.Lighten => "lighten",
                ClipBlendMode.Multiply => "multiply",
                ClipBlendMode.Normal => "normal",
                ClipBlendMode.Overlay => "overlay",
                ClipBlendMode.PlusLighter => "plus-lighter",
                ClipBlendMode.Screen => "screen",
                ClipBlendMode.SoftLight => "soft-light",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ClipBlendMode? ToEnum(string value)
        {
            return value switch
            {
                "color-burn" => ClipBlendMode.ColorBurn,
                "color-dodge" => ClipBlendMode.ColorDodge,
                "darken" => ClipBlendMode.Darken,
                "difference" => ClipBlendMode.Difference,
                "exclusion" => ClipBlendMode.Exclusion,
                "hard-light" => ClipBlendMode.HardLight,
                "lighten" => ClipBlendMode.Lighten,
                "multiply" => ClipBlendMode.Multiply,
                "normal" => ClipBlendMode.Normal,
                "overlay" => ClipBlendMode.Overlay,
                "plus-lighter" => ClipBlendMode.PlusLighter,
                "screen" => ClipBlendMode.Screen,
                "soft-light" => ClipBlendMode.SoftLight,
                _ => null,
            };
        }
    }
}