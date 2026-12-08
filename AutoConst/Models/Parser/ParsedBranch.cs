namespace AutoConst.Models.Parser
{
	public class ParsedBranch : IParsedItem
	{
		public string Name { get; set; }
		public List<IParsedItem> Items { get; set; }

		public ParsedBranch(string name, List<IParsedItem> items)
		{
			Name = name;
			Items = items;
		}

		public override string? ToString()
		{
			return $"{Name} [{Items.Count} nodes]";
		}
	}
}
