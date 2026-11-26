using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public class CameraShakeClip : PlayableAsset, ITimelineClipAsset
{
	public CameraShakeBehaviour behaviour = new CameraShakeBehaviour();

	public ClipCaps clipCaps => ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<CameraShakeBehaviour>.Create(graph);
	}
}
