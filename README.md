# Boken.AspNetCore.Hosting

![Build](https://github.com/mr-serrano/Boken.AspNetCore.Hosting/actions/workflows/build.yml/badge.svg)

Deployment and hosting utilities for ASP.NET Core MVC applications.

Built from real-world ASP.NET Core MVC deployment scenarios involving PathBase-aware hosting, reverse proxies and subfolder deployments.

## Features

- PathBase configuration from appsettings.json
- Public base URL support
- Absolute URL generation
- Forwarded headers support
- ASP.NET Core MVC sample application
- .NET 9 compatible

<p align="center">
  <img src="docs/images/sample-home.png" alt="Sample application" width="100%">
</p>

## Why

ASP.NET Core applications often work correctly at `/` during development, but production deployments may run under a sub-path such as:

```txt
/my-app
/preview/client
/pathviewer
```

This package helps centralize common hosting and URL-generation concerns.

## Installation

Currently provided as source/project reference.

NuGet package planned for future releases.

## Configuration

```json
{
  "BokenHosting": {
    "PathBase": "/my-app",
    "PublicBaseUrl": "https://example.com/my-app",
    "UseForwardedHeaders": true,
    "ForceLowercaseUrls": true
  }
}
```

## Usage

```csharp
builder.Services.AddBokenHosting(builder.Configuration);

var app = builder.Build();

app.UseBokenHosting();

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

## What this package does not do

This package intentionally focuses on hosting and deployment concerns only.

It does not include:

- SEO middleware
- Localization routing
- Authentication
- Database integrations
- MVC boilerplate features
- UI frameworks

## Roadmap

- Reverse proxy improvements
- Forwarded prefix support
- Canonical URL helpers
- NuGet package

## License

MIT

---

Built by Boken Software from real-world ASP.NET Core MVC deployment experience.