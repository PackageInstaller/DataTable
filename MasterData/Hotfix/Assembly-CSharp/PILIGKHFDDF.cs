using UnityEngine;

public class PILIGKHFDDF : PNBIKKEKEJH
{
	public PILIGKHFDDF()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void MBHDJOMMFJI(DebugTestSmallGrid ENPJEGNLBDG, int MDLJCPCEJCM, int JNMGEKPDOCF, BLLPPACJLHH CJOKJMGDBHP)
	{
		int lLALKJEIODD = DKJAJHIHMBN.PCAOPGKIOBF(ENPJEGNLBDG.gridX, ENPJEGNLBDG.gridY);
		bool flag = DKJAJHIHMBN.NLLNMJDHJGH(ENPJEGNLBDG.gridX, ENPJEGNLBDG.gridY, lLALKJEIODD);
		Color dEMILDDLMBN = Color.red;
		if (!flag)
		{
			dEMILDDLMBN = Color.clear;
			if (CJOKJMGDBHP.OHOBGIGFMNL.DzGridLineTools.IFJABGMAMOB(ENPJEGNLBDG.gridX, ENPJEGNLBDG.gridY))
			{
				dEMILDDLMBN = Color.green;
			}
		}
		dEMILDDLMBN.a = 0.5f;
		ENPJEGNLBDG.GPAHFGCPCKK(dEMILDDLMBN);
	}
}
