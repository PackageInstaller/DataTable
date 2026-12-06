using System;
using System.Collections.Generic;
using UnityEngine;

namespace Darkov.Common;

[Serializable]
public class DarkovVolumeTriggerGroup
{
	[Tooltip("组编号。同一份数据内唯一,手填,进二进制供按组启停")]
	public uint groupId;

	[Tooltip("组名。仅编辑器展示")]
	public string groupName;

	[Tooltip("组说明。仅编辑器展示")]
	public string description;

	[Tooltip("本组的全部触发器")]
	public List<DarkovVolumeTriggerConfig> triggers = new List<DarkovVolumeTriggerConfig>();

	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrEmpty(groupName))
			{
				return groupName;
			}
			return "组 " + groupId;
		}
	}

	public int Count
	{
		get
		{
			if (triggers == null)
			{
				return 0;
			}
			return triggers.Count;
		}
	}
}
