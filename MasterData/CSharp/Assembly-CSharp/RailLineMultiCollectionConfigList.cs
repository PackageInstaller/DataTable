using System;
using System.Collections.Generic;
using Gameplay.Tools.RailEditor;
using UnityEngine;

[Serializable]
[ConfigPrefix("解谜-收集物-两点均布")]
public class RailLineMultiCollectionConfigList : RailLineEditorConfigBase
{
	public List<RailLineMultiCollectionConfig> m_Collection = new List<RailLineMultiCollectionConfig>();

	public RailLineMultiCollectionConfigList()
	{
		UseEvenGenerate = true;
	}

	public override List<Vector3Int> GetEvenDisplayRange()
	{
		List<Vector3Int> list = new List<Vector3Int>();
		foreach (RailLineMultiCollectionConfig item in m_Collection)
		{
			list.Add(new Vector3Int(item.startPos, item.endPos, item.count));
		}
		return list;
	}

	public override List<(int startIndex, int endIndex, int count, Vector3 offset, ControlPointOffsetMode offsetMode)> GetEvenDisplayData()
	{
		List<(int, int, int, Vector3, ControlPointOffsetMode)> list = new List<(int, int, int, Vector3, ControlPointOffsetMode)>((m_Collection != null) ? m_Collection.Count : 0);
		if (m_Collection == null)
		{
			return list;
		}
		foreach (RailLineMultiCollectionConfig item in m_Collection)
		{
			if (item != null)
			{
				list.Add((item.startPos, item.endPos, item.count, item.offset, item.offsetMode));
			}
		}
		return list;
	}
}
