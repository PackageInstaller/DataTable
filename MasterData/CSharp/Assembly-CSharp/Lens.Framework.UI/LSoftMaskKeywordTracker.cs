using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

public static class LSoftMaskKeywordTracker
{
	private sealed class Entry
	{
		public int Count;

		public bool KeywordWasEnabled;
	}

	private const string k_Keyword = "SOFTMASK_SIMPLE";

	private static readonly Dictionary<Material, Entry> s_Entries = new Dictionary<Material, Entry>();

	public static void Acquire(Material material)
	{
		if ((object)material == null)
		{
			return;
		}
		if (!s_Entries.TryGetValue(material, out var value))
		{
			value = new Entry
			{
				KeywordWasEnabled = material.IsKeywordEnabled("SOFTMASK_SIMPLE")
			};
			s_Entries.Add(material, value);
			if (!value.KeywordWasEnabled)
			{
				material.EnableKeyword("SOFTMASK_SIMPLE");
			}
		}
		value.Count++;
	}

	public static void EnsureEnabled(Material material)
	{
		if ((object)material != null && s_Entries.TryGetValue(material, out var value) && !value.KeywordWasEnabled && !material.IsKeywordEnabled("SOFTMASK_SIMPLE"))
		{
			material.EnableKeyword("SOFTMASK_SIMPLE");
		}
	}

	public static void Release(Material material)
	{
		if ((object)material == null || !s_Entries.TryGetValue(material, out var value))
		{
			return;
		}
		value.Count--;
		if (value.Count <= 0)
		{
			s_Entries.Remove(material);
			if (material != null && !value.KeywordWasEnabled && material.IsKeywordEnabled("SOFTMASK_SIMPLE"))
			{
				material.DisableKeyword("SOFTMASK_SIMPLE");
			}
		}
	}
}
