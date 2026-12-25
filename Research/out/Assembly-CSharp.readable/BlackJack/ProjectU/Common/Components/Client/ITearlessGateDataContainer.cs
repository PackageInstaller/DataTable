using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface ITearlessGateDataContainer : ITearlessGateDataContainerBase
{
	IEnumerable<TearlessGateStoreItem> _0024NgD(Grid2D p1);

	TearlessGateStoreItem _0024ogD(Grid2D p1, int p2);

	IEnumerable<TearlessGateStoreItem> _0024OgD();

	TearlessGateStoreItem _0024pgD(int p1);
}
