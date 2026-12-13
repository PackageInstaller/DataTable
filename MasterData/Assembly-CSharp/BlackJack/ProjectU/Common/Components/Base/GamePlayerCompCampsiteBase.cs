using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using ProjectU.LogicComp.DC.Base;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompCampsiteBase : GamePlayerCompBase, IGamePlayerCompCampsiteBase, IGamePlayerComp, IGamePlayerCampsiteBase, IGameEventPipeListener
{
	protected IGamePlayerCompWorldMapBase m_compWorldMapBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected ICampsiteDataContainerBase m_dcBase;

	protected IOperateLog m_operateLog;

	public GamePlayerCompCampsiteBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024fLd();
		m_compWorldMapBase = _0024kPB()._0024ikD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compConditionBase = _0024kPB()._0024ikD<GamePlayerCompConditionBase>("Condition");
		m_compBasicBase = _0024kPB()._0024ikD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compPipeBase = _0024kPB()._0024ikD<GamePlayerCompEventPipeBase>("EventPipe");
		_0024kPB()._0024ikD<GamePlayerCompEventPipeBase>("EventPipe")._0024ZMD(this);
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override string GetName()
	{
		return "Campsite";
	}

	public bool _0024ugD(out int _1)
	{
		int playerLevel = m_dcBase.GetPlayerLevel();
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(playerLevel);
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(playerLevel + 1);
		if (configDataPlayerCampLevelInfo == null || configDataPlayerCampLevelInfo2 == null)
		{
			_1 = 5405;
			return false;
		}
		if (m_dcBase.GetPlayerExp() < configDataPlayerCampLevelInfo.Exp)
		{
			_1 = 5406;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024UgD(List<BagItem> _1, out int _1)
	{
		if (!_0024ugD(out _1))
		{
			return false;
		}
		if (!_0024vgD(_1, out _1))
		{
			return false;
		}
		int playerLevel = m_dcBase.GetPlayerLevel();
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(playerLevel);
		int playerExp = m_dcBase.GetPlayerExp() - configDataPlayerCampLevelInfo.Exp;
		m_dcBase.SetPlayerLevel(playerLevel + 1);
		m_dcBase.SetPlayerExp(playerExp);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CampPlayerLevelUp);
		m_compPipeBase._0024AnD(gameEventDefault);
		m_operateLog.OutputExperienceLog(playerLevel, m_dcBase.GetPlayerLevel());
		return true;
	}

	protected virtual bool _0024vgD(List<BagItem> _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public int _0024VgD()
	{
		return m_dcBase.GetPlayerLevel();
	}

	public int _0024wgD()
	{
		return m_dcBase.GetLastPlayerLevelRank();
	}

	public int _0024WgD()
	{
		return m_dcBase.GetPlayerExp();
	}

	public int _0024xgD(CampType _1)
	{
		int num = 0;
		int num2 = 0;
		foreach (int item in m_compWorldMapBase._0024dJe())
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(item);
			if (configDataWayPointEventInfo == null || configDataWayPointEventInfo.EventType != WayPointEventType.WayPointEventType_Master)
			{
				continue;
			}
			int wayPointId = configDataWayPointEventInfo.GetWayPointId();
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(wayPointId);
			if (configDataWayPointInfo == null)
			{
				continue;
			}
			ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
			if (configDataWayPointChapterInfo == null)
			{
				continue;
			}
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID);
			if (configDataWorldMapInfo == null)
			{
				continue;
			}
			WorldMapType type = configDataWorldMapInfo.Type;
			if (type._0024gnb() || type == WorldMapType.WorldMapType_XianJian || type == WorldMapType.WorldMapType_BaoQingTian)
			{
				ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(configDataWayPointInfo.CampId);
				if (configDataCampInfo != null && configDataCampInfo.Type == _1 && item > num2)
				{
					num2 = item;
					num = configDataCampInfo.ID;
				}
			}
		}
		if (num == 0)
		{
			if (_1 == CampType.CampType_Activity)
			{
				KeyValuePair<int, ConfigDataWorldMapInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo().FirstOrDefault((KeyValuePair<int, ConfigDataWorldMapInfo> keyValuePair2) => keyValuePair2.Value.Type == WorldMapType.WorldMapType_XianJian);
				if (keyValuePair.Value != null)
				{
					ConfigDataWayPointInfo configDataWayPointInfo2 = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(keyValuePair.Value.StartWayPoint);
					if (configDataWayPointInfo2 != null)
					{
						return configDataWayPointInfo2.CampId;
					}
				}
			}
			int num3 = 13;
			ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(num3);
			ConfigDataInitInfo configDataInitInfo = ConfigDataLoader.Instance.GetConfigDataInitInfo(configDataConfigableConst.Value);
			ConfigDataWorldMapInfo configDataWorldMapInfo2 = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataInitInfo.StartWorld);
			num = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(configDataWorldMapInfo2.StartWayPoint).CampId;
		}
		return num;
	}

	public bool _0024XgD(int _1, int _1, out int _1, int _1 = -1)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1);
		if (configDataOperationInCamp == null)
		{
			_1 = 3101;
			return false;
		}
		if (configDataOperationInCamp.ShowTypeGroupInfo != null && configDataOperationInCamp.ShowTypeGroupInfo.TalkHide && m_dcBase.GetShowTypeGroupIds(_1).Contains((byte)configDataOperationInCamp.ShowTypeGroupInfo.ID))
		{
			_1 = 5408;
			return false;
		}
		if (configDataOperationInCamp.FuncInfos.Count <= _1)
		{
			_1 = 5407;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataOperationInCamp.AppearCondition, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ygD(int _1, int _1, out int _1)
	{
		if (!_0024XgD(_1, _1, out _1))
		{
			return false;
		}
		if (_0024cGD(_1))
		{
			_1 = 5404;
			return false;
		}
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1);
		if (configDataOperationInCamp.DisappearCondition.Count == 0)
		{
			return true;
		}
		return !m_compConditionBase._0024kkD(configDataOperationInCamp.DisappearCondition, out _1);
	}

	public bool _0024YgD(int _1, out int _1)
	{
		if (!_0024yMB(_1, out _1))
		{
			return false;
		}
		ConfigDataCharacterRefreshInCamp configDataCharacterRefreshInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterRefreshInCamp(_1);
		if (!m_compConditionBase._0024kkD(configDataCharacterRefreshInCamp.AppearCondition, out _1))
		{
			return false;
		}
		bool flag = configDataCharacterRefreshInCamp.DisappearCondition.Count != 0 && m_compConditionBase._0024kkD(configDataCharacterRefreshInCamp.DisappearCondition, out _1);
		_1 = (flag ? 5403 : 0);
		return !flag;
	}

	public bool _0024yMB(int _1, out int _1)
	{
		ConfigDataCharacterRefreshInCamp configDataCharacterRefreshInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterRefreshInCamp(_1);
		if (configDataCharacterRefreshInCamp == null)
		{
			_1 = 3101;
			return false;
		}
		return m_compConditionBase._0024kkD(configDataCharacterRefreshInCamp.AppearCondition, out _1);
	}

	protected bool _0024YMB(int _1, int _1, int _1, sbyte _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(_1) == null)
		{
			_1 = 5412;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1) == null)
		{
			_1 = 5413;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024zgD(int _1)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1);
		if (configDataOperationInCamp == null)
		{
			return true;
		}
		if (configDataOperationInCamp.DisappearCondition.Count == 0)
		{
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataOperationInCamp.DisappearCondition, out var _))
		{
			return false;
		}
		return !_0024cGD(_1);
	}

	public bool _0024ZgD(int _1, out int _1)
	{
		if (_1 == 0)
		{
			_1 = 0;
			return true;
		}
		if (!ConfigDataLoader.Instance.CanSelectCampId(_1) && !m_dcBase.GetUnlockCampIds().Contains(_1))
		{
			_1 = 5416;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024aGD()
	{
		return m_dcBase.GetSelectedCampId();
	}

	public void _0024AGD(int _1)
	{
		if (!m_dcBase.GetUnlockCampIds().Contains(_1))
		{
			m_dcBase.AddUnlockCampId(_1);
		}
	}

	public bool _0024bGD(int _1)
	{
		ConfigDataCampMusicInfo configDataCampMusicInfo = ConfigDataLoader.Instance.GetConfigDataCampMusicInfo(_1);
		if (configDataCampMusicInfo == null)
		{
			return false;
		}
		if (configDataCampMusicInfo.UnlockCondition == null || configDataCampMusicInfo.UnlockCondition.Count == 0)
		{
			return true;
		}
		int _2;
		return m_compConditionBase._0024kkD(configDataCampMusicInfo.UnlockCondition, out _2);
	}

	public int _0024BGD()
	{
		return m_dcBase.GetCurrentMusicId();
	}

	protected bool _0024zMB(int _1, int _1)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1);
		if (configDataOperationInCamp.FuncInfos.Count == 0 || _1 < 0)
		{
			return true;
		}
		return !configDataOperationInCamp.IsWaitFunc;
	}

	public bool _0024cGD(int _1)
	{
		return m_dcBase.IsOperateInCampCompleted(_1);
	}

	public bool _0024CGD(int _1)
	{
		ConfigDataCampTimeLine configDataCampTimeLine = ConfigDataLoader.Instance.GetConfigDataCampTimeLine(_1);
		if (configDataCampTimeLine == null)
		{
			_0024MPB("找不到营地Timeline， ID:" + _1);
			return true;
		}
		return m_dcBase.GetStagePlayedTimes(_1) >= configDataCampTimeLine.TriggerTimes;
	}

	public bool _0024dGD(int _1, out int _1)
	{
		if (_0024CGD(_1))
		{
			_1 = 5401;
			return false;
		}
		_1 = 0;
		m_dcBase.PlayStage(_1);
		return true;
	}

	public bool _0024DGD(int _1)
	{
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(_1);
		if (configDataWayPointChapterInfo == null)
		{
			_0024MPB("找不到陆点章节：" + _1);
			return false;
		}
		int _2;
		return m_compConditionBase._0024kkD(configDataWayPointChapterInfo.OpenCondition, out _2);
	}

	public bool _0024eGD(int _1)
	{
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(_1);
		if (configDataWayPointChapterInfo == null)
		{
			_0024MPB("找不到陆点章节：" + _1);
			return false;
		}
		int _2;
		return m_compConditionBase._0024kkD(configDataWayPointChapterInfo.CompleteCondition, out _2);
	}

	public bool _0024EGD(int _1)
	{
		return m_dcBase.GetRewardReceivedCampGroup().Contains(_1);
	}

	public bool _0024fGD(int _1, out int _1)
	{
		ConfigDataCampDiaryScenarioGroup configDataCampDiaryScenarioGroup = ConfigDataLoader.Instance.GetConfigDataCampDiaryScenarioGroup(_1);
		if (configDataCampDiaryScenarioGroup == null)
		{
			_1 = 5409;
			return false;
		}
		if (m_dcBase.GetRewardReceivedCampGroup().Contains(_1))
		{
			_1 = 5411;
			return false;
		}
		foreach (GroupInfo item in configDataCampDiaryScenarioGroup.Group)
		{
			switch (item.CondType)
			{
			case CampDiaryScenarioType.CampDiaryScenarioType_CampOperation:
				if (!_0024cGD(item.P1))
				{
					_1 = 5410;
					return false;
				}
				break;
			case CampDiaryScenarioType.CampDiaryScenarioType_Event:
				if (!m_compWorldMapBase._0024LrD(item.P1))
				{
					_1 = 5410;
					return false;
				}
				break;
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024FGD(int _1)
	{
		m_dcBase.AddRewardReceivedCampGroup(_1);
	}

	public void _0024gGD(int _1, GameFunctionType _1, string _1)
	{
		int playerExp = m_dcBase.GetPlayerExp() + _1;
		m_dcBase.SetPlayerExp(playerExp);
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ExperiencePoint, _1, m_dcBase.GetPlayerExp(), _1, _1);
	}

	public void _0024GGD()
	{
		m_dcBase.ClearCampsiteDialogIds();
	}

	public void _0024hGD()
	{
		m_dcBase.SetPlayerLevel(1);
		m_dcBase.SetPlayerExp(0);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CampPlayerLevelUp);
		m_compPipeBase._0024AnD(gameEventDefault);
	}

	public void _0024HGD(int _1)
	{
		if (_1 > 0 && _1 <= ConfigDataLoader.Instance.GetAllConfigDataPlayerCampLevelInfo().Max((KeyValuePair<int, ConfigDataPlayerCampLevelInfo> keyValuePair) => keyValuePair.Key))
		{
			m_dcBase.SetPlayerLevel(_1);
			m_dcBase.SetPlayerExp(0);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CampPlayerLevelUp);
			m_compPipeBase._0024AnD(gameEventDefault);
		}
	}

	public void _0024iGD(int _1, int _1)
	{
		m_dcBase.RemoveCompletedOperation(_1, _1);
	}

	public void _0024IGD(int _1, int _1, sbyte _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1) == null)
		{
			_0024MPB("找不到OperationInCampId：" + _1);
		}
		else if (_1 > 0 && ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(_1) == null)
		{
			_0024MPB("找不到CharInCampId：" + _1);
		}
		else
		{
			m_dcBase.CompleteCampsiteOperation(_1, _1, _1);
		}
	}

	public void _0024jGD(int _1, int _1, sbyte _1, bool _1 = true)
	{
		if (_1 && _0024zgD(_1))
		{
			ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1);
			m_compBasicBase._0024FDD(configDataOperationInCamp.ReCallCurrencyType, -configDataOperationInCamp.ReCallCost, GameFunctionType.GameFunctionType_CampDialog, _1.ToString());
		}
		m_dcBase.CompleteCampsiteOperation(_1, _1, _1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CampDialogComplete, _1, _1);
		m_compPipeBase._0024AnD(gameEventDefault);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>();
	}

	public virtual void OnEvent(GameEvent _1)
	{
	}
}
