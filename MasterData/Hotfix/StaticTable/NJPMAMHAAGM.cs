public class NJPMAMHAAGM
{
	public readonly bool LOILLEENKPO;

	public readonly int IMCLHANGPAJ;

	public readonly bool PHPCCOMOIIE;

	public NJPMAMHAAGM(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length >= 2;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[0], out IMCLHANGPAJ);
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[1], out var result);
			PHPCCOMOIIE = result != 0;
		}
	}
}
