public static class NFLFABMOIHN
{
	public const uint DEBAINIKFAE = 0u;

	public const uint FKEOEKIOIKN = 1u;

	public const uint BHAOIMFCILD = 2u;

	private const uint BMLGBGJAHLD = 2u;

	public static uint DGAPPPDCFAD(bool EBMDIAMJLHG)
	{
		if (!EBMDIAMJLHG)
		{
			return 1u;
		}
		return 2u;
	}

	public static uint CGGGOHOJPGL(uint GIHANCHNOKE, uint BHKDNMIMMFI)
	{
		if (BHKDNMIMMFI == 0 || BHKDNMIMMFI > 2)
		{
			return 0u;
		}
		if (GIHANCHNOKE == 0)
		{
			return 0u;
		}
		uint num = LGACMOHDNEK(GIHANCHNOKE, BHKDNMIMMFI);
		if (num == 0)
		{
			num = 1u;
		}
		return num;
	}

	private static uint LGACMOHDNEK(uint GIHANCHNOKE, uint BHKDNMIMMFI)
	{
		int num = (int)GIHANCHNOKE * -1640531535 + (int)(BHKDNMIMMFI * 40503);
		int num2 = (num ^ (num >>> 13)) * -2048144777;
		return (uint)(num2 ^ (num2 >>> 16));
	}
}
