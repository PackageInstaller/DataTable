using UnityEngine;

public class BHNNJDECHEJ : INOIMAKMFFK
{
	private bool ADKBOECEDIB;

	public override void MBHDJOMMFJI(DebugTestBigGrid ENPJEGNLBDG, NCNLJOAEJGK JCMPGFFGENB, DebugDzGridTools NGIGGDEBDNM)
	{
		ADKBOECEDIB = DMAIBPDOCDD.JOFCDBFLMNO.IAHEIAIKDDF.GMJGLEJPPKH(JCMPGFFGENB.HMAFMFPMMAA, JCMPGFFGENB.PDJKLHDPGMC);
		Color dEMILDDLMBN = (ADKBOECEDIB ? Color.blue : Color.clear);
		if (ADKBOECEDIB)
		{
			uint mNJLMHPEONC = DKJAJHIHMBN.JCCBHEGMGMO(JCMPGFFGENB.HMAFMFPMMAA * IPDOOONLBFL.CHKHMIDPCPO + 2, JCMPGFFGENB.PDJKLHDPGMC * IPDOOONLBFL.CHKHMIDPCPO + 2);
			DMAIBPDOCDD.JOFCDBFLMNO.IAHEIAIKDDF.CIBKMIOIJED(mNJLMHPEONC, out var OAGECLBGIHB);
			bool flag = false;
			if (DMAIBPDOCDD.JOFCDBFLMNO.IAHEIAIKDDF.FGEEOABMPJP(OAGECLBGIHB, out var MOOIAKONNFG))
			{
				flag = MOOIAKONNFG.GMHGIIECKNI();
			}
			ENPJEGNLBDG.MEGBENKDIPG($"GrassID = {OAGECLBGIHB} HasEnemy = {flag}");
		}
		else
		{
			ENPJEGNLBDG.MEGBENKDIPG(string.Empty);
		}
		ENPJEGNLBDG.GPAHFGCPCKK(dEMILDDLMBN);
	}

	public override bool LMKEAPEJLDB(NCNLJOAEJGK JCMPGFFGENB, DebugDzGridTools NGIGGDEBDNM)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public BHNNJDECHEJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public override bool ADCIBMMBNGG()
	{
		return ADKBOECEDIB;
	}
}
