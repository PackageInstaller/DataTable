using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.EntityShowUp;

[Serializable]
[ExcludeFromPreset]
[TrackClipType(typeof(MontageAniClip))]
[TrackBindingType(typeof(Transform))]
[TrackColor(0f, 1f, 0f)]
[DisplayName("实体出场/实体出场动作轨道(动作可带出)")]
public class MontageAniTrack : TrackAsset
{
	protected override void OnCreateClip(TimelineClip clip)
	{
		base.OnCreateClip(clip);
		(clip.asset as MontageAniClip).track = this;
	}

	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
	{
	}
}
