using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class StorySummaryDataContainer : StorySummaryDataContainerBase, IStorySummaryDataContainer, IStorySummaryDataContainerBase
{
	private StorySummaryDataSection _0024oeb;

	public override void _0024laD(StorySummaryDataSectionBase _1)
	{
		base._0024laD(_1);
		_0024oeb = _1 as StorySummaryDataSection;
	}

	public StorySummaryEntryOfClientInfo _0024KaD()
	{
		if (_0024oeb.m_entryInfoOfClient == null)
		{
			_0024oeb.m_entryInfoOfClient = new StorySummaryEntryOfClientInfo();
		}
		return _0024oeb.m_entryInfoOfClient;
	}
}
