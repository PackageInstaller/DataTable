using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.EntityShowUp;

[Serializable]
[ExcludeFromPreset]
[TrackClipType(typeof(ContinuousAniClip))]
[TrackBindingType(typeof(Transform))]
[TrackColor(0f, 1f, 0.75f)]
[DisplayName("实体出场/实体连续动作轨道")]
public class ContinuousAniTrack : TrackAsset
{
	protected override void OnCreateClip(TimelineClip clip)
	{
		base.OnCreateClip(clip);
		(clip.asset as ContinuousAniClip).track = this;
	}

	public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
	{
	}
}
