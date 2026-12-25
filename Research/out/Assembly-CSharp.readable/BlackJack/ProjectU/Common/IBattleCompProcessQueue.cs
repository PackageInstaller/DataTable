using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompProcessQueue : IBattleCompBase, IProcessQueue
{
	void _0024rEC(List<ActionProcess> p1);

	void _0024REC();

	void _0024sEC();

	bool _0024SEC();

	IReadOnlyList<ActionProcess> _0024tEC();

	void _0024TEC(ActionProcess p1);
}
