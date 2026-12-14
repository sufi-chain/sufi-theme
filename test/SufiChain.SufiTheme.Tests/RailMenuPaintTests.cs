using Xunit;

namespace SufiChain.SufiTheme.Tests;

public class RailMenuPaintTests
{
    [Fact]
    public void MobileDrawer_Open_SlidesWithoutTransform_AndMenusEscapeTheRail()
    {
        var css = File.ReadAllText(ThemeCssFiles.Find("src/SufiChain.SufiTheme.Blazor/wwwroot/sufi-theme.css"));
        var mobile = css[(css.IndexOf("inset, not transform", StringComparison.Ordinal))..];

        var drawer = mobile[..mobile.IndexOf(".sufi-app-shell--dual-sidebar", StringComparison.Ordinal)];
        Assert.Contains("inset-inline-start: 0", drawer);
        Assert.Contains("overflow: visible", drawer);
        Assert.DoesNotContain("translateX", drawer);

        Assert.Contains(".sufi-icon-rail__toolbar:not(.sufi-icon-rail__toolbar--folded) .language-menu.sb-menu", css);
        Assert.Contains(".sufi-icon-rail .sufi-sidebar-user-avatar__menu.sb-menu", css);
        Assert.Contains("position: fixed", css);
    }

    [Fact]
    public void PinnedSidebar_OpensTheLanguageMenuPastThePanel_AndTheRailStaysClickableWhileLoading()
    {
        var css = File.ReadAllText(ThemeCssFiles.Find("src/SufiChain.SufiTheme.Blazor/wwwroot/sufi-theme.css"));
        Assert.Contains(".sufi-dual-sidebar--pinned .sufi-icon-rail__toolbar:not(.sufi-icon-rail__toolbar--folded) .language-menu.sb-menu", css);
        Assert.Contains("inset-inline-start: calc(var(--sufi-sidebar-width, 60px) + var(--sufi-expand-panel-width, 260px) + var(--sb-space-3))", css);
        Assert.Contains("html:has(#sufi-startup-overlay:not(.sufi-startup-overlay--leaving)) .sufi-dual-sidebar", css);
        Assert.Contains("z-index: 2147483647", css);
    }
}
