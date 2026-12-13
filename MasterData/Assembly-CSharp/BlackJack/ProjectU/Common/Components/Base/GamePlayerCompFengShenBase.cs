using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFengShenBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompFengShenBase, IGamePlayerComp, IGamePlayerFengShenBase, ICustomizedProviderForBattle, ICustomizedFaBaoProviderForBattle
{
	protected IFengShenDataContainerBase m_dcBase;

	protected IGamePlayerCompOperationalActivityBase m_compActivityBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	protected IOperateLog m_operateLog;

	protected Dictionary<int, IStaticActor> m_staticActors = new Dictionary<int, IStaticActor>();

	protected const float MultipleRatioBase = 10000f;

	public override string GetName()
	{
		return "FengShen";
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compActivityBase != null)
		{
			m_compActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_FengShen)
				{
					_0024OsB(iLBOperationalActivityBase);
					m_dcBase._0024mRe();
				}
			};
			m_compActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_FengShen)
				{
					_0024osB(iLBOperationalActivityBase);
				}
			};
		}
		m_staticActors.Clear();
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024Kmd();
		m_compActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_FengShen)
			{
				_0024OsB(iLBOperationalActivityBase);
				m_dcBase._0024mRe();
			}
		};
		m_compActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_FengShen)
			{
				_0024osB(iLBOperationalActivityBase);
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
		m_compBattleBase._0024gFd(this);
		m_compBattleBase._0024iFd(this);
		return true;
	}

	public ConfigDataFengShenEntryInfo _0024SND()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024dTD(OperationalActivityType.OperationalActivityType_FengShen, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024ECe();
		if (configDataOperationalActivityInfo == null)
		{
			return null;
		}
		if (configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
		{
			return null;
		}
		int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
		return ConfigDataLoader.Instance.GetConfigDataFengShenEntryInfo(p);
	}

	public bool _0024tND(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024SND();
		if (configDataFengShenEntryInfo == null)
		{
			_1 = 14857;
			return false;
		}
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(_1);
		if (configDataFengShenRoundInfo == null)
		{
			_1 = 14858;
			return false;
		}
		if (!configDataFengShenEntryInfo.OptionalChiefs.Contains(_1))
		{
			_1 = 14861;
			return false;
		}
		if (ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(_1, _1) == null)
		{
			_1 = -111;
			return false;
		}
		if (m_dcBase._0024NRe() != null)
		{
			_1 = 14859;
			return false;
		}
		int num = m_dcBase._0024dse(_1);
		if (num == 0)
		{
			if (configDataFengShenEntryInfo.StartRoundId != _1)
			{
				_1 = 14860;
				return false;
			}
		}
		else
		{
			ConfigDataFengShenRoundInfo configDataFengShenRoundInfo2 = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(num);
			if (configDataFengShenRoundInfo2 == null)
			{
				_1 = -111;
				return false;
			}
			if ((configDataFengShenRoundInfo2.NextRoundId != 0 || num != _1) && configDataFengShenRoundInfo2.NextRoundId != _1)
			{
				_1 = 14860;
				return false;
			}
		}
		if (!m_compConditionBase._0024kkD(configDataFengShenRoundInfo.UnlockConditions, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024TND(out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		if (m_dcBase._0024NRe() == null)
		{
			_1 = 14850;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024uND(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		if (fengShenRoundInfo == null)
		{
			_1 = 14850;
			return false;
		}
		if (fengShenRoundInfo.AssistId != 0)
		{
			_1 = 14862;
			return false;
		}
		if (fengShenRoundInfo.Schedule == -1)
		{
			_1 = 14880;
			return false;
		}
		ConfigDataFengShenScheduleInfo configDataFengShenScheduleInfo = ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(fengShenRoundInfo.Schedule);
		if (configDataFengShenScheduleInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!configDataFengShenScheduleInfo.IsLoopStart)
		{
			_1 = 14873;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(fengShenRoundInfo.Round) == null)
		{
			_1 = -111;
			return false;
		}
		ConfigDataFengShenRoundChiefRelationInfo relationInfo = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(fengShenRoundInfo.Round, fengShenRoundInfo.ChiefId);
		if (relationInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (fengShenRoundInfo.Loop < 0 || fengShenRoundInfo.Loop >= relationInfo.LoopAssistList.Count)
		{
			_1 = 14863;
			return false;
		}
		int num = relationInfo.LoopAssistList.get_Item(fengShenRoundInfo.Loop);
		ConfigDataFengShenAssistListInfo configDataFengShenAssistListInfo = ConfigDataLoader.Instance.GetConfigDataFengShenAssistListInfo(num);
		if (configDataFengShenAssistListInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!configDataFengShenAssistListInfo.SelectList.Contains(_1))
		{
			_1 = 14863;
			return false;
		}
		return true;
	}

	public bool _0024UND(int _1, int _1, bool _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		if (fengShenRoundInfo == null)
		{
			_1 = 14850;
			return false;
		}
		ConfigDataFengShenSkillInfo skillInfo = ConfigDataFengShenSkillInfo.GetSkillInfo(fengShenRoundInfo.Round, _1, fengShenRoundInfo.TeamLevel);
		if (skillInfo == null)
		{
			_1 = 1025;
			return false;
		}
		if (!(_1 ? skillInfo.Skills : skillInfo.PassiveSkills).Contains(_1))
		{
			_1 = 1025;
			return false;
		}
		IStaticActor staticActor = _0024IsB(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024VCC(_1, _1, out _1);
	}

	public bool _0024vND(int _1, int _1, bool _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		if (m_dcBase._0024NRe() == null)
		{
			_1 = 14850;
			return false;
		}
		IStaticActor staticActor = _0024IsB(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024LHd(_1, _1, out _1);
	}

	public bool _0024VND(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		if (fengShenRoundInfo == null)
		{
			_1 = 14850;
			return false;
		}
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(_1);
		if (configDataFengShenPracticeNodeInfo == null)
		{
			_1 = 14864;
			return false;
		}
		if (configDataFengShenPracticeNodeInfo.ChiefId != fengShenRoundInfo.ChiefId)
		{
			_1 = 14865;
			return false;
		}
		if (configDataFengShenPracticeNodeInfo.RoundId != fengShenRoundInfo.Round)
		{
			_1 = 14883;
			return false;
		}
		if (m_dcBase._0024yRe(_1))
		{
			_1 = 14866;
			return false;
		}
		foreach (int preNode in configDataFengShenPracticeNodeInfo.PreNodes)
		{
			if (!m_dcBase._0024yRe(preNode))
			{
				_1 = 14867;
				return false;
			}
		}
		foreach (FengShenTrainingProperty item in configDataFengShenPracticeNodeInfo.NeedTrainingProperty)
		{
			if (_0024KsB(item.Type) < item.Value)
			{
				_1 = 14868;
				return false;
			}
		}
		return true;
	}

	public bool _0024wND(out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		if (fengShenRoundInfo == null)
		{
			_1 = 14850;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(fengShenRoundInfo.Round) == null)
		{
			_1 = -111;
			return false;
		}
		int schedule = fengShenRoundInfo.Schedule;
		if (schedule == -1)
		{
			return true;
		}
		ConfigDataFengShenScheduleInfo configDataFengShenScheduleInfo = ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(schedule);
		if (configDataFengShenScheduleInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (configDataFengShenScheduleInfo.IsBattleSchedule && !fengShenRoundInfo.IsBattleWin)
		{
			_1 = 14869;
			return false;
		}
		foreach (FengShenMapEventInfo mapEvent in fengShenRoundInfo.MapEvents)
		{
			if (!mapEvent.IsFinished)
			{
				ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(mapEvent.Id);
				if (configDataFengShenMapEventInfo == null)
				{
					_1 = -111;
					return false;
				}
				if (configDataFengShenMapEventInfo.MustHandle)
				{
					_1 = 14882;
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024WND(List<int> _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024SND();
		if (configDataFengShenEntryInfo == null)
		{
			_1 = 14857;
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		if (fengShenRoundInfo == null)
		{
			_1 = 14850;
			return false;
		}
		if (_1 != null && _1.Count > 0)
		{
			if (_1.Count > configDataFengShenEntryInfo.MaxSelectFaBaoCount)
			{
				_1 = 14870;
				return false;
			}
			HashSet<int> hashSet = new HashSet<int>();
			foreach (int item in _1)
			{
				if (!fengShenRoundInfo.GainedFaBao.Contains(item))
				{
					_1 = 14871;
					return false;
				}
				if (!hashSet.Add(item))
				{
					_1 = 14872;
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024xND(out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		if (fengShenRoundInfo == null)
		{
			_1 = 14850;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(fengShenRoundInfo.Round) == null)
		{
			_1 = -111;
			return false;
		}
		if (fengShenRoundInfo.Schedule == -1)
		{
			_1 = 14880;
			return false;
		}
		ConfigDataFengShenScheduleInfo configDataFengShenScheduleInfo = ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(fengShenRoundInfo.Schedule);
		if (configDataFengShenScheduleInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!configDataFengShenScheduleInfo.IsBattleSchedule)
		{
			_1 = 14881;
			return false;
		}
		ConfigDataFengShenRoundChiefRelationInfo relationInfo = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(fengShenRoundInfo.Round, fengShenRoundInfo.ChiefId);
		if (relationInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (fengShenRoundInfo.Loop < 0 || fengShenRoundInfo.Loop >= relationInfo.LoopBattleScenes.Count)
		{
			_1 = -111;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public IEnumerable<FengShenTrainingPropertyType> _0024XND(int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in fengShenTrainingInfo.Properties)
		{
			if (property.Key != FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale && property.Value >= _1)
			{
				yield return property.Key;
			}
		}
	}

	public IEnumerable<int> _0024yND(int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo == null)
		{
			yield break;
		}
		foreach (FengShenTrainingInstructionInfo instructionInfo in fengShenTrainingInfo.InstructionInfos)
		{
			if (ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(instructionInfo.Id).Level >= _1)
			{
				yield return instructionInfo.Id;
			}
		}
	}

	public IStaticActor _0024YND(int _1)
	{
		return _0024IsB(_1);
	}

	public IEnumerable<IStaticActor> _0024zND()
	{
		return _0024jsB();
	}

	public int _0024ZND()
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		if (fengShenRoundInfo == null)
		{
			return 0;
		}
		int num = 0;
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(fengShenRoundInfo.Round);
		if (configDataFengShenRoundInfo != null)
		{
			num += configDataFengShenRoundInfo.DailyAddGold;
		}
		foreach (FengShenDailyExtraAddGoldEffectInfo dailyExtraAddGoldInfo in fengShenRoundInfo.DailyExtraAddGoldInfos)
		{
			num += dailyExtraAddGoldInfo.Value;
		}
		return num;
	}

	public void _0024aoD()
	{
		m_dcBase._0024mRe();
	}

	public bool _0024AoD(int _1, out int _1)
	{
		if (m_dcBase._0024NRe() == null)
		{
			_1 = 14850;
			return false;
		}
		_0024hsB(_1);
		_1 = 0;
		return true;
	}

	public bool _0024boD(int _1, out int _1)
	{
		if (m_dcBase._0024NRe() == null)
		{
			_1 = 14850;
			return false;
		}
		m_dcBase._0024zRe(_1);
		_1 = 0;
		return true;
	}

	public bool _0024BoD(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024SND();
		if (configDataFengShenEntryInfo == null)
		{
			_1 = 14857;
			return false;
		}
		if (!configDataFengShenEntryInfo.OptionalChiefs.Contains(_1))
		{
			_1 = 14861;
			return false;
		}
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(_1);
		if (configDataFengShenRoundInfo == null)
		{
			_1 = 14858;
			return false;
		}
		int num = configDataFengShenEntryInfo.StartRoundId;
		int num2 = 20;
		while (num2-- > 0 && num != _1)
		{
			configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(num);
			if (configDataFengShenRoundInfo == null)
			{
				break;
			}
			num = configDataFengShenRoundInfo.NextRoundId;
		}
		if (num != _1)
		{
			_1 = 14858;
			return false;
		}
		m_dcBase._0024Dse(_1, _1);
		return true;
	}

	public bool _0024coD(FengShenTrainingPropertyType _1, int _1, out int _1)
	{
		if (m_dcBase._0024NRe() == null)
		{
			_1 = 14850;
			return false;
		}
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo != null)
		{
			_0024LsB(_1, _1);
			fengShenTrainingInfo.PropertiesDailyBase.set_Item(_1, _1);
			m_dcBase._0024bse(fengShenTrainingInfo);
		}
		_1 = 0;
		return true;
	}

	public void _0024CoD(int _1)
	{
		m_dcBase._0024pRe(_1);
	}

	public void _0024doD(bool _1, int _1, int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo == null)
		{
			return;
		}
		if (_1)
		{
			fengShenTrainingInfo.EventEffectGroups.Add(new FengShenEffectGroupInfo
			{
				GroupId = _1,
				LifeTime = _1
			});
		}
		else
		{
			fengShenTrainingInfo.EventEffectGroups.Remove((FengShenEffectGroupInfo fengShenEffectGroupInfo) => fengShenEffectGroupInfo.GroupId == _1);
		}
		m_dcBase._0024bse(fengShenTrainingInfo);
	}

	public void _0024DoD(bool _1, int _1, int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo == null)
		{
			return;
		}
		if (_1)
		{
			fengShenTrainingInfo.InstructionInfos.Add(new FengShenTrainingInstructionInfo
			{
				Id = _1,
				LifeTime = _1
			});
		}
		else
		{
			fengShenTrainingInfo.InstructionInfos.Remove((FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo) => fengShenTrainingInstructionInfo.Id == _1);
		}
		m_dcBase._0024bse(fengShenTrainingInfo);
	}

	public void _0024eoD(bool _1, int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo != null)
		{
			if (_1)
			{
				fengShenTrainingInfo.TrainingSkillIds.Add(_1);
			}
			else
			{
				fengShenTrainingInfo.TrainingSkillIds.Remove(_1);
			}
			m_dcBase._0024bse(fengShenTrainingInfo);
		}
	}

	public void _0024EoD(int _1, int _1)
	{
		m_dcBase._0024Ese(_1, _1, _1: false);
	}

	private void _0024bsB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_FengShen)
		{
			_0024osB(_1);
		}
	}

	private void _0024BsB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_FengShen)
		{
			_0024OsB(_1);
			m_dcBase._0024mRe();
		}
	}

	protected void _0024csB(int _1, int _1)
	{
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(_1);
		int initTeamLevel = configDataFengShenRoundInfo.InitTeamLevel;
		bool isSixSkillPoint = configDataFengShenRoundInfo.IsSixSkillPoint;
		m_dcBase._0024MRe(_1, _1, initTeamLevel);
		FengShenActorInfo fengShenActorInfo = _0024isB(_1, _1, initTeamLevel, isSixSkillPoint);
		m_dcBase._0024uRe(fengShenActorInfo);
		ConfigDataFengShenRoundChiefRelationInfo relationInfo = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(_1, _1);
		foreach (int soldier in relationInfo.Soldiers)
		{
			fengShenActorInfo = _0024isB(_1, soldier, initTeamLevel, isSixSkillPoint);
			m_dcBase._0024uRe(fengShenActorInfo);
		}
		_0024lsB(relationInfo.InitTrainingProperty);
		_0024MsB(configDataFengShenRoundInfo.InitTrainingInstructions);
		foreach (int missionId in _0024SND().MissionIds)
		{
			m_compMissionBase._0024YRD(missionId);
		}
	}

	protected void _0024CsB()
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		m_staticActors.Clear();
		m_dcBase._0024nRe();
		m_operateLog.OutputFengShenOperateLog(fengShenRoundInfo, null, null, false);
	}

	protected void _0024dsB(int _1)
	{
		m_dcBase._0024PRe(_1);
		int num = m_dcBase._0024oRe();
		int num2 = m_dcBase._0024QRe();
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(num);
		FengShenActorInfo fengShenActorInfo = _0024isB(num, _1, num2, configDataFengShenRoundInfo.IsSixSkillPoint);
		m_dcBase._0024uRe(fengShenActorInfo);
		ConfigDataFengShenAssistInfo configDataFengShenAssistInfo = ConfigDataLoader.Instance.GetConfigDataFengShenAssistInfo(_1);
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		fengShenTrainingInfo.TrainingSkillIds.Insert(0, configDataFengShenAssistInfo.TrainingSkill);
		m_dcBase._0024bse(fengShenTrainingInfo);
	}

	protected void _0024DsB(int _1, int _1, bool _1)
	{
		_0024IsB(_1)._0024lHd(_1, _1, out var _);
		m_dcBase._0024vRe(_1, _1, _1);
	}

	protected void _0024esB(int _1, int _1, bool _1)
	{
		_0024IsB(_1)._0024MHd(_1, _1, out var _);
		m_dcBase._0024VRe(_1, _1, _1);
	}

	protected void _0024EsB(int _1)
	{
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(_1);
		m_dcBase._0024YRe(_1);
		if (configDataFengShenPracticeNodeInfo.UnlockFaBaoId > 0)
		{
			int num = _0024SND()?.MaxSelectFaBaoCount ?? 0;
			m_dcBase._0024xRe(configDataFengShenPracticeNodeInfo.UnlockFaBaoId, num);
		}
		_0024hsB(configDataFengShenPracticeNodeInfo.AddTeamExp);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.FengShenPractice, _1));
		string text = JsonConvert.SerializeObject(new Dictionary<string, int> { { "experience", configDataFengShenPracticeNodeInfo.AddTeamExp } });
		m_operateLog.OutputFengShenOperateLog(m_dcBase._0024NRe(), FengShenLogAction.Practice, text);
	}

	protected void _0024fsB()
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		int schedule = fengShenRoundInfo.Schedule;
		int num;
		if (schedule == -1)
		{
			num = ConfigDataFengShenScheduleInfo.GetLoopStartId();
		}
		else
		{
			ConfigDataFengShenScheduleInfo configDataFengShenScheduleInfo = ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(schedule);
			num = configDataFengShenScheduleInfo.NextScheduleId;
			if (configDataFengShenScheduleInfo.IsLoopEnd)
			{
				int assistId = fengShenRoundInfo.AssistId;
				m_dcBase._0024qRe();
				m_dcBase._0024URe(assistId);
				m_staticActors.Remove(assistId);
				int num2 = fengShenRoundInfo.Loop + 1;
				m_dcBase._0024ORe(num2);
			}
		}
		_0024foD(num);
	}

	protected void _0024FsB(List<int> _1)
	{
		m_dcBase._0024WRe(_1);
	}

	protected void _0024gsB()
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		int num = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(fengShenRoundInfo.Round, fengShenRoundInfo.ChiefId).LoopBattleScenes.get_Item(fengShenRoundInfo.Loop);
		m_compBattleBase._0024Hfd(BattleType.BattleType_FengShen, fengShenRoundInfo.Round, fengShenRoundInfo.ChiefId, fengShenRoundInfo.Loop, num);
	}

	protected void _0024GsB(int _1, bool _1, List<int> _1)
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		bool? flag = null;
		if (_1)
		{
			m_dcBase._0024sRe(_1: true);
			m_dcBase._0024Gse();
			if (ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(fengShenRoundInfo.Schedule).IsLoopEnd)
			{
				int num = fengShenRoundInfo.Loop + 1;
				ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(fengShenRoundInfo.Round);
				if (num >= configDataFengShenRoundInfo.MaxLoopCount)
				{
					m_dcBase._0024Dse(fengShenRoundInfo.ChiefId, fengShenRoundInfo.Round);
					m_dcBase._0024nRe();
					m_staticActors.Clear();
					flag = true;
				}
			}
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.FengShenBattleFinish, _1, _1 ? 1 : 0));
		m_compBattleBase._0024nfd();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("result", (!_1) ? 1 : 0);
		if (_1 != null)
		{
			dictionary.Add("heroid", _1);
		}
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFengShenOperateLog(fengShenRoundInfo, FengShenLogAction.Battle, text, flag);
	}

	private void _0024hsB(int _1)
	{
		if (_1 > 0)
		{
			int num = m_dcBase._0024QRe();
			int num2 = _0024HsB(_1);
			if (num < num2)
			{
				_0024ksB(num2);
			}
		}
	}

	private int _0024HsB(int _1)
	{
		m_dcBase._0024rRe(out var _2, out var _3);
		int maxLevel = ConfigDataFengShenLevelInfo.GetMaxLevel();
		if (_2 >= maxLevel)
		{
			return maxLevel;
		}
		_3 += _1;
		ConfigDataFengShenLevelInfo configDataFengShenLevelInfo = ConfigDataLoader.Instance.GetConfigDataFengShenLevelInfo(_2);
		while (_2 < maxLevel && configDataFengShenLevelInfo != null && _3 >= configDataFengShenLevelInfo.Exp)
		{
			_3 -= configDataFengShenLevelInfo.Exp;
			_2++;
			configDataFengShenLevelInfo = ConfigDataLoader.Instance.GetConfigDataFengShenLevelInfo(_2);
		}
		if (_2 >= maxLevel)
		{
			_3 = 0;
		}
		m_dcBase._0024RRe(_2, _3);
		return _2;
	}

	private FengShenActorInfo _0024isB(int _1, int _1, int _1, bool _1)
	{
		FengShenActorInfo fengShenActorInfo = new FengShenActorInfo
		{
			CharId = _1
		};
		ConfigDataFengShenSkillInfo skillInfo = ConfigDataFengShenSkillInfo.GetSkillInfo(_1, _1, _1);
		if (skillInfo == null)
		{
			return fengShenActorInfo;
		}
		IStaticActor staticActor = StaticActor.Builder._0024unB(_1, _1, _1, StaticActorSourceFromType.FengShen);
		if (staticActor == null)
		{
			return fengShenActorInfo;
		}
		staticActor._0024nHd();
		int _2;
		foreach (int skill in skillInfo.Skills)
		{
			if (staticActor._0024VCC(_1: true, skill, out _2))
			{
				staticActor._0024lHd(_1: true, skill, out _2);
				fengShenActorInfo.Skills.Add(skill);
			}
		}
		foreach (int passiveSkill in skillInfo.PassiveSkills)
		{
			if (staticActor._0024VCC(_1: false, passiveSkill, out _2))
			{
				staticActor._0024lHd(_1: false, passiveSkill, out _2);
				fengShenActorInfo.PassiveSkills.Add(passiveSkill);
			}
		}
		return fengShenActorInfo;
	}

	protected IStaticActor _0024IsB(int _1)
	{
		if (m_staticActors.TryGetValue(_1, out var value))
		{
			return value;
		}
		value = _0024JsB(_1);
		if (value != null)
		{
			m_staticActors.Add(_1, value);
		}
		return value;
	}

	protected IEnumerable<IStaticActor> _0024jsB()
	{
		foreach (int item in m_dcBase._0024TRe())
		{
			yield return _0024IsB(item);
		}
	}

	private IStaticActor _0024JsB(int _1)
	{
		FengShenActorInfo fengShenActorInfo = m_dcBase._0024tRe(_1);
		if (fengShenActorInfo == null)
		{
			return null;
		}
		int num = m_dcBase._0024oRe();
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(num);
		if (configDataFengShenRoundInfo == null)
		{
			return null;
		}
		IStaticActor staticActor = StaticActor.Builder._0024unB(_1, m_dcBase._0024QRe(), configDataFengShenRoundInfo.IsSixSkillPoint, StaticActorSourceFromType.FengShen);
		if (staticActor == null)
		{
			return null;
		}
		staticActor._0024nHd();
		staticActor._0024PCC(fengShenActorInfo.Skills);
		staticActor._0024tCC(fengShenActorInfo.PassiveSkills);
		return staticActor;
	}

	private void _0024ksB(int _1)
	{
		int num = m_dcBase._0024oRe();
		foreach (int item in m_dcBase._0024TRe())
		{
			IStaticActor staticActor = _0024IsB(item);
			if (staticActor == null)
			{
				continue;
			}
			staticActor._0024BGd(_1);
			ConfigDataFengShenSkillInfo skillInfo = ConfigDataFengShenSkillInfo.GetSkillInfo(num, item, _1);
			if (skillInfo == null)
			{
				continue;
			}
			int _2;
			foreach (int skill in skillInfo.Skills)
			{
				if (staticActor._0024VCC(_1: true, skill, out _2))
				{
					staticActor._0024lHd(_1: true, skill, out _2);
					m_dcBase._0024vRe(item, skill, _1: true);
				}
			}
			foreach (int passiveSkill in skillInfo.PassiveSkills)
			{
				if (staticActor._0024VCC(_1: false, passiveSkill, out _2))
				{
					staticActor._0024lHd(_1: false, passiveSkill, out _2);
					m_dcBase._0024vRe(item, passiveSkill, _1: false);
				}
			}
		}
	}

	protected virtual void _0024foD(int _1)
	{
		ConfigDataFengShenScheduleInfo configDataFengShenScheduleInfo = ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(_1);
		if (configDataFengShenScheduleInfo == null)
		{
			return;
		}
		m_dcBase._0024pRe(_1);
		m_dcBase._0024sRe(_1: false);
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(m_dcBase._0024oRe());
		if (configDataFengShenRoundInfo != null)
		{
			if (configDataFengShenScheduleInfo.IsLoopStart)
			{
				_0024LsB(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, configDataFengShenRoundInfo.LoopInitMorale);
			}
			if (!configDataFengShenScheduleInfo.IsBattleSchedule)
			{
				m_dcBase._0024zRe(_0024ZND());
				m_dcBase._0024ase();
			}
		}
	}

	private int _0024KsB(FengShenTrainingPropertyType _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo == null)
		{
			return 0;
		}
		fengShenTrainingInfo.Properties.TryGetValue(_1, out var value);
		return value;
	}

	private void _0024lsB(List<FengShenTrainingProperty> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo == null)
		{
			fengShenTrainingInfo = new FengShenTrainingInfo();
		}
		foreach (FengShenTrainingProperty item in _1)
		{
			fengShenTrainingInfo.Properties.set_Item(item.Type, item.Value);
		}
		m_dcBase._0024bse(fengShenTrainingInfo);
	}

	protected void _0024LsB(FengShenTrainingPropertyType _1, int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo == null)
		{
			fengShenTrainingInfo = new FengShenTrainingInfo();
		}
		fengShenTrainingInfo.Properties.set_Item(_1, _1);
		m_dcBase._0024bse(fengShenTrainingInfo);
	}

	protected void _0024msB(FengShenTrainingPropertyType _1, int _1)
	{
		if (_1 == 0)
		{
			return;
		}
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo == null)
		{
			if (_1 < 0)
			{
				return;
			}
			fengShenTrainingInfo = new FengShenTrainingInfo();
		}
		fengShenTrainingInfo.Properties.TryGetValue(_1, out var value);
		_1 += value;
		if (_1 < 0)
		{
			_1 = 0;
		}
		fengShenTrainingInfo.Properties.set_Item(_1, _1);
		_0024hSB(fengShenTrainingInfo);
		m_dcBase._0024bse(fengShenTrainingInfo);
	}

	private void _0024MsB(List<int> _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo == null)
		{
			fengShenTrainingInfo = new FengShenTrainingInfo();
			m_dcBase._0024bse(fengShenTrainingInfo);
		}
		foreach (int item in _1)
		{
			FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo = new FengShenTrainingInstructionInfo
			{
				Id = item
			};
			m_dcBase._0024cse(fengShenTrainingInstructionInfo);
		}
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_FengShen;
	}

	private bool _0024FoD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FoD
		return this._0024FoD(_1, out _1);
	}

	private IEnumerable<int> _0024goD(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $goD
		return this._0024goD(_1);
	}

	private BattleBase _0024GoD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GoD
		return this._0024GoD(_1, _1);
	}

	private void _0024hoD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hoD
		this._0024hoD(_1);
	}

	private void _0024HoD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HoD
		this._0024HoD(_1, out _1);
	}

	private BattleCamp _0024ioD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ioD
		return this._0024ioD(_1);
	}

	private bool _0024IoD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_FengShen)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IoD
		return this._0024IoD(_1);
	}

	private bool _0024joD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		if (_1 == BattleType.BattleType_FengShen)
		{
			_1 = 0;
			FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
			if (fengShenRoundInfo == null)
			{
				_1 = 14850;
				return false;
			}
			bool flag = false;
			foreach (PlayerTeamBattleFormationInfo.Item item in _1)
			{
				if (item.m_charIntanceInfo == null)
				{
					_1 = 14875;
					return false;
				}
				IStaticActor staticActor = _0024IsB(item.m_charIntanceInfo.m_charId);
				if (staticActor == null)
				{
					_1 = 14875;
					return false;
				}
				if (!staticActor._0024oGD().Equals(item.m_charIntanceInfo))
				{
					_1 = 14875;
					return false;
				}
				if (item.m_charIntanceInfo.m_charId == fengShenRoundInfo.ChiefId)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				_1 = 14875;
				return false;
			}
			return true;
		}
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $joD
		return this._0024joD(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024JoD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JoD
		this._0024JoD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024koD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $koD
		this._0024koD(_1, ref _1, ref _1, _1);
	}

	private void _0024KoD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 != BattleType.BattleType_FengShen)
		{
			return;
		}
		foreach (ConfigDataFengShenPracticeNodeInfo item2 in _0024nsB())
		{
			if (item2.SpecifyBuff > 0)
			{
				ParticularBufInfo item = new ParticularBufInfo
				{
					BufId = item2.SpecifyBuff,
					BufSrcType = BufSrcType.FengShen,
					CharId = item2.SpecifyCharId
				};
				_1.Add(item);
			}
		}
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KoD
		this._0024KoD(_1, _1, ref _1, ref _1);
	}

	private void _0024loD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != BattleType.BattleType_FengShen)
		{
			return;
		}
		foreach (ConfigDataFengShenPracticeNodeInfo item in _0024nsB())
		{
			if (item.UnlockAffixType == AffixType.AffixType_Buff)
			{
				switch (item.EffectType)
				{
				case AffixEffectTarget.AffixEffectTarget_Side:
					_1.Add(item.Param);
					break;
				case AffixEffectTarget.AffixEffectTarget_Enemy:
					_1.Add(item.Param);
					break;
				case AffixEffectTarget.AffixEffectTarget_Both:
					_1.Add(item.Param);
					_1.Add(item.Param);
					break;
				}
			}
		}
		foreach (FengShenBattleScheduleInfo item2 in m_dcBase._0024hse())
		{
			_1.Add(item2.AssistId);
		}
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $loD
		this._0024loD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024LoD(BattleType _1)
	{
		if (_1 != BattleType.BattleType_FengShen)
		{
			yield break;
		}
		foreach (ConfigDataFengShenPracticeNodeInfo item in _0024nsB())
		{
			if (item.UnlockAffixType == AffixType.AffixType_EventTrigger)
			{
				yield return item.Param;
			}
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LoD
		return this._0024LoD(_1);
	}

	private List<ConfigDataFengShenPracticeNodeInfo> _0024nsB()
	{
		List<ConfigDataFengShenPracticeNodeInfo> list = new List<ConfigDataFengShenPracticeNodeInfo>();
		foreach (int item in m_dcBase._0024XRe())
		{
			ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(item);
			if (configDataFengShenPracticeNodeInfo != null && (configDataFengShenPracticeNodeInfo.SpecifyBuff != 0 || configDataFengShenPracticeNodeInfo.UnlockAffixType != AffixType.AffixType_None))
			{
				list.Add(configDataFengShenPracticeNodeInfo);
			}
		}
		return list;
	}

	private IEnumerable<BattleType> _0024moD()
	{
		yield return BattleType.BattleType_FengShen;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024XFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $moD
		return this._0024moD();
	}

	private bool _0024MoD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_FengShen)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024yFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MoD
		return this._0024MoD(_1);
	}

	private void _0024noD(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		if (_1 != BattleType.BattleType_FengShen)
		{
			return;
		}
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024NsB();
		if (list != null)
		{
			if (list.Count > 0)
			{
				_1.m_fabaoItems.AddRange(list);
			}
			ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024SND();
			if (configDataFengShenEntryInfo != null && configDataFengShenEntryInfo.FaBaoRuleId > 0)
			{
				_1.m_fabaoRuleId = configDataFengShenEntryInfo.FaBaoRuleId;
			}
		}
	}

	void ICustomizedFaBaoProviderForBattle._0024YFd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $noD
		this._0024noD(_1, _1);
	}

	private bool _0024NoD(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == BattleType.BattleType_FengShen)
		{
			List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024NsB();
			if (list.Count != _1.m_fabaoItems.Count)
			{
				_1 = 14874;
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = list.get_Item(i);
				if (!_1.m_fabaoItems.get_Item(i).m_faBaoInstanceInfo.Equals(faBaoItem.m_faBaoInstanceInfo))
				{
					_1 = 14874;
					return false;
				}
			}
			int num = 0;
			ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024SND();
			if (configDataFengShenEntryInfo != null)
			{
				num = configDataFengShenEntryInfo.FaBaoRuleId;
			}
			if (num != _1.m_fabaoRuleId)
			{
				_1 = 14874;
				return false;
			}
			if (_1.m_fabaoCarryId != 0)
			{
				_1 = 14874;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedFaBaoProviderForBattle._0024zFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NoD
		return this._0024NoD(_1, _1, out _1);
	}

	private List<PlayerTeamBattleFormationInfo.FaBaoItem> _0024NsB()
	{
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = new List<PlayerTeamBattleFormationInfo.FaBaoItem>();
		IEnumerable<int> enumerable = m_dcBase._0024wRe();
		int num = 1;
		foreach (int item in enumerable)
		{
			FaBaoInstanceInfo faBaoInstanceInfo = new FaBaoInstanceInfo(item);
			faBaoInstanceInfo.CurLevel = new FaBaoLevelInfo
			{
				Level = 1
			};
			PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = new PlayerTeamBattleFormationInfo.FaBaoItem();
			faBaoItem.m_faBaoInstanceInfo = faBaoInstanceInfo;
			faBaoItem.m_slotId = num;
			num++;
			list.Add(faBaoItem);
		}
		return list;
	}

	private void _0024osB(ILBOperationalActivityBase _1)
	{
		int p = _1._0024ECe().OperationalActivityParms.get_Item(0).P1;
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEntryInfo(p);
		if (configDataFengShenEntryInfo == null)
		{
			return;
		}
		foreach (int missionId in configDataFengShenEntryInfo.MissionIds)
		{
			if (!m_compMissionBase._0024cSD(missionId, out var _, out var _3, _1: false) && _3 != 4601)
			{
				_0024MPB("StartActivityTasks mission:{0} Accept failed, err:{1}", missionId, _3);
			}
		}
		_0024lPB("StartActivityTasks");
	}

	private void _0024OsB(ILBOperationalActivityBase _1)
	{
		int p = _1._0024ECe().OperationalActivityParms.get_Item(0).P1;
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEntryInfo(p);
		if (configDataFengShenEntryInfo != null)
		{
			_0024ooD(configDataFengShenEntryInfo);
			m_compMissionBase._0024Kbe(MissionType.MissionType_Fengshen);
		}
	}

	protected virtual void _0024ooD(ConfigDataFengShenEntryInfo _1)
	{
	}

	public bool _0024OoD(int _1, int _1, int _1, out int _1)
	{
		ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(_1);
		if (configDataFengShenMapEventInfo == null)
		{
			_1 = 14878;
			return false;
		}
		FengShenMapEventInfo fengShenMapEventInfo = _0024psB(_1, _1);
		if (fengShenMapEventInfo == null)
		{
			_1 = 14876;
			return false;
		}
		if (fengShenMapEventInfo.IsFinished)
		{
			_1 = 14877;
			return false;
		}
		if (_1 < 0 || _1 >= configDataFengShenMapEventInfo.DialogSelectedEffects.Count)
		{
			_1 = 14879;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024poD(int _1, int _1, int _1)
	{
		FengShenMapEventInfo fengShenMapEventInfo = _0024psB(_1, _1);
		fengShenMapEventInfo.IsFinished = true;
		m_dcBase._0024ese(fengShenMapEventInfo);
		ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(_1);
		int num = configDataFengShenMapEventInfo.DialogSelectedEffects.get_Item(_1);
		int num2 = 0;
		if (configDataFengShenMapEventInfo.DialogSelectedEffectLifeTimes.Count > _1)
		{
			num2 = configDataFengShenMapEventInfo.DialogSelectedEffectLifeTimes.get_Item(_1);
		}
		ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(num);
		foreach (int effectId in configDataFengShenEffectGroupInfo.EffectIds)
		{
			_0024PsB(effectId, num2, configDataFengShenEffectGroupInfo.ID);
		}
		if (configDataFengShenEffectGroupInfo.IsTrainingEffectGroup)
		{
			_0024FSB(num, num2);
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.FengShenMapEventComplete, _1));
		string text = JsonConvert.SerializeObject(new Dictionary<string, int>
		{
			{ "profitid", _1 },
			{ "selectindex", _1 }
		});
		m_operateLog.OutputFengShenOperateLog(m_dcBase._0024NRe(), FengShenLogAction.Event, text);
	}

	protected FengShenMapEventInfo _0024psB(int _1, int _1)
	{
		return m_dcBase._0024NRe()?.MapEvents.Find((FengShenMapEventInfo fengShenMapEventInfo) => fengShenMapEventInfo.Id == _1 && fengShenMapEventInfo.Location == _1);
	}

	protected void _0024PsB(int _1, int _1, int _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (configDataFengShenEffectInfo != null)
		{
			switch (configDataFengShenEffectInfo.FuncType)
			{
			case FengShenEffectType.FengShenEffectType_BattleScheduleEffect:
				_0024qsB(configDataFengShenEffectInfo, _1);
				break;
			case FengShenEffectType.FengShenEffectType_AddTrainingProperty:
				_0024msB((FengShenTrainingPropertyType)configDataFengShenEffectInfo.P1, configDataFengShenEffectInfo.P2);
				break;
			case FengShenEffectType.FengShenEffectType_AddGoldImmediately:
				m_dcBase._0024zRe(configDataFengShenEffectInfo.P1);
				break;
			case FengShenEffectType.FengShenEffectType_AddSoldier:
				_0024QsB(configDataFengShenEffectInfo.P1);
				break;
			case FengShenEffectType.FengShenEffectType_AddTrainingInstruction:
				_0024rsB(configDataFengShenEffectInfo);
				break;
			case FengShenEffectType.FengShenEffectType_AddGold:
				_0024RsB(configDataFengShenEffectInfo.P1, configDataFengShenEffectInfo.P2);
				break;
			case FengShenEffectType.FengShenEffectType_ReplaceSoldier:
				_0024ssB(configDataFengShenEffectInfo.P1, configDataFengShenEffectInfo.P2);
				break;
			}
		}
	}

	private void _0024qsB(ConfigDataFengShenEffectInfo _1, int _1)
	{
		m_dcBase._0024gse(_1.ID, _1);
	}

	private void _0024QsB(int _1)
	{
		if (m_dcBase._0024SRe(_1))
		{
			return;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		if (fengShenRoundInfo != null)
		{
			int round = fengShenRoundInfo.Round;
			ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(round);
			if (configDataFengShenRoundInfo != null)
			{
				FengShenActorInfo fengShenActorInfo = _0024isB(round, _1, fengShenRoundInfo.TeamLevel, configDataFengShenRoundInfo.IsSixSkillPoint);
				m_dcBase._0024uRe(fengShenActorInfo);
			}
		}
	}

	private void _0024rsB(ConfigDataFengShenEffectInfo _1)
	{
		int p = _1.P1;
		if (ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p) != null)
		{
			FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
			if (fengShenTrainingInfo != null)
			{
				FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo = new FengShenTrainingInstructionInfo();
				fengShenTrainingInstructionInfo.Id = p;
				fengShenTrainingInstructionInfo.LifeTime = _1.P2;
				fengShenTrainingInfo.InstructionInfos.Add(fengShenTrainingInstructionInfo);
				m_dcBase._0024bse(fengShenTrainingInfo);
			}
		}
	}

	private void _0024RsB(int _1, int _1)
	{
		if (_1 != 0 && _1 >= 0)
		{
			FengShenDailyExtraAddGoldEffectInfo fengShenDailyExtraAddGoldEffectInfo = new FengShenDailyExtraAddGoldEffectInfo
			{
				Value = _1,
				LeftTime = _1
			};
			m_dcBase._0024ZRe(fengShenDailyExtraAddGoldEffectInfo);
		}
	}

	private void _0024ssB(int _1, int _1)
	{
		if (!m_dcBase._0024SRe(_1) || m_dcBase._0024SRe(_1))
		{
			return;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		if (fengShenRoundInfo == null || _1 == fengShenRoundInfo.ChiefId || _1 == fengShenRoundInfo.AssistId)
		{
			return;
		}
		int round = fengShenRoundInfo.Round;
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(round);
		if (configDataFengShenRoundInfo != null)
		{
			FengShenActorInfo fengShenActorInfo = _0024isB(round, _1, fengShenRoundInfo.TeamLevel, configDataFengShenRoundInfo.IsSixSkillPoint);
			if (fengShenActorInfo != null)
			{
				m_dcBase._0024URe(_1);
				m_staticActors.Remove(_1);
				m_dcBase._0024uRe(fengShenActorInfo);
			}
		}
	}

	public bool _0024PoD(int _1, out int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024NRe();
		if (fengShenRoundInfo == null)
		{
			_1 = 14850;
			return false;
		}
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1);
		if (configDataFengShenTrainingInstructionInfo == null)
		{
			_1 = 14851;
			return false;
		}
		if (configDataFengShenTrainingInstructionInfo.Type != FengShenTrainingInstructionType.FengShenTrainingInstructionType_Normal)
		{
			_1 = 14851;
			return false;
		}
		if (!fengShenRoundInfo.TrainingInfo.InstructionInfos.Exists((FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo) => fengShenTrainingInstructionInfo.Id == _1))
		{
			_1 = 14851;
			return false;
		}
		if (configDataFengShenTrainingInstructionInfo.NextLevel == 0)
		{
			_1 = 14852;
			return false;
		}
		if (configDataFengShenTrainingInstructionInfo.UpgradeCostGold > fengShenRoundInfo.Gold)
		{
			_1 = 14853;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024qoD(int _1)
	{
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1);
		m_dcBase._0024Bse(_1, configDataFengShenTrainingInstructionInfo.NextLevel);
		m_dcBase._0024zRe(-configDataFengShenTrainingInstructionInfo.UpgradeCostGold);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.FengShenTrainingInstructionUpgrade, _1, configDataFengShenTrainingInstructionInfo.NextLevel));
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (FengShenTrainingPropertyInfo propertyValue in configDataFengShenTrainingInstructionInfo.PropertyValueList)
		{
			dictionary.Add(((int)propertyValue.Key).ToString(), propertyValue.Value);
		}
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFengShenOperateLog(m_dcBase._0024NRe(), FengShenLogAction.TrainingInstructionUpgrade, text);
	}

	public bool _0024QoD(List<int> _1, int _1, out int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		if (fengShenTrainingInfo == null)
		{
			_1 = 14850;
			return false;
		}
		if (fengShenTrainingInfo.ExecInstructionInfos.Count > 0)
		{
			_1 = 14854;
			return false;
		}
		int trainingInstructionCount = _0024SND().TrainingInstructionCount;
		if (_1.Count != trainingInstructionCount)
		{
			_1 = 14855;
			return false;
		}
		foreach (int id in _1)
		{
			if (!fengShenTrainingInfo.InstructionInfos.Exists((FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo) => fengShenTrainingInstructionInfo.Id == id))
			{
				_1 = 14851;
				return false;
			}
		}
		if (_1 > 0 && !fengShenTrainingInfo.TrainingSkillIds.Contains(_1))
		{
			_1 = 14856;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024SsB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		if (_1.IsTrainingEvent)
		{
			_0024TsB(_1, _1.Id);
		}
		else
		{
			_0024usB(_1, _1);
		}
		if (_0024ESB(_1, _1))
		{
			_0024bSB(_1);
		}
	}

	protected FengShenTrainingEffectMultipleResultInfo _0024tsB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		FengShenTrainingEffectMultipleResultInfo fengShenTrainingEffectMultipleResultInfo = null;
		if (_1.IsTrainingEvent)
		{
			_0024TsB(_1, _1.Id);
		}
		else
		{
			fengShenTrainingEffectMultipleResultInfo = _0024usB(_1, _1);
		}
		if (_0024ESB(_1, _1) && _0024iSB(_1))
		{
			Dictionary<FengShenTrainingPropertyType, int> dictionary = new Dictionary<FengShenTrainingPropertyType, int>();
			foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in _1.Properties)
			{
				dictionary.set_Item(property.Key, property.Value);
			}
			_0024bSB(_1);
			if (fengShenTrainingEffectMultipleResultInfo == null)
			{
				fengShenTrainingEffectMultipleResultInfo = new FengShenTrainingEffectMultipleResultInfo();
			}
			foreach (KeyValuePair<FengShenTrainingPropertyType, int> property2 in _1.Properties)
			{
				if (fengShenTrainingEffectMultipleResultInfo.FixedPropertyValue.ContainsKey(property2.Key))
				{
					fengShenTrainingEffectMultipleResultInfo.FixedPropertyValue.get_Item(property2.Key) += property2.Value - dictionary.get_Item(property2.Key);
				}
				else
				{
					fengShenTrainingEffectMultipleResultInfo.FixedPropertyValue.set_Item(property2.Key, property2.Value - dictionary.get_Item(property2.Key));
				}
			}
		}
		return fengShenTrainingEffectMultipleResultInfo;
	}

	private void _0024TsB(FengShenTrainingInfo _1, int _1)
	{
		foreach (FengShenTrainingPropertyInfo propertyValue in ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1).PropertyValueList)
		{
			int value = propertyValue.Value;
			_1.Properties.get_Item(propertyValue.Key) += value;
		}
		_0024hSB(_1);
	}

	private FengShenTrainingEffectMultipleResultInfo _0024usB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1.Id);
		_0024vsB(_1, _1, out var _2);
		foreach (FengShenTrainingPropertyInfo propertyValue in configDataFengShenTrainingInstructionInfo.PropertyValueList)
		{
			FengShenTrainingPropertyType key = propertyValue.Key;
			int value = propertyValue.Value;
			float num = (_2.PropertyMultiple + 10000f) / 10000f;
			float num2 = 0f;
			if (key == FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale)
			{
				num2 = (float)value * num;
				_1.Properties.set_Item(key, Math.Max(_1.Properties.get_Item(key) + (int)Math.Round(num2), 0));
			}
			else
			{
				float num3 = _0024UsB(_1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale));
				num2 = (float)value * num * num3;
				_1.Properties.get_Item(key) += (int)Math.Round(num2);
			}
		}
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> item in _2.FixedPropertyValue)
		{
			_1.Properties.get_Item(item.Key) += item.Value;
		}
		_0024hSB(_1);
		if (configDataFengShenTrainingInstructionInfo.TrainingCostMorale > 0)
		{
			float num4 = Math.Max((_2.CostMoraleMultiple + 10000f) / 10000f, 0f);
			int num5 = (int)Math.Round((float)configDataFengShenTrainingInstructionInfo.TrainingCostMorale * num4);
			int num6 = _1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale);
			_1.Properties.set_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, Math.Max(0, num6 - num5));
		}
		return _2;
	}

	private float _0024UsB(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataFengShenTrainingMoraleMultipleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFengShenTrainingMoraleMultipleInfo())
		{
			if (item.Value.LeftEndPoint <= _1 && item.Value.RightEndPoint > _1)
			{
				return (float)item.Value.Multiple / 10000f;
			}
		}
		return 1f;
	}

	protected virtual void _0024roD()
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		for (int num = fengShenTrainingInfo.InstructionInfos.Count - 1; num >= 0; num--)
		{
			FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo = fengShenTrainingInfo.InstructionInfos.get_Item(num);
			if (fengShenTrainingInstructionInfo.LifeTime > 0)
			{
				fengShenTrainingInstructionInfo.LifeTime--;
				if (fengShenTrainingInstructionInfo.LifeTime == 0)
				{
					fengShenTrainingInfo.InstructionInfos.RemoveAt(num);
				}
			}
		}
		fengShenTrainingInfo.ExecInstructionInfos.Clear();
		fengShenTrainingInfo.TrainingEventCD = Math.Max(0, fengShenTrainingInfo.TrainingEventCD - 1);
		fengShenTrainingInfo.UsedTrainingSkillId = 0;
		for (int num2 = fengShenTrainingInfo.EventEffectGroups.Count - 1; num2 >= 0; num2--)
		{
			FengShenEffectGroupInfo fengShenEffectGroupInfo = fengShenTrainingInfo.EventEffectGroups.get_Item(num2);
			if (fengShenEffectGroupInfo.LifeTime > 0)
			{
				fengShenEffectGroupInfo.LifeTime--;
				if (fengShenEffectGroupInfo.LifeTime == 0)
				{
					fengShenTrainingInfo.EventEffectGroups.RemoveAt(num2);
				}
			}
		}
		_0024HSB(fengShenTrainingInfo);
		m_dcBase._0024bse(fengShenTrainingInfo);
	}

	protected void _0024vsB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, out FengShenTrainingEffectMultipleResultInfo _1)
	{
		_1 = new FengShenTrainingEffectMultipleResultInfo();
		foreach (int item in _0024gSB(_1))
		{
			_0024VsB(_1, _1, item, ref _1);
		}
	}

	protected void _0024VsB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		switch (ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1).FuncType)
		{
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFix:
			_0024wsB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyValueFix:
			_0024WsB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixAfterMorale:
			_0024xsB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixOnIdentical:
			_0024XsB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixOnDifferent:
			_0024ysB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByIndex:
			_0024YsB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyValueFixByIndex:
			_0024zsB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByCount:
			_0024ZsB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyValueFixByCountOnEnd:
			_0024aSB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByMorale:
			_0024ASB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionMoraleToPropertyOnScheduleEnd:
		case FengShenEffectType.FengShenEffectType_TrainingInstructionCostMoraleToPropertyOnScheduleEnd:
			break;
		}
	}

	protected void _0024wsB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024DSB(_1, configDataFengShenEffectInfo.P5))
		{
			_1._0024dHb(configDataFengShenEffectInfo.P2);
			_1._0024DHb(configDataFengShenEffectInfo.P3);
		}
	}

	protected void _0024WsB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024DSB(_1, configDataFengShenEffectInfo.P5))
		{
			_1._0024DHb(configDataFengShenEffectInfo.P3);
			_1._0024EHb(configDataFengShenEffectInfo.PropertyValueList);
		}
	}

	protected void _0024xsB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024DSB(_1, configDataFengShenEffectInfo.P5))
		{
			FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo = _0024eSB(_1, _1);
			if (fengShenTrainingExecInstructionInfo != null && fengShenTrainingExecInstructionInfo._0024cHb().Type == FengShenTrainingInstructionType.FengShenTrainingInstructionType_Morale)
			{
				_1._0024dHb(configDataFengShenEffectInfo.P2);
				_1._0024DHb(configDataFengShenEffectInfo.P3);
			}
		}
	}

	protected void _0024XsB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		if (!_0024iSB(_1))
		{
			return;
		}
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (!_0024DSB(_1, configDataFengShenEffectInfo.P5))
		{
			return;
		}
		int num = 0;
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			if (!execInstructionInfo.IsTrainingEvent)
			{
				if (num == 0)
				{
					num = execInstructionInfo.Id;
				}
				if (num != execInstructionInfo.Id)
				{
					return;
				}
			}
		}
		_1._0024dHb(configDataFengShenEffectInfo.P2);
		_1._0024DHb(configDataFengShenEffectInfo.P3);
	}

	protected void _0024ysB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		if (!_0024iSB(_1))
		{
			return;
		}
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (!_0024DSB(_1, configDataFengShenEffectInfo.P5))
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			if (!execInstructionInfo.IsTrainingEvent && !hashSet.Add(execInstructionInfo.Id))
			{
				return;
			}
		}
		_1._0024dHb(configDataFengShenEffectInfo.P2);
		_1._0024DHb(configDataFengShenEffectInfo.P3);
	}

	protected void _0024YsB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024DSB(_1, configDataFengShenEffectInfo.P5) && configDataFengShenEffectInfo.P4.Contains(_1.Index + 1))
		{
			_1._0024dHb(configDataFengShenEffectInfo.P2);
			_1._0024DHb(configDataFengShenEffectInfo.P3);
		}
	}

	protected void _0024zsB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024DSB(_1, configDataFengShenEffectInfo.P5) && configDataFengShenEffectInfo.P4.Contains(_1.Index + 1))
		{
			_1._0024EHb(configDataFengShenEffectInfo.PropertyValueList);
		}
	}

	protected void _0024ZsB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (!_0024DSB(_1, configDataFengShenEffectInfo.P5))
		{
			return;
		}
		int num = 0;
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			if (!execInstructionInfo.IsTrainingEvent && _0024DSB(execInstructionInfo, configDataFengShenEffectInfo.P4))
			{
				num++;
			}
		}
		if (num >= configDataFengShenEffectInfo.P1)
		{
			_1._0024dHb(configDataFengShenEffectInfo.P2);
		}
	}

	protected void _0024aSB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		int num = 0;
		FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo = null;
		for (int i = 0; i < _1.ExecInstructionInfos.Count; i++)
		{
			FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo2 = _1.ExecInstructionInfos.get_Item(i);
			if (!fengShenTrainingExecInstructionInfo2.IsTrainingEvent)
			{
				if (_0024DSB(fengShenTrainingExecInstructionInfo2, configDataFengShenEffectInfo.P4))
				{
					num++;
				}
				if (num == configDataFengShenEffectInfo.P1)
				{
					fengShenTrainingExecInstructionInfo = fengShenTrainingExecInstructionInfo2;
					break;
				}
			}
		}
		if (fengShenTrainingExecInstructionInfo == _1)
		{
			_1._0024EHb(configDataFengShenEffectInfo.PropertyValueList);
		}
	}

	protected void _0024ASB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024DSB(_1, configDataFengShenEffectInfo.P5))
		{
			int p = configDataFengShenEffectInfo.P1;
			if (_1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale) >= p)
			{
				_1._0024dHb(configDataFengShenEffectInfo.P2);
				_1._0024DHb(configDataFengShenEffectInfo.P3);
			}
		}
	}

	protected void _0024bSB(FengShenTrainingInfo _1)
	{
		foreach (int item in _0024gSB(_1))
		{
			_0024BSB(_1, item);
		}
	}

	protected void _0024BSB(FengShenTrainingInfo _1, int _1)
	{
		switch (ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1).FuncType)
		{
		case FengShenEffectType.FengShenEffectType_TrainingInstructionMoraleFixAndConvertToPropertyWhenFull:
			_0024cSB(_1, _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionMoraleToPropertyOnScheduleEnd:
			_0024CSB(_1, _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionCostMoraleToPropertyOnScheduleEnd:
			_0024dSB(_1, _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByMorale:
			break;
		}
	}

	protected void _0024cSB(FengShenTrainingInfo _1, int _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (configDataFengShenEffectInfo.P4.Count == 0)
		{
			return;
		}
		int num = configDataFengShenEffectInfo.P4.First() - 1;
		FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo = _0024fSB(_1, num);
		if (fengShenTrainingExecInstructionInfo == null || !_0024DSB(fengShenTrainingExecInstructionInfo, configDataFengShenEffectInfo.P5))
		{
			return;
		}
		int num2 = _1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale);
		int num3 = _0024GSB();
		int num4 = configDataFengShenEffectInfo.P1;
		int num5 = 0;
		if (num2 + num4 > num3)
		{
			num4 = num3 - num2;
			num5 = configDataFengShenEffectInfo.P1 - num4;
		}
		_1.Properties.set_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, num2 + num4);
		if (num5 > 0)
		{
			int num6 = ((configDataFengShenEffectInfo.P2 == 0) ? 1 : configDataFengShenEffectInfo.P2);
			int num7 = num5 / num6;
			foreach (FengShenTrainingPropertyInfo propertyValue in configDataFengShenEffectInfo.PropertyValueList)
			{
				_1.Properties.get_Item(propertyValue.Key) += propertyValue.Value * num7;
			}
		}
		_0024hSB(_1);
	}

	protected void _0024CSB(FengShenTrainingInfo _1, int _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		int num = _1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale);
		if (num <= 0)
		{
			return;
		}
		int num2 = num / configDataFengShenEffectInfo.P1;
		foreach (FengShenTrainingPropertyInfo propertyValue in configDataFengShenEffectInfo.PropertyValueList)
		{
			_1.Properties.get_Item(propertyValue.Key) += propertyValue.Value * num2;
		}
	}

	protected void _0024dSB(FengShenTrainingInfo _1, int _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		int num = _1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale);
		if (num <= 0)
		{
			return;
		}
		int num2 = num / configDataFengShenEffectInfo.P1;
		foreach (FengShenTrainingPropertyInfo propertyValue in configDataFengShenEffectInfo.PropertyValueList)
		{
			_1.Properties.get_Item(propertyValue.Key) += propertyValue.Value * num2;
		}
		_1.Properties.set_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, 0);
	}

	protected bool _0024DSB(FengShenTrainingExecInstructionInfo _1, List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		return _1._0024cHb().Tags.Any((FengShenTrainingInstructionTag item) => _1.Contains((int)item));
	}

	protected FengShenTrainingExecInstructionInfo _0024eSB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		FengShenTrainingExecInstructionInfo result = null;
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			if (!execInstructionInfo.IsTrainingEvent)
			{
				if (execInstructionInfo == _1)
				{
					return result;
				}
				result = execInstructionInfo;
			}
		}
		return null;
	}

	protected bool _0024ESB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		return _1.ExecInstructionInfos.LastOrDefault() == _1;
	}

	protected FengShenTrainingExecInstructionInfo _0024fSB(FengShenTrainingInfo _1, int _1)
	{
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			if (execInstructionInfo.Index == _1 && !execInstructionInfo.IsTrainingEvent)
			{
				return execInstructionInfo;
			}
		}
		return null;
	}

	protected void _0024FSB(int _1, int _1)
	{
		FengShenEffectGroupInfo item = new FengShenEffectGroupInfo
		{
			GroupId = _1,
			LifeTime = _1
		};
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Ase();
		fengShenTrainingInfo.EventEffectGroups.Add(item);
		m_dcBase._0024bse(fengShenTrainingInfo);
	}

	protected List<int> _0024gSB(FengShenTrainingInfo _1)
	{
		List<int> list = new List<int>();
		if (_1.UsedTrainingSkillId != 0)
		{
			ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(_1.UsedTrainingSkillId);
			if (configDataFengShenEffectGroupInfo != null)
			{
				list.AddRange(configDataFengShenEffectGroupInfo.EffectIds);
			}
		}
		foreach (FengShenEffectGroupInfo eventEffectGroup in _1.EventEffectGroups)
		{
			ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(eventEffectGroup.GroupId);
			if (configDataFengShenEffectGroupInfo2 != null)
			{
				list.AddRange(configDataFengShenEffectGroupInfo2.EffectIds);
			}
		}
		return list;
	}

	protected int _0024GSB()
	{
		return _0024SND()?.TrainingMoraleMax ?? 0;
	}

	protected void _0024hSB(FengShenTrainingInfo _1)
	{
		int val = _0024GSB();
		int value = Math.Max(Math.Min(_1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale), val), 0);
		_1.Properties.set_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, value);
	}

	protected void _0024HSB(FengShenTrainingInfo _1)
	{
		_1.PropertiesDailyBase.Clear();
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in _1.Properties)
		{
			_1.PropertiesDailyBase.set_Item(property.Key, property.Value);
		}
	}

	protected bool _0024iSB(FengShenTrainingInfo _1)
	{
		int num = _0024SND().TrainingInstructionCount;
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			if (!execInstructionInfo.IsTrainingEvent)
			{
				num--;
			}
		}
		return num == 0;
	}
}
