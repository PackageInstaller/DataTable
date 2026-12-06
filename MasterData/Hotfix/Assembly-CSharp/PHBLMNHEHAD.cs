using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Utage;

public class PHBLMNHEHAD
{
	[CompilerGenerated]
	private string KDFLNGIEACE__BackingField;

	[CompilerGenerated]
	private string OKCJANNEIFN__BackingField;

	public List<AGDMJDFFLHG> BBDDJFOGABC = new List<AGDMJDFFLHG>();

	[CompilerGenerated]
	private NBJPEIOPAPJ FMKJFNHNDEN__BackingField;

	public string JJDHDCMAPJF
	{
		[CompilerGenerated]
		get
		{
			return KDFLNGIEACE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KDFLNGIEACE__BackingField = value;
		}
	}

	public string OMLJOLDNBOE
	{
		[CompilerGenerated]
		get
		{
			return OKCJANNEIFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OKCJANNEIFN__BackingField = value;
		}
	}

	public NBJPEIOPAPJ JMMIOGKNOAD
	{
		[CompilerGenerated]
		get
		{
			return FMKJFNHNDEN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FMKJFNHNDEN__BackingField = value;
		}
	}

	public AGDMJDFFLHG IENCFNLFOKD()
	{
		if (BBDDJFOGABC.Count <= 0)
		{
			return null;
		}
		return BBDDJFOGABC.get_Item(0);
	}

	public void FJMOMJDDCHG(KKHMMCKCOCF MLOGCDBFGJI)
	{
	}

	public static PHBLMNHEHAD EHALGAMJGMJ(string EIOEMJCPALC)
	{
		return new PHBLMNHEHAD(EIOEMJCPALC)
		{
			JJDHDCMAPJF = EIOEMJCPALC
		};
	}

	public void HPLHLCNIMNI(AGDMJDFFLHG DMLAAAJAFLL)
	{
		BBDDJFOGABC.Add(DMLAAAJAFLL);
	}

	public void ADLGKKFGFKD(Dictionary<string, DNOAANNMJML> OHMEPJLDKKE)
	{
		foreach (AGDMJDFFLHG item in BBDDJFOGABC)
		{
			foreach (HIGDLDHKHIP item2 in item.EKJBFIPKFGP)
			{
				if (OHMEPJLDKKE.ContainsKey(item2.GOPLCJDKLKP))
				{
					ICGIBJMKKJL.HCACLDKOOCC("{0} is already contains", item2.GOPLCJDKLKP);
					continue;
				}
				item2.EFKGJHFJFNE();
				DNOAANNMJML value = new DNOAANNMJML(item2);
				OHMEPJLDKKE.Add(item2.GOPLCJDKLKP, value);
			}
		}
	}

	public static PHBLMNHEHAD AFCCDIJHLBN(AdvChapterData DMLAAAJAFLL)
	{
		PHBLMNHEHAD pHBLMNHEHAD = new PHBLMNHEHAD(DMLAAAJAFLL.name);
		pHBLMNHEHAD.JJDHDCMAPJF = DMLAAAJAFLL.ChapterName;
		pHBLMNHEHAD.BBDDJFOGABC = new List<AGDMJDFFLHG>();
		List<AdvImportBook> dataList = DMLAAAJAFLL.DataList;
		if (dataList != null)
		{
			foreach (AdvImportBook item in dataList)
			{
				_ = item.name;
				if (item.name.Contains("分支选项测试"))
				{
					pHBLMNHEHAD.BBDDJFOGABC.Add(AGDMJDFFLHG.AFCCDIJHLBN(item));
				}
			}
		}
		return pHBLMNHEHAD;
	}

	private PHBLMNHEHAD(string JJHIEGJDPCP)
	{
		OMLJOLDNBOE = JJHIEGJDPCP;
		if (BBDDJFOGABC == null)
		{
			BBDDJFOGABC = new List<AGDMJDFFLHG>();
		}
	}
}
