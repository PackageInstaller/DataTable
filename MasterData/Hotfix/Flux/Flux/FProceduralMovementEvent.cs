using UnityEngine;

namespace Flux;

[FEvent("Utility/ProceduralMovement", typeof(FProceduralMovementTrack))]
public class FProceduralMovementEvent : FEvent
{
	public FProceduralMovementEventData Data;

	private float preDuration;

	private void OnValidate()
	{
		if (_track != null && Sequence != null && Data.duration != 0f && !Mathf.Approximately(preDuration, Data.duration))
		{
			int length = (int)(Data.duration * (float)Sequence.FrameRate);
			Length = length;
			preDuration = Data.duration;
		}
	}
}
