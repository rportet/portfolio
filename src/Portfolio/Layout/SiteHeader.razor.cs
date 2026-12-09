using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using Portfolio.Components;
using Portfolio.Resources;
using Portfolio.Services;

namespace Portfolio.Layout;

public partial class SiteHeader : IDisposable
{
    private ElementReference menuButton;
    private bool isMenuOpen;

    [Inject]
    private IStringLocalizer<SharedResource> Loc { get; set; } = default!;

    [Inject]
    private ActiveSectionState ActiveSection { get; set; } = default!;

    [Parameter]
    public EventCallback OnSkipToContent { get; set; }

    private string MenuExpanded => isMenuOpen ? "true" : "false";

    private IconName MenuIcon => isMenuOpen ? IconName.Close : IconName.Menu;

    protected override void OnInitialized()
    {
        ActiveSection.OnChange += StateHasChanged;
    }

    private string? AriaCurrent(SiteSection section) => section.Id == ActiveSection.SectionId ? "location" : null;

    private void ToggleMenu() => isMenuOpen = !isMenuOpen;

    private async Task CloseMenuAsync()
    {
        isMenuOpen = false;
        await menuButton.FocusAsync(preventScroll: true);
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs args)
    {
        if (isMenuOpen && args.Key == "Escape")
        {
            await CloseMenuAsync();
        }
    }

    public void Dispose()
    {
        ActiveSection.OnChange -= StateHasChanged;
    }
}
