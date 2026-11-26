using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CreateAssetMenu(menuName = "CreateCustomAsset/UI场景适配配置", fileName = "UISceneFitConfig")]
public class UISceneFitConfig : ScriptableObject
{
	[Serializable]
	public struct Entry
	{
		public EUISceneType sceneType;

		[Tooltip("窄屏适配下限。屏幕比这个还窄时, 垂直 FOV 锁定为该宽高比下算出的值, 不再继续放大, 避免画面竖向过度拉伸。默认 16:9。")]
		public float minAspect;

		[Range(-1f, 1f)]
		[Tooltip("水平偏移(屏幕宽度的比例)。在 aspect = 1:1 时的目标偏移值, aspect = designAspect 时为 0, 中间线性插值。+0.1 = 画面整体向右移 10% 屏宽。默认 0。")]
		public float horizontalShift;
	}

	[SerializeField]
	private List<Entry> entries = new List<Entry>();

	[Tooltip("整体的临界宽高比阈值(供运行时判断 当前是否进入窄屏适配 等使用)。默认 4:3。")]
	[SerializeField]
	private float criticalAspect = 1.3333334f;

	[SerializeField]
	private float defaultMinAspect = 1.7777778f;

	[Range(-1f, 1f)]
	[SerializeField]
	private float defaultHorizontalShift;

	public IReadOnlyList<Entry> Entries => entries;

	public float CriticalAspect => criticalAspect;

	public float DefaultMinAspect => defaultMinAspect;

	public float DefaultHorizontalShift => defaultHorizontalShift;

	public float GetCriticalAspect()
	{
		return criticalAspect;
	}

	public float GetMinAspect(EUISceneType sceneType)
	{
		for (int i = 0; i < entries.Count; i++)
		{
			if (entries.get_Item(i).sceneType == sceneType)
			{
				return entries.get_Item(i).minAspect;
			}
		}
		return defaultMinAspect;
	}

	public float GetHorizontalShift(EUISceneType sceneType)
	{
		for (int i = 0; i < entries.Count; i++)
		{
			if (entries.get_Item(i).sceneType == sceneType)
			{
				return entries.get_Item(i).horizontalShift;
			}
		}
		return defaultHorizontalShift;
	}

	public (float minAspect, float horizontalShift) GetEntryParams(EUISceneType sceneType)
	{
		for (int i = 0; i < entries.Count; i++)
		{
			if (entries.get_Item(i).sceneType == sceneType)
			{
				return (minAspect: entries.get_Item(i).minAspect, horizontalShift: entries.get_Item(i).horizontalShift);
			}
		}
		return (minAspect: defaultMinAspect, horizontalShift: defaultHorizontalShift);
	}

	public bool TryGetEntry(EUISceneType sceneType, out Entry entry)
	{
		for (int i = 0; i < entries.Count; i++)
		{
			if (entries.get_Item(i).sceneType == sceneType)
			{
				entry = entries.get_Item(i);
				return true;
			}
		}
		entry = default;
		return false;
	}
}
