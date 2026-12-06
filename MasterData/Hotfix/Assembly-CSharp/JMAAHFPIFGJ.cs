using System.Globalization;
using UnityEngine;

internal static class JMAAHFPIFGJ
{
	public static bool JDLHMPHBDDD(string IMBDBDFDNLH, out Vector3 PLDNADKNAIA)
	{
		return EFBFFLJACGP(IMBDBDFDNLH, 3, 100f, out PLDNADKNAIA);
	}

	public static bool EFBFFLJACGP(string IMBDBDFDNLH, int INKEGFIDPFO, float NLEPJEHDPIN, out Vector3 PLDNADKNAIA)
	{
		PLDNADKNAIA = default;
		if (string.IsNullOrWhiteSpace(IMBDBDFDNLH) || (INKEGFIDPFO != 2 && INKEGFIDPFO != 3) || NLEPJEHDPIN <= 0f || float.IsNaN(NLEPJEHDPIN) || float.IsInfinity(NLEPJEHDPIN))
		{
			return false;
		}
		string[] array = IMBDBDFDNLH.Split(',');
		if (array.Length != INKEGFIDPFO)
		{
			return false;
		}
		float[] array2 = new float[INKEGFIDPFO];
		for (int i = 0; i < INKEGFIDPFO; i++)
		{
			if (!float.TryParse(array[i], NumberStyles.Float, CultureInfo.InvariantCulture, out array2[i]) || float.IsNaN(array2[i]) || float.IsInfinity(array2[i]))
			{
				return false;
			}
		}
		PLDNADKNAIA = ((INKEGFIDPFO == 2) ? (new Vector3(array2[0], 0f, array2[1]) / NLEPJEHDPIN) : (new Vector3(array2[0], array2[1], array2[2]) / NLEPJEHDPIN));
		return true;
	}

	public static bool FAADLNPLJGA(uint MBIFJJHEJMF, uint GFBACICECDP, out uint FJLPDJOIEAI)
	{
		FJLPDJOIEAI = 0u;
		if (MBIFJJHEJMF < 10000000 || MBIFJJHEJMF > 99999999 || GFBACICECDP > 9)
		{
			return false;
		}
		FJLPDJOIEAI = MBIFJJHEJMF / 10000 * 100000 + GFBACICECDP * 10000 + MBIFJJHEJMF % 10000;
		return true;
	}
}
