using System;
using System.Collections.Generic;
using System.Linq;

namespace SamDriver.Decal;

internal static class Square
{
	public const int CornerCount = 4;

	private static Float2[] _centeredUnitSquareCorners;

	public static Float2[] CenteredUnitSquareCorners
	{
		get
		{
			if (_centeredUnitSquareCorners == null || _centeredUnitSquareCorners.Length == 0)
			{
				_centeredUnitSquareCorners = SquareCorners().ToArray();
				if (_centeredUnitSquareCorners.Length != 4)
				{
					throw new Exception(string.Format("{0} expected to give {1} values, but gave {2}.", "SquareCorners", 4, _centeredUnitSquareCorners.Length));
				}
			}
			return _centeredUnitSquareCorners;
		}
	}

	public static IEnumerable<Float2> SquareCorners(float midX = 0f, float midY = 0f, float size = 1f)
	{
		yield return new Float2(midX - size * 0.5f, midY - size * 0.5f);
		yield return new Float2(midX + size * 0.5f, midY - size * 0.5f);
		yield return new Float2(midX + size * 0.5f, midY + size * 0.5f);
		yield return new Float2(midX - size * 0.5f, midY + size * 0.5f);
	}
}
