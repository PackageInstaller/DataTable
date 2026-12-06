public class HBJKNMOPDOL
{
	public delegate void IAICACENNIK();

	private float DEPDHNIBCJB;

	private int PLNEGBFBLMM;

	private IAICACENNIK JLFNPHFFEBK;

	public HBJKNMOPDOL(IAICACENNIK JFNJDBFPEGO, int NOHBKMBLELC)
	{
		JLFNPHFFEBK = JFNJDBFPEGO;
		PLNEGBFBLMM = NOHBKMBLELC;
	}

	public void Update(float IMKBEMCEHCE, float NHOIBGGKNPO)
	{
		DEPDHNIBCJB += IMKBEMCEHCE;
		int num = 0;
		while (DEPDHNIBCJB > 0f)
		{
			JLFNPHFFEBK();
			DEPDHNIBCJB -= NHOIBGGKNPO;
			num++;
			if (num > PLNEGBFBLMM)
			{
				DEPDHNIBCJB = 0f;
				break;
			}
		}
	}
}
