public class MNCGBMBKFPH
{
	private uint FFEKBIMOLKK;

	private uint NAIOFBIHNHJ;

	public uint BJHIGAPDGBP => FFEKBIMOLKK;

	public MNCGBMBKFPH(uint IHCHOJFOAAJ = 0u)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
	}

	public void OFLOFCKFJDM(ALDBIFAFCBA GLJCEGGBFHC)
	{
		if (GLJCEGGBFHC != null)
		{
			FFEKBIMOLKK = GLJCEGGBFHC.BJHIGAPDGBP;
			NAIOFBIHNHJ = GLJCEGGBFHC.DNKINNAGKKE;
		}
	}

	public string NHCKKABBGNA()
	{
		DGPFFLHFHMA dataById = LKPKEOCIFAI.PGKHPIHIMGP.GetDataById(FFEKBIMOLKK);
		if (dataById == null)
		{
			return "-";
		}
		if (NAIOFBIHNHJ != 0)
		{
			if (dataById.EFAOABPGIJN == null || string.IsNullOrEmpty(dataById.EFAOABPGIJN.EFBNCCHMFCE))
			{
				return NAIOFBIHNHJ.ToString();
			}
			return string.Format(dataById.EFAOABPGIJN.EFBNCCHMFCE, NAIOFBIHNHJ);
		}
		return "-";
	}

	public string NFOHNMBCPAM()
	{
		DGPFFLHFHMA dataById = LKPKEOCIFAI.PGKHPIHIMGP.GetDataById(FFEKBIMOLKK);
		if (dataById == null)
		{
			return string.Empty;
		}
		return dataById.LOFOELMBDBM.EFBNCCHMFCE;
	}
}
