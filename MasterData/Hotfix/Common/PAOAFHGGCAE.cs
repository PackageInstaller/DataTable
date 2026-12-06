using System.Runtime.CompilerServices;
using GF2.FixedMath;

public class PAOAFHGGCAE : MHENBDMLMAE
{
	[CompilerGenerated]
	private PHIKKEPADGA CPPHBGHLJKK__BackingField;

	private fix64 DHGMFPJDFNG;

	public NCNLJOAEJGK ACMIPPJGMKE;

	[CompilerGenerated]
	private bool MNIPADOLJAG__BackingField;

	[CompilerGenerated]
	private EKCFANBOHEA OHGPKDFLEHJ__BackingField;

	[CompilerGenerated]
	private int ALNIKPMLNAB__BackingField;

	[CompilerGenerated]
	private int FOOGCGNBABD__BackingField;

	[CompilerGenerated]
	private uint KKCEJGHPCMK__BackingField;

	[CompilerGenerated]
	private bool PJMDEKOANMI__BackingField;

	public PHIKKEPADGA NLNIOFKGBOH
	{
		[CompilerGenerated]
		get
		{
			return CPPHBGHLJKK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CPPHBGHLJKK__BackingField = value;
		}
	}

	public bool FDCDOMFOPHL
	{
		[CompilerGenerated]
		get
		{
			return MNIPADOLJAG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MNIPADOLJAG__BackingField = value;
		}
	}

	public EKCFANBOHEA LAPMFNNLGFA
	{
		[CompilerGenerated]
		get
		{
			return OHGPKDFLEHJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OHGPKDFLEHJ__BackingField = value;
		}
	}

	public int NCCGAEHODFF
	{
		[CompilerGenerated]
		get
		{
			return ALNIKPMLNAB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ALNIKPMLNAB__BackingField = value;
		}
	}

	public int DFKBPOAPFPG
	{
		[CompilerGenerated]
		get
		{
			return FOOGCGNBABD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FOOGCGNBABD__BackingField = value;
		}
	}

	public uint LMNMFPMKKPH
	{
		[CompilerGenerated]
		get
		{
			return KKCEJGHPCMK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KKCEJGHPCMK__BackingField = value;
		}
	}

	public bool CKLDEEMEOLH
	{
		[CompilerGenerated]
		get
		{
			return PJMDEKOANMI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PJMDEKOANMI__BackingField = value;
		}
	}

	public void Clear()
	{
		NLNIOFKGBOH = PHIKKEPADGA.eLeft;
		DHGMFPJDFNG = fix64.MEKONCAOKFG(0);
		ACMIPPJGMKE = null;
		FDCDOMFOPHL = false;
		LAPMFNNLGFA = null;
		NCCGAEHODFF = 0;
		DFKBPOAPFPG = 0;
		LMNMFPMKKPH = 0u;
		CKLDEEMEOLH = false;
	}

	public bool KNCEPGPLLFE(StageSide JHFANBOIACB, PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD)
	{
		if (ACMIPPJGMKE == null)
		{
			return false;
		}
		LAPMFNNLGFA = FJFPBNGMIDK.HAEOBEIODIK(IODBNOAGLBD, MCFCFONAKIL, ACMIPPJGMKE, NLNIOFKGBOH);
		if (LAPMFNNLGFA == null)
		{
			return false;
		}
		if (LAPMFNNLGFA.HPMLIOLJFFH == StageSide.NAN || LAPMFNNLGFA.MAGLNDLMBOE == IHKGAMHKODE.All || FEIGEFKHBMM.KNHLHBEEDKK(LAPMFNNLGFA.HPMLIOLJFFH, JHFANBOIACB))
		{
			FDCDOMFOPHL = false;
			HNBPNAEGPEP[] array = LAPMFNNLGFA.LLKEKCFKIME;
			for (int i = 0; i < array.Length; i++)
			{
				HNBPNAEGPEP hNBPNAEGPEP = array[i];
				if (hNBPNAEGPEP.BMIIGAFHLBN != 0)
				{
					NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.EFNOKNLJFLE(hNBPNAEGPEP.BMIIGAFHLBN);
					FDCDOMFOPHL |= nCNLJOAEJGK.BEKHOLNEJPB;
				}
			}
			return true;
		}
		return false;
	}

	public int MBFBNNBHDFC()
	{
		if (fix64.GJFPPBMKEJA(DHGMFPJDFNG, fix64.MEKONCAOKFG(90)))
		{
			NCCGAEHODFF = LAPMFNNLGFA.FKLDGHHHCGD;
		}
		else
		{
			NCCGAEHODFF = 0;
		}
		return NCCGAEHODFF;
	}

	public int IOAHBFCLDLM()
	{
		if (fix64.GJFPPBMKEJA(DHGMFPJDFNG, fix64.MEKONCAOKFG(90)))
		{
			DFKBPOAPFPG = LAPMFNNLGFA.DEEMCNEINFB;
		}
		else
		{
			DFKBPOAPFPG = 0;
		}
		return DFKBPOAPFPG;
	}

	public void PKBKGFGNFBL(NCNLJOAEJGK ACMIPPJGMKE, PHIKKEPADGA MAFGBGEHLBJ, fix64 DHGMFPJDFNG)
	{
		this.ACMIPPJGMKE = ACMIPPJGMKE;
		NLNIOFKGBOH = MAFGBGEHLBJ;
		this.DHGMFPJDFNG = DHGMFPJDFNG;
	}

	public PAOAFHGGCAE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}
}
