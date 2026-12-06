using UnityEngine.Timeline;

namespace GF2.Cutscene;

[CustomStyle("Camera_XRotate")]
[HideInMenu]
[JDLGJJPAOKN(typeof(CameraTrack))]
public class CameraXRotateTask : CameraTaskBase
{
	public float duration;

	public float xAngle;

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).BLBAAAGAFBD(xAngle, duration, time, CanInterrupt);
		BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).FBNAIMJMFOE(CanInterrupt, time);
		IsCompleted = true;
	}

	public CameraXRotateTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}
}
