using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KIBKCPAOLHM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class EGHPFMHBCLN
	{
		public int JFDBEBMJNEE;

		public uint NAJIIMOICOE;

		public uint JGCHJNDCACB;

		public EGHPFMHBCLN(int GBFDGLCHEBG, uint HNGJKJBCFFE, uint CELGGOOGADF)
		{
			JFDBEBMJNEE = GBFDGLCHEBG;
			NAJIIMOICOE = HNGJKJBCFFE;
			JGCHJNDCACB = CELGGOOGADF;
		}
	}

	private int JFDBEBMJNEE;

	private uint NAJIIMOICOE;

	private uint JGCHJNDCACB;

	private IFHGDIKDEGJ LFEJAICLDNI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private Text PEDNAMCAMIM;

	private Text DPGJKBKDGMK;

	private Text EKMCPCLFKKH;

	private Text FNMCHPKOCIB;

	private Text LDIMAGLOLCN;

	private Text GMKMFJMJLDD;

	private Text BENCIODCELI;

	private Button GDAFPBPJKPG;

	private Button JBFMOOFOICK;

	private Button GFKJCDIECBK;

	private ScrollListChild KAJIADBBMCL;

	private RectTransform IFPJDCLBLOE;

	private Text POHABLFDOBL;

	private RectTransform CPGCFLLBDBD;

	private RectTransform PBLGADKJMHH;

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
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		PEDNAMCAMIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumScore");
		DPGJKBKDGMK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumTime");
		EKMCPCLFKKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumEnemy");
		FNMCHPKOCIB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumCollect");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		JBFMOOFOICK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close_1");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList ");
		IFPJDCLBLOE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDecoR");
		POHABLFDOBL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumDistance");
		CPGCFLLBDBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime");
		PBLGADKJMHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDistance");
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

	public KIBKCPAOLHM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(JBFMOOFOICK).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(GFKJCDIECBK).onClick = FACEKGCKGEN;
		if (MMCIMBBDCPD.CEGOMBCLFEM is EGHPFMHBCLN eGHPFMHBCLN)
		{
			JFDBEBMJNEE = eGHPFMHBCLN.JFDBEBMJNEE;
			NAJIIMOICOE = eGHPFMHBCLN.NAJIIMOICOE;
			JGCHJNDCACB = eGHPFMHBCLN.JGCHJNDCACB;
		}
		LFEJAICLDNI = LKPKEOCIFAI.KBLFLAJMEKK.GetDataById(JGCHJNDCACB);
		PLJKGHBCCNC dataById = LKPKEOCIFAI.JJHGCBJDOEL.GetDataById(NAJIIMOICOE);
		ALECGJNLLNK.text = (JFDBEBMJNEE + 1).ToString();
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.GFMKHIGMOAG);
		IFPJDCLBLOE.KJKHOEOBEPE(dataById.PAPJDGEPNMB == 2);
		GBBFEFKBNKJ.NCHCMKFKMBF.AGIGCLBHAHL aGIGCLBHAHL = Singleton<GAIMAAJAEGN>.Instance.GILKPHKEFKK(NAJIIMOICOE);
		if (aGIGCLBHAHL != null)
		{
			PEDNAMCAMIM.text = aGIGCLBHAHL.JPHBINHCMEL.ToString();
			if (dataById.PAPJDGEPNMB == 1)
			{
				CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: true);
				PBLGADKJMHH.KJKHOEOBEPE(JLDANEKNAAH: false);
				TimeSpan timeSpan = TimeSpan.FromSeconds(aGIGCLBHAHL.FHGFCABIMMN);
				string text = ((timeSpan.TotalHours >= 1.0) ? $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}" : $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}");
				DPGJKBKDGMK.text = text;
			}
			else
			{
				CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: false);
				PBLGADKJMHH.KJKHOEOBEPE(JLDANEKNAAH: true);
				string text2 = ((float)aGIGCLBHAHL.LFBGOBBCKDE * (float)LKPKEOCIFAI.EHHLMFOMGHO.CMJEHFIJOPO).ToString("F1");
				POHABLFDOBL.text = HOMJKCMHFCE.OEFJKLGKDEC(530030, text2);
			}
			EKMCPCLFKKH.text = aGIGCLBHAHL.CBIMAIIILPB.ToString();
			FNMCHPKOCIB.text = aGIGCLBHAHL.CHFHKLJOIHI.ToString();
		}
		else
		{
			PEDNAMCAMIM.text = "0";
			DPGJKBKDGMK.text = "00:00";
			POHABLFDOBL.text = "0";
			EKMCPCLFKKH.text = "0";
			FNMCHPKOCIB.text = "0";
		}
		uint bAOLDIBEGHD = aGIGCLBHAHL?.JPHBINHCMEL ?? 0;
		OMNMNIKIIMC dataById2 = LKPKEOCIFAI.CKOPOBJMFNH.GetDataById(dataById.GMBGEJMOFAI);
		for (int i = 0; i < 3; i++)
		{
			if (dataById2.BJHIGAPDGBP.Count - 1 - i >= 0)
			{
				new FEIKLNGDINO(KAJIADBBMCL.GHHMGPGKEBD()).PKBKGFGNFBL(i, dataById2.BJHIGAPDGBP[dataById2.BJHIGAPDGBP.Count - 1 - i], bAOLDIBEGHD);
			}
		}
		BENCIODCELI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.BAKELAAMCOE);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	private void FACEKGCKGEN(GameObject PJIBLJBPEAO)
	{
		FBAILBEDNCD.DLPMIIMLGJB lCHDHKPOFMB = new FBAILBEDNCD.DLPMIIMLGJB(NAJIIMOICOE, LFEJAICLDNI.ENDBPGBOKFL);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMotorcycleSelectionPanel, lCHDHKPOFMB);
	}
}
