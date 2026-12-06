using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GIFILCAMAOK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private GOLDJKONGCB.KIMBKCCMALI CBJNHMPKKCN;

	private int CFPDINLKEEA;

	private bool PINDHFHPBEO;

	private int BIKOKPIFGGN;

	private int CDEDAPAFMPH = DNHDPALCKBH.CDEDAPAFMPH;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text MIFDJNKHAEC;

	private Button GDAFPBPJKPG;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private RectTransform NDKDJMEBOGA;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (CFPDINLKEEA > BIKOKPIFGGN)
		{
			NDKDJMEBOGA.gameObject.SetActive(value: true);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private unsafe void LNDPINBLLDM(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Invalid comparison between Unknown and I8
		if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = null;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
	}

	private void MILKEOMDAOE(GameObject PJIBLJBPEAO)
	{
		Singleton<JBNKCOEAHKC>.Instance.PLAAIIEBHJH((int o) =>
		{
			if (o == -1000001)
			{
				Singleton<FBMILMFLJFI>.Instance.BBJCHPLADFN();
			}
			else
			{
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
			}
		});
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BIKOKPIFGGN = (int)Singleton<GOLDJKONGCB>.Instance.MGOPBLGIHCE;
		if (CFPDINLKEEA > CDEDAPAFMPH)
		{
			CFPDINLKEEA = CDEDAPAFMPH;
		}
		ALECGJNLLNK.text = $"{CFPDINLKEEA}";
		if (PINDHFHPBEO)
		{
			MIFDJNKHAEC.text = $"{CFPDINLKEEA}";
			NDKDJMEBOGA.gameObject.SetActive(value: true);
		}
		else
		{
			MIFDJNKHAEC.text = $"{BIKOKPIFGGN}";
		}
		MHCKECCEIAH.DCCGIKDBLPO(EFNGIBDCLCK).onClick = MILKEOMDAOE;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = LNDPINBLLDM;
	}

	public GIFILCAMAOK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		CBJNHMPKKCN = (GOLDJKONGCB.KIMBKCCMALI)BLBAOLKJKLI.CEGOMBCLFEM;
		CFPDINLKEEA = CBJNHMPKKCN.CFPDINLKEEA;
		PINDHFHPBEO = CBJNHMPKKCN.CDOMJFJOLIM;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
