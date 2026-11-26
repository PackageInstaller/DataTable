using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

internal static class AnimatorTimelineSharedAudioGroupRuntimeRegistry
{
	private static readonly Dictionary<AnimatorTimelineSharedAudioGroupKey, AnimatorTimelineSharedAudioGroupState> s_states = new Dictionary<AnimatorTimelineSharedAudioGroupKey, AnimatorTimelineSharedAudioGroupState>();

	public static bool AddMember(AnimatorTimelineSharedAudioGroupKey key, object member)
	{
		if (member == null || string.IsNullOrEmpty(key.groupId))
		{
			return false;
		}
		AnimatorTimelineSharedAudioGroupState orCreateState = GetOrCreateState(key);
		if (orCreateState.members.Add(member))
		{
			return orCreateState.members.Count == 1;
		}
		return false;
	}

	public static bool RemoveMember(AnimatorTimelineSharedAudioGroupKey key, object member)
	{
		if (member == null || !s_states.TryGetValue(key, out var value))
		{
			return false;
		}
		if (value.members.Remove(member))
		{
			return value.members.Count == 0;
		}
		return false;
	}

	public static void RemoveMemberFromAll(object member)
	{
		if (member == null)
		{
			return;
		}
		foreach (AnimatorTimelineSharedAudioGroupState value in s_states.Values)
		{
			value.members.Remove(member);
		}
	}

	public static bool TryPassGroupCD(AnimatorTimelineSharedAudioGroupKey key, int cdMs)
	{
		AnimatorTimelineSharedAudioGroupState orCreateState = GetOrCreateState(key);
		return TryPassCD(ref orCreateState.hasGroupCdPlayTime, ref orCreateState.groupCdPlayTime, cdMs);
	}

	public static bool TryPassEnterCD(AnimatorTimelineSharedAudioGroupKey key, int cdMs)
	{
		AnimatorTimelineSharedAudioGroupState orCreateState = GetOrCreateState(key);
		return TryPassCD(ref orCreateState.hasEnterCdPlayTime, ref orCreateState.enterCdPlayTime, cdMs);
	}

	public static bool TryPassExitCD(AnimatorTimelineSharedAudioGroupKey key, int cdMs)
	{
		AnimatorTimelineSharedAudioGroupState orCreateState = GetOrCreateState(key);
		return TryPassCD(ref orCreateState.hasExitCdPlayTime, ref orCreateState.exitCdPlayTime, cdMs);
	}

	public static void IncrementGroupCount(AnimatorTimelineSharedAudioGroupKey key)
	{
		GetOrCreateState(key).groupCount++;
	}

	public static int GetGroupCount(AnimatorTimelineSharedAudioGroupKey key)
	{
		return GetOrCreateState(key).groupCount;
	}

	public static void ResetGroupCount(AnimatorTimelineSharedAudioGroupKey key)
	{
		GetOrCreateState(key).groupCount = 0;
	}

	public static void Reset()
	{
		s_states.Clear();
	}

	private static AnimatorTimelineSharedAudioGroupState GetOrCreateState(AnimatorTimelineSharedAudioGroupKey key)
	{
		if (!s_states.TryGetValue(key, out var value))
		{
			value = new AnimatorTimelineSharedAudioGroupState();
			s_states.Add(key, value);
		}
		return value;
	}

	private static bool TryPassCD(ref bool hasPlayTime, ref float playTime, int cdMs)
	{
		if (cdMs <= 0)
		{
			return true;
		}
		float globalTime = TimeManager.globalTime;
		if (hasPlayTime && globalTime - playTime < (float)cdMs * 0.001f)
		{
			return false;
		}
		hasPlayTime = true;
		playTime = globalTime;
		return true;
	}
}
