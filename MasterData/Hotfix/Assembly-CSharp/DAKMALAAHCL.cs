public class DAKMALAAHCL
{
	protected int JELJPIDIGFP;

	protected int ADKDFFHIBMO;

	protected DAKMALAAHCL CIKOMNEDFOD;

	protected DAKMALAAHCL AHDOPNHBEOG;

	protected MHBCEFDFAKJ CEKHFFMMODN;

	protected bool MKGBCNBJFMH;

	public int GKAJGGPDEPI => JELJPIDIGFP;

	public int CIHOBLAFLGL
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}
	}

	public int JOJOODJCMKI
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}
	}

	public bool BDGHDKJHEFE(int FNLCIGPMGNH)
	{
		if (ADKDFFHIBMO != -1)
		{
			return FNLCIGPMGNH >= ADKDFFHIBMO;
		}
		return false;
	}

	public void LNILLCFJMOJ(DAKMALAAHCL IIFNEBFEMAN)
	{
		if (AHDOPNHBEOG != null)
		{
			AHDOPNHBEOG.LNILLCFJMOJ(IIFNEBFEMAN);
			return;
		}
		IIFNEBFEMAN.CIKOMNEDFOD = this;
		AHDOPNHBEOG = IIFNEBFEMAN;
	}

	public DAKMALAAHCL JBJILGPFMHJ()
	{
		return AHDOPNHBEOG;
	}

	public DAKMALAAHCL(MHBCEFDFAKJ OEHBJHOIKDN)
	{
		CEKHFFMMODN = OEHBJHOIKDN;
	}

	public void GJOFPCJDLCK()
	{
		MKGBCNBJFMH = false;
	}

	public void EFNKABBDJLN()
	{
		MKGBCNBJFMH = true;
	}

	public virtual void KBIEPEIGKDF(float GCNNILCAMAF, MHBCEFDFAKJ OEHBJHOIKDN)
	{
		if (MKGBCNBJFMH)
		{
			OEHBJHOIKDN.FDPMGGCBKAK();
		}
	}

	public bool BLKPMKACNGL(int FNLCIGPMGNH)
	{
		if (ADKDFFHIBMO != -1)
		{
			return ADKDFFHIBMO == FNLCIGPMGNH + 1;
		}
		return false;
	}

	public virtual bool Update(float GCNNILCAMAF, MHBCEFDFAKJ OEHBJHOIKDN)
	{
		return JMPMDLNJKKJ(OEHBJHOIKDN.CBDNLGNFHDJ);
	}

	public bool JMPMDLNJKKJ(int FNLCIGPMGNH)
	{
		if (FNLCIGPMGNH >= JELJPIDIGFP)
		{
			if (ADKDFFHIBMO != -1)
			{
				return FNLCIGPMGNH < ADKDFFHIBMO;
			}
			return true;
		}
		return false;
	}

	public void DBBPCFODHML(int CONEILLICCH, int JCECOLIPJCB)
	{
		JELJPIDIGFP = CONEILLICCH;
		ADKDFFHIBMO = JCECOLIPJCB;
	}
}
