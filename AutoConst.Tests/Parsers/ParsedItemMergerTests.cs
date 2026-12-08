using AutoConst.Models.Parser;
using AutoConst.Parsers;
using AutoConst.Producers;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoConst.Tests.Parsers
{
	[TestClass]
	public class ParsedItemMergerTests
	{
		[TestMethod]
		[DataRow("TestFiles/Parsers/expected1.cs", 1, "Endpoints", "TestFiles/Parsers/input1.cs", "TestFiles/Parsers/input2.cs")]
		[DataRow("TestFiles/Parsers/expected2.cs", 1, "Endpoints", "TestFiles/Parsers/input3.cs", "TestFiles/Parsers/input4.cs")]
		public void Can_Merge(string expectedFile, int expectedRoots, string expectedRootName, params string[] inputFiles)
		{
			// ARRANGE
			var parser = new CSharpConstParser();
			var nodes = new List<IParsedItem>();
			foreach (var inputFile in inputFiles)
				nodes.AddRange(parser.ParseFile(inputFile));
			var merger = new ParsedItemMerger();

			// ACT
			var roots = merger.MergeFromRoots(nodes);

			// ASSERT
			Assert.HasCount(expectedRoots, roots);
			Assert.AreEqual(expectedRootName, roots[0].Name);

			var producer = new CSharpProducer();
			var rootContent = producer.Produce(roots)[0].Content;
			Assert.AreEqual(File.ReadAllText(expectedFile), rootContent);
		}
	}
}
