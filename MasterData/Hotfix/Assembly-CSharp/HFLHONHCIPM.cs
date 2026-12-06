using System.Runtime.CompilerServices;
using UnityEngine;

public struct HFLHONHCIPM
{
	private static int NFLIPLMLDOE;

	public Vector2 ADFJIOPPCGK;

	public float OJCMHBFMPAM;

	private static int HCJPPENCLFB
	{
		get
		{
			if (NFLIPLMLDOE > 1024)
			{
				NFLIPLMLDOE = 0;
			}
			return ++NFLIPLMLDOE;
		}
	}

	[SpecialName]
	public static Vector4 MEKONCAOKFG(HFLHONHCIPM IMBDBDFDNLH)
	{
		return new Vector4
		{
			x = IMBDBDFDNLH.ADFJIOPPCGK.x,
			y = IMBDBDFDNLH.ADFJIOPPCGK.y,
			z = IMBDBDFDNLH.OJCMHBFMPAM,
			w = HCJPPENCLFB
		};
	}
}
