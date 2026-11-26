using System;
using System.Collections.Generic;
using System.ComponentModel;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("特殊持续状态")]
public class TSpecialElementParams : TElementParams
{
	public enum ShieldType
	{
		None,
		[Description("单向")]
		One_Way,
		[Description("双向")]
		Two_Way
	}

	public enum BlockTarget
	{
		None,
		[Description("敌方")]
		Enemy,
		[Description("友方")]
		Friend,
		[Description("全部")]
		All
	}

	public enum BlockType
	{
		[Description("直接阻挡")]
		Direct,
		[Description("失效阻挡")]
		Expire
	}

	[Label("特殊状态类\ufffd?")]
	public ESpecialElementType specialElementType = ESpecialElementType.Endure;

	[Label("次数类型")]
	public EElementCountChangedEvent frequencyType;

	[Label("生效次数")]
	public int frequencyCount;

	[Label("时间")]
	public int time;

	[HideInInspector]
	public ESkillTagType checkSkillTag;

	[HideInInspector]
	public int intParam1;

	[HideInInspector]
	public int intParam2;

	[HideInInspector]
	public int intParam3;

	[HideInInspector]
	public int intParam4;

	[HideInInspector]
	public int intParam5;

	[HideInInspector]
	public int intParam6;

	[HideInInspector]
	public int intParam7;

	[HideInInspector]
	public int intParam8;

	[HideInInspector]
	public int intParam9;

	[HideInInspector]
	public bool boolParam1;

	[HideInInspector]
	public int lockHpPercent;

	[HideInInspector]
	public int lockHpFullPercent = 10000;

	[HideInInspector]
	public int lockBreakPercent;

	[HideInInspector]
	public bool canBreak;

	[HideInInspector]
	public int spPercent;

	[HideInInspector]
	public string strParam1 = "";

	[HideInInspector]
	public string strParam2 = "";

	[HideInInspector]
	public string strParam3 = "";

	[HideInInspector]
	public List<int> elementList = new List<int>();

	public List<TElementParams> elementDataList = new List<TElementParams>();

	[HideInInspector]
	public EResonanceRecordType resonanceRecordType;

	[HideInInspector]
	public EResonanceCompareType resonanceCompareType;

	[HideInInspector]
	public int selectResonance;

	[HideInInspector]
	public int otherResonance;

	[HideInInspector]
	public int compareNum;

	public List<TElementParams> triggerElementDataList = new List<TElementParams>();

	public override EElementType EElementType => EElementType.SpecialElement;

	public override Type RuntimeType => typeof(SpecialElement);

	public override void RemapToClone(Dictionary<TElementParams, TElementParams> original2CloneMap)
	{
		base.RemapToClone(original2CloneMap);
		for (int i = 0; i < elementDataList.Count; i++)
		{
			if ((bool)elementDataList.get_Item(i) && original2CloneMap.TryGetValue(elementDataList.get_Item(i), out var value))
			{
				elementDataList.set_Item(i, value);
			}
		}
		for (int j = 0; j < triggerElementDataList.Count; j++)
		{
			if ((bool)triggerElementDataList.get_Item(j) && original2CloneMap.TryGetValue(triggerElementDataList.get_Item(j), out var value2))
			{
				triggerElementDataList.set_Item(j, value2);
			}
		}
	}

	protected override void OnCollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		base.OnCollectReferencedElements(referencedElements);
		foreach (TElementParams elementData in elementDataList)
		{
			elementData?.CollectReferencedElements(referencedElements);
		}
		foreach (TElementParams triggerElementData in triggerElementDataList)
		{
			triggerElementData?.CollectReferencedElements(referencedElements);
		}
	}

	public override List<TElementParams> GetDirectlyUsedElements()
	{
		List<TElementParams> list = new List<TElementParams>();
		for (int i = 0; i < elementDataList.Count; i++)
		{
			if ((bool)elementDataList.get_Item(i))
			{
				list.Add(elementDataList.get_Item(i));
			}
		}
		for (int j = 0; j < triggerElementDataList.Count; j++)
		{
			if ((bool)triggerElementDataList.get_Item(j))
			{
				list.Add(triggerElementDataList.get_Item(j));
			}
		}
		return list;
	}

	public override void CheckValid()
	{
		bool flag = false;
		for (int i = 0; i < elementDataList.Count; i++)
		{
			if (!elementDataList.get_Item(i))
			{
				flag = true;
				break;
			}
		}
		flag = false;
		for (int j = 0; j < triggerElementDataList.Count; j++)
		{
			if ((bool)triggerElementDataList.get_Item(j))
			{
				flag = true;
				break;
			}
		}
	}
}
