namespace AutoConst.Models
{
	/// <summary>
	/// A resulting file to write
	/// </summary>
	public class ResultFile
	{
		/// <summary>
		/// Name of the file (without extension)
		/// </summary>
		public string Name { get; set; }
		/// <summary>
		/// Content of the file
		/// </summary>
		public string Content { get; set; }

		/// <summary>
		/// Main constructor
		/// </summary>
		/// <param name="name"></param>
		/// <param name="content"></param>
		public ResultFile(string name, string content)
		{
			Name = name;
			Content = content;
		}
	}
}
