using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSixXuanXu : IGamePlayerSixXuanXuBase
{
	void _0024ZAD(int _1, IEnumerable<int> _1);

	void _0024abD(int _1, int _1, int _1);

	void _0024AbD(SixXuanXuBattleFinishResult _1, BattleRecord _1, BattleResultStatInfo _1);

	void _0024bbD(int _1, int _1);

	IEnumerable<SixXuanXuEntryInfo> _0024BbD();
}
