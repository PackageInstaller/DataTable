using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class PMMFAIINCKA
{
	public uint NDHCKLMGDFE;

	public bool KPMECCMIGIL;

	public uint OEFNKPKFFMP;

	[CompilerGenerated]
	private uint JECBHIIKGKE__BackingField;

	public List<NGJIKMCBPIH> FJCHDAIKFMB = new List<NGJIKMCBPIH>();

	public ADHMLAMILPN GOGIDFIJBCL = new ADHMLAMILPN();

	private uint PPEBKAFJDFJ;

	[CompilerGenerated]
	private List<BIHDMNOFBBL> CENAEIPBCBN__BackingField = new List<BIHDMNOFBBL>();

	[CompilerGenerated]
	private List<FBLHJKBNBMI> MDINLKPAMMH__BackingField = new List<FBLHJKBNBMI>();

	[CompilerGenerated]
	private GMKIIEDDCNG PGIDDEBEJAE__BackingField = new GMKIIEDDCNG();

	public uint ILMMMDOBPKP
	{
		[CompilerGenerated]
		get
		{
			return JECBHIIKGKE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JECBHIIKGKE__BackingField = value;
		}
	}

	public uint CMDKCAEIIAG => PPEBKAFJDFJ;

	public List<BIHDMNOFBBL> KDPEJODNFKB
	{
		[CompilerGenerated]
		get
		{
			return CENAEIPBCBN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CENAEIPBCBN__BackingField = value;
		}
	}

	public List<FBLHJKBNBMI> HBIMIOOGKMF
	{
		[CompilerGenerated]
		get
		{
			return MDINLKPAMMH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MDINLKPAMMH__BackingField = value;
		}
	}

	public GMKIIEDDCNG PEBAKJLPLMN
	{
		[CompilerGenerated]
		get
		{
			return PGIDDEBEJAE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PGIDDEBEJAE__BackingField = value;
		}
	}

	public void ECMMGEDOHFG(IList<uint> MJBCLIGOCKL)
	{
		for (int i = 0; i < MJBCLIGOCKL.Count; i++)
		{
			uint num = MJBCLIGOCKL.get_Item(i);
			NGJIKMCBPIH nGJIKMCBPIH = null;
			for (int j = 0; j < FJCHDAIKFMB.Count; j++)
			{
				if (FJCHDAIKFMB.get_Item(j).OMPKIALFHKL == num)
				{
					nGJIKMCBPIH = FJCHDAIKFMB.get_Item(j);
					break;
				}
			}
			if (nGJIKMCBPIH == null)
			{
				nGJIKMCBPIH = new NGJIKMCBPIH
				{
					OMPKIALFHKL = num
				};
				FJCHDAIKFMB.Add(nGJIKMCBPIH);
			}
			nGJIKMCBPIH.BFNMHCFDELN = PHECHOFHFIP.InFight;
		}
	}

	public void IHHACOKBHHE(uint NMOPJKGDDCN)
	{
		ILMMMDOBPKP = NMOPJKGDDCN;
		OAHPCCIACKP oAHPCCIACKP = EFBEMALADAI.PCJPNIIKGPP(NMOPJKGDDCN);
		if (oAHPCCIACKP != null && oAHPCCIACKP.GDNCJEDPLIB != 0)
		{
			PEBAKJLPLMN.EFFBLGGDFFH();
		}
	}

	public void JEOGIHHKEBJ()
	{
		PPEBKAFJDFJ = 0u;
	}

	public void BINNOKPLGIB(LHPPKDFDOLP GLJCEGGBFHC)
	{
		NDHCKLMGDFE = GLJCEGGBFHC.GNFCOGGNDKE.PBKHAEPHDDN;
		OEFNKPKFFMP = GLJCEGGBFHC.GNFCOGGNDKE.KPOOEKKGNAI;
		KPMECCMIGIL = GLJCEGGBFHC.GNFCOGGNDKE.KPMECCMIGIL;
		ILMMMDOBPKP = GLJCEGGBFHC.GNFCOGGNDKE.ILMMMDOBPKP;
		PEBAKJLPLMN.IKJCKCDNDAK(GLJCEGGBFHC);
		foreach (KeyValuePair<uint, EDHAHGGNAJJ> item in GLJCEGGBFHC.ICACDIOPCIC)
		{
			if (item.Value.ODCAKLPHLEK != 0)
			{
				PPEBKAFJDFJ = item.Value.ODCAKLPHLEK;
			}
		}
		if (GLJCEGGBFHC.GNFCOGGNDKE.PNLADPIGIOP.FOKLLOPJJGI != 0)
		{
			PPEBKAFJDFJ = GLJCEGGBFHC.GNFCOGGNDKE.PNLADPIGIOP.FOKLLOPJJGI;
		}
		FJCHDAIKFMB.Clear();
		for (int i = 0; i < GLJCEGGBFHC.GNFCOGGNDKE.IGNBDMDNAJI.Count; i++)
		{
			FJCHDAIKFMB.Add(new NGJIKMCBPIH
			{
				OMPKIALFHKL = GLJCEGGBFHC.GNFCOGGNDKE.IGNBDMDNAJI[i],
				BFNMHCFDELN = PHECHOFHFIP.Repair
			});
		}
		foreach (KeyValuePair<uint, EDHAHGGNAJJ> item2 in GLJCEGGBFHC.ICACDIOPCIC)
		{
			ECMMGEDOHFG(item2.Value.NNLNCDFHMCM);
		}
		GOGIDFIJBCL.NIJCKENBIHJ();
		if (GLJCEGGBFHC.GNFCOGGNDKE.CHBHOPHEGHL)
		{
			GOGIDFIJBCL.HOBJOPKIAIN(GLJCEGGBFHC.GNFCOGGNDKE.JPKGADFIJAC);
		}
		foreach (KeyValuePair<uint, uint> item3 in GLJCEGGBFHC.GNFCOGGNDKE.CDLGLPAMBLK)
		{
			GOGIDFIJBCL.EDGAGMMGNMH(item3.Key, item3.Value);
		}
		foreach (KeyValuePair<uint, uint> item4 in GLJCEGGBFHC.GNFCOGGNDKE.FCFNMMLHOJA)
		{
			GOGIDFIJBCL.LDGGCLIKJKL(item4.Key, item4.Value);
		}
		KDPEJODNFKB.Clear();
		KDPEJODNFKB.AddRange(GLJCEGGBFHC.GNFCOGGNDKE.FOHJPDNNJKH);
		HBIMIOOGKMF.Clear();
		HBIMIOOGKMF.AddRange(GLJCEGGBFHC.GNFCOGGNDKE.JOFEJCEFCDA);
	}
}
