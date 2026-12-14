using Xunit;

namespace SufiChain.SufiTheme.Tests;

public class ReducedMotionTests
{
    [Fact]
    public void ReducedMotion_ThemeSidebarAndDrawers_NoTransition()
    {
        var css = File.ReadAllText(ThemeCssFiles.Find("src/SufiChain.SufiTheme.Blazor/wwwroot/sufi-theme.css"));
        var start = css.LastIndexOf("@media (prefers-reduced-motion: reduce)", StringComparison.Ordinal);
        Assert.True(start > 0);
        var block = css[start..];
        Assert.Contains(".sufi-dual-sidebar", block);
        Assert.Contains(".sufi-dual-sidebar__panel", block);
        Assert.Contains(".sufi-sidebar", block);
        Assert.Contains("transition: none !important", block);
    }

    [Fact]
    public void TouchTarget_Token_IsFortyFourPixels()
    {
        var css = File.ReadAllText(ThemeCssFiles.Find("src/SufiChain.SufiTheme.Blazor/wwwroot/sufi-theme.css"));
        Assert.Contains("--sb-touch-target: 44px;", css);
    }

    [Fact]
    public void LightTheme_SetsColorSchemeLight()
    {
        var css = File.ReadAllText(ThemeCssFiles.Find("src/SufiChain.SufiTheme.Blazor/wwwroot/sufi-theme.css"));
        Assert.Contains("html.sufi-theme-light,", css);
        Assert.Contains("color-scheme: light;", css);
    }
}
