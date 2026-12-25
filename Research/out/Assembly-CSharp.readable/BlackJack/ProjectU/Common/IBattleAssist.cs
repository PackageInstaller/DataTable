using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleAssist
{
	List<int> _0024rdd(BattleCamp p1);

	int _0024Rdd(BattleCamp p1);

	bool _0024sdd(BattleCamp p1, int p2, ControllerId p3, out int p4);

	bool _0024Sdd(ControllerId p1, int p2, out int p3);

	bool _0024tdd(BattleCamp p1, int p2);

	bool _0024Tdd(BattleCamp p1, int p2, out int p3, out List<int> p4);

	int _0024udd(ControllerId p1);
}
