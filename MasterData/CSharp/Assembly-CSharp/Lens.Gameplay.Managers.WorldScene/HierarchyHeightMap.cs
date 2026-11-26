using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[CreateAssetMenu]
[PreferBinarySerialization]
public class HierarchyHeightMap : ScriptableObject
{
	public int areaX;

	public int areaZ;

	public Bounds[] bounds;

	public Vector4[] areaRange;

	public Vector2[] heightMapRanges;

	public string[] texPath;

	[SerializeField]
	public HeightPoints[] heightPoints;

	public float[] altitudeLimits;

	[NonSerialized]
	public bool active;

	public void GetPositionCellHeight(Vector3 position, out float height, out float waterDepth)
	{
		height = float.MinValue;
		waterDepth = float.MinValue;
		float num = position.x - bounds[0].min.x;
		float num2 = position.z - bounds[0].min.z;
		int num3 = Mathf.FloorToInt(num / 0.25f);
		int num4 = Mathf.FloorToInt(num2 / 0.25f) * 512 + num3;
		if (heightPoints.Length == 0 || heightPoints[0].heights.Count <= num4 || num4 < 0)
		{
			return;
		}
		int height2 = GetHeight(position, ref height, num4);
		if (position.y > height)
		{
			for (int i = 0; i < heightPoints.Length; i++)
			{
				if (heightPoints[i].waters.get_Item(num4) == 1 && i <= height2)
				{
					waterDepth = heightPoints[i].heights.get_Item(num4) - height;
					break;
				}
			}
			return;
		}
		for (int num5 = heightPoints.Length - 1; num5 >= 0; num5--)
		{
			if (heightPoints[num5].waters.get_Item(num4) == 1 && num5 <= height2)
			{
				waterDepth = heightPoints[num5].heights.get_Item(num4) - height;
				break;
			}
		}
	}

	public float GetAltitudeLimit(Vector3 position)
	{
		float num = position.x - bounds[0].min.x;
		float num2 = position.z - bounds[0].min.z;
		int num3 = Mathf.FloorToInt(num / 0.25f);
		int num4 = Mathf.FloorToInt(num2 / 0.25f) * 512 + num3;
		if (heightPoints.Length == 0 || heightPoints[0].heights.Count <= num4 || num4 < 0)
		{
			return float.MinValue;
		}
		if (altitudeLimits != null && altitudeLimits.Length > num4)
		{
			return altitudeLimits[num4];
		}
		return float.MinValue;
	}

	private int GetHeight(Vector3 position, ref float height, int heightDataIndex)
	{
		float num = float.MaxValue;
		int num2 = -1;
		float num3 = float.MinValue;
		int result = -1;
		bool flag = false;
		for (int i = 0; i < this.heightPoints.Length; i++)
		{
			HeightPoints heightPoints = this.heightPoints[i];
			if (heightDataIndex < 0 || heightDataIndex >= heightPoints.heights.Count)
			{
				continue;
			}
			float num4 = heightPoints.heights.get_Item(heightDataIndex);
			if (this.heightPoints[i].waters.get_Item(heightDataIndex) != 1 && num4 != -2000f)
			{
				if (Math.Abs(num4 - position.y) < Math.Abs(num - position.y))
				{
					num = num4;
					num2 = i;
				}
				if ((double)num4 < (double)position.y + 0.5 && (num3 == float.MinValue || Math.Abs(num4 - position.y) < Math.Abs(num3 - position.y)))
				{
					num3 = num4;
					flag = true;
					result = num2;
				}
			}
		}
		if (flag)
		{
			height = num3;
			return result;
		}
		if (num != float.MaxValue)
		{
			height = num;
			return num2;
		}
		height = float.MinValue;
		return -1;
	}

	private int GetHeight2(Vector3 position, ref float height, int heightDataIndex)
	{
		int result = -1;
		float num = 0f;
		for (int num2 = heightPoints.Length - 1; num2 >= 0; num2--)
		{
			float num3 = heightPoints[num2].heights.get_Item(heightDataIndex);
			if (!(Math.Abs(num3 - -2000f) < float.Epsilon))
			{
				if (Math.Abs(height - float.MinValue) < float.Epsilon)
				{
					height = num3;
					num = position.y - num3;
				}
				else
				{
					float num4 = position.y - num3;
					if (num > num4)
					{
						num = num4;
						height = num3;
						result = num2;
					}
				}
			}
		}
		Math.Abs(height - float.MinValue);
		_ = float.Epsilon;
		return result;
	}

	private int GetNearestAndLowestHeight(Vector3 position, ref float height, int heightDataIndex)
	{
		int result = -1;
		float num = 0f;
		for (int i = 0; i < heightPoints.Length; i++)
		{
			float num2 = heightPoints[i].heights.get_Item(heightDataIndex);
			if (position.y + 0.01f < num2)
			{
				continue;
			}
			if (Math.Abs(height - float.MinValue) < float.Epsilon)
			{
				height = num2;
				continue;
			}
			float num3 = position.y + 0.01f - num2;
			if (num > num3)
			{
				num = num3;
				height = num2;
				result = i;
			}
		}
		return result;
	}

	public float GetPositionCellHeightIgnoreWater(Vector3 position)
	{
		float height = float.MinValue;
		float num = position.x - bounds[0].min.x;
		float num2 = position.z - bounds[0].min.z;
		int num3 = Mathf.FloorToInt(num / 0.25f);
		int num4 = Mathf.FloorToInt(num2 / 0.25f) * 512 + num3;
		if (heightPoints.Length == 0 || heightPoints[0].heights.Count <= num4 || num4 < 0)
		{
			return float.MinValue;
		}
		GetHeight(position, ref height, num4);
		return height;
	}

	public void GetPositionNearQuadCellHeight(Vector3 position, ref Vector3[] heights)
	{
		float num = position.x - bounds[0].min.x;
		float num2 = position.z - bounds[0].min.z;
		int num3 = Mathf.FloorToInt(num / 0.25f);
		int num4 = Mathf.FloorToInt(num2 / 0.25f);
		int heightDataIndex = num4 * 512 + num3;
		int num5 = 12;
		heights[num5].y = position.y;
		heights[num5].x = bounds[0].min.x + (float)num3 * 0.25f;
		heights[num5].z = bounds[0].min.z + (float)num4 * 0.25f;
		float height = float.MinValue;
		GetHeight(position, ref height, heightDataIndex);
		heights[num5].y = height;
		for (int i = -2; i <= 2; i++)
		{
			for (int j = -2; j <= 2; j++)
			{
				if (j != 0 || i != 0)
				{
					int num6 = (num4 + i) * 512 + (num3 + j);
					if (heightPoints[0].heights.Count > num6 && num6 >= 0)
					{
						int num7 = (2 + i) * 5 + (2 + j);
						heights[num7].y = position.y;
						heights[num7].x = bounds[0].min.x + (float)(num3 + j) * 0.25f;
						heights[num7].z = bounds[0].min.z + (float)(num4 + i) * 0.25f;
						height = float.MinValue;
						GetHeight(position, ref height, num6);
						heights[num7].y = height;
					}
				}
			}
		}
	}
}
