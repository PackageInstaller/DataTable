using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

[Serializable]
public class PetCatchLoopClip : BaseClip
{
	[SerializeField]
	[HideInInspector]
	public PetCatchLoopClipBehaviour clip = new PetCatchLoopClipBehaviour();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		clip.petCatchTimeline = owner.GetComponentInParent<IPetCatchTimeline>();
		clip.clipAsset = this;
		return ScriptPlayable<PetCatchLoopClipBehaviour>.Create(graph, clip);
	}
}
