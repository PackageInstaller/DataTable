using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompWorldMap : GamePlayerCompWorldMapBase, IGamePlayerCompWorldMap, IGamePlayerCompWorldMapBase, IGamePlayerWorldMapBase, IGamePlayerComp, IGamePlayerWorldMap
{
	protected IWorldMapDataContainer m_dc;

	private GamePlayerCompBattle _0024gFb;

	private IGamePlayerCompCampsiteBase _0024GFb;

	private IGamePlayerCompBag _0024hFb;

	private HashSet<int> _0024HFb;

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
		_0024gFb = m_compBattleBase as GamePlayerCompBattle;
		_0024hFb = m_compBagBase as IGamePlayerCompBag;
		_0024GFb = _0024fQB()._0024ypD<IGamePlayerCompCampsiteBase>("Campsite");
		_0024HFb = new HashSet<int>();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024HkB();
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
				_0024FkB(p2);
				break;
			}
			case GameEventIdDefine.CampDialogComplete:
			{
				int p = gameEventDefault.m_p1;
				_0024gkB(p);
				break;
			}
			}
		}
	}

	private void _0024FkB(int _1)
	{
		_0024ikB();
	}

	private void _0024gkB(int _1)
	{
		_0024ikB();
	}

	public WayPointInfo _0024jDD()
	{
		int num = m_dcBase._0024VAE(m_dc._0024WAE());
		return _0024cWD(num);
	}

	public WayPointInfo _0024JDD(int _1)
	{
		int num = m_dcBase._0024VAE(_1);
		return _0024cWD(num);
	}

	public int _0024kDD()
	{
		return m_dc._0024WAE();
	}

	public int _0024KDD()
	{
		int num = _0024LDD();
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(num);
		if (configDataWayPointChapterInfo == null)
		{
			return -1;
		}
		int num2 = int.MaxValue;
		foreach (int keyEventId in configDataWayPointChapterInfo.KeyEventIds)
		{
			if (!_0024dWD(keyEventId) && keyEventId < num2)
			{
				num2 = keyEventId;
			}
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num2)?.GetWayPointId() ?? (-1);
	}

	public int _0024lDD(int _1)
	{
		int num = _0024mDD(_1);
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(num);
		if (configDataWayPointChapterInfo == null)
		{
			return -1;
		}
		int num2 = int.MaxValue;
		foreach (int keyEventId in configDataWayPointChapterInfo.KeyEventIds)
		{
			if (!_0024dWD(keyEventId) && keyEventId < num2)
			{
				num2 = keyEventId;
			}
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num2)?.GetWayPointId() ?? (-1);
	}

	public int _0024LDD()
	{
		foreach (KeyValuePair<int, Chapter> item in m_chapterId2Info)
		{
			if (item.Value._0024fME() == WorldChapterState.Unlock)
			{
				ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(item.Key);
				if (ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID).Type._0024Jnb())
				{
					return item.Key;
				}
			}
		}
		return 0;
	}

	public int _0024mDD(int _1)
	{
		foreach (KeyValuePair<int, Chapter> item in m_chapterId2Info)
		{
			if (item.Value._0024fME() == WorldChapterState.Unlock && ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(item.Key).WorldMapID == _1)
			{
				return item.Key;
			}
		}
		return 0;
	}

	public void _0024MDD(ref int _1)
	{
		_0024iqc(_1);
	}

	public void _0024nDD(int _1, int _1, int _1)
	{
		_0024Iqc(_1, _1, _1);
	}

	public void _0024NDD(int _1, int _1, int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, int _1, bool _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024gFb._0024OTd();
		string key = m_compBasicBase._0024ojD();
		List<int> value = new List<int>();
		if (battleResultStatInfo == null || !battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value))
		{
			value = new List<int>();
		}
		BattleStatisticsInfo battleStatisticsInfo = null;
		if (battleResultStatInfo != null)
		{
			battleStatisticsInfo = battleResultStatInfo._0024MEb();
		}
		if (_1 != 0)
		{
			value.Remove(_1);
		}
		if (_1)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldRiftBattleTicketId);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			_0024hFb._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, 1, GameFunctionType.GameFunctionType_None);
		}
		_0024Gqc(_1, _1, _1, _1, value, _1, battleStatisticsInfo);
		_0024GkB(_1);
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous)
		{
			_0024hkB(_1);
		}
	}

	public void _0024oDD(IDictionary<int, int> _1)
	{
		foreach (KeyValuePair<int, int> item in _1)
		{
			_0024Gqc(item.Key, item.Value, 0, _1: true, null, null, null);
		}
	}

	private void _0024GkB(List<int> _1)
	{
		if (_1 != null && _1.Count != 0)
		{
			_1.ForEach((int num) =>
			{
				m_compBattleBase._0024WJd(num);
			});
		}
	}

	private void _0024hkB(List<int> _1)
	{
		if (_1 != null && _1.Count != 0)
		{
			_1.ForEach((int num) =>
			{
				m_compBattleBase._0024zJd(num);
			});
		}
	}

	public List<RandomEvent> _0024ODD()
	{
		return m_dc._0024hbE();
	}

	public RandomEvent _0024pDD(int _1, int _1)
	{
		return m_dc._0024GbE(_1, _1);
	}

	public List<KeyValuePair<int, int>> _0024PDD(int _1)
	{
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		if (!m_worldGroupId2EventCompleteSequence.ContainsKey(_1))
		{
			return list;
		}
		foreach (int item in m_worldGroupId2EventCompleteSequence.get_Item(_1))
		{
			int value = m_dc._0024XAE(item);
			list.Add(new KeyValuePair<int, int>(item, value));
		}
		return list;
	}

	private void _0024HkB()
	{
		foreach (KeyValuePair<int, ConfigDataCampDiaryScenarioGroup> item in ConfigDataLoader.Instance.GetAllConfigDataCampDiaryScenarioGroup())
		{
			if (_0024QDD(item.Key))
			{
				_0024HFb.Add(item.Key);
			}
		}
	}

	public bool _0024qDD(int _1)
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
				if (!_0024dWD(item.P1))
				{
					return false;
				}
			}
			else if (item.CondType == CampDiaryScenarioType.CampDiaryScenarioType_CampOperation && !_0024GFb._0024ALD(item.P1))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024QDD(int _1)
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
				if (_0024dWD(item.P1))
				{
					return true;
				}
			}
			else if (item.CondType == CampDiaryScenarioType.CampDiaryScenarioType_CampOperation && _0024GFb._0024ALD(item.P1))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024rDD(int _1)
	{
		return m_dcBase._0024tKE(_1);
	}

	public void _0024RDD(int _1, int _1, int _1)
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
			_0024hFb._0024MhD(ItemType.ItemType_Item, configDataWayPointEventLogicFuncInfo.ItemId, 1, gameFunctionType);
			_0024jqc(_1, _1, _1, new List<int>());
		}
	}

	public bool _0024sDD()
	{
		if (m_compBattleBase._0024iJd() != BattleType.BattleType_WayPointEvent)
		{
			return false;
		}
		int num = m_compBattleBase._0024IJd(0);
		int num2 = m_compBattleBase._0024IJd(1);
		int num3 = m_compBattleBase._0024IJd(2);
		IPointNode pointNode = _0024jWD(num);
		if (pointNode == null)
		{
			return false;
		}
		IPointEvent pointEvent = pointNode._0024WME(num2);
		if (pointEvent == null || pointEvent._0024mME() == null)
		{
			return false;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = pointEvent._0024mME();
		if (configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Master && configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Branch)
		{
			return false;
		}
		if (pointEvent._0024kME(0))
		{
			List<int>  = null;
			List<int> _2 = null;
			_0024Kqc(num3, _1: false, out , out _2);
			if (.Count == 0 && _2.Count == 0)
			{
				return false;
			}
		}
		return true;
	}

	private void _0024ikB()
	{
		foreach (KeyValuePair<int, ConfigDataCampDiaryScenarioGroup> item in ConfigDataLoader.Instance.GetAllConfigDataCampDiaryScenarioGroup())
		{
			int key = item.Key;
			if (!_0024HFb.Contains(key) && _0024QDD(key))
			{
				_0024HFb.Add(key);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CampDiaryScenarioGroupUnlock, key);
				m_compPipeBase._0024QsD(gameEventDefault);
			}
		}
	}

	public override bool _0024SDD(int _1, int _1, int _1, out int _1, List<BagItem> _1, out int _1)
	{
		if (!base._0024SDD(_1, _1, _1, out _1, _1, out _1))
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
		_0024GkB(configDataBattleSceneInfo.BattleAchievementIds);
		if (configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Fortuitous)
		{
			_0024hkB(configDataBattleSceneInfo.BattleTreasureBoxIds);
		}
		return true;
	}
}
