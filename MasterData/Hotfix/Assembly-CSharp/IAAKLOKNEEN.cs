using IWanna;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IAAKLOKNEEN : IMHDGKKLJKO
{
	private LuaBindingNew EBPOFLJGDIC;

	private Text HFNPHAELKID;

	private Text LDIMAGLOLCN;

	private Text GMKMFJMJLDD;

	private GFButton EGGKIIMNKMC;

	private GFButton FOMLGNMAFPJ;

	private GFButton NPLHBCPBHEM;

	private Text IOJBJAMMPDH;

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

	private void MNCDGGGKNPH()
	{
		uint startStage = IWannaGameSave.Instance.GameSave.StartStage;
		GJEIOACLKKK dataById = LKPKEOCIFAI.IOGPEGCCEAF.GetDataById(startStage);
		IOJBJAMMPDH.text = dataById.FJPEDDJOIPP.EFBNCCHMFCE;
	}

	private void CAEBIIHMHNN(GameObject BPHHALPPCME)
	{
		OBBAHOMKLNP();
		BCEJMPBBNAB.IMEHFOJFKKB.FLCPDEJBPON();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void LIKGPBPHAHE(GameObject BPHHALPPCME)
	{
		BCEJMPBBNAB.IMEHFOJFKKB.IFEGFFBNLGJ(2u);
		BCEJMPBBNAB.IMEHFOJFKKB.ECDHPKPEJLA(OMLFDMBPECE: false);
		IWannaGameLauncher.Instance.OLFGIFGBBLJ();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MLLNNPOCEDM.GGIKAPJFCNL<IWannaPauseMask>();
		JPACMFJFKLL();
		MNCDGGGKNPH();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		HFNPHAELKID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTitle");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GMKMFJMJLDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text_1");
		EGGKIIMNKMC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Exit");
		FOMLGNMAFPJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Restart");
		NPLHBCPBHEM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Continue");
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public IAAKLOKNEEN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_000e: Expected I4, but got I8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ > 3)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_000e: Stack underflow*/)[/*Error near IL_000e: Stack underflow*/] = 4;
		if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private void JPACMFJFKLL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(EGGKIIMNKMC).onClick = LIKGPBPHAHE;
		MHCKECCEIAH.DCCGIKDBLPO(NPLHBCPBHEM).onClick = CAEBIIHMHNN;
		MHCKECCEIAH.DCCGIKDBLPO(FOMLGNMAFPJ).onClick = FBFDCCKDONP;
	}

	private void FBFDCCKDONP(GameObject BPHHALPPCME)
	{
		OBBAHOMKLNP();
		IWannaGameLauncher.Instance.HBGHGKJEBNF(FBGAJJKBFBK: true);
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
}
