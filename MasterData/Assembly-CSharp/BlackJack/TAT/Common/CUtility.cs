using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.TAT.Common;

public class CUtility : Singleton<CUtility>
{
	public void Update()
	{
		Singleton<CTimerManager>.Instance().Update();
	}

	public void CreateTriangleGroups(List<CTriangle> _1, Vector3[] _1, ICollection<CTriangleGroup> _1, bool _1 = false)
	{
		if (_1 != null)
		{
			List<CTriangle> list = new List<CTriangle>(_1);
			while (list.Count > 0)
			{
				CTriangleGroup cTriangleGroup = new CTriangleGroup();
				cTriangleGroup.Merge(list, _1, _1);
				_1.Add(cTriangleGroup);
			}
		}
	}

	public void CreateTriangleGroups(List<int> _1, Vector3[] _1, ICollection<CTriangleGroup> _1, bool _1 = false)
	{
		List<CTriangle> list = new List<CTriangle>(_1.Count / 3);
		for (int i = 0; i < _1.Count; i += 3)
		{
			int[] array = new int[3]
			{
				_1.get_Item(i),
				_1.get_Item(i + 1),
				_1.get_Item(i + 2)
			};
			list.Add(new CTriangle(array));
		}
		CreateTriangleGroups(list, _1, _1, _1);
	}
}
