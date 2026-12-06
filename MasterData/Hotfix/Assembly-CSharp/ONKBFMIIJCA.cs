using System.Collections.Generic;
using CommonFrameWork;
using DarkSpace;
using UnityEngine;

public class ONKBFMIIJCA : PFBMJGNNMAN
{
	private Dictionary<string, DNGBADFNOGL> FBCANIAECFB;

	public static void LEIFMGONOBK(string LJOKKHADJFE, GameObject BPNAMLNEDMJ, HGDAPNHKOBM CINJEKNFILK)
	{
		OCPKOJOMJJE.IBHLNCGFODE(BPNAMLNEDMJ, KBEBLHEANKM.EKCHDEJJGGA);
		Animator component = BPNAMLNEDMJ.GetComponent<Animator>();
		if (CINJEKNFILK == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("modelConfig = null path = " + LJOKKHADJFE);
			return;
		}
		if (null == component)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"模型配置 = {CINJEKNFILK.BJHIGAPDGBP} path = {LJOKKHADJFE} 没有Animator");
			return;
		}
		component.applyRootMotion = true;
		DzEntityMono dzEntityMono = BPNAMLNEDMJ.GGIKAPJFCNL<DzEntityMono>();
		if (null == dzEntityMono)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"模型配置 = {CINJEKNFILK.BJHIGAPDGBP} path = {LJOKKHADJFE} unitView is null ");
			return;
		}
		Collider[] componentsInChildren = BPNAMLNEDMJ.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = true;
		}
		dzEntityMono.KEAFIJMCBLI(LJOKKHADJFE);
		dzEntityMono.NPDMGKJOMDO();
		if (string.IsNullOrEmpty(CINJEKNFILK.EIGPALCHFJA))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"模型配置 = {CINJEKNFILK.BJHIGAPDGBP} path = {LJOKKHADJFE} darkzone_ac is null 没有匹配的怪物OverriderAnimatorController");
			return;
		}
		LODCustomGroup component2 = BPNAMLNEDMJ.GetComponent<LODCustomGroup>();
		if (null != component2)
		{
			component2.FMIGCLBEFLP(1, BOGLNCMNGGG: true);
			component2.FOILKELLMPC(1);
		}
		JOFMHNMIHKO jOFMHNMIHKO = dzEntityMono.DABMFHCKJLB<JOFMHNMIHKO>(OJBOOLFJPHN.DzAniBindComp);
		if (jOFMHNMIHKO == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"模型配置 = {CINJEKNFILK.BJHIGAPDGBP} path = {LJOKKHADJFE} DzAniBindComp is null ");
			return;
		}
		jOFMHNMIHKO.BOKMAPANOCM(JOFMHNMIHKO.IGJCPHLNCCA.DzGame, CKABOMNFOLJ.EOABALJCEFF(CINJEKNFILK));
		jOFMHNMIHKO.BHAJMOPLCHL(JOFMHNMIHKO.IGJCPHLNCCA.DzGame);
		BPNAMLNEDMJ.transform.position = Vector3.zero;
	}

	public HBNAENDIDKG PAJHHCAJDON(uint HHKEBEGADAH)
	{
		DDFBCBCFPEC dataById = LKPKEOCIFAI.OEJADHNKMHD.GetDataById(HHKEBEGADAH);
		if (dataById.FPGEFLMBLHH == 0 && dataById.CHBKGJDCMGI == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("GetMonsterModeConfig mapDataId" + HHKEBEGADAH);
			return null;
		}
		if (dataById.CHBKGJDCMGI != 0)
		{
			NKPCJIMOOLG.CKHGCCLDHFA($"读取Car模型[{dataById.CHBKGJDCMGI}]");
			return LKPKEOCIFAI.BFDPMJGGGML.GetDataById(dataById.CHBKGJDCMGI);
		}
		KIGIFPPMDJM dataById2 = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(dataById.FPGEFLMBLHH);
		if (dataById2 == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"{dataById.FPGEFLMBLHH} listEnemyDatas 无法获取  EnemyData");
			return null;
		}
		return LKPKEOCIFAI.BFDPMJGGGML.GetDataById(dataById2.DMNKAJIIKHO);
	}

	public static void LLLBBHNNOIP(string LJOKKHADJFE, GameObject BPNAMLNEDMJ, HGDAPNHKOBM CINJEKNFILK, HGMCBKNLAEM EGPCDADEGAM, DPAAPGDMIKK DPCBLCEADPL)
	{
		CODPONIKPAG(BPNAMLNEDMJ, CINJEKNFILK, EGPCDADEGAM);
		DzEntityMono dzEntityMono = BPNAMLNEDMJ.GGIKAPJFCNL<DzEntityMono>();
		dzEntityMono.KEAFIJMCBLI(LJOKKHADJFE);
		dzEntityMono.NPDMGKJOMDO();
		OCPKOJOMJJE.IBHLNCGFODE(BPNAMLNEDMJ, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		BPNAMLNEDMJ.gameObject.SetActive(value: false);
	}

	public static void DAFOMHPBPEJ(GameObject BPNAMLNEDMJ, OHMJJOBIMHE KJLDMPIDMEC, DPAAPGDMIKK DPCBLCEADPL)
	{
		LODCustomGroup component = BPNAMLNEDMJ.GetComponent<LODCustomGroup>();
		Animator component2 = BPNAMLNEDMJ.GetComponent<Animator>();
		DzEntityMono component3 = BPNAMLNEDMJ.GetComponent<DzEntityMono>();
		if (null == component3)
		{
			LLLBBHNNOIP(Singleton<JIHMNDGPNMF>.Instance.JECEFMFGDIA(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.GEHDGIPELJC), BPNAMLNEDMJ, KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.KAALBFPOOKC, DPCBLCEADPL);
			component3 = BPNAMLNEDMJ.GetComponent<DzEntityMono>();
		}
		if (component2.runtimeAnimatorController == null)
		{
			CODPONIKPAG(BPNAMLNEDMJ, KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.KAALBFPOOKC);
		}
		component2.keepAnimatorControllerStateOnDisable = false;
		component2.speed = 1f;
		component3.DABMFHCKJLB<OMBGDGCFJPF>(OJBOOLFJPHN.DzAniCtrl)?.DCBGPHMHAOA(JMIBAFKJDJF: false);
		component3.DABMFHCKJLB<OMBGDGCFJPF>(OJBOOLFJPHN.DzAniCtrl)?.DBFNAPFGDDE(HBEDBKCMDME.EOEHNBDNEHN((float)LKPKEOCIFAI.FNDKCHDODEH.IJLAGKLOMPD * 0.01f));
		if (null != component)
		{
			component.FMIGCLBEFLP(1, BOGLNCMNGGG: true);
			component.FOILKELLMPC(1);
		}
		OCPKOJOMJJE.IBHLNCGFODE(BPNAMLNEDMJ, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
		component2.Play(DDIFFJADBIG.LFMHLIFJEME, 0, 0f);
	}

	public override void FLEEKHBILKG()
	{
	}

	public static void KOKOCHKJFLL(GameObject BPNAMLNEDMJ, HGDAPNHKOBM CINJEKNFILK)
	{
		Animator component = BPNAMLNEDMJ.GetComponent<Animator>();
		DzEntityMono component2 = BPNAMLNEDMJ.GetComponent<DzEntityMono>();
		component2.DABMFHCKJLB<OMBGDGCFJPF>(OJBOOLFJPHN.DzAniCtrl)?.DCBGPHMHAOA(JMIBAFKJDJF: true);
		component2.DABMFHCKJLB<OMBGDGCFJPF>(OJBOOLFJPHN.DzAniCtrl)?.PJDEILOOIFM(JMIBAFKJDJF: false);
		if (null != component)
		{
			component.runtimeAnimatorController = null;
		}
	}

	public static void JLLBCOPCGPM(GameObject EKLBBIIKNGM, CMHOPOPCEID AGDOOHABAIF)
	{
		AGDOOHABAIF.ENLBOFHCEDO(EKLBBIIKNGM);
		EKLBBIIKNGM.GetComponent<LODCustomGroup>().MLMEEEDKBPA();
		OCPKOJOMJJE.IBHLNCGFODE(EKLBBIIKNGM, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
	}

	public override void GHPCAEGMIMN()
	{
	}

	public ONKBFMIIJCA()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((short[])/*Error near IL_0004: Stack underflow*/)[0 - /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public static void OGBBCAMDDPF(GameObject BPNAMLNEDMJ, OHMJJOBIMHE KJLDMPIDMEC)
	{
		Animator component = BPNAMLNEDMJ.GetComponent<Animator>();
		DzEntityMono component2 = BPNAMLNEDMJ.GetComponent<DzEntityMono>();
		if (null == component2)
		{
			LEIFMGONOBK(Singleton<JIHMNDGPNMF>.Instance.JECEFMFGDIA(KJLDMPIDMEC.CIENNEBFEHB, KJLDMPIDMEC.GEHDGIPELJC), BPNAMLNEDMJ, KJLDMPIDMEC.CIENNEBFEHB);
			component2 = BPNAMLNEDMJ.GetComponent<DzEntityMono>();
		}
		component.keepAnimatorControllerStateOnDisable = false;
		component.speed = 1f;
		component2.DABMFHCKJLB<OMBGDGCFJPF>(OJBOOLFJPHN.DzAniCtrl)?.DCBGPHMHAOA(JMIBAFKJDJF: false);
		component2.DABMFHCKJLB<JOFMHNMIHKO>(OJBOOLFJPHN.DzAniBindComp)?.BHAJMOPLCHL(JOFMHNMIHKO.IGJCPHLNCCA.DzGame);
		OCPKOJOMJJE.IBHLNCGFODE(BPNAMLNEDMJ, KBEBLHEANKM.EKCHDEJJGGA);
		component.Play(DDIFFJADBIG.LFMHLIFJEME, 0, 0f);
	}

	public static GameObject HADANPANCFF(string LJOKKHADJFE, GameObject IPLGFODDGBJ, HGMCBKNLAEM BIHKLBCJIJH)
	{
		if (BIHKLBCJIJH == null)
		{
			return IPLGFODDGBJ;
		}
		WeaponAssembler component = IPLGFODDGBJ.GetComponent<WeaponAssembler>();
		if (component == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("武器" + IPLGFODDGBJ.name + "上没有挂载WeaponAssembler脚本，无法完成武器配件装配！", IPLGFODDGBJ);
		}
		else
		{
			component.EMLMAJEFOJL(BIHKLBCJIJH);
		}
		return IPLGFODDGBJ;
	}

	public static void CODPONIKPAG(GameObject BPNAMLNEDMJ, HGDAPNHKOBM CINJEKNFILK, HGMCBKNLAEM EGPCDADEGAM)
	{
		Animator component = BPNAMLNEDMJ.GetComponent<Animator>();
		RuntimeAnimatorController runtimeAnimatorController = CKABOMNFOLJ.KPAMOJDAOHE(CINJEKNFILK, EGPCDADEGAM);
		if (runtimeAnimatorController != null)
		{
			if (component.runtimeAnimatorController != null && component.runtimeAnimatorController == runtimeAnimatorController)
			{
				DMAIBPDOCDD.GJAFHCNKCGF.DEAGFOOGAHP(runtimeAnimatorController);
			}
			else
			{
				component.runtimeAnimatorController = runtimeAnimatorController;
			}
		}
	}

	public static void KNONLODNFHA(GameObject BPNAMLNEDMJ, HGDAPNHKOBM CINJEKNFILK)
	{
		Animator component = BPNAMLNEDMJ.GetComponent<Animator>();
		DzEntityMono component2 = BPNAMLNEDMJ.GetComponent<DzEntityMono>();
		component2.DABMFHCKJLB<OMBGDGCFJPF>(OJBOOLFJPHN.DzAniCtrl)?.DCBGPHMHAOA(JMIBAFKJDJF: true);
		component2.DABMFHCKJLB<OMBGDGCFJPF>(OJBOOLFJPHN.DzAniCtrl)?.PJDEILOOIFM(JMIBAFKJDJF: false);
		component2.DABMFHCKJLB<OMBGDGCFJPF>(OJBOOLFJPHN.DzAniCtrl)?.DBFNAPFGDDE(HBEDBKCMDME.EOEHNBDNEHN(999f));
		if (null != component)
		{
			component.runtimeAnimatorController = null;
		}
	}

	public override void NICOKPIEMHN()
	{
	}

	public static string NAFMHKIJNHO(HGMCBKNLAEM BIHKLBCJIJH)
	{
		if (BIHKLBCJIJH != null && BIHKLBCJIJH.HOHEFNPLCLH != 0)
		{
			if (BIHKLBCJIJH.FLIBLCGJDEE != 0)
			{
				EHFANEJCICO eHFANEJCICO = WeaponAssembler.DCKPDOMNDNO(BIHKLBCJIJH.HOHEFNPLCLH, BIHKLBCJIJH.FLIBLCGJDEE);
				return Singleton<JIHMNDGPNMF>.Instance.NNPFJPOPOHG(eHFANEJCICO.IPFDFCDNOGE);
			}
			return Singleton<JIHMNDGPNMF>.Instance.KDILHCGDOAC(BIHKLBCJIJH.ADKHNIMFJMC());
		}
		return null;
	}
}
