using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StorySummaryCataLogOfClientInfo
{
	[CompilerGenerated]
	private readonly List<StorySummaryCataLogOfClientInfo> _0024itA;

	[CompilerGenerated]
	private ConfigDataStorySumCatalogInfo _0024ItA;

	public int CataLogId => Conf.ID;

	public List<StorySummaryCataLogOfClientInfo> Children
	{
		[CompilerGenerated]
		get
		{
			return _0024itA;
		}
	}

	public ConfigDataStorySumCatalogInfo Conf
	{
		[CompilerGenerated]
		get
		{
			return _0024ItA;
		}
		[CompilerGenerated]
		set
		{
			_0024ItA = value;
		}
	}

	public StorySummaryCataLogOfClientInfo(int p1)
	{
		_0024itA = new List<StorySummaryCataLogOfClientInfo>();
		Conf = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(p1);
	}
}
