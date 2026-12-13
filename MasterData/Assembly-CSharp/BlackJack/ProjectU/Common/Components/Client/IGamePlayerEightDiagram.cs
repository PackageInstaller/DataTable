using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerEightDiagram : IGamePlayerEightDiagramBase
{
	void _0024vQd(int _1, bool _1, int _1);

	void _0024VQd(int _1, bool _1, bool _1, List<BagItem> _1, BattleRecord _1);

	void _0024wQd(int _1);

	EightDiagramFightRecord _0024WQd(int _1);

	EightDiagramRewardInfo _0024xQd(int _1);

	IEnumerable<int> _0024XQd(int _1);

	IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024yQd(int _1);
}
