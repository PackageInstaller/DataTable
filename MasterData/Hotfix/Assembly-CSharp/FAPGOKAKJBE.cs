using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FAPGOKAKJBE
{
	public HGCHPJOHMAA NHFJAMHEHOM;

	public BOMJICLFGNB.BKMGBIAENDE DMLAAAJAFLL;

	public int JFDBEBMJNEE;

	private Action<int> LFPKAMKDNLC;

	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	public GFButton LOKGHMHPHFM;

	public RectTransform EICIDFNHLNK;

	public RectTransform BLDJJFDKDJN;

	public RectTransform IIOJHCBMEDD;

	public RectTransform HDNOCBKKKCH;

	public RectTransform DLKGNKNFGEA;

	public RectTransform OHAIHHHMKEA;

	public Component ENDPNGAIIKP;

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint JCMPNABLJHO)
	{
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		if (JCMPNABLJHO == LKPKEOCIFAI.HJEOEEHIBHG.KHOKEBELKDA)
		{
			OHAIHHHMKEA.KJKHOEOBEPE(JLDANEKNAAH: true);
			NHFJAMHEHOM.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		else
		{
			OHAIHHHMKEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			NHFJAMHEHOM.AGHHMENBCAK(IDJOLHPECMD: true);
			NHFJAMHEHOM.PKBKGFGNFBL(JCMPNABLJHO);
		}
	}

	public void BMCMCIJOKPP(bool HDINJBJICMJ)
	{
		IIOJHCBMEDD.KJKHOEOBEPE(HDINJBJICMJ);
	}

	public void MHEEICBDOEE()
	{
		NHFJAMHEHOM.MHEEICBDOEE();
		MHCKECCEIAH.DCCGIKDBLPO(LOKGHMHPHFM).onClick = null;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	private void NIKANBHBPND(GameObject ILBHDFODPJI)
	{
		LFPKAMKDNLC?.Invoke(JFDBEBMJNEE);
	}

	public void BIAOPJMJOEO(Action<int> JJKNCOLEFOO)
	{
		LFPKAMKDNLC = JJKNCOLEFOO;
	}

	public void IHCMPIEOCKE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (NHFJAMHEHOM == null)
		{
			NHFJAMHEHOM = new HGCHPJOHMAA();
			NHFJAMHEHOM.BIPHEMFGAFD(EICIDFNHLNK);
			NHFJAMHEHOM.AEODKCAPBCM(NMBFAHLNFFF: false);
		}
		MHCKECCEIAH.DCCGIKDBLPO(LOKGHMHPHFM).onClick = NIKANBHBPND;
	}

	public void AEODKCAPBCM(bool NMBFAHLNFFF)
	{
		LOKGHMHPHFM.interactable = NMBFAHLNFFF;
	}

	public FAPGOKAKJBE()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void OKDGDDLGOAH(bool OLNJLCGMCGL)
	{
		DLKGNKNFGEA.KJKHOEOBEPE(OLNJLCGMCGL);
	}

	public void LIECKMJFODD(bool BLMAOJBOADE)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(BLMAOJBOADE);
	}

	public void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LOKGHMHPHFM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reputation");
		EICIDFNHLNK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ReputationItem");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		IIOJHCBMEDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equipped");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		OHAIHHHMKEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_No");
		ENDPNGAIIKP = EBPOFLJGDIC.GMBACJEEACH<Component>("mTrans_Badge");
	}
}
