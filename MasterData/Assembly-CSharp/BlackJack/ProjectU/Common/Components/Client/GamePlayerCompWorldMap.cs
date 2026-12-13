using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompWorldMap : GamePlayerCompWorldMapBase, IGamePlayerCompWorldMap, IGamePlayerCompWorldMapBase, IGamePlayerWorldMapBase, IGamePlayerComp, IGamePlayerWorldMap
{
	protected IWorldMapDataContainer m_dc;

	private GamePlayerCompBattle _0024iDb;

	private IGamePlayerCompCampsiteBase _0024IDb;

	private IGamePlayerCompBag _0024jDb;

	private HashSet<int> _0024JDb;

	public GamePlayerCompWorldMap(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dc = m_dcBase as IWorldMapDataContainer;
		_0024iDb = m_compBattleBase as GamePlayerCompBattle;
		_0024jDb = m_compBagBase as IGamePlayerCompBag;
		_0024IDb = _0024kPB()._0024ikD<IGamePlayerCompCampsiteBase>("Campsite");
		_0024JDb = new HashSet<int>();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024IjB();
		return true;
	}

	public override List<GameEventIdDefine> GetSupportEventIds()
	{
		List<GameEventIdDefine> supportEventIds = base.GetSupportEventIds();
		supportEventIds.AddUnique(GameEventIdDefine.CompleteWayPointEvent);
		supportEventIds.AddUnique(GameEventIdDefine.CampDialogComplete);
		return supportEventIds;
	}

	public override void OnEvent(GameEvent _1)
	{
		base.OnEvent(_1);
		if (_1 is GameEventDefault { m_eventId: var eventId } gameEventDefault)
		{
			switch (eventId)
			{
			case GameEventIdDefine.CompleteWayPointEvent:
			{
				int p2 = gameEventDefault.m_p1;
				_0024GjB(p2);
				break;
			}
			case GameEventIdDefine.CampDialogComplete:
			{
				int p = gameEventDefault.m_p1;
				_0024hjB(p);
				break;
			}
			}
		}
	}

	private void _0024GjB(int _1)
	{
		_0024jjB();
	}

	private void _0024hjB(int _1)
	{
		_0024jjB();
	}

	public WayPointInfo _0024LYd()
	{
		int num = m_dcBase._0024BUe(m_dc._0024CUe());
		return _0024KrD(num);
	}

	public WayPointInfo _0024mYd(int _1)
	{
		int num = m_dcBase._0024BUe(_1);
		return _0024KrD(num);
	}

	public int _0024MYd()
	{
		return m_dc._0024CUe();
	}

	public int _0024nYd()
	{
		int num = _0024oYd();
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(num);
		if (configDataWayPointChapterInfo == null)
		{
			return -1;
		}
		int num2 = int.MaxValue;
		foreach (int keyEventId in configDataWayPointChapterInfo.KeyEventIds)
		{
			if (!_0024LrD(keyEventId) && keyEventId < num2)
			{
				num2 = keyEventId;
			}
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num2)?.GetWayPointId() ?? (-1);
	}

	public int _0024NYd(int _1)
	{
		int num = _0024OYd(_1);
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(num);
		if (configDataWayPointChapterInfo == null)
		{
			return -1;
		}
		int num2 = int.MaxValue;
		foreach (int keyEventId in configDataWayPointChapterInfo.KeyEventIds)
		{
			if (!_0024LrD(keyEventId) && keyEventId < num2)
			{
				num2 = keyEventId;
			}
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num2)?.GetWayPointId() ?? (-1);
	}

	public int _0024oYd()
	{
		foreach (KeyValuePair<int, Chapter> item in m_chapterId2Info)
		{
			if (item.Value._0024OfE() == WorldChapterState.Unlock)
			{
				ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(item.Key);
				if (ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID).Type._0024gnb())
				{
					return item.Key;
				}
			}
		}
		return 0;
	}

	public int _0024OYd(int _1)
	{
		foreach (KeyValuePair<int, Chapter> item in m_chapterId2Info)
		{
			if (item.Value._0024OfE() == WorldChapterState.Unlock && ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(item.Key).WorldMapID == _1)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public void _0024pYd(ref int _1)
	{
		_0024qmc(_1);
	}

	public void _0024PYd(int _1, int _1, int _1)
	{
		_0024Qmc(_1, _1, _1);
	}

	public void _0024qYd(int _1, int _1, int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, int _1, bool _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024iDb._0024Kpd();
		string key = m_compBasicBase._0024PeD();
		List<int> value = new List<int>();
		if (battleResultStatInfo == null || !battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value))
		{
			value = new List<int>();
		}
		BattleStatisticsInfo battleStatisticsInfo = null;
		if (battleResultStatInfo != null)
		{
			battleStatisticsInfo = battleResultStatInfo._0024lEb();
		}
		if (_1 != 0)
		{
			value.Remove(_1);
		}
		if (_1)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldRiftBattleTicketId);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			_0024jDb._0024ocD(configDataItemInfo.ItemType, configDataItemInfo.ID, 1, GameFunctionType.GameFunctionType_None);
		}
		_0024Omc(_1, _1, _1, _1, value, _1, battleStatisticsInfo);
		_0024HjB(_1);
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous)
		{
			_0024ijB(_1);
		}
	}

	public void _0024QYd(IDictionary<int, int> _1)
	{
		foreach (KeyValuePair<int, int> item in _1)
		{
			_0024Omc(item.Key, item.Value, 0, _1: true, null, null, null);
		}
	}

	private void _0024HjB(List<int> _1)
	{
		if (_1 != null && _1.Count != 0)
		{
			_1.ForEach((int num) =>
			{
				m_compBattleBase._0024Ufd(num);
			});
		}
	}

	private void _0024ijB(List<int> _1)
	{
		if (_1 != null && _1.Count != 0)
		{
			_1.ForEach((int num) =>
			{
				m_compBattleBase._0024xfd(num);
			});
		}
	}

	public List<RandomEvent> _0024rYd()
	{
		return m_dc._0024nUe();
	}

	public RandomEvent _0024RYd(int _1, int _1)
	{
		return m_dc._0024MUe(_1, _1);
	}

	public List<KeyValuePair<int, int>> _0024sYd(int _1)
	{
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		if (!m_worldGroupId2EventCompleteSequence.ContainsKey(_1))
		{
			return list;
		}
		foreach (int item in m_worldGroupId2EventCompleteSequence.get_Item(_1))
		{
			int value = m_dc._0024DUe(item);
			list.Add(new KeyValuePair<int, int>(item, value));
		}
		return list;
	}

	private void _0024IjB()
	{
		foreach (KeyValuePair<int, ConfigDataCampDiaryScenarioGroup> item in ConfigDataLoader.Instance.GetAllConfigDataCampDiaryScenarioGroup())
		{
			if (_0024tYd(item.Key))
			{
				_0024JDb.Add(item.Key);
			}
		}
	}

	public bool _0024SYd(int _1)
	{
		ConfigDataCampDiaryScenarioGroup configDataCampDiaryScenarioGroup = ConfigDataLoader.Instance.GetConfigDataCampDiaryScenarioGroup(_1);
		if (configDataCampDiaryScenarioGroup == null)
		{
			return false;
		}
		foreach (GroupInfo item in configDataCampDiaryScenarioGroup.Group)
		{
			if (item.CondType == CampDiaryScenarioType.CampDiaryScenarioType_Event)
			{
				if (!_0024LrD(item.P1))
				{
					return false;
				}
			}
			else if (item.CondType == CampDiaryScenarioType.CampDiaryScenarioType_CampOperation && !_0024IDb._0024cGD(item.P1))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024tYd(int _1)
	{
		ConfigDataCampDiaryScenarioGroup configDataCampDiaryScenarioGroup = ConfigDataLoader.Instance.GetConfigDataCampDiaryScenarioGroup(_1);
		if (configDataCampDiaryScenarioGroup == null)
		{
			return false;
		}
		foreach (GroupInfo item in configDataCampDiaryScenarioGroup.Group)
		{
			if (item.CondType == CampDiaryScenarioType.CampDiaryScenarioType_Event)
			{
				if (_0024LrD(item.P1))
				{
					return true;
				}
			}
			else if (item.CondType == CampDiaryScenarioType.CampDiaryScenarioType_CampOperation && _0024IDb._0024cGD(item.P1))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024TYd(int _1)
	{
		return m_dcBase._0024CDE(_1);
	}

	public void _0024uYd(int _1, int _1, int _1)
	{
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(_1);
		if (configDataWayPointEventLogicFuncInfo == null)
		{
			return;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo != null)
		{
			GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_WorldMapEvent;
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				gameFunctionType = GameFunctionType.GameFunctionType_WorldMapFortuitous;
			}
			_0024jDb._0024ocD(ItemType.ItemType_Item, configDataWayPointEventLogicFuncInfo.ItemId, 1, gameFunctionType);
			_0024rmc(_1, _1, _1, new List<int>());
		}
	}

	public bool _0024UYd()
	{
		if (m_compBattleBase._0024gfd() != BattleType.BattleType_WayPointEvent)
		{
			return false;
		}
		int num = m_compBattleBase._0024Gfd(0);
		int num2 = m_compBattleBase._0024Gfd(1);
		int num3 = m_compBattleBase._0024Gfd(2);
		IPointNode pointNode = _0024RrD(num);
		if (pointNode == null)
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024gFE(num2);
		if (pointEvent == null || pointEvent._0024VfE() == null)
		{
			return false;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = pointEvent._0024VfE();
		if (configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Master && configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Branch)
		{
			return false;
		}
		if (pointEvent._0024TfE(0))
		{
			List<int>  = null;
			List<int> _2 = null;
			_0024Smc(num3, _1: false, out , out _2);
			if (.Count == 0 && _2.Count == 0)
			{
				return false;
			}
		}
		return true;
	}

	private void _0024jjB()
	{
		foreach (KeyValuePair<int, ConfigDataCampDiaryScenarioGroup> item in ConfigDataLoader.Instance.GetAllConfigDataCampDiaryScenarioGroup())
		{
			int key = item.Key;
			if (!_0024JDb.Contains(key) && _0024tYd(key))
			{
				_0024JDb.Add(key);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CampDiaryScenarioGroupUnlock, key);
				m_compPipeBase._0024AnD(gameEventDefault);
			}
		}
	}

	public override bool _0024vYd(int _1, int _1, int _1, out int _1, List<BagItem> _1, out int _1)
	{
		if (!base._0024vYd(_1, _1, _1, out _1, _1, out _1))
		{
			return false;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Dialog)
		{
			return true;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataWayPointEventInfo.FuncTypeParam);
		if (configDataBattleSceneInfo == null)
		{
			return true;
		}
		_0024HjB(configDataBattleSceneInfo.BattleAchievementIds);
		if (configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous)
		{
			_0024ijB(configDataBattleSceneInfo.BattleTreasureBoxIds);
		}
		return true;
	}
}
