using System.Text;
using GF2.FixedMath;
using UnityEngine;

public class GCINEKMPAGI : INOIMAKMFFK
{
	private StringBuilder KGLMPLILFFD = new StringBuilder();

	public override bool LMKEAPEJLDB(NCNLJOAEJGK JCMPGFFGENB, DebugDzGridTools NGIGGDEBDNM)
	{
		if (NGIGGDEBDNM.gridDebugTestMode != JAMBKKAKDNP.SimpleSmallGridMode && NGIGGDEBDNM.gridDebugTestMode != JAMBKKAKDNP.HighSightModel && NGIGGDEBDNM.gridDebugTestMode != JAMBKKAKDNP.LowSightModel && NGIGGDEBDNM.gridDebugTestMode != JAMBKKAKDNP.DzRoadKillTest && NGIGGDEBDNM.gridDebugTestMode != JAMBKKAKDNP.FullSightModel)
		{
			return NGIGGDEBDNM.gridDebugTestMode == JAMBKKAKDNP.DzLockTest;
		}
		return true;
	}

	public override void MBHDJOMMFJI(DebugTestBigGrid ENPJEGNLBDG, NCNLJOAEJGK JCMPGFFGENB, DebugDzGridTools NGIGGDEBDNM)
	{
		Color blue = Color.blue;
		ENPJEGNLBDG.GPAHFGCPCKK(blue);
		KGLMPLILFFD.Clear();
		KGLMPLILFFD.Append("X = ");
		KGLMPLILFFD.Append(JCMPGFFGENB.HMAFMFPMMAA);
		KGLMPLILFFD.Append("\n");
		KGLMPLILFFD.Append("Y = ");
		KGLMPLILFFD.Append(fix64.EPKDOJLJKKD(JCMPGFFGENB.KLCPEBDGJAM, fix64.MEKONCAOKFG(100)).MOKLNBFLMFP() / 100);
		KGLMPLILFFD.Append("\n");
		KGLMPLILFFD.Append("Z = ");
		KGLMPLILFFD.Append(JCMPGFFGENB.PDJKLHDPGMC);
		KGLMPLILFFD.Append("\n");
		ENPJEGNLBDG.MEGBENKDIPG(KGLMPLILFFD.ToString());
	}
}
