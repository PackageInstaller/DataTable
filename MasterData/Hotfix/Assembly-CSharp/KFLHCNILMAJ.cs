using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class KFLHCNILMAJ : NNADPDJJFJG, KHAEOHBLLBD, PMDBIAKBPFN
{
	[CompilerGenerated]
	private readonly List<JCIAMGCFHOD> EOKFMHDIKIH__BackingField = new List<JCIAMGCFHOD>();

	[CompilerGenerated]
	private readonly List<JCIAMGCFHOD> JDEKOPMCIKC__BackingField = new List<JCIAMGCFHOD>();

	[CompilerGenerated]
	private bool DFPLDGHMBHB__BackingField;

	[CompilerGenerated]
	private JCIAMGCFHOD MLALNAIMBBK__BackingField;

	[CompilerGenerated]
	private bool CLGMOCFDACE__BackingField;

	public List<JCIAMGCFHOD> JKNJHLCKBDN
	{
		[CompilerGenerated]
		get
		{
			return EOKFMHDIKIH__BackingField;
		}
	}

	public List<JCIAMGCFHOD> KPBDPDEHCDM
	{
		[CompilerGenerated]
		get
		{
			return JDEKOPMCIKC__BackingField;
		}
	}

	public bool LNHBGBEAHIP => MOMJPJODJGC != null;

	public bool CLBCBMHCDLA
	{
		[CompilerGenerated]
		get
		{
			return DFPLDGHMBHB__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DFPLDGHMBHB__BackingField = value;
		}
	}

	public JCIAMGCFHOD MOMJPJODJGC
	{
		[CompilerGenerated]
		get
		{
			return MLALNAIMBBK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MLALNAIMBBK__BackingField = value;
		}
	}

	public bool OENFKGLOONJ
	{
		[CompilerGenerated]
		get
		{
			return CLGMOCFDACE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CLGMOCFDACE__BackingField = value;
		}
	}

	public int IMFMKLGPHBM => JKNJHLCKBDN.Count + KPBDPDEHCDM.Count;

	public void CKBOKHNDKOO(string NKBLLIDEIHL, string EFAOABPGIJN, DPNANFLDBLE GOLBJICPKEE, string OEGJLBAHNMI, float? MDLJCPCEJCM, float? JNMGEKPDOCF, GPHNGNDLJBD MBGNAOPMGKG)
	{
		JKNJHLCKBDN.Add(new JCIAMGCFHOD(NKBLLIDEIHL, EFAOABPGIJN, GOLBJICPKEE, OEGJLBAHNMI, MDLJCPCEJCM, JNMGEKPDOCF, MBGNAOPMGKG));
	}

	public virtual void MLOGMAKDOEA(JCIAMGCFHOD AEGBDPPNNHC)
	{
		MOMJPJODJGC = AEGBDPPNNHC;
		string kOOIMILBHOL = AEGBDPPNNHC.JEGNINLBILA;
		if (AEGBDPPNNHC.LDGIGHCJCIM != null)
		{
			AFCNKFAELJK.DDFILLABJKL.BDIIOPBHDKP(AEGBDPPNNHC.LDGIGHCJCIM);
		}
		JGOBFFOHCHL.JHADMKBKGBK.APOFDHCHOON.EDFINFOPFAK.PFOKFEEBKLJ(this);
		AFCNKFAELJK.LNHDEEGHNNJ.FEAEJGFCJAD.AKHINCPIMIJ(AEGBDPPNNHC);
		NIJCKENBIHJ();
		AFCNKFAELJK.EIDEFAGHKBK.BAECKMHJHKB.KMBPEBMHKDL.OAJEJHKOKOE(kOOIMILBHOL);
	}

	public void KBIEPEIGKDF()
	{
	}

	internal bool OADHMKJJIFN()
	{
		if (JKNJHLCKBDN.Count > 0 || KPBDPDEHCDM.Count > 0)
		{
			OENFKGLOONJ = true;
			JGOBFFOHCHL.JHADMKBKGBK.APOFDHCHOON.EDFINFOPFAK.CKJHCADFBGH(this);
			return true;
		}
		return false;
	}

	protected override void PLLKFFFOLML(bool BKKFILIGFIP)
	{
		NIJCKENBIHJ();
	}

	private void KMIICNKBMCB(JCIAMGCFHOD BBIDFCCAKMM)
	{
		ICGIBJMKKJL.HCACLDKOOCC("AddSpriteClickEvent");
	}

	public void Update()
	{
		if (OENFKGLOONJ)
		{
			JGOBFFOHCHL.JHADMKBKGBK.APOFDHCHOON.EDFINFOPFAK.MACKLIHMEHN(this);
		}
	}

	public void OEEGODMFDJM(string NKBLLIDEIHL, string LOFOELMBDBM, bool AJFKHBBCDIB, DPNANFLDBLE GOLBJICPKEE, GPHNGNDLJBD MBGNAOPMGKG)
	{
		JCIAMGCFHOD jCIAMGCFHOD = new JCIAMGCFHOD(NKBLLIDEIHL, LOFOELMBDBM, AJFKHBBCDIB, GOLBJICPKEE, MBGNAOPMGKG);
		KPBDPDEHCDM.Add(jCIAMGCFHOD);
		KMIICNKBMCB(jCIAMGCFHOD);
	}

	internal void CHDHEOKJIPI(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < JKNJHLCKBDN.Count)
		{
			MLOGMAKDOEA(JFDBEBMJNEE);
			return;
		}
		JFDBEBMJNEE -= JKNJHLCKBDN.Count;
		MLOGMAKDOEA(KPBDPDEHCDM.get_Item(JFDBEBMJNEE));
	}

	public void NIJCKENBIHJ()
	{
		MOMJPJODJGC = null;
		JKNJHLCKBDN.Clear();
		foreach (JCIAMGCFHOD item in KPBDPDEHCDM)
		{
			_ = item;
		}
		KPBDPDEHCDM.Clear();
		CLBCBMHCDLA = false;
		OENFKGLOONJ = false;
		JGOBFFOHCHL.JHADMKBKGBK.APOFDHCHOON.EDFINFOPFAK.OOIGDCBFJMF(this);
	}

	public virtual void MLOGMAKDOEA(int JFDBEBMJNEE)
	{
		MLOGMAKDOEA(JKNJHLCKBDN.get_Item(JFDBEBMJNEE));
	}

	public void FJCKNDEFDKB()
	{
		MOMJPJODJGC = null;
		CLBCBMHCDLA = true;
		JGOBFFOHCHL.JHADMKBKGBK.APOFDHCHOON.EDFINFOPFAK.ALDBFKINOCC(this);
	}
}
