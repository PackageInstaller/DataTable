using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerEightDiagram : IGamePlayerEightDiagramBase
{
	void _0024zvd(int _1, bool _1, int _1);

	void _0024Zvd(int _1, bool _1, bool _1, List<BagItem> _1, BattleRecord _1);

	void _0024aVd(int _1);

	EightDiagramFightRecord _0024AVd(int _1);

	EightDiagramRewardInfo _0024bVd(int _1);

	IEnumerable<int> _0024BVd(int _1);

	IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024cVd(int _1);
}
