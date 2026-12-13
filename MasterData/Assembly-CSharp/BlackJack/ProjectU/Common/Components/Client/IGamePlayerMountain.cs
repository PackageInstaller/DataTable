using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerMountain : IGamePlayerMountainBase
{
	int _0024Ytd();

	void _0024ztd(bool _1, List<BagItem> _1, List<BagItem> _1, BattleRecord _1);

	void _0024Ztd(int _1, DateTime _1, Queue<MountainBattleNodeInfo> _1, Queue<MountainEventNodeInfo> _1);

	int _0024aTd();

	MountainCurrentNodeState _0024ATd();

	Dictionary<int, int> _0024bTd();

	MountainSeasonStatisticsInfo _0024BTd();

	List<MountainNodeInfo> _0024cTd();

	MountainSeasonState _0024CTd();

	int _0024dTd();

	void _0024DTd(int _1, List<BagItem> _1);
}
