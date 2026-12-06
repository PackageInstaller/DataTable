public sealed class MEDKJMNBMGL
{
	private readonly long LEOGLGOMOIP;

	private readonly long HPDEBFCLCNG;

	private long BNNLAHDDJGI;

	private bool KMEFIEFNAKM;

	public static MEDKJMNBMGL JAODCGHMKFG(long MDNDCKKOLBP, long FFBGDDEKOBN)
	{
		return GIJMGBHAPKB((FFBGDDEKOBN > 0) ? (MDNDCKKOLBP * FFBGDDEKOBN / 1000) : 0, FFBGDDEKOBN);
	}

	private MEDKJMNBMGL(long DNIIJFKAMAJ, long FFBGDDEKOBN)
	{
		LEOGLGOMOIP = DNIIJFKAMAJ;
		HPDEBFCLCNG = FFBGDDEKOBN;
	}

	public static MEDKJMNBMGL GIJMGBHAPKB(long DNIIJFKAMAJ, long FFBGDDEKOBN)
	{
		return new MEDKJMNBMGL(DNIIJFKAMAJ, FFBGDDEKOBN);
	}

	public bool BMLHCBLKDAK(long KIIPCKPNNAP)
	{
		if (HPDEBFCLCNG <= 0)
		{
			return false;
		}
		if (!KMEFIEFNAKM || KIIPCKPNNAP - BNNLAHDDJGI >= LEOGLGOMOIP)
		{
			BNNLAHDDJGI = KIIPCKPNNAP;
			KMEFIEFNAKM = true;
			return true;
		}
		return false;
	}
}
