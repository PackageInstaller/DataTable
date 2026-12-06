using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HGCHPJOHMAA
{
	private GameObject GEBFAEDMKJI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton LOKGHMHPHFM;

	private Text IMFFACDMMAO;

	private RectTransform HDNOCBKKKCH;

	private Image GBPKIOJKBPO;

	private Text DCLHIBHKHKB;

	private Image GCLAMIDCKEG;

	private Image LBHEJMDLBEI;

	private RectTransform LAAFPKIIJNJ;

	private RectTransform KEHGLNKGCKO;

	private RectTransform DLABECIBKKA;

	private RectTransform LDDDOLDEGOI;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint JCMPNABLJHO)
	{
		if (JCMPNABLJHO == GMDHDIBKINA.KFCEBCGFPNH)
		{
			LCJGDEFIMIA(Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO);
			return;
		}
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		LCNDODPFMJK dataById = LKPKEOCIFAI.PGCEGBCHNLE.GetDataById(JCMPNABLJHO);
		if (dataById == null)
		{
			return;
		}
		IMFFACDMMAO.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		string text = dataById.OEHBJHOIKDN;
		if (!string.IsNullOrEmpty(text))
		{
			KEHGLNKGCKO.KJKHOEOBEPE(JLDANEKNAAH: false);
			LAAFPKIIJNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (GEBFAEDMKJI != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GEBFAEDMKJI);
			}
			GEBFAEDMKJI = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/Dynamic/Title/" + text + ".prefab", LDDDOLDEGOI);
			LDDDOLDEGOI.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		LDDDOLDEGOI.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!string.IsNullOrEmpty(dataById.HJANMMINPGN))
		{
			GBPKIOJKBPO.sprite = APCFNMEIDEM.HCNLHOBIPMN(dataById.HJANMMINPGN);
			if (!string.IsNullOrEmpty(dataById.HMHJJEMPHPB))
			{
				LBHEJMDLBEI.sprite = APCFNMEIDEM.OOIALDOLBOF("Assets/_UI/UIRes/Atlas/Icon/Avatar", dataById.HMHJJEMPHPB);
				LAAFPKIIJNJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			else
			{
				LAAFPKIIJNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			KEHGLNKGCKO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			KEHGLNKGCKO.KJKHOEOBEPE(JLDANEKNAAH: false);
			LAAFPKIIJNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void JDICMDMNGHK(RolePublicCmdData IOMJJOIODFH)
	{
		if (IOMJJOIODFH != null)
		{
			if (IOMJJOIODFH.MDEGFOMNGGA == LKPKEOCIFAI.HJEOEEHIBHG.KNAABIIDIIE)
			{
				LoggerHelper.Error("默认成就视为空成就，该类不支持显示，要在传递进来前判断并隐藏显示");
				AGHHMENBCAK(IDJOLHPECMD: false);
			}
			else if (IOMJJOIODFH.MDEGFOMNGGA == GMDHDIBKINA.KFCEBCGFPNH)
			{
				LCJGDEFIMIA(IOMJJOIODFH);
			}
			else
			{
				PKBKGFGNFBL(IOMJJOIODFH.MDEGFOMNGGA);
			}
		}
	}

	public HGCHPJOHMAA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public HGCHPJOHMAA()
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

	public void LCJGDEFIMIA(RolePublicCmdData IOMJJOIODFH)
	{
		string text;
		string text2;
		if (IOMJJOIODFH.FMMHLGLPKKM == Singleton<AccountNetCmdHandler>.Instance.GetUID())
		{
			text = Singleton<BGOLELMCJCK>.Instance.EJDEPBFBHHA();
			text2 = Singleton<BGOLELMCJCK>.Instance.CFKABLKOIBN();
		}
		else
		{
			text = Singleton<BGOLELMCJCK>.Instance.JCFEDOHIGEL(IOMJJOIODFH.OJMMBKNFBDC);
			text2 = Singleton<BGOLELMCJCK>.Instance.FMGNFLIEKBH(IOMJJOIODFH.OJMMBKNFBDC);
		}
		string text3 = IOMJJOIODFH.EIADDNIJOLC;
		IMFFACDMMAO.text = text3;
		if (!string.IsNullOrEmpty(text2))
		{
			DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: true);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.OBCOFMDHLHD(text2);
		}
		else
		{
			DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (!string.IsNullOrEmpty(text))
		{
			GBPKIOJKBPO.sprite = APCFNMEIDEM.HCNLHOBIPMN(text);
			KEHGLNKGCKO.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			KEHGLNKGCKO.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		LAAFPKIIJNJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		LDDDOLDEGOI.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void AEODKCAPBCM(bool NMBFAHLNFFF)
	{
		LOKGHMHPHFM.interactable = NMBFAHLNFFF;
	}

	public void AEDKECELCOJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void MHEEICBDOEE()
	{
		if (GEBFAEDMKJI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(GEBFAEDMKJI);
			GEBFAEDMKJI = null;
		}
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void BIPHEMFGAFD(Transform NMMILDIJDLE)
	{
		GameObject gameObject = Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComReputationTitleItem.prefab", MOAEJIFDJCF: false), NMMILDIJDLE);
		CABFAEFNFJI(gameObject.transform);
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LOKGHMHPHFM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Reputation");
		IMFFACDMMAO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Reputation");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LBHEJMDLBEI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Chr");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
		KEHGLNKGCKO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Bg");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		LDDDOLDEGOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dynamic");
	}
}
