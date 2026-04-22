SIMHUB_DIR ?= C:\Program Files (x86)\SimHub

build:
	dotnet build SimhubDataLogger.csproj

deploy:
	dotnet build SimhubDataLogger.csproj -p:InstallToSimHub=true "-p:SimHubDir=$(SIMHUB_DIR)\\"
