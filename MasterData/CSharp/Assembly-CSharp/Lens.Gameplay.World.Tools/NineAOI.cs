using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.World.Tools;

public class NineAOI
{
	private static int threshold = 1000;

	public int size;

	public int width;

	public int height;

	private Vector2 horizontal = new Vector2(float.PositiveInfinity, float.NegativeInfinity);

	private Vector2 vertical = new Vector2(float.PositiveInfinity, float.NegativeInfinity);

	public Dictionary<int, NineNode> nodeDic = new Dictionary<int, NineNode>();

	public NineAOI(List<Transform> transList, int size)
	{
		this.size = size;
		foreach (Transform trans in transList)
		{
			InsertNode(trans);
		}
		if (transList.Count > 0)
		{
			width = (int)(horizontal.y - horizontal.x + 1f);
			height = (int)(vertical.y - vertical.x + 1f);
		}
	}

	public NineNode InsertNode(Transform trans)
	{
		int num = Mathf.FloorToInt(trans.position.x / (float)size);
		int num2 = Mathf.FloorToInt(trans.position.z / (float)size);
		int gridID = GetGridID(num, num2);
		if (!nodeDic.TryGetValue(gridID, out var value))
		{
			value = new NineNode(gridID)
			{
				pos = new Vector3(num, 0f, num2)
			};
			nodeDic.Add(gridID, value);
		}
		value.transList.Add(trans);
		if ((float)num > horizontal.y)
		{
			horizontal.y = num;
		}
		if ((float)num < horizontal.x)
		{
			horizontal.x = num;
		}
		if ((float)num2 > vertical.y)
		{
			vertical.y = num2;
		}
		if ((float)num2 < vertical.x)
		{
			vertical.x = num2;
		}
		return value;
	}

	public List<int> GetGridByTransBounds(Transform trans)
	{
		List<int> result = new List<int>();
		_ = (bool)trans.GetComponent<Mesh>();
		return result;
	}

	public int GetGridByPosition(Vector3 pos)
	{
		return GetGridByPosition(pos, size);
	}

	public static int GetGridByPosition(Vector3 pos, int size)
	{
		int x = Mathf.FloorToInt(pos.x / (float)size);
		int y = Mathf.FloorToInt(pos.z / (float)size);
		return GetGridID(x, y);
	}

	public static int GetGridID(int x, int y)
	{
		return (y + 500) * threshold + (x + 500);
	}

	public static Vector2Int GetGridPos(int id)
	{
		int num = id % threshold;
		int num2 = id / threshold;
		return new Vector2Int(num - 500, num2 - 500);
	}

	public Bounds GetRealBound(List<Transform> transList)
	{
		Bounds result = default;
		if (transList.Count > 0)
		{
			Transform transform = transList.get_Item(0);
			result.SetMinMax(transform.position, transform.position);
			for (int i = 1; i < transList.Count; i++)
			{
				Vector3 position = transList.get_Item(i).position;
				Vector3 min = result.min;
				Vector3 max = result.max;
				if (min.x > position.x)
				{
					min.x = position.x;
				}
				else if (max.x < position.x)
				{
					max.x = position.x;
				}
				if (min.y > position.y)
				{
					min.y = position.y;
				}
				else if (max.y < position.y)
				{
					max.y = position.y;
				}
				if (min.z > position.z)
				{
					min.z = position.z;
				}
				else if (max.z < position.z)
				{
					max.z = position.z;
				}
				result.SetMinMax(min, max);
			}
		}
		return result;
	}
}
