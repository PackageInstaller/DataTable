using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ParticularBufProvider : IBufProvider, IGetIdentity
{
	private int _0024Qw;

	private BufSrcType _0024rw;

	private int _0024Rw;

	private Grid2D _0024sw;

	public ParticularBufProvider(ParticularBufInfo p1)
	{
		_0024Qw = p1.CharId;
		_0024rw = p1.BufSrcType;
		_0024Rw = p1.BufId;
		_0024sw = p1.Pos;
	}

	public BufSrcType _0024joC()
	{
		return _0024rw;
	}

	public IEnumerable<int> _0024JoC()
	{
		return new int[1] { _0024Rw };
	}

	public int _0024XZA()
	{
		return _0024Qw;
	}

	public Grid2D _0024yZA()
	{
		return _0024sw;
	}

	public int _0024Qdd()
	{
		return _0024YZA(_0024Qw, _0024Rw);
	}

	public static int _0024YZA(int p1, int p2)
	{
		return p1 | p2;
	}
}
