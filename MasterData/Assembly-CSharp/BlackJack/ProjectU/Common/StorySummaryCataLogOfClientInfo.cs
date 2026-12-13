using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StorySummaryCataLogOfClientInfo
{
	[CompilerGenerated]
	private readonly List<StorySummaryCataLogOfClientInfo> _0024EsA;

	[CompilerGenerated]
	private ConfigDataStorySumCatalogInfo _0024fsA;

	public int CataLogId => Conf.ID;

	public List<StorySummaryCataLogOfClientInfo> Children
	{
		[CompilerGenerated]
		get
		{
			return _0024EsA;
		}
	}

	public ConfigDataStorySumCatalogInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024fsA;
		}
		[CompilerGenerated]
		set
		{
			_0024fsA = value;
		}
	}

	public StorySummaryCataLogOfClientInfo(int _1)
	{
		_0024EsA = new List<StorySummaryCataLogOfClientInfo>();
		Conf = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(_1);
	}
}
