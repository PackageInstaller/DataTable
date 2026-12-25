using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class UScreen
{
	private static int _0024aYA = -1;

	private static int _0024AYA = -1;

	public static int Width
	{
		get
		{
			if (_0024aYA <= 0)
			{
				return Screen.width;
			}
			return _0024aYA;
		}
	}

	public static int Height
	{
		get
		{
			if (_0024AYA <= 0)
			{
				return Screen.height;
			}
			return _0024AYA;
		}
	}

	public static void _0024MPb(int p1, int p2)
	{
		_0024aYA = p1;
		_0024AYA = p2;
	}
}
