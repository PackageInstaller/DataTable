using UnityEngine;

internal static class IGDCPGLHMBP
{
	public static Bounds FBEPBOAODPF(this HAMGIGFGFCN[] OCFPBMHKNFO)
	{
		Vector3 min = OCFPBMHKNFO[0].IODJGIHKCEP.min;
		Vector3 max = OCFPBMHKNFO[0].IODJGIHKCEP.max;
		for (int i = 1; i < OCFPBMHKNFO.Length; i++)
		{
			Bounds bounds = OCFPBMHKNFO[i].IODJGIHKCEP;
			if (bounds.min.x < min.x)
			{
				min.x = bounds.min.x;
			}
			if (bounds.max.x > max.x)
			{
				max.x = bounds.max.x;
			}
			if (bounds.min.y < min.y)
			{
				min.y = bounds.min.y;
			}
			if (bounds.max.y > max.y)
			{
				max.y = bounds.max.y;
			}
		}
		return new Bounds
		{
			min = min,
			max = max
		};
	}
}
