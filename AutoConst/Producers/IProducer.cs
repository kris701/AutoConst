using AutoConst.Models;
using AutoConst.Models.Parser;

namespace AutoConst.Producers
{
	/// <summary>
	/// Interface for producing files from parsed content
	/// </summary>
	public interface IProducer
	{
		/// <summary>
		/// Name of the parser
		/// </summary>
		public string Name { get; }
		/// <summary>
		/// File extension of the parser
		/// </summary>
		public string Extension { get; }
		/// <summary>
		/// Produce files from a list of parsed content
		/// </summary>
		/// <param name="items"></param>
		/// <returns></returns>
		public List<ResultFile> Produce(List<ParsedBranch> items);
	}
}
