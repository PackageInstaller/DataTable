using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class GLMABCPIIJK
{
	private readonly ALMNMNOGBOG[] AFKDFNFGCFO;

	private readonly int[] EKAEGNHFODH;

	[CompilerGenerated]
	private readonly long NIPBABCICFL__BackingField;

	[CompilerGenerated]
	private readonly long KOGBBBOOAGI__BackingField;

	[CompilerGenerated]
	private readonly HKEOPOAOJCC HAIFBKJNECF__BackingField;

	[CompilerGenerated]
	private readonly DIFLEPJDLGM ABDDCFAKINH__BackingField;

	[CompilerGenerated]
	private readonly bool LLABAMNCKOJ__BackingField;

	[CompilerGenerated]
	private readonly bool GFAEAGJEHOO__BackingField;

	[CompilerGenerated]
	private readonly bool ICKKHBCIKHP__BackingField;

	public long MMAAJHDOOLP
	{
		[CompilerGenerated]
		get
		{
			return NIPBABCICFL__BackingField;
		}
	}

	public long LOJJJJDGOKB
	{
		[CompilerGenerated]
		get
		{
			return KOGBBBOOAGI__BackingField;
		}
	}

	public HKEOPOAOJCC IGCLOCCBIIE
	{
		[CompilerGenerated]
		get
		{
			return HAIFBKJNECF__BackingField;
		}
	}

	public DIFLEPJDLGM MAAHNFPPCKM
	{
		[CompilerGenerated]
		get
		{
			return ABDDCFAKINH__BackingField;
		}
	}

	public IReadOnlyList<ALMNMNOGBOG> JLEMGBPPPGJ => AFKDFNFGCFO;

	public IReadOnlyList<int> DIKJPHLJDPH => EKAEGNHFODH;

	public bool GOHLJIEEFKF
	{
		[CompilerGenerated]
		get
		{
			return LLABAMNCKOJ__BackingField;
		}
	}

	public bool ILELJGNOPOL
	{
		[CompilerGenerated]
		get
		{
			return GFAEAGJEHOO__BackingField;
		}
	}

	public bool GACGPBCKFGJ
	{
		[CompilerGenerated]
		get
		{
			return ICKKHBCIKHP__BackingField;
		}
	}

	public bool ACICCCDGLIF
	{
		get
		{
			if (AFKDFNFGCFO.Length == 0 && EKAEGNHFODH.Length == 0 && !GOHLJIEEFKF && !ILELJGNOPOL)
			{
				return !GACGPBCKFGJ;
			}
			return false;
		}
	}

	public GLMABCPIIJK(long FLOMAHKEPGB, long CGPDPNMJNGG, HKEOPOAOJCC CEJFBIBPCAE, DIFLEPJDLGM MOCNOCHBIGD, IEnumerable<ALMNMNOGBOG> IOKGIOKMBAD, IEnumerable<int> DMDHKHGMLGL, bool GOLFFOFAPNI, bool FHAHABNOBFJ, bool JNPCNHGCBOL)
	{
		NIPBABCICFL__BackingField = FLOMAHKEPGB;
		KOGBBBOOAGI__BackingField = CGPDPNMJNGG;
		HAIFBKJNECF__BackingField = CEJFBIBPCAE;
		ABDDCFAKINH__BackingField = MOCNOCHBIGD;
		AFKDFNFGCFO = NFABFHPKLKO(IOKGIOKMBAD);
		EKAEGNHFODH = IBOOIJINMNI(DMDHKHGMLGL);
		LLABAMNCKOJ__BackingField = GOLFFOFAPNI;
		GFAEAGJEHOO__BackingField = FHAHABNOBFJ;
		ICKKHBCIKHP__BackingField = JNPCNHGCBOL;
	}

	private static ALMNMNOGBOG[] NFABFHPKLKO(IEnumerable<ALMNMNOGBOG> MHJJIJFELHB)
	{
		HashSet<ALMNMNOGBOG> hashSet = new HashSet<ALMNMNOGBOG>();
		if (MHJJIJFELHB != null)
		{
			foreach (ALMNMNOGBOG item in MHJJIJFELHB)
			{
				if (!item.KHIFOHEADAK)
				{
					hashSet.Add(item);
				}
			}
		}
		ALMNMNOGBOG[] array = new ALMNMNOGBOG[hashSet.Count];
		hashSet.CopyTo(array);
		Array.Sort(array);
		return array;
	}

	private static int[] IBOOIJINMNI(IEnumerable<int> MHJJIJFELHB)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (MHJJIJFELHB != null)
		{
			foreach (int item in MHJJIJFELHB)
			{
				if (item >= 0)
				{
					hashSet.Add(item);
				}
			}
		}
		int[] array = new int[hashSet.Count];
		hashSet.CopyTo(array);
		Array.Sort(array);
		return array;
	}
}
