using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace ProjectU.LogicComp.Comp.Base.ClimbTower;

public interface IClimbTowerGame
{
	int GetTowerId();

	ConfigDataClimbTowerGameInfo GetTowerConfig();

	ClimbTowerSingleGameInfo GetGameInfo();

	ClimbTowerWayPointInitInfo GetNextFloorWayPointInitInfo(int _1);

	IEnumerable<ClimbTowerWayPointInitInfo> GetNextFloorWayPointInitInfos();

	void SetNextFloorWayPointInitInfos(IEnumerable<ClimbTowerWayPointInitInfo> _1);

	bool SetClimbTowerWayPointInitEvent(int _1, int _1);

	bool CanMoveToNextWayPoint(int _1, out int _1);

	IEnumerable<int> GetDeadCharIds();

	void AddDeadCharIds(IEnumerable<int> _1);

	void ReviveDeadCharId(int _1, bool _1);

	IEnumerable<int> GetFormationCharIds();

	int GetCurrWayPointId();

	ClimbTowerEventInfo GetCurrEventInfo();

	void SetCurrEventInfo(ClimbTowerEventInfo _1);

	void OnCompletedWayPointEvent();

	void OnBuyTreasureCardStoreItem(int _1);

	bool IsEventCompleted(int _1);

	void OnEnterWayPoint(int _1, ClimbTowerEventInfo _1);

	int GetGameCurrencyCount(CurrencyType _1);

	void AddGameCurrencyCount(CurrencyType _1, int _1);

	IEnumerable<KeyValuePair<int, int>> GetGameTreasureCards();

	int GetGameTreasureCardCount(int _1);

	void AddGameTreasureCard(int _1);

	void OnAddGameTreasureCard(int _1, int _1);

	bool CanGetTreasureCard(ConfigDataClimbTowerTreasureCardInfo _1, out int _1);

	IEnumerable<int> GetNoDuplicateCompletedEventIds();

	void ClearNoDuplicateCompletedEventIds();

	IEnumerable<IStaticActor> GetStaticActors();

	IStaticActor GetStaticActor(int _1);

	void AddStaticActor(IStaticActor _1);

	int GetDifficulty();

	void UpdateUnlockedDifficulty();

	int GetBattleCount();

	void AddBattleCount();

	IEnumerable<int> GetUsedLimitators();

	int GetTreasureCardDropRefreshCount();
}
