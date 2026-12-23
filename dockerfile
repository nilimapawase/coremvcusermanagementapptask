ARG HOST=mcr
ARG DOMAIN=microsoft
FROM ${HOST}.${DOMAIN}.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish CoreMvcUserManagementAppTaskUsingEF.csproj -c Release -o /app/publish

FROM ${HOST}.${DOMAIN}.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "CoreMvcUserManagementAppTaskUsingEF.dll"]
