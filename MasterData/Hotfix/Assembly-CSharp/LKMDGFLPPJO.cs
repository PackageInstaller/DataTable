using UnityEngine;

internal static class LKMDGFLPPJO
{
	public const int IPPGNPMFHLJ = int.MinValue;

	public static Vector2 PCLBFGODHND(GroundAlignedGridCircleData LJCDACMECBD, OKINAGCOKEO PJAICFJAHNK)
	{
		return PJAICFJAHNK.ECKIIOJOJLF(new Vector3(LJCDACMECBD.center.x, PJAICFJAHNK.KEEEHFNDALF.y, LJCDACMECBD.center.y));
	}

	public static bool IKFMELHJMKH(GroundAlignedGridCircleData LJCDACMECBD, OKINAGCOKEO PJAICFJAHNK, float AONBOMAEOHM, float GBOCHNIMIFF, float IPECNGCHNGO, float KNANNLAAHBJ, float LIAJHOKAFPH)
	{
		Vector2 vector = PCLBFGODHND(LJCDACMECBD, PJAICFJAHNK);
		float num = vector.x - Mathf.Clamp(vector.x, AONBOMAEOHM, IPECNGCHNGO);
		float num2 = vector.y - Mathf.Clamp(vector.y, GBOCHNIMIFF, KNANNLAAHBJ);
		float num3 = (LJCDACMECBD.radius + LIAJHOKAFPH) / PJAICFJAHNK.GNPBLFGJKDM;
		return (double)num * (double)num + (double)num2 * (double)num2 <= (double)num3 * (double)num3;
	}

	public static int LHMLLPNMHED(int IMBDBDFDNLH, int GMNLBOLANCJ)
	{
		int num = IMBDBDFDNLH / GMNLBOLANCJ;
		if (IMBDBDFDNLH % GMNLBOLANCJ < 0)
		{
			num--;
		}
		return num;
	}

	public static bool IBMBAPFDFGC(GroundAlignedGridCircleData LJCDACMECBD, MPLNILCIGMA JJHIEGJDPCP, OKINAGCOKEO PJAICFJAHNK, int PCLNDLHAMKN, float LIAJHOKAFPH)
	{
		float num = (float)(JJHIEGJDPCP.MDLJCPCEJCM * PCLNDLHAMKN) - 0.5f;
		float num2 = (float)(JJHIEGJDPCP.JNMGEKPDOCF * PCLNDLHAMKN) - 0.5f;
		return IKFMELHJMKH(LJCDACMECBD, PJAICFJAHNK, num, num2, num + (float)PCLNDLHAMKN, num2 + (float)PCLNDLHAMKN, LIAJHOKAFPH);
	}

	public static int AJJBODJNKHA(GroundAlignedGridCircleData LJCDACMECBD)
	{
		if (!LJCDACMECBD.hasExpectedHeight)
		{
			return int.MinValue;
		}
		return Mathf.RoundToInt(LJCDACMECBD.expectedWorldY * 1000f);
	}

	public static JOECGLAHBAP KKIJPLIMBBF(Vector2Int HOPLAPIOBNL, MPLNILCIGMA IINMCICINED, int IGGPKDNEDOE, int EJMAHAIOLCH, int OBFLKMKJNAJ)
	{
		return new JOECGLAHBAP(HOPLAPIOBNL.x * IGGPKDNEDOE + EJMAHAIOLCH, HOPLAPIOBNL.y * IGGPKDNEDOE + OBFLKMKJNAJ, IGGPKDNEDOE, IINMCICINED.FLPBGHJNCKL, IINMCICINED.NIHLECCPOBD);
	}
}
