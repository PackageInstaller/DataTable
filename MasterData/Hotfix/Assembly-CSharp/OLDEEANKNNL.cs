using System;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLDEEANKNNL
{
	private Action PNMIDMMOECF;

	private PlayerAvatarMono HKPIKAPBLGI;

	private PlayerHeadFrameMono GPBFJFPOIFE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton PNKIBPJNPPM;

	private Image POCPEMLBGHD;

	private RectTransform MODNALHEMFA;

	private RectTransform DLKGNKNFGEA;

	private RectTransform BLDJJFDKDJN;

	private RectTransform IIOJHCBMEDD;

	private Image NGJDMLNEAKG;

	private RectTransform EAGBICNMCHI;

	private RectTransform HDNOCBKKKCH;

	private RectTransform OLFDCPEMDHH;

	private RectTransform FEFMAFELLDN;

	public Transform ALKAONGHDBA => HDNOCBKKKCH;

	public void HOJIHNJFLKI(string PPLJJKBFGDO)
	{
		if (!string.IsNullOrEmpty(PPLJJKBFGDO))
		{
			POCPEMLBGHD.sprite = APCFNMEIDEM.LACOLGMKKAJ(PPLJJKBFGDO);
		}
		POCPEMLBGHD.KJKHOEOBEPE(JLDANEKNAAH: true);
		OLFDCPEMDHH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void EHJGNJIKOBO(string AFMGAJCPLGL)
	{
		if (!string.IsNullOrEmpty(AFMGAJCPLGL))
		{
			NGJDMLNEAKG.gameObject.SetActive(value: true);
			NGJDMLNEAKG.sprite = APCFNMEIDEM.LDIPKKEMAFC(AFMGAJCPLGL);
		}
	}

	public void PKBKGFGNFBL(FAKAOGGEFPN OJMMBKNFBDC)
	{
		if (OJMMBKNFBDC != null)
		{
			ILIHPGHBMPM(OJMMBKNFBDC.GDCAAELMKBE, OJMMBKNFBDC.FNECFFMCLPM == CKAPHICAFCE.Female);
			if (OJMMBKNFBDC.KAPPEHLAOFG != 0)
			{
				LPIAEEAFBBO(OJMMBKNFBDC.KAPPEHLAOFG);
			}
			else
			{
				LPIAEEAFBBO(LKPKEOCIFAI.HJEOEEHIBHG.NLAOMNEIFFE);
			}
		}
	}

	public void OKDGDDLGOAH(bool OLNJLCGMCGL)
	{
		DLKGNKNFGEA.gameObject.SetActive(OLNJLCGMCGL);
	}

	public void ILIHPGHBMPM(uint GGDIDBJBIBA, bool DJCIMKBEJOM)
	{
		HKPIKAPBLGI.HKNFIHOKLMN(GGDIDBJBIBA, DJCIMKBEJOM);
	}

	public void HGLGGKOKINM(bool DOPNDNCHIAB)
	{
		PNKIBPJNPPM.enabled = DOPNDNCHIAB;
	}

	public void LPIAEEAFBBO(uint KHHKOBJOGNM)
	{
		GPBFJFPOIFE.LPIAEEAFBBO(KHHKOBJOGNM);
	}

	public OLDEEANKNNL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(PNKIBPJNPPM).onClick = ECODBHBNCFH;
		GameObject gameObject = IIHMKDNGOAA.gameObject;
		HKPIKAPBLGI = gameObject.GGIKAPJFCNL<PlayerAvatarMono>();
		HKPIKAPBLGI.PLGDDJMHMHL(POCPEMLBGHD);
		HKPIKAPBLGI.FJBBDMIJJNE(OLFDCPEMDHH);
		GPBFJFPOIFE = gameObject.GGIKAPJFCNL<PlayerHeadFrameMono>();
		GPBFJFPOIFE.NFMEMIBPGMG(NGJDMLNEAKG);
		GPBFJFPOIFE.BBACKLOIMLF(FEFMAFELLDN);
	}

	public void NCNAAOJCCDG()
	{
		HKPIKAPBLGI?.NCNAAOJCCDG();
		GPBFJFPOIFE?.NCNAAOJCCDG();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PNKIBPJNPPM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Avatar");
		POCPEMLBGHD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_Avatar");
		MODNALHEMFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Black");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		IIOJHCBMEDD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Equipped");
		NGJDMLNEAKG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImage_AvatarFrame");
		EAGBICNMCHI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AvatarFrame");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		OLFDCPEMDHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DynamicHead");
		FEFMAFELLDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DynamicHeadFrame");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void AEODKCAPBCM(bool NMBFAHLNFFF)
	{
		PNKIBPJNPPM.NPHPGCCJMMO(NMBFAHLNFFF);
		BLDJJFDKDJN.KJKHOEOBEPE(NMBFAHLNFFF);
	}

	public void EADFNGFCKAM(string AFMGAJCPLGL)
	{
		if (!string.IsNullOrEmpty(AFMGAJCPLGL))
		{
			POCPEMLBGHD.sprite = APCFNMEIDEM.JBILBNGNGIM("Avatar", AFMGAJCPLGL);
		}
	}

	public void MHEEICBDOEE()
	{
		HKPIKAPBLGI.GCOIBHGFMOC();
		GPBFJFPOIFE.GCOIBHGFMOC();
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK);
	}

	public unsafe void OFGHPEHAJFA(Action JJKNCOLEFOO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Not a type handle*/;
	}

	[Obsolete("用于设置头像图片，已弃用，后续使用SetHeadIcon设置")]
	public void PKBKGFGNFBL(string AFMGAJCPLGL)
	{
		HOJIHNJFLKI(AFMGAJCPLGL);
	}

	public void KHKACFDMDPH()
	{
		POCPEMLBGHD.KJKHOEOBEPE(JLDANEKNAAH: false);
		OLFDCPEMDHH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void BMOFKIGOFKA(string AFMGAJCPLGL)
	{
		if (!string.IsNullOrEmpty(AFMGAJCPLGL))
		{
			NGJDMLNEAKG.gameObject.SetActive(value: true);
			NGJDMLNEAKG.sprite = APCFNMEIDEM.JBILBNGNGIM("Item", AFMGAJCPLGL);
		}
	}

	public void ECODBHBNCFH(GameObject PJIBLJBPEAO)
	{
		if (PNMIDMMOECF != null)
		{
			PNMIDMMOECF();
		}
	}

	public void BMCMCIJOKPP(bool HDINJBJICMJ)
	{
		IIOJHCBMEDD.KJKHOEOBEPE(HDINJBJICMJ);
	}

	public void OKONGBOKMED(bool GFDABLKFBKG)
	{
		PNKIBPJNPPM.interactable = GFDABLKFBKG;
	}

	public void LIECKMJFODD(bool BLMAOJBOADE)
	{
		HDNOCBKKKCH.gameObject.SetActive(BLMAOJBOADE);
	}

	public unsafe void NHICJPKDHFC(Action JJKNCOLEFOO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Not a type handle*/;
	}
}
