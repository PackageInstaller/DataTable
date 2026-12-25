using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class AdsKeyWordsInfo
{
	private List<string> _0024EX;

	public AdsKeyWordsInfo()
	{
		_0024EX = new List<string>();
	}

	public AdsKeyWordsInfo(List<string> p1)
	{
		_0024EX = new List<string>(p1.Capacity);
		_0024EX.AddRange(p1);
	}

	public IEnumerable<string> _0024yCb()
	{
		return _0024EX;
	}
}
