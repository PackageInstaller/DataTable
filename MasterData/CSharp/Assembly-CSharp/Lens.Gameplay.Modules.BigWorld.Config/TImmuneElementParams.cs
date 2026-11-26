using System;
using System.Collections.Generic;
using System.ComponentModel;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("免疫")]
public class TImmuneElementParams : TElementParams
{
	public enum EElementImmuneType
	{
		Tag,
		SpecificElement,
		[Obsolete]
		[Description("（废弃）优先级式list清除")]
		PriorityImmune,
		[Obsolete]
		[Description("（废弃）平均式式list清除")]
		AverageImmune,
		ElementType
	}

	public enum EImmuneType
	{
		[InspectorName("免疫新元素")]
		ImmuneNew,
		[InspectorName("清除已有元素")]
		DispelExist,
		[InspectorName("清楚已有元素并免疫新元素")]
		DispelExistAndImmuneNew
	}

	public enum EImmuneLayerType
	{
		[InspectorName("单层")]
		SingleLayer,
		[InspectorName("所有层")]
		AllLayer,
		[InspectorName("按顺序每个单层")]
		PrioritySingleLayer
	}

	public enum EImmuneCampType
	{
		[InspectorName("None")]
		None,
		[InspectorName("屏蔽友方")]
		Ally,
		[InspectorName("屏蔽敌方")]
		Enemy
	}

	[Label("免疫元素来源")]
	public EImmuneCampType immuneCampType;

	[Label("免疫参数类型")]
	public EElementImmuneType elementImmuneType;

	[Label("免疫类型")]
	public EImmuneType immuneType;

	[Label("免疫层数")]
	public EImmuneLayerType immuneLayerType;

	[Label("执行次数")]
	public int destroySelf = -1;

	[Label("要免疫的Tag,多选")]
	public List<int> tags = new List<int>();

	[Label("免疫参数")]
	public List<int> immuneCustomInt = new List<int>();

	[Label("要免疫的元素类型")]
	public List<int> immuneElementTypes = new List<int>();

	public List<TElementParams> elementDataList = new List<TElementParams>();

	public bool triggerTips;

	public override EElementType EElementType => EElementType.ImmuneElement;

	public override Type RuntimeType => typeof(ImmuneElement);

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
	}

	protected override void OnCollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		base.OnCollectReferencedElements(referencedElements);
		foreach (TElementParams elementData in elementDataList)
		{
			elementData?.CollectReferencedElements(referencedElements);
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
	}
}
