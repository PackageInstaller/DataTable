using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class KCNPOLDKKPG : OJGDKOKJOID
{
	private List<CCDCOAOOJIJ> AOGBMGGOBJC;

	[CompilerGenerated]
	private HKGPJAKNMDP NIBGIGENKMN__BackingField;

	[CompilerGenerated]
	private HCMEGELGGDA HJECIPAHCOM__BackingField;

	private bool BLPEHPKKMIE;

	public override bool GHMDAAPAMHM => true;

	public HKGPJAKNMDP KADBKPMPEMA
	{
		[CompilerGenerated]
		get
		{
			return NIBGIGENKMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NIBGIGENKMN__BackingField = value;
		}
	}

	public HCMEGELGGDA KKGEHCPMFDC
	{
		[CompilerGenerated]
		get
		{
			return HJECIPAHCOM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HJECIPAHCOM__BackingField = value;
		}
	}

	public void EPGEPDLMJGE(CCDCOAOOJIJ EKKHGACDHMG)
	{
		AOGBMGGOBJC.Add(EKKHGACDHMG);
		BAKFHMJIJCA(EKKHGACDHMG);
	}

	public override void HOBJOPKIAIN(bool JEOCDBIGPGD)
	{
		base.HOBJOPKIAIN(JEOCDBIGPGD);
		if (AOGBMGGOBJC != null)
		{
			AOGBMGGOBJC.Clear();
			global::CBJBMMNFNCJ<List<CCDCOAOOJIJ>>.ReleaseGlobal(AOGBMGGOBJC);
			AOGBMGGOBJC = null;
		}
	}

	public void DEOLKPJOOIJ()
	{
		if (BLPEHPKKMIE)
		{
			return;
		}
		BLPEHPKKMIE = true;
		foreach (CCDCOAOOJIJ item in AOGBMGGOBJC)
		{
			if (item != LEBCNGIAOLE)
			{
				item.MHIOJJOMPLN();
			}
		}
		if (LEBCNGIAOLE != null)
		{
			CHOJAILHNIJ.KOPOLCBDIDH.AHADLAPOJFA(LEBCNGIAOLE);
		}
	}

	public KCNPOLDKKPG(HCMEGELGGDA PLKKMOJMPPO, HCMEGELGGDA IEELGIJIDAL, HKGPJAKNMDP NBPCJJMAGEI)
		: base(PLKKMOJMPPO, 0L)
	{
		KKGEHCPMFDC = IEELGIJIDAL;
		KADBKPMPEMA = NBPCJJMAGEI;
		AOGBMGGOBJC = global::CBJBMMNFNCJ<List<CCDCOAOOJIJ>>.BPNNBLKPKGL();
		AOGBMGGOBJC.Clear();
	}
}
