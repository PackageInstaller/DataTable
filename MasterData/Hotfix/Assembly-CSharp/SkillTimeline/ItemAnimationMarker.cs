using System;
using UnityEngine.Timeline;

namespace SkillTimeline;

[JDLGJJPAOKN(typeof(AnimationMarkerTrack))]
[CustomStyle("SignalEmitter")]
[HideInMenu]
public class ItemAnimationMarker : SkillMarkerBase, AHOBGNHAEDL
{
	public EMNADILLNLD ParamType;

	public string ParamValueName;

	public int ParamValue;

	public uint ObjectId;

	public bool SupportMultipleObjectId;

	public uint[] MultipleObjectIds;

	[NonSerialized]
	public int TriggerBuffId;

	public override AHOBGNHAEDL ILMADLPMDFK(GDEKFHEBPLB DMLAAAJAFLL)
	{
		TriggerBuffId = DMLAAAJAFLL.FOJAPDMNOAP;
		return this;
	}

	public ItemAnimationMarker()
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
		ENHHDNEJIAF.ABEJGPBLGOF.EOLBEHCADKH(this);
	}
}
