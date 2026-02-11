# 1. Use the Runtime image (Small, fast, no build tools)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# 2. Copy the folder you just built on your laptop
COPY publish/ .

# 3. Run the app
ENTRYPOINT ["dotnet", "OrderService.dll"]
