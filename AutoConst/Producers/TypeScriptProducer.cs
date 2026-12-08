using AutoConst.Models;
using AutoConst.Models.Parser;
using System.Text;

namespace AutoConst.Producers
{
	/// <summary>
	/// A producer to create TS files
	/// </summary>
	public class TypeScriptProducer : IProducer
	{
		/// <summary>
		/// Name of the parser
		/// </summary>
		public string Name { get; } = "TypeScriptProducer";
		/// <summary>
		/// File extension of the parser
		/// </summary>
		public string Extension { get; } = "ts";

		/// <summary>
		/// Produce files from a list of parsed content
		/// </summary>
		/// <param name="items"></param>
		/// <returns></returns>
		public List<ResultFile> Produce(List<ParsedBranch> items)
		{
			var results = new List<ResultFile>();

			foreach (var item in items)
			{
				var sb = new StringBuilder();
				sb.AppendLine("// This document is auto generated!");
				sb.AppendLine(GenerateBlock(item, 0));

				results.Add(new ResultFile(item.Name, sb.ToString()));
			}

			return results;
		}

		private string GenerateBlock(ParsedBranch item, int indent = 0)
		{
			var sb = new StringBuilder();

			if (indent == 0)
				sb.AppendLine($"{new string('\t', indent)}export const {item.Name} = {{");
			else
				sb.AppendLine($"{new string('\t', indent)}{item.Name} : {{");
			foreach (var child in item.Items)
			{
				if (child is ParsedBranch branch)
					sb.AppendLine($"{GenerateBlock(branch, indent + 1)}");
				else if (child is ParsedLeaf leaf)
					sb.AppendLine($"{new string('\t', indent + 1)}{leaf.Name} : {leaf.Value},");
			}
			if (indent == 0)
				sb.AppendLine($"{new string('\t', indent)}}}");
			else
				sb.AppendLine($"{new string('\t', indent)}}},");

			return sb.ToString();
		}
	}
}
