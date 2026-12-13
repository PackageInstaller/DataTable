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
		m_dcBase = _0024fQB()._0024yqd();
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMapBase = _0024fQB()._0024ypD<IGamePlayerCompWorldMapBase>("WorldMap");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacter = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compWorldMapBase = _0024fQB()._0024ypD<IGamePlayerCompWorldMapBase>("WorldMap");
		m_compEventPipeBase._0024PsD(this);
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_BaoQingTian)
			{
				int p = iLBOperationalActivityBase._0024QIe().OperationalActivityParms.get_Item(0).P1;
				if (m_dcBase._0024fTe() != p)
				{
					_0024CMB(p);
				}
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BaoQingTian && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0 && configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1 == m_dcBase._0024fTe())
			{
				_0024cMB();
			}
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		if (m_dcBase._0024fTe() != 0)
		{
			_0024zmB();
		}
		return true;
	}

	public int _0024niD()
	{
		return m_dcBase._0024fTe();
	}

	public BaoQingTianCaseInfo _0024NiD(int _1)
	{
		return m_dcBase._0024gTe(_1);
	}

	public bool _0024oiD(int _1, int _1, List<int> _1, out int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024NiD(_1);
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
		BaoQingTianQuestionInfo baoQingTianQuestionInfo = baoQingTianCaseInfo._0024WDb(_1);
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

	public void _0024OiD(int _1, int _1)
	{
		m_dcBase._0024kTe(_1, _1, _1: true);
		_0024bMB(_1);
	}

	public bool _0024piD(int _1, out int _1)
	{
		if (!_0024dMB(_1, out _1))
		{
			return false;
		}
		int battleSceneId = _0024NiD(_1).Config.BattleSceneId;
		m_compBattleBase._0024JJd(BattleType.BattleType_BaoQingTian, _1, battleSceneId);
		m_operateLog.OutputFightOperateLog(battleSceneId, BattleType.BattleType_BaoQingTian, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		_1 = 0;
		return true;
	}

	public void _0024PiD(int _1, List<int> _1, bool _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024NiD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		bool flag = !_0024qiD(_1);
		if (_1 & flag)
		{
			ConfigDataBaoQingTianCaseInfo config = baoQingTianCaseInfo.Config;
			if (config.EnergySuccess > 0)
			{
				m_compBasicBase._0024BjD(-config.EnergySuccess, GameFunctionType.GameFunctionType_BaoQingTian, _1: true, _1.ToString());
			}
			if (config.PlayerExpReward > 0)
			{
				m_compBasicBase._0024bjD(config.PlayerExpReward, GameFunctionType.GameFunctionType_BaoQingTian, _1.ToString());
			}
			if (config.CharExpReward > 0 && _1 != null && _1.Count > 0)
			{
				foreach (int item in _1)
				{
					m_compCharacter._0024smD(item, config.CharExpReward, GameFunctionType.GameFunctionType_BaoQingTian);
				}
			}
			m_dcBase._0024lTe(_1, _1: true);
		}
		m_compBattleBase._0024pJd();
		_0024DMB(_1);
	}

	public bool _0024qiD(int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024NiD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return false;
		}
		if (baoQingTianCaseInfo.Config.BattleSceneId != 0)
		{
			return baoQingTianCaseInfo.IsCompletedCourtBattle;
		}
		int _2;
		return _0024eMB(_1, out _2);
	}

	public bool _0024QiD(int _1, out int _1)
	{
		ConfigDataBaoQingTianBookDialogueInfo configDataBaoQingTianBookDialogueInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianBookDialogueInfo(_1);
		if (configDataBaoQingTianBookDialogueInfo == null)
		{
			_1 = 11008;
			return false;
		}
		if (!m_compConditionBase._0024aPD(configDataBaoQingTianBookDialogueInfo.UnlockCond, out _1))
		{
			return false;
		}
		m_dcBase._0024LTe(_1);
		_1 = 0;
		return true;
	}

	protected void _0024zmB(int _1 = 0)
	{
		int num = ((_1 != 0) ? _1 : m_dcBase._0024fTe());
		_0024ZmB(num);
		foreach (BaoQingTianCaseInfo item in m_dcBase._0024GTe())
		{
			if (!_0024qiD(item.Id))
			{
				_0024aMB(item.Id);
				_0024AMB(item.Id);
				_0024bMB(item.Id);
				_0024BMB(item.Id);
			}
		}
	}

	protected void _0024ZmB(int _1)
	{
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(_1);
		if (configDataBaoQingTianActivityInfo == null)
		{
			return;
		}
		foreach (int @case in configDataBaoQingTianActivityInfo.CaseList)
		{
			if (_0024NiD(@case) == null)
			{
				ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(@case);
				if (configDataBaoQingTianCaseInfo != null && m_compConditionBase._0024aPD(configDataBaoQingTianCaseInfo.UnlockCond, out var _))
				{
					BaoQingTianCaseInfo baoQingTianCaseInfo = new BaoQingTianCaseInfo(@case);
					m_dcBase._0024hTe(baoQingTianCaseInfo);
				}
			}
		}
	}

	protected void _0024aMB(int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024NiD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianCaseDescriptInfo descriptConf in baoQingTianCaseInfo.Config.DescriptConfs)
		{
			if (!baoQingTianCaseInfo.CaseDescriptIds.Contains(descriptConf.ID) && m_compConditionBase._0024aPD(descriptConf.UnlockCond, out var _))
			{
				m_dcBase._0024iTe(_1, descriptConf.ID);
			}
		}
	}

	protected void _0024AMB(int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024NiD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianNoteInfo noteConf in baoQingTianCaseInfo.Config.NoteConfs)
		{
			if (!baoQingTianCaseInfo.NoteIds.Contains(noteConf.ID) && m_compConditionBase._0024aPD(noteConf.UnlockCond, out var _))
			{
				m_dcBase._0024ITe(_1, noteConf.ID);
			}
		}
	}

	protected void _0024bMB(int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024NiD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianQuestionInfo questionConf in baoQingTianCaseInfo.Config.QuestionConfs)
		{
			if (m_dcBase._0024JTe(_1, questionConf.ID) != null)
			{
				continue;
			}
			bool flag = true;
			if (questionConf.PerQuestionList.Count > 0)
			{
				foreach (int perQuestion in questionConf.PerQuestionList)
				{
					BaoQingTianQuestionInfo baoQingTianQuestionInfo = m_dcBase._0024JTe(_1, perQuestion);
					if (baoQingTianQuestionInfo == null || !baoQingTianQuestionInfo.IsCompleted)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag && m_compConditionBase._0024aPD(questionConf.UnlockCond, out var _))
			{
				BaoQingTianQuestionInfo baoQingTianQuestionInfo2 = new BaoQingTianQuestionInfo(questionConf.ID);
				m_dcBase._0024jTe(_1, baoQingTianQuestionInfo2);
			}
		}
	}

	protected void _0024BMB(int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024NiD(_1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianQuestionClueInfo questionClueConf in baoQingTianCaseInfo.Config.QuestionClueConfs)
		{
			if (!baoQingTianCaseInfo.QuestionClueIds.Contains(questionClueConf.ID) && m_compConditionBase._0024aPD(questionClueConf.UnlockCond, out var _))
			{
				m_dcBase._0024KTe(_1, questionClueConf.ID);
			}
		}
	}

	protected void _0024cMB()
	{
		m_dcBase._0024MTe();
	}

	protected void _0024CMB(int _1)
	{
		int num = m_dcBase._0024fTe();
		if (num != 0 && num != _1)
		{
			_0024cMB();
		}
		m_dcBase._0024FTe(_1);
		_0024zmB(_1);
	}

	protected bool _0024dMB(int _1, out int _1)
	{
		if (!_0024eMB(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024DMB(int _1)
	{
		_0024zmB();
	}

	protected bool _0024eMB(int _1, out int _1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024NiD(_1);
		if (baoQingTianCaseInfo == null)
		{
			_1 = 11000;
			return false;
		}
		foreach (ConfigDataBaoQingTianQuestionInfo questionConf in baoQingTianCaseInfo.Config.QuestionConfs)
		{
			BaoQingTianQuestionInfo baoQingTianQuestionInfo = baoQingTianCaseInfo._0024WDb(questionConf.ID);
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

	public bool _0024riD(int _1)
	{
		ConfigDataBaoQingTianCaseDescriptInfo configDataBaoQingTianCaseDescriptInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseDescriptInfo(_1);
		if (configDataBaoQingTianCaseDescriptInfo == null)
		{
			return false;
		}
		int _2;
		return m_compConditionBase._0024aPD(configDataBaoQingTianCaseDescriptInfo.UnlockCond, out _2);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.CompleteWayPointEvent };
	}

	public void OnEvent(GameEvent _1)
	{
		if (m_dcBase._0024fTe() != 0 && _1.m_eventId == GameEventIdDefine.CompleteWayPointEvent && _1 is EnumableGameEvent enumableGameEvent)
		{
			_0024EMB(enumableGameEvent.m_p3, enumableGameEvent.m_p1);
		}
	}

	private void _0024EMB(int _1, int _1)
	{
		if (m_compMapBase._0024wPe(_1, _1, OperationalActivityType.OperationalActivityType_BaoQingTian))
		{
			_0024zmB();
		}
	}

	protected void _0024fMB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_BaoQingTian)
		{
			int p = _1._0024QIe().OperationalActivityParms.get_Item(0).P1;
			if (m_dcBase._0024fTe() != p)
			{
				_0024CMB(p);
			}
		}
	}

	protected void _0024FMB(ILBOperationalActivityBase _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = _1._0024QIe();
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BaoQingTian && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0 && configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1 == m_dcBase._0024fTe())
		{
			_0024cMB();
		}
	}

	public void _0024RiD(int _1)
	{
		if (_1 == 0)
		{
			m_dcBase._0024MTe();
			{
				foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024tYD())
				{
					if (item._0024qIe() != OperationalActivityType.OperationalActivityType_BaoQingTian)
					{
						continue;
					}
					WorldInfo worldInfo = m_compWorldMapBase._0024iWD(item._0024QIe().OperationalActivityParms.get_Item(0).P3);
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
								m_compWorldMapBase._0024zPe(@event.ID);
							}
						}
					}
					_0024CMB(item._0024QIe().OperationalActivityParms.get_Item(0).P1);
					break;
				}
				return;
			}
		}
		m_dcBase._0024HTe(_1);
	}
}
