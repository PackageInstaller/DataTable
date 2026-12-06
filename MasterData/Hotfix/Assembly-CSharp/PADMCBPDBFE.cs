using CommonFrameWork;
using IWanna;

public class PADMCBPDBFE : IMHOCDOPHBO
{
	private int FKBMLHACCDD;

	private IWannaGameLauncher IPCCPFKFIJF;

	private FFGBAIDEPBA FLJOJFDFAGJ => DMLAAAJAFLL as FFGBAIDEPBA;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public PADMCBPDBFE()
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

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		BCEJMPBBNAB.IMEHFOJFKKB.FLCPDEJBPON();
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		FNOAEGPOJKD.ECOMNJFBICL = false;
		IPCCPFKFIJF = new IWannaGameLauncher();
		IPCCPFKFIJF.KBECHKOOGKI(FLJOJFDFAGJ.PAPNJOHELJJ);
		FKBMLHACCDD = 0;
	}

	public override int CNPBKPOBKKB()
	{
		switch (FKBMLHACCDD)
		{
		case 0:
		{
			PIFEFKIGMGN pIFEFKIGMGN = new PIFEFKIGMGN();
			pIFEFKIGMGN.PAPNJOHELJJ = FLJOJFDFAGJ.PAPNJOHELJJ;
			IPCCPFKFIJF.HFAMEIABOFL(AJHAJPBFAOM.IMEHFOJFKKB.DOEAHBKNDEB<LPPHHODMGEH>(pIFEFKIGMGN));
			FKBMLHACCDD++;
			return 50;
		}
		case 1:
		{
			int num = 80;
			if ((double)IPCCPFKFIJF.Stage.Progress >= 99.9999)
			{
				FKBMLHACCDD++;
				return num;
			}
			return (int)(50f + (float)(num - 50) * (1f * (float)IPCCPFKFIJF.Stage.Progress / 100f));
		}
		case 2:
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPlatformMainPanel);
			FKBMLHACCDD++;
			return 90;
		default:
			return base.CNPBKPOBKKB();
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		if (GameWorld.Instance != null)
		{
			GameWorld.Instance.FKBEHNIDJED();
		}
		PDOCNHDPILG.GCOIBHGFMOC();
		DebugCenter.Instance.MLOELOEPCIB(1f);
	}
}
