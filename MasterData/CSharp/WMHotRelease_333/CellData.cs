using UnityEngine;

public class CellData
{
	public Vector2Int KitSize;

	public Vector2Int Position;

	public bool IsUsed;

	public CellData(Vector2Int kitSize, Vector2Int position)
	{
		KitSize = kitSize;
		Position = position;
		IsUsed = false;
	}

	public CellData(Vector2Int position)
	{
		Position = position;
		IsUsed = false;
	}

	public Vector2Int GetPosToKitCenter()
	{
		Vector2Int kitSize = KitSize;
		Vector2Int position = Position;
		Vector2Int vector2Int = new Vector2Int(kitSize.x / 2, kitSize.y / 2);
		return position - vector2Int;
	}
}
