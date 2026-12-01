# LoginApp

## Run the application

From the repository root, trust the local ASP.NET Core HTTPS certificate once:

```powershell
dotnet dev-certs https --trust
```

Then start the application:

```powershell
cd .\LoginApp
dotnet run --launch-profile https
```

Open the application at:

- HTTPS: https://localhost:7002
- HTTP: http://localhost:5084 (redirects to HTTPS)

The application already enables HTTP-to-HTTPS redirection through `app.UseHttpsRedirection()` in `LoginApp\Program.cs`.
