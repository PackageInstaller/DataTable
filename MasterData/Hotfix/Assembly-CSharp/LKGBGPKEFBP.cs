using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class LKGBGPKEFBP
{
	private readonly Dictionary<int, MIOOMJAOCHE> GBCFJAFJDCE = new Dictionary<int, MIOOMJAOCHE>();

	[CompilerGenerated]
	private readonly int CDGHBHEHFJB__BackingField;

	public int LFBGOBBCKDE
	{
		[CompilerGenerated]
		get
		{
			return CDGHBHEHFJB__BackingField;
		}
	}

	public LKGBGPKEFBP(NIBLCCJPCGH AICJPBBKBLP)
	{
		LKPKEOCIFAI.DJINGMJOLJH.ForcePreLoadAll();
		List<HLFHJEOKGDE> list = LKPKEOCIFAI.DJINGMJOLJH.GetList();
		CDGHBHEHFJB__BackingField = list.Count;
		foreach (HLFHJEOKGDE item in list)
		{
			int num = (int)item.IHCHOJFOAAJ;
			if (!GBCFJAFJDCE.ContainsKey(num))
			{
				GBCFJAFJDCE.Add(num, MIOOMJAOCHE.Enabled);
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC("策划配置表格数据有问题 mapPoint表重复key {0}", num);
			}
		}
	}

	public int JKBFKELPDJK(int DHIALHLNLFH)
	{
		if (GBCFJAFJDCE.ContainsKey(DHIALHLNLFH))
		{
			return (int)GBCFJAFJDCE.get_Item(DHIALHLNLFH);
		}
		return 0;
	}

	public int AGEIMNHFPAA()
	{
		int num = 0;
		foreach (KeyValuePair<int, MIOOMJAOCHE> item in GBCFJAFJDCE)
		{
			int key = item.Key;
			if (num <= 0)
			{
				num = key;
			}
			if (12346 == key)
			{
				return key;
			}
		}
		return num;
	}
}
