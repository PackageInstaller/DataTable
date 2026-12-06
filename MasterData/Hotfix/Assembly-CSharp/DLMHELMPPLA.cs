using Live2D.Cubism.Rendering;
using UnityEngine;

public static class DLMHELMPPLA
{
	public static Bounds GEHGLFIPDKM(this CubismRenderer[] OCFPBMHKNFO)
	{
		Vector3 min = OCFPBMHKNFO[0].BGPKOKAPLMK.bounds.min;
		Vector3 max = OCFPBMHKNFO[0].BGPKOKAPLMK.bounds.max;
		for (int i = 1; i < OCFPBMHKNFO.Length; i++)
		{
			Bounds bounds = OCFPBMHKNFO[i].BGPKOKAPLMK.bounds;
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
