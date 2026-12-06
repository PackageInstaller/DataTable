using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[CustomStyle("CameraFollow")]
[JDLGJJPAOKN(typeof(CameraTrack))]
[HideInMenu]
public class CameraFocusTask : CameraTaskBase
{
	public ALBEGEGGPKM.DHPEPKFGOFI m_followtype;

	public uint gridId;

	public uint roleStcId;

	public int actorId;

	public Vector3 Pos;

	public List<int> actorIds;

	private LIHKKCJNFNI m_Actor;

	private List<LIHKKCJNFNI> m_Actors;

	public float duration;

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		m_Actors = new List<LIHKKCJNFNI>();
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		switch (m_followtype)
		{
		case ALBEGEGGPKM.DHPEPKFGOFI.Role:
			BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).BNBCJCHHHJA(roleStcId, duration, time, CanInterrupt);
			break;
		case ALBEGEGGPKM.DHPEPKFGOFI.Grid:
			BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).APCDAHFCCPG(gridId, duration, time, CanInterrupt);
			break;
		case ALBEGEGGPKM.DHPEPKFGOFI.Actor:
			m_Actor = BJNGHCLFJAL.FHFEHEKBHML(actorId);
			BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).KFOMEHBBGKM(m_Actor, duration, time, CanInterrupt);
			break;
		case ALBEGEGGPKM.DHPEPKFGOFI.ActorGroups:
		{
			for (int i = 0; i < actorIds.Count; i++)
			{
				m_Actors.Add(BJNGHCLFJAL.FHFEHEKBHML(actorIds.get_Item(i)));
			}
			BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).OGGGJBAANPD(m_Actors, duration, time, CanInterrupt);
			break;
		}
		case ALBEGEGGPKM.DHPEPKFGOFI.Pos:
			BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).HHNKDMJEBPO(Pos, duration, time, CanInterrupt);
			break;
		}
		BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id).FBNAIMJMFOE(CanInterrupt, time);
		IsCompleted = true;
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public CameraFocusTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE7*/;
	}
}
