using Microsoft.AspNetCore.Components;
using Use_Case_Carte.Components.Route;

namespace Use_Case_Carte.Components.Pages.Profils;

public partial class Profil : ComponentBase
{
    [Inject]
    private NavigationService NavigationService { get; set; } = default!;

    // La route est définie dans Route.cs
    //public static string PageRoute => Route.Profils; // "/profil"

    protected override void OnInitialized()
    {
        // Logique d'initialisation
    }
}