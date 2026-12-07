using CommandLine;

namespace AutoConst
{
	public class Options
	{
		[Option('t', "target", Required = true, HelpText = "Target globs for the CS files you want to include.")]
		public IEnumerable<string> TargetPaths { get; set; } = new List<string>();
		[Option('p', "producers", Required = true, HelpText = "List of producers to make code for.")]
		public IEnumerable<string> Producers { get; set; } = new List<string>();

		[Option('w', "workingDir", Required = false, HelpText = "Working directory", Default = ".")]
		public string WorkingDirectory { get; set; } = ".";
		[Option('o', "output", Required = false, HelpText = "Path to output resulting files to.", Default = ".")]
		public string OutPath { get; set; } = ".";
		[Option('m', "merge", Required = false, HelpText = "If const files of the same class name should be merged together.", Default = false)]
		public bool Merge { get; set; } = false;
	}
}
