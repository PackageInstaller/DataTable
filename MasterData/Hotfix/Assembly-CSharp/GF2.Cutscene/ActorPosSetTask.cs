using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(ActorTrack))]
[CustomStyle("PosSet")]
[HideInMenu]
public class ActorPosSetTask : ActorTaskBase
{
	public enum KBNNOBPPOEN
	{
		None,
		Up,
		Down,
		Right,
		Left
	}

	public KBNNOBPPOEN m_Direction;

	public uint m_GridID;

	public bool isSetGrid;

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (!IsCompleted)
		{
			if (!isSetGrid)
			{
				BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).EDGGOOJDABA(m_Direction);
			}
			else
			{
				BJNGHCLFJAL.FHFEHEKBHML(((ActorTrack)parent).actorID).FBDPGDOINDK(m_GridID, m_Direction);
			}
			IsCompleted = true;
		}
	}

	public ActorPosSetTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}
}
