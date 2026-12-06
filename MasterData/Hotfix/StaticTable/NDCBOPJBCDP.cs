using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public class NDCBOPJBCDP : HCJBDCOCNMO, IBPMOLAHDJH
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct BPKOGNAEFFB
	{
		public int idx;

		public string[] argContent;
	}

	[CompilerGenerated]
	private uint ODJCGLKMGCG__BackingField;

	public bool ODLAFFGJOOM;

	public uint DBGFKOCMNOA
	{
		[CompilerGenerated]
		get
		{
			return ODJCGLKMGCG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ODJCGLKMGCG__BackingField = value;
		}
	}

	[CompilerGenerated]
	internal static string BAMHBJMOFJF(ref BPKOGNAEFFB P_0)
	{
		if (P_0.idx < P_0.argContent.Length)
		{
			return P_0.argContent[P_0.idx++];
		}
		return string.Empty;
	}

	public NDCBOPJBCDP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		BPKOGNAEFFB bPKOGNAEFFB = default;
		bPKOGNAEFFB.argContent = AGPGLEMOGIM;
		bPKOGNAEFFB.idx = 1;
		base.MHNDHHHNDFB(bPKOGNAEFFB.argContent, BELBFACBIAH);
		DBGFKOCMNOA = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(BAMHBJMOFJF(ref bPKOGNAEFFB).BBIDCLOJABF());
		ODLAFFGJOOM = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(BAMHBJMOFJF(ref bPKOGNAEFFB).BBIDCLOJABF());
	}
}
