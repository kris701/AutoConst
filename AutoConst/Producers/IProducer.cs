using AutoConst.Models;
using AutoConst.Models.Parser;

namespace AutoConst.Producers
{
	public interface IProducer
	{
		public string Name { get; }
		public string Extension { get; }
		public List<ResultFile> Produce(List<ParsedBranch> items);
	}
}
