public class KIIEODOOEEJ
{
	public readonly bool LOILLEENKPO;

	public readonly int IMCLHANGPAJ;

	public readonly bool ALJLAOGFOMP;

	public KIIEODOOEEJ(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length >= 1;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[0], out IMCLHANGPAJ);
			if (NDICKOOIFJM.Length > 1)
			{
				LOILLEENKPO |= int.TryParse(NDICKOOIFJM[1], out var result);
				ALJLAOGFOMP = result == 1;
			}
			else
			{
				ALJLAOGFOMP = true;
			}
		}
	}
}
