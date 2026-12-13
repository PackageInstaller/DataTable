using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class UScreen
{
	private static int _0024CyA = -1;

	private static int _0024dyA = -1;

	public static int Width
	{
		get
		{
			if (_0024CyA <= 0)
			{
				return Screen.width;
			}
			return _0024CyA;
		}
	}

	public static int Height
	{
		get
		{
			if (_0024dyA <= 0)
			{
				return Screen.height;
			}
			return _0024dyA;
		}
	}

	public static void _0024fpb(int _1, int _1)
	{
		_0024CyA = _1;
		_0024dyA = _1;
	}
}
