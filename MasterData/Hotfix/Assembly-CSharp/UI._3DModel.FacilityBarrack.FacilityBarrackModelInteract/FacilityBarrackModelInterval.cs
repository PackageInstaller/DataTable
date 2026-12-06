using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UniRx;
using UnityEngine;

namespace UI._3DModel.FacilityBarrack.FacilityBarrackModelInteract;

[AddComponentMenu("军营模型/idle延时触发")]
public class FacilityBarrackModelInterval : FacilityBarrackModelInteract
{
	private float BBEMADFJCNO;

	private GameObject AFEMFOIDIEC;

	private bool PCJNEGKHOAE;

	private float MHNLELMDLHI;

	public const uint FacilityBarrackModelEvent = 31002u;

	private List<string> GHLOKOLHEIP = new List<string> { "UIChrPowerUpPanelV3", "UIBarrackChangeSkinPanel" };

	public override void OnDestroy()
	{
		base.OnDestroy();
		FKBEHNIDJED();
	}

	internal override uint KDPKPGFBFNK()
	{
		return 31002u;
	}

	public override void DOPEPMNAEKH()
	{
		base.DOPEPMNAEKH();
		Subscribe?.Dispose();
		Subscribe = Observable.EveryUpdate().Delay(TimeSpan.FromSeconds(MHNLELMDLHI)).Subscribe((long EPKAPFGDHLC) =>
		{
			if (!(null == BarrackHelper.JPDJAOLLJPE) && BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.DPAONIEANNM() && enabled && gameObject.activeInHierarchy)
			{
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
				if (mCCHHLJGDBF != null && !GHLOKOLHEIP.Contains(mCCHHLJGDBF.LLODOHKONNJ.DBGCAJNPJCA))
				{
					BBEMADFJCNO = 0f;
				}
				else if (BarrackHelper.JNODPEICECO.HAFOJLFGHPJ != null && BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.EOICOPLMKAL != null && !BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.EOICOPLMKAL.AFJBHENALFN)
				{
					if (BBEMADFJCNO > 0f)
					{
						BBEMADFJCNO -= Time.deltaTime;
					}
					else if (BarrackHelper.JPDJAOLLJPE.FacilityBarrackModelTimelineState == MLGDLPGIOHC.Stop && BarrackHelper.JNODPEICECO.HAFOJLFGHPJ != null && BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.JDMDPCBIMCL(FFNJFLLKPJB.BarrackIdle))
					{
						KNADEHHDPEF();
					}
				}
			}
		});
	}

	public override void FKBEHNIDJED()
	{
		base.FKBEHNIDJED();
		BBEMADFJCNO = 0f;
		MHNLELMDLHI = 0f;
		if (!(BarrackHelper.IMEHFOJFKKB == null))
		{
			if (PCJNEGKHOAE)
			{
				BarrackHelper.JPDJAOLLJPE.BGHJLCCKBDB(AFEMFOIDIEC);
			}
			else
			{
				BarrackHelper.JPDJAOLLJPE.CNMIIGPMJFL();
			}
		}
	}

	public FacilityBarrackModelInterval()
	{
		facilityBarrackModelExcuteEnum = NKMLDIEEAHL.Idle;
		facilityBarrackModelInteractMessage = new HCDHDIEDHGC(facilityBarrackModelExcuteEnum, null);
	}

	public void KGEMLJGKJKI(GameObject AGFOOEIJDHF)
	{
		AFEMFOIDIEC = AGFOOEIJDHF;
		PCJNEGKHOAE = true;
	}

	public override void EONEIMBEEIF(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	public override void OnEnable()
	{
		base.OnEnable();
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if (mCCHHLJGDBF != null && GHLOKOLHEIP.Contains(mCCHHLJGDBF.LLODOHKONNJ.DBGCAJNPJCA))
		{
			DOPEPMNAEKH();
		}
	}

	public void OBNJKCHELJC(float FIKGBNBAOAI)
	{
		BBEMADFJCNO = FIKGBNBAOAI;
	}

	[CompilerGenerated]
	private void JAAPEPBDMDI(long EPKAPFGDHLC)
	{
		if (null == BarrackHelper.JPDJAOLLJPE || !BarrackHelper.JPLAOKPLEJF.OFGMEIJKOIF.DPAONIEANNM() || !enabled || !gameObject.activeInHierarchy)
		{
			return;
		}
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL();
		if (mCCHHLJGDBF != null && !GHLOKOLHEIP.Contains(mCCHHLJGDBF.LLODOHKONNJ.DBGCAJNPJCA))
		{
			BBEMADFJCNO = 0f;
		}
		else if (BarrackHelper.JNODPEICECO.HAFOJLFGHPJ != null && BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.EOICOPLMKAL != null && !BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.EOICOPLMKAL.AFJBHENALFN)
		{
			if (BBEMADFJCNO > 0f)
			{
				BBEMADFJCNO -= Time.deltaTime;
			}
			else if (BarrackHelper.JPDJAOLLJPE.FacilityBarrackModelTimelineState == MLGDLPGIOHC.Stop && BarrackHelper.JNODPEICECO.HAFOJLFGHPJ != null && BarrackHelper.JNODPEICECO.HAFOJLFGHPJ.JDMDPCBIMCL(FFNJFLLKPJB.BarrackIdle))
			{
				KNADEHHDPEF();
			}
		}
	}

	public override void OnDisable()
	{
		base.OnDisable();
		FKBEHNIDJED();
	}

	public void IDOJMDGPIGG(float HDONKAAPFGN)
	{
		MHNLELMDLHI = HDONKAAPFGN;
		DOPEPMNAEKH();
	}
}
