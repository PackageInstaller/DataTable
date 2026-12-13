using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompProcessQueue : IBattleCompBase, IProcessQueue
{
	void _0024wDC(List<ActionProcess> _1);

	void _0024WDC();

	void _0024xDC();

	bool _0024XDC();

	IReadOnlyList<ActionProcess> _0024LhB();

	void _0024yDC(ActionProcess _1);
}
