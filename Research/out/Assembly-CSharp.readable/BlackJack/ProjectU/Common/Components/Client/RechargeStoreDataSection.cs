using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RechargeStoreDataSection : RechargeStoreDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		RechargeStoreDataSectionNtf rechargeStoreDataSectionNtf = p1 as RechargeStoreDataSectionNtf;
		_0024PCb((ushort)rechargeStoreDataSectionNtf.Version, (ushort)rechargeStoreDataSectionNtf.Version);
		foreach (int boughtId in rechargeStoreDataSectionNtf.BoughtIds)
		{
			m_alreadyBoughtIds.Add(boughtId);
		}
	}
}
