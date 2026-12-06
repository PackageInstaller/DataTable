using System;
using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

public struct AKMOPIFGKBB : IEquatable<AKMOPIFGKBB>
{
	public static readonly AKMOPIFGKBB KCACOICILOO;

	public short MNNOAONIJNO;

	public short CNJJHEBKPMG;

	public bool OAHGCLNBDLL;

	[CompilerGenerated]
	private KJJGJOKJEMG GGIBMDEDJKI__BackingField;

	[CompilerGenerated]
	private long EEHILFMHHOH__BackingField;

	public KJJGJOKJEMG NLCEOGLCJCH
	{
		[CompilerGenerated]
		get
		{
			return GGIBMDEDJKI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGIBMDEDJKI__BackingField = value;
		}
	}

	public long BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public Unique LHDLJFHBFHA
	{
		get
		{
			if (KJJGJOKJEMG.eGrid != NLCEOGLCJCH)
			{
				return new Unique(BJHIGAPDGBP);
			}
			return default;
		}
	}

	public AKMOPIFGKBB(long IHCHOJFOAAJ, KJJGJOKJEMG PAPJDGEPNMB)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		NLCEOGLCJCH = PAPJDGEPNMB;
		MNNOAONIJNO = 0;
		CNJJHEBKPMG = 0;
		OAHGCLNBDLL = false;
	}

	[SpecialName]
	public static bool DPCKPIFHMEG(AKMOPIFGKBB MDANKFBCFDK, AKMOPIFGKBB KOKKONFAHHP)
	{
		return MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	public AKMOPIFGKBB(uint JCMPGFFGENB)
	{
		BJHIGAPDGBP = JCMPGFFGENB;
		NLCEOGLCJCH = KJJGJOKJEMG.eGrid;
		MNNOAONIJNO = 0;
		CNJJHEBKPMG = 0;
		OAHGCLNBDLL = false;
	}

	public AKMOPIFGKBB(AKMOPIFGKBB IEELGIJIDAL)
	{
		BJHIGAPDGBP = IEELGIJIDAL.BJHIGAPDGBP;
		NLCEOGLCJCH = IEELGIJIDAL.NLCEOGLCJCH;
		MNNOAONIJNO = 0;
		CNJJHEBKPMG = 0;
		OAHGCLNBDLL = false;
	}

	public AKMOPIFGKBB(NCNLJOAEJGK JCMPGFFGENB)
	{
		BJHIGAPDGBP = JCMPGFFGENB.GPNEDNDNELJ;
		NLCEOGLCJCH = KJJGJOKJEMG.eGrid;
		MNNOAONIJNO = 0;
		CNJJHEBKPMG = 0;
		OAHGCLNBDLL = false;
	}

	public AKMOPIFGKBB(uint IHCHOJFOAAJ, KJJGJOKJEMG PAPJDGEPNMB)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		NLCEOGLCJCH = PAPJDGEPNMB;
		MNNOAONIJNO = 0;
		CNJJHEBKPMG = 0;
		OAHGCLNBDLL = false;
	}

	public JMIFFHFICEO OGHJFKPJBAB()
	{
		JMIFFHFICEO jMIFFHFICEO = IBMHFMDHBAK.MLAFBGPFEHJ<JMIFFHFICEO>();
		jMIFFHFICEO.GPNEDNDNELJ = BJHIGAPDGBP;
		jMIFFHFICEO.NLCEOGLCJCH = (int)NLCEOGLCJCH;
		return jMIFFHFICEO;
	}

	public AKMOPIFGKBB(Unique BBNGPCPJHGC)
	{
		BJHIGAPDGBP = BBNGPCPJHGC.ID;
		switch ((FEEBKCEFLHH)BBNGPCPJHGC.Type)
		{
		case FEEBKCEFLHH.eMagicField:
			NLCEOGLCJCH = KJJGJOKJEMG.eMagicField;
			break;
		case FEEBKCEFLHH.eBodyPart:
			NLCEOGLCJCH = KJJGJOKJEMG.eBodyPart;
			break;
		case FEEBKCEFLHH.eGridCover:
			NLCEOGLCJCH = KJJGJOKJEMG.eGridCover;
			break;
		case FEEBKCEFLHH.Grid:
			NLCEOGLCJCH = KJJGJOKJEMG.eGrid;
			break;
		default:
			NLCEOGLCJCH = KJJGJOKJEMG.eRole;
			break;
		}
		MNNOAONIJNO = 0;
		CNJJHEBKPMG = 0;
		OAHGCLNBDLL = false;
	}

	public AKMOPIFGKBB(JGLEJONPJJG CDFCGNJLAGK)
	{
		BJHIGAPDGBP = CDFCGNJLAGK.GPNEDNDNELJ;
		switch (CDFCGNJLAGK.NLCEOGLCJCH)
		{
		case FEEBKCEFLHH.eMagicField:
			NLCEOGLCJCH = KJJGJOKJEMG.eMagicField;
			break;
		case FEEBKCEFLHH.eBodyPart:
			NLCEOGLCJCH = KJJGJOKJEMG.eBodyPart;
			break;
		case FEEBKCEFLHH.eGridCover:
		case FEEBKCEFLHH.eHighLand:
			NLCEOGLCJCH = KJJGJOKJEMG.eGridCover;
			break;
		default:
			NLCEOGLCJCH = KJJGJOKJEMG.eRole;
			break;
		}
		MNNOAONIJNO = 0;
		CNJJHEBKPMG = 0;
		OAHGCLNBDLL = false;
	}

	public bool Equals(AKMOPIFGKBB FAGMGGJEEDO)
	{
		if (NLCEOGLCJCH == FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return BJHIGAPDGBP == FAGMGGJEEDO.BJHIGAPDGBP;
		}
		return false;
	}

	public bool ACICCCDGLIF()
	{
		if (BJHIGAPDGBP == 0L)
		{
			return NLCEOGLCJCH == KJJGJOKJEMG.eNone;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((int)NLCEOGLCJCH * 397) ^ BJHIGAPDGBP.GetHashCode();
	}

	public AKMOPIFGKBB(Unique IHCHOJFOAAJ, KJJGJOKJEMG PAPJDGEPNMB)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ.ID;
		NLCEOGLCJCH = PAPJDGEPNMB;
		MNNOAONIJNO = 0;
		CNJJHEBKPMG = 0;
		OAHGCLNBDLL = false;
	}

	static AKMOPIFGKBB()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public override string ToString()
	{
		if (NLCEOGLCJCH == KJJGJOKJEMG.eGrid)
		{
			return string.Format("{0}: {1}, {2}: {3} ({4},{5})", "Type", NLCEOGLCJCH, "Id", BJHIGAPDGBP, OEOECJDKKGM.PNLPOAPCPPF((uint)BJHIGAPDGBP).ToString(), OEOECJDKKGM.MGPCLHCKCHA((uint)BJHIGAPDGBP).ToString());
		}
		return string.Format("{0}: {1}, {2}: {3} {4}: {5},", "Type", NLCEOGLCJCH, "Unique", LHDLJFHBFHA.ToString(), "Id", BJHIGAPDGBP);
	}

	public bool PMNBAHFIOLA()
	{
		KJJGJOKJEMG kJJGJOKJEMG = NLCEOGLCJCH;
		if (kJJGJOKJEMG == KJJGJOKJEMG.eRole || kJJGJOKJEMG == KJJGJOKJEMG.eBodyPart)
		{
			return true;
		}
		return false;
	}

	[SpecialName]
	public static bool IBNIKKECHNI(AKMOPIFGKBB MDANKFBCFDK, AKMOPIFGKBB KOKKONFAHHP)
	{
		return !MDANKFBCFDK.Equals(KOKKONFAHHP);
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is AKMOPIFGKBB fAGMGGJEEDO)
		{
			return Equals(fAGMGGJEEDO);
		}
		return false;
	}
}
