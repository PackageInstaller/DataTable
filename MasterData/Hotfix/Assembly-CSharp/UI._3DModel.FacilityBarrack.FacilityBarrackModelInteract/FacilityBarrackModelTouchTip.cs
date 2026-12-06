using UnityEngine;
using UnityEngine.EventSystems;

namespace UI._3DModel.FacilityBarrack.FacilityBarrackModelInteract;

[AddComponentMenu("军营模型/碰撞Tips")]
public class FacilityBarrackModelTouchTip : FacilityBarrackModelInteract, IPointerDownHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler
{
	public ALDJCHNNBFC facilityBarrackModelTouchTipType;

	private Collider KHHLOFLIGBK;

	private Collider HJOOGFPJGEP
	{
		get
		{
			if (null == KHHLOFLIGBK)
			{
				KHHLOFLIGBK = gameObject.GetComponent<Collider>();
			}
			return KHHLOFLIGBK;
		}
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (facilityBarrackModelTouchTipType == ALDJCHNNBFC.PointerDown)
		{
			FLEFDHEIKOO();
		}
	}

	public override void EONEIMBEEIF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		if (null != HJOOGFPJGEP)
		{
			HJOOGFPJGEP.enabled = !flag;
		}
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
	}

	private void FLEFDHEIKOO()
	{
		if (!(null == HJOOGFPJGEP) && !BarrackHelper.JPDJAOLLJPE.IGCOOBEOBAN())
		{
			BarrackHelper.GMOEDEAPDJM.PHBFCOPIAIJ();
		}
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (facilityBarrackModelTouchTipType == ALDJCHNNBFC.BeginDrag)
		{
			FLEFDHEIKOO();
		}
	}
}
