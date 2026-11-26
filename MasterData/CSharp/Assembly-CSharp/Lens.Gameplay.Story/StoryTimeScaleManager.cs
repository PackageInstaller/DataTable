using System.Collections.Generic;

namespace Lens.Gameplay.Story;

public static class StoryTimeScaleManager
{
	private static readonly HashSet<(int, int)> s_InvalidatedTrackIds = new HashSet<(int, int)>();

	private static readonly List<(int, int)> s_RemoveScratch = new List<(int, int)>();

	public static void RecordInvalidated(int trackId, StoryFragment fragment)
	{
		if (!(fragment == null))
		{
			s_InvalidatedTrackIds.Add((fragment.GetInstanceID(), trackId));
		}
	}

	public static bool WasInvalidated(int trackId, StoryFragment fragment)
	{
		if (fragment == null)
		{
			return false;
		}
		return s_InvalidatedTrackIds.Contains((fragment.GetInstanceID(), trackId));
	}

	public static void ClearInvalidatedForFragment(StoryFragment fragment)
	{
		if (fragment == null)
		{
			return;
		}
		int instanceID = fragment.GetInstanceID();
		s_RemoveScratch.Clear();
		foreach (var s_InvalidatedTrackId in s_InvalidatedTrackIds)
		{
			if (s_InvalidatedTrackId.Item1 == instanceID)
			{
				s_RemoveScratch.Add(s_InvalidatedTrackId);
			}
		}
		for (int i = 0; i < s_RemoveScratch.Count; i++)
		{
			s_InvalidatedTrackIds.Remove(s_RemoveScratch.get_Item(i));
		}
	}

	public static void ClearInvalidatedForSection(StorySection section)
	{
		if (section?.fragments != null)
		{
			for (int i = 0; i < section.fragments.Count; i++)
			{
				ClearInvalidatedForFragment(section.fragments.get_Item(i));
			}
		}
	}
}
