using UnityEngine;
using UnityEngine.Timeline;

namespace SkillTimeline;

[JDLGJJPAOKN(typeof(BuffMarkerTrack))]
[CustomStyle("SignalEmitter")]
[HideInMenu]
public class SpecificBuffMarker : BuffMarker
{
	[SerializeField]
	private uint m_BuffId;

	public uint BuffId => m_BuffId;

	public override AHOBGNHAEDL ILMADLPMDFK(GDEKFHEBPLB DMLAAAJAFLL)
	{
		return this;
	}

	public override void GIIBKAMBJND(BOKIHGAIAGG ENHHDNEJIAF)
	{
		ENHHDNEJIAF.ABEJGPBLGOF.NILJBAPIIHD(ENHHDNEJIAF.HMCIPCHCCCH, m_BuffId);
	}
}
