# ASPCRUDTEMPLATES

Minimal ASP.NET Core MVC sample for managing products (CRUD).

## Overview

This project is a small ASP.NET Core MVC app that demonstrates simple product CRUD operations (list, details, create, edit, delete) using an in-memory `ProductStore`.

## Requirements

- .NET 9 SDK (project publishes/net references show `net9.0`).
- Windows / PowerShell (examples below use PowerShell syntax).

## Quick start

1. Restore and run the app from the project root:

```powershell
dotnet restore
dotnet run
```

2. Open the browser at the URL printed by the app (for example `https://localhost:7039`) and navigate to `/Products`.

## Project layout (important files)

- `Program.cs` - app bootstrap and routing. Default route is `{controller=Products}/{action=Index}/{id?}`.
- `Controllers/ProductsController.cs` - controller with Index, Details, Create, Edit, Delete actions.
- `Models/Products.cs` - product model (Id, Name, Price, Description).
- `Store/ProductStore.cs` - simple in-memory store used by the controller (registered as singleton).
- `Views/Products/Index.cshtml` - product list with action buttons.
- `Views/Products/Details.cshtml` - product details view (create if missing).
- `Views/Shared/_Layout.cshtml` - page layout.
- `Views/_ViewImports.cshtml` - enables Razor tag helpers (see troubleshooting).

## Common tasks

- Add a missing view: create the corresponding `.cshtml` in `Views/Products/` (e.g. `Details.cshtml`).
- Add a client script (e.g. `main.js`) to `wwwroot/js/main.js` and reference it in `_Layout.cshtml` with `<script src="~/js/main.js"></script>`.

## Troubleshooting

- Details button link not working when clicking but works when typed manually:
  - Ensure Razor tag helpers are enabled. Create or update `Views/_ViewImports.cshtml` with:

    ```razor
    @addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
    ```

  - Inspect the rendered anchor's `href` in the browser devtools. A working link should look like `/Products/Details/{guid}`.
  - As a quick fallback, a plain `href` works: `<a href="/Products/Details/@product.Id">Details</a>` (this does not rely on tag helpers).

- `Failed to load resource: 404 main.js`:
  - Place your JS under `wwwroot/js/main.js` and reference it from `_Layout.cshtml` using `~/js/main.js`.

- Routing issues:
  - Confirm `Program.cs` registers MVC and maps the controller route. Example from this project:

    ```csharp
    builder.Services.AddControllersWithViews();
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Products}/{action=Index}/{id?}"
    );
    ```

## Tests & validation

- Start the app and visit `/Products`. Verify Index, Details, Create, Edit, Delete flows.
- Use browser devtools (Network tab) to confirm links and resources (JS/CSS) load successfully.

## Notes

- This project uses an in-memory store for demonstration. For production you would swap `ProductStore` for a persistent repository (EF Core or other).
- If you see errors when starting, check the SDK version with `dotnet --info` and compare to the target framework in the `.csproj`.

If you want, I can add a basic `Views/_ViewImports.cshtml` and a placeholder `wwwroot/js/main.js` to the repo and enable the layout script reference for you. Would you like me to add those files now?
