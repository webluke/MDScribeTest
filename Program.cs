using SCS.MDScribe;

Console.WriteLine("Starting SCS.MDScribe Test");

var md = new MDScribeBuilder()
    .H1("My Document")
    .Paragraph("Generated using MDScribe.")
    .H2("Features")
    .BulletList(new[] { "Simple", "Fast", "Fluent" })
    .CodeBlock("Console.WriteLine(\"Hello\");", "csharp")
    .H1("Title")
    .H2("Section")
    .H3("Subsection")
    .H2WithAnchor("API Reference", "api-ref")
    .AppendLine("Text").AppendLine()
    .BlockQuote("Quote text").AppendLine()
    .HorizontalRule().AppendLine()
    .Bold("text").AppendLine()
    .Italic("text").AppendLine()
    .Strike("text").AppendLine()
    .InlineCode("value").AppendLine()
    .HorizontalRule()
    .AppendRaw("Link to ").Link("Sweet Corn Software", "https://www.sweetcornsoftware.com").AppendLine().AppendLine()
    .HorizontalRule()
    .AppendRaw("This is ").Highlight("important").AppendRaw(".").AppendLine().AppendLine()
    .HorizontalRule()
    .AppendRaw("Build successful ").Emoji("sparkles").AppendLine().AppendLine()
    .HorizontalRule()
    .BulletList(new[] { "A", "B" })
    .NumberList(new[] { "Step 1", "Step 2" })
    .TaskList(new[] { ("Do work", false), ("Ship", true) })
    .DefinitionList("API", "Application Programming Interface")
    .CodeBlock("Console.WriteLine(\"Hello\");", "csharp")
    .Table(
        new[] { "Name", "Value" },
        new[] {
            new[] { "CPU", "Intel" },
            new[] { "RAM", "16GB" }
        }
    )
    .TableWithAlignment(
        new[] { "Name", "Score", "Status" },
        new[] { "left", "center", "right" },
        new[]
        {
            new[] { "Alice", "92", "Pass" },
            new[] { "Bob", "76", "Pass" },
            new[] { "Charlie", "48", "Fail" }
        }
    )
    .AppendRaw("This is text with a footnote").FootnoteReference("1").AppendLine().AppendLine()
    .FootnoteDefinition("1", "This is the footnote.").AppendLine()
    .MathBlock(@"x = \frac{-b \pm \sqrt{b^2 - 4ac}}{2a}")
    .Collapsible("Show Details", "Here are more details inside a collapsible section.")
    .Note("This method is experimental.")
    .Tip("Use MDScribe to generate clean markdown.")
    .Warning("Do not forget to escape user input.")
    .ToString();

File.WriteAllText("output.md", md);

Console.WriteLine("Markdown document generated: output.md");