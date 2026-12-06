public class HJCDBFJANLM
{
	public float[] KKHKDJFCLCB;

	public float[] JJBBFNADPAI;

	public int HFONICNNOMP;

	private int MNDLGODPAFI = 100;

	public float DAMHBCEGGAI;

	public float ODMGACIKCMG;

	public float HPLPGPCDHAN;

	public int GAEAECLKKCF;

	private float AOJAPHMKDOO;

	private int JNELOKCPKNK;

	public bool MKBACBHADCP => MNDLGODPAFI < HFONICNNOMP;

	public void IKPLFMIINBP()
	{
		for (int i = HFONICNNOMP; i < 100; i++)
		{
			KKHKDJFCLCB[i] = 0f;
		}
	}

	public float EADEJGFFEEP(int JFDBEBMJNEE, float MICLJJNHJEA)
	{
		if (JFDBEBMJNEE > JNELOKCPKNK && MICLJJNHJEA > 0f)
		{
			JNELOKCPKNK = JFDBEBMJNEE;
		}
		float num = KKHKDJFCLCB[JFDBEBMJNEE];
		if (num == MICLJJNHJEA)
		{
			return 0f;
		}
		KKHKDJFCLCB[JFDBEBMJNEE] = MICLJJNHJEA;
		if (JFDBEBMJNEE < MNDLGODPAFI)
		{
			MNDLGODPAFI = JFDBEBMJNEE;
		}
		float num2 = MICLJJNHJEA - num;
		DAMHBCEGGAI += num2;
		return num2;
	}

	public float LFKGIDIMODJ(int JFDBEBMJNEE)
	{
		return ODMGACIKCMG + JJBBFNADPAI[JFDBEBMJNEE];
	}

	public void HGIGBNPEKFG(int CCFNJIAIHMB)
	{
		if (CCFNJIAIHMB < JNELOKCPKNK)
		{
			JNELOKCPKNK = CCFNJIAIHMB;
		}
		if (HFONICNNOMP != CCFNJIAIHMB)
		{
			HFONICNNOMP = CCFNJIAIHMB;
			MOJEFHGCJNH();
		}
	}

	public int KONKLPMNBNF(float HIBJHKBGELE)
	{
		if (HFONICNNOMP == 0)
		{
			return -1;
		}
		int num = 0;
		int num2 = HFONICNNOMP - 1;
		if (AOJAPHMKDOO == 0f)
		{
			if (JNELOKCPKNK < 0)
			{
				JNELOKCPKNK = 0;
			}
			num2 = JNELOKCPKNK;
		}
		while (num <= num2)
		{
			int num3 = (num + num2) / 2;
			float num4 = JJBBFNADPAI[num3];
			float num5 = num4 + KKHKDJFCLCB[num3];
			if (num4 <= HIBJHKBGELE && num5 >= HIBJHKBGELE)
			{
				return num3;
			}
			if (HIBJHKBGELE > num5)
			{
				num = num3 + 1;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		return -1;
	}

	public void LEININEHDNG()
	{
		if (MNDLGODPAFI < HFONICNNOMP)
		{
			for (int i = ((MNDLGODPAFI < 1) ? 1 : MNDLGODPAFI); i < HFONICNNOMP; i++)
			{
				JJBBFNADPAI[i] = JJBBFNADPAI[i - 1] + KKHKDJFCLCB[i - 1];
			}
			MNDLGODPAFI = HFONICNNOMP;
		}
	}

	public void MOJEFHGCJNH()
	{
		DAMHBCEGGAI = 0f;
		for (int i = 0; i < HFONICNNOMP; i++)
		{
			DAMHBCEGGAI += KKHKDJFCLCB[i];
		}
	}

	private void LPGHBBNLIFA()
	{
		KKHKDJFCLCB = new float[100];
		if (AOJAPHMKDOO != 0f)
		{
			for (int i = 0; i < KKHKDJFCLCB.Length; i++)
			{
				KKHKDJFCLCB[i] = AOJAPHMKDOO;
			}
		}
		JJBBFNADPAI = new float[100];
		JJBBFNADPAI[0] = 0f;
		HFONICNNOMP = 100;
		DAMHBCEGGAI = AOJAPHMKDOO * (float)KKHKDJFCLCB.Length;
		if (AOJAPHMKDOO != 0f)
		{
			MNDLGODPAFI = 0;
		}
		else
		{
			MNDLGODPAFI = 100;
		}
	}

	public HJCDBFJANLM(int JFDBEBMJNEE, float HHAMOAGBMLN)
	{
		GAEAECLKKCF = JFDBEBMJNEE;
		AOJAPHMKDOO = HHAMOAGBMLN;
		LPGHBBNLIFA();
	}
}
