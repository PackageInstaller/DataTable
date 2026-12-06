using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ALIAIBMNBDD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class ICMFGLKOGEJ
	{
		public string NGKDJOAJPGD;

		public Action JOLABLNNLPK;

		public Action HOLNGGADBOO;

		public ICMFGLKOGEJ()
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

	private ICMFGLKOGEJ IJFKOGJDBAA;

	private LuaBindingNew EBPOFLJGDIC;

	private Text EGGFMCMCMOK;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private Button GDAFPBPJKPG;

	private Button OMFMGBIJFIM;

	[CompilerGenerated]
	private void KAOJGBLBCAG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		IJFKOGJDBAA?.JOLABLNNLPK?.Invoke();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		OMFMGBIJFIM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnClose");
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public ALIAIBMNBDD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		if (BLBAOLKJKLI.CEGOMBCLFEM is ICMFGLKOGEJ iJFKOGJDBAA)
		{
			IJFKOGJDBAA = iJFKOGJDBAA;
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void IJAEPBBINJO(GameObject PJIBLJBPEAO)
	{
		IJFKOGJDBAA?.HOLNGGADBOO?.Invoke();
	}

	[CompilerGenerated]
	private void GHEBKPJKGKP(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		IJFKOGJDBAA?.JOLABLNNLPK?.Invoke();
	}

	[CompilerGenerated]
	private void NJFABPPGJEJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		IJFKOGJDBAA?.JOLABLNNLPK?.Invoke();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		EGGFMCMCMOK.text = IJFKOGJDBAA.NGKDJOAJPGD;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			IJFKOGJDBAA?.JOLABLNNLPK?.Invoke();
		};
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			IJFKOGJDBAA?.HOLNGGADBOO?.Invoke();
		};
		MHCKECCEIAH.DCCGIKDBLPO(OMFMGBIJFIM).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			IJFKOGJDBAA?.JOLABLNNLPK?.Invoke();
		};
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			IJFKOGJDBAA?.JOLABLNNLPK?.Invoke();
		};
	}
}
