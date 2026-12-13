using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicBase.Utility;

namespace ProjectU.LogicComp.Comp.Base.ClimbTower;

public class ClimbTowerGame : IClimbTowerGame
{
	protected int m_towerId;

	protected readonly IClimbTowerDataContainerBase m_dcBase;

	protected Dictionary<int, IStaticActor> m_charId2Actors = new Dictionary<int, IStaticActor>();

	public ClimbTowerGame(int _1, IClimbTowerDataContainerBase _1)
	{
		m_towerId = _1;
		m_dcBase = _1;
	}

	public int GetTowerId()
	{
		return m_towerId;
	}

	public ConfigDataClimbTowerGameInfo GetTowerConfig()
	{
		return ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(GetTowerId());
	}

	public ClimbTowerWayPointInitInfo GetNextFloorWayPointInitInfo(int _1)
	{
		return GetGameInfo().NextFloorWayPointInitInfos.Find((ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo) => climbTowerWayPointInitInfo.WayPointId == _1);
	}

	public IEnumerable<ClimbTowerWayPointInitInfo> GetNextFloorWayPointInitInfos()
	{
		return GetGameInfo().NextFloorWayPointInitInfos;
	}

	public void SetNextFloorWayPointInitInfos(IEnumerable<ClimbTowerWayPointInitInfo> _1)
	{
		m_dcBase._0024Epe(GetTowerId(), _1);
	}

