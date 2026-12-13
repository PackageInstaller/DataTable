using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompProcessQueue : IBattleCompBase, IProcessQueue
{
	void _0024aZc(List<ActionProcess> _1);

	void _0024AZc();

	void _0024bZc();

	bool _0024BZc();

	IReadOnlyList<ActionProcess> _0024cZc();

	void _0024CZc(ActionProcess _1);
}
