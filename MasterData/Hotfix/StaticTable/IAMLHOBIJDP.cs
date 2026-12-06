public class IAMLHOBIJDP
{
	public readonly bool LOILLEENKPO;

	public readonly bool IFBNAPHAPGF;

	public readonly int NFGLAHCNGEA;

	public IAMLHOBIJDP(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length >= 2;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[0], out var result);
			IFBNAPHAPGF = LOILLEENKPO && result != 0;
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[1], out NFGLAHCNGEA);
		}
	}
}
