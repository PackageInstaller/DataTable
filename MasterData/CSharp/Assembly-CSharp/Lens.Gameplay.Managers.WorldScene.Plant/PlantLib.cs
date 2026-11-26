using System;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public static class PlantLib
{
	public static bool IsTeleportation(Vector2Int oldCameraPos, Vector2Int newCameraPos)
	{
		if (Mathf.Abs(oldCameraPos.x - newCameraPos.x) >= PlantConstants.LOAD_RANGE || Mathf.Abs(oldCameraPos.y - newCameraPos.y) >= PlantConstants.LOAD_RANGE)
		{
			return true;
		}
		return false;
	}

	public static bool IsFullReload(Vector2Int oldCameraPos, Vector2Int newCameraPos)
	{
		int num = (PlantConstants.LOAD_RANGE + 1) * 2 + 1;
		if (Mathf.Abs(oldCameraPos.x - newCameraPos.x) >= num || Mathf.Abs(oldCameraPos.y - newCameraPos.y) >= num)
		{
			return true;
		}
		return false;
	}

	public static bool InNeeded(Vector2Int oldCameraPos, Vector2Int newCameraPos)
	{
		if (Mathf.Abs(oldCameraPos.x - newCameraPos.x) <= PlantConstants.LOAD_RANGE || Mathf.Abs(oldCameraPos.y - newCameraPos.y) <= PlantConstants.LOAD_RANGE)
		{
			return true;
		}
		return false;
	}

	public static bool CameraChangeLargely(Vector3 oldCamPos, Vector3 newCamPos, Quaternion oldCamRot, Quaternion newCamRot, float deltaTime)
	{
		if (Vector3.Distance(oldCamPos, newCamPos) / deltaTime > PlantConstants.positionThreshold || Quaternion.Angle(oldCamRot, newCamRot) / deltaTime > PlantConstants.rotationThreshold)
		{
			return true;
		}
		return false;
	}

	public static Vector2Int ToCellPos(Vector3 position)
	{
		return new Vector2Int
		{
			x = Mathf.FloorToInt(position.x / (float)PlantConstants.CELL_SIZE),
			y = Mathf.FloorToInt(position.z / (float)PlantConstants.CELL_SIZE)
		};
	}

	public static Vector2Int ToCullingPos(Vector3 position)
	{
		return new Vector2Int
		{
			x = Mathf.FloorToInt(position.x / (float)PlantConstants.CULLING_SIZE),
			y = Mathf.FloorToInt(position.z / (float)PlantConstants.CULLING_SIZE)
		};
	}

	public static Vector2Int CullingPosToCellPos(Vector2Int position)
	{
		int num = PlantConstants.CELL_SIZE / PlantConstants.CULLING_SIZE;
		return new Vector2Int
		{
			x = Mathf.FloorToInt(position.x / num),
			y = Mathf.FloorToInt(position.y / num)
		};
	}

	public static Vector3 ToGridCenter(Vector2Int gridPos)
	{
		return new Vector3
		{
			x = (float)(gridPos.x * PlantConstants.CELL_SIZE) + (float)PlantConstants.CELL_SIZE * 0.5f,
			z = (float)(gridPos.y * PlantConstants.CELL_SIZE) + (float)PlantConstants.CELL_SIZE * 0.5f
		};
	}

	public static Vector3 ToCullingGridCenter(int2 gridPos)
	{
		return new Vector3
		{
			x = (float)(gridPos.x * PlantConstants.CULLING_SIZE) + (float)PlantConstants.CULLING_SIZE * 0.5f,
			z = (float)(gridPos.y * PlantConstants.CULLING_SIZE) + (float)PlantConstants.CULLING_SIZE * 0.5f
		};
	}

	public static float GetLODDistance(float size, float rate)
	{
		rate = ((rate <= 0f) ? 0.001f : rate);
		return size / rate / Mathf.Tan(MathF.PI / 6f);
	}

	public static float GetSize(Vector3 scale)
	{
		return Mathf.Max(scale.x, scale.y, scale.z);
	}
}
