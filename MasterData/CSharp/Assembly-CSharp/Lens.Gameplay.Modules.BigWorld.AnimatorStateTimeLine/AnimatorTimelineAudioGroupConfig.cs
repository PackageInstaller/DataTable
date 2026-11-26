using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class AnimatorTimelineAudioGroupConfig : ScriptableObject
{
	public List<AnimatorTimelineAudioGroupInfo> groups = new List<AnimatorTimelineAudioGroupInfo>();

	public AnimatorTimelineAudioGroupInfo GetGroupById(string groupId)
	{
		return AnimatorTimelineAudioGroupInfoUtility.GetGroupById(groups, groupId);
	}

	public string GetGroupNameById(string groupId)
	{
		AnimatorTimelineAudioGroupInfo groupById = GetGroupById(groupId);
		if (groupById == null)
		{
			return "";
		}
		if (!string.IsNullOrEmpty(groupById.name))
		{
			return groupById.name;
		}
		return groupById.id;
	}
}
