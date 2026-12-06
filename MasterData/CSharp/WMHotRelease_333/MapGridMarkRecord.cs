using System.Collections.Generic;
using UnityEngine;

public class MapGridMarkRecord
{
	public class MarkData
	{
		public GridVector pos;

		public string nameWithoutClone;

		public GameObject markGO;

		public MarkData(GameObject markGO, GridVector pos)
		{
			this.pos = pos;
			this.markGO = markGO;
			nameWithoutClone = markGO.name.Replace(Define.CloneSuffix, string.Empty);
		}
	}

	private List<MarkData> _markDatas = new List<MarkData>();

	public void AddRecord(GameObject mark, GridVector pos)
	{
		MarkData markData = new MarkData(mark, pos);
		int repeatIndex = GetRepeatIndex(markData);
		if (repeatIndex != -1)
		{
			Remove(repeatIndex);
		}
		else
		{
			_markDatas.Add(markData);
		}
	}

	private int GetRepeatIndex(MarkData markData)
	{
		for (int i = 0; i < _markDatas.Count; i++)
		{
			if (_markDatas.get_Item(i).pos == markData.pos && _markDatas.get_Item(i).nameWithoutClone == markData.nameWithoutClone)
			{
				return i;
			}
		}
		return -1;
	}

	private void Remove(int index)
	{
		Object.Destroy(_markDatas.get_Item(index).markGO);
		_markDatas.RemoveAt(index);
	}
}
