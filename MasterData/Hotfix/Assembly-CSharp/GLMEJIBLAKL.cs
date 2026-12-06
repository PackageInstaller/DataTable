using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class GLMEJIBLAKL : Singleton<GLMEJIBLAKL>
{
	private Dictionary<GameObject, CMHOPOPCEID> KAABMGCLLBE = new Dictionary<GameObject, CMHOPOPCEID>();

	public GameObject MGHBIHNFAHG(uint OMCFMAAIIDJ, uint EICKOKPLAJM, uint LCNCFIPHIMH, bool BPPFPFPHPLB = false, OOEDOMCFFAM OKOHJMONMDH = null, uint KNIHJDIOJLA = 0u, bool EHPOKFBPGMB = false, int MFEDIPDEJIO = -1)
	{
		HBNAENDIDKG dataById = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(OMCFMAAIIDJ);
		if (dataById == null)
		{
			Debug.LogError($"取不到id为{OMCFMAAIIDJ}的ModelConfig数据");
			return null;
		}
		HGMCBKNLAEM hGMCBKNLAEM = ((LCNCFIPHIMH == 0) ? new HGMCBKNLAEM(EICKOKPLAJM) : new HGMCBKNLAEM(EICKOKPLAJM, null, null, HOLJOACHMPG: true, LCNCFIPHIMH));
		GameObject gameObject = MGHBIHNFAHG(dataById, hGMCBKNLAEM, MFEDIPDEJIO);
		if (gameObject == null)
		{
			Debug.LogError($"创建模型失败, model_code = {OMCFMAAIIDJ} weaponId = {EICKOKPLAJM} weaponSkinId = {LCNCFIPHIMH}");
			return null;
		}
		if (gameObject.GetComponent<ReplaceableModel>() != null && OKOHJMONMDH != null)
		{
			OCPKOJOMJJE.AABFLHBICFC(gameObject, 0, DPAAPGDMIKK.HOHCDIKOPPK(OKOHJMONMDH.BJHIGAPDGBP, KNIHJDIOJLA));
		}
		MultiMeshMaterialSwitcher.AMIAAFKDOOL lINFGFJNNEP = (EHPOKFBPGMB ? MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat : MultiMeshMaterialSwitcher.AMIAAFKDOOL.Normal);
		KIOINEHAAON.MPENGAFKFIL(JPEBBLBBPFD.HKLKNDGMIDF(gameObject, KLFLCLAAAAC.eGun, StageSide.Player1, lINFGFJNNEP));
		gameObject.transform.MDCAEBBOIKK();
		KBEBLHEANKM.CKHENGIOEJI(gameObject.transform, KBEBLHEANKM.HFBHJCMDEBI);
		LODCustomGroup component = gameObject.GetComponent<LODCustomGroup>();
		if (component != null)
		{
			component.MLMEEEDKBPA(DEGIKJNDPNE: true);
			component.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: true);
			component.FOILKELLMPC(0);
		}
		gameObject.SetActive(value: true);
		if (BPPFPFPHPLB)
		{
			Animator component2 = gameObject.GetComponent<Animator>();
			KHFGAOGDAHG(component2, dataById, hGMCBKNLAEM);
		}
		return gameObject;
	}

	public void GENJAPLEAPK(GameObject IOJPEFJHEJM)
	{
		Animator component = IOJPEFJHEJM.GetComponent<Animator>();
		if (component != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(component.runtimeAnimatorController);
		}
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IOJPEFJHEJM);
		if (NLMNDOAKOCN(IOJPEFJHEJM, out var JFAPFGPBLIB))
		{
			MHKGEBCFAKA(JFAPFGPBLIB);
		}
	}

	public GameObject OPICOFPMEHC(HGMCBKNLAEM BIHKLBCJIJH, bool KGHPEMADGFE, bool KKEDOCFPANC)
	{
		GameObject gameObject = null;
		if (BIHKLBCJIJH != null && BIHKLBCJIJH.HOHEFNPLCLH != 0)
		{
			if (BIHKLBCJIJH.FLIBLCGJDEE != 0)
			{
				EHFANEJCICO eHFANEJCICO = WeaponAssembler.DCKPDOMNDNO(BIHKLBCJIJH.HOHEFNPLCLH, BIHKLBCJIJH.FLIBLCGJDEE);
				gameObject = Singleton<JIHMNDGPNMF>.Instance.HHIFJBGAEDF(eHFANEJCICO.IPFDFCDNOGE);
			}
			else
			{
				gameObject = Singleton<JIHMNDGPNMF>.Instance.GMPKOEHJFDB(BIHKLBCJIJH.ADKHNIMFJMC());
			}
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI != null)
			{
				gameObject.transform.SetParent(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.BOANEGHBOGO);
			}
			WeaponAssembler component = gameObject.GetComponent<WeaponAssembler>();
			if (component == null)
			{
				LoggerHelper.Error("武器" + gameObject.name + "上没有挂载WeaponAssembler脚本，无法完成武器配件装配！");
			}
			else
			{
				component.EMLMAJEFOJL(BIHKLBCJIJH);
			}
		}
		if (gameObject != null)
		{
			LODCustomGroup lODCustomGroup = gameObject.GGIKAPJFCNL<LODCustomGroup>();
			lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
			if (KKEDOCFPANC)
			{
				lODCustomGroup.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
				lODCustomGroup.FOILKELLMPC(0, KGHPEMADGFE, COCPLDFPOOD: true);
			}
			else
			{
				lODCustomGroup.FMIGCLBEFLP(1, BOGLNCMNGGG: true);
				lODCustomGroup.FOILKELLMPC(1, KGHPEMADGFE);
			}
		}
		return gameObject;
	}

	private GameObject MMMDOEBIFKB(HGMCBKNLAEM BIHKLBCJIJH, GameObject KKOOJIPIFGJ, out CMHOPOPCEID GIJKGHICFIC)
	{
		GIJKGHICFIC = null;
		if (BIHKLBCJIJH != null && BIHKLBCJIJH.HOHEFNPLCLH != 0)
		{
			GameObject gameObject = OPICOFPMEHC(BIHKLBCJIJH, KGHPEMADGFE: false, KKEDOCFPANC: true);
			if (gameObject != null)
			{
				GIJKGHICFIC = new CMHOPOPCEID(gameObject);
				GIJKGHICFIC.ENLBOFHCEDO(KKOOJIPIFGJ, MBHJIDNJNOF: false);
				KAABMGCLLBE.Add(KKOOJIPIFGJ, GIJKGHICFIC);
				gameObject.SetActive(value: false);
			}
			return gameObject;
		}
		return null;
	}

	public void MHKGEBCFAKA(CMHOPOPCEID GIJKGHICFIC)
	{
		KAABMGCLLBE.Remove(GIJKGHICFIC.AEMIODFJKKJ);
		if (GIJKGHICFIC.BBMEMCMILHO != null)
		{
			foreach (Renderer item in GIJKGHICFIC.BBMEMCMILHO)
			{
				Object.DestroyImmediate(item.gameObject);
			}
		}
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GIJKGHICFIC.HHCCPINIOMA);
	}

	public bool NLMNDOAKOCN(GameObject IOJPEFJHEJM, out CMHOPOPCEID JFAPFGPBLIB)
	{
		return KAABMGCLLBE.TryGetValue(IOJPEFJHEJM, out JFAPFGPBLIB);
	}

	public GameObject MGHBIHNFAHG(HGDAPNHKOBM FMMAKAFCODO, HGMCBKNLAEM BIHKLBCJIJH = null, int MFEDIPDEJIO = -1)
	{
		if (FMMAKAFCODO == null)
		{
			return null;
		}
		bool mAJCNGOOKII = FMMAKAFCODO.OEFBBEPHALG;
		string text = FMMAKAFCODO.OIHEGFCFBPG;
		string text2 = ((MFEDIPDEJIO > 0) ? FMMAKAFCODO.IHOPFHFDILB((uint)MFEDIPDEJIO) : text);
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.LLOFCPJKMCN(text, mAJCNGOOKII, text2);
		if (gameObject == null)
		{
			Debug.LogError("不存在 " + text2 + " 的模型！");
			return null;
		}
		gameObject.name = FMMAKAFCODO.OIHEGFCFBPG;
		MMMDOEBIFKB(BIHKLBCJIJH, gameObject, out var _);
		return gameObject;
	}

	private void KHFGAOGDAHG(Animator JODIKCJCEIP, HBNAENDIDKG FHGMPJGHKJF, HGMCBKNLAEM EGPCDADEGAM)
	{
		bool flag = false;
		AKPKMLFLGDP aKPKMLFLGDP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.BDAKCEJPGGK;
		if (aKPKMLFLGDP != null)
		{
			flag = aKPKMLFLGDP.FMHDOCKNKHF;
		}
		string text = Singleton<JIHMNDGPNMF>.Instance.OKLEOMICCGO(FHGMPJGHKJF, EGPCDADEGAM, flag, GKBBIJKAJJF: false);
		RuntimeAnimatorController runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(text);
		bool flag2 = false;
		if ((runtimeAnimatorController == null) & flag)
		{
			LoggerHelper.Error("找不到角色动画控制器: " + text + "，尝试使用Tools/Animator/下的工具进行生成动画！已临时替换为不生成的动画控制器！");
			flag2 = true;
			text = Singleton<JIHMNDGPNMF>.Instance.OKLEOMICCGO(FHGMPJGHKJF, EGPCDADEGAM, HMGCGPEGJNL: false, GKBBIJKAJJF: false);
			runtimeAnimatorController = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(text);
		}
		if (runtimeAnimatorController != null)
		{
			JODIKCJCEIP.runtimeAnimatorController = runtimeAnimatorController;
			if (aKPKMLFLGDP != null && !flag2)
			{
				aKPKMLFLGDP.AHDDONHNGMP(JODIKCJCEIP, text);
			}
		}
	}

	public GameObject LBKJEONKPPA(HGMCBKNLAEM BIHKLBCJIJH, GameObject KKOOJIPIFGJ)
	{
		GameObject result = MMMDOEBIFKB(BIHKLBCJIJH, KKOOJIPIFGJ, out var GIJKGHICFIC);
		KBEBLHEANKM.CKHENGIOEJI(GIJKGHICFIC.AEMIODFJKKJ.transform, KBEBLHEANKM.HFBHJCMDEBI);
		LODCustomGroup component = KKOOJIPIFGJ.GetComponent<LODCustomGroup>();
		if (component != null)
		{
			component.MLMEEEDKBPA(DEGIKJNDPNE: true);
		}
		return result;
	}
}
