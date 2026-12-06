using CommonFrameWork;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[CustomStyle("CameraDepthBlur")]
[JDLGJJPAOKN(typeof(CameraTrack))]
public class CameraBlurTask : CameraTaskBase
{
	public bool enable;

	public float minDistance;

	public float maxDistance;

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		if (enable)
		{
			Singleton<GHGCBIIEHFO>.Instance.NKJGKHAJDBN(minDistance, maxDistance);
		}
		else
		{
			Singleton<GHGCBIIEHFO>.Instance.EKPPLAFCKAO();
		}
		IsCompleted = true;
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public CameraBlurTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}
}
