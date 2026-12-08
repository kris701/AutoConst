namespace AutoConst.Producers
{
	internal static class ProducerBuilder
	{
		private static readonly Dictionary<string, Func<IProducer>> _producers = new Dictionary<string, Func<IProducer>>()
		{
			{ "TypeScriptProducer", () => new TypeScriptProducer() },
			{ "CSharpProducer", () => new CSharpProducer() },
		};

		public static IProducer GetProducer(string name) => _producers[name]();
	}
}
