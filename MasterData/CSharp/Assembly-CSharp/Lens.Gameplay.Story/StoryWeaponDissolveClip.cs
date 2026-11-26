using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryWeaponDissolveClip : PlayableAsset, ITimelineClipAsset
{
	public StoryWeaponDissolveBehaviour template = new StoryWeaponDissolveBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryWeaponDissolveBehaviour>.Create(graph, template);
	}
}
