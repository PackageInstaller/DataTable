using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCompPeakArena : IGamePlayerPeakArena, IGamePlayerPeakArenaBase, IGamePlayerCompPeakArenaBase, IGamePlayerComp
{
	void _0024wYd(string _1, List<int> _1);

	void _0024WYd(string _1, BattleType _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1);

	void _0024xYd(string _1, BattleType _1, List<int> _1, List<int> _1, List<int> _1);

	void _0024XYd();

	void _0024yYd(List<int> _1);

	void _0024zYd(string _1, BattleType _1, List<int> _1, List<int> _1);

	void _0024ZYd(int _1, int _1, string _1);

	void _0024azd(string _1, List<int> _1, List<CharInstanceInfo> _1);
}
