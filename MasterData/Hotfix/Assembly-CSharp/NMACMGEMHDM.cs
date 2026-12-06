using Live2D.Cubism.Core;

public static class NMACMGEMHDM
{
	public static void IFBDOENIFKO(this CubismParameter[] OCFPBMHKNFO, BCECNHDJHND GDOKHMHOCKH, float IMBDBDFDNLH)
	{
		switch (GDOKHMHOCKH)
		{
		case BCECNHDJHND.Additive:
		{
			for (int j = 0; j < OCFPBMHKNFO.Length; j++)
			{
				OCFPBMHKNFO[j].PDDPJIANEBN(IMBDBDFDNLH);
			}
			break;
		}
		case BCECNHDJHND.Multiply:
		{
			for (int k = 0; k < OCFPBMHKNFO.Length; k++)
			{
				OCFPBMHKNFO[k].JEPNGMJACDD(IMBDBDFDNLH);
			}
			break;
		}
		default:
		{
			for (int i = 0; i < OCFPBMHKNFO.Length; i++)
			{
				OCFPBMHKNFO[i].Value = IMBDBDFDNLH;
			}
			break;
		}
		}
	}

	public static void IFBDOENIFKO(this CubismParameter OCFPBMHKNFO, BCECNHDJHND GDOKHMHOCKH, float IMBDBDFDNLH)
	{
		switch (GDOKHMHOCKH)
		{
		case BCECNHDJHND.Additive:
			OCFPBMHKNFO.PDDPJIANEBN(IMBDBDFDNLH);
			break;
		case BCECNHDJHND.Multiply:
			OCFPBMHKNFO.JEPNGMJACDD(IMBDBDFDNLH);
			break;
		default:
			OCFPBMHKNFO.Value = IMBDBDFDNLH;
			break;
		}
	}

	public static void PDDPJIANEBN(this CubismParameter OHONBAIHFMB, float IMBDBDFDNLH, float HKBKMKOIBMD = 1f)
	{
		OHONBAIHFMB.Value += IMBDBDFDNLH * HKBKMKOIBMD;
	}

	public static void JEPNGMJACDD(this CubismParameter OHONBAIHFMB, float IMBDBDFDNLH, float HKBKMKOIBMD = 1f)
	{
		OHONBAIHFMB.Value *= 1f + (IMBDBDFDNLH - 1f) * HKBKMKOIBMD;
	}
}
