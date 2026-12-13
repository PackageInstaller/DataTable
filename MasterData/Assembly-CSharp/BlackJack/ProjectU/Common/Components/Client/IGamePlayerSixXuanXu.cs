using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSixXuanXu : IGamePlayerSixXuanXuBase
{
	void _0024Pwd(int _1, IEnumerable<int> _1);

	void _0024qwd(int _1, int _1, int _1);

	void _0024Qwd(SixXuanXuBattleFinishResult _1, BattleRecord _1, BattleResultStatInfo _1);

	void _0024rwd(int _1, int _1);

	IEnumerable<SixXuanXuEntryInfo> _0024Rwd();
}
