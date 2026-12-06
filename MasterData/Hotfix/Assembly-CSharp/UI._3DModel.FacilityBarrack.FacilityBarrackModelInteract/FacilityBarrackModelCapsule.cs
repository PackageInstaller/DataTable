using UnityEngine;
using UnityEngine.EventSystems;

namespace UI._3DModel.FacilityBarrack.FacilityBarrackModelInteract;

[AddComponentMenu("军营模型/Capsule碰撞触发")]
[RequireComponent(typeof(CapsuleCollider))]
public class FacilityBarrackModelCapsule : FacilityBarrackModelInteract, IPointerDownHandler, IEventSystemHandler
{
	public const uint FacilityBarrackModelEvent = 31001u;

	private CapsuleCollider JKPKEKEAMIF;

	public CapsuleCollider MFIPDGHDJDG
	{
		get
		{
			if (null == JKPKEKEAMIF)
			{
				JKPKEKEAMIF = gameObject.GetComponent<CapsuleCollider>();
			}
			return JKPKEKEAMIF;
		}
	}

	internal override uint KDPKPGFBFNK()
	{
		return 31001u;
	}

	public override void DOPEPMNAEKH()
	{
		base.DOPEPMNAEKH();
		facilityBarrackModelInteractMessage = new HCDHDIEDHGC(facilityBarrackModelExcuteEnum, null);
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (!BarrackHelper.JPDJAOLLJPE.IGCOOBEOBAN())
		{
			BarrackHelper.GMOEDEAPDJM.PHBFCOPIAIJ();
		}
		else
		{
			KNADEHHDPEF();
		}
	}

	public FacilityBarrackModelCapsule()
	{
		facilityBarrackModelExcuteEnum = NKMLDIEEAHL.None;
	}
}
