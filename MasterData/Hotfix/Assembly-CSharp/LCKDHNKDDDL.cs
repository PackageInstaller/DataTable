using System;

public sealed class LCKDHNKDDDL : CMDAGFNLALB
{
	public const int JKKKOHAHIKB = 3;

	public const int DALMEMFBPBN = 12;

	private readonly FCNPHAAAHFG CPFMCLAGOKB;

	private readonly int JIOBNKMOABI;

	private readonly double PPKIGPIGBBO;

	private readonly double OHCLPPIHFBE;

	private readonly double ADHKKOGEEOP;

	public int CEGGFIECICE => JIOBNKMOABI;

	public double CDNBHCNCOFM => ADHKKOGEEOP;

	public double CEMFKPEPEMM()
	{
		double num = 0.0;
		for (int i = 0; i < JIOBNKMOABI; i++)
		{
			num += CPFMCLAGOKB.PAAIDBFFOHP();
		}
		return (num - PPKIGPIGBBO) * OHCLPPIHFBE;
	}

	public LCKDHNKDDDL(FCNPHAAAHFG IMJEPJKHLDA, int GCPLHFECJOI)
	{
		if (IMJEPJKHLDA == null)
		{
			throw new ArgumentNullException("source");
		}
		if (GCPLHFECJOI <= 0)
		{
			throw new ArgumentOutOfRangeException("sampleCount", GCPLHFECJOI, "sample count must be positive");
		}
		CPFMCLAGOKB = IMJEPJKHLDA;
		JIOBNKMOABI = GCPLHFECJOI;
		double num = GCPLHFECJOI;
		PPKIGPIGBBO = num / 2.0;
		OHCLPPIHFBE = Math.Sqrt(12.0 / num);
		ADHKKOGEEOP = Math.Sqrt(3.0 * num);
	}

	public double MCHDLFOLIFB(double NMBLAKGLIMJ, double GEHIEFKKGNF)
	{
		return NMBLAKGLIMJ + GEHIEFKKGNF * CEMFKPEPEMM();
	}

	public void GGMBBFPLMHH()
	{
	}
}
