using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class UScreen
{
	private static int _0024LwA = -1;

	private static int _0024mwA = -1;

	public static int Width
	{
		get
		{
			if (_0024LwA <= 0)
			{
				return Screen.width;
			}
			return _0024LwA;
		}
	}

	public static int Height
	{
		get
		{
			if (_0024mwA <= 0)
			{
				return Screen.height;
			}
			return _0024mwA;
		}
	}

	public static void _0024Bpb(int _1, int _1)
	{
		_0024LwA = _1;
		_0024mwA = _1;
	}
}
