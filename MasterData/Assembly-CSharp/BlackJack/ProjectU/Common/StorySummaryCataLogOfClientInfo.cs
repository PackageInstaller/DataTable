using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StorySummaryCataLogOfClientInfo
{
	[CompilerGenerated]
	private readonly List<StorySummaryCataLogOfClientInfo> _0024pSA;

	[CompilerGenerated]
	private ConfigDataStorySumCatalogInfo _0024PSA;

	public int CataLogId => Conf.ID;

	public List<StorySummaryCataLogOfClientInfo> Children
	{
		[CompilerGenerated]
		get
		{
			return _0024pSA;
		}
	}

	public ConfigDataStorySumCatalogInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024PSA;
		}
		[CompilerGenerated]
		set
		{
			_0024PSA = value;
		}
	}

	public StorySummaryCataLogOfClientInfo(int _1)
	{
		_0024pSA = new List<StorySummaryCataLogOfClientInfo>();
		Conf = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(_1);
	}
}
