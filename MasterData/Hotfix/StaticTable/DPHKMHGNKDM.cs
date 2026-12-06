using System;
using System.Collections.Generic;
using GF2.Data;

public class DPHKMHGNKDM
{
	private static Dictionary<uint, OPPGECBNNPP> BFKLMKFILAL = new Dictionary<uint, OPPGECBNNPP>();

	public static readonly Dictionary<int, (DevelopProperty, DevelopProperty)> HNKPKNPPOAB = new Dictionary<int, (DevelopProperty, DevelopProperty)>
	{
		{
			0,
			(DevelopProperty.None, DevelopProperty.None)
		},
		{
			1,
			(DevelopProperty.MasteryFire, DevelopProperty.SuppressionFire)
		},
		{
			2,
			(DevelopProperty.MasteryElectric, DevelopProperty.SuppressionElectric)
		},
		{
			3,
			(DevelopProperty.MasteryIce, DevelopProperty.SuppressionIce)
		},
		{
			4,
			(DevelopProperty.MasteryPoison, DevelopProperty.SuppressionPoison)
		},
		{
			5,
			(DevelopProperty.MasteryWater, DevelopProperty.SuppressionWater)
		}
	};

	public const int CFFFKJNICML = 31;

	public static int PGNFLCKFCMC;

	public static int OFDNGHHBFKG;

	public static bool CMBKHECFGJB(uint FEEFMPNHIOM, out OPPGECBNNPP DHDCAJCCIJN)
	{
		return BFKLMKFILAL.TryGetValue(FEEFMPNHIOM, out DHDCAJCCIJN);
	}

	public static void GGLIFACBDIF(MDMJDHJHNHF OMONABMAMOL)
	{
		if (!BFKLMKFILAL.ContainsKey(OMONABMAMOL.IHCHOJFOAAJ))
		{
			BFKLMKFILAL.Add(OMONABMAMOL.IHCHOJFOAAJ, new OPPGECBNNPP(OMONABMAMOL.IHCHOJFOAAJ, (DevelopProperty)OMONABMAMOL.DGHEHAMJDCI, (DevelopProperty)OMONABMAMOL.IAEHCLGJLCC));
		}
		OFDNGHHBFKG = (int)Math.Max(OFDNGHHBFKG, OMONABMAMOL.BJHIGAPDGBP);
		PGNFLCKFCMC |= 1 << (int)OMONABMAMOL.IHCHOJFOAAJ;
	}
}
