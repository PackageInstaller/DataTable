using System.IO;
using System.Text.RegularExpressions;

namespace Runner;

public sealed class GlobAssetFilter : IAssetFilter
{
	private readonly Regex _regex;

	public GlobAssetFilter(params string[] patterns)
	{
		_regex = new Regex("^(" + GlobToRegex((patterns == null || patterns.Length == 0) ? "*" : string.Join("|", patterns)) + ")$", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}

	public bool Match(string path)
	{
		string fileName = Path.GetFileName(path);
		return _regex.IsMatch(fileName);
	}

	private static string GlobToRegex(string pattern)
	{
		string[] array = pattern.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string text = Regex.Escape(array[i]).Replace("\\*", ".*").Replace("\\?", ".");
			array[i] = text;
		}
		return string.Join("|", array);
	}
}
