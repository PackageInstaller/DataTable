using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class HomeLandUtils
{
	public static Vector2Int GetMeshPos(Vector3 targetPos)
	{
		float unitSize = HomelandConstant.UnitSize;
		int x = Mathf.RoundToInt(targetPos.x / unitSize);
		int y = Mathf.RoundToInt(targetPos.z / unitSize);
		return new Vector2Int(x, y);
	}

	public static Vector2Int GetEntityDataPos(Vector2 targetPos, HomeLandEntityData entityData)
	{
		float unitSize = HomelandConstant.UnitSize;
		(int width, int height) rotatedEntitySize = GetRotatedEntitySize(entityData.size.x, entityData.size.y, entityData.direction);
		float x = (float)rotatedEntitySize.width * unitSize / 2f;
		float y = (float)rotatedEntitySize.height * unitSize / 2f;
		Vector2 vector = targetPos - new Vector2(x, y);
		int x2 = Mathf.RoundToInt(vector.x / unitSize);
		int y2 = Mathf.RoundToInt(vector.y / unitSize);
		return new Vector2Int(x2, y2);
	}

	public static (int width, int height) GetRotatedEntitySize(int originalWidth, int originalHeight, HomeLandEntityDirection direction)
	{
		if (direction == HomeLandEntityDirection.Right || direction == HomeLandEntityDirection.Left)
		{
			return (width: originalHeight, height: originalWidth);
		}
		return (width: originalWidth, height: originalHeight);
	}

	public static Quaternion GetDirEulerQuaternion(HomeLandEntityDirection direction)
	{
		return direction switch
		{
			HomeLandEntityDirection.Up => Quaternion.identity, 
			HomeLandEntityDirection.Right => Quaternion.Euler(0f, 90f, 0f), 
			HomeLandEntityDirection.Down => Quaternion.Euler(0f, 180f, 0f), 
			HomeLandEntityDirection.Left => Quaternion.Euler(0f, 270f, 0f), 
			_ => Quaternion.identity, 
		};
	}

	public static bool CheckWorldPosValid(Vector3 worldPos)
	{
		if (worldPos.x >= 0f && worldPos.x < HomelandConstant.Width && worldPos.z >= 0f)
		{
			return worldPos.z < HomelandConstant.Length;
		}
		return false;
	}

	public static Vector2Int RotatePointAroundPivot(Vector2Int originalPoint, Vector2 pivotPoint)
	{
		float num = (float)originalPoint.x - pivotPoint.x;
		float num2 = (float)originalPoint.y - pivotPoint.y;
		return new Vector2Int(Mathf.RoundToInt(pivotPoint.x + num2), Mathf.RoundToInt(pivotPoint.y - num));
	}

	public static Vector3 GridToWorld(Vector2Int gridPos, float posY = 0f)
	{
		float unitSize = HomelandConstant.UnitSize;
		return new Vector3((float)gridPos.x * unitSize + HomelandConstant.HalfUnitSize, posY, (float)gridPos.y * unitSize + HomelandConstant.HalfUnitSize);
	}

	public static Vector3 GridToWorld(int x, int z, float posY = 0f)
	{
		float unitSize = HomelandConstant.UnitSize;
		return new Vector3((float)x * unitSize + HomelandConstant.HalfUnitSize, posY, (float)z * unitSize + HomelandConstant.HalfUnitSize);
	}

	public static Vector2Int WorldToGrid(Vector3 worldPos)
	{
		float unitSize = HomelandConstant.UnitSize;
		int x = Mathf.RoundToInt((worldPos.x - HomelandConstant.HalfUnitSize) / unitSize);
		int y = Mathf.RoundToInt((worldPos.z - HomelandConstant.HalfUnitSize) / unitSize);
		return new Vector2Int(x, y);
	}

	public static Vector2Int FindNearestPoint(int floor, Vector3 worldPos)
	{
		Vector2Int vector2Int = WorldToGrid(worldPos);
		if (Singleton<HomeLandModule>.Instance.mapCtrl.IsCellWalkable(floor, vector2Int.x, vector2Int.y))
		{
			return vector2Int;
		}
		return FindNearestPoint(floor, vector2Int);
	}

	public static Vector2Int FindNearestPoint(int floor, Vector2Int origin)
	{
		int num = 5;
		Vector2Int zero = Vector2Int.zero;
		for (int i = 0; i <= num; i++)
		{
			for (int j = -i; j <= i; j++)
			{
				int y = origin.y + i;
				int y2 = origin.y - i;
				if (j != -i && j != i)
				{
					zero.x = origin.x + j;
					zero.y = y;
					if (Singleton<HomeLandModule>.Instance.mapCtrl.IsCellWalkable(floor, zero.x, zero.y))
					{
						return zero;
					}
					zero.x = origin.x + j;
					zero.y = y2;
					if (Singleton<HomeLandModule>.Instance.mapCtrl.IsCellWalkable(floor, zero.x, zero.y))
					{
						return zero;
					}
				}
				if (i > 0)
				{
					zero.x = origin.x - i;
					zero.y = origin.y + j;
					if (Singleton<HomeLandModule>.Instance.mapCtrl.IsCellWalkable(floor, zero.x, zero.y))
					{
						return zero;
					}
					zero.x = origin.x + i;
					zero.y = origin.y + j;
					if (Singleton<HomeLandModule>.Instance.mapCtrl.IsCellWalkable(floor, zero.x, zero.y))
					{
						return zero;
					}
				}
			}
		}
		return HomelandConstant.CantTriggerPos;
	}

	public static Vector2Int GetRandomCanArrivePoint(int floor)
	{
		HomeLandModule instance = Singleton<HomeLandModule>.Instance;
		if (instance == null)
		{
			return HomelandConstant.CantTriggerPos;
		}
		for (int i = 0; i < 100; i++)
		{
			int x = Random.Range(0, HomelandConstant.RowCount);
			int y = Random.Range(0, HomelandConstant.ColumnCount);
			if (instance.mapCtrl.IsCellWalkable(floor, x, y))
			{
				return new Vector2Int(x, y);
			}
		}
		return HomelandConstant.CantTriggerPos;
	}
}
