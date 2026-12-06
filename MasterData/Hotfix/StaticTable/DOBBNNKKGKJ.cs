public class DOBBNNKKGKJ
{
	public readonly bool LOILLEENKPO;

	public readonly int NCEIOMJLFIB;

	public readonly int KFFFOLPGEBE;

	public DOBBNNKKGKJ(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length >= 2;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[0], out NCEIOMJLFIB);
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[1], out KFFFOLPGEBE);
		}
	}
}
