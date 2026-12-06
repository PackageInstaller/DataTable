using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MLBKNFKLPMO
{
	[CompilerGenerated]
	private sealed class GHIOLKADAMG
	{
		public Action<EOICOPLMKAL, int> onClick;

		public EOICOPLMKAL guncmdData;

		public MLBKNFKLPMO _003C_003E4__this;

		public GHIOLKADAMG()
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

		internal void IONALCKIEOG(GameObject go)
		{
			onClick?.Invoke(guncmdData, _003C_003E4__this.JFDBEBMJNEE);
		}
	}

	[CompilerGenerated]
	private sealed class PEPDAFJHLBC
	{
		public bool isSelected;

		public Action<uint> onClick;

		public uint gunId;

		internal void GJLCHAALLIP(GameObject go)
		{
			if (!isSelected)
			{
				onClick?.Invoke(gunId);
			}
		}

		public PEPDAFJHLBC()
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

	public int JFDBEBMJNEE;

	private EOICOPLMKAL EPKCNLCKBAA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton EPIICHIJDMP;

	private ScrollListChild EEAFCBDDFOG;

	private RectTransform DLKGNKNFGEA;

	private RectTransform COILGLMEDAK;

	private RectTransform NFCAEGECMNG;

	private Image JLAOPHIJGLJ;

	private Image NAIBMBBMOOF;

	private Image MFKJAPBBBAB;

	private RectTransform BKKFCPHCNIC;

	private RectTransform HALNIBGOJOJ;

	private Text JMOJDDNCMLG;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private RectTransform HCCCMKBBEIF;

	public EOICOPLMKAL BPPJFDEBFFM => EPKCNLCKBAA;

	public void MHEEICBDOEE()
	{
	}

	public void CAGMEAKDDDH(uint GLMHFKJLMDP, bool JGOFOKFGDKI, Action<uint> FAPMMFAGJFE = null, bool BOHIJNPKCBA = false, bool OCMECELFIEG = false, bool GHOKBGHHPGH = false)
	{
		PEPDAFJHLBC CS_0024_003C_003E8__locals14 = new PEPDAFJHLBC();
		CS_0024_003C_003E8__locals14.isSelected = JGOFOKFGDKI;
		CS_0024_003C_003E8__locals14.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals14.gunId = GLMHFKJLMDP;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(CS_0024_003C_003E8__locals14.gunId, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		DNKJAAMJPIM dNKJAAMJPIM = HFGECEDBIFI.PLLLOEIFMGO(CS_0024_003C_003E8__locals14.gunId);
		string cLPIBAHMDDP = dataById.CLPIBAHMDDP;
		if (dNKJAAMJPIM != null)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dNKJAAMJPIM.OKKOOLHAJIJ);
			if (dataById2 != null)
			{
				cLPIBAHMDDP = dataById2.CLPIBAHMDDP;
			}
		}
		if (JLAOPHIJGLJ != null)
		{
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", cLPIBAHMDDP);
		}
		if (NAIBMBBMOOF != null)
		{
			NAIBMBBMOOF.sprite = BEIOPBKAHGJ(dataById.LLHOLOLDGHL);
		}
		if (MFKJAPBBBAB != null)
		{
			MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
		}
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = ((dataById.LOFOELMBDBM != null) ? dataById.LOFOELMBDBM.EFBNCCHMFCE : string.Empty);
		}
		bool jLDANEKNAAH = Singleton<LOFJLNJOJHC>.Instance.ADHJDFPKIGK(CS_0024_003C_003E8__locals14.gunId);
		DLKGNKNFGEA.KJKHOEOBEPE(jLDANEKNAAH);
		(bool, int) tuple = ((BOHIJNPKCBA && Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO != null) ? Singleton<LOFJLNJOJHC>.Instance.AKHAIKLNADO.NFFFPGENLKB(CS_0024_003C_003E8__locals14.gunId) : (false, 0));
		COILGLMEDAK.KJKHOEOBEPE(tuple.Item1);
		if (tuple.Item1)
		{
			LKOFIPCLDFP((tuple.Item2 + 1).ToString());
		}
		HALNIBGOJOJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		bool jLDANEKNAAH2 = (OCMECELFIEG && MHJIIPMGNOD.EHKDFGMHFMF(CS_0024_003C_003E8__locals14.gunId)) || (GHOKBGHHPGH && MHJIIPMGNOD.LKJEFAANEIB(CS_0024_003C_003E8__locals14.gunId));
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH2);
		NFCAEGECMNG.KJKHOEOBEPE(CS_0024_003C_003E8__locals14.isSelected);
		if (EEAFCBDDFOG != null)
		{
			if (EEAFCBDDFOG.transform.childCount <= 0)
			{
				EEAFCBDDFOG.GHHMGPGKEBD();
			}
			MDPAEFIMPLO mDPAEFIMPLO = new MDPAEFIMPLO(EEAFCBDDFOG.transform.GetChild(0));
			NJEACMNLNFB dataById3 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(dataById.NLICOIEBJDC);
			mDPAEFIMPLO.AMJFPFNAIMN(JMIBAFKJDJF: true);
			mDPAEFIMPLO.PKBKGFGNFBL(dataById3);
		}
		if (!(EPIICHIJDMP != null))
		{
			return;
		}
		EPIICHIJDMP.interactable = !CS_0024_003C_003E8__locals14.isSelected;
		EPIICHIJDMP.HNHNMLLJGOI((GameObject go) =>
		{
			if (!CS_0024_003C_003E8__locals14.isSelected)
			{
				CS_0024_003C_003E8__locals14.onClick?.Invoke(CS_0024_003C_003E8__locals14.gunId);
			}
		});
	}

	public MLBKNFKLPMO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EPIICHIJDMP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESFormationChrSelectChrHeadItem");
		EEAFCBDDFOG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDuty");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		COILGLMEDAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNumber");
		NFCAEGECMNG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSelNow");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		NAIBMBBMOOF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityBg");
		MFKJAPBBBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityLine");
		BKKFCPHCNIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSelNow_1");
		HALNIBGOJOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpExperience");
		JMOJDDNCMLG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Experience");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private Sprite BEIOPBKAHGJ(int LLHOLOLDGHL)
	{
		if (LLHOLOLDGHL >= 1 && LLHOLOLDGHL <= 5)
		{
			return APCFNMEIDEM.CJNGONEAOEM("Formation", $"Img_ESFormatioChrSel_QualityBg{LLHOLOLDGHL}");
		}
		return null;
	}

	public void ELFBCDHENMN(bool LHAKAMMMCHM)
	{
		EPIICHIJDMP.interactable = !LHAKAMMMCHM;
	}

	public void PKBKGFGNFBL(EOICOPLMKAL ANLDKKKCABK, NCFHPNIIJDD OEDJAIAEONJ, ECELNMCINFH HOIDOONBHGG, Action<EOICOPLMKAL, int> FAPMMFAGJFE = null)
	{
		GHIOLKADAMG CS_0024_003C_003E8__locals11 = new GHIOLKADAMG();
		CS_0024_003C_003E8__locals11.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals11.guncmdData = ANLDKKKCABK;
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		if (CS_0024_003C_003E8__locals11.guncmdData != null && CS_0024_003C_003E8__locals11.guncmdData.GOPBIHCCKAD != null)
		{
			JFDBEBMJNEE = OEDJAIAEONJ.JGHOMMNALCB;
			EPKCNLCKBAA = CS_0024_003C_003E8__locals11.guncmdData;
			DNKJAAMJPIM dNKJAAMJPIM = HFGECEDBIFI.PLLLOEIFMGO(EPKCNLCKBAA.OMPKIALFHKL);
			string cLPIBAHMDDP = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dNKJAAMJPIM.OKKOOLHAJIJ).CLPIBAHMDDP;
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", cLPIBAHMDDP);
			NAIBMBBMOOF.sprite = BEIOPBKAHGJ(EPKCNLCKBAA.GOPBIHCCKAD.LLHOLOLDGHL);
			MFKJAPBBBAB.color = HOMJKCMHFCE.BNKHNBLJLLJ(EPKCNLCKBAA.GOPBIHCCKAD.LLHOLOLDGHL);
			DCLHIBHKHKB.text = EPKCNLCKBAA.KHPNDKKKENF.LOFOELMBDBM.EFBNCCHMFCE;
			bool flag = Singleton<LOFJLNJOJHC>.Instance.ADHJDFPKIGK(CS_0024_003C_003E8__locals11.guncmdData);
			DLKGNKNFGEA.KJKHOEOBEPE(flag);
			if (OEDJAIAEONJ.IFGPLMAGBMO)
			{
				COILGLMEDAK.KJKHOEOBEPE(JLDANEKNAAH: true);
				LKOFIPCLDFP((OEDJAIAEONJ.CIBJAIHBPCE + 1).ToString());
			}
			else
			{
				COILGLMEDAK.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			ELFBCDHENMN(OEDJAIAEONJ.LGPEGMEDNPO);
			NFCAEGECMNG.KJKHOEOBEPE(OEDJAIAEONJ.HHEDCOIMPKC);
			if (EEAFCBDDFOG.transform.childCount <= 0)
			{
				EEAFCBDDFOG.GHHMGPGKEBD();
			}
			MDPAEFIMPLO mDPAEFIMPLO = new MDPAEFIMPLO(EEAFCBDDFOG.transform.GetChild(0));
			NJEACMNLNFB dataById = LKPKEOCIFAI.POFLOCECNIK.GetDataById(CS_0024_003C_003E8__locals11.guncmdData.GOPBIHCCKAD.NLICOIEBJDC);
			mDPAEFIMPLO.AMJFPFNAIMN(JMIBAFKJDJF: true);
			mDPAEFIMPLO.PKBKGFGNFBL(dataById);
			bool jLDANEKNAAH = HOIDOONBHGG == ECELNMCINFH.ExpertLevel && !flag;
			HALNIBGOJOJ.KJKHOEOBEPE(jLDANEKNAAH);
			JMOJDDNCMLG.text = Singleton<LOFJLNJOJHC>.Instance.OINCBALOIJI(EPKCNLCKBAA.OMPKIALFHKL).ToString();
			EPIICHIJDMP.HNHNMLLJGOI((GameObject go) =>
			{
				CS_0024_003C_003E8__locals11.onClick?.Invoke(CS_0024_003C_003E8__locals11.guncmdData, CS_0024_003C_003E8__locals11._003C_003E4__this.JFDBEBMJNEE);
			});
			HDNOCBKKKCH.KJKHOEOBEPE(MHJIIPMGNOD.EHKDFGMHFMF(EPKCNLCKBAA.OMPKIALFHKL) || MHJIIPMGNOD.LKJEFAANEIB(EPKCNLCKBAA.OMPKIALFHKL) || MHJIIPMGNOD.OLMEPMHNHED(EPKCNLCKBAA.OMPKIALFHKL));
		}
	}

	public void LKOFIPCLDFP(string EFAOABPGIJN)
	{
		ALECGJNLLNK.text = EFAOABPGIJN;
	}

	public void PIDHMKJGDII(long PAKJNBLLJEJ)
	{
		bool jLDANEKNAAH = PAKJNBLLJEJ == EPKCNLCKBAA.IHCHOJFOAAJ;
		NFCAEGECMNG.KJKHOEOBEPE(jLDANEKNAAH);
	}
}
