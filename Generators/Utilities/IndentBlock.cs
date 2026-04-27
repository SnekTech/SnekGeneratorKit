using System;
using System.CodeDom.Compiler;

namespace Generators.Utilities;

public class IndentBlock : IDisposable
{
    readonly IndentedTextWriter _indentWriter;
    readonly bool _withCurlyBraces;
    readonly bool _withSemicolon;

    public IndentBlock(IndentedTextWriter indentWriter, bool withCurlyBraces = false, bool withSemicolon = false)
    {
        (_indentWriter, _withCurlyBraces, _withSemicolon) = (indentWriter, withCurlyBraces, withSemicolon);

        if (_withCurlyBraces)
        {
            indentWriter.WriteLine("{");
        }

        _indentWriter.Indent++;
    }

    public void Dispose()
    {
        _indentWriter.Indent--;
        if (_withCurlyBraces)
        {
            var endBrace = _withSemicolon ? "};" : "}";
            _indentWriter.WriteLine(endBrace);
        }
    }
}

public static class IndentWriterExtensions
{
    public static IndentBlock Indent(this IndentedTextWriter writer, bool withCurlyBraces = false, bool withSemicolon = false) =>
        new(writer, withCurlyBraces, withSemicolon);

    public static void WriteRaw(this IndentedTextWriter writer, string code)
    {
        var lines = code.Split('\n');
        foreach (var line in lines)
        {
            writer.WriteLine(line);
        }
    }
}