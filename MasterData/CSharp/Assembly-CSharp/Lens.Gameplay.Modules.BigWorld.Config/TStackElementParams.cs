using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("共鸣残响")]
public class TStackElementParams : TElementParams
{
	[Serializable]
	public struct StackElementLayerInfo
	{
		public int layerCnt;

		public int layerDisperse;

		public MyFloat layerDisperseTime;

		[Obsolete]
		public List<int> elementList;

		public List<TElementParams> elementDataList;

		public bool hasEffect;

		public ElementEffect effect;

		public int iconId;
	}

	public int stackTextCount = 10;

	public List<StackElementLayerInfo> layerInfoList = new List<StackElementLayerInfo>();

	public bool inherit;

	public bool hasAdditionalHit;

	public float additionalHitRefreshTime = 5f;

	public List<TElementParams> additionalHitElementDataList;

	public override EElementType EElementType => EElementType.StackElement;

	public override Type RuntimeType => typeof(StackElement);

	public override void CollectElementEffect(HashSet<string> effectList, int unitId)
	{
		base.CollectElementEffect(effectList, unitId);
		foreach (StackElementLayerInfo layerInfo in layerInfoList)
		{
			if (layerInfo.effect.unitId == 0 || layerInfo.effect.unitId == unitId)
			{
				effectList.Add(layerInfo.effect.mediaPackName);
			}
		}
	}

	public override void RemapToClone(Dictionary<TElementParams, TElementParams> original2CloneMap)
	{
		base.RemapToClone(original2CloneMap);
		foreach (StackElementLayerInfo layerInfo in layerInfoList)
		{
			for (int i = 0; i < layerInfo.elementDataList.Count; i++)
			{
				if ((bool)layerInfo.elementDataList.get_Item(i) && original2CloneMap.TryGetValue(layerInfo.elementDataList.get_Item(i), out var value))
				{
					layerInfo.elementDataList.set_Item(i, value);
				}
			}
		}
	}

	protected override void OnCollectReferencedElements(HashSet<TElementParams> referencedElements)
	{
		base.OnCollectReferencedElements(referencedElements);
		foreach (StackElementLayerInfo layerInfo in layerInfoList)
		{
			foreach (TElementParams elementData in layerInfo.elementDataList)
			{
				elementData?.CollectReferencedElements(referencedElements);
			}
		}
	}

	public override List<TElementParams> GetDirectlyUsedElements()
	{
		List<TElementParams> list = new List<TElementParams>();
		foreach (StackElementLayerInfo layerInfo in layerInfoList)
		{
			for (int i = 0; i < layerInfo.elementDataList.Count; i++)
			{
				if ((bool)layerInfo.elementDataList.get_Item(i))
				{
					list.Add(layerInfo.elementDataList.get_Item(i));
				}
			}
		}
		return list;
	}

	public override void CheckValid()
	{
		foreach (StackElementLayerInfo layerInfo in layerInfoList)
		{
			bool flag = false;
			for (int i = 0; i < layerInfo.elementDataList.Count; i++)
			{
				if (!layerInfo.elementDataList.get_Item(i))
				{
					flag = true;
					break;
				}
			}
		}
	}

	public override void ConvertSimplePath()
	{
		base.ConvertSimplePath();
		foreach (StackElementLayerInfo layerInfo in layerInfoList)
		{
			if (!string.IsNullOrEmpty(layerInfo.effect.path))
			{
				if (!layerInfo.effect.path.StartsWith("Assets/ResourcesAssets/"))
				{
					layerInfo.effect.path = "Assets/ResourcesAssets/" + layerInfo.effect.path;
				}
				layerInfo.effect.path = PathSwtichUtility.PathT2S(layerInfo.effect.path);
			}
		}
	}

	public override void ComparePath(ref string oldPath, ref string newPath)
	{
		base.ComparePath(ref oldPath, ref newPath);
		foreach (StackElementLayerInfo layerInfo in layerInfoList)
		{
			if (!string.IsNullOrEmpty(layerInfo.effect.path))
			{
				string text = layerInfo.effect.path;
				oldPath = oldPath + text + "\n";
				if (!text.StartsWith("Assets/ResourcesAssets/"))
				{
					text = "Assets/ResourcesAssets/" + text;
				}
				newPath = newPath + PathSwtichUtility.PathT2S(text) + "\n";
			}
		}
	}
}
