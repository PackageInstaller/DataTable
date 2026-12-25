using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CondBufProvider : IBufProvider
{
	private readonly int _0024fw;

	public CondBufProvider(int p1)
	{
		_0024fw = p1;
	}

	public BufSrcType _0024joC()
	{
		return BufSrcType.CondBuf;
	}

	public IEnumerable<int> _0024JoC()
	{
		yield return _0024fw;
	}
}
