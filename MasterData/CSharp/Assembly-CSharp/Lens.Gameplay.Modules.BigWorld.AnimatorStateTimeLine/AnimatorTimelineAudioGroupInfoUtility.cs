using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public static class AnimatorTimelineAudioGroupInfoUtility
{
	public static AnimatorTimelineAudioGroupInfo GetGroupById(IList<AnimatorTimelineAudioGroupInfo> groups, string groupId)
	{
		if (string.IsNullOrEmpty(groupId) || groups == null)
		{
			return null;
		}
		for (int i = 0; i < groups.Count; i++)
		{
			if (groups.get_Item(i) != null && groups.get_Item(i).id == groupId)
			{
				return groups.get_Item(i);
			}
		}
		return null;
	}

	public static List<AnimatorTimelineAudioGroupInfo> CloneGroups(IList<AnimatorTimelineAudioGroupInfo> groups)
	{
		List<AnimatorTimelineAudioGroupInfo> list = new List<AnimatorTimelineAudioGroupInfo>();
		if (groups == null)
		{
			return list;
		}
		for (int i = 0; i < groups.Count; i++)
		{
			AnimatorTimelineAudioGroupInfo animatorTimelineAudioGroupInfo = groups.get_Item(i);
			if (animatorTimelineAudioGroupInfo == null)
			{
				list.Add(null);
				continue;
			}
			list.Add(new AnimatorTimelineAudioGroupInfo
			{
				id = animatorTimelineAudioGroupInfo.id,
				name = animatorTimelineAudioGroupInfo.name,
				groupCD = animatorTimelineAudioGroupInfo.groupCD,
				enterAudioEvent = animatorTimelineAudioGroupInfo.enterAudioEvent,
				enterCD = animatorTimelineAudioGroupInfo.enterCD,
				exitAudioEvent = animatorTimelineAudioGroupInfo.exitAudioEvent,
				exitCD = animatorTimelineAudioGroupInfo.exitCD
			});
		}
		return list;
	}
}
