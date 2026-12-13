using BlackJack.ProjectU.Common;
using ProjectU.LogicComp.DC.Base;

namespace ProjectU.LogicComp.DC.Client;

public interface IRandomStoresDataContainer : IRandomStoresDataContainerBase
{
	void OnRandomStoreGet(RandomStore _1);

	void OnRandomStoreRefresh(RandomStore _1);

	void OnBuyItemFromRandomStore(int _1, int _1);
}
