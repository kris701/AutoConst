using AutoConst.Models.Parser;
using AutoConst.Parsers;
using AutoConst.Producers;

namespace AutoConst.Tests.Producers
{
	[TestClass]
	public class CSharpProducerTests
	{
		[TestMethod]
		[DataRow("TestFiles/Producers/expected1.cs", "TestFiles/Producers/testinput1.cs")]
		[DataRow("TestFiles/Producers/expected2.cs", "TestFiles/Producers/testinput1.cs", "TestFiles/Producers/testinput2.cs")]
		public void Can_Convert(string expectedFile, params string[] inputFiles)
		{
			// ARRANGE
			var parser = new CSharpConstParser();
			var nodes = new List<IParsedItem>();
			foreach (var inputFile in inputFiles)
				nodes.AddRange(parser.ParseFile(inputFile));
			var merger = new ParsedItemMerger();
			var roots = merger.MergeFromRoots(nodes);

			var producer = new CSharpProducer();

			// ACT
			var result = producer.Produce(roots);

			// ASSERT
			Assert.AreEqual(1, result.Count);
			Assert.AreEqual(File.ReadAllText(expectedFile), result[0].Content);
		}
	}
}
