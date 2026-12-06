using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[CustomStyle("Camera_SwitchMode")]
[JDLGJJPAOKN(typeof(CameraTrack))]
public class SwitchCameraModeTask : CameraTaskBase
{
	public KJGEHHLCMEP Mode;

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).HNPHKAPEDGL(Mode);
		IsCompleted = true;
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public SwitchCameraModeTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}
}
