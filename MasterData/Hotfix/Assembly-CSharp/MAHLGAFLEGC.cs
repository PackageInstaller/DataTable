using System;
using CommonFrameWork;
using MiniGames.Bicycle;

public class MAHLGAFLEGC : IMHOCDOPHBO
{
	private int FKBMLHACCDD;

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyMNGameBicycleMainPanel);
	}

	public MAHLGAFLEGC()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < -108)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void EAFKOLJEMLL()
	{
		//IL_001b: Invalid comparison between Unknown and I
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0015: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloca 149 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0009: Stack underflow*/ <= 8)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0017: Stack underflow*/ < 907099399)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0017: Not a type handle*/;
		}
		if ((nint)/*Error near IL_001d: Stack underflow*/ != (nint)((IntPtr[])/*Error near IL_001b: Stack underflow*/)[/*Error near IL_001b: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (8 != unchecked((nint)null))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0021: Invalid metadata token*/;
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyMNGameBicycleMainPanel);
		MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.MHEEICBDOEE();
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.FDKIFBOMNDA();
	}

	public override int CNPBKPOBKKB()
	{
		switch (FKBMLHACCDD)
		{
		case 0:
			if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<MONILFKMADE>(LODPNJFOIBN.UILobbyMNGameBicycleMainPanel) != null)
			{
				FKBMLHACCDD++;
				return 50;
			}
			return 30;
		case 1:
			MonoSingleton<BicycleGameManager>.IMEHFOJFKKB.FAGHHFMMNLH();
			FKBMLHACCDD++;
			return 80;
		default:
			FKBMLHACCDD = 0;
			return base.CNPBKPOBKKB();
		}
	}
}
