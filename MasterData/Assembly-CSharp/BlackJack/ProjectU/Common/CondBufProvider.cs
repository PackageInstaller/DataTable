using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class CondBufProvider : IBufProvider
{
	private readonly int _0024LV;

	public CondBufProvider(int _1)
	{
		_0024LV = _1;
	}

	public BufSrcType _0024oIC()
	{
		return BufSrcType.CondBuf;
	}

	public IEnumerable<int> _0024OIC()
	{
		yield return _0024LV;
	}
}
