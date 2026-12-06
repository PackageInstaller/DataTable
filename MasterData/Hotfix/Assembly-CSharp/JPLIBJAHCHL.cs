using System;

public class JPLIBJAHCHL : EJPIMCCPBIG
{
	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		MMGAKHLNOCD mMGAKHLNOCD = OHLLHOPBMBI.HHCCPINIOMA;
		if (mMGAKHLNOCD == null)
		{
			return false;
		}
		FALEJFKFJAB fALEJFKFJAB = NBIGHOPNEMG.HJDOGMMOIGF;
		if (fALEJFKFJAB == null)
		{
			return false;
		}
		for (int i = 0; i < mMGAKHLNOCD.HHCCPINIOMA.Count; i++)
		{
			MJDMIPNMJDN mJDMIPNMJDN = mMGAKHLNOCD.HHCCPINIOMA[i];
			NJEDNGHNLKB nJEDNGHNLKB = mJDMIPNMJDN?.BBIPLPPPFFN;
			if (nJEDNGHNLKB != null && nJEDNGHNLKB.LPPNHNIELOA != 0 && nJEDNGHNLKB.MEGFONCMLPG != 0L && fALEJFKFJAB.BGHMKINCFNF.TryGetValue(mJDMIPNMJDN.OMPKIALFHKL, out var value) && value?.GOIGHHDIENL != null)
			{
				value.GOIGHHDIENL.AFKHHJDJPMI(new NJEDNGHNLKB[1] { nJEDNGHNLKB });
				if (value.GOIGHHDIENL.ACPHGFIIECM(nJEDNGHNLKB.MEGFONCMLPG))
				{
					DMAIBPDOCDD.NCNAIGCOEIB?.GEIBIJHPCFB(mJDMIPNMJDN.OMPKIALFHKL);
					fALEJFKFJAB.DIALLPLKAPJ.KPOBJBNKLJP(mJDMIPNMJDN.OMPKIALFHKL);
				}
			}
		}
		return true;
	}

	public JPLIBJAHCHL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}
}
