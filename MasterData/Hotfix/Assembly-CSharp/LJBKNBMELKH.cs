using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class LJBKNBMELKH : NNADPDJJFJG
{
	[CompilerGenerated]
	private bool NANJOAPJOKH__BackingField;

	public KKHMMCKCOCF BEKGOBLHILB = new KKHMMCKCOCF();

	[CompilerGenerated]
	private Dictionary<string, DNOAANNMJML> POLKEBGALAI__BackingField = new Dictionary<string, DNOAANNMJML>();

	public bool KJGAADCKHOB
	{
		[CompilerGenerated]
		get
		{
			return NANJOAPJOKH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NANJOAPJOKH__BackingField = value;
		}
	}

	public Dictionary<string, DNOAANNMJML> AGEGODMKJHL
	{
		[CompilerGenerated]
		get
		{
			return POLKEBGALAI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			POLKEBGALAI__BackingField = value;
		}
	}

	public bool CJDMAGMHBOA => BEKGOBLHILB != null;

	public bool MMNKGCFLOBN(string GCIJEDLMMLL, out DNOAANNMJML KJOPGNCHDOD)
	{
		KJOPGNCHDOD = null;
		if (AGEGODMKJHL.TryGetValue(GCIJEDLMMLL, out KJOPGNCHDOD))
		{
			KJOPGNCHDOD.JGALNFHNBFL(JGOBFFOHCHL.IMGJCKONECM);
			return true;
		}
		return false;
	}

	public virtual void FJMOMJDDCHG()
	{
		BEKGOBLHILB.FJMOMJDDCHG();
	}

	public virtual GLHPMIEFPGK FPHIBFGBKCO(string GCIJEDLMMLL)
	{
		if (!MMNKGCFLOBN(GCIJEDLMMLL, out var KJOPGNCHDOD))
		{
			return null;
		}
		return KJOPGNCHDOD.CEIKIMHNEAB();
	}

	public virtual void LOONLODCCEL(string GCIJEDLMMLL, int EGEDHKIHOBG, PIMHHLPOMLJ CBJNHMPKKCN)
	{
		if (MMNKGCFLOBN(GCIJEDLMMLL, out var KJOPGNCHDOD) && !KJOPGNCHDOD.HIMKIFNNACK(GCIJEDLMMLL).BHIFAJNJIPF(EGEDHKIHOBG, CBJNHMPKKCN))
		{
			GLHPMIEFPGK gLHPMIEFPGK = FPHIBFGBKCO(GCIJEDLMMLL);
			CBJNHMPKKCN.FKDDIOJKLCE = gLHPMIEFPGK.MCJDABPMAJE;
			CBJNHMPKKCN.HDCLAICCBGA = 0;
			CBJNHMPKKCN.DMCGBENIDPB = null;
		}
	}

	protected override void PLLKFFFOLML(bool BKKFILIGFIP)
	{
		ICGIBJMKKJL.HCACLDKOOCC("OnClearSub");
	}

	public virtual GLHPMIEFPGK HIMKIFNNACK(string GCIJEDLMMLL)
	{
		if (!MMNKGCFLOBN(GCIJEDLMMLL, out var KJOPGNCHDOD))
		{
			return null;
		}
		return KJOPGNCHDOD.HIMKIFNNACK(GCIJEDLMMLL);
	}

	public void IAMBLIHNIPH()
	{
		foreach (KeyValuePair<string, DNOAANNMJML> item in AGEGODMKJHL)
		{
			item.Value.GCOIBHGFMOC();
		}
	}

	public bool BLICJLIIIID(string GCIJEDLMMLL)
	{
		if (!AGEGODMKJHL.TryGetValue(GCIJEDLMMLL, out var value))
		{
			return false;
		}
		value.GCOIBHGFMOC();
		return true;
	}

	public virtual void FJCDOIPEDPA()
	{
		AGEGODMKJHL.Clear();
		if (BEKGOBLHILB.MMKKLNBDOOJ != null)
		{
			BEKGOBLHILB.MMKKLNBDOOJ.BHNMCKJEKOB.ForEach((PHBLMNHEHAD MDLJCPCEJCM) =>
			{
				MDLJCPCEJCM.ADLGKKFGFKD(AGEGODMKJHL);
			});
		}
	}

	[CompilerGenerated]
	private void ACFAIGMEGEB(PHBLMNHEHAD MDLJCPCEJCM)
	{
		MDLJCPCEJCM.ADLGKKFGFKD(AGEGODMKJHL);
	}
}
