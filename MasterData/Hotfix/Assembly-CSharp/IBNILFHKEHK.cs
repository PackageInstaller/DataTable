using System;
using System.IO;
using System.Runtime.CompilerServices;

public class IBNILFHKEHK
{
	[CompilerGenerated]
	private string OOKBHNHKFFN__BackingField;

	[CompilerGenerated]
	private EFEBOJCHMBE KCFHGOJABHK__BackingField;

	[CompilerGenerated]
	private string NAPBFBAKJEF__BackingField;

	[CompilerGenerated]
	private float FOIBMDEBGCN__BackingField;

	[CompilerGenerated]
	private string KONJOBEFINA__BackingField;

	[CompilerGenerated]
	private int MCGAGPHNBAL__BackingField;

	[CompilerGenerated]
	private int HKIFODHHAPJ__BackingField;

	[CompilerGenerated]
	private BBFBHIADINL AODLIAEDPKP__BackingField;

	public string MOLMKCBPIAH
	{
		[CompilerGenerated]
		get
		{
			return OOKBHNHKFFN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			OOKBHNHKFFN__BackingField = value;
		}
	}

	public EFEBOJCHMBE ODABMLGKIBL
	{
		[CompilerGenerated]
		get
		{
			return KCFHGOJABHK__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KCFHGOJABHK__BackingField = value;
		}
	}

	public string IDBHMFEEAAF
	{
		[CompilerGenerated]
		get
		{
			return NAPBFBAKJEF__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			NAPBFBAKJEF__BackingField = value;
		}
	}

	public float OLNEDDOIPIF
	{
		[CompilerGenerated]
		get
		{
			return FOIBMDEBGCN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FOIBMDEBGCN__BackingField = value;
		}
	}

	public string PPBCIDEJFFH
	{
		[CompilerGenerated]
		get
		{
			return KONJOBEFINA__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KONJOBEFINA__BackingField = value;
		}
	}

	public int NLKOEFLLMED
	{
		[CompilerGenerated]
		get
		{
			return MCGAGPHNBAL__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			MCGAGPHNBAL__BackingField = value;
		}
	}

	public int MNNNHDAFMPM
	{
		[CompilerGenerated]
		get
		{
			return HKIFODHHAPJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HKIFODHHAPJ__BackingField = value;
		}
	}

	public BBFBHIADINL DMDCACPDDHA
	{
		[CompilerGenerated]
		get
		{
			return AODLIAEDPKP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AODLIAEDPKP__BackingField = value;
		}
	}

	internal void OKLEMMPEJFN(BinaryReader HGFPPIHHEPK)
	{
		ODABMLGKIBL = new EFEBOJCHMBE(HGFPPIHHEPK.ReadString());
		IDBHMFEEAAF = HGFPPIHHEPK.ReadString();
		PPBCIDEJFFH = HGFPPIHHEPK.ReadString();
		NLKOEFLLMED = -1;
		DMDCACPDDHA.JMKFLBPPBNB(this);
	}

	internal void BGEOHDGJPOC()
	{
		ODABMLGKIBL = EFEBOJCHMBE.KCACOICILOO;
		IDBHMFEEAAF = string.Empty;
		PPBCIDEJFFH = string.Empty;
		NLKOEFLLMED = -1;
		DMDCACPDDHA.EPAEMFLAKDN();
	}

	internal void JFDGPGHLCKL(Action JJKNCOLEFOO)
	{
		DMDCACPDDHA.JFDGPGHLCKL(JJKNCOLEFOO);
	}

	public IBNILFHKEHK(BBFBHIADINL BGHPEACGFFB)
	{
		DMDCACPDDHA = BGHPEACGFFB;
		MOLMKCBPIAH = DMDCACPDDHA.LLJMDMEOLKJ.name;
		NIJCKENBIHJ();
	}

	internal void GGMBBFPLMHH()
	{
		NIJCKENBIHJ();
		DMDCACPDDHA.EPAEMFLAKDN();
	}

	public virtual void BKNEIBPLGMK(bool JLDANEKNAAH)
	{
		if (!JLDANEKNAAH)
		{
			NIJCKENBIHJ();
		}
		DMDCACPDDHA.BABMPDNKPJF(JLDANEKNAAH);
	}

	internal void BHHKHIABGMI(FLKEOMPOMCN LHKIBIICEFP, float FBCEBIKDDKE)
	{
		ODABMLGKIBL = LHKIBIICEFP.NHEIJLGMBFL;
		IDBHMFEEAAF = LHKIBIICEFP.IDBHMFEEAAF;
		PPBCIDEJFFH = LHKIBIICEFP.PPBCIDEJFFH;
		NLKOEFLLMED = LHKIBIICEFP.CGCGNAAIPCI;
		OLNEDDOIPIF = FBCEBIKDDKE;
		DMDCACPDDHA.JMKFLBPPBNB(this, FBCEBIKDDKE);
	}

	internal void OCDHFDPLJFN(bool FJMLGHGOJAE)
	{
		DMDCACPDDHA.DMAAPFIIJJJ(FJMLGHGOJAE);
	}

	internal void DKPKHJMNHKI(BinaryWriter AIHOMIDFEJF)
	{
		AIHOMIDFEJF.Write(ODABMLGKIBL.DPNNMBAJPLN);
		AIHOMIDFEJF.Write(IDBHMFEEAAF);
		AIHOMIDFEJF.Write(PPBCIDEJFFH);
	}

	private void NIJCKENBIHJ()
	{
		ODABMLGKIBL = new EFEBOJCHMBE("");
		IDBHMFEEAAF = string.Empty;
		PPBCIDEJFFH = string.Empty;
		NLKOEFLLMED = -1;
	}
}
