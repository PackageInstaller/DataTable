using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class StorySummaryDataContainer : StorySummaryDataContainerBase, IStorySummaryDataContainer, IStorySummaryDataContainerBase
{
	private StorySummaryDataSection _0024mgb;

	public override void _0024IfD(StorySummaryDataSectionBase _1)
	{
		base._0024IfD(_1);
		_0024mgb = _1 as StorySummaryDataSection;
	}

	public StorySummaryEntryOfClientInfo _0024ifD()
	{
		if (_0024mgb.m_entryInfoOfClient == null)
		{
			_0024mgb.m_entryInfoOfClient = new StorySummaryEntryOfClientInfo();
		}
		return _0024mgb.m_entryInfoOfClient;
	}
}
