using ikvm.io;
using org.apache.tika.metadata;
using org.apache.tika.parser;
using org.apache.tika.sax;
using System.Text.RegularExpressions;
using System.Reflection;
using org.apache.tika.parser.microsoft.rtf;

var sampleFile = new FileInfo(@"Resources\sample.rtf");

if (!sampleFile.Exists)
{
    Console.WriteLine($"Failed to load test file: {sampleFile.FullName}");
    return;
}


// preloading the RTF Parser so that AutoDetectParser should find it
var rtfParser = new RTFParser();

var parseContext = new ParseContext();
var parser = new AutoDetectParser();
var metadata = new Metadata();
var handler = new BodyContentHandler(-1);

using var fileStream = sampleFile.Open(FileMode.Open, FileAccess.Read);

// convert to a java Stream object
var ikvmStream = new InputStreamWrapper(fileStream);

parser.parse(ikvmStream, handler, metadata, parseContext);

// there will always be the blank/empty parser at least
var parsersUsed = metadata
    .getValues("X-TIKA:Parsed-By");

Console.WriteLine($"PARSERS USED: {string.Join(", ", parsersUsed)}");

var content = handler.toString();

if (string.IsNullOrWhiteSpace(content))
{
    Console.WriteLine("FAILED TO DETECT CONTENT");
    return;
}

// sample.rtf contains the sentence "banana custard tractor tuna"
var knownContentPattern = @"banana\s*custard\s+tractor\s+tuna";

if (Regex.IsMatch(content, knownContentPattern))
{
    Console.WriteLine("SUCCESS");
}
else
{
    Console.WriteLine("FAILED - content doesn't match known pattern.\r\nExpected:");
    Console.WriteLine("\t[banana custard tractor tuna]");
    Console.WriteLine("Returned:");
    Console.WriteLine($"\t[{content}]");
}

