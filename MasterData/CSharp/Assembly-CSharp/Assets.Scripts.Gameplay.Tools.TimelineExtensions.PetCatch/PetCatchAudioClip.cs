using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Assets.Scripts.Gameplay.Tools.TimelineExtensions.PetCatch;

public class PetCatchAudioClip : BaseClip
{
	public EPetCatchTimelineEventType petCatchTimelineEventType = EPetCatchTimelineEventType.Timeline_PlayAudio;

	public PetCatchTimelineEventArgs petCatchTimelineEventArgs = new PetCatchTimelineEventArgs();

	[SerializeField]
	public PetCatchAudioClipBehaviour clip = new PetCatchAudioClipBehaviour();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		petCatchTimelineEventArgs.playAudio = true;
		return ScriptPlayable<PetCatchAudioClipBehaviour>.Create(graph, clip);
	}
}
