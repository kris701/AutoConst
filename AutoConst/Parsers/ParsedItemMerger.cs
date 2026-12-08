using AutoConst.Models.Parser;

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
					if (existingRoot != null && existingRoot is ParsedBranch)
					{
						MergeBranches(existingRoot, toMerge);
					}
					else
					{
						var cpy = new ParsedBranch(toMerge);
						cpy.Items = cpy.Items.OrderBy(x => x is ParsedBranch).ToList();
						roots.Add(cpy);
					}
				}
				else
					throw new Exception("Root nodes must be a static class!");
			}
			return roots;
		}

		private void MergeBranches(ParsedBranch root, ParsedBranch toMerge)
		{
			foreach (var item in toMerge.Items)
			{
				if (item is ParsedBranch subToMerge)
				{
					var existingRoot = root.Items.FirstOrDefault(x => x is ParsedBranch && x.Name == subToMerge.Name);
					if (existingRoot != null && existingRoot is ParsedBranch branch)
					{
						MergeBranches(branch, subToMerge);
					}
					else
						root.Items.Add(new ParsedBranch(subToMerge));
				}
				else if (item is ParsedLeaf leaf)
				{
					root.Items.Insert(0, new ParsedLeaf(leaf));
				}
			}
		}
	}
}
