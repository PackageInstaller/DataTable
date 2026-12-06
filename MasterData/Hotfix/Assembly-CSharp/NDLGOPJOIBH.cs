using IWanna;

public sealed class NDLGOPJOIBH : NALCJPOHHKB
{
	private readonly NALCJPOHHKB[] CAAMAFJCLDL;

	private int JFDBEBMJNEE;

	public override MINONGPAGNL DGFCIHCNDKP(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		IOAGMPDHOMG(JDNMKPCKAOB, "Seq");
		for (int i = JFDBEBMJNEE; i < CAAMAFJCLDL.Length; i++)
		{
			switch (CAAMAFJCLDL[i].DGFCIHCNDKP(JDNMKPCKAOB, HLENOEFFOKD))
			{
			case MINONGPAGNL.Running:
				JFDBEBMJNEE = i;
				return MINONGPAGNL.Running;
			default:
				JFDBEBMJNEE = 0;
				return MINONGPAGNL.Failure;
			case MINONGPAGNL.Success:
				break;
			}
		}
		JFDBEBMJNEE = 0;
		return MINONGPAGNL.Success;
	}

	public override void GGMBBFPLMHH()
	{
		JFDBEBMJNEE = 0;
		for (int i = 0; i < CAAMAFJCLDL.Length; i++)
		{
			CAAMAFJCLDL[i].GGMBBFPLMHH();
		}
	}

	public NDLGOPJOIBH(NALCJPOHHKB[] CAAMAFJCLDL)
	{
		this.CAAMAFJCLDL = CAAMAFJCLDL;
	}
}
