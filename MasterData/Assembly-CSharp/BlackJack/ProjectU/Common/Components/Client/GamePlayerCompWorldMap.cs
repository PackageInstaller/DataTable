using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompWorldMap : GamePlayerCompWorldMapBase, IGamePlayerCompWorldMap, IGamePlayerCompWorldMapBase, IGamePlayerWorldMapBase, IGamePlayerComp, IGamePlayerWorldMap
{
	protected IWorldMapDataContainer m_dc;

	private GamePlayerCompBattle _0024Dgb;

	private IGamePlayerCompCampsiteBase _0024egb;

	private IGamePlayerCompBag _0024Egb;

	private HashSet<int> _0024fgb;

	public GamePlayerCompWorldMap(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dc = m_dcBase as IWorldMapDataContainer;
		_0024Dgb = m_compBattleBase as GamePlayerCompBattle;
		_0024Egb = m_compBagBase as IGamePlayerCompBag;
		_0024egb = _0024NrB()._0024aQD<IGamePlayerCompCampsiteBase>("Campsite");
		_0024fgb = new HashSet<int>();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024qKB();
		return true;
	}

	public override List<GameEventIdDefine> GetSupportEventIds()
	{
		List<GameEventIdDefine> supportEventIds = base.GetSupportEventIds();
		supportEventIds.AddUnique(GameEventIdDefine.CompleteWayPointEvent);
		supportEventIds.AddUnique(GameEventIdDefine.CampDialogComplete);
		return supportEventIds;
	}

	public override void OnEvent(GameEvent p1)
	{
		base.OnEvent(p1);
		if (p1 is GameEventDefault { m_eventId: var eventId } gameEventDefault)
		{
			switch (eventId)
			{
			case GameEventIdDefine.CompleteWayPointEvent:
			{
				int p3 = gameEventDefault.m_p1;
				_0024oKB(p3);
				break;
			}
			case GameEventIdDefine.CampDialogComplete:
			{
				int p2 = gameEventDefault.m_p1;
				_0024OKB(p2);
				break;
			}
			}
		}
	}

	private void _0024oKB(int p1)
	{
		_0024QKB();
	}

	private void _0024OKB(int p1)
	{
		_0024QKB();
	}

	public WayPointInfo _0024lED()
	{
		int p = m_dcBase._0024KcE(m_dc._0024LcE());
		return _0024eXD(p);
	}

	public WayPointInfo _0024LED(int p1)
	{
		int p2 = m_dcBase._0024KcE(p1);
		return _0024eXD(p2);
	}

	public int _0024mED()
	{
		return m_dc._0024LcE();
	}

	public int _0024MED()
	{
		int p = _0024NED();
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p);
		if (configDataWayPointChapterInfo == null)
		{
			return -1;
		}
		int num = int.MaxValue;
		foreach (int keyEventId in configDataWayPointChapterInfo.KeyEventIds)
		{
			if (!_0024fXD(keyEventId) && keyEventId < num)
			{
				num = keyEventId;
			}
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num)?.GetWayPointId() ?? (-1);
	}

	public int _0024nED(int p1)
	{
		int p2 = _0024oED(p1);
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p2);
		if (configDataWayPointChapterInfo == null)
		{
			return -1;
		}
		int num = int.MaxValue;
		foreach (int keyEventId in configDataWayPointChapterInfo.KeyEventIds)
		{
			if (!_0024fXD(keyEventId) && keyEventId < num)
			{
				num = keyEventId;
			}
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num)?.GetWayPointId() ?? (-1);
	}

	public int _0024NED()
	{
		foreach (KeyValuePair<int, Chapter> item in m_chapterId2Info)
		{
			if (item.Value._0024WNE() == WorldChapterState.Unlock)
			{
				ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(item.Key);
				if (ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID).Type._0024PNb())
				{
					return item.Key;
				}
			}
		}
		return 0;
	}

	public int _0024oED(int p1)
	{
		foreach (KeyValuePair<int, Chapter> item in m_chapterId2Info)
		{
			if (item.Value._0024WNE() == WorldChapterState.Unlock && ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(item.Key).WorldMapID == p1)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public void _0024OED(ref int p1)
	{
		_0024crc(p1);
	}

	public void _0024pED(int p1, int p2, int p3)
	{
		_0024Crc(p1, p2, p3);
	}

	public void _0024PED(int p1, int p2, int p3, bool p4, List<int> p5, List<int> p6, BattleRecord p7, int p8, bool p9)
	{
		BattleResultStatInfo battleResultStatInfo = _0024Dgb._0024QUd();
		string key = m_compBasicBase._0024qkD();
		List<int> value = new List<int>();
		if (battleResultStatInfo == null || !battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value))
		{
			value = new List<int>();
		}
		BattleStatisticsInfo p10 = null;
		if (battleResultStatInfo != null)
		{
			p10 = battleResultStatInfo._0024Sfb();
		}
		if (p8 != 0)
		{
			value.Remove(p8);
		}
		if (p9)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldRiftBattleTicketId);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			_0024Egb._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, 1, GameFunctionType.GameFunctionType_None);
		}
		_0024Arc(p1, p2, p3, p4, value, p7, p10);
		_0024pKB(p5);
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2);
		if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous)
		{
			_0024PKB(p6);
		}
	}

	public void _0024qED(IDictionary<int, int> p1)
	{
		foreach (KeyValuePair<int, int> item in p1)
		{
			_0024Arc(item.Key, item.Value, 0, p4: true, null, null, null);
		}
	}

	private void _0024pKB(List<int> p1)
	{
		if (p1 != null && p1.Count != 0)
		{
			p1.ForEach((int p2) =>
			{
				m_compBattleBase._0024YKd(p2);
			});
		}
	}

	private void _0024PKB(List<int> p1)
	{
		if (p1 != null && p1.Count != 0)
		{
			p1.ForEach((int p2) =>
			{
				m_compBattleBase._0024bld(p2);
			});
		}
	}

	public List<RandomEvent> _0024QED()
	{
		return m_dc._0024wcE();
	}

	public RandomEvent _0024rED(int p1, int p2)
	{
		return m_dc._0024VcE(p1, p2);
	}

	public List<KeyValuePair<int, int>> _0024RED(int p1)
	{
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		if (!m_worldGroupId2EventCompleteSequence.ContainsKey(p1))
		{
			return list;
		}
		foreach (int item in m_worldGroupId2EventCompleteSequence.get_Item(p1))
		{
			int value = m_dc._0024McE(item);
			list.Add(new KeyValuePair<int, int>(item, value));
		}
		return list;
	}

	private void _0024qKB()
	{
		foreach (KeyValuePair<int, ConfigDataCampDiaryScenarioGroup> item in ConfigDataLoader.Instance.GetAllConfigDataCampDiaryScenarioGroup())
		{
			if (_0024SED(item.Key))
			{
				_0024fgb.Add(item.Key);
			}
		}
	}

	public bool _0024sED(int p1)
	{
		ConfigDataCampDiaryScenarioGroup configDataCampDiaryScenarioGroup = ConfigDataLoader.Instance.GetConfigDataCampDiaryScenarioGroup(p1);
		if (configDataCampDiaryScenarioGroup == null)
		{
			return false;
		}
		foreach (GroupInfo item in configDataCampDiaryScenarioGroup.Group)
		{
			if (item.CondType == CampDiaryScenarioType.CampDiaryScenarioType_Event)
			{
				if (!_0024fXD(item.P1))
				{
					return false;
				}
			}
			else if (item.CondType == CampDiaryScenarioType.CampDiaryScenarioType_CampOperation && !_0024egb._0024CMD(item.P1))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024SED(int p1)
	{
		ConfigDataCampDiaryScenarioGroup configDataCampDiaryScenarioGroup = ConfigDataLoader.Instance.GetConfigDataCampDiaryScenarioGroup(p1);
		if (configDataCampDiaryScenarioGroup == null)
		{
			return false;
		}
		foreach (GroupInfo item in configDataCampDiaryScenarioGroup.Group)
		{
			if (item.CondType == CampDiaryScenarioType.CampDiaryScenarioType_Event)
			{
				if (_0024fXD(item.P1))
				{
					return true;
				}
			}
			else if (item.CondType == CampDiaryScenarioType.CampDiaryScenarioType_CampOperation && _0024egb._0024CMD(item.P1))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024tED(int p1)
	{
		return m_dcBase._0024KmE(p1);
	}

	public void _0024TED(int p1, int p2, int p3)
	{
		ConfigDataWayPointEventLogicFuncInfo configDataWayPointEventLogicFuncInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventLogicFuncInfo(p2);
		if (configDataWayPointEventLogicFuncInfo == null)
		{
			return;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2);
		if (configDataWayPointEventInfo != null)
		{
			GameFunctionType p4 = GameFunctionType.GameFunctionType_WorldMapEvent;
			if (configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Fortuitous)
			{
				p4 = GameFunctionType.GameFunctionType_WorldMapFortuitous;
			}
			_0024Egb._0024OiD(ItemType.ItemType_Item, configDataWayPointEventLogicFuncInfo.ItemId, 1, p4);
			_0024drc(p1, p2, p3, new List<int>());
		}
	}

	public bool _0024uED()
	{
		if (m_compBattleBase._0024kKd() != BattleType.BattleType_WayPointEvent)
		{
			return false;
		}
		int p = m_compBattleBase._0024KKd(0);
		int p2 = m_compBattleBase._0024KKd(1);
		int p3 = m_compBattleBase._0024KKd(2);
		IPointNode pointNode = _0024lXD(p);
		if (pointNode == null)
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024ooE(p2);
		if (pointEvent == null || pointEvent._0024DoE() == null)
		{
			return false;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = pointEvent._0024DoE();
		if (configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Master && configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Branch)
		{
			return false;
		}
		if (pointEvent._0024BoE(0))
		{
			List<int> p4 = null;
			List<int> p5 = null;
			_0024Erc(p3, p2: false, out p4, out p5);
			if (p4.Count == 0 && p5.Count == 0)
			{
				return false;
			}
		}
		return true;
	}

	private void _0024QKB()
	{
		foreach (KeyValuePair<int, ConfigDataCampDiaryScenarioGroup> item in ConfigDataLoader.Instance.GetAllConfigDataCampDiaryScenarioGroup())
		{
			int key = item.Key;
			if (!_0024fgb.Contains(key) && _0024SED(key))
			{
				_0024fgb.Add(key);
				GameEventDefault p = new GameEventDefault(GameEventIdDefine.CampDiaryScenarioGroupUnlock, key);
				m_compPipeBase._0024StD(p);
			}
		}
	}

	public override bool _0024UED(int p1, int p2, int p3, out int p4, List<BagItem> p5, out int p6)
	{
		if (!base._0024UED(p1, p2, p3, out p4, p5, out p6))
		{
			return false;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2);
		if (configDataWayPointEventInfo.FuncType == WayPointEventFuncType.WayPointEventFuncType_Dialog)
		{
			return true;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataWayPointEventInfo.FuncTypeParam);
		if (configDataBattleSceneInfo == null)
		{
			return true;
		}
		_0024pKB(configDataBattleSceneInfo.BattleAchievementIds);
		if (configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous)
		{
			_0024PKB(configDataBattleSceneInfo.BattleTreasureBoxIds);
		}
		return true;
	}
}
