using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

[CreateAssetMenu(fileName = "PoseImportSetting", menuName = "Pose导出配置")]
public class PoseBakeConfigSet : ScriptableObject
{
	[Serializable]
	public class TemplateEntry
	{
		[Tooltip("模板名称，用于按名字查找")]
		public string name = "";

		[Tooltip("PoseBakeConfig 模板（通常为本资源的子资源）")]
		public PoseBakeConfig template;
	}

	[SerializeField]
	private List<TemplateEntry> entries = new List<TemplateEntry>();

	public int Count
	{
		get
		{
			if (entries == null)
			{
				return 0;
			}
			return entries.Count;
		}
	}

	public IReadOnlyList<TemplateEntry> Entries => entries ?? (entries = new List<TemplateEntry>());

	public PoseBakeConfig GetConfigByName(string name)
	{
		if (entries == null || string.IsNullOrEmpty(name))
		{
			return null;
		}
		foreach (TemplateEntry entry in entries)
		{
			if (entry != null && entry.name == name && entry.template != null)
			{
				return entry.template;
			}
		}
		return null;
	}

	public bool TryGetConfigByName(string name, out PoseBakeConfig config)
	{
		config = GetConfigByName(name);
		return config != null;
	}

	public TemplateEntry GetEntryAt(int index)
	{
		if (entries == null || index < 0 || index >= entries.Count)
		{
			return null;
		}
		return entries.get_Item(index);
	}

	public PoseBakeConfig GetConfigAt(int index)
	{
		return GetEntryAt(index)?.template;
	}
}
