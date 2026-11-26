using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

[Serializable]
[NotKeyable]
[DisplayName("睁眼闭眼黑幕片段")]
public class DormProcessOpenEyesBlackScreenClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	[SerializeField]
	public bool isOpenEyes = true;

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public string GetClipType()
	{
		return "DormProcessOpenEyesBlackScreenClip";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<DormProcessOpenEyesBlackScreenBehaviour> scriptPlayable = ScriptPlayable<DormProcessOpenEyesBlackScreenBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().isOpenEyes = isOpenEyes;
		return scriptPlayable;
	}
}
