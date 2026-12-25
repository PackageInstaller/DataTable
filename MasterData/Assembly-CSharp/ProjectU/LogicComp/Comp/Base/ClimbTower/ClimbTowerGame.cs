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

	public ClimbTowerGame(int p1, IClimbTowerDataContainerBase p2)
	{
		m_towerId = p1;
		m_dcBase = p2;
	}

	public int GetTowerId()
	{
		return m_towerId;
	}

	public ConfigDataClimbTowerGameInfo GetTowerConfig()
	{
		return ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(GetTowerId());
	}

	public ClimbTowerWayPointInitInfo GetNextFloorWayPointInitInfo(int p1)
	{
		return GetGameInfo().NextFloorWayPointInitInfos.Find((ClimbTowerWayPointInitInfo climbTowerWayPointInitInfo) => climbTowerWayPointInitInfo.WayPointId == p1);
	}

	public IEnumerable<ClimbTowerWayPointInitInfo> GetNextFloorWayPointInitInfos()
	{
		return GetGameInfo().NextFloorWayPointInitInfos;
	}

	public void SetNextFloorWayPointInitInfos(IEnumerable<ClimbTowerWayPointInitInfo> p1)
	{
		m_dcBase._0024NWe(GetTowerId(), p1);
	}

	public bool SetClimbTowerWayPointInitEvent(int p1, int p2)
	{
		ClimbTowerWayPointInitInfo nextFloorWayPointInitInfo = GetNextFloorWayPointInitInfo(p1);
		if (nextFloorWayPointInitInfo == null)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(p2) == null)
		{
			DebugUtility._0024WDb("invalid climb tower eventId, id={0}", p2);
			return false;
		}
		int initEventId = nextFloorWayPointInitInfo.InitEventId;
		if (!m_dcBase._0024OWe(GetTowerId(), p1, p2))
		{
			return false;
		}
		DebugUtility._0024VDb("SetClimbTowerWayPointInitEvent, wayPointId={0} oldEventId={1} newEventId={2}", p1, initEventId, p2);
		return true;
	}

	public bool CanMoveToNextWayPoint(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataClimbTowerGameInfo towerConfig = GetTowerConfig();
		int currWayPointId = GetCurrWayPointId();
		if (currWayPointId == 0)
		{
			if (!towerConfig.StartPoint.Contains(p1))
			{
				p2 = 10019;
				return false;
			}
		}
		else
		{
			ConfigDataClimbTowerWayPointInfo configDataClimbTowerWayPointInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerWayPointInfo(currWayPointId);
			if (configDataClimbTowerWayPointInfo == null)
			{
				p2 = 10004;
				return false;
			}
			if (!configDataClimbTowerWayPointInfo.LinkedPoints.Contains(p1))
			{
				p2 = 10006;
				return false;
			}
		}
		ClimbTowerWayPointInitInfo nextFloorWayPointInitInfo = GetNextFloorWayPointInitInfo(p1);
		if (nextFloorWayPointInitInfo == null)
		{
			p2 = 10004;
			return false;
		}
		int initEventId = nextFloorWayPointInitInfo.InitEventId;
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(initEventId);
		if (configDataClimbTowerEventInfo == null)
		{
			p2 = 10004;
			return false;
		}
		foreach (ChooseCondInfo chooseCond in configDataClimbTowerEventInfo.ChooseConds)
		{
			switch (chooseCond.CondType)
			{
			case ClimbTowerEventChooseCondType.ClimbTowerEventChooseCondType_TreasureCard:
				if (GetGameTreasureCardCount(chooseCond.P1) <= 0)
				{
					p2 = 10021;
					return false;
				}
				break;
			case ClimbTowerEventChooseCondType.ClimbTowerEventChooseCondType_Currency:
			{
				int gameCurrencyCount = GetGameCurrencyCount((CurrencyType)chooseCond.P1);
				if (!PropertyCompare._0024mf(chooseCond.P3, gameCurrencyCount, chooseCond.P2))
				{
					p2 = 10022;
					return false;
				}
				break;
			}
			case ClimbTowerEventChooseCondType.ClimbTowerEventChooseCondType_EventCompleted:
				if (!IsEventCompleted(chooseCond.P1))
				{
					p2 = 10023;
					return false;
				}
				break;
			}
		}
		ClimbTowerEventInfo currEventInfo = GetCurrEventInfo();
		if (currEventInfo != null && !currEventInfo.IsCompleted)
		{
			p2 = 10007;
			return false;
		}
		return true;
	}

	public IEnumerable<int> GetDeadCharIds()
	{
		return m_dcBase._0024WWe(GetTowerId());
	}

	public void AddDeadCharIds(IEnumerable<int> p1)
	{
		foreach (int item in p1)
		{
			DebugUtility._0024VDb("AddDeadCharIds, towerId={0} charId={1}", GetTowerId(), item);
		}
		m_dcBase._0024xWe(GetTowerId(), p1);
	}

	public void ReviveDeadCharId(int p1, bool p2)
	{
		if (!GetDeadCharIds().Contains(p1))
		{
			DebugUtility._0024wDb("ReviveDeadCharId failed, character is alive,CharId={0}", p1);
			return;
		}
		m_dcBase._0024XWe(GetTowerId(), p1);
		DebugUtility._0024VDb("ReviveDeadCharId success, CharId={0}", p1);
		if (!p2)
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

	public void SetCurrEventInfo(ClimbTowerEventInfo p1)
	{
		m_dcBase._0024PWe(GetTowerId(), p1);
	}

	public void OnCompletedWayPointEvent()
	{
		ClimbTowerEventInfo currEventInfo = GetCurrEventInfo();
		if (currEventInfo == null)
		{
			DebugUtility._0024WDb("GetCurrEventInfo failed, towerId={0}", GetTowerId());
			return;
		}
		m_dcBase._0024RWe(GetTowerId());
		m_dcBase._0024SWe(GetTowerId(), currEventInfo.EventId);
		ConfigDataClimbTowerEventInfo configDataClimbTowerEventInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerEventInfo(currEventInfo.EventId);
		if (configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_Battle || configDataClimbTowerEventInfo.EventType == ClimbTowerEventType.ClimbTowerEventType_Choose)
		{
			m_dcBase._0024YWe(GetTowerId(), currEventInfo.EventId);
		}
	}

	public void OnBuyTreasureCardStoreItem(int p1)
	{
		ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(p1);
		m_dcBase._0024sWe(GetTowerId(), p1);
		AddGameTreasureCard(configDataClimbTowerTreasureCardItemInfo.TreasureCardId);
		int eventId = GetCurrEventInfo().EventId;
		int num = ClimbTowerDifficultyHelper._0024Rhb(GetDifficulty(), eventId, configDataClimbTowerTreasureCardItemInfo.NormalPrice);
		m_dcBase._0024QWe(GetTowerId(), configDataClimbTowerTreasureCardItemInfo.CurrencyType, -num);
		DebugUtility._0024VDb("OnBuyTreasureCardStoreItem, towerId={0} eventId={1} storeItemId={2} price={3}", GetTowerId(), eventId, p1, num);
	}

	public bool IsEventCompleted(int p1)
	{
		return GetGameInfo().CompletedEventIds.Contains(p1);
	}

	public void OnEnterWayPoint(int p1, ClimbTowerEventInfo p2)
	{
		m_dcBase._0024pWe(GetTowerId(), p1);
		m_dcBase._0024PWe(GetTowerId(), p2);
		m_dcBase._0024oWe(GetTowerId());
		m_dcBase._0024yWe(GetTowerId(), p1);
		DebugUtility._0024VDb("OnEnterWayPoint, towerId={0} moveWayPointId={1} eventId={2}", GetTowerId(), p1, p2.EventId);
	}

	public int GetGameCurrencyCount(CurrencyType p1)
	{
		return m_dcBase._0024rWe(GetTowerId(), p1);
	}

	public void AddGameCurrencyCount(CurrencyType p1, int p2)
	{
		m_dcBase._0024QWe(GetTowerId(), p1, p2);
		DebugUtility._0024VDb("AddGameCurrencyCount, currencyType={0} count={1}", p1, p2);
	}

	public IEnumerable<KeyValuePair<int, int>> GetGameTreasureCards()
	{
		foreach (ClimbTowerTreasureCardInfo treasureCardInfo in GetGameInfo().TreasureCardInfos)
		{
			yield return new KeyValuePair<int, int>(treasureCardInfo.TreasureId, treasureCardInfo.TreasureCount);
		}
	}

	public int GetGameTreasureCardCount(int p1)
	{
		return GetGameInfo().TreasureCardInfos.FirstOrDefault((ClimbTowerTreasureCardInfo climbTowerTreasureCardInfo) => climbTowerTreasureCardInfo.TreasureId == p1)?.TreasureCount ?? 0;
	}

	public void AddGameTreasureCard(int p1)
	{
		m_dcBase._0024qWe(GetTowerId(), p1);
		DebugUtility._0024VDb("AddGameTreasureCard, towerId={0} treasureCardId={1}", GetTowerId(), p1);
		OnAddGameTreasureCard(p1, 1);
	}

	public void OnAddGameTreasureCard(int p1, int p2)
	{
		ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(p1);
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
				int p3;
				while (p2-- > 0 && staticActor._0024Imd(out p3))
				{
				}
			}
			break;
		}
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_AddSkill:
			GetStaticActor(configDataClimbTowerTreasureCardInfo.CharId.get_Item(0))?._0024GiC(configDataClimbTowerTreasureCardInfo.P1);
			break;
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_AddPassiveSkill:
			GetStaticActor(configDataClimbTowerTreasureCardInfo.CharId.get_Item(0))?._0024kiC(configDataClimbTowerTreasureCardInfo.P1);
			break;
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_ReplaceSkill:
			GetStaticActor(configDataClimbTowerTreasureCardInfo.CharId.get_Item(0))?._0024jiC(configDataClimbTowerTreasureCardInfo.P1, configDataClimbTowerTreasureCardInfo.P2);
			break;
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_ReplacePassiveSkill:
			GetStaticActor(configDataClimbTowerTreasureCardInfo.CharId.get_Item(0))?._0024miC(configDataClimbTowerTreasureCardInfo.P1, configDataClimbTowerTreasureCardInfo.P2);
			break;
		}
	}

	public bool CanGetTreasureCard(ConfigDataClimbTowerTreasureCardInfo p1, out int p2)
	{
		bool flag = false;
		if (p1.TreasureCardType == ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_Buff)
		{
			foreach (int item in p1.CharId)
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
			int value = p1.CharId.get_Item(0);
			if (GetFormationCharIds().Contains(value))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			p2 = 10025;
			return false;
		}
		if (GetGameTreasureCardCount(p1.ID) >= p1.StackLimitCount)
		{
			p2 = 10013;
			return false;
		}
		switch (p1.TreasureCardType)
		{
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_StarUp:
			if (!GetStaticActor(p1.CharId.get_Item(0))._0024imd(out p2))
			{
				return false;
			}
			break;
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_AddSkill:
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_AddPassiveSkill:
		{
			IStaticActor staticActor = GetStaticActor(p1.CharId.get_Item(0));
			int num = staticActor._0024giC().Count() + staticActor._0024JiC().Count();
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
			if (num >= configDataConfigableConstInt)
			{
				p2 = 3210;
				return false;
			}
			break;
		}
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_ReplaceSkill:
			if (!GetStaticActor(p1.CharId.get_Item(0))._0024giC().Contains(p1.P1))
			{
				p2 = 10026;
				return false;
			}
			break;
		case ClimbTowerTreasureCardType.ClimbTowerTreasureCardType_ReplacePassiveSkill:
			if (!GetStaticActor(p1.CharId.get_Item(0))._0024JiC().Contains(p1.P1))
			{
				p2 = 10027;
				return false;
			}
			break;
		}
		p2 = 0;
		return true;
	}

	public IEnumerable<int> GetNoDuplicateCompletedEventIds()
	{
		return m_dcBase._0024ZWe(GetTowerId());
	}

	public void ClearNoDuplicateCompletedEventIds()
	{
		m_dcBase._0024zWe(GetTowerId());
	}

	public IEnumerable<IStaticActor> GetStaticActors()
	{
		return m_charId2Actors.Values;
	}

	public IStaticActor GetStaticActor(int p1)
	{
		if (!m_charId2Actors.TryGetValue(p1, out var value))
		{
			DebugUtility._0024VDb("ClimbTowerGame.GetStaticActor failed. id：" + p1);
		}
		return value;
	}

	public void AddStaticActor(IStaticActor p1)
	{
		if (!m_charId2Actors.ContainsKey(p1._0024IJC()))
		{
			m_charId2Actors.Add(p1._0024IJC(), p1);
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
				m_dcBase._0024tWe(m_towerId, configDataClimbTowerDifficultyInfo2.ID);
			}
		}
	}

	public int GetBattleCount()
	{
		return GetGameInfo().BattleCount;
	}

	public void AddBattleCount()
	{
		m_dcBase._0024axe(m_towerId);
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
		return m_dcBase._0024nWe(m_towerId);
	}

	private int GetUsedLimitatorsCount()
	{
		return GetGameInfo().UsedLimitators.Count;
	}
}
