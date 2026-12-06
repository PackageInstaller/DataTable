public class KGKOLHOFNOK
{
	public readonly bool LOILLEENKPO;

	public readonly int GEHDGIPELJC;

	public KGKOLHOFNOK(string[] NDICKOOIFJM)
	{
		LOILLEENKPO = NDICKOOIFJM.Length >= 1;
		if (LOILLEENKPO)
		{
			LOILLEENKPO |= int.TryParse(NDICKOOIFJM[0], out GEHDGIPELJC);
		}
	}
}
