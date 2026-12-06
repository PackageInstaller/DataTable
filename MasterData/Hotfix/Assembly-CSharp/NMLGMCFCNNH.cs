using IWanna;

public sealed class NMLGMCFCNNH : NALCJPOHHKB
{
	private readonly NMBBELBIHEO FJPEDDJOIPP;

	private readonly NALCJPOHHKB[] GEOFPMHHKNK;

	private readonly NALCJPOHHKB[] BLILEFENFBF;

	private int JFDBEBMJNEE;

	private int DJDFEPCKGBA;

	public override void GGMBBFPLMHH()
	{
		JFDBEBMJNEE = 0;
		DJDFEPCKGBA = 0;
		for (int i = 0; i < GEOFPMHHKNK.Length; i++)
		{
			GEOFPMHHKNK[i].GGMBBFPLMHH();
		}
		for (int j = 0; j < BLILEFENFBF.Length; j++)
		{
			BLILEFENFBF[j].GGMBBFPLMHH();
		}
	}

	public NMLGMCFCNNH(NMBBELBIHEO FJPEDDJOIPP, NALCJPOHHKB[] GEOFPMHHKNK, NALCJPOHHKB[] BLILEFENFBF)
	{
		this.FJPEDDJOIPP = FJPEDDJOIPP;
		this.GEOFPMHHKNK = GEOFPMHHKNK;
		this.BLILEFENFBF = BLILEFENFBF;
	}

	public override MINONGPAGNL DGFCIHCNDKP(LLANCDDAKGA JDNMKPCKAOB, Actor HLENOEFFOKD)
	{
		IOAGMPDHOMG(JDNMKPCKAOB, "IfElse");
		bool flag = FJPEDDJOIPP.NNANHFAGKBI(JDNMKPCKAOB, HLENOEFFOKD);
		NALCJPOHHKB[] array = (flag ? GEOFPMHHKNK : BLILEFENFBF);
		int num = ((!flag) ? 1 : 0);
		for (int i = ((DJDFEPCKGBA == num) ? JFDBEBMJNEE : 0); i < array.Length; i++)
		{
			if (array[i].DGFCIHCNDKP(JDNMKPCKAOB, HLENOEFFOKD) == MINONGPAGNL.Running)
			{
				DJDFEPCKGBA = num;
				JFDBEBMJNEE = i;
				return MINONGPAGNL.Running;
			}
		}
		DJDFEPCKGBA = 0;
		JFDBEBMJNEE = 0;
		return MINONGPAGNL.Success;
	}
}
