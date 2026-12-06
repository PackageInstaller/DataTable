using IWanna;

public sealed class GMMPKLKAHOM : NALCJPOHHKB
{
	private readonly NALCJPOHHKB[] CAAMAFJCLDL;

	public override MINONGPAGNL DGFCIHCNDKP(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		IOAGMPDHOMG(JDNMKPCKAOB, "RunAll");
		bool flag = false;
		for (int i = 0; i < CAAMAFJCLDL.Length; i++)
		{
			if (CAAMAFJCLDL[i].DGFCIHCNDKP(JDNMKPCKAOB, HLENOEFFOKD) == MINONGPAGNL.Running)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return MINONGPAGNL.Success;
		}
		return MINONGPAGNL.Running;
	}

	public override void GGMBBFPLMHH()
	{
		for (int i = 0; i < CAAMAFJCLDL.Length; i++)
		{
			CAAMAFJCLDL[i].GGMBBFPLMHH();
		}
	}

	public GMMPKLKAHOM(NALCJPOHHKB[] CAAMAFJCLDL)
	{
		this.CAAMAFJCLDL = CAAMAFJCLDL;
	}
}
