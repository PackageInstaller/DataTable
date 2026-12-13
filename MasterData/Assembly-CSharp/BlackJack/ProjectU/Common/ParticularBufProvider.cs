using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ParticularBufProvider : IBufProvider, IGetIdentity
{
	private int _0024xV;

	private BufSrcType _0024XV;

	private int _0024yV;

	private Grid2D _0024YV;

	public ParticularBufProvider(ParticularBufInfo _1)
	{
		_0024xV = _1.CharId;
		_0024XV = _1.BufSrcType;
		_0024yV = _1.BufId;
		_0024YV = _1.Pos;
	}

	public BufSrcType _0024oIC()
	{
		return _0024XV;
	}

	public IEnumerable<int> _0024OIC()
	{
		return new int[1] { _0024yV };
	}

	public int _0024RzA()
	{
		return _0024xV;
	}

	public Grid2D _0024szA()
	{
		return _0024YV;
	}

	public int _0024NXC()
	{
		return _0024SzA(_0024xV, _0024yV);
	}

	public static int _0024SzA(int _1, int _1)
	{
		return _1 | _1;
	}
}