	public bool SetClimbTowerWayPointInitEvent(int _1, int _1)
	{
		ClimbTowerWayPointInitInfo nextFloorWayPointInitInfo = GetNextFloorWayPointInitInfo(_1);
		if (nextFloorWayPointInitInfo == null)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(_1) == null)
		{
			DebugUtility._0024Pdb("invalid climb tower eventId, id={0}", _1);
			return false;
		}
		int initEventId = nextFloorWayPointInitInfo.InitEventId;
		if (!m_dcBase._0024Fpe(GetTowerId(), _1, _1))
		{
			return false;
		}
		DebugUtility._0024Odb("SetClimbTowerWayPointInitEvent, wayPointId={0} oldEventId={1} newEventId={2}", _1, initEventId, _1);
		return true;
	}

	public bool CanMoveToNextWayPoint(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataClimbTowerGameInfo towerConfig = GetTowerConfig();
		int currWayPointId = GetCurrWayPointId();
		if (currWayPointId == 0)
		{
			if (!towerConfig.StartPoint.Contains(_1))
			{
				_1 = 10019;
				return false;
			}
		}
		else
		{
			ConfigDataClimbTowerWayPointInfo configDataClimbTowerWayPointInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(currWayPointId);
			if (configDataClimbTowerWayPointInfo == null)
			{
				_1 = 10004;
				return false;
			}
			if (!configDataClimbTowerWayPointInfo.LinkedPoints.Contains(_1))
			{
				_1 = 10006;
				return false;
			}
		}
		ClimbTowerWayPointInitInfo nextFloorWayPointInitInfo = GetNextFloorWayPointInitInfo(_1);
		if (nextFloorWayPointInitInfo == null)
		{
			_1 = 10004;
			return false;
		}
		int initEventId = nextFloorWayPointInitInfo.InitEventId;
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(initEventId);
		if (configDataClimbTowerEventInfo == null)
		{
			_1 = 10004;
			return false;
		}
		foreach (ChooseCondInfo chooseCond in configDataClimbTowerEventInfo.ChooseConds)
		{
			switch (chooseCond.CondType)
			{
			case ClimbTowerEventChooseCondType.ClimbTowerEventChooseCondType_TreasureCard:
				if (GetGameTreasureCardCount(chooseCond.P1) <= 0)
				{
					_1 = 10021;
					return false;
				}
				break;
			case ClimbTowerEventChooseCondType.ClimbTowerEventChooseCondType_Currency:
			{
				int gameCurrencyCount = GetGameCurrencyCount((CurrencyType)chooseCond.P1);
				if (!PropertyCompare._0024Lf(chooseCond.P3, gameCurrencyCount, chooseCond.P2))
				{
					_1 = 10022;
					return false;
				}
				break;
			}
			case ClimbTowerEventChooseCondType.ClimbTowerEventChooseCondType_EventCompleted:
				if (!IsEventCompleted(chooseCond.P1))
				{
					_1 = 10023;
					return false;
				}
				break;
			}
		}
		ClimbTowerEventInfo currEventInfo = GetCurrEventInfo();
		if (currEventInfo != null && !currEventInfo.IsCompleted)
		{
			_1 = 10007;
			return false;
		}
		return true;
	}

	public IEnumerable<int> GetDeadCharIds()
	{
		return m_dcBase._0024Npe(GetTowerId());
	}

	public void AddDeadCharIds(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			DebugUtility._0024Odb("AddDeadCharIds, towerId={0} charId={1}", GetTowerId(), item);
		}
		m_dcBase._0024ope(GetTowerId(), _1);
	}

	public void ReviveDeadCharId(int _1, bool _1)
	{
		if (!GetDeadCharIds().Contains(_1))
		{
			DebugUtility._0024pdb("ReviveDeadCharId failed, character is alive,CharId={0}", _1);
			return;
		}
		m_dcBase._0024Ope(GetTowerId(), _1);
		DebugUtility._0024Odb("ReviveDeadCharId success, CharId={0}", _1);
		if (!_1)
		{
			return;
		}
		foreach (CurrencyCost item in GetTowerConfig().ReviveCharacterCost)
		{
			int gameCurrencyCount = GetGameCurrencyCount(item.CurrencyType);
			int num = ((gameCurrencyCount >= item.Count) ? item.Count : gameCurrencyCount);
			if (num > 0)
			{
				AddGameCurrencyCount(item.CurrencyType, -num);
			}
		}
	}

	public IEnumerable<int> GetFormationCharIds()
	{
		return GetGameInfo().FormationCharIds;
	}

	public int GetCurrWayPointId()
	{
		return GetGameInfo().CurrWayPointId;
	}

	public ClimbTowerEventInfo GetCurrEventInfo()
	{
		return GetGameInfo().CurrEventInfo;
	}

	public void SetCurrEventInfo(ClimbTowerEventInfo _1)
	{
		m_dcBase._0024Gpe(GetTowerId(), _1);
	}

	public void OnCompletedWayPointEvent()
	{
		ClimbTowerEventInfo currEventInfo = GetCurrEventInfo();
		if (currEventInfo == null)
		{
			DebugUtility._0024Pdb("GetCurrEventInfo failed, towerId={0}", GetTowerId());
			return;
		}
		m_dcBase._0024Ipe(GetTowerId());
		m_dcBase._0024Jpe(GetTowerId(), currEventInfo.EventId);
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(currEventInfo.EventId);
		if (configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_Battle || configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_Choose)
		{
			m_dcBase._0024Ppe(GetTowerId(), currEventInfo.EventId);
		}
	}

	public void OnBuyTreasureCardStoreItem(int _1)
	{
		ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(_1);
		m_dcBase._0024jpe(GetTowerId(), _1);
		AddGameTreasureCard(configDataClimbTowerTreasureCardItemInfo.TreasureCardId);
		int eventId = GetCurrEventInfo().EventId;
		int num = ClimbTowerDifficultyHelper._0024jGb(GetDifficulty(), eventId, configDataClimbTowerTreasureCardItemInfo.NormalPrice);
		m_dcBase._0024Hpe(GetTowerId(), configDataClimbTowerTreasureCardItemInfo.CurrencyType, -num);
		DebugUtility._0024Odb("OnBuyTreasureCardStoreItem, towerId={0} eventId={1} storeItemId={2} price={3}", GetTowerId(), eventId, _1, num);
	}

	public bool IsEventCompleted(int _1)
	{
		return GetGameInfo().CompletedEventIds.Contains(_1);
	}

	public void OnEnterWayPoint(int _1, ClimbTowerEventInfo _1)
	{
		m_dcBase._0024gpe(GetTowerId(), _1);
		m_dcBase._0024Gpe(GetTowerId(), _1);
		m_dcBase._0024fpe(GetTowerId());
		m_dcBase._0024ppe(GetTowerId(), _1);
		DebugUtility._0024Odb("OnEnterWayPoint, towerId={0} moveWayPointId={1} eventId={2}", GetTowerId(), _1, _1.EventId);
	}

	public int GetGameCurrencyCount(CurrencyType _1)
	{
		return m_dcBase._0024ipe(GetTowerId(), _1);
	}

	public void AddGameCurrencyCount(CurrencyType _1, int _1)
	{
		m_dcBase._0024Hpe(GetTowerId(), _1, _1);
		DebugUtility._0024Odb("AddGameCurrencyCount, currencyType={0} count={1}", _1, _1);
	}

	public IEnumerable<KeyValuePair<int, int>> GetGameTreasureCards()
	{
		foreach (ClimbTowerTreasureCardInfo treasureCardInfo in GetGameInfo().TreasureCardInfos)
		{
			yield return new KeyValuePair<int, int>(treasureCardInfo.TreasureId, treasureCardInfo.TreasureCount);
		}
	}

	public int GetGameTreasureCardCount(int _1)
	{
		return GetGameInfo().TreasureCardInfos.FirstOrDefault((ClimbTowerTreasureCardInfo climbTowerTreasureCardInfo) => climbTowerTreasureCardInfo.TreasureId == _1)?.TreasureCount ?? 0;
	}

	public void AddGameTreasureCard(int _1)
	{
		m_dcBase._0024hpe(GetTowerId(), _1);
		DebugUtility._0024Odb("AddGameTreasureCard, towerId={0} treasureCardId={1}", GetTowerId(), _1);
		OnAddGameTreasureCard(_1, 1);
	}

	public void OnAddGameTreasureCard(int _1, int _1)
	{
		ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(_1);
		if (configDataClimbTowerTreasureCardInfo == null)
		{
			return;
		}
		switch (configDataClimbTowerTreasureCardInfo.TreasureCardType)
		{
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_StarUp:
		{
			IStaticActor staticActor = GetStaticActor(configDataClimbTowerTreasureCardInfo.CharId.get_Item(0));
			if (staticActor != null)
			{
				int _2;
				while (_1-- > 0 && staticActor._0024eGd(out _2))
				{
				}
			}
			break;
		}
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_AddSkill:
			GetStaticActor(configDataClimbTowerTreasureCardInfo.CharId.get_Item(0))?._0024pCC(configDataClimbTowerTreasureCardInfo.P1);
			break;
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_AddPassiveSkill:
			GetStaticActor(configDataClimbTowerTreasureCardInfo.CharId.get_Item(0))?._0024SCC(configDataClimbTowerTreasureCardInfo.P1);
			break;
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_ReplaceSkill:
			GetStaticActor(configDataClimbTowerTreasureCardInfo.CharId.get_Item(0))?._0024RCC(configDataClimbTowerTreasureCardInfo.P1, configDataClimbTowerTreasureCardInfo.P2);
			break;
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_ReplacePassiveSkill:
			GetStaticActor(configDataClimbTowerTreasureCardInfo.CharId.get_Item(0))?._0024UCC(configDataClimbTowerTreasureCardInfo.P1, configDataClimbTowerTreasureCardInfo.P2);
			break;
		}
	}

	public bool CanGetTreasureCard(ConfigDataClimbTowerTreasureCardInfo _1, out int _1)
	{
		bool flag = false;
		if (_1.TreasureCardType == ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_Buff)
		{
			foreach (int item in _1.CharId)
			{
				if (GetFormationCharIds().Contains(item))
				{
					flag = true;
					break;
				}
			}
		}
		else
		{
			int value = _1.CharId.get_Item(0);
			if (GetFormationCharIds().Contains(value))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			_1 = 10025;
			return false;
		}
		if (GetGameTreasureCardCount(_1.ID) >= _1.StackLimitCount)
		{
			_1 = 10013;
			return false;
		}
		switch (_1.TreasureCardType)
		{
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_StarUp:
			if (!GetStaticActor(_1.CharId.get_Item(0))._0024DGd(out _1))
			{
				return false;
			}
			break;
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_AddSkill:
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_AddPassiveSkill:
		{
			IStaticActor staticActor = GetStaticActor(_1.CharId.get_Item(0));
			int num = staticActor._0024OCC().Count() + staticActor._0024sCC().Count();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
			if (num >= configDataConfigableConstInt)
			{
				_1 = 3210;
				return false;
			}
			break;
		}
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_ReplaceSkill:
			if (!GetStaticActor(_1.CharId.get_Item(0))._0024OCC().Contains(_1.P1))
			{
				_1 = 10026;
				return false;
			}
			break;
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_ReplacePassiveSkill:
			if (!GetStaticActor(_1.CharId.get_Item(0))._0024sCC().Contains(_1.P1))
			{
				_1 = 10027;
				return false;
			}
			break;
		}
		_1 = 0;
		return true;
	}

	public IEnumerable<int> GetNoDuplicateCompletedEventIds()
	{
		return m_dcBase._0024Qpe(GetTowerId());
	}

	public void ClearNoDuplicateCompletedEventIds()
	{
		m_dcBase._0024qpe(GetTowerId());
	}

	public IEnumerable<IStaticActor> GetStaticActors()
	{
		return m_charId2Actors.Values;
	}

	public IStaticActor GetStaticActor(int _1)
	{
		if (!m_charId2Actors.TryGetValue(_1, out var value))
		{
			DebugUtility._0024Odb("ClimbTowerGame.GetStaticActor failed. id：" + _1);
		}
		return value;
	}

	public void AddStaticActor(IStaticActor _1)
	{
		if (!m_charId2Actors.ContainsKey(_1._0024QeC()))
		{
			m_charId2Actors.Add(_1._0024QeC(), _1);
		}
	}

	public int GetDifficulty()
	{
		return GetGameInfo().Difficulty;
	}

	public void UpdateUnlockedDifficulty()
	{
		if (GetUsedLimitatorsCount() > 0)
		{
			return;
		}
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(GetDifficulty());
		if (configDataClimbTowerDifficultyInfo != null)
		{
			ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo2 = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(configDataClimbTowerDifficultyInfo.UnlockDifficulty);
			if (configDataClimbTowerDifficultyInfo2 != null)
			{
				m_dcBase._0024kpe(m_towerId, configDataClimbTowerDifficultyInfo2.ID);
			}
		}
	}

	public int GetBattleCount()
	{
		return GetGameInfo().BattleCount;
	}

	public void AddBattleCount()
	{
		m_dcBase._0024rpe(m_towerId);
	}

	public IEnumerable<int> GetUsedLimitators()
	{
		return GetGameInfo().UsedLimitators;
	}

	public int GetTreasureCardDropRefreshCount()
	{
		return GetGameInfo().TreasureCardDropRefreshCount;
	}

	public ClimbTowerSingleGameInfo GetGameInfo()
	{
		return m_dcBase._0024epe(m_towerId);
	}

	private int GetUsedLimitatorsCount()
	{
		return GetGameInfo().UsedLimitators.Count;
	}
}
