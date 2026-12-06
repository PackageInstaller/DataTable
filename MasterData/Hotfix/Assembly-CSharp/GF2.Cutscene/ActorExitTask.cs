using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[CustomStyle("Exit")]
[JDLGJJPAOKN(typeof(ActorTrack))]
public class ActorExitTask : ActorTaskBase
{
	private DCDGFNLILCJ m_command;

	public ActorExitTask()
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
			m_command = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).EBOAIFHGNCL();
		}
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		if (m_command.EJDNGDNKGOK())
		{
			IsCompleted = true;
		}
	}

	public override void GHADIKFOCJJ(IPMMENMINMA BJNGHCLFJAL)
	{
		m_command.CMDIPCEEPHO();
	}
}
