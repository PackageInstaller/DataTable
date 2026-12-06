using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PEFHCJJHCEI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int CFPDINLKEEA;

	private int BIKOKPIFGGN;

	private int CDEDAPAFMPH = DNHDPALCKBH.CDEDAPAFMPH;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private RectTransform OKDDFIBONLK;

	private void LFPDKBANIBH(GameObject PJIBLJBPEAO)
	{
		_ = 8;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	private void LIKGPBPHAHE(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		Singleton<MessageSystemEx>.Instance.SendMessage(JPPHILIDLOJ.doodleFinishLevel, CFPDINLKEEA, null);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	public PEFHCJJHCEI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		CFPDINLKEEA = (int)BLBAOLKJKLI.CEGOMBCLFEM;
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JJHMDBNFLGB();
		if (CFPDINLKEEA > CDEDAPAFMPH)
		{
			CFPDINLKEEA = CDEDAPAFMPH;
		}
		ALECGJNLLNK.text = $"{CFPDINLKEEA}";
		if (BIKOKPIFGGN != 0 && CFPDINLKEEA > BIKOKPIFGGN)
		{
			OKDDFIBONLK.gameObject.SetActive(value: true);
		}
		else
		{
			OKDDFIBONLK.gameObject.SetActive(value: false);
		}
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = LFPDKBANIBH;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = LFPDKBANIBH;
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = LFPDKBANIBH;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = LIKGPBPHAHE;
	}

	private void JJHMDBNFLGB()
	{
		BIKOKPIFGGN = (int)Singleton<GOLDJKONGCB>.Instance.MGOPBLGIHCE;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
