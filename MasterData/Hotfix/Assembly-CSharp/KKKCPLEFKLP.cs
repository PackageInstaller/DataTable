using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KKKCPLEFKLP
{
	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private List<OHLKAJLBPEP> OLMGAPFNOAI = new List<OHLKAJLBPEP>();

	private UIBlockHepler BEBJAKLBNOM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private Animator IIELBLPBLKC;

	private Button GDAFPBPJKPG;

	public void FNMHPFAANNK()
	{
		int num = 0;
		LIJENOFGIKD(num++).BOLDOAELIBI(BJMENJHCOMK.LDFDFFIOPIG(EIJDILBKAGF.InvestigationTypeCombat), BJMENJHCOMK.DCGFPJEIIEN(EIJDILBKAGF.InvestigationTypeCombat), Singleton<EJNANJKMKOA>.Instance.NCLFBGBMJIH(EIJDILBKAGF.InvestigationTypeCombat).ToString());
		LIJENOFGIKD(num++).BOLDOAELIBI(BJMENJHCOMK.LDFDFFIOPIG(EIJDILBKAGF.InvestigationTypeCollect), BJMENJHCOMK.DCGFPJEIIEN(EIJDILBKAGF.InvestigationTypeCollect), Singleton<EJNANJKMKOA>.Instance.NCLFBGBMJIH(EIJDILBKAGF.InvestigationTypeCollect).ToString());
		LIJENOFGIKD(num++).BOLDOAELIBI(BJMENJHCOMK.LDFDFFIOPIG(EIJDILBKAGF.InvestigationTypeExploration), BJMENJHCOMK.DCGFPJEIIEN(EIJDILBKAGF.InvestigationTypeExploration), Singleton<EJNANJKMKOA>.Instance.NCLFBGBMJIH(EIJDILBKAGF.InvestigationTypeExploration).ToString());
		LIJENOFGIKD(num++).BOLDOAELIBI(BJMENJHCOMK.LDFDFFIOPIG(EIJDILBKAGF.InvestigationTypeMapping), BJMENJHCOMK.DCGFPJEIIEN(EIJDILBKAGF.InvestigationTypeMapping), Singleton<EJNANJKMKOA>.Instance.NCLFBGBMJIH(EIJDILBKAGF.InvestigationTypeMapping).ToString());
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
	}

	public void KMCCKDIBGFK(RectTransform OKDLAFPJABC)
	{
		BEBJAKLBNOM = MHCKECCEIAH.KHEEFADOJEE(IIOABMACGMK as RectTransform, IIOABMACGMK as RectTransform, PMFPKGHKKNI, OKDLAFPJABC);
		BEBJAKLBNOM.OnEnable();
	}

	private OHLKAJLBPEP LIJENOFGIKD(int JFDBEBMJNEE)
	{
		OHLKAJLBPEP oHLKAJLBPEP = null;
		if (JFDBEBMJNEE < OLMGAPFNOAI.Count)
		{
			oHLKAJLBPEP = OLMGAPFNOAI.get_Item(JFDBEBMJNEE);
		}
		else
		{
			oHLKAJLBPEP = new OHLKAJLBPEP(FAALMOIFKAC.JBJILGPFMHJ());
			OLMGAPFNOAI.Add(oHLKAJLBPEP);
		}
		return oHLKAJLBPEP;
	}

	public bool CPFDFBDLDFF()
	{
		return IIOABMACGMK.gameObject.activeSelf;
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < OLMGAPFNOAI.Count; i++)
		{
			OLMGAPFNOAI.get_Item(i).MHEEICBDOEE();
			FAALMOIFKAC.HPHCNHJIOMP(OLMGAPFNOAI.get_Item(i).IIOABMACGMK);
		}
		OLMGAPFNOAI.Clear();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (IIOABMACGMK.gameObject.activeSelf == IDJOLHPECMD)
		{
			return;
		}
		if (IDJOLHPECMD)
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			IIELBLPBLKC.ResetTrigger(JFDGPGHLCKL);
			IIELBLPBLKC.SetTrigger(EKPALGJNNIE);
			return;
		}
		IIELBLPBLKC.ResetTrigger(EKPALGJNNIE);
		IIELBLPBLKC.SetTrigger(JFDGPGHLCKL);
		AnimatorWatcher.KDDFGHGBFJK(IIELBLPBLKC, () =>
		{
			IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		});
	}

	[CompilerGenerated]
	private void OLHJFHDPKMF()
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
	}

	private void PMFPKGHKKNI()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public KKKCPLEFKLP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
