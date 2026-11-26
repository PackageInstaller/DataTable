using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.EntityShowUp;

[DisplayName("实体连续动作轨道")]
public class ContinuousAniClip : AvatarAnimationPlayableAsset
{
	[Serializable]
	public struct AniState
	{
		public string aniState;

		public float blendInDuration;

		public float exitNormalTime;
	}

	public ContinuousAniPlayable playable = new ContinuousAniPlayable();

	public TrackAsset track;

	public List<AniState> baseClips = new List<AniState>();

	public new ClipCaps clipCaps { get; }

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		PlayableDirector component = owner.GetComponent<PlayableDirector>();
		if (component == null)
		{
			return Playable.Null;
		}
		ScriptPlayable<ContinuousAniPlayable> scriptPlayable = ScriptPlayable<ContinuousAniPlayable>.Create(graph, playable);
		ContinuousAniPlayable behaviour = scriptPlayable.GetBehaviour();
		behaviour.clips = baseClips.ToArray();
		behaviour._trans = component.GetGenericBinding(track) as Transform;
		behaviour.ReopenStoryReplaceEntity();
		return scriptPlayable;
	}
}
