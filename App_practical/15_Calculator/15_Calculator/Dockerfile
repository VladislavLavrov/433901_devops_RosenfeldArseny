FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["15_Calculator.csproj", "./"]
RUN dotnet restore "15_Calculator.csproj"
COPY . .
RUN dotnet publish "15_Calculator.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 5015 5016
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "15_Calculator.dll"]
