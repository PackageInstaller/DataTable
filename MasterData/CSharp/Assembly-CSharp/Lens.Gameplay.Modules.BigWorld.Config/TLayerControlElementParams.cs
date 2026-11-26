using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("层数控制")]
public class TLayerControlElementParams : TElementParams
{
	public enum InjectType
	{
		Layers,
		Count
	}

	[Label("层数注入类型")]
	public int injectType;

	[HideInInspector]
	public List<int> injectElementList = new List<int>();

	[Label("需要注入的元素")]
	public List<TElementParams> injectElementDataList = new List<TElementParams>();

	[HideInInspector]
	public List<int> intParams = new List<int>();

	public override EElementType EElementType => EElementType.LayerControlElement;

	public override Type RuntimeType => typeof(LayerControlElement);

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
	}

	protected override void OnCollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		base.OnCollectReferencedElements(referencedElements);
		foreach (TElementParams injectElementData in injectElementDataList)
		{
			injectElementData?.CollectReferencedElements(referencedElements);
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
	}
}
