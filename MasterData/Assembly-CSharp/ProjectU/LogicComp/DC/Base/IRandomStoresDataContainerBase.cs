using BlackJack.ProjectU.Common;

namespace ProjectU.LogicComp.DC.Base;

public interface IRandomStoresDataContainerBase
{
	RandomStore GetRandomStore(int p1);

	void ResetManualRefreshCountOfAllRandomStores();
}
