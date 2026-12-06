public class OPFFGCMJPDK
{
	public readonly bool LOILLEENKPO;

	public readonly int GEDMFIBPBGM;

	public readonly bool BINHLPEBELL;

	public OPFFGCMJPDK(string[] FNPFIIBOHMK)
	{
		LOILLEENKPO = FNPFIIBOHMK.Length == 2;
		if (LOILLEENKPO)
		{
			GEDMFIBPBGM = int.Parse(FNPFIIBOHMK[0]);
			BINHLPEBELL = int.Parse(FNPFIIBOHMK[1]) == 1;
		}
	}
}
