using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AKFJFMJMCKI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class HFAGPIOJMOA
	{
		public AKFJFMJMCKI _003C_003E4__this;

		public int index;

		internal void JPFAJDFAOBD(object go)
		{
			_003C_003E4__this.OBBAHOMKLNP();
			_003C_003E4__this.NMFNCAJDPAA.HEDCPPCEKLP = 0u;
			_003C_003E4__this.NMFNCAJDPAA.CJFIHOFKGBI = _003C_003E4__this.BMPAGFIFFDE.get_Item(index);
			JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL hFEONDBAKJL = Singleton<HNODGCDADKL>.Instance.KCMKEAGNNJL(_003C_003E4__this.NMFNCAJDPAA.CJFIHOFKGBI);
			int num = ((hFEONDBAKJL.OOPCDMFNNIE >= 0) ? hFEONDBAKJL.OOPCDMFNNIE : 0);
			_003C_003E4__this.NMFNCAJDPAA.EBKOMKJLDGG = Mathf.CeilToInt((float)(num * _003C_003E4__this.NMFNCAJDPAA.NOHEKEKFNBK) / 100f) + _003C_003E4__this.NMFNCAJDPAA.EBKOMKJLDGG;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourCompareDialog, _003C_003E4__this.NMFNCAJDPAA);
		}

		public HFAGPIOJMOA()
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

	[CompilerGenerated]
	private sealed class NANHKJNCEHJ
	{
		public LCKLPHAEICP gunData;

		public AKFJFMJMCKI _003C_003E4__this;

		public NANHKJNCEHJ()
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

	[CompilerGenerated]
	private sealed class JKHOMJCPBNL
	{
		public Transform parent;

		public NANHKJNCEHJ CS_0024_003C_003E8__locals1;

		public JKHOMJCPBNL()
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

		internal void KIOHKCDHOCN(string arg1, Object o, object u)
		{
			GameObject gameObject = (GameObject)o;
			if (!(gameObject == null))
			{
				gameObject.transform.SetParent(parent, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localScale = Vector3.one;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				component.PBEDHJLFBHF(CS_0024_003C_003E8__locals1.gunData.ENLMGGLOEFO);
				component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
				CS_0024_003C_003E8__locals1._003C_003E4__this.BKNHPPNEDHA.Add(gameObject);
			}
		}
	}

	public MLOBFBNHHHG NMFNCAJDPAA;

	private List<uint> BMPAGFIFFDE = new List<uint>();

	private List<GameObject> BKNHPPNEDHA = new List<GameObject>();

	private int CANFKBGBAJD;

	private Transform[] FPCDICDKCFD;

	private Transform[] MPPNJOOEEJK;

	private Image[] NJNHOEFLKLE;

	private Text[] ACGLHJCECBA;

	private Text[] IDANGDNPANL;

	private Image[] LFOLEIINCPK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton MCHLMINCIHB;

	private RectTransform EJNNMLEKLAF;

	private CanvasGroup ELPEAMOMHOI;

	private GFButton LOKBPLDAGEN;

	private RectTransform AMGFHIFGBLF;

	private CanvasGroup MPIGFMFJDEF;

	private GFButton OEJKLOFIHKO;

	private RectTransform MIFDJPLIMOD;

	private CanvasGroup HKDCNPAEINB;

	private Text EDNCJFLNFKN;

	private Image EAOPPNEGODN;

	private Text DACDFNBPEOC;

	private Text IGKDKBFAADJ;

	private Image BHOPBAJFIPI;

	private Text KKCGJIBCECH;

	private Text FJKLFGEFKMP;

	private Image HEAOIGMLOOD;

	private Text FEAMOPKDNBO;

	private Text KJDECEGAPJO;

	private Image IEPLHKLBNJP;

	private Image BAHNNJJDHLL;

	private Image GBHEOBEMOBA;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void GOGJMFFDLEE(object BPHHALPPCME)
	{
		LIFGEAPPCNK(NMBFAHLNFFF: true);
	}

	private void BHMGLFGDPGC(int JFDBEBMJNEE)
	{
		HFAGPIOJMOA CS_0024_003C_003E8__locals12 = new HFAGPIOJMOA();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.index = JFDBEBMJNEE;
		JMNKAHAFJKC(0.1f, (object go) =>
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this.OBBAHOMKLNP();
			CS_0024_003C_003E8__locals12._003C_003E4__this.NMFNCAJDPAA.HEDCPPCEKLP = 0u;
			CS_0024_003C_003E8__locals12._003C_003E4__this.NMFNCAJDPAA.CJFIHOFKGBI = CS_0024_003C_003E8__locals12._003C_003E4__this.BMPAGFIFFDE.get_Item(CS_0024_003C_003E8__locals12.index);
			JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL hFEONDBAKJL = Singleton<HNODGCDADKL>.Instance.KCMKEAGNNJL(CS_0024_003C_003E8__locals12._003C_003E4__this.NMFNCAJDPAA.CJFIHOFKGBI);
			int num = ((hFEONDBAKJL.OOPCDMFNNIE >= 0) ? hFEONDBAKJL.OOPCDMFNNIE : 0);
			CS_0024_003C_003E8__locals12._003C_003E4__this.NMFNCAJDPAA.EBKOMKJLDGG = Mathf.CeilToInt((float)(num * CS_0024_003C_003E8__locals12._003C_003E4__this.NMFNCAJDPAA.NOHEKEKFNBK) / 100f) + CS_0024_003C_003E8__locals12._003C_003E4__this.NMFNCAJDPAA.EBKOMKJLDGG;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourCompareDialog, CS_0024_003C_003E8__locals12._003C_003E4__this.NMFNCAJDPAA);
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MCHLMINCIHB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSpine1");
		EJNNMLEKLAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root1");
		ELPEAMOMHOI = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GrpHL1");
		LOKBPLDAGEN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSpine2");
		AMGFHIFGBLF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root2");
		MPIGFMFJDEF = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GrpHL2");
		OEJKLOFIHKO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnSpine3");
		MIFDJPLIMOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root3");
		HKDCNPAEINB = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_GrpHL3");
		EDNCJFLNFKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTips");
		EAOPPNEGODN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon1");
		DACDFNBPEOC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ScoreNum1");
		IGKDKBFAADJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuildingNum1");
		BHOPBAJFIPI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon2");
		KKCGJIBCECH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ScoreNum2");
		FJKLFGEFKMP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuildingNum2");
		HEAOIGMLOOD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon3");
		FEAMOPKDNBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ScoreNum3");
		KJDECEGAPJO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BuildingNum3");
		IEPLHKLBNJP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality1");
		BAHNNJJDHLL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality2");
		GBHEOBEMOBA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality3");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		foreach (GameObject item in BKNHPPNEDHA)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		BKNHPPNEDHA = null;
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BPEABJHNNOE.JFHELBAHNIM(EANLGNOHIBE);
		MPPNJOOEEJK = new Transform[3] { MCHLMINCIHB.transform, LOKBPLDAGEN.transform, OEJKLOFIHKO.transform };
		FPCDICDKCFD = new Transform[3] { EJNNMLEKLAF, AMGFHIFGBLF, MIFDJPLIMOD };
		NJNHOEFLKLE = new Image[3] { EAOPPNEGODN, BHOPBAJFIPI, HEAOIGMLOOD };
		ACGLHJCECBA = new Text[3] { DACDFNBPEOC, KKCGJIBCECH, FEAMOPKDNBO };
		IDANGDNPANL = new Text[3] { IGKDKBFAADJ, FJKLFGEFKMP, KJDECEGAPJO };
		LFOLEIINCPK = new Image[3] { IEPLHKLBNJP, BAHNNJJDHLL, GBHEOBEMOBA };
		foreach (JBMCOJOIJKO.FNFAPNNDOMG.HFEONDBAKJL item in Singleton<HNODGCDADKL>.Instance.DKAEFCGJAKP)
		{
			if (item.HCCEKGHIDPL != 0 && !item.HEOOJPLCFJB)
			{
				BMPAGFIFFDE.Add(item.HCCEKGHIDPL);
			}
		}
		LIFGEAPPCNK(NMBFAHLNFFF: false);
		BKLNOBHICGJ();
		BLNADMDHGNK();
	}

	private void BKLNOBHICGJ()
	{
		MCHLMINCIHB.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			LIFGEAPPCNK(NMBFAHLNFFF: false);
			BHMGLFGDPGC(0);
		});
		LOKBPLDAGEN.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			LIFGEAPPCNK(NMBFAHLNFFF: false);
			BHMGLFGDPGC(1);
		});
		OEJKLOFIHKO.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			LIFGEAPPCNK(NMBFAHLNFFF: false);
			BHMGLFGDPGC(2);
		});
		JMNKAHAFJKC(1f, (object BPHHALPPCME) =>
		{
			LIFGEAPPCNK(NMBFAHLNFFF: true);
		});
	}

	public AKFJFMJMCKI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		NMFNCAJDPAA = BLBAOLKJKLI.CEGOMBCLFEM as MLOBFBNHHHG;
	}

	private void LIFGEAPPCNK(bool NMBFAHLNFFF)
	{
		MCHLMINCIHB.interactable = NMBFAHLNFFF;
		LOKBPLDAGEN.interactable = NMBFAHLNFFF;
		OEJKLOFIHKO.interactable = NMBFAHLNFFF;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void DAIIKJJIFEJ(GameObject PJIBLJBPEAO)
	{
		LIFGEAPPCNK(NMBFAHLNFFF: false);
		BHMGLFGDPGC(0);
	}

	public void BLNADMDHGNK()
	{
		Transform[] mPPNJOOEEJK = MPPNJOOEEJK;
		for (int i = 0; i < mPPNJOOEEJK.Length; i++)
		{
			mPPNJOOEEJK[i].KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		for (int j = 0; j < BMPAGFIFFDE.Count; j++)
		{
			NANHKJNCEHJ nANHKJNCEHJ = new NANHKJNCEHJ();
			nANHKJNCEHJ._003C_003E4__this = this;
			MPPNJOOEEJK[j].KJKHOEOBEPE(JLDANEKNAAH: true);
			nANHKJNCEHJ.gunData = LKPKEOCIFAI.LOLLALCNDDC.GetDataById(BMPAGFIFFDE.get_Item(j));
			if (nANHKJNCEHJ.gunData != null)
			{
				JKHOMJCPBNL CS_0024_003C_003E8__locals6 = new JKHOMJCPBNL();
				CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = nANHKJNCEHJ;
				CS_0024_003C_003E8__locals6.parent = FPCDICDKCFD[j];
				Singleton<JIHMNDGPNMF>.Instance.PFBMNIEDBFB(CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.gunData.ENLMGGLOEFO, (string arg1, Object o, object u) =>
				{
					GameObject gameObject = (GameObject)o;
					if (!(gameObject == null))
					{
						gameObject.transform.SetParent(CS_0024_003C_003E8__locals6.parent, worldPositionStays: false);
						gameObject.transform.localPosition = Vector3.zero;
						gameObject.transform.localScale = Vector3.one;
						GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
						component.PBEDHJLFBHF(CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.gunData.ENLMGGLOEFO);
						component.PADJHECFOCO("idle", EIJJJNEBLLN: true);
						CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1._003C_003E4__this.BKNHPPNEDHA.Add(gameObject);
					}
				});
			}
			NJNHOEFLKLE[j].sprite = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
			ACGLHJCECBA[j].text = Singleton<HNODGCDADKL>.Instance.CNIENANLKMB(BMPAGFIFFDE.get_Item(j)).ToString();
			IDANGDNPANL[j].text = Singleton<HNODGCDADKL>.Instance.ACHPINFGCLE(BMPAGFIFFDE.get_Item(j)).ToString();
			LFOLEIINCPK[j].color = Singleton<HNODGCDADKL>.Instance.MMFCINKMKNA(BMPAGFIFFDE.get_Item(j));
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void BNNKMNKEOPM(GameObject PJIBLJBPEAO)
	{
		LIFGEAPPCNK(NMBFAHLNFFF: false);
		BHMGLFGDPGC(2);
	}

	[CompilerGenerated]
	private void GINEDMOIDNN(GameObject PJIBLJBPEAO)
	{
		LIFGEAPPCNK(NMBFAHLNFFF: false);
		BHMGLFGDPGC(1);
	}
}
