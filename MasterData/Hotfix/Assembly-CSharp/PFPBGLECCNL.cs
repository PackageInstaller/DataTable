using System.Runtime.CompilerServices;

public class PFPBGLECCNL
{
	[CompilerGenerated]
	private readonly IBNMKMMAJFP.DAMNAHFEPDJ CKPKMFGGIMA__BackingField;

	[CompilerGenerated]
	private readonly IBNMKMMAJFP.JCOCMCBFFBK HOFKDIPKNAI__BackingField;

	[CompilerGenerated]
	private CGLHEAGFNGC PDIGOJOEIFJ__BackingField;

	[CompilerGenerated]
	private int EJPPCOLOMLN__BackingField;

	[CompilerGenerated]
	private bool IKHPHMMPCKF__BackingField;

	public IBNMKMMAJFP.DAMNAHFEPDJ JGOMDHLGAOJ
	{
		[CompilerGenerated]
		get
		{
			return CKPKMFGGIMA__BackingField;
		}
	}

	public IBNMKMMAJFP.JCOCMCBFFBK LCLAMHGLGDK
	{
		[CompilerGenerated]
		get
		{
			return HOFKDIPKNAI__BackingField;
		}
	}

	public CGLHEAGFNGC IDHPFBOAFPG
	{
		[CompilerGenerated]
		get
		{
			return PDIGOJOEIFJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PDIGOJOEIFJ__BackingField = value;
		}
	}

	public int IGGCGCNCHBD
	{
		[CompilerGenerated]
		get
		{
			return EJPPCOLOMLN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EJPPCOLOMLN__BackingField = value;
		}
	}

	public bool IDKEEJMGNBA
	{
		[CompilerGenerated]
		get
		{
			return IKHPHMMPCKF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IKHPHMMPCKF__BackingField = value;
		}
	}

	public PFPBGLECCNL(uint CNENGNCGGEA, bool LKIPNEMEDDP)
	{
		IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(CNENGNCGGEA);
		HOFKDIPKNAI__BackingField = dataById.IDLIJMIDMLF;
		IDHPFBOAFPG = CGLHEAGFNGC.Prepare;
		IDKEEJMGNBA = LKIPNEMEDDP;
	}

	public PFPBGLECCNL(uint CNENGNCGGEA)
	{
		IBNMKMMAJFP dataById = LKPKEOCIFAI.PIOKPAOAMHC.GetDataById(CNENGNCGGEA);
		CKPKMFGGIMA__BackingField = dataById.NGMDODJJCEE;
		IDHPFBOAFPG = CGLHEAGFNGC.Prepare;
		IGGCGCNCHBD = JGOMDHLGAOJ.EFJLNDJBHLM();
		IDKEEJMGNBA = false;
	}
}
