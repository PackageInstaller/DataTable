using UnityEngine.Timeline;

namespace SkillTimeline;

[JDLGJJPAOKN(typeof(ResultMarkerTrack))]
[CustomStyle("SignalEmitter")]
[HideInMenu]
public class ResultMarker : SkillMarkerBase, AHOBGNHAEDL, APIBPPOODDD
{
	public PJMGLJMCBAL ResultType;

	public PJMGLJMCBAL Type => ResultType;

	public override AHOBGNHAEDL ILMADLPMDFK(GDEKFHEBPLB DMLAAAJAFLL)
	{
		return this;
	}

	public void GIIBKAMBJND(BOKIHGAIAGG ENHHDNEJIAF)
	{
		if (ResultType == PJMGLJMCBAL.Heal || ResultType == PJMGLJMCBAL.SpecialRecovery)
		{
			ENHHDNEJIAF.ABEJGPBLGOF.GLCLLFJKKEH(ENHHDNEJIAF.HMCIPCHCCCH, ResultType);
		}
		else
		{
			ENHHDNEJIAF.ABEJGPBLGOF.CLFEDKLDAMH(ENHHDNEJIAF.HMCIPCHCCCH, ResultType);
		}
	}

	public ResultMarker()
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
}
