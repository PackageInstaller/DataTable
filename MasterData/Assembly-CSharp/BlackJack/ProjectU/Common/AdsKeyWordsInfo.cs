using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class AdsKeyWordsInfo
{
	private List<string> _0024lx;

	public AdsKeyWordsInfo()
	{
		_0024lx = new List<string>();
	}

	public AdsKeyWordsInfo(List<string> _1)
	{
		_0024lx = new List<string>(_1.Capacity);
		_0024lx.AddRange(_1);
	}

	public IEnumerable<string> _0024Rcb()
	{
		return _0024lx;
	}
}
