using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

internal class IGMGFHGCMGI : AGJJAJMOEEO, ADBLGNPIBCJ
{
	public Dictionary<uint, uint> IPFBAEAFCJJ = new Dictionary<uint, uint>();

	public Dictionary<uint, uint> PBHFCLDDKMO = new Dictionary<uint, uint>();

	[CompilerGenerated]
	private Unique JDDILCMEMAJ__BackingField;

	public Unique CHOJAILHNIJ
	{
		[CompilerGenerated]
		get
		{
			return JDDILCMEMAJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JDDILCMEMAJ__BackingField = value;
		}
	}

	public NFIDLHBKOGO DNEGLBFCGFJ(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new NFIDLHBKOGO
		{
			IPFBAEAFCJJ = MLJAAIOBKGA.LCFLIKEAFNJ(IPFBAEAFCJJ),
			PBHFCLDDKMO = MLJAAIOBKGA.LCFLIKEAFNJ(PBHFCLDDKMO),
			CHOJAILHNIJ = CHOJAILHNIJ
		};
	}

	public void NIJCKENBIHJ()
	{
		IPFBAEAFCJJ.Clear();
		PBHFCLDDKMO.Clear();
	}

	public void MAAPGNPAKKK(APDBLHDCDNG FOKABPCGHLP)
	{
		List<uint> PLDNADKNAIA = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		PLDNADKNAIA.Clear();
		APDBLHDCDNG.MEALLOHBPHE(FOKABPCGHLP.NFFKJPBFJEF, ref PLDNADKNAIA);
		foreach (uint item in PLDNADKNAIA)
		{
			if (PBHFCLDDKMO.TryGetValue(item, out var value))
			{
				PBHFCLDDKMO.set_Item(item, value + 1);
			}
			else
			{
				PBHFCLDDKMO.set_Item(item, 1u);
			}
		}
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(PLDNADKNAIA);
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, DNEGLBFCGFJ(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public void OBFMNGPKLEG(APDBLHDCDNG FOKABPCGHLP)
	{
		List<uint> PLDNADKNAIA = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		PLDNADKNAIA.Clear();
		APDBLHDCDNG.MEALLOHBPHE(FOKABPCGHLP.NFFKJPBFJEF, ref PLDNADKNAIA);
		foreach (uint item in PLDNADKNAIA)
		{
			if (IPFBAEAFCJJ.TryGetValue(item, out var value))
			{
				IPFBAEAFCJJ.set_Item(item, value + 1);
			}
			else
			{
				IPFBAEAFCJJ.set_Item(item, 1u);
			}
		}
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(PLDNADKNAIA);
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, uint>, uint, uint>(IPFBAEAFCJJ);
		IPFBAEAFCJJ = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<uint, uint>, uint, uint>(PBHFCLDDKMO);
		PBHFCLDDKMO = null;
		CHOJAILHNIJ = default;
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<NFIDLHBKOGO>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	protected void KDDHKNKGMEJ(in NFIDLHBKOGO NBOCMGLJBEL, EEOOCJKKFLF MLJAAIOBKGA)
	{
		Dictionary<uint, uint> iPFBAEAFCJJ = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, uint>, uint, uint>(NBOCMGLJBEL.IPFBAEAFCJJ);
		IPFBAEAFCJJ = iPFBAEAFCJJ;
		Dictionary<uint, uint> pBHFCLDDKMO = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<uint, uint>, uint, uint>(NBOCMGLJBEL.PBHFCLDDKMO);
		PBHFCLDDKMO = pBHFCLDDKMO;
		CHOJAILHNIJ = NBOCMGLJBEL.CHOJAILHNIJ;
	}
}
