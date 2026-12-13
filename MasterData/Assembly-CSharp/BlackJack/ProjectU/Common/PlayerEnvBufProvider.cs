using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PlayerEnvBufProvider : IBufProvider
{
	private readonly BufSrcType _0024ZV;

	private readonly List<int> _0024aw = new List<int>();

	public PlayerEnvBufProvider(BufSrcType _1, int _1)
	{
		_0024ZV = _1;
		_0024aw.Add(_1);
	}

	public BufSrcType _0024oIC()
	{
		return _0024ZV;
	}

	public IEnumerable<int> _0024OIC()
	{
		return _0024aw;
	}
}
