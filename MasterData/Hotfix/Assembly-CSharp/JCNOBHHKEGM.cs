using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using XLua.LuaUiBind;

public class JCNOBHHKEGM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int GCOEDBNCBCN;

	private float JDMEIACGLIP = 2f;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PlantManager.FANOILGPCLJ();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KNLOEPNJDIK.SetInteger("Switch", GCOEDBNCBCN);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(JDMEIACGLIP, (object BPHHALPPCME) =>
		{
			if (GCOEDBNCBCN == 0 || GCOEDBNCBCN == 1)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyFlowerPlantingLoadingPanel);
			}
			if (GCOEDBNCBCN == 2)
			{
				Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UILobbyFlowerPlantingPanel);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingManagePanel);
			}
			else if (GCOEDBNCBCN == 3)
			{
				Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UILobbyFlowerPlantingManagePanel);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingPanel);
			}
		});
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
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

	public JCNOBHHKEGM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		GCOEDBNCBCN = (int)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void NJFABPPGJEJ(object BPHHALPPCME)
	{
		if (GCOEDBNCBCN == 0 || GCOEDBNCBCN == 1)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyFlowerPlantingLoadingPanel);
		}
		if (GCOEDBNCBCN == 2)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UILobbyFlowerPlantingPanel);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingManagePanel);
		}
		else if (GCOEDBNCBCN == 3)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UILobbyFlowerPlantingManagePanel);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyFlowerPlantingPanel);
		}
	}
}
