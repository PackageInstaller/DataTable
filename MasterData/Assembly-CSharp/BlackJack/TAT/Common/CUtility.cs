using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.TAT.Common;

public class CUtility : Singleton<CUtility>
{
	public void Update()
	{
		Singleton<CTimerManager>.Instance().Update();
	}

	public void CreateTriangleGroups(List<CTriangle> p1, Vector3[] p2, ICollection<CTriangleGroup> p3, bool p4 = false)
	{
		if (p3 != null)
		{
			List<CTriangle> list = new List<CTriangle>(p1);
			while (list.Count > 0)
			{
				CTriangleGroup cTriangleGroup = new CTriangleGroup();
				cTriangleGroup.Merge(list, p2, p4);
				p3.Add(cTriangleGroup);
			}
		}
	}

	public void CreateTriangleGroups(List<int> p1, Vector3[] p2, ICollection<CTriangleGroup> p3, bool p4 = false)
	{
		List<CTriangle> list = new List<CTriangle>(p1.Count / 3);
		for (int i = 0; i < p1.Count; i += 3)
		{
			int[] p5 = new int[3]
			{
				p1.get_Item(i),
				p1.get_Item(i + 1),
				p1.get_Item(i + 2)
			};
			list.Add(new CTriangle(p5));
		}
		CreateTriangleGroups(list, p2, p3, p4);
	}
}
