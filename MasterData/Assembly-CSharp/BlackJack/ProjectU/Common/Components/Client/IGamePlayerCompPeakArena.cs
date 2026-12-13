using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCompPeakArena : IGamePlayerPeakArena, IGamePlayerPeakArenaBase, IGamePlayerCompPeakArenaBase, IGamePlayerComp
{
	void _0024mud(string _1, List<int> _1);

	void _0024Mud(string _1, BattleType _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1);

	void _0024nud(string _1, BattleType _1, List<int> _1, List<int> _1, List<int> _1);

	void _0024Nud();

	void _0024oud(List<int> _1);

	void _0024pud(string _1, BattleType _1, List<int> _1, List<int> _1);

	void _0024Pud(int _1, int _1, string _1);

	void _0024qud(string _1, List<int> _1, List<CharInstanceInfo> _1);
}
