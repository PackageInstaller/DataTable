using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

public class AnimatorStateTimeLineConfigPreloadData : ScriptableObject
{
	[Serializable]
	public struct ResourceMapIndex
	{
		public RuntimeResourceType Type;

		public List<int> IndexList;
	}

	[Serializable]
	public struct TimelinePath
	{
		public string stateName;

		public string timelinePath;

		public List<ResourceMapIndex> resourceMapIndex;
	}

	public ResourceMap resourceMap;

	public List<TimelinePath> timelinePaths;

	public List<AnimatorTimelineAudioGroupInfo> entityAudioGroups = new List<AnimatorTimelineAudioGroupInfo>();

	public List<AnimatorTimelineAudioGroupInfo> configAudioGroups = new List<AnimatorTimelineAudioGroupInfo>();

	public AnimatorTimelineAudioGroupInfo GetEntityAudioGroupById(string groupId)
	{
		return AnimatorTimelineAudioGroupInfoUtility.GetGroupById(entityAudioGroups, groupId);
	}

	public AnimatorTimelineAudioGroupInfo GetConfigAudioGroupById(string groupId)
	{
		return AnimatorTimelineAudioGroupInfoUtility.GetGroupById(configAudioGroups, groupId);
	}
}
