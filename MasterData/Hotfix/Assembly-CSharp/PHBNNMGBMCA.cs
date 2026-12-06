using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public abstract class PHBNNMGBMCA<T> : OHOFKDIBEII where T : LDGKGNDKACJ, new()
{
	[CompilerGenerated]
	private List<T> CBFHNHBFPPN__BackingField;

	[CompilerGenerated]
	private Dictionary<string, T> MOJAEINHIMA__BackingField;

	public List<T> JGADINCEKHB
	{
		[CompilerGenerated]
		get
		{
			return CBFHNHBFPPN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CBFHNHBFPPN__BackingField = value;
		}
	}

	public Dictionary<string, T> BAGFFEHJAJL
	{
		[CompilerGenerated]
		get
		{
			return MOJAEINHIMA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MOJAEINHIMA__BackingField = value;
		}
	}

	protected override void GOBJHIOHHAJ(MBCIDHLGJAD JCMPGFFGENB)
	{
		T nHLLDNKMFMG = null;
		foreach (GPHNGNDLJBD item in JCMPGFFGENB.LBPOADKAFHA)
		{
			if (!item.MNNOGIGCLJI && !EJEMJOMHLLP(nHLLDNKMFMG, item))
			{
				T val = EKMOAEMNFHH(nHLLDNKMFMG, item);
				if (val != null)
				{
					nHLLDNKMFMG = val;
				}
			}
		}
	}

	public PHBNNMGBMCA()
	{
		BAGFFEHJAJL = new Dictionary<string, T>();
		JGADINCEKHB = new List<T>();
	}

	protected virtual bool EJEMJOMHLLP(T NHLLDNKMFMG, GPHNGNDLJBD MBGNAOPMGKG)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_0007: Unknown opcode: 0x24*/;
	}

	protected virtual T EKMOAEMNFHH(T NHLLDNKMFMG, GPHNGNDLJBD MBGNAOPMGKG)
	{
		T val = new T();
		if (val.KNDBJEBPFNB(MBGNAOPMGKG))
		{
			if (!BAGFFEHJAJL.ContainsKey(val.OMLJOLDNBOE))
			{
				AKHINCPIMIJ(val);
				return val;
			}
			ICGIBJMKKJL.HCACLDKOOCC("" + MBGNAOPMGKG.FADEOMNNLEI(LHFHFBNGCDF.HIPLCEEJLOJ(val.OMLJOLDNBOE, Color.red) + "  is already contains"));
		}
		return null;
	}

	protected void AKHINCPIMIJ(T DMLAAAJAFLL)
	{
		JGADINCEKHB.Add(DMLAAAJAFLL);
		BAGFFEHJAJL.Add(DMLAAAJAFLL.OMLJOLDNBOE, DMLAAAJAFLL);
	}
}
