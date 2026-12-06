using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IGJNCKPALDA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private PAJHHBEOKAA LLJIBEABLKO;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private AniTime HJEPIIKAEOO;

	private ScrollListChild BIJEGFPKCGO;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
	}

	private void EAIELJDFLDI()
	{
		OMBLGEKENFA.HNHNMLLJGOI(FNPEFJKOMKG);
		EOEFCKDNDBN.KJKHOEOBEPE(JLDANEKNAAH: false);
		CPABNECANMF(KeyCode.Mouse1, OMBLGEKENFA);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
		EAIELJDFLDI();
		BLNADMDHGNK();
	}

	private void BLNADMDHGNK()
	{
		LLJIBEABLKO = new PAJHHBEOKAA(BIJEGFPKCGO.GHHMGPGKEBD().transform);
		LLJIBEABLKO.HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse4"));
		LLJIBEABLKO.HIFJHEGMBHF(HOMJKCMHFCE.OEFJKLGKDEC(801501));
	}

	protected override float GOHGCLHMAKJ()
	{
		return 0.01f;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.LCCIPGHADBE();
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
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

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HDOBCHJAKAO>();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.ANOJEGEBGOD();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		HJEPIIKAEOO = EBPOFLJGDIC.GMBACJEEACH<AniTime>("mBtn_AniTime");
		BIJEGFPKCGO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_PC");
	}

	public IGJNCKPALDA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_0007: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0009: Stack underflow*/ <= ((long[])/*Error near IL_0007: Stack underflow*/)[32])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000e: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ < /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001c: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ > /*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001e: Read out of bounds.*/;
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
