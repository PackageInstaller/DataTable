using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BuddhaDataSection : BuddhaDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		BuddhaDataSectionNtf buddhaDataSectionNtf = _1 as BuddhaDataSectionNtf;
		_0024Kcb((ushort)buddhaDataSectionNtf.Version, (ushort)buddhaDataSectionNtf.Version);
		foreach (ProBuddhaUnitInfo unitInfo in buddhaDataSectionNtf.UnitInfos)
		{
			m_buddhaId2Infos.set_Item(unitInfo.Id, PBTransformer._0024BXb(unitInfo));
		}
		foreach (ProBuddhaHighestInfo highestInfo in buddhaDataSectionNtf.HighestInfos)
		{
			m_buddhaHighestInfos.Add(PBTransformer._0024CXb(highestInfo));
		}
		m_isHighestInfosInit = buddhaDataSectionNtf.IsHighestInfosInit;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_buddhaId2Infos.Clear();
	}
}
