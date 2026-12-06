public class PIFHADPEADL : INOIMAKMFFK
{
	private FKBCDFBDCOK JOCLPKEJGPM;

	public PIFHADPEADL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void CBHJFCFHIPP<T>() where T : FKBCDFBDCOK, new()
	{
		if (typeof(T) == typeof(OKEEEGDGLMM))
		{
			JOCLPKEJGPM = null;
		}
		else if (JOCLPKEJGPM == null || JOCLPKEJGPM.GetType() != typeof(T))
		{
			JOCLPKEJGPM = new T();
		}
	}

	public override bool LMKEAPEJLDB(NCNLJOAEJGK JCMPGFFGENB, DebugDzGridTools NGIGGDEBDNM)
	{
		return JOCLPKEJGPM?.LMKEAPEJLDB(JCMPGFFGENB, NGIGGDEBDNM) ?? false;
	}

	public override bool ADCIBMMBNGG()
	{
		return JOCLPKEJGPM?.ADCIBMMBNGG() ?? false;
	}

	public override void MBHDJOMMFJI(DebugTestBigGrid ENPJEGNLBDG, NCNLJOAEJGK JCMPGFFGENB, DebugDzGridTools NGIGGDEBDNM)
	{
		JOCLPKEJGPM?.MBHDJOMMFJI(ENPJEGNLBDG, JCMPGFFGENB, NGIGGDEBDNM);
	}
}
