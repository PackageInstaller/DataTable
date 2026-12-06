using System;
using System.Collections.Generic;
using UnityEngine;

namespace Darkov.Common;

public class DarkovVolumeTriggerSetSO : ScriptableObject
{
	[Tooltip("所属关卡编号")]
	public uint stageId;

	[Tooltip("所属关卡难度")]
	[Range(0f, 9f)]
	public uint difficulty;

	[Tooltip("说明。仅编辑器展示")]
	public string description;

	[Tooltip("本关卡难度下的全部组")]
	public List<DarkovVolumeTriggerGroup> groups = new List<DarkovVolumeTriggerGroup>();

	[SerializeField]
	[Tooltip("editorUid 自增游标。只增不减,不进二进制,不对策划开放")]
	private int editorUidCursor;

	[NonSerialized]
	private Dictionary<int, DarkovVolumeTriggerConfig> _uidIndex;

	[NonSerialized]
	private int _indexedCount = -1;

	public int TotalTriggerCount
	{
		get
		{
			int num = 0;
			int num2 = 0;
			while (groups != null && num2 < groups.Count)
			{
				if (groups.get_Item(num2) != null)
				{
					num += groups.get_Item(num2).Count;
				}
				num2++;
			}
			return num;
		}
	}

	public int EAJNKAKANFI()
	{
		int num = editorUidCursor + 1;
		int num2 = 0;
		while (groups != null && num2 < groups.Count)
		{
			DarkovVolumeTriggerGroup darkovVolumeTriggerGroup = groups.get_Item(num2);
			if (darkovVolumeTriggerGroup != null && darkovVolumeTriggerGroup.triggers != null)
			{
				for (int i = 0; i < darkovVolumeTriggerGroup.triggers.Count; i++)
				{
					DarkovVolumeTriggerConfig darkovVolumeTriggerConfig = darkovVolumeTriggerGroup.triggers.get_Item(i);
					if (darkovVolumeTriggerConfig != null && darkovVolumeTriggerConfig.editorUid >= num)
					{
						num = darkovVolumeTriggerConfig.editorUid + 1;
					}
				}
			}
			num2++;
		}
		editorUidCursor = num;
		APKGBOEJDDE();
		return num;
	}

	public DarkovVolumeTriggerGroup HGLAGCKGEND(int FJLPDJOIEAI)
	{
		int num = 0;
		while (groups != null && num < groups.Count)
		{
			DarkovVolumeTriggerGroup darkovVolumeTriggerGroup = groups.get_Item(num);
			if (darkovVolumeTriggerGroup != null && darkovVolumeTriggerGroup.triggers != null)
			{
				for (int i = 0; i < darkovVolumeTriggerGroup.triggers.Count; i++)
				{
					DarkovVolumeTriggerConfig darkovVolumeTriggerConfig = darkovVolumeTriggerGroup.triggers.get_Item(i);
					if (darkovVolumeTriggerConfig != null && darkovVolumeTriggerConfig.editorUid == FJLPDJOIEAI)
					{
						return darkovVolumeTriggerGroup;
					}
				}
			}
			num++;
		}
		return null;
	}

	public DarkovVolumeTriggerConfig NOJOCPAGOFB(int FJLPDJOIEAI)
	{
		if (FJLPDJOIEAI == 0)
		{
			return null;
		}
		FICPDBCANIO();
		if (!_uidIndex.TryGetValue(FJLPDJOIEAI, out var value))
		{
			return null;
		}
		return value;
	}

	public DarkovVolumeTriggerGroup IGEJLEJJPMM(uint DONIJOKCEHD)
	{
		int num = 0;
		while (groups != null && num < groups.Count)
		{
			if (groups.get_Item(num) != null && groups.get_Item(num).groupId == DONIJOKCEHD)
			{
				return groups.get_Item(num);
			}
			num++;
		}
		return null;
	}

	public void APKGBOEJDDE()
	{
		_indexedCount = -1;
	}

	private void FICPDBCANIO()
	{
		int totalTriggerCount = TotalTriggerCount;
		if (_uidIndex != null && _indexedCount == totalTriggerCount)
		{
			return;
		}
		if (_uidIndex == null)
		{
			_uidIndex = new Dictionary<int, DarkovVolumeTriggerConfig>(totalTriggerCount);
		}
		else
		{
			_uidIndex.Clear();
		}
		int num = 0;
		while (groups != null && num < groups.Count)
		{
			DarkovVolumeTriggerGroup darkovVolumeTriggerGroup = groups.get_Item(num);
			if (darkovVolumeTriggerGroup != null && darkovVolumeTriggerGroup.triggers != null)
			{
				for (int i = 0; i < darkovVolumeTriggerGroup.triggers.Count; i++)
				{
					DarkovVolumeTriggerConfig darkovVolumeTriggerConfig = darkovVolumeTriggerGroup.triggers.get_Item(i);
					if (darkovVolumeTriggerConfig != null && darkovVolumeTriggerConfig.editorUid != 0)
					{
						_uidIndex.set_Item(darkovVolumeTriggerConfig.editorUid, darkovVolumeTriggerConfig);
					}
				}
			}
			num++;
		}
		_indexedCount = totalTriggerCount;
	}
}
