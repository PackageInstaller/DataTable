using UnityEngine;

public static class ReflectionCoordinateSystem
{
	public static Vector3 sceneBlockSize = new Vector3(64f, 0f, 64f);

	public const int low9OneMask = 1023;

	public const int low9ZeroMask = 512;

	public static readonly int[] sceneOffset9 = new int[25]
	{
		2097150, 2097151, 2097152, 2097153, 2097154, 1048574, 1048575, 1048576, 1048577, 1048578,
		-2, -1, 0, 1, 2, -1048578, -1048577, -1048576, -1048575, -1048574,
		-2097154, -2097153, -2097152, -2097151, -2097150
	};

	public static int GetBlockId(Vector3 position)
	{
		Vector3Int vector3Int = new Vector3Int(Mathf.FloorToInt(position.x / sceneBlockSize.x + 512f), 0, Mathf.FloorToInt(position.x / sceneBlockSize.x + 512f));
		return 0 | (vector3Int.x & 0x3FF) | ((vector3Int.z & 0x3FF) << 20);
	}

	public static Vector2Int GetBlockSpans(int blockId)
	{
		int x = (blockId & 0x3FF) - 512;
		int y = ((blockId >> 20) & 0x3FF) - 512;
		return new Vector2Int(x, y);
	}

	public static Vector3 GetBlockCenter(int blockId)
	{
		Vector2Int blockSpans = GetBlockSpans(blockId);
		return new Vector3(((float)blockSpans.x + 0.5f) * sceneBlockSize.x, 0f, ((float)blockSpans.y + 0.5f) * sceneBlockSize.z);
	}
}
