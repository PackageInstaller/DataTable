using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace GPUSkinning;

public static class GPUSkinningAnimDataExtensions
{
	private class ClipCache
	{
		public GPUSkinningAnimClip[] clipsById;

		public Dictionary<string, int> clipName2Id;
	}

	private static readonly ConditionalWeakTable<GPUSkinningAnimData, ClipCache> s_Cache = new ConditionalWeakTable<GPUSkinningAnimData, ClipCache>();

	private static ClipCache GetOrBuild(GPUSkinningAnimData data)
	{
		if (!s_Cache.TryGetValue(data, out var value))
		{
			value = new ClipCache();
			value.clipsById = data.clips;
			value.clipName2Id = new Dictionary<string, int>((value.clipsById != null) ? value.clipsById.Length : 0);
			if (value.clipsById != null)
			{
				for (int i = 0; i < value.clipsById.Length; i++)
				{
					string name = value.clipsById[i].name;
					if (!value.clipName2Id.ContainsKey(name))
					{
						value.clipName2Id.Add(name, i);
					}
				}
			}
			s_Cache.Add(data, value);
		}
		else if (value.clipsById == null)
		{
			value.clipsById = data.clips;
		}
		return value;
	}

	public static void EnsureClipIdIndex(this GPUSkinningAnimData data)
	{
		GetOrBuild(data);
	}

	public static bool TryGetClipId(this GPUSkinningAnimData data, string name, out int id)
	{
		return GetOrBuild(data).clipName2Id.TryGetValue(name, out id);
	}

	public static GPUSkinningAnimClip GetClipById(this GPUSkinningAnimData data, int id)
	{
		return GetOrBuild(data).clipsById[id];
	}

	public static GPUSkinningAnimClip GetClipByNameCached(this GPUSkinningAnimData data, string name)
	{
		ClipCache orBuild = GetOrBuild(data);
		if (orBuild.clipName2Id.TryGetValue(name, out var value))
		{
			return orBuild.clipsById[value];
		}
		return null;
	}
}
