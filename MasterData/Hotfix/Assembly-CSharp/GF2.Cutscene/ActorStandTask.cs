using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(ActorTrack))]
[CustomStyle("Stand")]
[HideInMenu]
public class ActorStandTask : ActorTaskBase
{
	private DCDGFNLILCJ m_command;

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (!IsCompleted)
		{
			m_command = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).GJOAJDLCINI();
		}
	}

	public override void GHADIKFOCJJ(IPMMENMINMA BJNGHCLFJAL)
	{
		m_command.CMDIPCEEPHO();
	}

	public ActorStandTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		if (m_command.EJDNGDNKGOK())
		{
			IsCompleted = true;
		}
	}
}
