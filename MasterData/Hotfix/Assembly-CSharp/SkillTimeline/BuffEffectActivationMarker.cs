using CommonFrameWork;
using UnityEngine.Timeline;

namespace SkillTimeline;

[HideInMenu]
[JDLGJJPAOKN(typeof(UtilityTrack))]
[CustomStyle("SignalEmitter")]
public class BuffEffectActivationMarker : SkillMarkerBase, AHOBGNHAEDL
{
	public int BuffId;

	public bool Enable;

	public void GIIBKAMBJND(BOKIHGAIAGG ENHHDNEJIAF)
	{
		FOLIEOFGDCF fOLIEOFGDCF = ENHHDNEJIAF.HMCIPCHCCCH?.HDNOFLPMLOE;
		if (fOLIEOFGDCF != null)
		{
			long hOLICCINOFK = fOLIEOFGDCF.GPNEDNDNELJ;
			Singleton<INILNBIPACN>.Instance.MBKPDHFAGGH(hOLICCINOFK, BuffId, Enable, EPIBIBLEICL: false);
		}
	}

	public BuffEffectActivationMarker()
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
}
