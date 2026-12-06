public class AEGCJPFMHGD
{
	public readonly int[] PMMLNLDHHBI;

	public int LFBGOBBCKDE;

	public int JKBFKELPDJK(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < LFBGOBBCKDE)
		{
			return PMMLNLDHHBI[JFDBEBMJNEE];
		}
		return -1;
	}

	public AEGCJPFMHGD(int JKGKBGCPPDN)
	{
		LFBGOBBCKDE = JKGKBGCPPDN;
		PMMLNLDHHBI = new int[LFBGOBBCKDE];
		IFFMGMPLJON();
	}

	private void IFFMGMPLJON()
	{
		for (int i = 0; i < LFBGOBBCKDE; i++)
		{
			PMMLNLDHHBI[i] = 1;
		}
	}

	public void MJDIKJOJADO(int JFDBEBMJNEE, int DCNCKLOKFJM)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < LFBGOBBCKDE)
		{
			PMMLNLDHHBI[JFDBEBMJNEE] = DCNCKLOKFJM;
		}
	}
}
