using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCliqueManual : IGamePlayerCliqueManualBase
{
	void _0024bwd(int p1);

	IEnumerable<int> _0024Bwd();

	CliqueMissionInfo _0024cwd(int p1);

	IEnumerable<int> _0024Cwd();

	IEnumerable<CliqueMissionInfo> _0024dwd();
}
