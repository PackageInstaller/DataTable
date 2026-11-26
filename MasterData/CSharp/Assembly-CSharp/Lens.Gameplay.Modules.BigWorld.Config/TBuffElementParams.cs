using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("Buff")]
public class TBuffElementParams : TElementParams
{
	[Label("是否为团队元\ufffd?")]
	public bool inherit;

	[Label("持续时间")]
	public int time;

	[Label("角色离场时暂停计时")]
	public bool pauseWhenExecutorLeave;

	[Label("生效次数类型")]
	public EElementCountChangedEvent frequencyType;

	[Label("生效次数")]
	public int frequency;

	[Label("子元\ufffd?(会跟着buff消除)")]
	public List<TElementParams> injectElementDataList = new List<TElementParams>();

	[Label("子元\ufffd?(不会跟着buff消除)")]
	public List<TElementParams> notDelElementDataList = new List<TElementParams>();

	[Label("跟据当前buff的层数执行的特效")]
	public List<BuffElementEffect> elementEffectsList = new List<BuffElementEffect>();

	[Label("分支元素")]
	public List<ConditionElement> conditionElements = new List<ConditionElement>();

	[HideInInspector]
	public List<int> injectElementList = new List<int>();

	[HideInInspector]
	public List<int> notDelElementList = new List<int>();

	public override EElementType EElementType => EElementType.BuffElement;

	public override Type RuntimeType => typeof(BuffElement);

	public override void CollectElementEffect(HashSet<string> effectList, int unitId)
	{
		base.CollectElementEffect(effectList, unitId);
		foreach (BuffElementEffect elementEffects in elementEffectsList)
		{
			if (elementEffects.unitId == 0 || elementEffects.unitId == unitId)
			{
				effectList.Add(elementEffects.mediaPackName);
			}
		}
	}

	public override void RemapToClone(Dictionary<TElementParams, TElementParams> original2CloneMap)
	{
		base.RemapToClone(original2CloneMap);
		for (int i = 0; i < injectElementDataList.Count; i++)
		{
			if ((bool)injectElementDataList.get_Item(i) && original2CloneMap.TryGetValue(injectElementDataList.get_Item(i), out var value))
			{
				injectElementDataList.set_Item(i, value);
			}
		}
		for (int j = 0; j < notDelElementDataList.Count; j++)
		{
			if ((bool)notDelElementDataList.get_Item(j) && original2CloneMap.TryGetValue(notDelElementDataList.get_Item(j), out var value2))
			{
				notDelElementDataList.set_Item(j, value2);
			}
		}
	}

	protected override void OnCollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		base.OnCollectReferencedElements(referencedElements);
		foreach (TElementParams injectElementData in injectElementDataList)
		{
			injectElementData?.CollectReferencedElements(referencedElements);
		}
		foreach (TElementParams notDelElementData in notDelElementDataList)
		{
			notDelElementData?.CollectReferencedElements(referencedElements);
		}
	}

	public override List<TElementParams> GetDirectlyUsedElements()
	{
		List<TElementParams> list = new List<TElementParams>();
		for (int i = 0; i < injectElementDataList.Count; i++)
		{
			if ((bool)injectElementDataList.get_Item(i))
			{
				list.Add(injectElementDataList.get_Item(i));
			}
		}
		for (int j = 0; j < notDelElementDataList.Count; j++)
		{
			if ((bool)notDelElementDataList.get_Item(j))
			{
				list.Add(notDelElementDataList.get_Item(j));
			}
		}
		return list;
	}

	public override void CheckValid()
	{
		bool flag = false;
		for (int i = 0; i < injectElementDataList.Count; i++)
		{
			if (!injectElementDataList.get_Item(i))
			{
				flag = true;
				break;
			}
		}
		flag = false;
		for (int j = 0; j < notDelElementDataList.Count; j++)
		{
			if (!notDelElementDataList.get_Item(j))
			{
				flag = true;
				break;
			}
		}
	}
}
