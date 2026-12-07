# Stage 1: App-a build panni publish pannum (.NET 10 SDK box)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Container-la work folder
WORKDIR /src

# EmployeeApi folder-a container-kulla copy pannum
COPY EmployeeApi/ ./EmployeeApi/

# App-a Release mode-la publish pannum, output /out-la varum
RUN dotnet publish EmployeeApi/EmployeeApi.csproj -c Release -o /out

# Stage 2: Final chinna box (run mattum panna podhum, SDK illa)
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# App run aagura folder
WORKDIR /app

# Build stage-la publish aana files-a copy pannum
COPY --from=build /out .

# App port 8080-la listen pannanum (Render-ku idhu thevai)
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Container start aagum pothu EmployeeApi.dll run aagum
ENTRYPOINT ["dotnet", "EmployeeApi.dll"]
