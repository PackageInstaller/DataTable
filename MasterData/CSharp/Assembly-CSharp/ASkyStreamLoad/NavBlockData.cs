using Pathfinding;
using UnityEngine;

namespace ASkyStreamLoad;

public static class NavBlockData
{
	public static readonly byte[] Magic = new byte[2] { 77, 74 };

	public static Vector2Int GetBlockCoordinate(RecastGraph graph, Vector3 worldPos, float blockMaxSizeX, float blockMaxSizeZ)
	{
		Vector3 vector = graph.transform.InverseTransform(worldPos);
		int x = Mathf.FloorToInt(vector.x / blockMaxSizeX);
		int y = Mathf.FloorToInt(vector.z / blockMaxSizeZ);
		return new Vector2Int(x, y);
	}

	public static Bounds ConvertCoord2WorldBounds(RecastGraph graph, Vector2Int coord, float sizeX, float sizeZ, float positionY)
	{
		Vector3 lhs = graph.transform.Transform(new Vector3((float)coord.x * sizeX, positionY, (float)coord.y * sizeZ));
		Vector3 rhs = graph.transform.Transform(new Vector3((float)coord.x * sizeX + sizeX, positionY, (float)coord.y * sizeZ + sizeZ));
		lhs.y = positionY;
		rhs.y = positionY;
		Bounds result = default;
		result.SetMinMax(Vector3.Min(lhs, rhs), Vector3.Max(lhs, rhs));
		return result;
	}

	public static Vector2Int GetBlockCoordinate(Bounds graphBounds, Vector3 pos, float blockMaxSizeX, float blockMaxSizeZ)
	{
		float num = pos.x - graphBounds.center.x;
		float num2 = pos.z - graphBounds.center.z;
		int x = Mathf.FloorToInt(num / blockMaxSizeX + 0.5f);
		int y = Mathf.FloorToInt(num2 / blockMaxSizeZ + 0.5f);
		return new Vector2Int(x, y);
	}
}
