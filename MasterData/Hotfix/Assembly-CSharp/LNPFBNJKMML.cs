using System.Runtime.CompilerServices;
using FireLineOut.Logic;

public class LNPFBNJKMML : JGJBDCBPIIK, BBOBJLCHAOD
{
	private float KMFNIOKKHED;

	private float DNFPLPJENID;

	private JMKLFMHKNJN HMGPPAMNGCA;

	[CompilerGenerated]
	private bool FOJAOIHANLP__BackingField;

	[CompilerGenerated]
	private KHGDKGNNICC OJHGDGNOCLB__BackingField;

	public bool LNNLPNAHFGH
	{
		[CompilerGenerated]
		get
		{
			return FOJAOIHANLP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FOJAOIHANLP__BackingField = value;
		}
	}

	public KHGDKGNNICC CGIDPPDKANM
	{
		[CompilerGenerated]
		get
		{
			return OJHGDGNOCLB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OJHGDGNOCLB__BackingField = value;
		}
	}

	public void MPCNKJNKGOL(float LECHOOBAHMN, JMKLFMHKNJN AGFOOEIJDHF)
	{
		KMFNIOKKHED = 0f;
		DNFPLPJENID = LECHOOBAHMN;
		CGIDPPDKANM = KHGDKGNNICC.Invincible;
		HMGPPAMNGCA = AGFOOEIJDHF;
	}

	public void OKLKJLAPMGP(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		KMFNIOKKHED += PBJNMIALFIJ;
		if (DNFPLPJENID > 0f && KMFNIOKKHED >= DNFPLPJENID)
		{
			LNNLPNAHFGH = true;
			TickManager.IMEHFOJFKKB.BJNEOJNPEPI(this);
			HMGPPAMNGCA.PDIBKJCPEKK(CGIDPPDKANM, this);
		}
	}

	public LNPFBNJKMML()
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
