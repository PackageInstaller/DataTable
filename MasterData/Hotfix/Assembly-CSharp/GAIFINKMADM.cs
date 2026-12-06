using System.Runtime.CompilerServices;

public class GAIFINKMADM<T> : GKCAJHOMOPH
{
	[CompilerGenerated]
	private BAICNJEFMEH FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private DPEFBEKENHE PBPJPENMMEC__BackingField = new DPEFBEKENHE();

	[CompilerGenerated]
	private PCCJHCJDFCD FIIPPKNJAAA__BackingField;

	[CompilerGenerated]
	private readonly uint OMMHJPNFIOD__BackingField;

	[CompilerGenerated]
	private T IGFACIHNPMN__BackingField;

	private PCLOHHJANJL.CMMCCOKELIC CJJDKHHOCPH;

	public BAICNJEFMEH BFNMHCFDELN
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

	public DPEFBEKENHE OMIBMHHMEMM
	{
		[CompilerGenerated]
		get
		{
			return PBPJPENMMEC__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PBPJPENMMEC__BackingField = value;
		}
	}

	public PCCJHCJDFCD DNNAOMONJKA
	{
		[CompilerGenerated]
		get
		{
			return FIIPPKNJAAA__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FIIPPKNJAAA__BackingField = value;
		}
	}

	public uint ILPFBONJBCK
	{
		[CompilerGenerated]
		get
		{
			return OMMHJPNFIOD__BackingField;
		}
	}

	protected T MDOEPDEILIN
	{
		[CompilerGenerated]
		get
		{
			return IGFACIHNPMN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IGFACIHNPMN__BackingField = value;
		}
	}

	public void BGEOHDGJPOC()
	{
		CJJDKHHOCPH?.BGEOHDGJPOC();
	}

	public bool COLDJCAAFOG<T1>(T1 GHKBODMCNCP, bool MPKKEBMHDEP = false)
	{
		if (GHKBODMCNCP is T iMBDBDFDNLH)
		{
			MDOEPDEILIN = iMBDBDFDNLH;
			bool flag = LIFCLICIDCF(MDOEPDEILIN);
			if (MPKKEBMHDEP)
			{
				JHBCJPEIMAH();
			}
			if (flag)
			{
				CJJDKHHOCPH.PGKKCJCPJMC();
			}
			return flag;
		}
		MDOEPDEILIN = default;
		return false;
	}

	protected virtual void JHBCJPEIMAH()
	{
	}

	public GAIFINKMADM(uint IHCHOJFOAAJ)
	{
		OMMHJPNFIOD__BackingField = IHCHOJFOAAJ;
		CJJDKHHOCPH = new PCLOHHJANJL.CMMCCOKELIC(this);
	}

	public bool AGBBKODHDAC(PCLOHHJANJL JANDJMLLKOE)
	{
		return CJJDKHHOCPH.AGBBKODHDAC(JANDJMLLKOE);
	}

	public override string ToString()
	{
		return $"state = {BFNMHCFDELN}  currentCount = {OMIBMHHMEMM.GPBFNMIBNGM} targetCount = {OMIBMHHMEMM.GEHEJEKGCGI}";
	}

	public T ICELJPLCFOI<T>() where T : PCLOHHJANJL
	{
		return CJJDKHHOCPH.ICELJPLCFOI<T>();
	}

	protected virtual bool LIFCLICIDCF(T GHKBODMCNCP)
	{
		return true;
	}
}
