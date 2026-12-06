using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class KNCEDPFHIBK
{
	private readonly Dictionary<int, MAJLGBIHBLI> GBCFJAFJDCE = new Dictionary<int, MAJLGBIHBLI>();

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

	public MAJLGBIHBLI JKBFKELPDJK(int DHIALHLNLFH)
	{
		if (GBCFJAFJDCE.ContainsKey(DHIALHLNLFH))
		{
			return GBCFJAFJDCE.get_Item(DHIALHLNLFH);
		}
		return MAJLGBIHBLI.Default;
	}

	public void MJDIKJOJADO(int DHIALHLNLFH, MAJLGBIHBLI DCNCKLOKFJM)
	{
		GBCFJAFJDCE.set_Item(DHIALHLNLFH, DCNCKLOKFJM);
	}

	public void IOHAAJNLMNN(EJJKNHGDALD AICJPBBKBLP)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(EJJKNHGDALD.PBHMMCKPDMH))
		{
			return;
		}
		foreach (CACGJCOJEBI item in AICJPBBKBLP.MIILBLCEIFN)
		{
			if (item.JPHLHPBOONC > 0)
			{
				MJDIKJOJADO((int)item.OBABGIKACIM, MAJLGBIHBLI.Finish);
			}
		}
		foreach (GFIFOILKABH item2 in AICJPBBKBLP.GPODPILMPAC)
		{
			APCNMHNNPCK dataById = LKPKEOCIFAI.CEDDDADLFOO.GetDataById(item2.BJJDGJBHGNC);
			if (dataById != null)
			{
				MJDIKJOJADO((int)dataById.NAFGBCMLMKL, item2.CHBHOPHEGHL ? MAJLGBIHBLI.QuestFinish : MAJLGBIHBLI.Quest);
			}
		}
	}

	public KNCEDPFHIBK(EJJKNHGDALD AICJPBBKBLP)
	{
		List<CKANPKBBDNG> list = LKPKEOCIFAI.POGPKHBNCKK.GetList();
		int count = list.Count;
		foreach (CKANPKBBDNG item in list)
		{
			if (!GBCFJAFJDCE.ContainsKey((int)item.DPDJMCJOHHP))
			{
				GBCFJAFJDCE.Add((int)item.DPDJMCJOHHP, MAJLGBIHBLI.Disabled);
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC("策划配置表格数据有问题 mapPoint表重复key {0}", item.DPDJMCJOHHP);
			}
		}
		CDGHBHEHFJB__BackingField = count;
		IOHAAJNLMNN(AICJPBBKBLP);
	}
}
