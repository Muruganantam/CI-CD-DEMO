cd /workspaces/CI-CD-DEMO

cat > Dockerfile << 'EOF'
# Stage 1: build the app using the .NET 10 SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Working folder inside the container
WORKDIR /src

# Copy the EmployeeApi folder into the container
COPY EmployeeApi/ ./EmployeeApi/

# Build and publish in Release mode into /out
RUN dotnet publish EmployeeApi/EmployeeApi.csproj -c Release -o /out

# Stage 2: small runtime-only image (no SDK)
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Working folder for the running app
WORKDIR /app

# Copy only the published files from stage 1
COPY --from=build /out .

# Listen on all network addresses, port 8080
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Start the app when the container starts
ENTRYPOINT ["dotnet", "EmployeeApi.dll"]
EOF
