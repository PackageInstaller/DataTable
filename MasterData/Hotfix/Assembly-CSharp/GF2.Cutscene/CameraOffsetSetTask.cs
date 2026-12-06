using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(CameraTrack))]
[CustomStyle("CameraDistance")]
[HideInMenu]
public class CameraOffsetSetTask : CameraTaskBase
{
	public float duration;

	public float mindistance;

	public bool mandatorySet;

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).HJJIPPCMPDJ(mindistance, duration, time, CanInterrupt, mandatorySet);
		BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).FBNAIMJMFOE(CanInterrupt, time);
		IsCompleted = true;
	}

	public CameraOffsetSetTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}
}
