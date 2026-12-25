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

	protected GamePlayerCompBaoQingTianBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_dcBase = _0024NrB()._0024aRd();
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMapBase = _0024NrB()._0024aQD<IGamePlayerCompWorldMapBase>("WorldMap");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacter = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compWorldMapBase = _0024NrB()._0024aQD<IGamePlayerCompWorldMapBase>("WorldMap");
		m_compEventPipeBase._0024RtD(this);
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_BaoQingTian)
			{
				int p2 = p1._0024Fke().OperationalActivityParms.get_Item(0).P1;
				if (m_dcBase._0024uUe() != p2)
				{
					_0024lnB(p2);
				}
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BaoQingTian && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0 && configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1 == m_dcBase._0024uUe())
			{
				_0024KnB();
			}
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		if (m_dcBase._0024uUe() != 0)
		{
			_0024HnB();
		}
		return true;
	}

	public int _0024pjD()
	{
		return m_dcBase._0024uUe();
	}

	public BaoQingTianCaseInfo _0024PjD(int p1)
	{
		return m_dcBase._0024vUe(p1);
	}

	public bool _0024qjD(int p1, int p2, List<int> p3, out int p4)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024PjD(p1);
		if (baoQingTianCaseInfo == null)
		{
			p4 = 11000;
			return false;
		}
		ConfigDataBaoQingTianQuestionInfo configDataBaoQingTianQuestionInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianQuestionInfo(p2);
		if (configDataBaoQingTianQuestionInfo == null)
		{
			p4 = 11003;
			return false;
		}
		BaoQingTianQuestionInfo baoQingTianQuestionInfo = baoQingTianCaseInfo._0024cEb(p2);
		if (baoQingTianQuestionInfo == null)
		{
			p4 = 11001;
			return false;
		}
		if (baoQingTianQuestionInfo.IsCompleted)
		{
			p4 = 11002;
			return false;
		}
		foreach (int item in p3)
		{
			if (!baoQingTianCaseInfo.QuestionClueIds.Contains(item))
			{
				p4 = 11005;
				return false;
			}
		}
		if (configDataBaoQingTianQuestionInfo.AnswerList.Count != p3.Count)
		{
			p4 = 11004;
			return false;
		}
		foreach (int answer in configDataBaoQingTianQuestionInfo.AnswerList)
		{
			if (!p3.Contains(answer))
			{
				p4 = 11004;
				return false;
			}
		}
		p4 = 0;
		return true;
	}

	public void _0024QjD(int p1, int p2)
	{
		m_dcBase._0024zUe(p1, p2, p3: true);
		_0024JnB(p1);
	}

	public bool _0024rjD(int p1, out int p2)
	{
		if (!_0024LnB(p1, out p2))
		{
			return false;
		}
		int battleSceneId = _0024PjD(p1).Config.BattleSceneId;
		m_compBattleBase._0024LKd(BattleType.BattleType_BaoQingTian, p1, battleSceneId);
		m_operateLog.OutputFightOperateLog(battleSceneId, BattleType.BattleType_BaoQingTian, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		p2 = 0;
		return true;
	}

	public void _0024RjD(int p1, List<int> p2, bool p3)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024PjD(p1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		bool flag = !_0024sjD(p1);
		if (p3 & flag)
		{
			ConfigDataBaoQingTianCaseInfo config = baoQingTianCaseInfo.Config;
			if (config.EnergySuccess > 0)
			{
				m_compBasicBase._0024DkD(-config.EnergySuccess, GameFunctionType.GameFunctionType_BaoQingTian, p3: true, p1.ToString());
			}
			if (config.PlayerExpReward > 0)
			{
				m_compBasicBase._0024dkD(config.PlayerExpReward, GameFunctionType.GameFunctionType_BaoQingTian, p1.ToString());
			}
			if (config.CharExpReward > 0 && p2 != null && p2.Count > 0)
			{
				foreach (int item in p2)
				{
					m_compCharacter._0024unD(item, config.CharExpReward, GameFunctionType.GameFunctionType_BaoQingTian);
				}
			}
			m_dcBase._0024ave(p1, p2: true);
		}
		m_compBattleBase._0024rKd();
		_0024mnB(p1);
	}

	public bool _0024sjD(int p1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024PjD(p1);
		if (baoQingTianCaseInfo == null)
		{
			return false;
		}
		if (baoQingTianCaseInfo.Config.BattleSceneId != 0)
		{
			return baoQingTianCaseInfo.IsCompletedCourtBattle;
		}
		int p2;
		return _0024MnB(p1, out p2);
	}

	public bool _0024SjD(int p1, out int p2)
	{
		ConfigDataBaoQingTianBookDialogueInfo configDataBaoQingTianBookDialogueInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianBookDialogueInfo(p1);
		if (configDataBaoQingTianBookDialogueInfo == null)
		{
			p2 = 11008;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataBaoQingTianBookDialogueInfo.UnlockCond, out p2))
		{
			return false;
		}
		m_dcBase._0024Ave(p1);
		p2 = 0;
		return true;
	}

	protected void _0024HnB(int p1 = 0)
	{
		int p2 = ((p1 != 0) ? p1 : m_dcBase._0024uUe());
		_0024inB(p2);
		foreach (BaoQingTianCaseInfo item in m_dcBase._0024VUe())
		{
			if (!_0024sjD(item.Id))
			{
				_0024InB(item.Id);
				_0024jnB(item.Id);
				_0024JnB(item.Id);
				_0024knB(item.Id);
			}
		}
	}

	protected void _0024inB(int p1)
	{
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(p1);
		if (configDataBaoQingTianActivityInfo == null)
		{
			return;
		}
		foreach (int @case in configDataBaoQingTianActivityInfo.CaseList)
		{
			if (_0024PjD(@case) == null)
			{
				ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(@case);
				if (configDataBaoQingTianCaseInfo != null && m_compConditionBase._0024cQD(configDataBaoQingTianCaseInfo.UnlockCond, out var _))
				{
					BaoQingTianCaseInfo p3 = new BaoQingTianCaseInfo(@case);
					m_dcBase._0024wUe(p3);
				}
			}
		}
	}

	protected void _0024InB(int p1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024PjD(p1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianCaseDescriptInfo descriptConf in baoQingTianCaseInfo.Config.DescriptConfs)
		{
			if (!baoQingTianCaseInfo.CaseDescriptIds.Contains(descriptConf.ID) && m_compConditionBase._0024cQD(descriptConf.UnlockCond, out var _))
			{
				m_dcBase._0024xUe(p1, descriptConf.ID);
			}
		}
	}

	protected void _0024jnB(int p1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024PjD(p1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianNoteInfo noteConf in baoQingTianCaseInfo.Config.NoteConfs)
		{
			if (!baoQingTianCaseInfo.NoteIds.Contains(noteConf.ID) && m_compConditionBase._0024cQD(noteConf.UnlockCond, out var _))
			{
				m_dcBase._0024XUe(p1, noteConf.ID);
			}
		}
	}

	protected void _0024JnB(int p1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024PjD(p1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianQuestionInfo questionConf in baoQingTianCaseInfo.Config.QuestionConfs)
		{
			if (m_dcBase._0024YUe(p1, questionConf.ID) != null)
			{
				continue;
			}
			bool flag = true;
			if (questionConf.PerQuestionList.Count > 0)
			{
				foreach (int perQuestion in questionConf.PerQuestionList)
				{
					BaoQingTianQuestionInfo baoQingTianQuestionInfo = m_dcBase._0024YUe(p1, perQuestion);
					if (baoQingTianQuestionInfo == null || !baoQingTianQuestionInfo.IsCompleted)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag && m_compConditionBase._0024cQD(questionConf.UnlockCond, out var _))
			{
				BaoQingTianQuestionInfo p3 = new BaoQingTianQuestionInfo(questionConf.ID);
				m_dcBase._0024yUe(p1, p3);
			}
		}
	}

	protected void _0024knB(int p1)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024PjD(p1);
		if (baoQingTianCaseInfo == null)
		{
			return;
		}
		foreach (ConfigDataBaoQingTianQuestionClueInfo questionClueConf in baoQingTianCaseInfo.Config.QuestionClueConfs)
		{
			if (!baoQingTianCaseInfo.QuestionClueIds.Contains(questionClueConf.ID) && m_compConditionBase._0024cQD(questionClueConf.UnlockCond, out var _))
			{
				m_dcBase._0024ZUe(p1, questionClueConf.ID);
			}
		}
	}

	protected void _0024KnB()
	{
		m_dcBase._0024Bve();
	}

	protected void _0024lnB(int p1)
	{
		int num = m_dcBase._0024uUe();
		if (num != 0 && num != p1)
		{
			_0024KnB();
		}
		m_dcBase._0024UUe(p1);
		_0024HnB(p1);
	}

	protected bool _0024LnB(int p1, out int p2)
	{
		if (!_0024MnB(p1, out p2))
		{
			return false;
		}
		p2 = 0;
		return true;
	}

	protected void _0024mnB(int p1)
	{
		_0024HnB();
	}

	protected bool _0024MnB(int p1, out int p2)
	{
		BaoQingTianCaseInfo baoQingTianCaseInfo = _0024PjD(p1);
		if (baoQingTianCaseInfo == null)
		{
			p2 = 11000;
			return false;
		}
		foreach (ConfigDataBaoQingTianQuestionInfo questionConf in baoQingTianCaseInfo.Config.QuestionConfs)
		{
			BaoQingTianQuestionInfo baoQingTianQuestionInfo = baoQingTianCaseInfo._0024cEb(questionConf.ID);
			if (baoQingTianQuestionInfo == null)
			{
				p2 = 11001;
				return false;
			}
			if (!baoQingTianQuestionInfo.IsCompleted)
			{
				p2 = 11006;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public bool _0024tjD(int p1)
	{
		ConfigDataBaoQingTianCaseDescriptInfo configDataBaoQingTianCaseDescriptInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseDescriptInfo(p1);
		if (configDataBaoQingTianCaseDescriptInfo == null)
		{
			return false;
		}
		int p2;
		return m_compConditionBase._0024cQD(configDataBaoQingTianCaseDescriptInfo.UnlockCond, out p2);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.CompleteWayPointEvent };
	}

	public void OnEvent(GameEvent p1)
	{
		if (m_dcBase._0024uUe() != 0 && p1.m_eventId == GameEventIdDefine.CompleteWayPointEvent && p1 is EnumableGameEvent enumableGameEvent)
		{
			_0024nnB(enumableGameEvent.m_p3, enumableGameEvent.m_p1);
		}
	}

	private void _0024nnB(int p1, int p2)
	{
		if (m_compMapBase._0024lre(p1, p2, OperationalActivityType.OperationalActivityType_BaoQingTian))
		{
			_0024HnB();
		}
	}

	protected void _0024NnB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_BaoQingTian)
		{
			int p2 = p1._0024Fke().OperationalActivityParms.get_Item(0).P1;
			if (m_dcBase._0024uUe() != p2)
			{
				_0024lnB(p2);
			}
		}
	}

	protected void _0024onB(ILBOperationalActivityBase p1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_BaoQingTian && configDataOperationalActivityInfo.OperationalActivityParms.Count != 0 && configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1 == m_dcBase._0024uUe())
		{
			_0024KnB();
		}
	}

	public void _0024TjD(int p1)
	{
		if (p1 == 0)
		{
			m_dcBase._0024Bve();
			{
				foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024vZD())
				{
					if (item._0024fke() != OperationalActivityType.OperationalActivityType_BaoQingTian)
					{
						continue;
					}
					WorldInfo worldInfo = m_compWorldMapBase._0024kXD(item._0024Fke().OperationalActivityParms.get_Item(0).P3);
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
								m_compWorldMapBase._0024ore(@event.ID);
							}
						}
					}
					_0024lnB(item._0024Fke().OperationalActivityParms.get_Item(0).P1);
					break;
				}
				return;
			}
		}
		m_dcBase._0024WUe(p1);
	}
}
