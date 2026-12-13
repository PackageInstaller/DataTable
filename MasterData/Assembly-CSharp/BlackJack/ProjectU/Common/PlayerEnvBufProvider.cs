using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PlayerEnvBufProvider : IBufProvider
{
	private readonly BufSrcType _0024Cw;

	private readonly List<int> _0024dw = new List<int>();

	public PlayerEnvBufProvider(BufSrcType _1, int _1)
	{
		_0024Cw = _1;
		_0024dw.Add(_1);
	}

	public BufSrcType _0024KnC()
	{
		return _0024Cw;
	}

	public IEnumerable<int> _0024lnC()
	{
		return _0024dw;
	}
}
