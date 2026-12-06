using System.Runtime.CompilerServices;

public class BPEKNADFHBE : OEKIFGPLMFM
{
	[CompilerGenerated]
	private readonly uint IEOHIIKCIMF__BackingField;

	public GKLICMGGPHN APPDBAJLLFG;

	[CompilerGenerated]
	private readonly bool OCPBIACJKEM__BackingField;

	public uint EHAIHBKAKML
	{
		[CompilerGenerated]
		get
		{
			return IEOHIIKCIMF__BackingField;
		}
	}

	public bool IANAEBLOOFD
	{
		[CompilerGenerated]
		get
		{
			return OCPBIACJKEM__BackingField;
		}
	}

	public BPEKNADFHBE(uint IEOKEGCGFNI, bool OKLEGBDCMAB = false)
	{
		IEOHIIKCIMF__BackingField = IEOKEGCGFNI;
		OCPBIACJKEM__BackingField = OKLEGBDCMAB;
	}

	public bool IFFPPDILBLP(NOIBENINIII DKCCIKDMMLJ)
	{
		GKLICMGGPHN gKLICMGGPHN = DMAIBPDOCDD.GAFFGBIKDFN.KJEDELDAEMA(EHAIHBKAKML, DKCCIKDMMLJ.GMFACDDDBBA?.PMNKNAAFMAO ?? 0);
		if (!IANAEBLOOFD && APPDBAJLLFG == GKLICMGGPHN.Hostile && (DKCCIKDMMLJ.HPMHAMDGPII?.JMPFMEIHELG?.HMJGALHBBFB("IsRoll") ?? false))
		{
			return false;
		}
		return gKLICMGGPHN == APPDBAJLLFG;
	}
}
