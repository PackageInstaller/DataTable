using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class COODACEKJIM
{
	[CompilerGenerated]
	private sealed class BKHKLPMKBKO
	{
		public Action<OEDHFKOHAFO.GKEFFGMGNHM> onClick;

		public COODACEKJIM _003C_003E4__this;

		internal void LLOBFHPDBIF(GameObject go)
		{
			onClick.OIGDDKFNLFK(_003C_003E4__this.JAJDCPHMGPC);
		}

		public BKHKLPMKBKO()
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
	}

	private OEDHFKOHAFO.GKEFFGMGNHM JAJDCPHMGPC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LJCLCNBCPND;

	private GFButton PELBLDDLJHA;

	private RectTransform GKLAPNBAHKJ;

	private Image EKOOKPDFGON;

	private RectTransform FPIAGMCHEII;

	private RectTransform ELFEFIOPCAD;

	private Image PMEOOJGIODJ;

	private RectTransform GOMBLFHPADI;

	private Image NHJGJMOPEDA;

	private Animator KIOGAJOAIAI;

	private RectTransform HHADBMIKDGP;

	public COODACEKJIM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void LAIIOADNGGC(uint MHNEDBJJAJC, OEDHFKOHAFO.GKEFFGMGNHM OAMIKBIBJNA, IPJEBGDPLAL FHHHHHIMABG = IPJEBGDPLAL.BlankStage)
	{
		JAJDCPHMGPC = OAMIKBIBJNA;
		HOOKCBGHHLC mDOEPDEILIN = OAMIKBIBJNA.MDOEPDEILIN;
		EKOOKPDFGON.sprite = APCFNMEIDEM.CJBCCEIKJMB(mDOEPDEILIN.OOIALDOLBOF(new HOOKCBGHHLC.EFINDNGGCDC((int)FHHHHHIMABG, 0)), 0u);
		LJCLCNBCPND.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(160039).NHIJNFCHPLL), mDOEPDEILIN.ELDHIKJAECJ(new HOOKCBGHHLC.EFINDNGGCDC((int)FHHHHHIMABG, 0)));
		int num = FKMFKJHEBJL.LHLJLJLLGLG(mDOEPDEILIN.IHCHOJFOAAJ);
		ELFEFIOPCAD.gameObject.SetActive(num > 0);
		if (num > 0)
		{
			MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
			PMEOOJGIODJ.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN + "_Weakpoint");
		}
		FPIAGMCHEII.gameObject.SetActive(!mDOEPDEILIN.MIPELPHMBBM);
		GKLAPNBAHKJ.gameObject.SetActive(value: false);
		GOMBLFHPADI.gameObject.SetActive(value: false);
		HHADBMIKDGP.gameObject.SetActive(value: false);
		List<OGPIJOIFLLB> list = HCMNLKAONJG.AHCIOIJIDOD((int)MHNEDBJJAJC, (int)JAJDCPHMGPC.MDOEPDEILIN.IHCHOJFOAAJ);
		if (list != null && list.Count > 0)
		{
			Sprite sprite = APCFNMEIDEM.NBGFBKGKBJN(list.get_Item(0).GPCAEFFCAME + "_Weakpoint");
			NHJGJMOPEDA.sprite = sprite;
			GOMBLFHPADI.gameObject.SetActive(value: true);
		}
		HHADBMIKDGP.gameObject.SetActive(OAMIKBIBJNA.HDIMCKIIKAJ);
	}

	public void NMDMDCJBLIN(uint CMIJCFHPPEM)
	{
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(CMIJCFHPPEM);
		if (dataById != null)
		{
			HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(CMIJCFHPPEM);
			JAJDCPHMGPC = new OEDHFKOHAFO.GKEFFGMGNHM(dataById2, BPLAIKECKJD: true);
			EKOOKPDFGON.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById.HJANMMINPGN);
			if (CABDKIHGEDP.NKFPKIKGMLE && MFOJJCADFLK.FNGCCMMKDEK(dataById.HJANMMINPGN))
			{
				EKOOKPDFGON.sprite = APCFNMEIDEM.FJJMIHIFIEA("Skill_MechaMelee_Active_1");
			}
			GKLAPNBAHKJ.gameObject.SetActive(value: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LJCLCNBCPND = EBPOFLJGDIC.GMBACJEEACH<Text>("m_SkillLV");
		PELBLDDLJHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("m_RootBtn");
		GKLAPNBAHKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("m_TransSkillLV");
		EKOOKPDFGON = EBPOFLJGDIC.GMBACJEEACH<Image>("m_SkillIcon");
		FPIAGMCHEII = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFrame");
		ELFEFIOPCAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Element");
		PMEOOJGIODJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Element");
		GOMBLFHPADI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponWeak");
		NHJGJMOPEDA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponWeak");
		KIOGAJOAIAI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_ComChrEnemySkillItem");
		HHADBMIKDGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExpandSkill");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JMBIMIDECAE(Action<OEDHFKOHAFO.GKEFFGMGNHM> FAPMMFAGJFE)
	{
		BKHKLPMKBKO CS_0024_003C_003E8__locals4 = new BKHKLPMKBKO();
		CS_0024_003C_003E8__locals4.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		PELBLDDLJHA.HNHNMLLJGOI((GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.onClick.OIGDDKFNLFK(CS_0024_003C_003E8__locals4._003C_003E4__this.JAJDCPHMGPC);
		});
	}
}
