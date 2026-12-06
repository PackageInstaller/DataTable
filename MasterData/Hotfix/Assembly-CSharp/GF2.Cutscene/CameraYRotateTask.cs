using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(CameraTrack))]
[CustomStyle("Camera_YRotate")]
[HideInMenu]
public class CameraYRotateTask : CameraTaskBase
{
	public float duration;

	public float yAngle;

	public CameraYRotateTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).ILIHDJBJCAD(yAngle, duration, time, CanInterrupt);
		BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).FBNAIMJMFOE(CanInterrupt, time);
		IsCompleted = true;
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}
}
