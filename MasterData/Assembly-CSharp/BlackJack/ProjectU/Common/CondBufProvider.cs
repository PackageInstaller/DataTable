using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CondBufProvider : IBufProvider
{
	private readonly int _0024OV;

	public CondBufProvider(int _1)
	{
		_0024OV = _1;
	}

	public BufSrcType _0024KnC()
	{
		return BufSrcType.CondBuf;
	}

	public IEnumerable<int> _0024lnC()
	{
		yield return _0024OV;
	}
}
