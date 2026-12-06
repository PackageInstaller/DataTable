using System;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LKNAECKHDAL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IHDNAECJHND
	{
		public object CEGOMBCLFEM;

		public string GOLAOIABNFD;

		public string NGKDJOAJPGD;

		public string PPNIOCPKHAJ;

		public Sprite EPBLIDJLAGC;

		public MessageBoxAction PNBKEKBEALL;

		public string GJOAPGIIBCP;

		public Sprite INGEFGIHGLD;

		public MessageBoxAction FLKHFKCODLD;

		public MessageBoxAction APOCDIBOIOH;

		public MessageBox.MNHIMMPCGOE MBGAGEAOCBB;

		public bool ONFDAMPJGNA;

		public uint HADLJHNHFNC;

		public IHDNAECJHND()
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

		public static IHDNAECJHND CPHAJOBJLKL(string FGEANDDHBBM, string FCMKJABEDAA, MessageBoxAction GJLMBIAACPN = null, MessageBoxAction BJCDOJOJFDD = null, MessageBoxAction DCMFMMPBBHK = null, string ANDIBPAPCOP = null, string DJPEMAKFHAK = null, Sprite FAJEJFNLIAM = null, Sprite JOAJDJJFJNL = null, uint BBADBPKMNDA = 0u)
		{
			return new IHDNAECJHND
			{
				CEGOMBCLFEM = null,
				ONFDAMPJGNA = false,
				GOLAOIABNFD = FGEANDDHBBM,
				NGKDJOAJPGD = FCMKJABEDAA,
				PNBKEKBEALL = GJLMBIAACPN,
				PPNIOCPKHAJ = ANDIBPAPCOP,
				EPBLIDJLAGC = FAJEJFNLIAM,
				FLKHFKCODLD = BJCDOJOJFDD,
				GJOAPGIIBCP = DJPEMAKFHAK,
				INGEFGIHGLD = JOAJDJJFJNL,
				APOCDIBOIOH = DCMFMMPBBHK,
				MBGAGEAOCBB = MessageBox.MNHIMMPCGOE.eNone,
				HADLJHNHFNC = BBADBPKMNDA
			};
		}
	}

	private IHDNAECJHND COJGABBJOFF;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator JODIKCJCEIP;

	private Button DFKHKPJCBEP;

	private Button HLBCLDBCECP;

	private Button GDAFPBPJKPG;

	private Button MFOACPGPPMN;

	private Button KOBDCEGGJPP;

	private TextFit EGGFMCMCMOK;

	private Text MDPHBEDHNFI;

	private RectTransform COMMPNEGLEG;

	private RectTransform IHPLCLABJPD;

	private RectTransform BAIKEMNEPEE;

	private Text IFAJHKBKGHB;

	private RectTransform OAJGGADPEJC;

	private RectTransform BLLIGIEHMDP;

	private UIReplaceSkin MGPLLMCMNKN;

	private void CCBKNLOIBKB()
	{
		EGGFMCMCMOK.text = string.Empty;
		IFAJHKBKGHB.text = string.Empty;
		MDPHBEDHNFI.text = string.Empty;
		COJGABBJOFF = null;
	}

	private void IPNFKGMIGKJ(Transform GLBFMEOGCKC)
	{
		ButtonEventTriggerListener.GMBACJEEACH(HLBCLDBCECP).onClick = JOLABLNNLPK;
		ButtonEventTriggerListener.GMBACJEEACH(KOBDCEGGJPP).onClick = HOLNGGADBOO;
		ButtonEventTriggerListener.GMBACJEEACH(MFOACPGPPMN).onClick = HOLNGGADBOO;
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JODIKCJCEIP = EBPOFLJGDIC.GMBACJEEACH<Animator>("animator");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		KOBDCEGGJPP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Ok");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_Content");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		COMMPNEGLEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cancel");
		IHPLCLABJPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Goto");
		BAIKEMNEPEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Ok");
		IFAJHKBKGHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextContent");
		OAJGGADPEJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBg");
		BLLIGIEHMDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextContent");
		MGPLLMCMNKN = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossSupportTipsDialog");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CCBKNLOIBKB();
		KOLLBCBJPCF?.BMEMGGNDHLN();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IPNFKGMIGKJ(MLLNNPOCEDM.transform);
		KOLLBCBJPCF?.FIEKLPCOAKP(KeyCode.Escape, GDAFPBPJKPG);
		HFKAEGCLGKO.HODENJDBHLB(COJGABBJOFF.HADLJHNHFNC, MGPLLMCMNKN);
	}

	private void JOLABLNNLPK(GameObject PJIBLJBPEAO)
	{
		if (!COJGABBJOFF.ONFDAMPJGNA)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		}
		try
		{
			COJGABBJOFF.FLKHFKCODLD?.Invoke(COJGABBJOFF.CEGOMBCLFEM);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EGGFMCMCMOK.text = COJGABBJOFF.NGKDJOAJPGD;
		MDPHBEDHNFI.text = COJGABBJOFF.GOLAOIABNFD;
		if (BNDNAEHHCIL.FBGJMJOALOO(COJGABBJOFF.HADLJHNHFNC) == GKJLPBCKBLK.Prepare)
		{
			IFAJHKBKGHB.text = "* " + HOMJKCMHFCE.OEFJKLGKDEC(570025);
		}
		else
		{
			IFAJHKBKGHB.text = "* " + HOMJKCMHFCE.OEFJKLGKDEC(570038);
		}
		OAJGGADPEJC.KJKHOEOBEPE(JLDANEKNAAH: true);
		BLLIGIEHMDP.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public LKNAECKHDAL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		COJGABBJOFF = (IHDNAECJHND)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	private void HOLNGGADBOO(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		try
		{
			COJGABBJOFF.PNBKEKBEALL?.Invoke(COJGABBJOFF.CEGOMBCLFEM);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (COJGABBJOFF.APOCDIBOIOH != null)
		{
			if (!COJGABBJOFF.ONFDAMPJGNA)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			}
			try
			{
				COJGABBJOFF.APOCDIBOIOH?.Invoke(COJGABBJOFF.CEGOMBCLFEM);
				return;
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
				return;
			}
		}
		JOLABLNNLPK(MLLNNPOCEDM);
	}
}
