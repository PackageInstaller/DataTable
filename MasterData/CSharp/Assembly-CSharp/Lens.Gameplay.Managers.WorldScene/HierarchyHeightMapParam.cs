using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class HierarchyHeightMapParam : ScriptableObject
{
	public List<string> mapNames;

	public List<Bounds> sceneBounds;

	public List<float> cellSize;

	public List<float> areaEdgeCellCount;

	[NonSerialized]
	public int[] areaIds = new int[4];

	private readonly float _transitionDistance = 111f;

	public int TryGetPositionAreaId(string sceneName, Vector3 tracePosition)
	{
		int num = mapNames.IndexOf(sceneName);
		if (num == -1)
		{
			return -1;
		}
		if (!sceneBounds.get_Item(num).Contains(tracePosition))
		{
			return -1;
		}
		tracePosition.y = 0f;
		float num2 = cellSize.get_Item(num) * areaEdgeCellCount.get_Item(num);
		Vector3 vector = sceneBounds.get_Item(num).center - sceneBounds.get_Item(num).size / 2f;
		Vector3 vector2 = tracePosition - vector;
		int num3 = (int)(vector2.x / num2);
		int num4 = (int)(vector2.z / num2);
		return num3 + num4 * 100000;
	}

	public (int, int[]) TryGetAreaId(string sceneName, Vector3 tracePosition)
	{
		areaIds[0] = -1;
		areaIds[1] = -1;
		areaIds[2] = -1;
		areaIds[3] = -1;
		int num = mapNames.IndexOf(sceneName);
		if (num == -1)
		{
			return (-1, areaIds);
		}
		Bounds bounds = sceneBounds.get_Item(num);
		if (!bounds.Contains(tracePosition))
		{
			return (-1, areaIds);
		}
		tracePosition.y = 0f;
		float num2 = cellSize.get_Item(num) * areaEdgeCellCount.get_Item(num);
		Vector3 vector = sceneBounds.get_Item(num).center - sceneBounds.get_Item(num).size / 2f;
		Vector3 vector2 = tracePosition - vector;
		int num3 = (int)(vector2.x / num2);
		int num4 = (int)(vector2.z / num2);
		Vector3 vector3 = new Vector3((float)num3 * num2 + 64f, 0f, (float)num4 * num2 + 64f) + vector;
		int num5 = 0;
		for (int i = -1; i < 2; i++)
		{
			for (int j = -1; j < 2; j++)
			{
				int num6 = num3 + j;
				int num7 = num4 + i;
				Vector3 b = vector3 + new Vector3((float)j * num2, 0f, (float)i * num2);
				b.y = 0f;
				if (!(b.x < bounds.min.x) && !(b.x > bounds.max.x) && !(b.z < bounds.min.z) && !(b.z > bounds.max.z) && Vector3.Distance(tracePosition, b) < _transitionDistance)
				{
					areaIds[num5] = num6 + num7 * 100000;
					num5++;
				}
			}
		}
		return (num3 + num4 * 100000, areaIds);
	}
}
