using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class MPICGLMMMLC
{
	private static readonly IReadOnlyList<KHFBEKOEODF> DALCHIKNJDN = new List<KHFBEKOEODF>(0);

	private readonly List<uint> FFHJBMNEKOA = new List<uint>(2);

	[CompilerGenerated]
	private readonly uint BNIOLDMCNPP__BackingField;

	[CompilerGenerated]
	private readonly FNJFJGIKAEC MPMDEBIDEFG__BackingField;

	[CompilerGenerated]
	private readonly uint POPGFPMKMHE__BackingField;

	[CompilerGenerated]
	private readonly uint MBGNEPDBPAC__BackingField;

	[CompilerGenerated]
	private readonly JAGJGACFPKE HFAOPKBADHC__BackingField;

	[CompilerGenerated]
	private readonly IReadOnlyList<KHFBEKOEODF> DEFEKNJBPPH__BackingField;

	[CompilerGenerated]
	private uint MKLKFNGHAPH__BackingField;

	public uint EGMMPPMFOHG
	{
		[CompilerGenerated]
		get
		{
			return BNIOLDMCNPP__BackingField;
		}
	}

	public FNJFJGIKAEC ANIDKGANJNI
	{
		[CompilerGenerated]
		get
		{
			return MPMDEBIDEFG__BackingField;
		}
	}

	public uint HPCDKENPEDD
	{
		[CompilerGenerated]
		get
		{
			return POPGFPMKMHE__BackingField;
		}
	}

	public uint CNODBLJNBLM
	{
		[CompilerGenerated]
		get
		{
			return MBGNEPDBPAC__BackingField;
		}
	}

	public JAGJGACFPKE BHJJHABHLIL
	{
		[CompilerGenerated]
		get
		{
			return HFAOPKBADHC__BackingField;
		}
	}

	public IReadOnlyList<KHFBEKOEODF> CKKNAPJFDPD
	{
		[CompilerGenerated]
		get
		{
			return DEFEKNJBPPH__BackingField;
		}
	}

	public int LPFHOLFIGME => FFHJBMNEKOA.Count;

	public uint AOIHOHFFDLN
	{
		[CompilerGenerated]
		get
		{
			return MKLKFNGHAPH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MKLKFNGHAPH__BackingField = value;
		}
	}

	public bool EHJGAPBOJEL(uint OHIEAEDCIGB)
	{
		if (AOIHOHFFDLN != 0)
		{
			return ACICDLHOIDK.MGKENBOMABJ(OHIEAEDCIGB, AOIHOHFFDLN);
		}
		return false;
	}

	public MPICGLMMMLC(uint EBIKBKEKOHI, FNJFJGIKAEC CKALBFGLGDL, uint LHGLPOPJFJC, uint LLBNCAFJALA, JAGJGACFPKE MGECHKNIMJO, IReadOnlyList<KHFBEKOEODF> ODPBLBNLBFA)
	{
		BNIOLDMCNPP__BackingField = EBIKBKEKOHI;
		MPMDEBIDEFG__BackingField = CKALBFGLGDL;
		POPGFPMKMHE__BackingField = LHGLPOPJFJC;
		MBGNEPDBPAC__BackingField = LLBNCAFJALA;
		HFAOPKBADHC__BackingField = MGECHKNIMJO;
		DEFEKNJBPPH__BackingField = ODPBLBNLBFA ?? DALCHIKNJDN;
	}

	public void FMDJFGFMLAB(uint OHIEAEDCIGB)
	{
		FFHJBMNEKOA.Add(OHIEAEDCIGB + ACICDLHOIDK.DILHPBGPPMH((long)HPCDKENPEDD * 1000L));
		AOIHOHFFDLN = OHIEAEDCIGB + ACICDLHOIDK.DILHPBGPPMH((long)CNODBLJNBLM * 1000L);
	}

	public void GNJPNAEPOND(uint OHIEAEDCIGB)
	{
		for (int num = FFHJBMNEKOA.Count - 1; num >= 0; num--)
		{
			if (ACICDLHOIDK.NKPPALFJDKH(OHIEAEDCIGB, FFHJBMNEKOA.get_Item(num)))
			{
				FFHJBMNEKOA.RemoveAt(num);
			}
		}
	}
}
