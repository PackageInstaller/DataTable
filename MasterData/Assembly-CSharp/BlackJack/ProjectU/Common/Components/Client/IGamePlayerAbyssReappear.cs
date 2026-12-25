using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerAbyssReappear : IGamePlayerAbyssReappearBase
{
	void _0024lTd(int p1, int p2, List<BagItem> p3);

	void _0024LTd(int p1, int p2);

	void _0024mTd(int p1, BattleRecord p2, BattleResultStatInfo p3, out List<CharSimpleInfo> p4);

	AbyssReappearLevelInfo _0024MTd(int p1);
}
