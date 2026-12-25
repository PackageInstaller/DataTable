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

	public GamePlayerCompCampsiteBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024krd();
		m_compWorldMapBase = _0024NrB()._0024aQD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compConditionBase = _0024NrB()._0024aQD<GamePlayerCompConditionBase>("Condition");
		m_compBasicBase = _0024NrB()._0024aQD<GamePlayerCompBasicCtxBase>("BasicCtx");
		m_compPipeBase = _0024NrB()._0024aQD<GamePlayerCompEventPipeBase>("EventPipe");
		_0024NrB()._0024aQD<GamePlayerCompEventPipeBase>("EventPipe")._0024RtD(this);
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override string GetName()
	{
		return "Campsite";
	}

	public bool _0024UmD(out int p1)
	{
		int playerLevel = m_dcBase.GetPlayerLevel();
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(playerLevel);
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(playerLevel + 1);
		if (configDataPlayerCampLevelInfo == null || configDataPlayerCampLevelInfo2 == null)
		{
			p1 = 5405;
			return false;
		}
		if (m_dcBase.GetPlayerExp() < configDataPlayerCampLevelInfo.Exp)
		{
			p1 = 5406;
			return false;
		}
		p1 = 0;
		return true;
	}

	public virtual bool _0024vmD(List<BagItem> p1, out int p2)
	{
		if (!_0024UmD(out p2))
		{
			return false;
		}
		if (!_0024VmD(p1, out p2))
		{
			return false;
		}
		int playerLevel = m_dcBase.GetPlayerLevel();
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(playerLevel);
		int playerExp = m_dcBase.GetPlayerExp() - configDataPlayerCampLevelInfo.Exp;
		m_dcBase.SetPlayerLevel(playerLevel + 1);
		m_dcBase.SetPlayerExp(playerExp);
		GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.CampPlayerLevelUp);
		m_compPipeBase._0024StD(p3);
		m_operateLog.OutputExperienceLog(playerLevel, m_dcBase.GetPlayerLevel());
		return true;
	}

	protected virtual bool _0024VmD(List<BagItem> p1, out int p2)
	{
		p2 = 0;
		return true;
	}

	public int _0024wmD()
	{
		return m_dcBase.GetPlayerLevel();
	}

	public int _0024WmD()
	{
		return m_dcBase.GetLastPlayerLevelRank();
	}

	public int _0024xmD()
	{
		return m_dcBase.GetPlayerExp();
	}

	public int _0024XmD(CampType p1)
	{
		int num = 0;
		int num2 = 0;
		foreach (int item in m_compWorldMapBase._0024mre())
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
			if (type._0024PNb() || type == WorldMapType.WorldMapType_XianJian || type == WorldMapType.WorldMapType_BaoQingTian)
			{
				ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(configDataWayPointInfo.CampId);
				if (configDataCampInfo != null && configDataCampInfo.Type == p1 && item > num2)
				{
					num2 = item;
					num = configDataCampInfo.ID;
				}
			}
		}
		if (num == 0)
		{
			if (p1 == CampType.CampType_Activity)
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
			int p2 = 13;
			ConfigDataConfigableConst configDataConfigableConst = ConfigDataLoader.Instance.GetConfigDataConfigableConst(p2);
			ConfigDataInitInfo configDataInitInfo = ConfigDataLoader.Instance.GetConfigDataInitInfo(configDataConfigableConst.Value);
			ConfigDataWorldMapInfo configDataWorldMapInfo2 = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataInitInfo.StartWorld);
			num = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(configDataWorldMapInfo2.StartWayPoint).CampId;
		}
		return num;
	}

	public bool _0024ymD(int p1, int p2, out int p3, int p4 = -1)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p2);
		if (configDataOperationInCamp == null)
		{
			p3 = 3101;
			return false;
		}
		if (configDataOperationInCamp.ShowTypeGroupInfo != null && configDataOperationInCamp.ShowTypeGroupInfo.TalkHide && m_dcBase.GetShowTypeGroupIds(p1).Contains((byte)configDataOperationInCamp.ShowTypeGroupInfo.ID))
		{
			p3 = 5408;
			return false;
		}
		if (configDataOperationInCamp.FuncInfos.Count <= p4)
		{
			p3 = 5407;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataOperationInCamp.AppearCondition, out p3))
		{
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024YmD(int p1, int p2, out int p3)
	{
		if (!_0024ymD(p1, p2, out p3))
		{
			return false;
		}
		if (_0024CMD(p2))
		{
			p3 = 5404;
			return false;
		}
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p2);
		if (configDataOperationInCamp.DisappearCondition.Count == 0)
		{
			return true;
		}
		return !m_compConditionBase._0024cQD(configDataOperationInCamp.DisappearCondition, out p3);
	}

	public bool _0024zmD(int p1, out int p2)
	{
		if (!_0024FOB(p1, out p2))
		{
			return false;
		}
		ConfigDataCharacterRefreshInCamp configDataCharacterRefreshInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterRefreshInCamp(p1);
		if (!m_compConditionBase._0024cQD(configDataCharacterRefreshInCamp.AppearCondition, out p2))
		{
			return false;
		}
		bool flag = configDataCharacterRefreshInCamp.DisappearCondition.Count != 0 && m_compConditionBase._0024cQD(configDataCharacterRefreshInCamp.DisappearCondition, out p2);
		p2 = (flag ? 5403 : 0);
		return !flag;
	}

	public bool _0024FOB(int p1, out int p2)
	{
		ConfigDataCharacterRefreshInCamp configDataCharacterRefreshInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterRefreshInCamp(p1);
		if (configDataCharacterRefreshInCamp == null)
		{
			p2 = 3101;
			return false;
		}
		return m_compConditionBase._0024cQD(configDataCharacterRefreshInCamp.AppearCondition, out p2);
	}

	protected bool _0024gOB(int p1, int p2, int p3, sbyte p4, out int p5)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(p2) == null)
		{
			p5 = 5412;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p3) == null)
		{
			p5 = 5413;
			return false;
		}
		p5 = 0;
		return true;
	}

	public bool _0024ZmD(int p1)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p1);
		if (configDataOperationInCamp == null)
		{
			return true;
		}
		if (configDataOperationInCamp.DisappearCondition.Count == 0)
		{
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataOperationInCamp.DisappearCondition, out var _))
		{
			return false;
		}
		return !_0024CMD(p1);
	}

	public bool _0024aMD(int p1, out int p2)
	{
		if (p1 == 0)
		{
			p2 = 0;
			return true;
		}
		if (!ConfigDataLoader.Instance.CanSelectCampId(p1) && !m_dcBase.GetUnlockCampIds().Contains(p1))
		{
			p2 = 5416;
			return false;
		}
		p2 = 0;
		return true;
	}

	public int _0024AMD()
	{
		return m_dcBase.GetSelectedCampId();
	}

	public void _0024bMD(int p1)
	{
		if (!m_dcBase.GetUnlockCampIds().Contains(p1))
		{
			m_dcBase.AddUnlockCampId(p1);
		}
	}

	public bool _0024BMD(int p1)
	{
		ConfigDataCampMusicInfo configDataCampMusicInfo = ConfigDataLoader.Instance.GetConfigDataCampMusicInfo(p1);
		if (configDataCampMusicInfo == null)
		{
			return false;
		}
		if (configDataCampMusicInfo.UnlockCondition == null || configDataCampMusicInfo.UnlockCondition.Count == 0)
		{
			return true;
		}
		int p2;
		return m_compConditionBase._0024cQD(configDataCampMusicInfo.UnlockCondition, out p2);
	}

	public int _0024cMD()
	{
		return m_dcBase.GetCurrentMusicId();
	}

	protected bool _0024GOB(int p1, int p2)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p1);
		if (configDataOperationInCamp.FuncInfos.Count == 0 || p2 < 0)
		{
			return true;
		}
		return !configDataOperationInCamp.IsWaitFunc;
	}

	public bool _0024CMD(int p1)
	{
		return m_dcBase.IsOperateInCampCompleted(p1);
	}

	public bool _0024dMD(int p1)
	{
		ConfigDataCampTimeLine configDataCampTimeLine = ConfigDataLoader.Instance.GetConfigDataCampTimeLine(p1);
		if (configDataCampTimeLine == null)
		{
			_0024qrB("找不到营地Timeline， ID:" + p1);
			return true;
		}
		return m_dcBase.GetStagePlayedTimes(p1) >= configDataCampTimeLine.TriggerTimes;
	}

	public bool _0024DMD(int p1, out int p2)
	{
		if (_0024dMD(p1))
		{
			p2 = 5401;
			return false;
		}
		p2 = 0;
		m_dcBase.PlayStage(p1);
		return true;
	}

	public bool _0024eMD(int p1)
	{
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p1);
		if (configDataWayPointChapterInfo == null)
		{
			_0024qrB("找不到陆点章节：" + p1);
			return false;
		}
		int p2;
		return m_compConditionBase._0024cQD(configDataWayPointChapterInfo.OpenCondition, out p2);
	}

	public bool _0024EMD(int p1)
	{
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(p1);
		if (configDataWayPointChapterInfo == null)
		{
			_0024qrB("找不到陆点章节：" + p1);
			return false;
		}
		int p2;
		return m_compConditionBase._0024cQD(configDataWayPointChapterInfo.CompleteCondition, out p2);
	}

	public bool _0024fMD(int p1)
	{
		return m_dcBase.GetRewardReceivedCampGroup().Contains(p1);
	}

	public bool _0024FMD(int p1, out int p2)
	{
		ConfigDataCampDiaryScenarioGroup configDataCampDiaryScenarioGroup = ConfigDataLoader.Instance.GetConfigDataCampDiaryScenarioGroup(p1);
		if (configDataCampDiaryScenarioGroup == null)
		{
			p2 = 5409;
			return false;
		}
		if (m_dcBase.GetRewardReceivedCampGroup().Contains(p1))
		{
			p2 = 5411;
			return false;
		}
		foreach (GroupInfo item in configDataCampDiaryScenarioGroup.Group)
		{
			switch (item.CondType)
			{
			case CampDiaryScenarioType.CampDiaryScenarioType_CampOperation:
				if (!_0024CMD(item.P1))
				{
					p2 = 5410;
					return false;
				}
				break;
			case CampDiaryScenarioType.CampDiaryScenarioType_Event:
				if (!m_compWorldMapBase._0024fXD(item.P1))
				{
					p2 = 5410;
					return false;
				}
				break;
			}
		}
		p2 = 0;
		return true;
	}

	public void _0024gMD(int p1)
	{
		m_dcBase.AddRewardReceivedCampGroup(p1);
	}

	public void _0024GMD(int p1, GameFunctionType p2, string p3)
	{
		int playerExp = m_dcBase.GetPlayerExp() + p1;
		m_dcBase.SetPlayerExp(playerExp);
		m_operateLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_ExperiencePoint, p1, m_dcBase.GetPlayerExp(), p2, p3);
	}

	public void _0024hMD()
	{
		m_dcBase.ClearCampsiteDialogIds();
	}

	public void _0024HMD()
	{
		m_dcBase.SetPlayerLevel(1);
		m_dcBase.SetPlayerExp(0);
		GameEventDefault p = new GameEventDefault(GameEventIdDefine.CampPlayerLevelUp);
		m_compPipeBase._0024StD(p);
	}

	public void _0024iMD(int p1)
	{
		if (p1 > 0 && p1 <= ConfigDataLoader.Instance.GetAllConfigDataPlayerCampLevelInfo().Max((KeyValuePair<int, ConfigDataPlayerCampLevelInfo> keyValuePair) => keyValuePair.Key))
		{
			m_dcBase.SetPlayerLevel(p1);
			m_dcBase.SetPlayerExp(0);
			GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.CampPlayerLevelUp);
			m_compPipeBase._0024StD(p2);
		}
	}

	public void _0024IMD(int p1, int p2)
	{
		m_dcBase.RemoveCompletedOperation(p1, p2);
	}

	public void _0024jMD(int p1, int p2, sbyte p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p2) == null)
		{
			_0024qrB("找不到OperationInCampId：" + p2);
		}
		else if (p1 > 0 && ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(p1) == null)
		{
			_0024qrB("找不到CharInCampId：" + p1);
		}
		else
		{
			m_dcBase.CompleteCampsiteOperation(p1, p2, p3);
		}
	}

	public void _0024JMD(int p1, int p2, sbyte p3, bool p4 = true)
	{
		if (p4 && _0024ZmD(p2))
		{
			ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p2);
			m_compBasicBase._0024gJD(configDataOperationInCamp.ReCallCurrencyType, -configDataOperationInCamp.ReCallCost, GameFunctionType.GameFunctionType_CampDialog, p2.ToString());
		}
		m_dcBase.CompleteCampsiteOperation(p1, p2, p3);
		GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.CampDialogComplete, p2, p3);
		m_compPipeBase._0024StD(p5);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>();
	}

	public virtual void OnEvent(GameEvent p1)
	{
	}
}
