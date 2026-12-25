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

	public static GridOffset _0024Bf(int p1, int p2)
	{
		if (p1 < -WidthMax || p1 > WidthMax || p2 < -WidthMax || p2 > WidthMax)
		{
			throw new Exception($"GridOffset is overflow x:{p1} y:{p2}");
		}
		return _0024Ff[p1 + WidthMax, p2 + WidthMax];
	}

	protected GridOffset(int p1, int p2)
	{
		X = p1;
		Y = p2;
	}
}
