using UnityEngine;

namespace UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;

[AddComponentMenu("休息室模型/休息室idle延时触发")]
public class FacilityLoungeModelInterval : FacilityLoungeModelInteract
{
	private float BBEMADFJCNO;

	private float MHNLELMDLHI;

	public const uint FacilityLoungeModelEvent = 31011u;

	public override void EONEIMBEEIF(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	internal override uint KDPKPGFBFNK()
	{
		return 31011u;
	}

	public override void DOPEPMNAEKH()
	{
	}

	public void OBNJKCHELJC(float FIKGBNBAOAI)
	{
		BBEMADFJCNO = FIKGBNBAOAI;
	}

	public override void OnDisable()
	{
		base.OnDisable();
		FKBEHNIDJED();
	}

	public FacilityLoungeModelInterval()
	{
		facilityLoungeModelExcuteEnum = FAMGGOOGBPM.Idle;
		facilityLoungeModelInteractMessage = new NPMKFBENPNB(facilityLoungeModelExcuteEnum, null);
	}

	public override void OnEnable()
	{
		base.OnEnable();
		DOPEPMNAEKH();
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		FKBEHNIDJED();
	}

	public void IDOJMDGPIGG(float HDONKAAPFGN)
	{
		MHNLELMDLHI = HDONKAAPFGN;
		DOPEPMNAEKH();
	}
}
