using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("共鸣残响消耗")]
public class TConsumePackElementParams : TElementParams
{
	[Label("判断类型")]
	public int judgmentType;

	[Label("消耗模\ufffd?")]
	public int consumeMode;

	[Label("检测目\ufffd?")]
	public int checkTarget;

	[Label("生效目标")]
	public int executeTarget;

	[Label("是否执行消除")]
	public bool consume;

	[Label("优先级")]
	[HideInInspector]
	public List<int> elementArr = new List<int>();

	[Label("根据属性添加元素")]
	public List<elementConsumeEffects> injectElementDataEffects = new List<elementConsumeEffects>();

	[Label("消耗层\ufffd?")]
	public int consumeLayerNum;

	[Label("消耗最大层数")]
	public int consumeLayerMaxNum;

	[Label("层数不足时后续元素")]
	public List<TElementParams> injectElementDataList_1 = new List<TElementParams>();

	[Label("层数充足时后续元素")]
	public List<TElementParams> injectElementDataList_2 = new List<TElementParams>();

	[Label("层数不足时释放的技能Id")]
	public int skillId_1;

	[Label("层数不足时释放的技能Index")]
	public int skillIndex_1;

	[Label("层数充足时释放的技能Id")]
	public int skillId_2;

	[Label("层数充足时释放的技能Index")]
	public int skillIndex_2;

	[HideInInspector]
	public bool canConsume;

	[HideInInspector]
	public List<int> injectElementList_1 = new List<int>();

	[HideInInspector]
	public List<int> injectElementList_2 = new List<int>();

	public override EElementType EElementType => EElementType.ConsumePackElement;

	public override Type RuntimeType => typeof(ConsumePackElement);

	private void OnJudgmentTypeChanged()
	{
		Dictionary<int, List<int>> dictionary = new Dictionary<int, List<int>>
		{
			{
				0,
				new List<int> { 301, 801, 401 }
			},
			{
				1,
				new List<int> { 201, 101, 901 }
			},
			{
				2,
				new List<int> { 501, 601, 701 }
			},
			{
				3,
				new List<int> { 350, 850, 450 }
			},
			{
				4,
				new List<int> { 250, 150, 950 }
			},
			{
				5,
				new List<int> { 550, 650, 750 }
			}
		};
		elementArr = dictionary.get_Item(judgmentType);
	}

	public override void RemapToClone(Dictionary<TElementParams, TElementParams> original2CloneMap)
	{
		base.RemapToClone(original2CloneMap);
		for (int i = 0; i < injectElementDataList_1.Count; i++)
		{
			if ((bool)injectElementDataList_1.get_Item(i) && original2CloneMap.TryGetValue(injectElementDataList_1.get_Item(i), out var value))
			{
				injectElementDataList_1.set_Item(i, value);
			}
		}
		for (int j = 0; j < injectElementDataList_2.Count; j++)
		{
			if ((bool)injectElementDataList_2.get_Item(j) && original2CloneMap.TryGetValue(injectElementDataList_2.get_Item(j), out var value2))
			{
				injectElementDataList_2.set_Item(j, value2);
			}
		}
	}

	protected override void OnCollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		base.OnCollectReferencedElements(referencedElements);
		foreach (TElementParams item in injectElementDataList_1)
		{
			item?.CollectReferencedElements(referencedElements);
		}
		foreach (TElementParams item2 in injectElementDataList_2)
		{
			item2?.CollectReferencedElements(referencedElements);
		}
	}

	public override List<TElementParams> GetDirectlyUsedElements()
	{
		List<TElementParams> list = new List<TElementParams>();
		for (int i = 0; i < injectElementDataList_1.Count; i++)
		{
			if ((bool)injectElementDataList_1.get_Item(i))
			{
				list.Add(injectElementDataList_1.get_Item(i));
			}
		}
		for (int j = 0; j < injectElementDataList_2.Count; j++)
		{
			if ((bool)injectElementDataList_2.get_Item(j))
			{
				list.Add(injectElementDataList_2.get_Item(j));
			}
		}
		return list;
	}

	public override void CheckValid()
	{
		bool flag = false;
		for (int i = 0; i < injectElementDataList_1.Count; i++)
		{
			if (!injectElementDataList_1.get_Item(i))
			{
				flag = true;
				break;
			}
		}
		flag = false;
		for (int j = 0; j < injectElementDataList_2.Count; j++)
		{
			if (!injectElementDataList_2.get_Item(j))
			{
				flag = true;
				break;
			}
		}
	}
}
