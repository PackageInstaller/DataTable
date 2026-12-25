using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerMountain : IGamePlayerMountainBase
{
	int _0024Kzd();

	void _0024lzd(bool p1, List<BagItem> p2, List<BagItem> p3, BattleRecord p4);

	void _0024Lzd(int p1, DateTime p2, Queue<MountainBattleNodeInfo> p3, Queue<MountainEventNodeInfo> p4);

	int _0024mzd();

	MountainCurrentNodeState _0024Mzd();

	Dictionary<int, int> _0024nzd();

	MountainSeasonStatisticsInfo _0024Nzd();

	List<MountainNodeInfo> _0024ozd();

	MountainSeasonState _0024Ozd();

	int _0024pzd();

	void _0024Pzd(int p1, List<BagItem> p2);
}
