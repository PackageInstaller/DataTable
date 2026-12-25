using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class StorySummaryDataContainer : StorySummaryDataContainerBase, IStorySummaryDataContainer, IStorySummaryDataContainerBase
{
	private StorySummaryDataSection _0024JGb;

	public override void _0024KgD(StorySummaryDataSectionBase p1)
	{
		base._0024KgD(p1);
		_0024JGb = p1 as StorySummaryDataSection;
	}

	public StorySummaryEntryOfClientInfo _0024kgD()
	{
		if (_0024JGb.m_entryInfoOfClient == null)
		{
			_0024JGb.m_entryInfoOfClient = new StorySummaryEntryOfClientInfo();
		}
		return _0024JGb.m_entryInfoOfClient;
	}
}
