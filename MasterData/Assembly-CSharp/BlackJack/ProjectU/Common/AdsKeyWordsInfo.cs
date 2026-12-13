using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class AdsKeyWordsInfo
{
	private List<string> _0024ox;

	public AdsKeyWordsInfo()
	{
		_0024ox = new List<string>();
	}

	public AdsKeyWordsInfo(List<string> _1)
	{
		_0024ox = new List<string>(_1.Capacity);
		_0024ox.AddRange(_1);
	}

	public IEnumerable<string> _0024tcb()
	{
		return _0024ox;
	}
}
