using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using LogEngine;

public class KJDHPBHHJBF : NLPBKEDKMMO
{
	public List<OKEHCODINGJ> KOIMMNKCGEE = new List<OKEHCODINGJ>();

	[CompilerGenerated]
	private bool EJNMNJBLEBI__BackingField;

	private List<string> CIGEKPLABOH = new List<string>();

	public bool IHFGDHGIMHD
	{
		[CompilerGenerated]
		get
		{
			return EJNMNJBLEBI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EJNMNJBLEBI__BackingField = value;
		}
	}

	public override FHLNDCEFOHF.FGEDBGBBLHL AKAPNCDMPOJ()
	{
		return OCJMJMOAMCN(HJKEJOAHJMN);
	}

	protected override void CGCFEGAGNJK()
	{
		base.CGCFEGAGNJK();
	}

	public override void EALIIENGOPM()
	{
		base.EALIIENGOPM();
		foreach (OKEHCODINGJ item in KOIMMNKCGEE)
		{
			ResUtils.CKECBFIMIAE(item, ResUtils.HALJBLCHNNH.Deleting);
		}
	}

	private FHLNDCEFOHF.FGEDBGBBLHL OCJMJMOAMCN(DDDLCOPCDDI OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL == null)
		{
			LoggerHelper.Info("StoryChapter Config  == null: ");
			return null;
		}
		List<string> list = new List<string>();
		foreach (OKEHCODINGJ item in KOIMMNKCGEE)
		{
			if (!string.IsNullOrEmpty(item.OFEDDAGDKCK))
			{
				List<string> list2 = OHOBGIGFMNL.FAKPCBHHFKF(item.OFEDDAGDKCK);
				if (list2 != null)
				{
					list.AddRange(list2);
				}
			}
			if (!string.IsNullOrEmpty(item.DOBALGKGNCM))
			{
				List<string> list3 = OHOBGIGFMNL.FAKPCBHHFKF(item.DOBALGKGNCM);
				if (list3 != null)
				{
					list.AddRange(list3);
				}
			}
		}
		string path = FFHMEDHDOCG.AFCJHBHEIOE();
		string mKPLGHLIBOA = FFHMEDHDOCG.MKPLGHLIBOA;
		List<string> list4 = new List<string>();
		for (int i = 0; i < list.Count; i++)
		{
			string[] array = list.get_Item(i).Split(';');
			if (array.Length >= 2)
			{
				CIGEKPLABOH.Add(array[0]);
				for (int j = 1; j < array.Length; j++)
				{
					string path2 = array[j].Replace("\\", "/");
					list4.Add(Path.Combine(path, mKPLGHLIBOA, path2).TrimEnd('/'));
				}
			}
		}
		foreach (string item2 in list4)
		{
			LoggerHelper.Info("StoryChapter DeleteFile: " + item2);
		}
		return new FHLNDCEFOHF.FGEDBGBBLHL(null, list4.ToArray());
	}

	protected override void CCKPNDHDCNJ()
	{
		if (IHFGDHGIMHD)
		{
			base.CCKPNDHDCNJ();
		}
	}

	protected override void GMCLLBHDDGA()
	{
		foreach (OKEHCODINGJ item in KOIMMNKCGEE)
		{
			ResUtils.CKECBFIMIAE(item, ResUtils.HALJBLCHNNH.Deleted);
		}
		if (IHFGDHGIMHD)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(104322));
		}
		base.GMCLLBHDDGA();
	}

	public override void LPGHBBNLIFA()
	{
		if (IHFGDHGIMHD)
		{
			OLEKLGOMEEK.Enqueue(new MIEDADLBNNJ(this, HOMJKCMHFCE.OEFJKLGKDEC(104320)));
		}
		OLEKLGOMEEK.Enqueue(new GGDLPHDOJLF(this, IHFGDHGIMHD));
		OLEKLGOMEEK.Enqueue(new LHBLEHIJOPA(this));
		OLEKLGOMEEK.Enqueue(new GOCKJEJKIDO(this));
	}
}
