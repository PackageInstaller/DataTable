using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Data;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJNEBHCCMEC
{
	public enum IFFIPFCJFGB
	{
		Selectable,
		Current,
		Exist,
		Selected
	}

	private static readonly int IMKNPIHHIGP = Animator.StringToHash("Sel");

	private ulong PJMEHANKLIK;

	private uint AJOLKBDEEKI;

	private IFFIPFCJFGB AGJGCDIDOIH;

	private DevelopProperty PLBCGNKFCKB;

	private Action LCFOKDFLPPJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton ODBMMONBNME;

	private RectTransform FIPEPAIOFMP;

	private Animator IIELBLPBLKC;

	private RectTransform PMDODLIHCME;

	private RectTransform MCICICNEPDL;

	private RectTransform ELOACBFFLGO;

	private RectTransform BHNFPHEOOOF;

	private TestColor PBLAMLEFCHJ;

	private Image DHAIJNHGOKM;

	private TextImgColorList PDMMGDOPOEM;

	private RectTransform GPODBHLHPDP;

	public bool ELNGANCCGEM()
	{
		return ODBMMONBNME.navigation.mode == Navigation.Mode.Automatic;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ODBMMONBNME = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_FormationDetailsItem");
		FIPEPAIOFMP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconChoose");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		PMDODLIHCME = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTag");
		MCICICNEPDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChoose");
		ELOACBFFLGO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Now");
		BHNFPHEOOOF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Have");
		PBLAMLEFCHJ = EBPOFLJGDIC.GMBACJEEACH<TestColor>("mTestColor_Text_Num");
		DHAIJNHGOKM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBg");
		PDMMGDOPOEM = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ImgBg");
		GPODBHLHPDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend");
	}

	public void HEFNMPNECFI(float IMBDBDFDNLH)
	{
		ALECGJNLLNK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(592052), $"{IMBDBDFDNLH:F1}");
	}

	private bool HAOMFHHGFDM()
	{
		PBABGDFGAPJ pBABGDFGAPJ = Singleton<IPOOJMGOLIE>.Instance.HDMNIKBALDO(PJMEHANKLIK);
		if (pBABGDFGAPJ == null)
		{
			return false;
		}
		foreach (PBABGDFGAPJ.LFILCKEGNGK item in pBABGDFGAPJ.KFPPJIJGNHI)
		{
			if ((ulong)item.IHCHOJFOAAJ == (ulong)PLBCGNKFCKB)
			{
				return item.JJDBINEHHEK > item.JPFLBHOMKFA;
			}
		}
		return false;
	}

	public EJNEBHCCMEC(Transform IIHMKDNGOAA, ulong FJLPDJOIEAI)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PJMEHANKLIK = FJLPDJOIEAI;
		ButtonEventTriggerListener.GMBACJEEACH(ODBMMONBNME).onClick = (GameObject BPHHALPPCME) =>
		{
			LCFOKDFLPPJ?.Invoke();
		};
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void KJNAGOCAHKM()
	{
		ALECGJNLLNK.color = PBLAMLEFCHJ.colorList.get_Item(HAOMFHHGFDM() ? 1 : 0);
	}

	public void ODJONBKBIKH(uint GLMHFKJLMDP)
	{
		AJOLKBDEEKI = GLMHFKJLMDP;
		EBEJFEBCLKB();
	}

	public void FJCKNDEFDKB()
	{
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void CPABAICGFNK(DevelopProperty BFINOCJCHDM)
	{
		PLBCGNKFCKB = BFINOCJCHDM;
		DCLHIBHKHKB.text = HOMJKCMHFCE.JPIJOIMLAHE(BFINOCJCHDM.ToString())?.JNBNDPLPCHO?.EFBNCCHMFCE ?? "";
		KJNAGOCAHKM();
	}

	public void BNMIMODLHDJ()
	{
		IIOABMACGMK.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void OJNDBEMDGIB(GameObject BPHHALPPCME)
	{
		LCFOKDFLPPJ?.Invoke();
	}

	public DevelopProperty NGOJCPKDJLP()
	{
		return PLBCGNKFCKB;
	}

	private void JNPPEMAIADP(bool NEKLDPPKGEA)
	{
		HNPDKPBBNJF.EJIOKCJNFOL(GPODBHLHPDP, NEKLDPPKGEA);
	}

	public void LPPAJJGAGKC(IFFIPFCJFGB DCNCKLOKFJM)
	{
		AGJGCDIDOIH = DCNCKLOKFJM;
		PMDODLIHCME.KJKHOEOBEPE(AGJGCDIDOIH == IFFIPFCJFGB.Current || AGJGCDIDOIH == IFFIPFCJFGB.Exist);
		ELOACBFFLGO.KJKHOEOBEPE(AGJGCDIDOIH == IFFIPFCJFGB.Current);
		BHNFPHEOOOF.KJKHOEOBEPE(AGJGCDIDOIH == IFFIPFCJFGB.Exist);
		bool flag = AGJGCDIDOIH == IFFIPFCJFGB.Selectable;
		ODBMMONBNME.interactable = flag;
		ODBMMONBNME.navigation = new Navigation
		{
			mode = ((AGJGCDIDOIH == IFFIPFCJFGB.Selectable) ? Navigation.Mode.Automatic : Navigation.Mode.None)
		};
		MCICICNEPDL.KJKHOEOBEPE(flag || AGJGCDIDOIH == IFFIPFCJFGB.Selected);
		DHAIJNHGOKM.color = PDMMGDOPOEM.ImageColor.get_Item((AGJGCDIDOIH != IFFIPFCJFGB.Selectable && AGJGCDIDOIH != IFFIPFCJFGB.Selected) ? 1 : 0);
		IIELBLPBLKC.SetBool(IMKNPIHHIGP, AGJGCDIDOIH == IFFIPFCJFGB.Selected);
		EBEJFEBCLKB();
	}

	private void EBEJFEBCLKB()
	{
		if (AJOLKBDEEKI == 0)
		{
			JNPPEMAIADP(NEKLDPPKGEA: false);
			return;
		}
		if (AGJGCDIDOIH == IFFIPFCJFGB.Exist || AGJGCDIDOIH == IFFIPFCJFGB.Current)
		{
			JNPPEMAIADP(NEKLDPPKGEA: false);
			return;
		}
		bool nEKLDPPKGEA = false;
		DOJMNCEFIOO dOJMNCEFIOO = HOMJKCMHFCE.JPIJOIMLAHE(PLBCGNKFCKB.ToString());
		if (dOJMNCEFIOO != null)
		{
			HashSet<string> hashSet = IPOOJMGOLIE.OJAJJCELBOE(AJOLKBDEEKI);
			dOJMNCEFIOO.MGAHHAMNLIM.FOAONKGEGFK(out var EFKLPICPEEE);
			nEKLDPPKGEA = hashSet.Contains(EFKLPICPEEE.ToString());
		}
		JNPPEMAIADP(nEKLDPPKGEA);
	}

	public void NACJGPJCCJF(Action JJKNCOLEFOO)
	{
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}
}
