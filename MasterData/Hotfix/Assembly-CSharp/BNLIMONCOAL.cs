using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BNLIMONCOAL
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text PMCMKHMFFBG;

	private Text NMKAEOOJCOO;

	private TextFit HKBFFCPCLEB;

	private Animator IIELBLPBLKC;

	private TextFit LPBNFOIKMOJ;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PMCMKHMFFBG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Count");
		NMKAEOOJCOO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Countdown");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_Detail");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		LPBNFOIKMOJ = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_ChangeDetail");
	}

	public void PKBKGFGNFBL(POJIACKEABB MDOEPDEILIN)
	{
		AGAKLCLLJEN.FPNPPHIPMGF(IIOABMACGMK, ECACABAAFDJ: true);
		AGAKLCLLJEN.JCDBOJLIDBB(GCLAMIDCKEG, APCFNMEIDEM.FNGBEPHDKOC(MDOEPDEILIN.BMCFLALCNDC.HJANMMINPGN));
		AGAKLCLLJEN.MEGBENKDIPG(DCLHIBHKHKB, MDOEPDEILIN.BMCFLALCNDC.LOFOELMBDBM.EFBNCCHMFCE);
		AGAKLCLLJEN.MEGBENKDIPG(HKBFFCPCLEB, MDOEPDEILIN.BMCFLALCNDC.JNKJGPLPKNN.EFBNCCHMFCE + "(" + MDOEPDEILIN.EHCNKNLGOPP() + ")");
		if (MDOEPDEILIN.JCFBOCMDIEM(out var IHCHOJFOAAJ))
		{
			AGAKLCLLJEN.HOFNHGOGACB(IIELBLPBLKC, "Bool", IMBDBDFDNLH: true);
			AMOLJFDNBBA dataById = LKPKEOCIFAI.NFIPDEKIKMN.GetDataById(IHCHOJFOAAJ);
			AGAKLCLLJEN.MEGBENKDIPG(LPBNFOIKMOJ, string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903493), dataById.JNKJGPLPKNN.EFBNCCHMFCE));
		}
		else
		{
			AGAKLCLLJEN.HOFNHGOGACB(IIELBLPBLKC, "Bool", IMBDBDFDNLH: false);
		}
		if (MDOEPDEILIN.IHPECKBPHOJ)
		{
			AGAKLCLLJEN.MEGBENKDIPG(NMKAEOOJCOO, HOMJKCMHFCE.OEFJKLGKDEC(903470));
		}
		else
		{
			AGAKLCLLJEN.MEGBENKDIPG(NMKAEOOJCOO, MDOEPDEILIN.OOIIANCJLMP());
		}
		AGAKLCLLJEN.MEGBENKDIPG(PMCMKHMFFBG, MDOEPDEILIN.OPNLDJDHLHI.ToString());
	}

	public void FALCDMCOLAO()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Unknown opcode: 0x24*/;
	}

	public BNLIMONCOAL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AGAKLCLLJEN.OLEIHGHBMOF(IIELBLPBLKC, IMBDBDFDNLH: true);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void ICIIPEMJMDK()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Unknown opcode: 0x24*/;
	}

	public void MHEEICBDOEE()
	{
	}
}
