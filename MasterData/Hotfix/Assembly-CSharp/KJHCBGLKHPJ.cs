using System.Runtime.CompilerServices;

public abstract class KJHCBGLKHPJ : BFOGILIOFDO, NPMIPJEKLAP
{
	private bool KPGAKHIKMJC;

	[CompilerGenerated]
	private IKDBLFHJGFF EOAJIBIHHCP__BackingField;

	[CompilerGenerated]
	private KPLJGJAKILE FCOIFEPDEKM__BackingField;

	public bool JHPBPHNNDNB
	{
		get
		{
			return KPGAKHIKMJC;
		}
		set
		{
			KPGAKHIKMJC = value;
			KEINKKPOJNL(KPGAKHIKMJC);
		}
	}

	public IKDBLFHJGFF DIMLPEDMIBI
	{
		[CompilerGenerated]
		get
		{
			return EOAJIBIHHCP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EOAJIBIHHCP__BackingField = value;
		}
	}

	public KPLJGJAKILE LPKECGBIBPP
	{
		[CompilerGenerated]
		get
		{
			return FCOIFEPDEKM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FCOIFEPDEKM__BackingField = value;
		}
	}

	public void DNGOOEBKGBL(IKDBLFHJGFF IMKMEEMFBJP)
	{
		DIMLPEDMIBI = IMKMEEMFBJP;
		LPKECGBIBPP = DIMLPEDMIBI.MAOHHLJACDI.JOHAFKBDFPB;
		DNPIGGOHBAF();
	}

	public virtual void Init()
	{
	}

	public virtual void Destroy()
	{
	}

	public static T IHKLFBDIPGC<T>(IKDBLFHJGFF IMKMEEMFBJP) where T : KJHCBGLKHPJ, new()
	{
		T val = new T();
		val.DNGOOEBKGBL(IMKMEEMFBJP);
		return val;
	}

	protected virtual void KEINKKPOJNL(bool NMBFAHLNFFF)
	{
	}

	protected virtual void DNPIGGOHBAF()
	{
	}

	protected KJHCBGLKHPJ()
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
}
