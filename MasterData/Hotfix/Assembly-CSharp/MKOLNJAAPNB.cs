using System.Runtime.CompilerServices;

public abstract class MKOLNJAAPNB : OKMMHFIAJCK, OMDCCKLOHJH
{
	[CompilerGenerated]
	private MLNJAECFJGK HDECFAKJJHJ__BackingField;

	public MLNJAECFJGK PNEKHEHIKHM
	{
		[CompilerGenerated]
		get
		{
			return HDECFAKJJHJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HDECFAKJJHJ__BackingField = value;
		}
	}

	public void AEOAGCEGMOL()
	{
	}

	public void POMKIPKGIOE(KFLHJODDAMO KABEFJGNOMD, NGGEOGHOAMJ NKOLKNNPKLA)
	{
		JEEBEPBNKPH(KABEFJGNOMD);
		LCJPHCHEHGO(NKOLKNNPKLA);
	}

	protected override void EPAEMFLAKDN()
	{
		HPPPGKJNLOA(MINCEENPJJJ.WaitType);
	}

	public override void MLPLHOKHBLE(KFLHJODDAMO KABEFJGNOMD)
	{
		base.MLPLHOKHBLE(KABEFJGNOMD);
		PNEKHEHIKHM = PLICMPDKOLA;
	}

	protected virtual void HPPPGKJNLOA(MINCEENPJJJ KFFMELLHHDB)
	{
		IBCPBDJJIII AANCOLACKNB;
		if (LNKLGJANIII(KFFMELLHHDB))
		{
			MDIGJKCMJOO = IBCPBDJJIII.PageWaitSkippable;
		}
		else if (!LFELJMBGHAL.DFBJCBBBLIN<IBCPBDJJIII>(HILPMNCFCDD<string>(KFFMELLHHDB), out AANCOLACKNB))
		{
			MDIGJKCMJOO = IBCPBDJJIII.NoWait;
			ICGIBJMKKJL.HCACLDKOOCC(FADEOMNNLEI("UNKNOWN WaitType"));
		}
		else
		{
			MDIGJKCMJOO = AANCOLACKNB;
		}
	}

	protected abstract void JEEBEPBNKPH(KFLHJODDAMO KABEFJGNOMD);
}
