using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public class EDGGLFEJMBM : HCJBDCOCNMO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct IILDDLFMPPH
	{
		public int idx;

		public string[] argContent;
	}

	[CompilerGenerated]
	private uint PNPDJPFILGN__BackingField;

	[CompilerGenerated]
	private PFOKKIECJCM LPPMJAFOLNP__BackingField;

	[CompilerGenerated]
	private int LLDJHGPDLLH__BackingField;

	[CompilerGenerated]
	private OFFINOLAEML KNLMPCAOMJJ__BackingField;

	public uint BOEJKPDMCBH
	{
		[CompilerGenerated]
		get
		{
			return PNPDJPFILGN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PNPDJPFILGN__BackingField = value;
		}
	}

	public PFOKKIECJCM LPEBHHHPKCC
	{
		[CompilerGenerated]
		get
		{
			return LPPMJAFOLNP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LPPMJAFOLNP__BackingField = value;
		}
	}

	public int JNEFPJIHBAO
	{
		[CompilerGenerated]
		get
		{
			return LLDJHGPDLLH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LLDJHGPDLLH__BackingField = value;
		}
	}

	public OFFINOLAEML OFFINOLAEML
	{
		[CompilerGenerated]
		get
		{
			return KNLMPCAOMJJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KNLMPCAOMJJ__BackingField = value;
		}
	}

	[CompilerGenerated]
	internal static string HFNKLNGKAFP(ref IILDDLFMPPH P_0)
	{
		if (P_0.idx >= P_0.argContent.Length)
		{
			return string.Empty;
		}
		return P_0.argContent[P_0.idx++];
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		IILDDLFMPPH iILDDLFMPPH = default;
		iILDDLFMPPH.argContent = AGPGLEMOGIM;
		base.MHNDHHHNDFB(iILDDLFMPPH.argContent, BELBFACBIAH);
		iILDDLFMPPH.idx = 1;
		BOEJKPDMCBH = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(HFNKLNGKAFP(ref iILDDLFMPPH).BBIDCLOJABF());
		LPEBHHHPKCC = new PFOKKIECJCM(HFNKLNGKAFP(ref iILDDLFMPPH));
		JNEFPJIHBAO = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(HFNKLNGKAFP(ref iILDDLFMPPH).BBIDCLOJABF());
		string text = HFNKLNGKAFP(ref iILDDLFMPPH);
		OFFINOLAEML = ((!string.IsNullOrEmpty(text)) ? text.CDDOOMEOCPC<OFFINOLAEML>() : OFFINOLAEML.Nearest);
	}

	public EDGGLFEJMBM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
