using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerULRBox : IGamePlayerULRBoxBase
{
	IEnumerable<ULRBoxInfo> _0024FED();

	bool _0024gED(int p1, int p2);

	bool _0024GED(int p1);

	int _0024hED(int p1);
}
