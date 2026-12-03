# MovieTime

MovieTime is a movie discovery application built with Blazor WebAssembly and The Movie Database (TMDB) API.

## Local setup

1. Install the .NET 8 SDK.
2. Obtain a TMDB API Read Access Token.
3. Create `wwwroot/appsettings.Development.json` locally with this structure:

   ```json
   {
	 "TmdbAccessKey": "YOUR_TMDB_READ_ACCESS_TOKEN"
   }
   ```

4. Run the application with `dotnet run`.

The local development settings file is intentionally ignored by Git. Never commit or share your TMDB token.
