using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCompPeakArena : IGamePlayerPeakArena, IGamePlayerPeakArenaBase, IGamePlayerCompPeakArenaBase, IGamePlayerComp
{
	void _0024yZd(string p1, List<int> p2);

	void _0024YZd(string p1, BattleType p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4, List<CharInstanceInfo> p5);

	void _0024zZd(string p1, BattleType p2, List<int> p3, List<int> p4, List<int> p5);

	void _0024ZZd();

	void _0024aaD(List<int> p1);

	void _0024baD(string p1, BattleType p2, List<int> p3, List<int> p4);

	void _0024BaD(int p1, int p2, string p3);

	void _0024caD(string p1, List<int> p2, List<CharInstanceInfo> p3);
}
