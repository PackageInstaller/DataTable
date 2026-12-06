using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(CameraTrack))]
[CustomStyle("Camera_ZRotate")]
[HideInMenu]
public class CameraZRotateTask : CameraTaskBase
{
	public float duration;

	public float zAngle;

	public CameraZRotateTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).AJGNPGBMIND(zAngle, duration, time, CanInterrupt);
		BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).FBNAIMJMFOE(CanInterrupt, time);
		IsCompleted = true;
	}
}
