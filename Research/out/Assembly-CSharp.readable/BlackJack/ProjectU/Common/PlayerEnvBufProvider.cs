using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PlayerEnvBufProvider : IBufProvider
{
	private readonly BufSrcType _0024tw;

	private readonly List<int> _0024Tw = new List<int>();

	public PlayerEnvBufProvider(BufSrcType p1, int p2)
	{
		_0024tw = p1;
		_0024Tw.Add(p2);
	}

	public BufSrcType _0024joC()
	{
		return _0024tw;
	}

	public IEnumerable<int> _0024JoC()
	{
		return _0024Tw;
	}
}
