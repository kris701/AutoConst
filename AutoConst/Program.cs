using AutoConst.Models.Parser;
using AutoConst.Parsers;
using AutoConst.Producers;
using CommandLine;
using CommandLine.Text;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;
using ToolsSharp;

namespace AutoConst
{
	internal class Program
	{
		private static void Main(string[] args)
		{
			var parser = new Parser(with => with.HelpWriter = null);
			var parserResult = parser.ParseArguments<Options>(args);
			parserResult.WithNotParsed(errs => DisplayHelp(parserResult, errs));
			parserResult.WithParsed(Run);
		}

		public static void Run(Options opts)
		{
			opts.OutPath = DirectoryHelper.RootPath(opts.OutPath);

			ConsoleHelpers.WriteColor("Finding cs files...", ConsoleColor.Blue);
			Matcher matcher = new();
			matcher.AddIncludePatterns(opts.TargetPaths);
			PatternMatchingResult result = matcher.Execute(
				new DirectoryInfoWrapper(
					new DirectoryInfo(opts.WorkingDirectory)));

			var files = result.Files.Select(x => Path.Combine(opts.WorkingDirectory, x.Path)).ToList();
			ConsoleHelpers.WriteColor($"\tA total of {files.Count} cs files found.", ConsoleColor.Blue);
			ConsoleHelpers.WriteLineColor("Done!", ConsoleColor.Green);

			ConsoleHelpers.WriteColor("Filtering for const files...", ConsoleColor.Blue);
			var constFiles = new List<string>();
			foreach (var file in files)
			{
				var txt = File.ReadAllText(file);
				if (txt.Contains("const "))
					constFiles.Add(file);
			}
			ConsoleHelpers.WriteColor($"\tA total of {constFiles.Count} cs files with const found.", ConsoleColor.Blue);
			ConsoleHelpers.WriteLineColor("Done!", ConsoleColor.Green);

			ConsoleHelpers.WriteColor("Parsing files...", ConsoleColor.Blue);
			var parser = new CSharpConstParser();
			var roots = new List<ParsedBranch>();
			foreach (var file in constFiles)
			{
				var newNodes = parser.ParseFile(file);
				foreach (var node in newNodes)
				{
					if (node is ParsedBranch toMerge)
					{
						var existingRoot = roots.FirstOrDefault(x => x is ParsedBranch && x.Name == node.Name);
						if (existingRoot != null && existingRoot is ParsedBranch branch)
							branch.Items.AddRange(toMerge.Items);
						else
							roots.Add(toMerge);
					}
					else
						throw new Exception("Root nodes must be a static class!");
				}
			}
			ConsoleHelpers.WriteLineColor("Done!", ConsoleColor.Green);

			ConsoleHelpers.WriteLineColor($"A total of {opts.Producers.Count()} producers to run.", ConsoleColor.Blue);
			var count = 1;
			foreach (var producerName in opts.Producers)
			{
				ConsoleHelpers.WriteLineColor($"\tExecuting producer {count++} out of {opts.Producers.Count()}", ConsoleColor.DarkGray);
				var producer = ProducerBuilder.GetProducer(producerName);
				var newFiles = producer.Produce(roots);
				foreach (var file in newFiles)
					File.WriteAllText(Path.Combine(opts.OutPath, $"{file.Name}.{producer.Extension}"), file.Content);
			}
		}

		private static void HandleParseError(IEnumerable<Error> errs)
		{
			var sentenceBuilder = SentenceBuilder.Create();
			foreach (var error in errs)
				if (error is not HelpRequestedError)
					Console.WriteLine(sentenceBuilder.FormatError(error));
		}

		private static void DisplayHelp<T>(ParserResult<T> result, IEnumerable<Error> errs)
		{
			var helpText = HelpText.AutoBuild(result, h =>
			{
				h.AddEnumValuesToHelpText = true;
				return h;
			}, e => e, verbsIndex: true);
			Console.WriteLine(helpText);
			HandleParseError(errs);
		}
	}
}