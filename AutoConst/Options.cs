using CommandLine;

namespace AutoConst
{
	/// <summary>
	/// CLI options
	/// </summary>
	public class Options
	{
		/// <summary>
		/// Globs to include
		/// </summary>
		[Option('t', "target", Required = true, HelpText = "Target globs for the CS files you want to include.")]
		public IEnumerable<string> TargetPaths { get; set; } = new List<string>();
		/// <summary>
		/// Names of producers to use
		/// </summary>
		[Option('p', "producers", Required = true, HelpText = "List of producers to make code for.")]
		public IEnumerable<string> Producers { get; set; } = new List<string>();

		/// <summary>
		/// Working directory
		/// </summary>
		[Option('w', "workingDir", Required = false, HelpText = "Working directory", Default = ".")]
		public string WorkingDirectory { get; set; } = ".";
		/// <summary>
		/// Output path
		/// </summary>
		[Option('o', "output", Required = false, HelpText = "Path to output resulting files to.", Default = ".")]
		public string OutPath { get; set; } = ".";
	}
}
