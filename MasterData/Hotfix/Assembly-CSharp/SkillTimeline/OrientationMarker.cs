using UnityEngine;
using UnityEngine.Timeline;

namespace SkillTimeline;

[CustomStyle("SignalEmitter")]
[HideInMenu]
public class OrientationMarker : SkillMarkerBase, AHOBGNHAEDL
{
	public int frameCount;

	public bool enableAngle;

	public Vector3 angle;

	public OrientationMarker()
	{
		//IL_0004: Invalid comparison between F4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0003: Stack underflow*/ >= (float)/*Error near IL_0003: ldarg 3 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void GIIBKAMBJND(BOKIHGAIAGG ENHHDNEJIAF)
	{
		if (enableAngle)
		{
			ENHHDNEJIAF.ABEJGPBLGOF.KEGNMDBEALA(frameCount, angle, ENHHDNEJIAF.HMCIPCHCCCH);
		}
		else
		{
			ENHHDNEJIAF.ABEJGPBLGOF.MPPDGCCHJLM(frameCount, ENHHDNEJIAF.HMCIPCHCCCH);
		}
	}

	public override AHOBGNHAEDL ILMADLPMDFK(GDEKFHEBPLB DMLAAAJAFLL)
	{
		return this;
	}
}
