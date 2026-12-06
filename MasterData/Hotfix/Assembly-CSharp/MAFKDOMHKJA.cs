using System;

public sealed class MAFKDOMHKJA
{
	public const double JEPMHGPIOFN = 0.02;

	public const float PMCIHCODCAM = 0.02f;

	private double BHLAJBPNHPJ;

	public double DHIDNCIMCHN => BHLAJBPNHPJ;

	public void GGMBBFPLMHH()
	{
		BHLAJBPNHPJ = 0.0;
	}

	public float KHHAIAPMDAF(float GFEIOENKKOM, double FEADIEOLELJ, double IDHCHFKNJON, float CMHEGCAODJB)
	{
		BHLAJBPNHPJ += FEADIEOLELJ - (double)GFEIOENKKOM;
		if (BHLAJBPNHPJ > IDHCHFKNJON || BHLAJBPNHPJ < 0.0 - IDHCHFKNJON)
		{
			BHLAJBPNHPJ = 0.0;
			return GFEIOENKKOM;
		}
		double num = GFEIOENKKOM * Math.Max(0.02f, CMHEGCAODJB * 2f);
		double num2 = Math.Max(0.0 - num, Math.Min(num, BHLAJBPNHPJ * 0.02));
		BHLAJBPNHPJ -= num2;
		return (float)((double)GFEIOENKKOM + num2);
	}

	public MAFKDOMHKJA()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
