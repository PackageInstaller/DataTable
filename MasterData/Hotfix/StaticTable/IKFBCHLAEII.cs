public class IKFBCHLAEII
{
	public readonly bool LOILLEENKPO;

	public readonly int BJHIGAPDGBP;

	public readonly int KFFFOLPGEBE;

	public readonly int IILPPJKCLIO;

	public IKFBCHLAEII(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length >= 3;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[0], out BJHIGAPDGBP);
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[1], out KFFFOLPGEBE);
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[2], out IILPPJKCLIO);
		}
	}
}
