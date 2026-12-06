using System;

public sealed class ANBAGEJMPND : MLDEKKGCFHG
{
	private sealed class NDIJFLMMJIF : MKJJGBIFPPL
	{
		private readonly Random NIGPOHOPBAP = new Random();

		public int HNEGHFKKBBJ(int OHGNCLJIIIE)
		{
			return NIGPOHOPBAP.Next(OHGNCLJIIIE);
		}
	}

	public const int IGNHJDNHOAG = 0;

	public const int PBCLJMMNJAK = -1;

	public const int CKMBHPEBDPP = -2;

	private readonly long LANHGGFEBEL;

	private readonly long BLONBAKKMBE;

	public long OOPCDMFNNIE(ENDHLKKDEPG JDNMKPCKAOB)
	{
		MKJJGBIFPPL mKJJGBIFPPL = JDNMKPCKAOB?.HPDKHEDKEFP ?? new NDIJFLMMJIF();
		if (BLONBAKKMBE == LANHGGFEBEL)
		{
			return LANHGGFEBEL;
		}
		long num = BLONBAKKMBE - LANHGGFEBEL + 1;
		long num2 = mKJJGBIFPPL.HNEGHFKKBBJ((int)Math.Min(num, 2147483647L));
		if (num > int.MaxValue)
		{
			long num3 = num;
			num2 = 0L;
			long num4 = 1L;
			while (num3 > 0)
			{
				int num5 = (int)Math.Min(num3, 2147483647L);
				num2 = (num2 * num5 + mKJJGBIFPPL.HNEGHFKKBBJ(num5)) % num;
				num3 -= num5;
				num4 *= num5;
			}
		}
		return LANHGGFEBEL + num2;
	}

	internal ANBAGEJMPND(long AHODKMPDNEP, long HIDMHKCBMGC)
	{
		LANHGGFEBEL = AHODKMPDNEP;
		BLONBAKKMBE = HIDMHKCBMGC;
	}
}
