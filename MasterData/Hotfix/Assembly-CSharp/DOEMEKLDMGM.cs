using UnityEngine;

public static class DOEMEKLDMGM
{
	public const float INEIBBFJGHL = 1.1547005f;

	public const float KNGJAJHGBPI = 0.8861061f;

	public const float HJGBBOFAMLI = 1.0231872f;

	public const float NLAJMOOPIII = 1.7722121f;

	public const float JNEDALINAAF = 1.5347807f;

	public const float MGEOEJMEPEC = 2.078461f;

	public const float MPDJFCLGJKN = 2.3999999f;

	public const float IOCJANBCLMF = 4.156922f;

	public const float BBOIPPLFALN = 3.6f;

	public static EBEAAADCCFJ BIIGHINOCEH(this Vector2Int JIEIFLHDGFN, NKCKAHBMBGF PLCFFDLGPCK = NKCKAHBMBGF.LineTop)
	{
		return AJJMEDJBODO.BIIGHINOCEH(JIEIFLHDGFN, PLCFFDLGPCK);
	}

	public static Vector2Int JPJHDBNFPBC(this Vector3Int MCLCONACLJH)
	{
		int x = (MCLCONACLJH.x - MCLCONACLJH.y) / 2;
		int z = MCLCONACLJH.z;
		return new Vector2Int(x, z);
	}

	private static Vector2Int GBJBGBBALLI(float HFPNIAIPPMH, float JEOBKKJDPFE)
	{
		float num = 0f - HFPNIAIPPMH - JEOBKKJDPFE;
		int num2 = Mathf.RoundToInt(HFPNIAIPPMH);
		int num3 = Mathf.RoundToInt(JEOBKKJDPFE);
		int num4 = Mathf.RoundToInt(num);
		float num5 = Mathf.Abs((float)num2 - HFPNIAIPPMH);
		float num6 = Mathf.Abs((float)num3 - JEOBKKJDPFE);
		float num7 = Mathf.Abs((float)num4 - num);
		if (num5 > num6 && num5 > num7)
		{
			num2 = -num3 - num4;
		}
		else if (num6 > num7)
		{
			num3 = -num2 - num4;
		}
		return new Vector2Int(num2, num3);
	}

	public static EBEAAADCCFJ PBILMBPCHNE(Vector3 OPADFCOKLIM)
	{
		float num = Mathf.Sqrt(3f) / 3f * OPADFCOKLIM.x - 1f / 3f * OPADFCOKLIM.z;
		Vector2Int vector2Int = GBJBGBBALLI(JEOBKKJDPFE: 2f / 3f * OPADFCOKLIM.z / 1.0231872f, HFPNIAIPPMH: num / 1.0231872f);
		return new EBEAAADCCFJ(vector2Int.x, vector2Int.y);
	}

	public static Vector3 LHKFIHDMBBF(Vector3Int BOKNJCOCEBO, NKCKAHBMBGF PLCFFDLGPCK = NKCKAHBMBGF.LineTop)
	{
		if (PLCFFDLGPCK == NKCKAHBMBGF.LineTop)
		{
			int num = BOKNJCOCEBO.z;
			if (BOKNJCOCEBO.z < 0 && Mathf.Abs(BOKNJCOCEBO.z) % 2 != 0)
			{
				num = BOKNJCOCEBO.z + 2;
			}
			float z = (float)BOKNJCOCEBO.x * 1.7722121f + (float)num * 0.8861061f;
			return new Vector3((float)BOKNJCOCEBO.z * 1.5347807f, 0f, z);
		}
		int num2 = BOKNJCOCEBO.z;
		if (BOKNJCOCEBO.z < 0 && Mathf.Abs(BOKNJCOCEBO.z) % 2 != 0)
		{
			num2 = BOKNJCOCEBO.z + 2;
		}
		float x = (float)BOKNJCOCEBO.x * 1.7722121f + (float)num2 * 0.8861061f;
		float z2 = (float)BOKNJCOCEBO.z * 1.5347807f;
		return new Vector3(x, 0f, z2);
	}

	public static Vector3 IPFPGHHEDLJ(Vector3 BOKNJCOCEBO)
	{
		float z = BOKNJCOCEBO.x * 4.156922f + BOKNJCOCEBO.z * 2.078461f;
		return new Vector3(BOKNJCOCEBO.z * 3.6f, 0f, z);
	}

	public static Vector3 GFICAGBALEC(int PLMGEHDBGHL, int DICDPMKDPDN)
	{
		float x = (float)PLMGEHDBGHL * 1.5347807f;
		float z = (float)DICDPMKDPDN * 1.7722121f + ((PLMGEHDBGHL % 2 == 0) ? 0f : 0.8861061f);
		return new Vector3(x, 0f, z);
	}
}
