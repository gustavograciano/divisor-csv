# Divisor CSV / XML

Aplicativo desktop **Windows Forms (.NET Framework 4.7.2)** que divide arquivos CSV ou XML grandes em múltiplos arquivos menores, preservando cabeçalho (CSV) ou estrutura raiz (XML). Útil para processar exports de sistemas ERP/fiscais que geram arquivos acima do limite aceito por ferramentas downstream.

![.NET%20Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4)

## Telas

- `FormInicio` — escolha entre divisão de CSV ou XML
- `Form1` — divisão de CSV (arquivo de entrada, diretório de saída, tamanho máximo de linhas por arquivo)
- `FormDividirXML` — divisão de XML por quantidade máxima de nós

## Como rodar

Abrir `Divisor CSV.sln` no Visual Studio (2019+) e pressionar F5. O executável pronto também está em `bin/Debug/Divisor CSV.exe`.

> Nota: o projeto usa .NET Framework clássico (resx + csproj legacy). O `dotnet build` via CLI não suporta por questão de arquitetura (MSBuild x86 task host). Build pelo Visual Studio ou pelo `msbuild` do VS Build Tools.

## Status

Utilitário funcional usado em rotina de manipulação de arquivos grandes. Próximos passos: porta para .NET 8 + WPF/MAUI, drag-and-drop, barra de progresso com cancelamento.
