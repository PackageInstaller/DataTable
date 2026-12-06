using UnityEngine.Timeline;

namespace SkillTimeline;

[HideInMenu]
[CustomStyle("SignalEmitter")]
public class CustomizedChargeMarker : SkillMarkerBase, AHOBGNHAEDL
{
	public CCBGLMEAPHP ChargeType;

	public CustomizedChargeMarker()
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

	public override AHOBGNHAEDL ILMADLPMDFK(GDEKFHEBPLB DMLAAAJAFLL)
	{
		return this;
	}

	public void GIIBKAMBJND(BOKIHGAIAGG ENHHDNEJIAF)
	{
		switch (ChargeType)
		{
		case CCBGLMEAPHP.CarDrifting:
			ENHHDNEJIAF.ABEJGPBLGOF.LHFMGIIJMGG(ENHHDNEJIAF);
			break;
		case CCBGLMEAPHP.Default:
			ENHHDNEJIAF.ABEJGPBLGOF.JLCPGLLGKOJ(ENHHDNEJIAF);
			break;
		}
	}
}
