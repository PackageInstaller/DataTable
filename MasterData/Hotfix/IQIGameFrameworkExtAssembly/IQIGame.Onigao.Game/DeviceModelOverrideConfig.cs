using System;
using System.Collections.Generic;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.Game;

[CreateAssetMenu(fileName = "DeviceModelOverrides", menuName = "IQIGame/Render/DeviceModelOverrides")]
public class DeviceModelOverrideConfig : ScriptableObject
{
	[Serializable]
	public struct Entry
	{
		[Tooltip("SystemInfo.deviceModel 完全匹配, Android 如 \"Xiaomi M2012K11AC\", iOS 如 \"iPhone14,2\"")]
		public string deviceModel;

		public GameRender.LODLevel level;
	}

	[SerializeField]
	private List<Entry> entries = new List<Entry>();

	public Dictionary<string, GameRender.LODLevel> ToDictionary()
	{
		Dictionary<string, GameRender.LODLevel> dictionary = new Dictionary<string, GameRender.LODLevel>(entries.Count);
		foreach (Entry entry in entries)
		{
			if (!string.IsNullOrEmpty(entry.deviceModel))
			{
				dictionary.set_Item(entry.deviceModel, entry.level);
			}
		}
		return dictionary;
	}
}
