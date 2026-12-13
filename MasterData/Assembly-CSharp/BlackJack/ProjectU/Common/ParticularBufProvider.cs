using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ParticularBufProvider : IBufProvider, IGetIdentity
{
	private int _0024aw;

	private BufSrcType _0024Aw;

	private int _0024bw;

	private Grid2D _0024Bw;

	public ParticularBufProvider(ParticularBufInfo _1)
	{
		_0024aw = _1.CharId;
		_0024Aw = _1.BufSrcType;
		_0024bw = _1.BufId;
		_0024Bw = _1.Pos;
	}

	public BufSrcType _0024KnC()
	{
		return _0024Aw;
	}

	public IEnumerable<int> _0024lnC()
	{
		return new int[1] { _0024bw };
	}

	public int _0024tzA()
	{
		return _0024aw;
	}

	public Grid2D _0024TzA()
	{
		return _0024Bw;
	}

	public int _0024Pcd()
	{
		return _0024uzA(_0024aw, _0024bw);
	}

	public static int _0024uzA(int _1, int _1)
	{
		return _1 | _1;
	}
}
