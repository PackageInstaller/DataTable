using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;

[Serializable]
public class AnimatorTimelineSoundBehaviorData : AnimatorTimelineBehaviorData
{
	public enum EAudioCDMode
	{
		[InspectorName("音频全局CD")]
		AudioGlobal,
		[InspectorName("插件私有CD")]
		PluginPrivate,
		[InspectorName("全局分组CD")]
		GlobalGroup,
		[InspectorName("Entity分组CD")]
		EntityGroup,
		[InspectorName("Config分组CD")]
		ConfigGroup
	}

	public string audioEventName = "";

	public string audioEventName_3P = "";

	public bool loop;

	public bool withTimeline;

	public bool fadeOut;

	public int fadeOutDuration = 300;

	public bool cdOpen;

	public EAudioCDMode cdMode;

	public bool cdGlobal = true;

	public int cdTime;

	public int cdDevOffsetTime;

	public int cdAddOffsetTime;

	public bool useGroupCountCondition;

	public List<AnimatorTimelineCountAudioEntry> countAudioEntries = new List<AnimatorTimelineCountAudioEntry>();

	public EAudioCDMode GetResolvedCDMode()
	{
		if (cdMode == EAudioCDMode.AudioGlobal && !cdGlobal)
		{
			return EAudioCDMode.PluginPrivate;
		}
		return cdMode;
	}
}
