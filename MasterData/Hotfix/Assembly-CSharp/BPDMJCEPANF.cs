using System.Runtime.CompilerServices;
using LogEngine;

public abstract class BPDMJCEPANF : FGCIDFOPADM
{
	protected const int CAKPFKAHBMN = 1;

	public const int GOLIGFMGKAM = 2;

	public const int COEKEANNAFP = 3;

	protected const int OFIOPNMAPON = int.MaxValue;

	protected const int DDOFKEFCAEK = 100;

	[CompilerGenerated]
	private bool AENKDKKOCHP__BackingField;

	[CompilerGenerated]
	private bool PIHPOEHNDIM__BackingField;

	[CompilerGenerated]
	private bool BNFONCCALAM__BackingField;

	public INJNNBCNHPN JLAMIFOMMDC;

	protected bool DAEMJHOIEDL
	{
		[CompilerGenerated]
		get
		{
			return AENKDKKOCHP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AENKDKKOCHP__BackingField = value;
		}
	}

	protected bool CEDIIINDDMP
	{
		[CompilerGenerated]
		get
		{
			return PIHPOEHNDIM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIHPOEHNDIM__BackingField = value;
		}
	}

	protected bool LPDAJLIHBGK
	{
		[CompilerGenerated]
		get
		{
			return BNFONCCALAM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BNFONCCALAM__BackingField = value;
		}
	}

	public void NDFMLKLIGIA()
	{
		if (JLAMIFOMMDC == INJNNBCNHPN.LogTest)
		{
			LoggerHelper.Error("[PushPerformNode LogTest] OnEnqueue");
		}
		DAEMJHOIEDL = false;
		CEDIIINDDMP = false;
		LPDAJLIHBGK = false;
	}

	public void HOBJOPKIAIN(bool DMABCFMOFHP)
	{
		if (JLAMIFOMMDC == INJNNBCNHPN.LogTest)
		{
			LoggerHelper.Error("[PushPerformNode LogTest] SetFinish");
		}
		DAEMJHOIEDL = DMABCFMOFHP;
		CEDIIINDDMP = true;
		GMCLLBHDDGA(DMABCFMOFHP);
	}

	protected BPDMJCEPANF()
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

	public virtual bool JOFJPNMDLIL()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual int FBDDEANFIPH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void GMCLLBHDDGA(bool DMABCFMOFHP)
	{
	}

	public bool EJDNGDNKGOK()
	{
		return CEDIIINDDMP;
	}

	public void ANHEPEABKHK()
	{
		if (JLAMIFOMMDC == INJNNBCNHPN.LogTest)
		{
			LoggerHelper.Error("[PushPerformNode LogTest] OnDequeue");
		}
	}

	public void DGFCIHCNDKP()
	{
		if (JLAMIFOMMDC == INJNNBCNHPN.LogTest)
		{
			LoggerHelper.Error("[PushPerformNode LogTest] Execute");
		}
		HPEMFOAJBLD();
	}

	public void DEOLKPJOOIJ()
	{
		LPDAJLIHBGK = true;
		HOBJOPKIAIN(DMABCFMOFHP: false);
	}

	public virtual int OIHOGHDOJED()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public virtual bool CEADCGKBNJE()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void Update(float PHLIBECGKMO)
	{
	}

	public virtual string MGJHMHJCICJ()
	{
		return $"DzPerformNode:{GetType()},{FBDDEANFIPH()},{OIHOGHDOJED()}";
	}

	protected virtual void HPEMFOAJBLD()
	{
	}
}
