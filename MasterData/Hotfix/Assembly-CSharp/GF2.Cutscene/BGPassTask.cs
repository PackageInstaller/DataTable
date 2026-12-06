using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[JDLGJJPAOKN(typeof(CameraTrack))]
[CustomStyle("CameraDepthBlur")]
public class BGPassTask : CameraTaskBase
{
	public bool enable;

	public bool gunEnable;

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		BJNGHCLFJAL.FLKIAOBGPDO(enable);
		BJNGHCLFJAL.BJCMACILDEI(gunEnable);
		IsCompleted = true;
	}

	public BGPassTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}
}
