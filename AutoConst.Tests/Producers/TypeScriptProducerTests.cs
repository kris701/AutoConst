using AutoConst.Models.Parser;
using AutoConst.Parsers;
using AutoConst.Producers;

namespace AutoConst.Tests.Producers
{
	[TestClass]
	public class TypeScriptProducerTests
	{
		[TestMethod]
		[DataRow("TestFiles/Producers/expected1.ts", "TestFiles/Producers/testinput1.cs")]
		[DataRow("TestFiles/Producers/expected2.ts", "TestFiles/Producers/testinput1.cs", "TestFiles/Producers/testinput2.cs")]
		public void Can_Convert(string expectedFile, params string[] inputFiles)
		{
			// ARRANGE
			var parser = new CSharpConstParser();
			var nodes = new List<IParsedItem>();
			foreach (var inputFile in inputFiles)
				nodes.AddRange(parser.ParseFile(inputFile));
			var merger = new ParsedItemMerger();
			var roots = merger.MergeFromRoots(nodes);

			var producer = new TypeScriptProducer();

			// ACT
			var result = producer.Produce(roots);

			// ASSERT
			Assert.AreEqual(1, result.Count);
			Assert.AreEqual(File.ReadAllText(expectedFile), result[0].Content);
		}
	}
}
