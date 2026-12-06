using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OLLLIMCLPDL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class HLLFOHAKCKC
	{
		public List<AFPAFNDDPKD> OHNGHIGIEDA;

		public HLLFOHAKCKC(List<AFPAFNDDPKD> JPFCMHEDDEJ)
		{
			OHNGHIGIEDA = JPFCMHEDDEJ;
		}
	}

	private HLLFOHAKCKC JKDLNFGCMHA;

	private int MMABMKNFHBL;

	private List<DFPBHEMOKHE> HIAJIODGGNK = new List<DFPBHEMOKHE>();

	private ABIDHCBEJGJ BCNPNOHMNID;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KILOACCCDGF;

	private Text DCLHIBHKHKB;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild KIPENOHGOCE;

	private Image DPJBKDDKKMJ;

	private Image FBKJPHGGHNN;

	private Image LMOJAIEHJMC;

	private void NKMKAMAAGBN()
	{
		FAALMOIFKAC.PNIJEOPHBEE();
		HIAJIODGGNK.Clear();
		for (int i = 0; i < JKDLNFGCMHA.OHNGHIGIEDA.Count; i++)
		{
			DFPBHEMOKHE dFPBHEMOKHE = new DFPBHEMOKHE(FAALMOIFKAC.DADLGCOOECC());
			dFPBHEMOKHE.PKBKGFGNFBL(JKDLNFGCMHA.OHNGHIGIEDA.get_Item(i), i, JANJCJEIHJC);
			dFPBHEMOKHE.NKKEJDKGIKJ(GFDABLKFBKG: false);
			HIAJIODGGNK.Add(dFPBHEMOKHE);
		}
		HIAJIODGGNK.get_Item(MMABMKNFHBL).NKKEJDKGIKJ(GFDABLKFBKG: true);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public OLLLIMCLPDL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		JKDLNFGCMHA = BLBAOLKJKLI.CEGOMBCLFEM as HLLFOHAKCKC;
		EIJFLKEIEOB = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DLOFEACKEEJ();
		BCNPNOHMNID = new ABIDHCBEJGJ(KIPENOHGOCE.JBJILGPFMHJ(), null);
		BCNPNOHMNID.LDBCHEACDAC(MLLNNPOCEDM.transform);
	}

	private void JANJCJEIHJC(DFPBHEMOKHE OIAPNLFMIFI)
	{
		HIAJIODGGNK.get_Item(MMABMKNFHBL).NKKEJDKGIKJ(GFDABLKFBKG: false);
		Singleton<FOPPEEBGHKL>.Instance.JFHCOEFDHOO(HIAJIODGGNK.get_Item(MMABMKNFHBL).MDOEPDEILIN.IHCHOJFOAAJ);
		Singleton<FOPPEEBGHKL>.Instance.JFHCOEFDHOO(HIAJIODGGNK.get_Item(OIAPNLFMIFI.JGHOMMNALCB).MDOEPDEILIN.IHCHOJFOAAJ);
		MMABMKNFHBL = OIAPNLFMIFI.JGHOMMNALCB;
		OIAPNLFMIFI.NKKEJDKGIKJ(GFDABLKFBKG: true);
		LBCCEJJHPBL();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MMABMKNFHBL = 0;
		NKMKAMAAGBN();
		LBCCEJJHPBL();
	}

	protected override void FALCDMCOLAO()
	{
		foreach (AFPAFNDDPKD oHNGHIGIEDum in JKDLNFGCMHA.OHNGHIGIEDA)
		{
			Singleton<FOPPEEBGHKL>.Instance.JFHCOEFDHOO(oHNGHIGIEDum.IHCHOJFOAAJ);
		}
		base.FALCDMCOLAO();
	}

	private void DLOFEACKEEJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = NNHIIEKMBGE;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FFIHABJCMFF;
	}

	private void LBCCEJJHPBL()
	{
		BCNPNOHMNID.IOAHPGBIFOF();
		AFPAFNDDPKD aFPAFNDDPKD = JKDLNFGCMHA.OHNGHIGIEDA.get_Item(MMABMKNFHBL);
		GDFEHAAFFIP dPLPAIDKJJN = new GDFEHAAFFIP(aFPAFNDDPKD.IHCHOJFOAAJ);
		BCNPNOHMNID.MFBLIECDPCG(dPLPAIDKJJN, MJNHLHOIFMD);
		DCLHIBHKHKB.text = aFPAFNDDPKD.HJGJGJGAOGB.EFBNCCHMFCE;
		if (aFPAFNDDPKD.DDEBGGPJONC > 9 && aFPAFNDDPKD.DDEBGGPJONC <= 99)
		{
			int num = (int)aFPAFNDDPKD.DDEBGGPJONC / 10;
			DPJBKDDKKMJ.sprite = APCFNMEIDEM.FMDKIMCMDMB(FOPPEEBGHKL.OPMDDKKIPGA[num]);
		}
		else
		{
			DPJBKDDKKMJ.sprite = APCFNMEIDEM.FMDKIMCMDMB(FOPPEEBGHKL.OPMDDKKIPGA[0]);
			FBKJPHGGHNN.sprite = APCFNMEIDEM.FMDKIMCMDMB(FOPPEEBGHKL.OPMDDKKIPGA[aFPAFNDDPKD.DDEBGGPJONC]);
		}
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KILOACCCDGF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgDecoLine");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		KIPENOHGOCE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpInfo");
		DPJBKDDKKMJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNum1");
		FBKJPHGGHNN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num2");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
	}

	private void NNHIIEKMBGE(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
