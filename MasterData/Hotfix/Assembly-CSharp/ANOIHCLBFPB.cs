using System;

public sealed class ANOIHCLBFPB : MLDEKKGCFHG
{
	private sealed class BPIMEPBBNKN : MKJJGBIFPPL
	{
		private readonly Random NIGPOHOPBAP = new Random();

		public int HNEGHFKKBBJ(int OHGNCLJIIIE)
		{
			return NIGPOHOPBAP.Next(OHGNCLJIIIE);
		}
	}

	public const int IGNHJDNHOAG = 0;

	public const int PBCLJMMNJAK = -1;

	public const int ILBMPFAFJKC = -2;

	private readonly double MMPJGDKAOED;

	private readonly double POIPCPJJILJ;

	private static double EJAJGPHFCAM(MKJJGBIFPPL JEOBKKJDPFE)
	{
		return (double)(JEOBKKJDPFE.HNEGHFKKBBJ(1000000) + 1) / 1000001.0;
	}

	public long OOPCDMFNNIE(ENDHLKKDEPG JDNMKPCKAOB)
	{
		MKJJGBIFPPL mKJJGBIFPPL = JDNMKPCKAOB?.HPDKHEDKEFP;
		if (mKJJGBIFPPL == null)
		{
			mKJJGBIFPPL = new BPIMEPBBNKN();
		}
		double d = EJAJGPHFCAM(mKJJGBIFPPL);
		double num = EJAJGPHFCAM(mKJJGBIFPPL);
		double num2 = Math.Sqrt(-2.0 * Math.Log(d)) * Math.Cos(Math.PI * 2.0 * num);
		return (long)Math.Round(MMPJGDKAOED + POIPCPJJILJ * num2);
	}

	internal ANOIHCLBFPB(double NMBLAKGLIMJ, double LHFKKDIPDMC)
	{
		MMPJGDKAOED = NMBLAKGLIMJ;
		POIPCPJJILJ = LHFKKDIPDMC;
	}
}
