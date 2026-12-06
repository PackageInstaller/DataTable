using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[JDLGJJPAOKN(typeof(NormalActionTrack))]
[CustomStyle("Talk")]
public class DialogueTask : NormalTaskBase
{
	public uint Groupid;

	private GAFOPEFOJHC m_command;

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		IsCompleted = false;
		m_command = BJNGHCLFJAL.MKMPDPDLKNA(Groupid);
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		if (m_command.HEBCDIMGLLG)
		{
			BJNGHCLFJAL.ELHJIMPPAAM();
			IsCompleted = true;
		}
	}
}
