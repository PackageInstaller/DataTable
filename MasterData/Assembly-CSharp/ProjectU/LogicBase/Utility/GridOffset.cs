using System;
using System.Runtime.CompilerServices;

namespace ProjectU.LogicBase.Utility;

public class GridOffset
{
	public static int WidthMax;

	private static readonly GridOffset[,] _0024Ff;

	[CompilerGenerated]
	private int _0024gf;

	[CompilerGenerated]
	private int _0024Gf;

	public int X
	{
		[CompilerGenerated]
		get
		{
			return _0024gf;
		}
		[CompilerGenerated]
		private set
		{
			_0024gf = value;
		}
	}

	public int Y
	{
		[CompilerGenerated]
		get
		{
			return _0024Gf;
		}
		[CompilerGenerated]
		private set
		{
			_0024Gf = value;
		}
	}

	static GridOffset()
	{
		WidthMax = 50;
		_0024Ff = new GridOffset[WidthMax * 2 + 1, WidthMax * 2 + 1];
		for (int i = -WidthMax; i <= WidthMax; i++)
		{
			for (int j = -WidthMax; j <= WidthMax; j++)
			{
				_0024Ff[i + WidthMax, j + WidthMax] = new GridOffset(i, j);
			}
		}
	}

	public static GridOffset _0024bf(int _1, int _1)
	{
		if (_1 < -WidthMax || _1 > WidthMax || _1 < -WidthMax || _1 > WidthMax)
		{
			throw new Exception($"GridOffset is overflow x:{_1} y:{_1}");
		}
		return _0024Ff[_1 + WidthMax, _1 + WidthMax];
	}

	protected GridOffset(int _1, int _1)
	{
		X = _1;
		Y = _1;
	}
}
