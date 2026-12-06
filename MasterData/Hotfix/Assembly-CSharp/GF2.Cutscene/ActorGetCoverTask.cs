using UnityEngine.Timeline;

namespace GF2.Cutscene;

[CustomStyle("GetCover")]
[JDLGJJPAOKN(typeof(ActorTrack))]
[HideInMenu]
public class ActorGetCoverTask : ActorTaskBase
{
	private DCDGFNLILCJ m_command;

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

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (!IsCompleted)
		{
			m_command = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).BBKIEPDCHKC();
		}
	}

	public ActorGetCoverTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}
}
