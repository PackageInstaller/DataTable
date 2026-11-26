using System;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

[Serializable]
public class PetCatchTimelineEventArgs
{
	public float cameraMoveDistance;

	public float cameraMoveTime;

	public bool playAudio;

	public string audioEvent;
}
