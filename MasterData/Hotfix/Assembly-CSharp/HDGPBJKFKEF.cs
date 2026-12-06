using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDGPBJKFKEF
{
	private OEDHFKOHAFO.PMIECOOIPCJ DEIBLCFILNP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image PEEBMJMKCNH;

	private Text BLHEBGGAHIK;

	private Text DCEHDDHOKCA;

	private Image DOEGOMJMIHC;

	private RectTransform HLKDNJHBLDM;

	private Image FHNMAGOKJAI;

	private RectTransform KAIEBCAHMMK;

	private Text NPNGNNGABKA;

	private Text IDFFMPGFIDB;

	private Text OGKBJMMIBGO;

	private RectTransform MPABFHHOKBL;

	private Text OAGGOJAJMFD;

	public HDGPBJKFKEF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DEIBLCFILNP = new OEDHFKOHAFO.PMIECOOIPCJ(MPABFHHOKBL, INMEABIJNIM: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PEEBMJMKCNH = EBPOFLJGDIC.GMBACJEEACH<Image>("m_WeaponRank2");
		BLHEBGGAHIK = EBPOFLJGDIC.GMBACJEEACH<Text>("m_WeaponLv");
		DCEHDDHOKCA = EBPOFLJGDIC.GMBACJEEACH<Text>("m_WeaponName");
		DOEGOMJMIHC = EBPOFLJGDIC.GMBACJEEACH<Image>("m_WeaponIcon");
		HLKDNJHBLDM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_WeaponBreakTrans");
		FHNMAGOKJAI = EBPOFLJGDIC.GMBACJEEACH<Image>("m_WeaponBreakNum");
		KAIEBCAHMMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_WeaponAffixContent");
		NPNGNNGABKA = EBPOFLJGDIC.GMBACJEEACH<Text>("m_WeaponStageTrans");
		IDFFMPGFIDB = EBPOFLJGDIC.GMBACJEEACH<Text>("m_TextWeaponWeakpoint");
		OGKBJMMIBGO = EBPOFLJGDIC.GMBACJEEACH<Text>("m_TextWeaponType");
		MPABFHHOKBL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponSkillInfo");
		OAGGOJAJMFD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Introduction");
	}

	public void PKBKGFGNFBL(CCLIEPEBJPB JPEAMCBKFNF, EOICOPLMKAL KHPNDKKKENF)
	{
		if (JPEAMCBKFNF == null)
		{
			return;
		}
		DOEGOMJMIHC.sprite = APCFNMEIDEM.LHBOAKNAHIG(JPEAMCBKFNF.IJAPOAHAAJM);
		PEEBMJMKCNH.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)JPEAMCBKFNF.IILPPJKCLIO);
		DCEHDDHOKCA.text = JPEAMCBKFNF.MOLMKCBPIAH;
		EPNHOJCKGEP dataById = LKPKEOCIFAI.DDJCIOEBNLP.GetDataById(JPEAMCBKFNF.NLCEOGLCJCH);
		if (dataById != null)
		{
			OGKBJMMIBGO.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		}
		IDFFMPGFIDB.text = JPEAMCBKFNF.MDBLJLPALOK.MOLMKCBPIAH.EFBNCCHMFCE;
		string arg = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), JPEAMCBKFNF.CBLHHMLLKCE.ToString());
		string arg2 = JPEAMCBKFNF.BFDIEKBOAAL.ToString();
		BLHEBGGAHIK.text = $"<color=#efefef>{arg}</color>/{arg2}";
		List<OEDHFKOHAFO.LPBBJDAGFIL> list = new List<OEDHFKOHAFO.LPBBJDAGFIL>();
		foreach (DOJMNCEFIOO item2 in HOMJKCMHFCE.PJINIDGHPHA())
		{
			int num = JPEAMCBKFNF.DCAFDCDJAIG(item2.MGAHHAMNLIM, (int)JPEAMCBKFNF.CBLHHMLLKCE, (int)JPEAMCBKFNF.ABNCCEFKMDP);
			if (num > 0)
			{
				OEDHFKOHAFO.LPBBJDAGFIL item = new OEDHFKOHAFO.LPBBJDAGFIL(item2, num);
				list.Add(item);
			}
		}
		int num2 = 0;
		for (int i = 0; i < KAIEBCAHMMK.childCount; i++)
		{
			KAIEBCAHMMK.GetChild(i).gameObject.SetActive(i < JPEAMCBKFNF.HONDMKDLIFG.Count);
		}
		foreach (uint item3 in JPEAMCBKFNF.HONDMKDLIFG)
		{
			_ = item3;
			Image image = BJELBPNBMGF.HFDJAMHIMAA<Image>(KAIEBCAHMMK.GetChild(num2).gameObject.transform, "Img_QualityColor");
			image.color = Color.gray;
			image.gameObject.SetActive(value: false);
			KAIEBCAHMMK.gameObject.SetActive(value: true);
			PACDLCIAFCK pACDLCIAFCK = JPEAMCBKFNF.JLMDPNLJOCM(num2);
			if (pACDLCIAFCK != null)
			{
				image.color = HOMJKCMHFCE.BNKHNBLJLLJ((int)pACDLCIAFCK.LLHOLOLDGHL);
				image.gameObject.SetActive(value: true);
			}
			num2++;
		}
		KAIEBCAHMMK.gameObject.SetActive(JPEAMCBKFNF.HONDMKDLIFG.Count > 0);
		FHNMAGOKJAI.sprite = APCFNMEIDEM.IEBFHBLONCB("Img_BreakNum" + JPEAMCBKFNF.ABNCCEFKMDP + "_S");
		OAGGOJAJMFD.text = JPEAMCBKFNF.HLBEMDFFEFE.HPIFBBHAPHL.EFBNCCHMFCE;
		DEIBLCFILNP.PKBKGFGNFBL(JPEAMCBKFNF, KHPNDKKKENF.OMPKIALFHKL);
	}

	public void MHEEICBDOEE()
	{
	}
}
