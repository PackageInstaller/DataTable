using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSixXuanXu : IGamePlayerSixXuanXuBase
{
	void _0024BcD(int p1, IEnumerable<int> p2);

	void _0024ccD(int p1, int p2, int p3);

	void _0024CcD(SixXuanXuBattleFinishResult p1, BattleRecord p2, BattleResultStatInfo p3);

	void _0024dcD(int p1, int p2);

	IEnumerable<SixXuanXuEntryInfo> _0024DcD();
}
