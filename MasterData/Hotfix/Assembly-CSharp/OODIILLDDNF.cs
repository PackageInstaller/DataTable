using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class OODIILLDDNF : BFMOFAPDGPC, EKMJIGDKJOE
{
	[CompilerGenerated]
	private long GGJHHNPELNI__BackingField;

	[CompilerGenerated]
	private long PIACFMJBPNO__BackingField;

	[CompilerGenerated]
	private bool BNFJGNONCNG__BackingField;

	[CompilerGenerated]
	private readonly List<LFFDHJPLGPD> CGCPFODABMN__BackingField = new List<LFFDHJPLGPD>();

	[CompilerGenerated]
	private readonly List<EPAPBEEJIPB> KOIKMFHBKAE__BackingField = new List<EPAPBEEJIPB>();

	[CompilerGenerated]
	private bool LDCBIIEFGEN__BackingField;

	public long AEBGIGLHENM
	{
		[CompilerGenerated]
		get
		{
			return GGJHHNPELNI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GGJHHNPELNI__BackingField = value;
		}
	}

	public long EKOGLCCPAPK
	{
		[CompilerGenerated]
		get
		{
			return PIACFMJBPNO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PIACFMJBPNO__BackingField = value;
		}
	}

	public bool DGOPIJBKFHA
	{
		[CompilerGenerated]
		get
		{
			return BNFJGNONCNG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BNFJGNONCNG__BackingField = value;
		}
	}

	public List<LFFDHJPLGPD> FKAKMCJCOMF
	{
		[CompilerGenerated]
		get
		{
			return CGCPFODABMN__BackingField;
		}
	}

	public List<EPAPBEEJIPB> ILIOHHJGFEC
	{
		[CompilerGenerated]
		get
		{
			return KOIKMFHBKAE__BackingField;
		}
	}

	public bool ELFLLAMOLHD
	{
		[CompilerGenerated]
		get
		{
			return LDCBIIEFGEN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LDCBIIEFGEN__BackingField = value;
		}
	}

	public bool LCGJNNIJAIP
	{
		get
		{
			foreach (LFFDHJPLGPD item in FKAKMCJCOMF)
			{
				if (item.AFAIODMAPHE.LCGJNNIJAIP)
				{
					return true;
				}
			}
			return false;
		}
	}

	public void BBOBCHAHKDG(EPAPBEEJIPB LALKECOGIJA)
	{
		ILIOHHJGFEC.Add(LALKECOGIJA);
	}

	public void DGABOOPACNF(LFFDHJPLGPD KGCGKNPFHGD)
	{
		FKAKMCJCOMF.Add(KGCGKNPFHGD);
	}

	public void NIJCKENBIHJ()
	{
		FKAKMCJCOMF.Clear();
		ILIOHHJGFEC.Clear();
		ELFLLAMOLHD = false;
	}

	public void ICBLFGNLFFA()
	{
		ELFLLAMOLHD = true;
	}
}
