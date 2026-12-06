using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;

public class EFEFHGMPOHN
{
	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private uint EKIMNLMDEEJ__BackingField;

	[CompilerGenerated]
	private string CKILAMDOJGC__BackingField;

	private List<EFEFHGMPOHN> AHDOPNHBEOG = new List<EFEFHGMPOHN>();

	private List<NGHLAIEMCKJ> NFKCCAFHNOD = new List<NGHLAIEMCKJ>();

	private HCPLCPAHLFI FAKHHKMGOMC;

	public uint BJHIGAPDGBP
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

	public uint DEEFGAJACKE
	{
		[CompilerGenerated]
		get
		{
			return EKIMNLMDEEJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EKIMNLMDEEJ__BackingField = value;
		}
	}

	public string OHOBGIGFMNL
	{
		[CompilerGenerated]
		get
		{
			return CKILAMDOJGC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CKILAMDOJGC__BackingField = value;
		}
	}

	public EFEFHGMPOHN(HCPLCPAHLFI BILMDNONKAG, uint GGMPCHAPOFM, uint DEEFGAJACKE, string OHOBGIGFMNL)
	{
		FAKHHKMGOMC = BILMDNONKAG;
		BJHIGAPDGBP = GGMPCHAPOFM;
		this.DEEFGAJACKE = DEEFGAJACKE;
		this.OHOBGIGFMNL = OHOBGIGFMNL;
		FAKHHKMGOMC.MMGCNDAMEKL(LOMICLKFAFO.OnCreated, this);
	}

	public EFEFHGMPOHN JBJILGPFMHJ(uint GGMPCHAPOFM)
	{
		foreach (EFEFHGMPOHN item in AHDOPNHBEOG)
		{
			if (item.BJHIGAPDGBP == GGMPCHAPOFM)
			{
				return item;
			}
		}
		return null;
	}

	public void BBLFBNKGGFJ<T>() where T : NGHLAIEMCKJ, new()
	{
		foreach (NGHLAIEMCKJ item in NFKCCAFHNOD)
		{
			if (item is T)
			{
				item.BGEOHDGJPOC();
				break;
			}
		}
	}

	public T HFDJAMHIMAA<T>() where T : NGHLAIEMCKJ, new()
	{
		foreach (NGHLAIEMCKJ item in NFKCCAFHNOD)
		{
			if (item is T result)
			{
				return result;
			}
		}
		return null;
	}

	public void BGEOHDGJPOC()
	{
		foreach (EFEFHGMPOHN item in AHDOPNHBEOG)
		{
			item.BGEOHDGJPOC();
		}
		AHDOPNHBEOG.Clear();
		foreach (NGHLAIEMCKJ item2 in NFKCCAFHNOD)
		{
			item2.BGEOHDGJPOC();
		}
		NFKCCAFHNOD.Clear();
		FAKHHKMGOMC.MMGCNDAMEKL(LOMICLKFAFO.OnDestroy, this);
	}

	public void GFPAMDNHMFG(EFEFHGMPOHN IIFNEBFEMAN)
	{
		AHDOPNHBEOG.Remove(IIFNEBFEMAN);
	}

	public void LNILLCFJMOJ(EFEFHGMPOHN IIFNEBFEMAN)
	{
		if (AHDOPNHBEOG.Contains(IIFNEBFEMAN))
		{
			LoggerHelper.Error("重复添加Entity：" + IIFNEBFEMAN.BJHIGAPDGBP);
		}
		else
		{
			AHDOPNHBEOG.Add(IIFNEBFEMAN);
		}
	}

	public T KDKIIMDDIBM<T>() where T : NGHLAIEMCKJ, new()
	{
		foreach (NGHLAIEMCKJ item in NFKCCAFHNOD)
		{
			if (item is T)
			{
				LoggerHelper.Error("重复添加Component：" + typeof(T));
				return null;
			}
		}
		T val = new T();
		val.LPGHBBNLIFA(this);
		NFKCCAFHNOD.Add(val);
		return val;
	}
}
