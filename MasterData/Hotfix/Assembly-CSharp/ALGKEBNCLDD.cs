using System.Runtime.CompilerServices;

public abstract class ALGKEBNCLDD
{
	[CompilerGenerated]
	private JOJHJILBGOG FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private NOIBENINIII GCIBALJECAF__BackingField;

	private float APMIMDDJENN;

	public JOJHJILBGOG BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public bool LFCDCINBILJ => BFNMHCFDELN >= JOJHJILBGOG.End;

	protected NOIBENINIII GIHKAGKCKEL
	{
		[CompilerGenerated]
		get
		{
			return GCIBALJECAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GCIBALJECAF__BackingField = value;
		}
	}

	protected virtual float LMGNDLDFLLK
	{
		get
		{
			/*Error: stloc 48 (out-of-bounds)*/;
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	protected virtual void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	protected virtual bool JKOMDOGENKB()
	{
		return true;
	}

	public void DPKIFEBIKEK(NOIBENINIII AGFOOEIJDHF)
	{
		GIHKAGKCKEL = AGFOOEIJDHF;
		BFNMHCFDELN = JOJHJILBGOG.Running;
		APMIMDDJENN = 0f;
		LKMIJANHBGE();
	}

	protected ALGKEBNCLDD()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void Update(float PHLIBECGKMO)
	{
		if (BFNMHCFDELN != JOJHJILBGOG.Running || !JKOMDOGENKB() || BFNMHCFDELN != JOJHJILBGOG.Running)
		{
			return;
		}
		APMIMDDJENN += PHLIBECGKMO;
		LKOLLIOIEBI(PHLIBECGKMO);
		if (BFNMHCFDELN == JOJHJILBGOG.Running && LMGNDLDFLLK > 0f && APMIMDDJENN >= LMGNDLDFLLK)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[Perform] {GetType().Name} exceeded max duration {LMGNDLDFLLK:F1}s, forcing cleanup");
			KKBFJJFBNAC();
			if (BFNMHCFDELN == JOJHJILBGOG.Running)
			{
				HJHNNCMCBGH();
			}
		}
	}

	protected virtual void KKBFJJFBNAC()
	{
	}

	protected virtual void PGOBNPCMNHA()
	{
	}

	protected void HJHNNCMCBGH()
	{
		if (!LFCDCINBILJ)
		{
			BFNMHCFDELN = JOJHJILBGOG.End;
			GMCLLBHDDGA();
		}
	}

	public void CMDIPCEEPHO()
	{
		if (!LFCDCINBILJ)
		{
			BFNMHCFDELN = JOJHJILBGOG.Abort;
			PGOBNPCMNHA();
		}
	}

	protected virtual void LKMIJANHBGE()
	{
	}

	protected virtual void GMCLLBHDDGA()
	{
	}

	public virtual void IFEOEGOLKAI()
	{
	}
}
