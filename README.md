# IkvmTikaTestA

A .net10 console app to demonstrate a bug(?) with IKVM 8.14.0+ and org.apache.tika

In short, I have another application that extracts the text content from various file formats using [Apache Tika](https://tika.apache.org/).
It relies on `org.apache.tika.parser.AutoDetectParser()` to determine which parser to use for the supplied file.

Upgrading from IKVM **8.13.0** to **8.14.0** appears to stop the AutoDetectParser() from loading or assigning the correct parser.

_Technically_ it stops working from `8.14.0-tags-8-14-0-pre-1.1` to `8.14.0`

To demonstrate this, I have created this simple project, with the bare minimum code to work, and only one Parser to detect, `RtfParser`. 
I can run it with different version properties to see at which version of IKVM it stops working. 
I also made the `IKVM.Maven.Sdk` version a variable, but it wasn't the final factor.

In the `csproj` I have isolated the intermediate and output build paths so there's no dependency conflicts between various combinations:

```xml
<IntermediateOutputPath>obj/$(ikvmVer)/$(ikvmMavenSdkVer)/</IntermediateOutputPath>
<OutputPath>bin/$(ikvmVer)/$(ikvmMavenSdkVer)/</OutputPath>
```

## Versions that work

From the same directory as `IkvmTikaTestA.csproj`, these commands work:

### Commands:

```powershell

dotnet run -p:ikvmVer=8.13.4 -p:ikvmMavenSdkVer=1.9.5

dotnet run -p:ikvmVer=8.14.0-tags-8-14-0-pre-1.1 -p:ikvmMavenSdkVer=1.9.5

```

### Response for both:

```
SLF4J(W): No SLF4J providers were found.
SLF4J(W): Defaulting to no-operation (NOP) logger implementation
SLF4J(W): See https://www.slf4j.org/codes.html#noProviders for further details.
ERROR StatusLogger Log4j2 could not find a logging implementation. Please add log4j-core to the classpath. Using SimpleLogger to log to the console...
PARSERS USED: org.apache.tika.parser.DefaultParser, org.apache.tika.parser.microsoft.rtf.RTFParser
SUCCESS
```

## Version where it first fails: IKVM 8.14.0

### Command:

```powershell
dotnet run -p:ikvmVer=8.14.0 -p:ikvmMavenSdkVer=1.9.5
```
### Response:

```
SLF4J(W): No SLF4J providers were found.
SLF4J(W): Defaulting to no-operation (NOP) logger implementation
SLF4J(W): See https://www.slf4j.org/codes.html#noProviders for further details.
PARSERS USED: org.apache.tika.parser.EmptyParser
FAILED TO DETECT CONTENT
```

## And testing with the current latest versions, for completeness:

### Command:

```powershell
dotnet run -p:ikvmVer=8.15.0 -p:ikvmMavenSdkVer=1.11.0
```
### Response:

```
SLF4J(W): No SLF4J providers were found.
SLF4J(W): Defaulting to no-operation (NOP) logger implementation
SLF4J(W): See https://www.slf4j.org/codes.html#noProviders for further details.
PARSERS USED: org.apache.tika.parser.EmptyParser
FAILED TO DETECT CONTENT
```
