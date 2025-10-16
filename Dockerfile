# Use official .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy csproj and restore dependencies
COPY *.csproj ./
RUN dotnet restore

# Copy all source code
COPY . ./

# Publish app to a folder, trim unnecessary files to reduce size
RUN dotnet publish -c Release -o out --no-restore

# Use official ASP.NET runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Create non-root user and group
RUN groupadd -r appgroup && useradd -r -g appgroup appuser

# Copy published app from build stage
COPY --from=build /app/out ./

# Change ownership to non-root user
RUN chown -R appuser:appgroup /app

# Switch to non-root user
USER appuser

# Expose port 80 for the app
EXPOSE 5000

ENV ASPNETCORE_URLS=http://+:5000

# Start the app
ENTRYPOINT ["dotnet", "DaprJobScheduler.dll"]

