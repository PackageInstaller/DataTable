public class PHJELCIFNDC
{
	private uint FFEKBIMOLKK;

	private uint NAIOFBIHNHJ;

	public uint BJHIGAPDGBP => FFEKBIMOLKK;

	public uint DNKINNAGKKE => NAIOFBIHNHJ;

	public PHJELCIFNDC(uint IHCHOJFOAAJ = 0u)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
	}

	public string NFOHNMBCPAM()
	{
		PIDBCHENEFP dataById = LKPKEOCIFAI.ODKEIMNIOHP.GetDataById(FFEKBIMOLKK);
		if (dataById == null)
		{
			return string.Empty;
		}
		return dataById.LOFOELMBDBM.EFBNCCHMFCE;
	}

	public string NHCKKABBGNA()
	{
		PIDBCHENEFP dataById = LKPKEOCIFAI.ODKEIMNIOHP.GetDataById(FFEKBIMOLKK);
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

	public void OFLOFCKFJDM(ALDBIFAFCBA GLJCEGGBFHC)
	{
		if (GLJCEGGBFHC != null)
		{
			FFEKBIMOLKK = GLJCEGGBFHC.BJHIGAPDGBP;
			NAIOFBIHNHJ = GLJCEGGBFHC.DNKINNAGKKE;
		}
	}
}
