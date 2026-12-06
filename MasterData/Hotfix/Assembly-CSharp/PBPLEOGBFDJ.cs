using CommonFrameWork;

public abstract class PBPLEOGBFDJ
{
	public OCIEHHIFJED CNDBCNJGIHB = OCIEHHIFJED.GuildBattle;

	public virtual uint KDGJFAHBBFC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public virtual uint MHLAAJOOLII
	{
		get
		{
			int num = Singleton<EEDEOLNDCFF>.Instance.HGFLMPLBCBD(101u);
			float num2 = 0f;
			num2 = ((AMNLAPCHKLM.NLCEOGLCJCH != 0) ? ((float)(num / KDGJFAHBBFC)) : ((float)(uint)CGEMHMDNGBH.OLCCKIFEKOG(CGEMHMDNGBH.ECFJNJHLJDG(AMNLAPCHKLM.DLNMMODBIIJ, 1f), num / KDGJFAHBBFC)));
			return (uint)CGEMHMDNGBH.ECFJNJHLJDG(num2, 1f);
		}
	}

	public HBINEAKOOGO AMNLAPCHKLM => Singleton<CPODIFCBKBB>.Instance.KEOHCGODJBM(CNDBCNJGIHB);

	public EPNAAAKLIGB BHDGNIJPHHJ => LKPKEOCIFAI.OFBEMNHEFDJ.GetDataById((long)CNDBCNJGIHB);

	public bool BJOCDONIKOC => Singleton<KIENJEIHOOM>.Instance.MPPODPFAKAE;

	public virtual void HEAHGBMBIPL()
	{
	}

	public EPNAAAKLIGB OBOLJHGFFJL()
	{
		return BHDGNIJPHHJ;
	}

	public virtual bool ADFNOFJCACP()
	{
		return true;
	}

	public virtual bool AFFJPPPMDLD(out string NOEFMOIEJAD)
	{
		return DDFOJMHHHLA(out NOEFMOIEJAD);
	}

	public virtual bool IJMABHHNHPM()
	{
		string NOEFMOIEJAD;
		return AFFJPPPMDLD(out NOEFMOIEJAD);
	}

	public void FANBMNGPLKC()
	{
		HEAHGBMBIPL();
	}

	public void EKELMLFAEFL()
	{
		JNGEEGEOFCI();
	}

	public HBINEAKOOGO KEOHCGODJBM()
	{
		return AMNLAPCHKLM;
	}

	public virtual void JNGEEGEOFCI()
	{
	}

	public virtual bool DDFOJMHHHLA(out string NOEFMOIEJAD)
	{
		uint num = OBOLJHGFFJL().EPCOOECJFFH;
		NOEFMOIEJAD = "";
		if (num == 0)
		{
			return true;
		}
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(OBOLJHGFFJL().EPCOOECJFFH))
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(num, ignoreEmpty: true);
			if (dataById.KAABCJHOAGA == 0)
			{
				LMJGDLHMDPO dataById2 = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(dataById.FJPEDDJOIPP[0], ignoreEmpty: true);
				NOEFMOIEJAD = JPKBLHJDOAI.MEKONCAOKFG(dataById2.LFGKLDPELDJ);
			}
			else
			{
				IOCMAIHBBPM dataById3 = LKPKEOCIFAI.FPJJNNELKBC.GetDataById(dataById.FJPEDDJOIPP[0], ignoreEmpty: true);
				NOEFMOIEJAD = JPKBLHJDOAI.MEKONCAOKFG(dataById3.LFGKLDPELDJ);
			}
			return false;
		}
		NOEFMOIEJAD = "";
		return true;
	}

	public abstract void HEDCNIKFCDC();

	public bool DKENJBEGMMI()
	{
		if (AFFJPPPMDLD(out var _))
		{
			return KEOHCGODJBM().PMKKMFLEAFD;
		}
		return false;
	}

	protected void DNMJAGKFBKD()
	{
		Singleton<KIENJEIHOOM>.Instance.MCFLJJPFNCE(this);
	}

	public abstract void LKOLLIOIEBI();
}
