public class POIJJFOPKKB
{
	public readonly bool LOILLEENKPO;

	public readonly int OPEILMDEOON;

	public readonly bool PHPCCOMOIIE;

	public POIJJFOPKKB(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length >= 2;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[0], out OPEILMDEOON);
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[1], out var result);
			PHPCCOMOIIE = result != 0;
		}
	}
}
