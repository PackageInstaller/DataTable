using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MPAENJGLFDK
{
	private bool LHCIBKEBMLM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text BALPIFAECBK;

	private Image IMIIAMHFGCI;

	private RectTransform BMAIOBGNGCB;

	private RectTransform FFIDCAMBALF;

	private void GNDPEBGAFAK(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		EBPOFLJGDIC.GMBACJEEACH<Transform>("mGrpSkin").KJKHOEOBEPE(JLDANEKNAAH: true);
		IMIIAMHFGCI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgSkinIcon");
		ScrollListChild scrollListChild = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mGrpTab");
		string lJOKKHADJFE = "Assets/_UI/CombatBuff/CombatBuffTabItem_Blue.prefab";
		BMAIOBGNGCB = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, scrollListChild.transform.parent).GetComponent<RectTransform>();
		BMAIOBGNGCB.GetComponentInChildren<LuaBindingNew>(includeInactive: true).GMBACJEEACH<Text>("mText_Type").text = HOMJKCMHFCE.OEFJKLGKDEC(654006);
		string lJOKKHADJFE2 = "Assets/_UI/CombatBuff/CombatBuffTabItem_Red.prefab";
		FFIDCAMBALF = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE2, scrollListChild.transform.parent).GetComponent<RectTransform>();
		FFIDCAMBALF.GetComponentInChildren<LuaBindingNew>(includeInactive: true).GMBACJEEACH<Text>("mText_Type").text = HOMJKCMHFCE.OEFJKLGKDEC(654007);
	}

	public void AEPOKHAIAAI(bool MAJCNGOOKII)
	{
		BMAIOBGNGCB.KJKHOEOBEPE(!MAJCNGOOKII);
		FFIDCAMBALF.KJKHOEOBEPE(MAJCNGOOKII);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		IMIIAMHFGCI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BuffIcon");
		BMAIOBGNGCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Our");
		FFIDCAMBALF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Enemy");
	}

	public void NEKNJFDNGGJ(uint JDIOPLGDMBD)
	{
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(JDIOPLGDMBD);
		if (dataById != null)
		{
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			string text = EOICOPLMKAL.JGDNDCLHBNO(JDIOPLGDMBD, null, new EEEDIEHKNPC(0u, null, StageSide.Player1, 0L));
			BALPIFAECBK.text = text;
			IMIIAMHFGCI.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById.HJANMMINPGN);
			BALPIFAECBK.GetComponent<UIRichText>()?.EDGMLECEGOB(null, LMIFAPIKJAL: true, (!LHCIBKEBMLM) ? KOOODOBOGBA.OFPKOLFGBEM.Default : KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (LHCIBKEBMLM)
		{
			if (null != BMAIOBGNGCB)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BMAIOBGNGCB.gameObject);
			}
			if (null != FFIDCAMBALF)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FFIDCAMBALF.gameObject);
			}
			if (null != IIOABMACGMK)
			{
				Object.Destroy(IIOABMACGMK.gameObject);
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public MPAENJGLFDK(Transform IIHMKDNGOAA, bool CHBOGBJFMKI = false)
	{
		LHCIBKEBMLM = CHBOGBJFMKI;
		if (CHBOGBJFMKI)
		{
			GNDPEBGAFAK(IIHMKDNGOAA);
		}
		else
		{
			CABFAEFNFJI(IIHMKDNGOAA);
		}
	}
}
