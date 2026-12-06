using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovMaterialEffectTest : DarKovMonoDebugBase<DebugDarKovMaterialEffectTest>
{
	private static readonly GAOIAFMJJNA[] NHOBLLNICEK = new GAOIAFMJJNA[4]
	{
		GAOIAFMJJNA.UnitCharacter,
		GAOIAFMJJNA.EnemyEntity,
		GAOIAFMJJNA.InterationEntity,
		GAOIAFMJJNA.CoverEntity
	};

	private const string NNOABMEPPBB = "目标选择";

	public uint targetInstanceId;

	public string targetStatus = "未选择";

	private const string KCFJIPFEOIF = "溶解效果";

	[Range(0f, 5f)]
	public float dissolveDelay;

	[Range(0.1f, 10f)]
	public float dissolveDuration = 2f;

	private const string OLOFLPHBBOO = "受击效果";

	private const string LPAPHHNFMAK = "描边效果";

	public bool tutorialOutline;

	public bool occlusionStared;

	private const string CKMICBDHFEI = "透明度/颜色";

	[Range(0f, 1f)]
	public float alphaValue = 1f;

	public Color mainColor = Color.white;

	[Range(0f, 2f)]
	public float saturation = 1f;

	private const string OELDAHMIDEE = "流光/泛光";

	[Range(0f, 5f)]
	public float fluxayRange = 1f;

	public Color fluxayColor = Color.yellow;

	public Color bloomColor = Color.white;

	[Range(0f, 5f)]
	public float bloomIntensity = 1f;

	private const string JBGLBHOPNHB = "边缘光/发光线";

	public Color buffRimColor = Color.cyan;

	public Color shinelineColor = Color.white;

	[Range(0f, 5f)]
	public float shinelineWidth = 1f;

	private const string EHFHGMKOPLH = "隐身效果";

	public bool concealEnabled;

	[Range(0f, 1f)]
	public float concealLerp;

	private const string ALLJEONHKCG = "重置";

	private void CMHPDPOPLNE()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.CMHPDPOPLNE();
			Debug.Log("[MaterialDebug] 已重置颜色");
		}
	}

	private void GBOOEJBFHHJ()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.GBOOEJBFHHJ(mainColor);
			Debug.Log($"[MaterialDebug] 主色调={mainColor}");
		}
	}

	private void KPAJPCHOEPJ()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.KPAJPCHOEPJ(saturation);
			Debug.Log($"[MaterialDebug] 饱和度={saturation}");
		}
	}

	private void KFDHANEDMIN()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.KFDHANEDMIN();
			Debug.Log("[MaterialDebug] 已重置流光");
		}
	}

	private void KGMHJINBNED()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.KIIKEEAJAKM();
			kIOINEHAAON.CMHPDPOPLNE();
			kIOINEHAAON.KFDHANEDMIN();
			kIOINEHAAON.AFKHCIHKKNL(NMBFAHLNFFF: false);
			kIOINEHAAON.DGGKOILCEBJ(1f);
			kIOINEHAAON.MPGBDIGEDLG(NMBFAHLNFFF: false);
			Debug.Log("[MaterialDebug] 已全部清除");
		}
	}

	private NOIBENINIII KMKNOLIJINP()
	{
		if (!HEODGCFIIHL.JLJOLABANJN(targetInstanceId, out var DKCCIKDMMLJ, out var PGJKIKKCAPJ))
		{
			targetStatus = PGJKIKKCAPJ;
			return null;
		}
		return DKCCIKDMMLJ;
	}

	private void NHOIKJBKGMD()
	{
		MKDMKPALHHE mKDMKPALHHE = OCBNPKEEAEG();
		if (mKDMKPALHHE != null)
		{
			mKDMKPALHHE.HKALNJECLMP(occlusionStared);
			Debug.Log($"[MaterialDebug] 遮挡描边 isStared={occlusionStared}");
		}
	}

	private void IAFGKOCDKNF()
	{
		MKDMKPALHHE mKDMKPALHHE = OCBNPKEEAEG();
		if (mKDMKPALHHE != null)
		{
			mKDMKPALHHE.KDOLFPLKILA(dissolveDelay, dissolveDuration);
			Debug.Log($"[MaterialDebug] 播放溶解 delay={dissolveDelay} duration={dissolveDuration}");
		}
	}

	private void NIDLKADBGJI()
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII != null)
		{
			targetInstanceId = nOIBENINIII.DECAHODEMEC;
			BJHFIKDJFEA();
		}
		else
		{
			targetStatus = "主控角色不存在";
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "材质效果测试";
	}

	private void BJHFIKDJFEA()
	{
		NOIBENINIII nOIBENINIII = KMKNOLIJINP();
		if (nOIBENINIII != null)
		{
			MKDMKPALHHE mKDMKPALHHE = nOIBENINIII.DIMLPEDMIBI?.KBDEGDOJFMC;
			targetStatus = ((mKDMKPALHHE != null) ? ("已找到 " + HEODGCFIIHL.LCIMILLLHCL(nOIBENINIII) + " 材质组件✓") : ("已找到 " + HEODGCFIIHL.LCIMILLLHCL(nOIBENINIII) + " 材质组件✗(null)"));
		}
	}

	private void KAOHEJJDPAB()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.KAOHEJJDPAB(fluxayRange, fluxayColor);
			Debug.Log($"[MaterialDebug] 流光 range={fluxayRange} color={fluxayColor}");
		}
	}

	private void NBNEJMDLPAL()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.DNBOGOLLHGD(buffRimColor);
			Debug.Log($"[MaterialDebug] Buff边缘光={buffRimColor}");
		}
	}

	private void NIAFGEAHGDC()
	{
		MKDMKPALHHE mKDMKPALHHE = OCBNPKEEAEG();
		if (mKDMKPALHHE != null)
		{
			mKDMKPALHHE.JNAPHMHLJDI();
			Debug.Log("[MaterialDebug] 播放受击闪白");
		}
	}

	private void LCGFJHBLBNC()
	{
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null)
		{
			Debug.LogWarning("[MaterialDebug] DarKovEntityManager 未初始化");
			return;
		}
		GAOIAFMJJNA[] nHOBLLNICEK = NHOBLLNICEK;
		foreach (GAOIAFMJJNA pAPJDGEPNMB in nHOBLLNICEK)
		{
			List<NOIBENINIII> PLDNADKNAIA = new List<NOIBENINIII>();
			gMHPHGGHCAL.LKOGPJGLDIF(pAPJDGEPNMB, ref PLDNADKNAIA);
			foreach (NOIBENINIII item in PLDNADKNAIA)
			{
				string text = ((item.DIMLPEDMIBI?.KBDEGDOJFMC != null) ? "✓" : "✗");
				Debug.Log("[MaterialDebug] " + HEODGCFIIHL.PPMBKDKNEHO(item) + " MatComp=" + text);
			}
		}
	}

	private void JIDAMKBHIDF()
	{
		MKDMKPALHHE mKDMKPALHHE = OCBNPKEEAEG();
		if (mKDMKPALHHE != null)
		{
			mKDMKPALHHE.MPGBDIGEDLG(tutorialOutline);
			Debug.Log($"[MaterialDebug] 引导描边={tutorialOutline}");
		}
	}

	private void EHGONFFPDJO()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.KIIKEEAJAKM();
			Debug.Log("[MaterialDebug] 已清除溶解");
		}
	}

	private KIOINEHAAON HDPFFPLFGCA()
	{
		NOIBENINIII nOIBENINIII = KMKNOLIJINP();
		if (nOIBENINIII == null)
		{
			Debug.LogWarning($"[MaterialDebug] 未找到 InstanceId={targetInstanceId} 的实体，请先查找目标");
			return null;
		}
		if (nOIBENINIII.DIMLPEDMIBI == null || !nOIBENINIII.DIMLPEDMIBI.MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			Debug.LogWarning($"[MaterialDebug] InstanceId={targetInstanceId} 没有加载 GameObject");
			return null;
		}
		KIOINEHAAON kIOINEHAAON = KIOINEHAAON.HDPFFPLFGCA(BPNAMLNEDMJ, JKFPMJLPPCG: true, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat);
		if (kIOINEHAAON == null)
		{
			Debug.LogWarning($"[MaterialDebug] InstanceId={targetInstanceId} 没有 MaterialEffectControl");
			return null;
		}
		return kIOINEHAAON;
	}

	private void NFBKGLPBDJO()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.INKEHIOMEIF(bloomColor);
			kIOINEHAAON.KLAJNJKGGHF(bloomIntensity);
			Debug.Log($"[MaterialDebug] 泛光 color={bloomColor} intensity={bloomIntensity}");
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Read out of bounds.*/;
	}

	private void LGDEGGKAEDL()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.AFKHCIHKKNL(concealEnabled);
			kIOINEHAAON.GKIGCMNOPFK(concealLerp);
			Debug.Log($"[MaterialDebug] 隐身 enabled={concealEnabled} lerp={concealLerp}");
		}
	}

	private ValueDropdownList<uint> HJMNDGKHAIC()
	{
		return HEODGCFIIHL.IGKDFJBJCOP(NHOBLLNICEK);
	}

	private void DGGKOILCEBJ()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.DGGKOILCEBJ(alphaValue);
			Debug.Log($"[MaterialDebug] 透明度={alphaValue}");
		}
	}

	private MKDMKPALHHE OCBNPKEEAEG()
	{
		NOIBENINIII nOIBENINIII = KMKNOLIJINP();
		if (nOIBENINIII == null)
		{
			Debug.LogWarning($"[MaterialDebug] 未找到 InstanceId={targetInstanceId} 的实体，请先查找目标");
			return null;
		}
		MKDMKPALHHE mKDMKPALHHE = nOIBENINIII.DIMLPEDMIBI?.KBDEGDOJFMC;
		if (mKDMKPALHHE == null)
		{
			Debug.LogWarning($"[MaterialDebug] InstanceId={targetInstanceId} 没有 DarKovUnitMaterialVHComp");
			return null;
		}
		return mKDMKPALHHE;
	}

	private void MLCKLLEGGKP()
	{
		KIOINEHAAON kIOINEHAAON = HDPFFPLFGCA();
		if (kIOINEHAAON != null)
		{
			kIOINEHAAON.EMKJMNIPIHO(shinelineColor);
			kIOINEHAAON.JFGBOLHOGAF(shinelineWidth);
			Debug.Log($"[MaterialDebug] 发光线 color={shinelineColor} width={shinelineWidth}");
		}
	}
}
