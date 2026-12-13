using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerMountain : IGamePlayerMountainBase
{
	int _0024Iyd();

	void _0024jyd(bool _1, List<BagItem> _1, List<BagItem> _1, BattleRecord _1);

	void _0024Jyd(int _1, DateTime _1, Queue<MountainBattleNodeInfo> _1, Queue<MountainEventNodeInfo> _1);

	int _0024kyd();

	MountainCurrentNodeState _0024Kyd();

	Dictionary<int, int> _0024lyd();

	MountainSeasonStatisticsInfo _0024Lyd();

	List<MountainNodeInfo> _0024myd();

	MountainSeasonState _0024Myd();

	int _0024nyd();

	void _0024Nyd(int _1, List<BagItem> _1);
}
