using System;
using System.Collections.Generic;
using Gameplay.Tools.RailEditor;
using UnityEngine;

[Serializable]
[ConfigPrefix("解谜-收集物-单点")]
public class RailLineSingleCollectionConfigList : RailLineEditorConfigBase
{
	public List<RailLineSingleCollectionConfig> m_Collection = new List<RailLineSingleCollectionConfig>();

	public override List<int> GetSingleDisplayIndices()
	{
		List<int> list = new List<int>();
		foreach (RailLineSingleCollectionConfig item in m_Collection)
		{
			list.Add(item.pos);
		}
		return list;
	}

	public override List<(int index, Vector3 offset, ControlPointOffsetMode offsetMode)> GetSingleDisplayData()
	{
		List<(int, Vector3, ControlPointOffsetMode)> list = new List<(int, Vector3, ControlPointOffsetMode)>((m_Collection != null) ? m_Collection.Count : 0);
		if (m_Collection == null)
		{
			return list;
		}
		foreach (RailLineSingleCollectionConfig item in m_Collection)
		{
			if (item != null)
			{
				list.Add((item.pos, item.offset, item.offsetMode));
			}
		}
		return list;
	}
}
