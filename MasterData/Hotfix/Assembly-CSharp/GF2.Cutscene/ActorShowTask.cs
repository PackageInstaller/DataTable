using UnityEngine.Timeline;

namespace GF2.Cutscene;

[CustomStyle("Born")]
[JDLGJJPAOKN(typeof(ActorTrack))]
[HideInMenu]
public class ActorShowTask : ActorTaskBase
{
	public bool Enable = true;

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (!IsCompleted)
		{
			if (Enable)
			{
				BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).KBJKNDFOAPD();
			}
			else
			{
				BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).HKCDNOJILOK();
			}
			IsCompleted = true;
		}
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}
}
