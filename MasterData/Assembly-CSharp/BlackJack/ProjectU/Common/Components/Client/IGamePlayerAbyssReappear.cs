using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerAbyssReappear : IGamePlayerAbyssReappearBase
{
	void _0024fod(int _1, int _1, List<BagItem> _1);

	void _0024Fod(int _1, int _1);

	void _0024god(int _1, BattleRecord _1, BattleResultStatInfo _1, out List<CharSimpleInfo> _1);

	AbyssReappearLevelInfo _0024God(int _1);
}
