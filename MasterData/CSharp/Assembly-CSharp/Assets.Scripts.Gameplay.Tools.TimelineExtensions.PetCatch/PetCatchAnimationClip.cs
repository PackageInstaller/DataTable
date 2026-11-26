using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Assets.Scripts.Gameplay.Tools.TimelineExtensions.PetCatch;

public class PetCatchAnimationClip : BaseClip
{
	[SerializeField]
	public PetCatchAnimationClipBehaviour behavior = new PetCatchAnimationClipBehaviour();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<PetCatchAnimationClipBehaviour>.Create(graph, behavior);
	}
}
