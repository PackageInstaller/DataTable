using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public sealed class AnimatorTimelineEntityAudioGroupRuntimeContext
{
	private IList<AnimatorTimelineAudioGroupInfo> m_groups;

	private readonly Dictionary<string, float> m_groupCdPlayTimes = new Dictionary<string, float>();

	private readonly Dictionary<string, float> m_enterCdPlayTimes = new Dictionary<string, float>();

	private readonly Dictionary<string, float> m_exitCdPlayTimes = new Dictionary<string, float>();

	private readonly Dictionary<string, int> m_groupCounts = new Dictionary<string, int>();

	public void Initialize(IList<AnimatorTimelineAudioGroupInfo> groups)
	{
		Reset();
		m_groups = groups;
	}

	public void Reset()
	{
		m_groups = null;
		m_groupCdPlayTimes.Clear();
		m_enterCdPlayTimes.Clear();
		m_exitCdPlayTimes.Clear();
		m_groupCounts.Clear();
	}

	public AnimatorTimelineAudioGroupInfo GetGroupById(string groupId)
	{
		return AnimatorTimelineAudioGroupInfoUtility.GetGroupById(m_groups, groupId);
	}

	public bool TryPassGroupCD(AnimatorTimelineAudioGroupInfo group)
	{
		return AnimatorTimelineAudioGroupUtility.TryPassCD(m_groupCdPlayTimes, group?.id, group?.groupCD ?? 0);
	}

	public bool TryPassEnterCD(AnimatorTimelineAudioGroupInfo group)
	{
		return AnimatorTimelineAudioGroupUtility.TryPassCD(m_enterCdPlayTimes, group?.id, group?.enterCD ?? 0);
	}

	public bool TryPassExitCD(AnimatorTimelineAudioGroupInfo group)
	{
		return AnimatorTimelineAudioGroupUtility.TryPassCD(m_exitCdPlayTimes, group?.id, group?.exitCD ?? 0);
	}

	public bool IncrementGroupCount(string groupId)
	{
		if (GetGroupById(groupId) == null)
		{
			return false;
		}
		m_groupCounts.TryGetValue(groupId, out var value);
		m_groupCounts.set_Item(groupId, value + 1);
		return true;
	}

	public bool TryGetGroupCount(string groupId, out int count)
	{
		count = 0;
		if (GetGroupById(groupId) == null)
		{
			return false;
		}
		m_groupCounts.TryGetValue(groupId, out count);
		return true;
	}

	public void ResetGroupCount(string groupId)
	{
		if (!string.IsNullOrEmpty(groupId))
		{
			m_groupCounts.Remove(groupId);
		}
	}
}
