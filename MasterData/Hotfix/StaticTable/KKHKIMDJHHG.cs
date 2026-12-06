public class KKHKIMDJHHG
{
	public readonly bool LOILLEENKPO;

	public readonly int EIDNHMGBMJI;

	public readonly bool ALJLAOGFOMP;

	public KKHKIMDJHHG(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length >= 2;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[0], out EIDNHMGBMJI);
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[1], out var result);
			ALJLAOGFOMP = result != 0;
		}
	}
}
