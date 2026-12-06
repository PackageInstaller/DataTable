using System;

public sealed class FJIONIABBGK : GLADPLIGBDG
{
	private readonly GALDBLLJGCD OLDJANCEJMM;

	private readonly int FDGGGJPOFNB;

	private readonly int AEFMCDJFHII;

	private readonly LIAFBIKIECM FEANDGJECFK;

	public override CNEANJAGBHH PGLFKGMIOIB
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override void NNHHLNDPHAK()
	{
		DNCPDCJEAIG?.MFIOGNJJLCB?.MODICEEOPPK(FDGGGJPOFNB, NGHMHHLCKCF);
	}

	public FJIONIABBGK(GALDBLLJGCD HMMJBEPLKEG, int DDGNMKAKPDI, LIAFBIKIECM ENPNIEMFOMP, int JDDJFLGAFHK, Action JJKNCOLEFOO)
		: base(JJKNCOLEFOO)
	{
		OLDJANCEJMM = HMMJBEPLKEG;
		FDGGGJPOFNB = DDGNMKAKPDI;
		AEFMCDJFHII = JDDJFLGAFHK;
		FEANDGJECFK = ENPNIEMFOMP;
	}

	protected override void FLDFEHBAFLL()
	{
		DNCPDCJEAIG.MFIOGNJJLCB?.BKLNOBHICGJ(FDGGGJPOFNB, NGHMHHLCKCF);
	}

	private bool KFFFOLPGEBE(int IMBDBDFDNLH, int IEELGIJIDAL)
	{
		return FEANDGJECFK switch
		{
			LIAFBIKIECM.Less => IMBDBDFDNLH < IEELGIJIDAL, 
			LIAFBIKIECM.LessEqual => IMBDBDFDNLH <= IEELGIJIDAL, 
			LIAFBIKIECM.Equal => IMBDBDFDNLH == IEELGIJIDAL, 
			LIAFBIKIECM.Greater => IMBDBDFDNLH > IEELGIJIDAL, 
			LIAFBIKIECM.GreaterEqual => IMBDBDFDNLH >= IEELGIJIDAL, 
			LIAFBIKIECM.NotEqual => IMBDBDFDNLH != IEELGIJIDAL, 
			_ => false, 
		};
	}

	private void NGHMHHLCKCF(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		if (OLDJANCEJMM == GALDBLLJGCD.PermillageValue)
		{
			int num = DNCPDCJEAIG.OOCOIBFDPPE((KPNIDJECOML)FDGGGJPOFNB);
			if (num <= 0)
			{
				return;
			}
			int iMBDBDFDNLH = JOCLPKEJGPM * 1000 / num;
			if (!KFFFOLPGEBE(iMBDBDFDNLH, AEFMCDJFHII))
			{
				return;
			}
		}
		else if (!KFFFOLPGEBE(JOCLPKEJGPM, AEFMCDJFHII))
		{
			return;
		}
		GCCONEJODBG();
	}
}
