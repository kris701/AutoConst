namespace AutoConst.Models.Parser
{
	public class ParsedLeaf : IParsedItem
	{
		public string Type { get; set; }
		public string Name { get; set; }
		public string Value { get; set; }

		public ParsedLeaf(string type, string name, string value)
		{
			Type = type;
			Name = name;
			Value = value;
		}

		public override string? ToString()
		{
			return $"{Type} {Name} = {Value}";
		}
	}
}
