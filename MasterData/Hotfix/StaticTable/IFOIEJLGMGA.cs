using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public sealed class IFOIEJLGMGA : HCJBDCOCNMO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct BKAJCEFLHEM
	{
		public int idx;

		public string[] argContent;
	}

	public int BJHIGAPDGBP;

	public PFOKKIECJCM IILPPJKCLIO;

	public IFOIEJLGMGA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	[CompilerGenerated]
	internal static string BBPKJFFHKLB(ref BKAJCEFLHEM P_0)
	{
		if (P_0.idx < P_0.argContent.Length)
		{
			return P_0.argContent[P_0.idx++];
		}
		return string.Empty;
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		BKAJCEFLHEM bKAJCEFLHEM = default;
		bKAJCEFLHEM.argContent = AGPGLEMOGIM;
		base.MHNDHHHNDFB(bKAJCEFLHEM.argContent, BELBFACBIAH);
		bKAJCEFLHEM.idx = 1;
		BJHIGAPDGBP = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(BBPKJFFHKLB(ref bKAJCEFLHEM).BBIDCLOJABF());
		IILPPJKCLIO = new PFOKKIECJCM(BBPKJFFHKLB(ref bKAJCEFLHEM));
	}
}
