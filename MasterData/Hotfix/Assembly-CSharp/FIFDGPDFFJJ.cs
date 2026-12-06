using System;

public class FIFDGPDFFJJ : EJPIMCCPBIG
{
	private static void PALFAKFBIAK(uint NJBOJPDAENL)
	{
		FALEJFKFJAB fALEJFKFJAB = NBIGHOPNEMG.HJDOGMMOIGF;
		if (fALEJFKFJAB != null && NJBOJPDAENL != 0 && NJBOJPDAENL != fALEJFKFJAB.NJPHIOHJBJJ)
		{
			if (!fALEJFKFJAB.BGHMKINCFNF.ContainsKey(NJBOJPDAENL))
			{
				ICGIBJMKKJL.JDBICMFCDPD("[PlayerBasic] server leader {0} not in local humanoids, keep local leader {1}", NJBOJPDAENL, fALEJFKFJAB.NJPHIOHJBJJ);
				return;
			}
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Player);
			DMAIBPDOCDD.NCNAIGCOEIB?.FOILFIGDNKA(NJBOJPDAENL, GDMDAIKJEMA: true);
		}
	}

	public FIFDGPDFFJJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	protected override bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		IEFBGMEDGMD iEFBGMEDGMD = OHLLHOPBMBI.HNHIIALKKMJ;
		if (iEFBGMEDGMD == null || iEFBGMEDGMD.NEPGIDBICHN == null)
		{
			return false;
		}
		PALFAKFBIAK(iEFBGMEDGMD.NEPGIDBICHN.GMGEDDECHJL);
		return true;
	}

	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		return OMBAEBPLJPG.BPLPGODEKHO.PlayerBasic;
	}
}
