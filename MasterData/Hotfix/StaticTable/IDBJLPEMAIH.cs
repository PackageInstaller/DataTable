using System.Runtime.CompilerServices;

public class IDBJLPEMAIH : HCJBDCOCNMO, IBPMOLAHDJH
{
	[CompilerGenerated]
	private uint ODJCGLKMGCG__BackingField;

	[CompilerGenerated]
	private bool MDLJECHHIDA__BackingField;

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

	public bool DNIDKIPNCOH
	{
		[CompilerGenerated]
		get
		{
			return MDLJECHHIDA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDLJECHHIDA__BackingField = value;
		}
	}

	public override void MHNDHHHNDFB(string[] AGPGLEMOGIM, int BELBFACBIAH)
	{
		base.MHNDHHHNDFB(AGPGLEMOGIM, BELBFACBIAH);
		DBGFKOCMNOA = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[1].BBIDCLOJABF());
		if (AGPGLEMOGIM.Length > 2)
		{
			DNIDKIPNCOH = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(AGPGLEMOGIM[2].BBIDCLOJABF()) == 1;
		}
	}

	public IDBJLPEMAIH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
