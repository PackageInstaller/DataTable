using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKGBGJEHOAE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IBIJNMJEAOD
	{
		public JKGBGJEHOAE _003C_003E4__this;

		public uint _submoduleId;

		public IBIJNMJEAOD()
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

		internal void INIFJEHAPPG()
		{
			_003C_003E4__this.CFHIPHDPNFF(_submoduleId);
		}
	}

	private uint DJNFMGONDPM;

	private uint KDABBICNPDJ;

	private Dictionary<uint, MLCOHKCLDJH> NKNHGMDPAOP = new Dictionary<uint, MLCOHKCLDJH>();

	private DALANANJKPD ECHMEODICMO;

	private KCGABDGICPG LCKIJLBGJKO;

	private MFNFLIEADHP AIEEOHNGEGG;

	private FIIHKPPPKLA KNPGPGKIGOM;

	private bool FFKFONAMEED;

	private AJKNCHEJGEA PEKEFNBJNHJ;

	private float BILAIJGNGMJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text MDJHMONOKAJ;

	private Text AEAEMNGPIFA;

	private GFButton FFMKONOGMHJ;

	private GFButton AGELHEBFLLD;

	private Button EIAFNLILNIF;

	private Button GAIKPKBLEFH;

	private Button KOIILPHAJKO;

	private Button AALILHBDFKF;

	private Button NJOCFKOBNKO;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private Button NBNJDCJDKLM;

	private Button PKOPCAFDEJA;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HLCPHHNFPDO;

	private ScrollListChild CAGOOGALKNF;

	private RectTransform MBFEMGKHFKC;

	private RectTransform HDNOCBKKKCH;

	private void KPMFLLACLBA()
	{
		foreach (KeyValuePair<uint, MLCOHKCLDJH> item in NKNHGMDPAOP)
		{
			item.Value.JDDFDDIPHHH(KOIOGLNOFPH: true);
		}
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
		case 21001u:
			FANDOJJEJKF.JLAGCKLLMEN(new FANDOJJEJKF.BJNDKNKPHAM(DJNFMGONDPM, KDABBICNPDJ));
			break;
		case 20005u:
			MONGNCIHBLI(OILOCBFJNAI);
			break;
		case 20002u:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMultiDefensePanel);
			break;
		case 2006u:
			FLGIOPFPDMO(OILOCBFJNAI);
			break;
		case 2002u:
			FLGIOPFPDMO(OILOCBFJNAI);
			break;
		case 2005u:
			GJMLKHLCNCB(OILOCBFJNAI, 1);
			break;
		case 2001u:
			GJMLKHLCNCB(OILOCBFJNAI, 1);
			break;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		PEKEFNBJNHJ?.OFCHJEBIIKP();
		Singleton<MessageSystemEx>.Instance.RemoveListener(CFPODFFLANF.RefreshRedPoint, JMIMJLGFKGJ);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		Singleton<MessageSystemEx>.Instance.AddListener(CFPODFFLANF.RefreshRedPoint, JMIMJLGFKGJ);
		MLMKNPCIAIB(1152u, FGIGFEIJEMG);
		MLMKNPCIAIB(EAMAEBBNIGL.SubmoduleOpen, MMCFAKKJKKI);
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(AGELHEBFLLD).onClick = MEBGPKLLOPA;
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
		Singleton<MGAKAMGODCN>.Instance.BBKJLDMDLAG = DJNFMGONDPM;
		ECHMEODICMO = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(DJNFMGONDPM);
		LCKIJLBGJKO = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		AIEEOHNGEGG = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(LCKIJLBGJKO.FNFIJGALEAC);
		MDPHBEDHNFI.text = ECHMEODICMO.LOFOELMBDBM.EFBNCCHMFCE;
		KNPGPGKIGOM = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(LCKIJLBGJKO.JCBIJCJMMHJ);
		PEKEFNBJNHJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			KEBGBDJEGAA();
		}, null, 0);
		HMFDPAGOLHP(21002u, MBFEMGKHFKC);
		HMFDPAGOLHP(21001u, EIAFNLILNIF.transform);
		HMFDPAGOLHP(2002u, AALILHBDFKF.transform);
		HMFDPAGOLHP(2006u, NJOCFKOBNKO.transform);
		HMFDPAGOLHP(2005u, PKOPCAFDEJA.transform);
		HMFDPAGOLHP(2001u, NBNJDCJDKLM.transform);
		HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	[CompilerGenerated]
	private void GLDBONHCHJN(object BPHHALPPCME)
	{
		KEBGBDJEGAA();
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

	public JKGBGJEHOAE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (Time.time - BILAIJGNGMJ < 1f)
		{
			return;
		}
		BILAIJGNGMJ = Time.time;
		foreach (KeyValuePair<uint, MLCOHKCLDJH> item in NKNHGMDPAOP)
		{
			item.Value.Update();
		}
	}

	private void MMCFAKKJKKI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint oILOCBFJNAI = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		AFBMJCNGJFE(oILOCBFJNAI);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void KEBGBDJEGAA()
	{
		if (KNPGPGKIGOM == null)
		{
			return;
		}
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		if (num >= KNPGPGKIGOM.EFEEKGFGNAF() && num < KNPGPGKIGOM.COCEFBFAFOA())
		{
			uint lHGLPOPJFJC = (uint)(KNPGPGKIGOM.COCEFBFAFOA() - num);
			MDJHMONOKAJ.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(273001), DKPKAKAEJLO.FGFEBGGJAKA(lHGLPOPJFJC));
			return;
		}
		MDJHMONOKAJ.text = HOMJKCMHFCE.OEFJKLGKDEC(340002);
		if (!FFKFONAMEED)
		{
			FFKFONAMEED = true;
			Singleton<FDBHFFLALCK>.Instance.ONFBCPBJIOB();
		}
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

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		KPMFLLACLBA();
	}

	private void JMIMJLGFKGJ()
	{
		foreach (KeyValuePair<uint, MLCOHKCLDJH> item in NKNHGMDPAOP)
		{
			item.Value.JMIMJLGFKGJ();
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

	private void JMIMJLGFKGJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JMIMJLGFKGJ();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		MDJHMONOKAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LastTime");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		AGELHEBFLLD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root_1");
		EIAFNLILNIF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Jigsaw");
		GAIKPKBLEFH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Puzzle");
		KOIILPHAJKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Defend");
		AALILHBDFKF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Challenge_Soulmi");
		NJOCFKOBNKO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Challenge_Ur");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		NBNJDCJDKLM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Chapter_Ur");
		PKOPCAFDEJA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Chapter_Soulmi");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HLCPHHNFPDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint_1");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		MBFEMGKHFKC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AnniversaryMainSandbox");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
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

	private void HMFDPAGOLHP(uint OILOCBFJNAI, Transform PPJGFEAOAKE)
	{
		IBIJNMJEAOD CS_0024_003C_003E8__locals7 = new IBIJNMJEAOD();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		MapField<uint, uint> mapField = AIEEOHNGEGG.HOADMGEFGNP;
		MLCOHKCLDJH mLCOHKCLDJH = new MLCOHKCLDJH(PPJGFEAOAKE);
		CS_0024_003C_003E8__locals7._submoduleId = OILOCBFJNAI;
		uint cILOLBFHGEB = 0u;
		if (mapField.ContainsKey(CS_0024_003C_003E8__locals7._submoduleId))
		{
			cILOLBFHGEB = mapField[CS_0024_003C_003E8__locals7._submoduleId];
		}
		bool flag = OILOCBFJNAI == 2001 || OILOCBFJNAI == 2005;
		mLCOHKCLDJH.PKBKGFGNFBL(KDABBICNPDJ, CS_0024_003C_003E8__locals7._submoduleId, cILOLBFHGEB, flag, () =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.CFHIPHDPNFF(CS_0024_003C_003E8__locals7._submoduleId);
		});
		if (flag)
		{
			uint jBNLGMDCFFI = AIEEOHNGEGG.JFGMAJNDNND[OILOCBFJNAI];
			mLCOHKCLDJH.PKGCMHDMGHN(Singleton<MGAKAMGODCN>.Instance.DBOHBLJILEI(jBNLGMDCFFI));
			mLCOHKCLDJH.BNGPMGBBNEO(jBNLGMDCFFI);
		}
		NKNHGMDPAOP.Add(OILOCBFJNAI, mLCOHKCLDJH);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void AFBMJCNGJFE(uint OILOCBFJNAI)
	{
		if (!Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out var _, out var _))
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
		}
	}

	private void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
	}
}
