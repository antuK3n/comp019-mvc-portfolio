# ken mondragon — Photography Portfolio (ASP.NET Core MVC)

A simple **front-end-only** personal portfolio built with ASP.NET Core MVC for
**COMP 019 – Applications Development and Emerging Technologies (Activity 4)**.

The goal of this activity is to explore front-end development in a C# MVC
application, so the pages focus on layout and styling. The contact page includes
a form, but it has **no back-end logic** (by design).

## Pages
- **Home** – hero section with name and intro
- **Gallery** – responsive grid of placeholder photo tiles
- **About** – short bio and links
- **Contact** – front-end contact form (no submission logic)

## Tech
- ASP.NET Core MVC (.NET 10)
- C#
- Razor views (`.cshtml`)
- Bootstrap 5 (layout grid) + custom `site.css`

## Structure
```
PortfolioMVC/
├── Controllers/HomeController.cs   # Index, About, Gallery, Contact
├── Views/
│   ├── Home/{Index,Gallery,About,Contact}.cshtml
│   └── Shared/_Layout.cshtml
├── wwwroot/css/site.css            # custom dark photography theme
└── Program.cs
```

## Run locally
```bash
dotnet restore
dotnet run
```
Then open the URL shown in the console (e.g. `http://localhost:5264`).
