public class CPBEAEKAMIP
{
	public readonly bool LOILLEENKPO;

	public readonly int PJHCBLHECMP;

	public readonly int OLGNFAMKGKE;

	public readonly int BNEGHJJGKKJ;

	public readonly int PCCDFHMCMEB;

	public readonly int FKEJJPGBBFD;

	public CPBEAEKAMIP(string[] NDICKOOIFJM)
	{
		if (NDICKOOIFJM.Length != 5)
		{
			LOILLEENKPO = false;
			return;
		}
		LOILLEENKPO = true;
		PJHCBLHECMP = int.Parse(NDICKOOIFJM[0]);
		OLGNFAMKGKE = int.Parse(NDICKOOIFJM[1]);
		BNEGHJJGKKJ = int.Parse(NDICKOOIFJM[2]);
		PCCDFHMCMEB = int.Parse(NDICKOOIFJM[3]);
		FKEJJPGBBFD = int.Parse(NDICKOOIFJM[4]);
	}
}
