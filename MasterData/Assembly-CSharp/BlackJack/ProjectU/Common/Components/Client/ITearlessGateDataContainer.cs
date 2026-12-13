using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface ITearlessGateDataContainer : ITearlessGateDataContainerBase
{
	IEnumerable<TearlessGateStoreItem> _0024LfD(Grid2D _1);

	TearlessGateStoreItem _0024mfD(Grid2D _1, int _1);

	IEnumerable<TearlessGateStoreItem> _0024MfD();

	TearlessGateStoreItem _0024nfD(int _1);
}
