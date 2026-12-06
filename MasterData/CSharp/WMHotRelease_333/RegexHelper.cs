using System.Collections.Generic;
using System.Text.RegularExpressions;

public class RegexHelper
{
	public static List<string> GetNumbers(string text)
	{
		List<string> list = new List<string>();
		MatchCollection matchCollection = Regex.Matches(text, "\\d+");
		foreach (Match item in matchCollection)
		{
			list.Add(item.Value);
		}
		return list;
	}
}
