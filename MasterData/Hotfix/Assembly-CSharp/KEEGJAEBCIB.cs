using UnityEngine;

public class KEEGJAEBCIB : PNBIKKEKEJH
{
	public bool AMMLMFGAHOM(int MDLJCPCEJCM, int JNMGEKPDOCF, out PHIKKEPADGA IKEGEMHHBDA)
	{
		IKEGEMHHBDA = PHIKKEPADGA.eNum;
		if (5 == JNMGEKPDOCF)
		{
			IKEGEMHHBDA = PHIKKEPADGA.eUp;
			return true;
		}
		if (5 == MDLJCPCEJCM)
		{
			IKEGEMHHBDA = PHIKKEPADGA.eRight;
			return true;
		}
		if (JNMGEKPDOCF == 0)
		{
			IKEGEMHHBDA = PHIKKEPADGA.eDown;
			return true;
		}
		if (MDLJCPCEJCM == 0)
		{
			IKEGEMHHBDA = PHIKKEPADGA.eLeft;
			return true;
		}
		return false;
	}

	public KEEGJAEBCIB()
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
		if (DKJAJHIHMBN.NPNANFOCKBI(CJOKJMGDBHP.NDANKCNOFPL.HMAFMFPMMAA, CJOKJMGDBHP.NDANKCNOFPL.PDJKLHDPGMC, out var DLJDFEKGJJH))
		{
			bool flag = CJOKJMGDBHP.KKENLJEOCND((uint)ENPJEGNLBDG.gridX, (uint)ENPJEGNLBDG.gridY);
			Color clear = Color.clear;
			PHIKKEPADGA IKEGEMHHBDA;
			LKLOCECGHBK PDDNCBMGJHJ;
			if (flag)
			{
				clear = Color.green;
				clear.a = 0.5f;
			}
			else if (AMMLMFGAHOM(MDLJCPCEJCM, JNMGEKPDOCF, out IKEGEMHHBDA) && DLJDFEKGJJH.CMNOKDEMJBL(IKEGEMHHBDA, out PDDNCBMGJHJ))
			{
				clear = ((!PDDNCBMGJHJ.MIKILPPDFAO) ? Color.white : Color.blue);
				clear.a = 0.2f;
			}
			else
			{
				clear = Color.red;
				clear.a = 0.2f;
			}
			ENPJEGNLBDG.GPAHFGCPCKK(clear);
		}
	}
}
