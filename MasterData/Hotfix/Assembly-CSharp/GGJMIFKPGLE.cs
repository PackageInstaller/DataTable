using CommonFrameWork;

public class GGJMIFKPGLE : JNCNHPIPPKG
{
	public enum BKBOPFENEIP
	{
		None,
		Downing,
		Failed,
		Finish
	}

	protected int JPNFHNICIIC = -1;

	protected string BJIDFOCNEHH;

	protected string LANGJOPLPPE;

	protected string PEGBGEHNMEM;

	protected BKBOPFENEIP AMDENPJBNDF;

	private float ALNOFFAFHID;

	private ulong OEBNPEKMOBN;

	private float CKDKCAGGOGF;

	private bool MAFNGPIAAPG;

	public ulong MKOEDCBOEMA()
	{
		return (ulong)((float)OEBNPEKMOBN * ALNOFFAFHID / 100f);
	}

	public virtual void LPGHBBNLIFA()
	{
		HOPGDLMIIJH();
		EFILILOMKPN();
		CEBHCGJDAHG();
		AMDENPJBNDF = BKBOPFENEIP.None;
	}

	public ulong EKLEGKFHHJK()
	{
		return OEBNPEKMOBN;
	}

	private void KIBKBIPGCAC(object KLEKEKBHFIK, CMJHCBNFFAF ILCDDLDDHCM)
	{
		if (JPNFHNICIIC == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			OEBNPEKMOBN = ILCDDLDDHCM.EEMEEELJBMN;
			MAFNGPIAAPG = true;
		}
	}

	protected virtual void PBHBHIMOGBP(object KLEKEKBHFIK, KKLHGHOHIFL ILCDDLDDHCM)
	{
		if (JPNFHNICIIC == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			AMDENPJBNDF = BKBOPFENEIP.Finish;
		}
	}

	public float ALOPDJDECOA()
	{
		return ALNOFFAFHID;
	}

	public float KPHLGPELAPL()
	{
		return Singleton<ILGCDGNEIGJ>.Instance.BLNIDDBNDBF;
	}

	private void PIMOHFGMGNE(object KLEKEKBHFIK, OKFFFBBGEJI ILCDDLDDHCM)
	{
		if (JPNFHNICIIC == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			ALNOFFAFHID = ILCDDLDDHCM.KIHBECLLEMO;
		}
	}

	public virtual void Start()
	{
		JPNFHNICIIC = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(LANGJOPLPPE, BJIDFOCNEHH);
	}

	public bool EJDNGDNKGOK()
	{
		return AMDENPJBNDF == BKBOPFENEIP.Finish;
	}

	private void HOKIDPGGJMI(object KLEKEKBHFIK, CDJHLGGEBIP ILCDDLDDHCM)
	{
		if (JPNFHNICIIC == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			AMDENPJBNDF = BKBOPFENEIP.Downing;
		}
	}

	protected virtual void HOPGDLMIIJH()
	{
	}

	protected virtual void EFILILOMKPN()
	{
	}

	public void FLKHFKCODLD()
	{
		if (JPNFHNICIIC != -1)
		{
			Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(JPNFHNICIIC);
			JPNFHNICIIC = -1;
		}
	}

	public bool OAGAIHHCNLB()
	{
		return AMDENPJBNDF == BKBOPFENEIP.Failed;
	}

	private void IPDGMHEOPHO()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= PBHBHIMOGBP;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= AGAPOKPAKLB;
		Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA -= PIMOHFGMGNE;
		Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE -= HOKIDPGGJMI;
		Singleton<ILGCDGNEIGJ>.Instance.DNMJDHLJMCL -= KIBKBIPGCAC;
	}

	public virtual void GCOIBHGFMOC()
	{
		IPDGMHEOPHO();
		FLKHFKCODLD();
		AMDENPJBNDF = BKBOPFENEIP.None;
		JPNFHNICIIC = -1;
		MAFNGPIAAPG = false;
	}

	private void CEBHCGJDAHG()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI += PBHBHIMOGBP;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH += AGAPOKPAKLB;
		Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA += PIMOHFGMGNE;
		Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE += HOKIDPGGJMI;
		Singleton<ILGCDGNEIGJ>.Instance.DNMJDHLJMCL += KIBKBIPGCAC;
	}

	protected virtual void AGAPOKPAKLB(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
	{
		if (JPNFHNICIIC == ILCDDLDDHCM.ADKKCCMNPCJ)
		{
			AMDENPJBNDF = BKBOPFENEIP.Failed;
		}
	}

	public bool EPHBNOHLNLO()
	{
		return MAFNGPIAAPG;
	}
}
