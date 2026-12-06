using IWanna;

public sealed class LJDNFJFNEKB : NALCJPOHHKB
{
	private readonly NALCJPOHHKB[] CAAMAFJCLDL;

	private int JFDBEBMJNEE;

	public override void GGMBBFPLMHH()
	{
		JFDBEBMJNEE = 0;
		for (int i = 0; i < CAAMAFJCLDL.Length; i++)
		{
			CAAMAFJCLDL[i].GGMBBFPLMHH();
		}
	}

	public override MINONGPAGNL DGFCIHCNDKP(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		IOAGMPDHOMG(JDNMKPCKAOB, "Selector");
		for (int i = JFDBEBMJNEE; i < CAAMAFJCLDL.Length; i++)
		{
			switch (CAAMAFJCLDL[i].DGFCIHCNDKP(JDNMKPCKAOB, HLENOEFFOKD))
			{
			case MINONGPAGNL.Success:
				JFDBEBMJNEE = 0;
				return MINONGPAGNL.Success;
			case MINONGPAGNL.Running:
				JFDBEBMJNEE = i;
				return MINONGPAGNL.Running;
			}
		}
		JFDBEBMJNEE = 0;
		return MINONGPAGNL.Failure;
	}

	public LJDNFJFNEKB(NALCJPOHHKB[] CAAMAFJCLDL)
	{
		this.CAAMAFJCLDL = CAAMAFJCLDL;
	}
}
