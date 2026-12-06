using System;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HFBLAAFLAGO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private GFButton EGGKIIMNKMC;

	private GFButton FOMLGNMAFPJ;

	private GFButton NPLHBCPBHEM;

	private Text HGOIOEELEAE;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		EGGKIIMNKMC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Exit");
		FOMLGNMAFPJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Restart");
		NPLHBCPBHEM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Continue");
		HGOIOEELEAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextHint");
	}

	public HFBLAAFLAGO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void FBFDCCKDONP(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.BNBHFBPAMNB();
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(EGGKIIMNKMC).onClick = LIKGPBPHAHE;
		ButtonEventTriggerListener.GMBACJEEACH(FOMLGNMAFPJ).onClick = FBFDCCKDONP;
		ButtonEventTriggerListener.GMBACJEEACH(NPLHBCPBHEM).onClick = CAEBIIHMHNN;
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FBEMKFCFKCF == HHNNDCPEMEA.PvE)
		{
			HGOIOEELEAE.text = HOMJKCMHFCE.OEFJKLGKDEC(802528);
		}
		else if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.FBEMKFCFKCF == HHNNDCPEMEA.Spectate)
		{
			HGOIOEELEAE.text = HOMJKCMHFCE.OEFJKLGKDEC(802549);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.CGCIJAFOEMM();
	}

	private unsafe void LIKGPBPHAHE(GameObject PJIBLJBPEAO)
	{
		//IL_0004: Invalid comparison between Unknown and I8
		//IL_0008: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0006: Stack underflow*/ < ((long[])/*Error near IL_0004: Stack underflow*/)[3])
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_000a: Stack underflow*/ != (nint)(*(IntPtr*)3))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ > /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ >= /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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

	private void CAEBIIHMHNN(GameObject PJIBLJBPEAO)
	{
		OBBAHOMKLNP();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ButtGameManager.JOLEDCPEHGK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
