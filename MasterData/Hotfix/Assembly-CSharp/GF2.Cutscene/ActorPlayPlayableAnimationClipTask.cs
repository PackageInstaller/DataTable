using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[JDLGJJPAOKN(typeof(ActorTrack))]
public class ActorPlayPlayableAnimationClipTask : ActorTaskBase
{
	public string formatAnimClipName;

	private DCDGFNLILCJ m_command;

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		if (m_command.EJDNGDNKGOK())
		{
			IsCompleted = true;
		}
	}

	public ActorPlayPlayableAnimationClipTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		if (string.IsNullOrWhiteSpace(formatAnimClipName))
		{
			IsCompleted = true;
			return;
		}
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		m_command = BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).BKLDAABCHJM(formatAnimClipName);
	}

	public override void GHADIKFOCJJ(IPMMENMINMA BJNGHCLFJAL)
	{
		m_command.CMDIPCEEPHO();
	}
}
