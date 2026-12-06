using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GF2.Data;

public class GKIOKAPKJAD : HCJBDCOCNMO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ODMEJBFNMFA
	{
		public int idx;

		public string[] argContent;
	}

	[CompilerGenerated]
	private DevelopProperty MIOPEEHNKHI__BackingField;

	[CompilerGenerated]
	private PFOKKIECJCM HEIFKFCPHLM__BackingField;

	public FNDGNPNPHIO GNFCOGGNDKE;

	public int MFBCBGKKEDB;

	public DevelopProperty JEMCKGLOMED
	{
		[CompilerGenerated]
		get
		{
			return MIOPEEHNKHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MIOPEEHNKHI__BackingField = value;
		}
	}

	public PFOKKIECJCM GFDOANFMECB
	{
		[CompilerGenerated]
		get
		{
			return HEIFKFCPHLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HEIFKFCPHLM__BackingField = value;
		}
	}

	public GKIOKAPKJAD()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		ODMEJBFNMFA oDMEJBFNMFA = default;
		oDMEJBFNMFA.argContent = AGPGLEMOGIM;
		base.MHNDHHHNDFB(oDMEJBFNMFA.argContent, BELBFACBIAH);
		oDMEJBFNMFA.idx = 1;
		JEMCKGLOMED = OHLPJHHCILH(ref oDMEJBFNMFA).FGGNFGFHFCG();
		GFDOANFMECB = new PFOKKIECJCM(OHLPJHHCILH(ref oDMEJBFNMFA));
		GNFCOGGNDKE.JEMCKGLOMED = JEMCKGLOMED;
		GNFCOGGNDKE.GFDOANFMECB = GFDOANFMECB;
		MFBCBGKKEDB = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(OHLPJHHCILH(ref oDMEJBFNMFA).BBIDCLOJABF());
	}

	[CompilerGenerated]
	internal static string OHLPJHHCILH(ref ODMEJBFNMFA P_0)
	{
		if (P_0.idx < P_0.argContent.Length)
		{
			return P_0.argContent[P_0.idx++];
		}
		return string.Empty;
	}
}
