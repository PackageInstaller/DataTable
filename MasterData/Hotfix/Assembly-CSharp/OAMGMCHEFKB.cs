using UnityEngine;

public class OAMGMCHEFKB : INOIMAKMFFK
{
	public OAMGMCHEFKB()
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

	public override bool LMKEAPEJLDB(NCNLJOAEJGK JCMPGFFGENB, DebugDzGridTools NGIGGDEBDNM)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void MBHDJOMMFJI(DebugTestBigGrid ENPJEGNLBDG, NCNLJOAEJGK JCMPGFFGENB, DebugDzGridTools NGIGGDEBDNM)
	{
		int num = JCMPGFFGENB.PPPFEEDEDIK();
		Color color = JFNMFOGHCHG(num);
		ENPJEGNLBDG.GPAHFGCPCKK(color, (color == Color.clear) ? 0f : 0.1f);
		ENPJEGNLBDG.MEGBENKDIPG($"Area = {num}");
	}

	private Color JFNMFOGHCHG(int GFJBCENFBBI)
	{
		if (GFJBCENFBBI > 0)
		{
			switch (GFJBCENFBBI % 7)
			{
			case 0:
				return Color.yellow;
			case 1:
				return Color.blue;
			case 2:
				return Color.cyan;
			case 3:
				return Color.cyan;
			case 4:
				return Color.green;
			case 5:
				return Color.red;
			case 6:
				return Color.white;
			}
		}
		return Color.clear;
	}
}
