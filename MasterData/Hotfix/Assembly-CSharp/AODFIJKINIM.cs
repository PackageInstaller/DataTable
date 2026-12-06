using CommonFrameWork;

public class AODFIJKINIM
{
	private uint GBMJNLOHGFN;

	private uint JECCJPPMDLN;

	private bool MEONIBBPMGI;

	private uint DDIACNPJBFJ;

	private bool MPGNDCENMCG;

	private bool KHJAHHMNBCG;

	private FNMBMMLEPIP ECDDLKPFJDP;

	public uint ODOOGKNMLHD => GBMJNLOHGFN;

	public uint LBMALCOBPLO => JECCJPPMDLN;

	public bool PCPFALMGEFF => MEONIBBPMGI;

	public uint JMPIDLEGGNB => DDIACNPJBFJ;

	public bool PAIJGOBEIGO => MPGNDCENMCG;

	public bool KJHELFHBGBB => KHJAHHMNBCG;

	public FNMBMMLEPIP NCDOFJMKNEO => ECDDLKPFJDP;

	public uint PFFNCOIFGHN()
	{
		if (DDIACNPJBFJ == 0)
		{
			return 0u;
		}
		if (LKPKEOCIFAI.DIBEPFNKOJI.GetDataById(DDIACNPJBFJ).MJGMHOHPELL != ECDDLKPFJDP.NPHIFIMDPEA)
		{
			return 0u;
		}
		if (ECDDLKPFJDP != null)
		{
			return ECDDLKPFJDP.MPLHCPEPGOJ;
		}
		return 0u;
	}

	public void BPEEIDIBBHL(bool JPIMGOKAMLA)
	{
		KHJAHHMNBCG = JPIMGOKAMLA;
	}

	public void JNPPEMAIADP(bool NEKLDPPKGEA)
	{
		MPGNDCENMCG = NEKLDPPKGEA;
	}

	public void ALPMEPIIDAI()
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_kittycafe2_cat_{GBMJNLOHGFN}", 1);
	}

	public void KACLMKODKLH(bool OOCIJJKLLCI)
	{
		MEONIBBPMGI = OOCIJJKLLCI;
	}

	public bool NGGFAINNFAH()
	{
		return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_kittycafe2_market_cat_{GBMJNLOHGFN}") == 0;
	}

	public void POBHIFIJLCD(uint JJDBINEHHEK)
	{
		JECCJPPMDLN = JJDBINEHHEK;
	}

	public AODFIJKINIM(uint PJMBHGEABBN)
	{
		GBMJNLOHGFN = PJMBHGEABBN;
		MEONIBBPMGI = false;
		if (GBMJNLOHGFN == 0)
		{
			ECDDLKPFJDP = null;
		}
		else
		{
			ECDDLKPFJDP = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(GBMJNLOHGFN);
		}
	}

	public bool NJDMPAIDLJC()
	{
		return GameSettingConfig.GetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_kittycafe2_cat_{GBMJNLOHGFN}") == 0;
	}

	public void JHPFGHMDKMB()
	{
		GameSettingConfig.SetInt($"{Singleton<AccountNetCmdHandler>.Instance.GetUID()}_kittycafe2_market_cat_{GBMJNLOHGFN}", 1);
	}

	public void BIPAMPJBFKO(uint IEHCKDJIKOF)
	{
		DDIACNPJBFJ = IEHCKDJIKOF;
	}
}
