using System.Collections.Generic;
using UnityEngine;

internal static class PKPHCALKBIC
{
	public static bool AFFJPPPMDLD(GroundAlignedGridCircleData LJCDACMECBD)
	{
		if (KHJMECKLPGG(LJCDACMECBD.center.x) && KHJMECKLPGG(LJCDACMECBD.center.y) && KHJMECKLPGG(LJCDACMECBD.radius) && LJCDACMECBD.radius > 0f && (!LJCDACMECBD.hasProjectionHeight || KHJMECKLPGG(LJCDACMECBD.projectionWorldY)))
		{
			if (LJCDACMECBD.hasExpectedHeight)
			{
				if (KHJMECKLPGG(LJCDACMECBD.expectedWorldY))
				{
					return Mathf.Abs(LJCDACMECBD.expectedWorldY) < 2000000f;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool KGJKNCHDIIJ(Dictionary<int, GroundAlignedGridCircleData> MDANKFBCFDK, Dictionary<int, GroundAlignedGridCircleData> KOKKONFAHHP)
	{
		if (MDANKFBCFDK.Count != KOKKONFAHHP.Count)
		{
			return false;
		}
		foreach (KeyValuePair<int, GroundAlignedGridCircleData> item in MDANKFBCFDK)
		{
			if (!KOKKONFAHHP.TryGetValue(item.Key, out var value) || !value.Equals(item.Value))
			{
				return false;
			}
		}
		return true;
	}

	public static void CFNAOEAFCEB(Dictionary<int, GroundAlignedGridCircleData> IMJEPJKHLDA, Dictionary<int, GroundAlignedGridCircleData> DCPJCKFKKAP)
	{
		DCPJCKFKKAP.Clear();
		foreach (KeyValuePair<int, GroundAlignedGridCircleData> IMJEPJKHLDum in IMJEPJKHLDA)
		{
			DCPJCKFKKAP.Add(IMJEPJKHLDum.Key, IMJEPJKHLDum.Value);
		}
	}

	public static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	public static int FDNOCGBGPAO(GroundAlignedGridCircleData MDANKFBCFDK, GroundAlignedGridCircleData KOKKONFAHHP)
	{
		return MDANKFBCFDK.circleId.CompareTo(KOKKONFAHHP.circleId);
	}
}
