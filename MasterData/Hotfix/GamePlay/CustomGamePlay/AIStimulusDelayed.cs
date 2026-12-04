using System;

namespace CustomGamePlay;

public struct AIStimulusDelayed(float indeliveryTime, uint inListenerID, FAISenseSourceId inInstigatorId, AIStimulus inStimulus) : IComparable<AIStimulusDelayed>
{
	public float deliveryTime = indeliveryTime;

	public uint listenerID = inListenerID;

	public FAISenseSourceId instigatorId = inInstigatorId;

	public AIStimulus stimulus = inStimulus;

	public int CompareTo(AIStimulusDelayed other)
	{
		if (deliveryTime < other.deliveryTime)
		{
			return -1;
		}
		if (deliveryTime > other.deliveryTime)
		{
			return 1;
		}
		return 0;
	}
}
