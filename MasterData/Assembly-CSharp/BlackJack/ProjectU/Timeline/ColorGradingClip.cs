using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Timeline;

namespace BlackJack.ProjectU.Timeline;

[Serializable]
public class ColorGradingClip : PlayableAsset, ITimelineClipAsset
{
	public ColorGradingBehaviour template = new ColorGradingBehaviour();

	[NonSerialized]
	public PostProcessVolume volume;

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		ScriptPlayable<ColorGradingBehaviour> scriptPlayable = ScriptPlayable<ColorGradingBehaviour>.Create(_1, template);
		scriptPlayable.GetBehaviour().volume = volume;
		return scriptPlayable;
	}
}
