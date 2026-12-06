using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[JDLGJJPAOKN(typeof(ActorTrack))]
public class ActorPlayTempMorphTask : ActorTaskBase
{
	[Range(0.1f, 10f)]
	[SerializeField]
	private float duration = 0.4f;

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).PFFOHOBMEAH(duration);
		IsCompleted = true;
	}
}
