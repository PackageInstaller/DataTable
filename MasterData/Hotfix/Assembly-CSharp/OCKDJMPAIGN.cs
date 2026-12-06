using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCKDJMPAIGN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private CMBJCPNIJGM IEHJGDFOIFB;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator OJKFPJOMLLA;

	private Button GDAFPBPJKPG;

	private Text MDPHBEDHNFI;

	private ScrollListChild PPOCIDJDMMH;

	private Text EFKINGJMPBL;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OJKFPJOMLLA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnima_Root");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		PPOCIDJDMMH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Content");
		EFKINGJMPBL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DescText");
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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MPCNKJNKGOL();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FEDEEEMEKGJ;
	}

	public OCKDJMPAIGN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as CMBJCPNIJGM;
	}

	private void MPCNKJNKGOL()
	{
		KNJIPKOPCLH dataById = LKPKEOCIFAI.KFMKALECNJI.GetDataById(IEHJGDFOIFB.EGMMPPMFOHG);
		if (dataById.NLCEOGLCJCH == 1)
		{
			OJKFPJOMLLA.SetInteger("Switch", 1);
		}
		else
		{
			OJKFPJOMLLA.SetInteger("Switch", 0);
		}
		MDPHBEDHNFI.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		foreach (KeyValuePair<uint, uint> item in dataById.NLDIEBOKMDP)
		{
			new MJHJCPICCOD(PPOCIDJDMMH.GHHMGPGKEBD()).OEFDOBHINHI(item.Key, (int)item.Value, 0L);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void FEDEEEMEKGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyEventCompletedDialog);
		if (IEHJGDFOIFB != null && IEHJGDFOIFB.HCPHHBEOLJF != null)
		{
			IEHJGDFOIFB.HCPHHBEOLJF();
		}
	}
}
