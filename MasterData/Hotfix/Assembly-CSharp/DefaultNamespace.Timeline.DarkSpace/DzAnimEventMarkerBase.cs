using SkillTimeline;
using UnityEngine;
using UnityEngine.Timeline;

namespace DefaultNamespace.Timeline.DarkSpace;

[JDLGJJPAOKN(typeof(DzAnimEventTrack))]
[CustomStyle("SignalEmitter")]
[HideInMenu]
public class DzAnimEventMarkerBase : SkillMarkerBase, AHOBGNHAEDL
{
	[Header("暗区使用")]
	public bool IsDzUse = true;

	public virtual PCIOJFICACJ EventType
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override AHOBGNHAEDL ILMADLPMDFK(GDEKFHEBPLB DMLAAAJAFLL)
	{
		return this;
	}

	public virtual void DGFCIHCNDKP(PDGBPOHCJPD CDJLGOEDNMD)
	{
		if (IsDzUse)
		{
			HPEMFOAJBLD(CDJLGOEDNMD);
		}
	}

	public void GIIBKAMBJND(BOKIHGAIAGG ENHHDNEJIAF)
	{
		ENHHDNEJIAF.ABEJGPBLGOF.FBNNLJAGOHF(this);
	}

	public virtual void HPEMFOAJBLD(PDGBPOHCJPD CDJLGOEDNMD)
	{
	}
}
