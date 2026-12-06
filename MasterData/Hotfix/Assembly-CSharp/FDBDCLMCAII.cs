using System.Runtime.CompilerServices;

public struct FDBDCLMCAII : HAJKBPMKPKJ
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

	public void ANAKHIOHHFB(NOIBENINIII GEEIOAEFEIG)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(HFECNFHCGGM);
		if (dataById == null)
		{
			return;
		}
		IKGIAKKDHIC iKGIAKKDHIC = GEEIOAEFEIG.HPMHAMDGPII.JMPFMEIHELG;
		switch (dataById.PAPJDGEPNMB)
		{
		case 301:
		{
			LFOEDDOIEMJ lFOEDDOIEMJ = GEEIOAEFEIG.HPMHAMDGPII.EKECCBHMBDD?.DAKHGPKNHDI(MLOPDAPGEGH.Throw);
			if (lFOEDDOIEMJ != null && (lFOEDDOIEMJ.NCKFOIBOKLB() || (lFOEDDOIEMJ.JMPMDLNJKKJ() && !iKGIAKKDHIC.HMJGALHBBFB("Throwing"))))
			{
				lFOEDDOIEMJ.DEOLKPJOOIJ();
			}
			iKGIAKKDHIC.HOFNHGOGACB("Throwing", IMBDBDFDNLH: true);
			GEEIOAEFEIG.HPMHAMDGPII.ANOOCIEGCIG(DCDDNHJIFOI.Throw);
			break;
		}
		case 303:
		case 313:
			iKGIAKKDHIC.HOFNHGOGACB("UseIteming", IMBDBDFDNLH: true);
			GEEIOAEFEIG.HPMHAMDGPII.ANOOCIEGCIG(DCDDNHJIFOI.UseItem);
			break;
		}
		iKGIAKKDHIC.KAIBLACOIOI("UseESItemUID", FNGOADMKGKH);
		iKGIAKKDHIC.JLMFMPLFJFL("UseESItemId", (int)HFECNFHCGGM);
	}

	public FDBDCLMCAII(uint KOKKEMABOMA, long FJLPDJOIEAI)
	{
		HFECNFHCGGM = KOKKEMABOMA;
		FNGOADMKGKH = FJLPDJOIEAI;
	}

	public bool AGLNCOHJFDO(NOIBENINIII GEEIOAEFEIG)
	{
		return DJMECBGJPOA(GEEIOAEFEIG, HFECNFHCGGM);
	}

	public static bool DJMECBGJPOA(NOIBENINIII GEEIOAEFEIG, uint KOKKEMABOMA)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(KOKKEMABOMA);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.PAPJDGEPNMB != 301 && dataById.PAPJDGEPNMB != 303 && dataById.PAPJDGEPNMB != 313)
		{
			return true;
		}
		AIIIDGEAPCF aIIIDGEAPCF = GEEIOAEFEIG.HPMHAMDGPII?.EKECCBHMBDD;
		if (aIIIDGEAPCF == null)
		{
			return true;
		}
		NHMIALIMBEH nJLELAOLJLP = NHMIALIMBEH.UseItem;
		if (dataById.PAPJDGEPNMB == 301)
		{
			nJLELAOLJLP = NHMIALIMBEH.Throw;
		}
		return aIIIDGEAPCF.FENLMHJFDPP(nJLELAOLJLP);
	}
}
