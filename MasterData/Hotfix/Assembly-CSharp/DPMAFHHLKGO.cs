using UnityEngine;

public class DPMAFHHLKGO : PNBIKKEKEJH
{
	public bool AMMLMFGAHOM(int MDLJCPCEJCM, int JNMGEKPDOCF, out MAJHKFJDPAL CPFHMCDGMEK)
	{
		CPFHMCDGMEK = MAJHKFJDPAL.UP;
		if (5 == JNMGEKPDOCF && PPOPJHJABOH(MDLJCPCEJCM))
		{
			CPFHMCDGMEK = MAJHKFJDPAL.UP;
			return true;
		}
		if (5 == MDLJCPCEJCM && PPOPJHJABOH(JNMGEKPDOCF))
		{
			CPFHMCDGMEK = MAJHKFJDPAL.Right;
			return true;
		}
		if (JNMGEKPDOCF == 0 && PPOPJHJABOH(MDLJCPCEJCM))
		{
			CPFHMCDGMEK = MAJHKFJDPAL.Down;
			return true;
		}
		if (MDLJCPCEJCM == 0 && PPOPJHJABOH(JNMGEKPDOCF))
		{
			CPFHMCDGMEK = MAJHKFJDPAL.Left;
			return true;
		}
		return false;
	}

	private bool PPOPJHJABOH(int MDLJCPCEJCM)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Read out of bounds.*/;
	}

	public DPMAFHHLKGO()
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
		Color dEMILDDLMBN = Color.clear;
		if (AMMLMFGAHOM(MDLJCPCEJCM, JNMGEKPDOCF, out var CPFHMCDGMEK))
		{
			dEMILDDLMBN = ((IMMPPABMPGF.JPNLCHJHPKG(CJOKJMGDBHP.NDANKCNOFPL, CPFHMCDGMEK.CKIAEEKOGGE(), ref MLCFBHCIGGH.KFEPNBEHGIC) == KFMCAOIGHEK.Success) ? Color.white : Color.red);
		}
		ENPJEGNLBDG.GPAHFGCPCKK(dEMILDDLMBN);
	}
}
