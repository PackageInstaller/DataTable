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

	ClimbTowerWayPointInitInfo GetNextFloorWayPointInitInfo(int p1);

	IEnumerable<ClimbTowerWayPointInitInfo> GetNextFloorWayPointInitInfos();

	void SetNextFloorWayPointInitInfos(IEnumerable<ClimbTowerWayPointInitInfo> p1);

	bool SetClimbTowerWayPointInitEvent(int p1, int p2);

	bool CanMoveToNextWayPoint(int p1, out int p2);

	IEnumerable<int> GetDeadCharIds();

	void AddDeadCharIds(IEnumerable<int> p1);

	void ReviveDeadCharId(int p1, bool p2);

	IEnumerable<int> GetFormationCharIds();

	int GetCurrWayPointId();

	ClimbTowerEventInfo GetCurrEventInfo();

	void SetCurrEventInfo(ClimbTowerEventInfo p1);

	void OnCompletedWayPointEvent();

	void OnBuyTreasureCardStoreItem(int p1);

	bool IsEventCompleted(int p1);

	void OnEnterWayPoint(int p1, ClimbTowerEventInfo p2);

	int GetGameCurrencyCount(CurrencyType p1);

	void AddGameCurrencyCount(CurrencyType p1, int p2);

	IEnumerable<KeyValuePair<int, int>> GetGameTreasureCards();

	int GetGameTreasureCardCount(int p1);

	void AddGameTreasureCard(int p1);

	void OnAddGameTreasureCard(int p1, int p2);

	bool CanGetTreasureCard(ConfigDataClimbTowerTreasureCardInfo p1, out int p2);

	IEnumerable<int> GetNoDuplicateCompletedEventIds();

	void ClearNoDuplicateCompletedEventIds();

	IEnumerable<IStaticActor> GetStaticActors();

	IStaticActor GetStaticActor(int p1);

	void AddStaticActor(IStaticActor p1);

	int GetDifficulty();

	void UpdateUnlockedDifficulty();

	int GetBattleCount();

	void AddBattleCount();

	IEnumerable<int> GetUsedLimitators();

	int GetTreasureCardDropRefreshCount();
}
