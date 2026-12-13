using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface ITearlessGateDataContainer : ITearlessGateDataContainerBase
{
	IEnumerable<TearlessGateStoreItem> _0024oaD(Grid2D _1);

	TearlessGateStoreItem _0024OaD(Grid2D _1, int _1);

	IEnumerable<TearlessGateStoreItem> _0024paD();

	TearlessGateStoreItem _0024PaD(int _1);
}
