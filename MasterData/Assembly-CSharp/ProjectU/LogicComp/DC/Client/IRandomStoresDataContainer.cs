using BlackJack.ProjectU.Common;
using ProjectU.LogicComp.DC.Base;

namespace ProjectU.LogicComp.DC.Client;

public interface IRandomStoresDataContainer : IRandomStoresDataContainerBase
{
	void OnRandomStoreGet(RandomStore p1);

	void OnRandomStoreRefresh(RandomStore p1);

	void OnBuyItemFromRandomStore(int p1, int p2);
}
