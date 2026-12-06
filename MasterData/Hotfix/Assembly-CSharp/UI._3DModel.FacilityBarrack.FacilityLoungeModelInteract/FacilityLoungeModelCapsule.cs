using CommonFrameWork;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;

[AddComponentMenu("休息室模型/Capsule休息室碰撞触发")]
public class FacilityLoungeModelCapsule : FacilityLoungeModelInteract, IPointerDownHandler, IEventSystemHandler
{
	public const uint FacilityBarrackModelEvent = 31010u;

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

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.HallScene || Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.Lounge)
		{
			KNADEHHDPEF();
		}
	}

	public FacilityLoungeModelCapsule()
	{
		facilityLoungeModelExcuteEnum = FAMGGOOGBPM.None;
	}

	internal override uint KDPKPGFBFNK()
	{
		return 31010u;
	}

	public override void DOPEPMNAEKH()
	{
		base.DOPEPMNAEKH();
		facilityLoungeModelInteractMessage = new NPMKFBENPNB(facilityLoungeModelExcuteEnum, null);
	}
}
