using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public static class FootstepRetileMapper
{
	public static IEnumerable<Vector2Int> GetBaseBlockCoord(Vector2Int coord, Vector2Int rtSize, Vector2Int baseSize)
	{
		int scaleX = rtSize.x / baseSize.x;
		int scaleY = rtSize.y / baseSize.y;
		for (int x = 0; x < scaleX; x++)
		{
			for (int y = 0; y < scaleY; y++)
			{
				int x2 = coord.x * scaleX + x;
				int y2 = coord.y * scaleY + y;
				yield return new Vector2Int(x2, y2);
			}
		}
	}

	public static IEnumerable<int> GetBaseBlockId(Vector2Int coord, Vector2Int rtSize, Vector2Int baseSize)
	{
		foreach (Vector2Int item in GetBaseBlockCoord(coord, rtSize, baseSize))
		{
			yield return FootstepAreaConstants.GetBlockID(item);
		}
	}
}
