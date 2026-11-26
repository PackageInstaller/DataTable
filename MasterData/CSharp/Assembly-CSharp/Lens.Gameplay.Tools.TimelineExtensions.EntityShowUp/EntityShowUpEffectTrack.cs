using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.EntityShowUp;

[Serializable]
[TrackClipType(typeof(EntityShowUpEffectClip))]
[TrackBindingType(typeof(Transform))]
[DisplayName("实体出场/实体出场特效轨道(特效可带出)")]
public class EntityShowUpEffectTrack : TrackAsset
{
	protected override void OnCreateClip(TimelineClip clip)
	{
		base.OnCreateClip(clip);
		if (clip.asset is EntityShowUpEffectClip entityShowUpEffectClip)
		{
			entityShowUpEffectClip.SetTrack(this);
		}
	}
}
