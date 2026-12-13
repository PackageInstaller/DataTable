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

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compActivityBase != null)
		{
			m_compActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_FengShen)
				{
					_0024JtB(iLBOperationalActivityBase);
					m_dcBase._0024gye();
				}
			};
			m_compActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
			{
				if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_FengShen)
				{
					_0024jtB(iLBOperationalActivityBase);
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
		m_dcBase = _0024fQB()._0024NQd();
		m_compActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compMissionBase = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_FengShen)
			{
				_0024JtB(iLBOperationalActivityBase);
				m_dcBase._0024gye();
			}
		};
		m_compActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_FengShen)
			{
				_0024jtB(iLBOperationalActivityBase);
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
		m_compBattleBase._0024Ikd(this);
		m_compBattleBase._0024Kkd(this);
		return true;
	}

	public ConfigDataFengShenEntryInfo _0024ItD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024UYD(OperationalActivityType.OperationalActivityType_FengShen, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024QIe();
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

	public bool _0024jtD(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024ItD();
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
		if (m_dcBase._0024Hye() != null)
		{
			_1 = 14859;
			return false;
		}
		int num = m_dcBase._0024xye(_1);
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
		if (!m_compConditionBase._0024aPD(configDataFengShenRoundInfo.UnlockConditions, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024JtD(out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		if (m_dcBase._0024Hye() == null)
		{
			_1 = 14850;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ktD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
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

	public bool _0024KtD(int _1, int _1, bool _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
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
		IStaticActor staticActor = _0024DtB(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024rhC(_1, _1, out _1);
	}

	public bool _0024ltD(int _1, int _1, bool _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		if (m_dcBase._0024Hye() == null)
		{
			_1 = 14850;
			return false;
		}
		IStaticActor staticActor = _0024DtB(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024omd(_1, _1, out _1);
	}

	public bool _0024LtD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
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
		if (m_dcBase._0024sye(_1))
		{
			_1 = 14866;
			return false;
		}
		foreach (int preNode in configDataFengShenPracticeNodeInfo.PreNodes)
		{
			if (!m_dcBase._0024sye(preNode))
			{
				_1 = 14867;
				return false;
			}
		}
		foreach (FengShenTrainingProperty item in configDataFengShenPracticeNodeInfo.NeedTrainingProperty)
		{
			if (_0024FtB(item.Type) < item.Value)
			{
				_1 = 14868;
				return false;
			}
		}
		return true;
	}

	public bool _0024mtD(out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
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

	public bool _0024MtD(List<int> _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024ItD();
		if (configDataFengShenEntryInfo == null)
		{
			_1 = 14857;
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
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

	public bool _0024ntD(out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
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
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	public IEnumerable<FengShenTrainingPropertyType> _0024NtD(int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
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

	public IEnumerable<int> _0024otD(int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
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

	public IStaticActor _0024OtD(int _1)
	{
		return _0024DtB(_1);
	}

	public IEnumerable<IStaticActor> _0024ptD()
	{
		return _0024etB();
	}

	public int _0024PtD()
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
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

	public void _0024qtD()
	{
		m_dcBase._0024gye();
	}

	public bool _0024QtD(int _1, out int _1)
	{
		if (m_dcBase._0024Hye() == null)
		{
			_1 = 14850;
			return false;
		}
		_0024ctB(_1);
		_1 = 0;
		return true;
	}

	public bool _0024rtD(int _1, out int _1)
	{
		if (m_dcBase._0024Hye() == null)
		{
			_1 = 14850;
			return false;
		}
		m_dcBase._0024tye(_1);
		_1 = 0;
		return true;
	}

	public bool _0024RtD(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FengShen, out _1))
		{
			return false;
		}
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024ItD();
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
		m_dcBase._0024Xye(_1, _1);
		return true;
	}

	public bool _0024stD(FengShenTrainingPropertyType _1, int _1, out int _1)
	{
		if (m_dcBase._0024Hye() == null)
		{
			_1 = 14850;
			return false;
		}
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
		if (fengShenTrainingInfo != null)
		{
			_0024GtB(_1, _1);
			fengShenTrainingInfo.PropertiesDailyBase.set_Item(_1, _1);
			m_dcBase._0024vye(fengShenTrainingInfo);
		}
		_1 = 0;
		return true;
	}

	public void _0024StD(int _1)
	{
		m_dcBase._0024jye(_1);
	}

	public void _0024ttD(bool _1, int _1, int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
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
		m_dcBase._0024vye(fengShenTrainingInfo);
	}

	public void _0024TtD(bool _1, int _1, int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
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
		m_dcBase._0024vye(fengShenTrainingInfo);
	}

	public void _0024utD(bool _1, int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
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
			m_dcBase._0024vye(fengShenTrainingInfo);
		}
	}

	public void _0024UtD(int _1, int _1)
	{
		m_dcBase._0024Yye(_1, _1, _1: false);
	}

	private void _0024wSB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_FengShen)
		{
			_0024jtB(_1);
		}
	}

	private void _0024WSB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_FengShen)
		{
			_0024JtB(_1);
			m_dcBase._0024gye();
		}
	}

	protected void _0024xSB(int _1, int _1)
	{
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(_1);
		int initTeamLevel = configDataFengShenRoundInfo.InitTeamLevel;
		bool isSixSkillPoint = configDataFengShenRoundInfo.IsSixSkillPoint;
		m_dcBase._0024Gye(_1, _1, initTeamLevel);
		FengShenActorInfo fengShenActorInfo = _0024dtB(_1, _1, initTeamLevel, isSixSkillPoint);
		m_dcBase._0024oye(fengShenActorInfo);
		ConfigDataFengShenRoundChiefRelationInfo relationInfo = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(_1, _1);
		foreach (int soldier in relationInfo.Soldiers)
		{
			fengShenActorInfo = _0024dtB(_1, soldier, initTeamLevel, isSixSkillPoint);
			m_dcBase._0024oye(fengShenActorInfo);
		}
		_0024gtB(relationInfo.InitTrainingProperty);
		_0024HtB(configDataFengShenRoundInfo.InitTrainingInstructions);
		foreach (int missionId in _0024ItD().MissionIds)
		{
			m_compMissionBase._0024qxD(missionId);
		}
	}

	protected void _0024XSB()
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
		m_staticActors.Clear();
		m_dcBase._0024hye();
		m_operateLog.OutputFengShenOperateLog(fengShenRoundInfo, null, null, false);
	}

	protected void _0024ySB(int _1)
	{
		m_dcBase._0024Jye(_1);
		int num = m_dcBase._0024iye();
		int num2 = m_dcBase._0024Kye();
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(num);
		FengShenActorInfo fengShenActorInfo = _0024dtB(num, _1, num2, configDataFengShenRoundInfo.IsSixSkillPoint);
		m_dcBase._0024oye(fengShenActorInfo);
		ConfigDataFengShenAssistInfo configDataFengShenAssistInfo = ConfigDataLoader.Instance.GetConfigDataFengShenAssistInfo(_1);
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
		fengShenTrainingInfo.TrainingSkillIds.Insert(0, configDataFengShenAssistInfo.TrainingSkill);
		m_dcBase._0024vye(fengShenTrainingInfo);
	}

	protected void _0024YSB(int _1, int _1, bool _1)
	{
		_0024DtB(_1)._0024Nmd(_1, _1, out var _);
		m_dcBase._0024pye(_1, _1, _1);
	}

	protected void _0024zSB(int _1, int _1, bool _1)
	{
		_0024DtB(_1)._0024pmd(_1, _1, out var _);
		m_dcBase._0024Pye(_1, _1, _1);
	}

	protected void _0024ZSB(int _1)
	{
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(_1);
		m_dcBase._0024Sye(_1);
		if (configDataFengShenPracticeNodeInfo.UnlockFaBaoId > 0)
		{
			int num = _0024ItD()?.MaxSelectFaBaoCount ?? 0;
			m_dcBase._0024rye(configDataFengShenPracticeNodeInfo.UnlockFaBaoId, num);
		}
		_0024ctB(configDataFengShenPracticeNodeInfo.AddTeamExp);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.FengShenPractice, _1));
		string text = JsonConvert.SerializeObject(new Dictionary<string, int> { { "experience", configDataFengShenPracticeNodeInfo.AddTeamExp } });
		m_operateLog.OutputFengShenOperateLog(m_dcBase._0024Hye(), FengShenLogAction.Practice, text);
	}

	protected void _0024atB()
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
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
				m_dcBase._0024kye();
				m_dcBase._0024Oye(assistId);
				m_staticActors.Remove(assistId);
				int num2 = fengShenRoundInfo.Loop + 1;
				m_dcBase._0024Iye(num2);
			}
		}
		_0024vtD(num);
	}

	protected void _0024AtB(List<int> _1)
	{
		m_dcBase._0024Qye(_1);
	}

	protected void _0024btB()
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
		int num = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(fengShenRoundInfo.Round, fengShenRoundInfo.ChiefId).LoopBattleScenes.get_Item(fengShenRoundInfo.Loop);
		m_compBattleBase._0024JJd(BattleType.BattleType_FengShen, fengShenRoundInfo.Round, fengShenRoundInfo.ChiefId, fengShenRoundInfo.Loop, num);
	}

	protected void _0024BtB(int _1, bool _1, List<int> _1)
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
		bool? flag = null;
		if (_1)
		{
			m_dcBase._0024mye(_1: true);
			m_dcBase._0024AYe();
			if (ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(fengShenRoundInfo.Schedule).IsLoopEnd)
			{
				int num = fengShenRoundInfo.Loop + 1;
				ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(fengShenRoundInfo.Round);
				if (num >= configDataFengShenRoundInfo.MaxLoopCount)
				{
					m_dcBase._0024Xye(fengShenRoundInfo.ChiefId, fengShenRoundInfo.Round);
					m_dcBase._0024hye();
					m_staticActors.Clear();
					flag = true;
				}
			}
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.FengShenBattleFinish, _1, _1 ? 1 : 0));
		m_compBattleBase._0024pJd();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("result", (!_1) ? 1 : 0);
		if (_1 != null)
		{
			dictionary.Add("heroid", _1);
		}
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFengShenOperateLog(fengShenRoundInfo, FengShenLogAction.Battle, text, flag);
	}

	private void _0024ctB(int _1)
	{
		if (_1 > 0)
		{
			int num = m_dcBase._0024Kye();
			int num2 = _0024CtB(_1);
			if (num < num2)
			{
				_0024ftB(num2);
			}
		}
	}

	private int _0024CtB(int _1)
	{
		m_dcBase._0024lye(out var _2, out var _3);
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
		m_dcBase._0024Lye(_2, _3);
		return _2;
	}

	private FengShenActorInfo _0024dtB(int _1, int _1, int _1, bool _1)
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
		IStaticActor staticActor = StaticActor.Builder._0024poB(_1, _1, _1, StaticActorSourceFromType.FengShen);
		if (staticActor == null)
		{
			return fengShenActorInfo;
		}
		staticActor._0024Pmd();
		int _2;
		foreach (int skill in skillInfo.Skills)
		{
			if (staticActor._0024rhC(_1: true, skill, out _2))
			{
				staticActor._0024Nmd(_1: true, skill, out _2);
				fengShenActorInfo.Skills.Add(skill);
			}
		}
		foreach (int passiveSkill in skillInfo.PassiveSkills)
		{
			if (staticActor._0024rhC(_1: false, passiveSkill, out _2))
			{
				staticActor._0024Nmd(_1: false, passiveSkill, out _2);
				fengShenActorInfo.PassiveSkills.Add(passiveSkill);
			}
		}
		return fengShenActorInfo;
	}

	protected IStaticActor _0024DtB(int _1)
	{
		if (m_staticActors.TryGetValue(_1, out var value))
		{
			return value;
		}
		value = _0024EtB(_1);
		if (value != null)
		{
			m_staticActors.Add(_1, value);
		}
		return value;
	}

	protected IEnumerable<IStaticActor> _0024etB()
	{
		foreach (int item in m_dcBase._0024Nye())
		{
			yield return _0024DtB(item);
		}
	}

	private IStaticActor _0024EtB(int _1)
	{
		FengShenActorInfo fengShenActorInfo = m_dcBase._0024nye(_1);
		if (fengShenActorInfo == null)
		{
			return null;
		}
		int num = m_dcBase._0024iye();
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(num);
		if (configDataFengShenRoundInfo == null)
		{
			return null;
		}
		IStaticActor staticActor = StaticActor.Builder._0024poB(_1, m_dcBase._0024Kye(), configDataFengShenRoundInfo.IsSixSkillPoint, StaticActorSourceFromType.FengShen);
		if (staticActor == null)
		{
			return null;
		}
		staticActor._0024Pmd();
		staticActor._0024lhC(fengShenActorInfo.Skills);
		staticActor._0024OhC(fengShenActorInfo.PassiveSkills);
		return staticActor;
	}

	private void _0024ftB(int _1)
	{
		int num = m_dcBase._0024iye();
		foreach (int item in m_dcBase._0024Nye())
		{
			IStaticActor staticActor = _0024DtB(item);
			if (staticActor == null)
			{
				continue;
			}
			staticActor._0024eld(_1);
			ConfigDataFengShenSkillInfo skillInfo = ConfigDataFengShenSkillInfo.GetSkillInfo(num, item, _1);
			if (skillInfo == null)
			{
				continue;
			}
			int _2;
			foreach (int skill in skillInfo.Skills)
			{
				if (staticActor._0024rhC(_1: true, skill, out _2))
				{
					staticActor._0024Nmd(_1: true, skill, out _2);
					m_dcBase._0024pye(item, skill, _1: true);
				}
			}
			foreach (int passiveSkill in skillInfo.PassiveSkills)
			{
				if (staticActor._0024rhC(_1: false, passiveSkill, out _2))
				{
					staticActor._0024Nmd(_1: false, passiveSkill, out _2);
					m_dcBase._0024pye(item, passiveSkill, _1: false);
				}
			}
		}
	}

	protected virtual void _0024vtD(int _1)
	{
		ConfigDataFengShenScheduleInfo configDataFengShenScheduleInfo = ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(_1);
		if (configDataFengShenScheduleInfo == null)
		{
			return;
		}
		m_dcBase._0024jye(_1);
		m_dcBase._0024mye(_1: false);
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(m_dcBase._0024iye());
		if (configDataFengShenRoundInfo != null)
		{
			if (configDataFengShenScheduleInfo.IsLoopStart)
			{
				_0024GtB(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, configDataFengShenRoundInfo.LoopInitMorale);
			}
			if (!configDataFengShenScheduleInfo.IsBattleSchedule)
			{
				m_dcBase._0024tye(_0024PtD());
				m_dcBase._0024uye();
			}
		}
	}

	private int _0024FtB(FengShenTrainingPropertyType _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
		if (fengShenTrainingInfo == null)
		{
			return 0;
		}
		fengShenTrainingInfo.Properties.TryGetValue(_1, out var value);
		return value;
	}

	private void _0024gtB(List<FengShenTrainingProperty> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
		if (fengShenTrainingInfo == null)
		{
			fengShenTrainingInfo = new FengShenTrainingInfo();
		}
		foreach (FengShenTrainingProperty item in _1)
		{
			fengShenTrainingInfo.Properties.set_Item(item.Type, item.Value);
		}
		m_dcBase._0024vye(fengShenTrainingInfo);
	}

	protected void _0024GtB(FengShenTrainingPropertyType _1, int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
		if (fengShenTrainingInfo == null)
		{
			fengShenTrainingInfo = new FengShenTrainingInfo();
		}
		fengShenTrainingInfo.Properties.set_Item(_1, _1);
		m_dcBase._0024vye(fengShenTrainingInfo);
	}

	protected void _0024htB(FengShenTrainingPropertyType _1, int _1)
	{
		if (_1 == 0)
		{
			return;
		}
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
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
		_0024cTB(fengShenTrainingInfo);
		m_dcBase._0024vye(fengShenTrainingInfo);
	}

	private void _0024HtB(List<int> _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
		if (fengShenTrainingInfo == null)
		{
			fengShenTrainingInfo = new FengShenTrainingInfo();
			m_dcBase._0024vye(fengShenTrainingInfo);
		}
		foreach (int item in _1)
		{
			FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo = new FengShenTrainingInstructionInfo
			{
				Id = item
			};
			m_dcBase._0024wye(fengShenTrainingInstructionInfo);
		}
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_FengShen;
	}

	private bool _0024VtD(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VtD
		return this._0024VtD(_1, out _1);
	}

	private IEnumerable<int> _0024wtD(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wtD
		return this._0024wtD(_1);
	}

	private BattleBase _0024WtD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WtD
		return this._0024WtD(_1, _1);
	}

	private void _0024xtD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xtD
		this._0024xtD(_1);
	}

	private void _0024XtD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XtD
		this._0024XtD(_1, out _1);
	}

	private BattleCamp _0024ytD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ytD
		return this._0024ytD(_1);
	}

	private bool _0024YtD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_FengShen)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YtD
		return this._0024YtD(_1);
	}

	private bool _0024ztD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		if (_1 == BattleType.BattleType_FengShen)
		{
			_1 = 0;
			FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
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
				IStaticActor staticActor = _0024DtB(item.m_charIntanceInfo.m_charId);
				if (staticActor == null)
				{
					_1 = 14875;
					return false;
				}
				if (!staticActor._0024MLD().Equals(item.m_charIntanceInfo))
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

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ztD
		return this._0024ztD(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024ZtD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZtD
		this._0024ZtD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024aTD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aTD
		this._0024aTD(_1, ref _1, ref _1, _1);
	}

	private void _0024ATD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		if (_1 != BattleType.BattleType_FengShen)
		{
			return;
		}
		foreach (ConfigDataFengShenPracticeNodeInfo item2 in _0024itB())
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

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ATD
		this._0024ATD(_1, _1, ref _1, ref _1);
	}

	private void _0024bTD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != BattleType.BattleType_FengShen)
		{
			return;
		}
		foreach (ConfigDataFengShenPracticeNodeInfo item in _0024itB())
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
		foreach (FengShenBattleScheduleInfo item2 in m_dcBase._0024bYe())
		{
			_1.Add(item2.AssistId);
		}
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bTD
		this._0024bTD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024BTD(BattleType _1)
	{
		if (_1 != BattleType.BattleType_FengShen)
		{
			yield break;
		}
		foreach (ConfigDataFengShenPracticeNodeInfo item in _0024itB())
		{
			if (item.UnlockAffixType == AffixType.AffixType_EventTrigger)
			{
				yield return item.Param;
			}
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BTD
		return this._0024BTD(_1);
	}

	private List<ConfigDataFengShenPracticeNodeInfo> _0024itB()
	{
		List<ConfigDataFengShenPracticeNodeInfo> list = new List<ConfigDataFengShenPracticeNodeInfo>();
		foreach (int item in m_dcBase._0024Rye())
		{
			ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(item);
			if (configDataFengShenPracticeNodeInfo != null && (configDataFengShenPracticeNodeInfo.SpecifyBuff != 0 || configDataFengShenPracticeNodeInfo.UnlockAffixType != AffixType.AffixType_None))
			{
				list.Add(configDataFengShenPracticeNodeInfo);
			}
		}
		return list;
	}

	private IEnumerable<BattleType> _0024cTD()
	{
		yield return BattleType.BattleType_FengShen;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024aKd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cTD
		return this._0024cTD();
	}

	private bool _0024CTD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_FengShen)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024AKd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CTD
		return this._0024CTD(_1);
	}

	private void _0024dTD(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		if (_1 != BattleType.BattleType_FengShen)
		{
			return;
		}
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024ItB();
		if (list != null)
		{
			if (list.Count > 0)
			{
				_1.m_fabaoItems.AddRange(list);
			}
			ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024ItD();
			if (configDataFengShenEntryInfo != null && configDataFengShenEntryInfo.FaBaoRuleId > 0)
			{
				_1.m_fabaoRuleId = configDataFengShenEntryInfo.FaBaoRuleId;
			}
		}
	}

	void ICustomizedFaBaoProviderForBattle._0024bKd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dTD
		this._0024dTD(_1, _1);
	}

	private bool _0024DTD(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == BattleType.BattleType_FengShen)
		{
			List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024ItB();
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
			ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024ItD();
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

	bool ICustomizedFaBaoProviderForBattle._0024BKd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DTD
		return this._0024DTD(_1, _1, out _1);
	}

	private List<PlayerTeamBattleFormationInfo.FaBaoItem> _0024ItB()
	{
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = new List<PlayerTeamBattleFormationInfo.FaBaoItem>();
		IEnumerable<int> enumerable = m_dcBase._0024qye();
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

	private void _0024jtB(ILBOperationalActivityBase _1)
	{
		int p = _1._0024QIe().OperationalActivityParms.get_Item(0).P1;
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEntryInfo(p);
		if (configDataFengShenEntryInfo == null)
		{
			return;
		}
		foreach (int missionId in configDataFengShenEntryInfo.MissionIds)
		{
			if (!m_compMissionBase._0024TXD(missionId, out var _, out var _3, _1: false) && _3 != 4601)
			{
				_0024HQB("StartActivityTasks mission:{0} Accept failed, err:{1}", missionId, _3);
			}
		}
		_0024gQB("StartActivityTasks");
	}

	private void _0024JtB(ILBOperationalActivityBase _1)
	{
		int p = _1._0024QIe().OperationalActivityParms.get_Item(0).P1;
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEntryInfo(p);
		if (configDataFengShenEntryInfo != null)
		{
			_0024eTD(configDataFengShenEntryInfo);
			m_compMissionBase._0024Whe(MissionType.MissionType_Fengshen);
		}
	}

	protected virtual void _0024eTD(ConfigDataFengShenEntryInfo _1)
	{
	}

	public bool _0024ETD(int _1, int _1, int _1, out int _1)
	{
		ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(_1);
		if (configDataFengShenMapEventInfo == null)
		{
			_1 = 14878;
			return false;
		}
		FengShenMapEventInfo fengShenMapEventInfo = _0024ktB(_1, _1);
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

	public void _0024fTD(int _1, int _1, int _1)
	{
		FengShenMapEventInfo fengShenMapEventInfo = _0024ktB(_1, _1);
		fengShenMapEventInfo.IsFinished = true;
		m_dcBase._0024yye(fengShenMapEventInfo);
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
			_0024KtB(effectId, num2, configDataFengShenEffectGroupInfo.ID);
		}
		if (configDataFengShenEffectGroupInfo.IsTrainingEffectGroup)
		{
			_0024ATB(num, num2);
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.FengShenMapEventComplete, _1));
		string text = JsonConvert.SerializeObject(new Dictionary<string, int>
		{
			{ "profitid", _1 },
			{ "selectindex", _1 }
		});
		m_operateLog.OutputFengShenOperateLog(m_dcBase._0024Hye(), FengShenLogAction.Event, text);
	}

	protected FengShenMapEventInfo _0024ktB(int _1, int _1)
	{
		return m_dcBase._0024Hye()?.MapEvents.Find((FengShenMapEventInfo fengShenMapEventInfo) => fengShenMapEventInfo.Id == _1 && fengShenMapEventInfo.Location == _1);
	}

	protected void _0024KtB(int _1, int _1, int _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (configDataFengShenEffectInfo != null)
		{
			switch (configDataFengShenEffectInfo.FuncType)
			{
			case FengShenEffectType.FengShenEffectType_BattleScheduleEffect:
				_0024ltB(configDataFengShenEffectInfo, _1);
				break;
			case FengShenEffectType.FengShenEffectType_AddTrainingProperty:
				_0024htB((FengShenTrainingPropertyType)configDataFengShenEffectInfo.P1, configDataFengShenEffectInfo.P2);
				break;
			case FengShenEffectType.FengShenEffectType_AddGoldImmediately:
				m_dcBase._0024tye(configDataFengShenEffectInfo.P1);
				break;
			case FengShenEffectType.FengShenEffectType_AddSoldier:
				_0024LtB(configDataFengShenEffectInfo.P1);
				break;
			case FengShenEffectType.FengShenEffectType_AddTrainingInstruction:
				_0024mtB(configDataFengShenEffectInfo);
				break;
			case FengShenEffectType.FengShenEffectType_AddGold:
				_0024MtB(configDataFengShenEffectInfo.P1, configDataFengShenEffectInfo.P2);
				break;
			case FengShenEffectType.FengShenEffectType_ReplaceSoldier:
				_0024ntB(configDataFengShenEffectInfo.P1, configDataFengShenEffectInfo.P2);
				break;
			}
		}
	}

	private void _0024ltB(ConfigDataFengShenEffectInfo _1, int _1)
	{
		m_dcBase._0024aYe(_1.ID, _1);
	}

	private void _0024LtB(int _1)
	{
		if (m_dcBase._0024Mye(_1))
		{
			return;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
		if (fengShenRoundInfo != null)
		{
			int round = fengShenRoundInfo.Round;
			ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(round);
			if (configDataFengShenRoundInfo != null)
			{
				FengShenActorInfo fengShenActorInfo = _0024dtB(round, _1, fengShenRoundInfo.TeamLevel, configDataFengShenRoundInfo.IsSixSkillPoint);
				m_dcBase._0024oye(fengShenActorInfo);
			}
		}
	}

	private void _0024mtB(ConfigDataFengShenEffectInfo _1)
	{
		int p = _1.P1;
		if (ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p) != null)
		{
			FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
			if (fengShenTrainingInfo != null)
			{
				FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo = new FengShenTrainingInstructionInfo();
				fengShenTrainingInstructionInfo.Id = p;
				fengShenTrainingInstructionInfo.LifeTime = _1.P2;
				fengShenTrainingInfo.InstructionInfos.Add(fengShenTrainingInstructionInfo);
				m_dcBase._0024vye(fengShenTrainingInfo);
			}
		}
	}

	private void _0024MtB(int _1, int _1)
	{
		if (_1 != 0 && _1 >= 0)
		{
			FengShenDailyExtraAddGoldEffectInfo fengShenDailyExtraAddGoldEffectInfo = new FengShenDailyExtraAddGoldEffectInfo
			{
				Value = _1,
				LeftTime = _1
			};
			m_dcBase._0024Tye(fengShenDailyExtraAddGoldEffectInfo);
		}
	}

	private void _0024ntB(int _1, int _1)
	{
		if (!m_dcBase._0024Mye(_1) || m_dcBase._0024Mye(_1))
		{
			return;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
		if (fengShenRoundInfo == null || _1 == fengShenRoundInfo.ChiefId || _1 == fengShenRoundInfo.AssistId)
		{
			return;
		}
		int round = fengShenRoundInfo.Round;
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(round);
		if (configDataFengShenRoundInfo != null)
		{
			FengShenActorInfo fengShenActorInfo = _0024dtB(round, _1, fengShenRoundInfo.TeamLevel, configDataFengShenRoundInfo.IsSixSkillPoint);
			if (fengShenActorInfo != null)
			{
				m_dcBase._0024Oye(_1);
				m_staticActors.Remove(_1);
				m_dcBase._0024oye(fengShenActorInfo);
			}
		}
	}

	public bool _0024FTD(int _1, out int _1)
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Hye();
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

	public void _0024gTD(int _1)
	{
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1);
		m_dcBase._0024Vye(_1, configDataFengShenTrainingInstructionInfo.NextLevel);
		m_dcBase._0024tye(-configDataFengShenTrainingInstructionInfo.UpgradeCostGold);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.FengShenTrainingInstructionUpgrade, _1, configDataFengShenTrainingInstructionInfo.NextLevel));
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (FengShenTrainingPropertyInfo propertyValue in configDataFengShenTrainingInstructionInfo.PropertyValueList)
		{
			dictionary.Add(((int)propertyValue.Key).ToString(), propertyValue.Value);
		}
		string text = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFengShenOperateLog(m_dcBase._0024Hye(), FengShenLogAction.TrainingInstructionUpgrade, text);
	}

	public bool _0024GTD(List<int> _1, int _1, out int _1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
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
		int trainingInstructionCount = _0024ItD().TrainingInstructionCount;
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

	protected void _0024NtB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		if (_1.IsTrainingEvent)
		{
			_0024OtB(_1, _1.Id);
		}
		else
		{
			_0024ptB(_1, _1);
		}
		if (_0024ZtB(_1, _1))
		{
			_0024wtB(_1);
		}
	}

	protected FengShenTrainingEffectMultipleResultInfo _0024otB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		FengShenTrainingEffectMultipleResultInfo fengShenTrainingEffectMultipleResultInfo = null;
		if (_1.IsTrainingEvent)
		{
			_0024OtB(_1, _1.Id);
		}
		else
		{
			fengShenTrainingEffectMultipleResultInfo = _0024ptB(_1, _1);
		}
		if (_0024ZtB(_1, _1) && _0024dTB(_1))
		{
			Dictionary<FengShenTrainingPropertyType, int> dictionary = new Dictionary<FengShenTrainingPropertyType, int>();
			foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in _1.Properties)
			{
				dictionary.set_Item(property.Key, property.Value);
			}
			_0024wtB(_1);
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

	private void _0024OtB(FengShenTrainingInfo _1, int _1)
	{
		foreach (FengShenTrainingPropertyInfo propertyValue in ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1).PropertyValueList)
		{
			int value = propertyValue.Value;
			_1.Properties.get_Item(propertyValue.Key) += value;
		}
		_0024cTB(_1);
	}

	private FengShenTrainingEffectMultipleResultInfo _0024ptB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(_1.Id);
		_0024qtB(_1, _1, out var _2);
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
				float num3 = _0024PtB(_1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale));
				num2 = (float)value * num * num3;
				_1.Properties.get_Item(key) += (int)Math.Round(num2);
			}
		}
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> item in _2.FixedPropertyValue)
		{
			_1.Properties.get_Item(item.Key) += item.Value;
		}
		_0024cTB(_1);
		if (configDataFengShenTrainingInstructionInfo.TrainingCostMorale > 0)
		{
			float num4 = Math.Max((_2.CostMoraleMultiple + 10000f) / 10000f, 0f);
			int num5 = (int)Math.Round((float)configDataFengShenTrainingInstructionInfo.TrainingCostMorale * num4);
			int num6 = _1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale);
			_1.Properties.set_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, Math.Max(0, num6 - num5));
		}
		return _2;
	}

	private float _0024PtB(int _1)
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

	protected virtual void _0024hTD()
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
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
		_0024CTB(fengShenTrainingInfo);
		m_dcBase._0024vye(fengShenTrainingInfo);
	}

	protected void _0024qtB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, out FengShenTrainingEffectMultipleResultInfo _1)
	{
		_1 = new FengShenTrainingEffectMultipleResultInfo();
		foreach (int item in _0024bTB(_1))
		{
			_0024QtB(_1, _1, item, ref _1);
		}
	}

	protected void _0024QtB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		switch (ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1).FuncType)
		{
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFix:
			_0024rtB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyValueFix:
			_0024RtB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixAfterMorale:
			_0024stB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixOnIdentical:
			_0024StB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixOnDifferent:
			_0024ttB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByIndex:
			_0024TtB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyValueFixByIndex:
			_0024utB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByCount:
			_0024UtB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyValueFixByCountOnEnd:
			_0024vtB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByMorale:
			_0024VtB(_1, _1, _1, ref _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionMoraleToPropertyOnScheduleEnd:
		case FengShenEffectType.FengShenEffectType_TrainingInstructionCostMoraleToPropertyOnScheduleEnd:
			break;
		}
	}

	protected void _0024rtB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024YtB(_1, configDataFengShenEffectInfo.P5))
		{
			_1._0024FHb(configDataFengShenEffectInfo.P2);
			_1._0024gHb(configDataFengShenEffectInfo.P3);
		}
	}

	protected void _0024RtB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024YtB(_1, configDataFengShenEffectInfo.P5))
		{
			_1._0024gHb(configDataFengShenEffectInfo.P3);
			_1._0024hHb(configDataFengShenEffectInfo.PropertyValueList);
		}
	}

	protected void _0024stB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024YtB(_1, configDataFengShenEffectInfo.P5))
		{
			FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo = _0024ztB(_1, _1);
			if (fengShenTrainingExecInstructionInfo != null && fengShenTrainingExecInstructionInfo._0024EHb().Type == FengShenTrainingInstructionType.FengShenTrainingInstructionType_Morale)
			{
				_1._0024FHb(configDataFengShenEffectInfo.P2);
				_1._0024gHb(configDataFengShenEffectInfo.P3);
			}
		}
	}

	protected void _0024StB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		if (!_0024dTB(_1))
		{
			return;
		}
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (!_0024YtB(_1, configDataFengShenEffectInfo.P5))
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
		_1._0024FHb(configDataFengShenEffectInfo.P2);
		_1._0024gHb(configDataFengShenEffectInfo.P3);
	}

	protected void _0024ttB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		if (!_0024dTB(_1))
		{
			return;
		}
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (!_0024YtB(_1, configDataFengShenEffectInfo.P5))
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
		_1._0024FHb(configDataFengShenEffectInfo.P2);
		_1._0024gHb(configDataFengShenEffectInfo.P3);
	}

	protected void _0024TtB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024YtB(_1, configDataFengShenEffectInfo.P5) && configDataFengShenEffectInfo.P4.Contains(_1.Index + 1))
		{
			_1._0024FHb(configDataFengShenEffectInfo.P2);
			_1._0024gHb(configDataFengShenEffectInfo.P3);
		}
	}

	protected void _0024utB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024YtB(_1, configDataFengShenEffectInfo.P5) && configDataFengShenEffectInfo.P4.Contains(_1.Index + 1))
		{
			_1._0024hHb(configDataFengShenEffectInfo.PropertyValueList);
		}
	}

	protected void _0024UtB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (!_0024YtB(_1, configDataFengShenEffectInfo.P5))
		{
			return;
		}
		int num = 0;
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in _1.ExecInstructionInfos)
		{
			if (!execInstructionInfo.IsTrainingEvent && _0024YtB(execInstructionInfo, configDataFengShenEffectInfo.P4))
			{
				num++;
			}
		}
		if (num >= configDataFengShenEffectInfo.P1)
		{
			_1._0024FHb(configDataFengShenEffectInfo.P2);
		}
	}

	protected void _0024vtB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		int num = 0;
		FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo = null;
		for (int i = 0; i < _1.ExecInstructionInfos.Count; i++)
		{
			FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo2 = _1.ExecInstructionInfos.get_Item(i);
			if (!fengShenTrainingExecInstructionInfo2.IsTrainingEvent)
			{
				if (_0024YtB(fengShenTrainingExecInstructionInfo2, configDataFengShenEffectInfo.P4))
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
			_1._0024hHb(configDataFengShenEffectInfo.PropertyValueList);
		}
	}

	protected void _0024VtB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1, int _1, ref FengShenTrainingEffectMultipleResultInfo _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (_0024YtB(_1, configDataFengShenEffectInfo.P5))
		{
			int p = configDataFengShenEffectInfo.P1;
			if (_1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale) >= p)
			{
				_1._0024FHb(configDataFengShenEffectInfo.P2);
				_1._0024gHb(configDataFengShenEffectInfo.P3);
			}
		}
	}

	protected void _0024wtB(FengShenTrainingInfo _1)
	{
		foreach (int item in _0024bTB(_1))
		{
			_0024WtB(_1, item);
		}
	}

	protected void _0024WtB(FengShenTrainingInfo _1, int _1)
	{
		switch (ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1).FuncType)
		{
		case FengShenEffectType.FengShenEffectType_TrainingInstructionMoraleFixAndConvertToPropertyWhenFull:
			_0024xtB(_1, _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionMoraleToPropertyOnScheduleEnd:
			_0024XtB(_1, _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionCostMoraleToPropertyOnScheduleEnd:
			_0024ytB(_1, _1);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByMorale:
			break;
		}
	}

	protected void _0024xtB(FengShenTrainingInfo _1, int _1)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(_1);
		if (configDataFengShenEffectInfo.P4.Count == 0)
		{
			return;
		}
		int num = configDataFengShenEffectInfo.P4.First() - 1;
		FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo = _0024aTB(_1, num);
		if (fengShenTrainingExecInstructionInfo == null || !_0024YtB(fengShenTrainingExecInstructionInfo, configDataFengShenEffectInfo.P5))
		{
			return;
		}
		int num2 = _1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale);
		int num3 = _0024BTB();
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
		_0024cTB(_1);
	}

	protected void _0024XtB(FengShenTrainingInfo _1, int _1)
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

	protected void _0024ytB(FengShenTrainingInfo _1, int _1)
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

	protected bool _0024YtB(FengShenTrainingExecInstructionInfo _1, List<int> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		return _1._0024EHb().Tags.Any((FengShenTrainingInstructionTag item) => _1.Contains((int)item));
	}

	protected FengShenTrainingExecInstructionInfo _0024ztB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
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

	protected bool _0024ZtB(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		return _1.ExecInstructionInfos.LastOrDefault() == _1;
	}

	protected FengShenTrainingExecInstructionInfo _0024aTB(FengShenTrainingInfo _1, int _1)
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

	protected void _0024ATB(int _1, int _1)
	{
		FengShenEffectGroupInfo item = new FengShenEffectGroupInfo
		{
			GroupId = _1,
			LifeTime = _1
		};
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024Uye();
		fengShenTrainingInfo.EventEffectGroups.Add(item);
		m_dcBase._0024vye(fengShenTrainingInfo);
	}

	protected List<int> _0024bTB(FengShenTrainingInfo _1)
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

	protected int _0024BTB()
	{
		return _0024ItD()?.TrainingMoraleMax ?? 0;
	}

	protected void _0024cTB(FengShenTrainingInfo _1)
	{
		int val = _0024BTB();
		int value = Math.Max(Math.Min(_1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale), val), 0);
		_1.Properties.set_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, value);
	}

	protected void _0024CTB(FengShenTrainingInfo _1)
	{
		_1.PropertiesDailyBase.Clear();
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in _1.Properties)
		{
			_1.PropertiesDailyBase.set_Item(property.Key, property.Value);
		}
	}

	protected bool _0024dTB(FengShenTrainingInfo _1)
	{
		int num = _0024ItD().TrainingInstructionCount;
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
