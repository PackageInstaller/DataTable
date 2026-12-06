using System.Runtime.CompilerServices;

public struct DIPCPDBNNKN : HAJKBPMKPKJ
{
	[CompilerGenerated]
	private uint MHMKNKEHHPN__BackingField;

	[CompilerGenerated]
	private long LJGJPMDEDDK__BackingField;

	public uint HFECNFHCGGM
	{
		[CompilerGenerated]
		get
		{
			return MHMKNKEHHPN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MHMKNKEHHPN__BackingField = value;
		}
	}

	public long FNGOADMKGKH
	{
		[CompilerGenerated]
		get
		{
			return LJGJPMDEDDK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LJGJPMDEDDK__BackingField = value;
		}
	}

	public DIPCPDBNNKN(uint KOKKEMABOMA, long FJLPDJOIEAI)
	{
		HFECNFHCGGM = KOKKEMABOMA;
		FNGOADMKGKH = FJLPDJOIEAI;
	}

	public bool AGLNCOHJFDO(NOIBENINIII GEEIOAEFEIG)
	{
		return true;
	}

	public void ANAKHIOHHFB(NOIBENINIII GEEIOAEFEIG)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(HFECNFHCGGM);
		if (dataById != null)
		{
			IKGIAKKDHIC iKGIAKKDHIC = GEEIOAEFEIG.HPMHAMDGPII.JMPFMEIHELG;
			switch (dataById.PAPJDGEPNMB)
			{
			case 301:
				iKGIAKKDHIC.HOFNHGOGACB("DoThrow", IMBDBDFDNLH: false);
				GEEIOAEFEIG.HPMHAMDGPII.FLFNHADCIIH?.IDLBIJPGCDD<DFMMBGHJKFD>()?.FLKHFKCODLD();
				iKGIAKKDHIC.HOFNHGOGACB("Throwing", IMBDBDFDNLH: false);
				break;
			case 303:
			case 313:
				iKGIAKKDHIC.HOFNHGOGACB("UseIteming", IMBDBDFDNLH: false);
				break;
			}
			iKGIAKKDHIC.KAIBLACOIOI("UseESItemUID", 0L);
			iKGIAKKDHIC.JLMFMPLFJFL("UseESItemId", 0);
		}
	}
}
