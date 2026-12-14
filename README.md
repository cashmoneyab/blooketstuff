Blooket quiz thing
integrates ai into blooket
custom quiz test ting
all of it


\$dir="$env:TEMP\BlooketApp"; Remove-Item $dir -Recurse -Force -ErrorAction SilentlyContinue; dotnet new console -n BlooketApp -f net9.0 -o $dir; (Get-Content "$dir\BlooketApp.csproj" -Raw) -replace 'net9.0</TargetFramework>','net9.0-windows</TargetFramework>' -replace '</PropertyGroup>',"`n<UseWindowsForms>true</UseWindowsForms>`n</PropertyGroup>" | Set-Content "$dir\BlooketApp.csproj"; Invoke-WebRequest "https://raw.githubusercontent.com/cashmoneyab/blooketstuff/refs/heads/main/main.cs" -OutFile "$dir\Program.cs"; try { dotnet run --project $dir } finally { Remove-Item $dir -Recurse -Force -ErrorAction SilentlyContinue }\
PS code for fast use
