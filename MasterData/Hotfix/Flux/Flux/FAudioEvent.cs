using UnityEngine;

namespace Flux;

[FEvent("Audio/PlayAudio", typeof(FAudioTrack))]
public class FAudioEvent : FEvent
{
	[SerializeField]
	public FAudioEventData Data;
}
