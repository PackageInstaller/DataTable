using System;
using System.Runtime.CompilerServices;

public abstract class ALKJCEAAIKF : KLDDCOLKPDO
{
	[CompilerGenerated]
	private NKLPIPAEHCL EPIABEJIOPF__BackingField;

	private Action JDLCKJFPOEO;

	private Action DPKPGEIDILG;

	private bool GHCAPKPCIOO;

	public abstract AOHIDBHLLJC PGCPEMEDFHF { get; }

	protected NKLPIPAEHCL HFHHKHIGFJG
	{
		[CompilerGenerated]
		get
		{
			return EPIABEJIOPF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EPIABEJIOPF__BackingField = value;
		}
	}

	public virtual bool HHDHKACBPJN
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public virtual bool JGPFGEPBHFO
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public virtual bool LCNHONFJENJ(NKLPIPAEHCL LHKIBIICEFP)
	{
		return true;
	}

	protected virtual void OFELCHAIOGD()
	{
	}

	protected void OMAIPODKIIE()
	{
		Action jDLCKJFPOEO = JDLCKJFPOEO;
		JDLCKJFPOEO = null;
		if (!GHCAPKPCIOO)
		{
			DPKPGEIDILG = jDLCKJFPOEO;
		}
		else
		{
			jDLCKJFPOEO?.Invoke();
		}
	}

	public void DPKIFEBIKEK(NKLPIPAEHCL LHKIBIICEFP, Action JDLCKJFPOEO)
	{
		CIHOBLAFLGL();
		HFHHKHIGFJG = LHKIBIICEFP;
		this.JDLCKJFPOEO = JDLCKJFPOEO;
		GHCAPKPCIOO = false;
		LKMIJANHBGE();
	}

	protected ALKJCEAAIKF()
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

	public void CIHOBLAFLGL()
	{
		if (HFHHKHIGFJG != null)
		{
			OFELCHAIOGD();
			JDLCKJFPOEO = null;
			DPKPGEIDILG = null;
			GHCAPKPCIOO = false;
			HFHHKHIGFJG = null;
		}
	}

	public void HDMKMLKGCML()
	{
		GHCAPKPCIOO = true;
		Action dPKPGEIDILG = DPKPGEIDILG;
		DPKPGEIDILG = null;
		dPKPGEIDILG?.Invoke();
	}

	protected virtual void LKMIJANHBGE()
	{
	}
}
