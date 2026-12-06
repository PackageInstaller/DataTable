using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NKDIOCJLJPG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class LAEGFEPAAHE
	{
		public NKDIOCJLJPG _003C_003E4__this;

		public uint _submoduleId;

		internal void INIFJEHAPPG()
		{
			_003C_003E4__this.CFHIPHDPNFF(_submoduleId);
		}

		public LAEGFEPAAHE()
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
	private sealed class PMBIEJNACIC
	{
		public NKDIOCJLJPG _003C_003E4__this;

		public FIIHKPPPKLA tmpPlanData;

		public PMBIEJNACIC()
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
	private sealed class APFILCIAPCL
	{
		public uint groupId;

		public PMBIEJNACIC CS_0024_003C_003E8__locals1;

		internal void MFIIFPHPAEM(int no)
		{
			if (no == -1000001 && CS_0024_003C_003E8__locals1._003C_003E4__this.BFNMHCFDELN == APPKLJPNHMB.Show)
			{
				Singleton<LMAIIFAKIDH>.Instance.PIGPBHEECBL(CS_0024_003C_003E8__locals1._003C_003E4__this.KDABBICNPDJ, CS_0024_003C_003E8__locals1._003C_003E4__this.AIEEOHNGEGG, CS_0024_003C_003E8__locals1.tmpPlanData, groupId);
				CS_0024_003C_003E8__locals1._003C_003E4__this.JMIMJLGFKGJ();
			}
		}

		public APFILCIAPCL()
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

	private uint DJNFMGONDPM;

	private uint KDABBICNPDJ;

	private Dictionary<uint, CPOEBABNHPM> NKNHGMDPAOP = new Dictionary<uint, CPOEBABNHPM>();

	private DALANANJKPD ECHMEODICMO;

	private KCGABDGICPG LCKIJLBGJKO;

	private MFNFLIEADHP AIEEOHNGEGG;

	private FIIHKPPPKLA KNPGPGKIGOM;

	private float BILAIJGNGMJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text MDJHMONOKAJ;

	private Text HFKPLEEGHGC;

	private Text PEJFJCDLECH;

	private Text DLDEMHMKPKI;

	private Text AEAEMNGPIFA;

	private Text DCLHIBHKHKB;

	private Text HGBHFDJBHJM;

	private Text CHFPMCKCACN;

	private Text CODCJAHHAHH;

	private Text PKFKHBDEMNG;

	private Text FGIJBALNNLK;

	private Text LDEHMDLKCGC;

	private GFButton LDEDGLHAGAL;

	private GFButton LHMNPIDIJIE;

	private GFButton DNLGPNAPDFI;

	private GFButton GPBCIPNICCJ;

	private Button DIIDOGIHKDH;

	private Button LJCHINACECN;

	private Button NPJBJKFADGI;

	private Button IDEFLNDDIKE;

	private Button DAGIGAOFNBP;

	private Button MCGELABEODL;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private RectTransform PPJLLJAAKJN;

	private RectTransform LAJMPDNBNJG;

	private ScrollListChild CAGOOGALKNF;

	private Image JLNFBKDFJEN;

	private Image IBBMCPMDBPK;

	private RectTransform JLHMJGAHINC;

	private RectTransform IDIIJDPIMGM;

	private RectTransform PKDOLLMAFDL;

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		Singleton<FDBHFFLALCK>.Instance.OCLEACEAJMH(DJNFMGONDPM, KDABBICNPDJ);
		JELKHJJEHDL();
		JMIMJLGFKGJ();
		KPMFLLACLBA();
		OCLEOMFCKIB();
	}

	private void CFHIPHDPNFF(uint OILOCBFJNAI)
	{
		LoggerHelper.Info(OILOCBFJNAI);
		if (!Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out var KNPGPGKIGOM, out var PAPJDGEPNMB))
		{
			uint value;
			if ((PAPJDGEPNMB & 2) != 0)
			{
				if (AIEEOHNGEGG != null)
				{
					string format = HOMJKCMHFCE.OHCJMPDJEOL(271122, DJNFMGONDPM, 1u, AIEEOHNGEGG.PAPJDGEPNMB);
					string arg = ((KNPGPGKIGOM != null) ? NJLJGIPKOMP.DPNHHMCGAOC(KNPGPGKIGOM.EFEEKGFGNAF()) : "");
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(format, arg));
				}
			}
			else if ((PAPJDGEPNMB & 4) != 0)
			{
				if (AIEEOHNGEGG != null)
				{
					string format2 = HOMJKCMHFCE.OHCJMPDJEOL(271123, DJNFMGONDPM, 1u, AIEEOHNGEGG.PAPJDGEPNMB);
					string arg2 = ((KNPGPGKIGOM != null) ? NJLJGIPKOMP.DPNHHMCGAOC(KNPGPGKIGOM.EFEEKGFGNAF()) : "");
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(format2, arg2));
				}
			}
			else if ((PAPJDGEPNMB & 1) != 0 && AIEEOHNGEGG.ADMDOAHIKJH.TryGetValue(OILOCBFJNAI, out value))
			{
				IOCMAIHBBPM dataById = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(value);
				if (dataById != null)
				{
					PDOCNHDPILG.DLPJCGHFIBL(dataById.BFMLOLHOLPC.EFBNCCHMFCE);
				}
			}
			return;
		}
		Singleton<FDBHFFLALCK>.Instance.NHOGKGNONIA(KDABBICNPDJ, OILOCBFJNAI);
		JMIMJLGFKGJ();
		switch (OILOCBFJNAI)
		{
		case 22001u:
			ActivityKittyCafeHelper.HFJADODBKOH();
			break;
		case 22002u:
			IOMBCJGCKNG.KPOBLNHONPM();
			break;
		case 21001u:
			FANDOJJEJKF.JLAGCKLLMEN(new FANDOJJEJKF.BJNDKNKPHAM(DJNFMGONDPM, KDABBICNPDJ));
			break;
		case 21003u:
			Singleton<HNODGCDADKL>.Instance.MBGBOJJPFBC();
			break;
		case 2002u:
			FLGIOPFPDMO(OILOCBFJNAI);
			break;
		case 2006u:
			FLGIOPFPDMO(OILOCBFJNAI);
			break;
		case 2001u:
			GJMLKHLCNCB(OILOCBFJNAI, 1);
			break;
		case 2005u:
			GJMLKHLCNCB(OILOCBFJNAI, 1);
			break;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		MDJHMONOKAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LastTime");
		HFKPLEEGHGC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Last");
		PEJFJCDLECH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StoreNum1");
		DLDEMHMKPKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StoreNum2");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HGBHFDJBHJM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hard");
		CHFPMCKCACN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Normal");
		CODCJAHHAHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time_1");
		PKFKHBDEMNG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name_1");
		FGIJBALNNLK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hard_1");
		LDEHMDLKCGC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Normal_1");
		LDEDGLHAGAL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Mission");
		LHMNPIDIJIE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Shop");
		DNLGPNAPDFI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Anniversary1stMain_Bottom");
		GPBCIPNICCJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Anniversary1stMain_Bottom_1");
		DIIDOGIHKDH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Kitty");
		LJCHINACECN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Rogue");
		NPJBJKFADGI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Challenge1");
		IDEFLNDDIKE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Shoot");
		DAGIGAOFNBP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Monopoly");
		MCGELABEODL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Challenge2");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		PPJLLJAAKJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_2");
		LAJMPDNBNJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_3");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		JLNFBKDFJEN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_StoreIcon1");
		IBBMCPMDBPK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_StoreIcon2");
		JLHMJGAHINC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MissionRedPoint");
		IDIIJDPIMGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum1");
		PKDOLLMAFDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNum2");
	}

	private void FLGIOPFPDMO(uint OILOCBFJNAI)
	{
		uint num = AIEEOHNGEGG.JFGMAJNDNND[OILOCBFJNAI];
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(num);
		if (dataById == null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260007));
			return;
		}
		PMNLBNJDBDB.LMPOGDFLNBF lCHDHKPOFMB = new PMNLBNJDBDB.LMPOGDFLNBF(0, num, dataById.PFINJNBFBFG, DJNFMGONDPM);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBChallengePanel, lCHDHKPOFMB);
	}

	private async void MONGNCIHBLI(uint OILOCBFJNAI)
	{
		if (LCKIJLBGJKO != null && ECHMEODICMO != null && AIEEOHNGEGG != null && Singleton<NBEEPPJNIOP>.Instance.DFDCJEJFMNG(LCKIJLBGJKO.IHCHOJFOAAJ, OILOCBFJNAI, out var puzzlePlanData, out var _) && AIEEOHNGEGG.IHKPHLFBMKJ.TryGetValue(OILOCBFJNAI, out var missionId))
		{
			DLODMMBEMDK(NGADOECMJMP: false);
			global::GCIKIDGGLHL<DPDHDEHDNAG> gCIKIDGGLHL = await Singleton<NBEEPPJNIOP>.Instance.OPOMAHEDOKF(LCKIJLBGJKO.IHCHOJFOAAJ, OILOCBFJNAI);
			DLODMMBEMDK(NGADOECMJMP: true);
			if (gCIKIDGGLHL.FFLPOHGNOJL())
			{
				FEBHFDNKIDM.PPLMNIGMNKK lCHDHKPOFMB = new FEBHFDNKIDM.PPLMNIGMNKK(missionId, -1, puzzlePlanData.IHCHOJFOAAJ, ECHMEODICMO.IHCHOJFOAAJ, LCKIJLBGJKO.IHCHOJFOAAJ, OILOCBFJNAI);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBPuzzleChallengePanel, lCHDHKPOFMB);
			}
		}
	}

	private void KPMFLLACLBA()
	{
		foreach (KeyValuePair<uint, CPOEBABNHPM> item in NKNHGMDPAOP)
		{
			item.Value.JDDFDDIPHHH(KOIOGLNOFPH: true);
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void KEBGBDJEGAA()
	{
		if (KNPGPGKIGOM != null)
		{
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num >= KNPGPGKIGOM.EFEEKGFGNAF() && num < KNPGPGKIGOM.COCEFBFAFOA())
			{
				uint lHGLPOPJFJC = (uint)(KNPGPGKIGOM.COCEFBFAFOA() - num);
				HFKPLEEGHGC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(273001), DKPKAKAEJLO.FGFEBGGJAKA(lHGLPOPJFJC));
			}
			else
			{
				HFKPLEEGHGC.text = HOMJKCMHFCE.OEFJKLGKDEC(340002);
			}
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MLMKNPCIAIB(CFPODFFLANF.RefreshRedPoint, JMIMJLGFKGJ);
		MLMKNPCIAIB(1152u, FGIGFEIJEMG);
		MLMKNPCIAIB(EAMAEBBNIGL.SubmoduleOpen, MMCFAKKJKKI);
		MLMKNPCIAIB(OCCHHEPOCNL.ThemeActivityEnd, LKGAFLNJHPK);
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(LDEDGLHAGAL).onClick = PDCMPJBAACP;
		ButtonEventTriggerListener.GMBACJEEACH(LHMNPIDIJIE).onClick = MEBGPKLLOPA;
		if (MMCIMBBDCPD.CEGOMBCLFEM is DPPFKGFJEBB dPPFKGFJEBB)
		{
			DJNFMGONDPM = dPPFKGFJEBB.DJNFMGONDPM;
			KDABBICNPDJ = dPPFKGFJEBB.KDABBICNPDJ;
		}
		else if (MMCIMBBDCPD.CEGOMBCLFEM is int[] array)
		{
			DJNFMGONDPM = (uint)array[0];
			KDABBICNPDJ = (uint)array[1];
		}
		Singleton<FDBHFFLALCK>.Instance.OCLEACEAJMH(DJNFMGONDPM, KDABBICNPDJ);
		Singleton<MGAKAMGODCN>.Instance.BBKJLDMDLAG = DJNFMGONDPM;
		ECHMEODICMO = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(DJNFMGONDPM);
		LCKIJLBGJKO = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		AIEEOHNGEGG = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(LCKIJLBGJKO.FNFIJGALEAC);
		MDPHBEDHNFI.text = ECHMEODICMO.LOFOELMBDBM.EFBNCCHMFCE;
		KNPGPGKIGOM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(LCKIJLBGJKO.JCBIJCJMMHJ);
		if (KNPGPGKIGOM != null)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(KNPGPGKIGOM.EFEEKGFGNAF());
			DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(KNPGPGKIGOM.COCEFBFAFOA());
			string arg = dateTime.ToString("yyyy.MM.dd/HH:mm");
			string arg2 = dateTime2.ToString("yyyy.MM.dd/HH:mm");
			MDJHMONOKAJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(274009), arg, arg2);
		}
		HMFDPAGOLHP(22001u, DIIDOGIHKDH.transform);
		HMFDPAGOLHP(22002u, LJCHINACECN.transform);
		HMFDPAGOLHP(2002u, NPJBJKFADGI.transform);
		HMFDPAGOLHP(21001u, IDEFLNDDIKE.transform);
		HMFDPAGOLHP(21003u, DAGIGAOFNBP.transform);
		HMFDPAGOLHP(2006u, MCGELABEODL.transform);
		HMFDPAGOLHP(2001u, DNLGPNAPDFI.transform);
		HMFDPAGOLHP(2005u, GPBCIPNICCJ.transform);
		JELKHJJEHDL();
		JMIMJLGFKGJ();
		OCLEOMFCKIB();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void JELKHJJEHDL()
	{
		IDIIJDPIMGM.KJKHOEOBEPE(JLDANEKNAAH: false);
		PKDOLLMAFDL.KJKHOEOBEPE(JLDANEKNAAH: false);
		string[] array = ECHMEODICMO.NKALKLGKJIG.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			uint num = uint.Parse(array[i].Split(':')[0]);
			switch (i)
			{
			case 0:
				IDIIJDPIMGM.KJKHOEOBEPE(JLDANEKNAAH: true);
				JLNFBKDFJEN.sprite = APCFNMEIDEM.NKNPPPJIJLH(num);
				PEJFJCDLECH.text = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L).ToString();
				break;
			case 1:
				PKDOLLMAFDL.KJKHOEOBEPE(JLDANEKNAAH: true);
				IBBMCPMDBPK.sprite = APCFNMEIDEM.NKNPPPJIJLH(num);
				DLDEMHMKPKI.text = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L).ToString();
				break;
			}
		}
	}

	private void JMIMJLGFKGJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JMIMJLGFKGJ();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (Time.time - BILAIJGNGMJ < 1f)
		{
			return;
		}
		BILAIJGNGMJ = Time.time;
		KEBGBDJEGAA();
		foreach (KeyValuePair<uint, CPOEBABNHPM> item in NKNHGMDPAOP)
		{
			item.Value.Update();
		}
	}

	private void MMCFAKKJKKI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint oILOCBFJNAI = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		AFBMJCNGJFE(oILOCBFJNAI);
	}

	private void AFBMJCNGJFE(uint OILOCBFJNAI)
	{
		PMBIEJNACIC pMBIEJNACIC = new PMBIEJNACIC();
		pMBIEJNACIC._003C_003E4__this = this;
		if (!Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out pMBIEJNACIC.tmpPlanData, out var _))
		{
			return;
		}
		switch (OILOCBFJNAI)
		{
		case 20002u:
			Singleton<MBFIJOJKPEA>.Instance.IPDHMAJNGLC(KDABBICNPDJ);
			break;
		case 20006u:
		{
			if (AIEEOHNGEGG.IHKPHLFBMKJ.TryGetValue(OILOCBFJNAI, out var value))
			{
				Singleton<IBNODCBIFKG>.Instance.IEODHJEKPHM(KDABBICNPDJ, value);
			}
			break;
		}
		case 22001u:
		{
			APFILCIAPCL CS_0024_003C_003E8__locals8 = new APFILCIAPCL();
			CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1 = pMBIEJNACIC;
			if (!AIEEOHNGEGG.IHKPHLFBMKJ.TryGetValue(OILOCBFJNAI, out CS_0024_003C_003E8__locals8.groupId))
			{
				break;
			}
			Singleton<LMAIIFAKIDH>.Instance.JFCKJOFPADJ(KDABBICNPDJ, (int no) =>
			{
				if (no == -1000001 && CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1._003C_003E4__this.BFNMHCFDELN == APPKLJPNHMB.Show)
				{
					Singleton<LMAIIFAKIDH>.Instance.PIGPBHEECBL(CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1._003C_003E4__this.KDABBICNPDJ, CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1._003C_003E4__this.AIEEOHNGEGG, CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1.tmpPlanData, CS_0024_003C_003E8__locals8.groupId);
					CS_0024_003C_003E8__locals8.CS_0024_003C_003E8__locals1._003C_003E4__this.JMIMJLGFKGJ();
				}
			});
			break;
		}
		}
	}

	private void LKGAFLNJHPK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		if (num != 0 && num == KDABBICNPDJ)
		{
			Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
		}
	}

	private void GJMLKHLCNCB(uint OILOCBFJNAI, int FLMCCPHGMCC)
	{
		if (KNPGPGKIGOM != null)
		{
			Singleton<MGAKAMGODCN>.Instance.GCEFELMEABG = AIEEOHNGEGG.JFGMAJNDNND[OILOCBFJNAI];
			Singleton<MGAKAMGODCN>.Instance.AEJLEAOBOGJ((int)Singleton<MGAKAMGODCN>.Instance.GCEFELMEABG, FLMCCPHGMCC);
			FHDOAHMDBEJ.JFPNPECLGFM lCHDHKPOFMB = new FHDOAHMDBEJ.JFPNPECLGFM(OBIFHDEBLBB: true, KNPGPGKIGOM.IHCHOJFOAAJ, DJNFMGONDPM, AIEEOHNGEGG);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBChapterPanel, lCHDHKPOFMB);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void OCLEOMFCKIB()
	{
		bool flag = false;
		if (KNPGPGKIGOM != null)
		{
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num >= KNPGPGKIGOM.EFEEKGFGNAF() && num < KNPGPGKIGOM.COCEFBFAFOA())
			{
				flag = true;
			}
		}
		if (!flag)
		{
			Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
		}
	}

	private void PDCMPJBAACP(GameObject PJIBLJBPEAO)
	{
		Singleton<FDBHFFLALCK>.Instance.NHOGKGNONIA(KDABBICNPDJ, 11002u);
		JMIMJLGFKGJ();
		uint bOMMPOGHGMC = Singleton<MGAKAMGODCN>.Instance.DGIPNOEPILJ(DJNFMGONDPM, PAOHBBIKMBI.MainTask);
		if (!AIEEOHNGEGG.HOADMGEFGNP.TryGetValue(11002u, out var value))
		{
			value = KNPGPGKIGOM.IHCHOJFOAAJ;
		}
		KJENFMDMCBJ.HHJGKOMGPAM lCHDHKPOFMB = new KJENFMDMCBJ.HHJGKOMGPAM(bOMMPOGHGMC, value);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityThemeBAchievementPanel, lCHDHKPOFMB);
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

	private void HMFDPAGOLHP(uint OILOCBFJNAI, Transform PPJGFEAOAKE)
	{
		LAEGFEPAAHE CS_0024_003C_003E8__locals7 = new LAEGFEPAAHE();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		MapField<uint, uint> mapField = AIEEOHNGEGG.HOADMGEFGNP;
		CPOEBABNHPM cPOEBABNHPM = new CPOEBABNHPM(PPJGFEAOAKE);
		CS_0024_003C_003E8__locals7._submoduleId = OILOCBFJNAI;
		uint cILOLBFHGEB = 0u;
		if (mapField.ContainsKey(CS_0024_003C_003E8__locals7._submoduleId))
		{
			cILOLBFHGEB = mapField[CS_0024_003C_003E8__locals7._submoduleId];
		}
		bool flag = OILOCBFJNAI == 2001 || OILOCBFJNAI == 2005;
		cPOEBABNHPM.PKBKGFGNFBL(KDABBICNPDJ, CS_0024_003C_003E8__locals7._submoduleId, cILOLBFHGEB, flag, () =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals7._submoduleId);
		});
		if (flag)
		{
			uint jBNLGMDCFFI = AIEEOHNGEGG.JFGMAJNDNND[OILOCBFJNAI];
			cPOEBABNHPM.PKGCMHDMGHN(Singleton<MGAKAMGODCN>.Instance.DBOHBLJILEI(jBNLGMDCFFI));
			cPOEBABNHPM.BNGPMGBBNEO(jBNLGMDCFFI);
		}
		NKNHGMDPAOP.Add(OILOCBFJNAI, cPOEBABNHPM);
	}

	private void JMIMJLGFKGJ()
	{
		bool jLDANEKNAAH = Singleton<FDBHFFLALCK>.Instance.MLGMKALJEDF(KDABBICNPDJ, 11002u);
		JLHMJGAHINC.KJKHOEOBEPE(jLDANEKNAAH);
		foreach (KeyValuePair<uint, CPOEBABNHPM> item in NKNHGMDPAOP)
		{
			item.Value.JMIMJLGFKGJ();
		}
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	public NKDIOCJLJPG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void MEBGPKLLOPA(GameObject PJIBLJBPEAO)
	{
		if (AIEEOHNGEGG.IHKPHLFBMKJ.TryGetValue(11001u, out var value))
		{
			PMFKKOLKOEO.LEAPIPKKACH dMLAAAJAFLL = new PMFKKOLKOEO.LEAPIPKKACH(value);
			Singleton<OILGONAIODM>.Instance.IMMHCFCPLEN(dMLAAAJAFLL);
		}
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
	}
}
