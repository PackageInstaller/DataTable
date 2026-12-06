using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(ActorTrack))]
[CustomStyle("ActorHolographicEffect")]
[HideInMenu]
public class ActorHolographicEffect : ActorTaskBase
{
	public bool Lock;

	public float HolographicIntensity = 0.33f;

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (!IsCompleted)
		{
			BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).BOFCADAPIDH(Lock, HolographicIntensity);
			IsCompleted = true;
		}
	}
}
