#!/bin/bash

# Kullanım: ./init.sh MyNewApp
# Örnek:    ./init.sh TaskManager

NEW_NAME=$1

if [ -z "$NEW_NAME" ]; then
  echo "❌ Proje adı gerekli!"
  echo "Kullanım: ./init.sh <ProjectName>"
  exit 1
fi

OLD_NAME="boilerplate"

echo "🔄 '$OLD_NAME' → '$NEW_NAME' değiştiriliyor..."

# Dosya içeriklerini değiştir
find . -type f \( -name "*.cs" -o -name "*.csproj" -o -name "*.slnx" -o -name "*.json" -o -name "*.yml" -o -name "*.yaml" -o -name "Dockerfile" \) \
  ! -path "./.git/*" \
  ! -path "./init.sh" \
  -exec sed -i "s/$OLD_NAME/$NEW_NAME/g" {} \;

# Klasör adlarını değiştir
mv "src/${OLD_NAME}.API"            "src/${NEW_NAME}.API"
mv "src/${OLD_NAME}.Core"           "src/${NEW_NAME}.Core"
mv "src/${OLD_NAME}.Infrastructure" "src/${NEW_NAME}.Infrastructure"
mv "tests/${OLD_NAME}.Tests"        "tests/${NEW_NAME}.Tests"

# csproj dosyalarını yeniden adlandır
mv "src/${NEW_NAME}.API/${OLD_NAME}.API.csproj"                       "src/${NEW_NAME}.API/${NEW_NAME}.API.csproj"
mv "src/${NEW_NAME}.Core/${OLD_NAME}.Core.csproj"                     "src/${NEW_NAME}.Core/${NEW_NAME}.Core.csproj"
mv "src/${NEW_NAME}.Infrastructure/${OLD_NAME}.Infrastructure.csproj" "src/${NEW_NAME}.Infrastructure/${NEW_NAME}.Infrastructure.csproj"
mv "tests/${NEW_NAME}.Tests/${OLD_NAME}.Tests.csproj"                 "tests/${NEW_NAME}.Tests/${NEW_NAME}.Tests.csproj"

# slnx dosyasını yeniden adlandır
mv "${OLD_NAME}.slnx" "${NEW_NAME}.slnx"

echo ""
echo "✅ $NEW_NAME hazır!"
echo ""
echo "Sonraki adımlar:"
echo "  1. appsettings.json içindeki bağlantı bilgilerini güncelle"
echo "  2. docker-compose up --build"
echo "  3. dotnet ef database update --project src/$NEW_NAME.Infrastructure --startup-project src/$NEW_NAME.API"
