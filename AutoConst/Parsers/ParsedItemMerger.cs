using AutoConst.Models.Parser;
using CommandLine;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoConst.Parsers
{
	/// <summary>
	/// Class for merging parsed roots together
	/// </summary>
	public class ParsedItemMerger
	{
		/// <summary>
		/// Merge items from their root.
		/// </summary>
		/// <param name="items"></param>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public List<ParsedBranch> MergeFromRoots(List<IParsedItem> items)
		{
			var roots = new List<ParsedBranch>();
			foreach (var node in items)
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
			return roots;
		}
	}
}
