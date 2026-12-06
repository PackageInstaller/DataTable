using System;
using System.Collections.Generic;
using LogEngine;

public class NFMDKGHEHEI<Key, ClassBase> where ClassBase : class, new()
{
	private Dictionary<Key, JNMANBEIFLE> BAJAFCNJMKP = new Dictionary<Key, JNMANBEIFLE>();

	private Dictionary<string, JNMANBEIFLE> ICBAJLIAGCN = new Dictionary<string, JNMANBEIFLE>();

	public virtual void DHANMJGGAFN()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 0 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xE6*/;
	}

	public ClassBase HCAOLABECPA(Key BEHMKEPMCJI)
	{
		if (BAJAFCNJMKP.ContainsKey(BEHMKEPMCJI))
		{
			return (ClassBase)BAJAFCNJMKP.get_Item(BEHMKEPMCJI).HCAOLABECPA();
		}
		return null;
	}

	public ClassBase HCAOLABECPA(string BFGKJLNIMEA)
	{
		try
		{
			if (ICBAJLIAGCN.ContainsKey(BFGKJLNIMEA))
			{
				return (ClassBase)ICBAJLIAGCN.get_Item(BFGKJLNIMEA).HCAOLABECPA();
			}
			Key bEHMKEPMCJI = (Key)Enum.Parse(typeof(Key), BFGKJLNIMEA);
			return HCAOLABECPA(bEHMKEPMCJI);
		}
		catch (Exception ex)
		{
			LoggerHelper.Info(ex.ToString());
			return null;
		}
	}

	public void HBADCEFODGB(Key BEHMKEPMCJI, JNMANBEIFLE KAMLFCMOAAM)
	{
		BAJAFCNJMKP.Add(BEHMKEPMCJI, KAMLFCMOAAM);
		ICBAJLIAGCN.Add(BEHMKEPMCJI.ToString(), KAMLFCMOAAM);
	}

	public virtual void LPGHBBNLIFA()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 0 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xE6*/;
	}
}
