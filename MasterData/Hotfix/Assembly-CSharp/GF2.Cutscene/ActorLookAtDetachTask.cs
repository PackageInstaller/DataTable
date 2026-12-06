using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[CustomStyle("LookAtDetach")]
[JDLGJJPAOKN(typeof(ActorTrack))]
public class ActorLookAtDetachTask : ActorTaskBase
{
	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public ActorLookAtDetachTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (!IsCompleted)
		{
			BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).BOPGPNCEJHM();
			IsCompleted = true;
		}
	}
}
