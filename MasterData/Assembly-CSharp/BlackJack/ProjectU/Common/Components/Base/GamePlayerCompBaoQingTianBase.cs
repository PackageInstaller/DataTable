using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompBaoQingTianBase : GamePlayerCompBase, IGamePlayerCompBaoQingTianBase, IGamePlayerComp, IGamePlayerBaoQingTianBase, IGameEventPipeListener
{
	protected IBaoQingTianDataContainerBase m_dcBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IOperateLog m_operateLog;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompWorldMapBase m_compMapBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompCharacterBase m_compCharacter;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompWorldMapBase m_compWorldMapBase;

	protected GamePlayerCompBaoQingTianBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "BaoQingTian";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024vLd();
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMapBase = _0024kPB()._0024ikD<IGamePlayerCompWorldMapBase>("WorldMap");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacter = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compWorldMapBase = _0024kPB()._0024ikD<IGamePlayerCompWorldMapBase>("WorldMap");
		m_compEventPipeBase._0024ZMD(this);
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_BaoQingTian)
			{
				int p = iLBOperationalActivityBase._0024ECe().OperationalActivityParms.get_Item(0).P1;
				if (m_dcBase._0024lne() != p)
				{
					_0024DLB(p);
				}
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024ECe();
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BaoQingTian && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0 && configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1 == m_dcBase._0024lne())
			{
				_0024dLB();
			}
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		if (m_dcBase._0024lne() != 0)
		{
			_0024aLB();
		}
		return true;
	}

	public int _0024OdD()
	{
		return m_dcBase._0024lne();
	}

	public BaoQingTianCaseInfo _0024pdD(int _1)
	{
		return m_dcBase._0024mne(_1);
	}

	public bool _0024PdD(int _1, int _1, List<int> _1, out int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024pdD(_1);
		if (baoQingTianCaseInfo == null)
		{
			_1 = 11000;
			return false;
		}
		ConfigDataBaoQingTianQuestionInfo configDataBaoQingTianQuestionInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianQuestionInfo(_1);
		if (configDataBaoQingTianQuestionInfo == null)
		{
			_1 = 11003;
			return false;
		}
		BaoQingTianQuestionInfo baoQingTianQuestionInfo = baoQingTianCaseInfo._0024vDb(_1);
		if (baoQingTianQuestionInfo == null)
		{
			_1 = 11001;
			return false;
		}
		if (baoQingTianQuestionInfo.IsCompleted)
		{
			_1 = 11002;
			return false;
		}
		foreach (int item in _1)
		{
			if (!baoQingTianCaseInfo.QuestionClueIds.Contains(item))
			{
				_1 = 11005;
				return false;
			}
		}
		if (configDataBaoQingTianQuestionInfo.AnswerList.Count != _1.Count)
		{
			_1 = 11004;
			return false;
		}
		foreach (int answer in configDataBaoQingTianQuestionInfo.AnswerList)
		{
			if (!_1.Contains(answer))
			{
				_1 = 11004;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024qdD(int _1, int _1)
	{
		m_dcBase._0024qne(_1, _1, _1: true);
		_0024cLB(_1);
	}

	public bool _0024QdD(int _1, out int _1)
	{
		if (!_0024eLB(_1, out _1))
		{
			return false;
		}
		int battleSceneId = _0024pdD(_1).Config.BattleSceneId;
		m_compBattleBase._0024Hfd(BattleType.BattleType_BaoQingTian, _1, battleSceneId);
		m_operateLog.OutputFightOperateLog(battleSceneId, BattleType.BattleType_BaoQingTian, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		_1 = 0;
		return true;
	}

	public void _0024rdD(int _1, List<int> _1, bool _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024pdD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		bool flag = !_0024RdD(_1);
		if (_1 & flag)
		{
			ConfigDataBaoQingTianCaseInfo config = baoQingTianCaseInfo.Config;
			if (config.EnergySuccess > 0)
			{
				m_compBasicBase._0024deD(-config.EnergySuccess, GameFunctionType.GameFunctionType_BaoQingTian, _1: true, _1.ToString());
			}
			if (config.PlayerExpReward > 0)
			{
				m_compBasicBase._0024CeD(config.PlayerExpReward, GameFunctionType.GameFunctionType_BaoQingTian, _1.ToString());
			}
			if (config.CharExpReward > 0 && _1 != null && _1.Count > 0)
			{
				foreach (int item in _1)
				{
					m_compCharacter._0024chD(item, config.CharExpReward, GameFunctionType.GameFunctionType_BaoQingTian);
				}
			}
			m_dcBase._0024rne(_1, _1: true);
		}
		m_compBattleBase._0024nfd();
		_0024ELB(_1);
	}

	public bool _0024RdD(int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024pdD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return false;
		}
		if (baoQingTianCaseInfo.Config.BattleSceneId != 0)
		{
			return baoQingTianCaseInfo.IsCompletedCourtBattle;
		}
		int _2;
		return _0024fLB(_1, out _2);
	}

	public bool _0024sdD(int _1, out int _1)
	{
		ConfigDataBaoQingTianBookDialogueInfo configDataBaoQingTianBookDialogueInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianBookDialogueInfo(_1);
		if (configDataBaoQingTianBookDialogueInfo == null)
		{
			_1 = 11008;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataBaoQingTianBookDialogueInfo.UnlockCond, out _1))
		{
			return false;
		}
		m_dcBase._0024Rne(_1);
		_1 = 0;
		return true;
	}

	protected void _0024aLB(int _1 = 0)
	{
		int num = ((_1 != 0) ? _1 : m_dcBase._0024lne());
		_0024ALB(num);
		foreach (BaoQingTianCaseInfo item in m_dcBase._0024Mne())
		{
			if (!_0024RdD(item.Id))
			{
				_0024bLB(item.Id);
				_0024BLB(item.Id);
				_0024cLB(item.Id);
				_0024CLB(item.Id);
			}
		}
	}

	protected void _0024ALB(int _1)
	{
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(_1);
		if (configDataBaoQingTianActivityInfo == null)
		{
			return;
		}
		foreach (int @case in configDataBaoQingTianActivityInfo.CaseList)
		{
			if (_0024pdD(@case) == null)
			{
				ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(@case);
				if (configDataBaoQingTianCaseInfo != null && m_compConditionBase._0024kkD(configDataBaoQingTianCaseInfo.UnlockCond, out var _))
				{
					BaoQingTianCaseInfo baoQingTianCaseInfo = new BaoQingTianCaseInfo(@case);
					m_dcBase._0024nne(baoQingTianCaseInfo);
				}
			}
		}
	}

	protected void _0024bLB(int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024pdD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianCaseDescriptInfo descriptConf in baoQingTianCaseInfo.Config.DescriptConfs)
		{
			if (!baoQingTianCaseInfo.CaseDescriptIds.Contains(descriptConf.ID) && m_compConditionBase._0024kkD(descriptConf.UnlockCond, out var _))
			{
				m_dcBase._0024one(_1, descriptConf.ID);
			}
		}
	}

	protected void _0024BLB(int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024pdD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianNoteInfo noteConf in baoQingTianCaseInfo.Config.NoteConfs)
		{
			if (!baoQingTianCaseInfo.NoteIds.Contains(noteConf.ID) && m_compConditionBase._0024kkD(noteConf.UnlockCond, out var _))
			{
				m_dcBase._0024One(_1, noteConf.ID);
			}
		}
	}

	protected void _0024cLB(int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024pdD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianQuestionInfo questionConf in baoQingTianCaseInfo.Config.QuestionConfs)
		{
			if (m_dcBase._0024Pne(_1, questionConf.ID) != null)
			{
				continue;
			}
			bool flag = true;
			if (questionConf.PerQuestionList.Count > 0)
			{
				foreach (int perQuestion in questionConf.PerQuestionList)
				{
					BaoQingTianQuestionInfo baoQingTianQuestionInfo = m_dcBase._0024Pne(_1, perQuestion);
					if (baoQingTianQuestionInfo == null || !baoQingTianQuestionInfo.IsCompleted)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag && m_compConditionBase._0024kkD(questionConf.UnlockCond, out var _))
			{
				BaoQingTianQuestionInfo baoQingTianQuestionInfo2 = new BaoQingTianQuestionInfo(questionConf.ID);
				m_dcBase._0024pne(_1, baoQingTianQuestionInfo2);
			}
		}
	}

	protected void _0024CLB(int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024pdD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianQuestionClueInfo questionClueConf in baoQingTianCaseInfo.Config.QuestionClueConfs)
		{
			if (!baoQingTianCaseInfo.QuestionClueIds.Contains(questionClueConf.ID) && m_compConditionBase._0024kkD(questionClueConf.UnlockCond, out var _))
			{
				m_dcBase._0024Qne(_1, questionClueConf.ID);
			}
		}
	}

	protected void _0024dLB()
	{
		m_dcBase._0024Sne();
	}

	protected void _0024DLB(int _1)
	{
		int num = m_dcBase._0024lne();
		if (num != 0 && num != _1)
		{
			_0024dLB();
		}
		m_dcBase._0024Lne(_1);
		_0024aLB(_1);
	}

	protected bool _0024eLB(int _1, out int _1)
	{
		if (!_0024fLB(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024ELB(int _1)
	{
		_0024aLB();
	}

	protected bool _0024fLB(int _1, out int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024pdD(_1);
		if (baoQingTianCaseInfo == null)
		{
			_1 = 11000;
			return false;
		}
		foreach (ConfigDataBaoQingTianQuestionInfo questionConf in baoQingTianCaseInfo.Config.QuestionConfs)
		{
			BaoQingTianQuestionInfo baoQingTianQuestionInfo = baoQingTianCaseInfo._0024vDb(questionConf.ID);
			if (baoQingTianQuestionInfo == null)
			{
				_1 = 11001;
				return false;
			}
			if (!baoQingTianQuestionInfo.IsCompleted)
			{
				_1 = 11006;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024SdD(int _1)
	{
		ConfigDataBaoQingTianCaseDescriptInfo configDataBaoQingTianCaseDescriptInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseDescriptInfo(_1);
		if (configDataBaoQingTianCaseDescriptInfo == null)
		{
			return false;
		}
		int _2;
		return m_compConditionBase._0024kkD(configDataBaoQingTianCaseDescriptInfo.UnlockCond, out _2);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.CompleteWayPointEvent };
	}

	public void OnEvent(GameEvent _1)
	{
		if (m_dcBase._0024lne() != 0 && _1.m_eventId == GameEventIdDefine.CompleteWayPointEvent && _1 is EnumableGameEvent enumableGameEvent)
		{
			_0024FLB(enumableGameEvent.m_p3, enumableGameEvent.m_p1);
		}
	}

	private void _0024FLB(int _1, int _1)
	{
		if (m_compMapBase._0024cJe(_1, _1, OperationalActivityType.OperationalActivityType_BaoQingTian))
		{
			_0024aLB();
		}
	}

	protected void _0024gLB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_BaoQingTian)
		{
			int p = _1._0024ECe().OperationalActivityParms.get_Item(0).P1;
			if (m_dcBase._0024lne() != p)
			{
				_0024DLB(p);
			}
		}
	}

	protected void _0024GLB(ILBOperationalActivityBase _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = _1._0024ECe();
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BaoQingTian && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0 && configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1 == m_dcBase._0024lne())
		{
			_0024dLB();
		}
	}

	public void _0024tdD(int _1)
	{
		if (_1 == 0)
		{
			m_dcBase._0024Sne();
			{
				foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024BTD())
				{
					if (item._0024eCe() != OperationalActivityType.OperationalActivityType_BaoQingTian)
					{
						continue;
					}
					WorldInfo worldInfo = m_compWorldMapBase._0024QrD(item._0024ECe().OperationalActivityParms.get_Item(0).P3);
					if (worldInfo == null)
					{
						continue;
					}
					foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item2 in worldInfo.m_config.ChapterId2Info)
					{
						foreach (ConfigDataWayPointInfo wayPoint in item2.Value.WayPoints)
						{
							foreach (ConfigDataWayPointEventInfo @event in wayPoint.Events)
							{
								m_compWorldMapBase._0024fJe(@event.ID);
							}
						}
					}
					_0024DLB(item._0024ECe().OperationalActivityParms.get_Item(0).P1);
					break;
				}
				return;
			}
		}
		m_dcBase._0024Nne(_1);
	}
}
