using CommonFrameWork;
using MiniGames.TpsShoot;

public class KCDGACIAOHC : IMHOCDOPHBO
{
	private int FKBMLHACCDD;

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.FDKIFBOMNDA();
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UITpsShootMainPanel);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UITpsShootMainPanel);
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.MHEEICBDOEE();
	}

	public override void EAFKOLJEMLL()
	{
		base.EAFKOLJEMLL();
		FAACJNEEKPB.EJEGKPANDLI(10f);
	}

	public KCDGACIAOHC()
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

	public override int CNPBKPOBKKB()
	{
		switch (FKBMLHACCDD)
		{
		case 0:
			if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<JADFKFJJPEG>(LODPNJFOIBN.UITpsShootMainPanel) != null)
			{
				FKBMLHACCDD++;
				return 50;
			}
			return 30;
		case 1:
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.FAGHHFMMNLH();
			FKBMLHACCDD++;
			return 80;
		default:
			FKBMLHACCDD = 0;
			return base.CNPBKPOBKKB();
		}
	}
}
