using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerEightDiagram : IGamePlayerEightDiagramBase
{
	void _0024bWd(int p1, bool p2, int p3);

	void _0024BWd(int p1, bool p2, bool p3, List<BagItem> p4, BattleRecord p5);

	void _0024cWd(int p1);

	EightDiagramFightRecord _0024CWd(int p1);

	EightDiagramRewardInfo _0024dWd(int p1);

	IEnumerable<int> _0024DWd(int p1);

	IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024eWd(int p1);
}
