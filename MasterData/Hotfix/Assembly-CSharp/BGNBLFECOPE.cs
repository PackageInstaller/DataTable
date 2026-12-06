using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class BGNBLFECOPE
{
	private readonly List<ALGKEBNCLDD> IJGPDOJALJM = new List<ALGKEBNCLDD>();

	private int GBFDGLCHEBG;

	[CompilerGenerated]
	private bool NKFMFBNOBDH__BackingField;

	public bool ANCLLGMIGPE => GBFDGLCHEBG >= IJGPDOJALJM.Count;

	public bool GMKCODKAEKE
	{
		[CompilerGenerated]
		get
		{
			return NKFMFBNOBDH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NKFMFBNOBDH__BackingField = value;
		}
	}

	public BGNBLFECOPE KIPLBJAPPDH(ALGKEBNCLDD OILPNILJAGG)
	{
		if (OILPNILJAGG != null)
		{
			IJGPDOJALJM.Add(OILPNILJAGG);
		}
		return this;
	}

	public void LKOLLIOIEBI(float PHLIBECGKMO, NOIBENINIII AGFOOEIJDHF)
	{
		if (!ANCLLGMIGPE)
		{
			ALGKEBNCLDD aLGKEBNCLDD = IJGPDOJALJM.get_Item(GBFDGLCHEBG);
			if (aLGKEBNCLDD.BFNMHCFDELN == JOJHJILBGOG.Wait)
			{
				aLGKEBNCLDD.DPKIFEBIKEK(AGFOOEIJDHF);
			}
			if (aLGKEBNCLDD.BFNMHCFDELN == JOJHJILBGOG.Running)
			{
				aLGKEBNCLDD.Update(PHLIBECGKMO);
			}
			if (aLGKEBNCLDD.BFNMHCFDELN == JOJHJILBGOG.Abort)
			{
				GMKCODKAEKE = true;
			}
			if (aLGKEBNCLDD.LFCDCINBILJ)
			{
				GBFDGLCHEBG++;
			}
		}
	}

	public void CMDIPCEEPHO()
	{
		GMKCODKAEKE = true;
		for (int i = GBFDGLCHEBG; i < IJGPDOJALJM.Count; i++)
		{
			try
			{
				IJGPDOJALJM.get_Item(i).CMDIPCEEPHO();
			}
			catch (Exception arg)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Perform] Abort failed: {arg}");
			}
		}
		GBFDGLCHEBG = IJGPDOJALJM.Count;
	}

	public void GGMBBFPLMHH()
	{
		GBFDGLCHEBG = 0;
		GMKCODKAEKE = false;
	}

	public void IFEOEGOLKAI()
	{
		if (!ANCLLGMIGPE)
		{
			ALGKEBNCLDD aLGKEBNCLDD = IJGPDOJALJM.get_Item(GBFDGLCHEBG);
			aLGKEBNCLDD.IFEOEGOLKAI();
			if (aLGKEBNCLDD.BFNMHCFDELN == JOJHJILBGOG.Abort)
			{
				GMKCODKAEKE = true;
			}
		}
	}
}
