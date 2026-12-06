using System;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CDHMOFHEFIH
{
	private int OICFIGPNDJM;

	private Action BBOLIGLOAOC;

	private EOICOPLMKAL JGMJHMNIPOA;

	public HOOKCBGHHLC KFJFOAFFLML;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MNIFMBHOEEF;

	private GFButton HKJADGDGADI;

	private RectTransform NMMGGHJDGPI;

	private Image IIFOGNJODMD;

	private RectTransform EJMEFCCOIKD;

	private RectTransform FPIAGMCHEII;

	private RectTransform ELFEFIOPCAD;

	private Image PMEOOJGIODJ;

	private RectTransform KEKNPOIENOF;

	private RectTransform IJMICHCPBPA;

	private Image DFCMLIEPLCH;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MNIFMBHOEEF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SkillLevel");
		HKJADGDGADI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChrBarrackSkillItemV2");
		NMMGGHJDGPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpSkillRedPoint");
		IIFOGNJODMD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_SkillIcon");
		EJMEFCCOIKD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Level");
		FPIAGMCHEII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFrame");
		ELFEFIOPCAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Element");
		PMEOOJGIODJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Element");
		KEKNPOIENOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ElementParent");
		IJMICHCPBPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponElement");
		DFCMLIEPLCH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponElement");
	}

	public void PMIBPHFKOAG(bool NMBFAHLNFFF)
	{
		HKJADGDGADI.interactable = NMBFAHLNFFF;
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void FJCKNDEFDKB()
	{
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void PKBKGFGNFBL(EOICOPLMKAL HFFBNOLPGEK, int CMIJCFHPPEM, Action JJKNCOLEFOO)
	{
		HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
		if (dataById == null)
		{
			LoggerHelper.Error("配置错误，技能ID不存在!");
			return;
		}
		KFJFOAFFLML = dataById;
		MNIFMBHOEEF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(160039), dataById.JJDBINEHHEK);
		IIFOGNJODMD.sprite = APCFNMEIDEM.CJBCCEIKJMB(dataById.HJANMMINPGN, 0u);
		HKJADGDGADI.interactable = JJKNCOLEFOO != null;
		int num = FKMFKJHEBJL.ADBFNHKMKGG(dataById.IHCHOJFOAAJ);
		if (num < 0)
		{
			num = FKMFKJHEBJL.BJPBIOPKPNI(dataById.IHCHOJFOAAJ);
		}
		ELFEFIOPCAD.KJKHOEOBEPE(num > 0);
		if (num > 0)
		{
			MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
			PMEOOJGIODJ.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById2.HJANMMINPGN + "_Weakpoint");
		}
		FPIAGMCHEII.KJKHOEOBEPE(!dataById.MIPELPHMBBM);
		int num2 = FKMFKJHEBJL.CBKEMCLAKBG(dataById.IHCHOJFOAAJ, HFFBNOLPGEK.GOOJKACKHMK.JKBFIAPPDKF.GCKKBKIHPHM);
		IJMICHCPBPA.KJKHOEOBEPE(num2 > 0);
		if (num2 > 0)
		{
			GCHJFNAHLGD dataById3 = LKPKEOCIFAI.CGCALBCGELM.GetDataById(num2);
			DFCMLIEPLCH.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById3.HJANMMINPGN + "_Weakpoint");
		}
		BBOLIGLOAOC = JJKNCOLEFOO;
	}

	public void BNMIMODLHDJ()
	{
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public int ADLIEEMFLNF()
	{
		return OICFIGPNDJM;
	}

	public void DMBFPLBBAJH(bool JLDANEKNAAH)
	{
		FPIAGMCHEII.KJKHOEOBEPE(JLDANEKNAAH);
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke();
	}

	public void PKBKGFGNFBL(int CMIJCFHPPEM, Action JJKNCOLEFOO)
	{
		OICFIGPNDJM = CMIJCFHPPEM;
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(CMIJCFHPPEM);
		if (dataById != null)
		{
			IIFOGNJODMD.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById.HJANMMINPGN);
			MNIFMBHOEEF.text = dataById.JJDBINEHHEK.ToString();
			BBOLIGLOAOC = JJKNCOLEFOO;
			DMBFPLBBAJH(dataById.OMFMEJFDJAP != 4);
		}
	}

	public CDHMOFHEFIH(Transform IIHMKDNGOAA, EOICOPLMKAL HFFBNOLPGEK = null)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(HKJADGDGADI).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke();
		};
		JGMJHMNIPOA = HFFBNOLPGEK;
		PMIBPHFKOAG(NMBFAHLNFFF: true);
		DMBFPLBBAJH(JLDANEKNAAH: false);
	}
}
