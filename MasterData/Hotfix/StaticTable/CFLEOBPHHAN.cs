public class CFLEOBPHHAN
{
	public readonly bool LOILLEENKPO;

	public readonly uint KHBECAFHOCG;

	public readonly bool BEFFLFELOMJ;

	public CFLEOBPHHAN(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length == 2;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= uint.TryParse(NDICKOOIFJM[0], out KHBECAFHOCG);
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[1], out var result);
			if (LOILLEENKPO)
			{
				BEFFLFELOMJ = result == 0;
			}
		}
	}
}
