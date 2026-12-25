using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompFengShenBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompFengShenBase, IGamePlayerComp, IGamePlayerFengShenBase, ICustomizedProviderForBattle, ICustomizedFaBaoProviderForBattle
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

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compActivityBase != null)
		{
			m_compActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
			{
				if (p1._0024fke() == OperationalActivityType.OperationalActivityType_FengShen)
				{
					_0024sTB(p1);
					m_dcBase._0024vze();
				}
			};
			m_compActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
			{
				if (p1._0024fke() == OperationalActivityType.OperationalActivityType_FengShen)
				{
					_0024RTB(p1);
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
		m_dcBase = _0024NrB()._0024PRd();
		m_compActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_FengShen)
			{
				_0024sTB(p1);
				m_dcBase._0024vze();
			}
		};
		m_compActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_FengShen)
			{
				_0024RTB(p1);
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
		m_compBattleBase._0024Kld(this);
		m_compBattleBase._0024Mld(this);
		return true;
	}

	public ConfigDataFengShenEntryInfo _0024KuD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compActivityBase._0024WZD(OperationalActivityType.OperationalActivityType_FengShen, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return null;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024Fke();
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

	public bool _0024luD(int p1, int p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FengShen, out p3))
		{
			return false;
		}
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024KuD();
		if (configDataFengShenEntryInfo == null)
		{
			p3 = 14857;
			return false;
		}
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(p1);
		if (configDataFengShenRoundInfo == null)
		{
			p3 = 14858;
			return false;
		}
		if (!configDataFengShenEntryInfo.OptionalChiefs.Contains(p2))
		{
			p3 = 14861;
			return false;
		}
		if (ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(p1, p2) == null)
		{
			p3 = -111;
			return false;
		}
		if (m_dcBase._0024Wze() != null)
		{
			p3 = 14859;
			return false;
		}
		int num = m_dcBase._0024mZe(p2);
		if (num == 0)
		{
			if (configDataFengShenEntryInfo.StartRoundId != p1)
			{
				p3 = 14860;
				return false;
			}
		}
		else
		{
			ConfigDataFengShenRoundInfo configDataFengShenRoundInfo2 = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(num);
			if (configDataFengShenRoundInfo2 == null)
			{
				p3 = -111;
				return false;
			}
			if ((configDataFengShenRoundInfo2.NextRoundId != 0 || num != p1) && configDataFengShenRoundInfo2.NextRoundId != p1)
			{
				p3 = 14860;
				return false;
			}
		}
		if (!m_compConditionBase._0024cQD(configDataFengShenRoundInfo.UnlockConditions, out p3))
		{
			return false;
		}
		return true;
	}

	public bool _0024LuD(out int p1)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FengShen, out p1))
		{
			return false;
		}
		if (m_dcBase._0024Wze() == null)
		{
			p1 = 14850;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024muD(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FengShen, out p2))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		if (fengShenRoundInfo == null)
		{
			p2 = 14850;
			return false;
		}
		if (fengShenRoundInfo.AssistId != 0)
		{
			p2 = 14862;
			return false;
		}
		if (fengShenRoundInfo.Schedule == -1)
		{
			p2 = 14880;
			return false;
		}
		ConfigDataFengShenScheduleInfo configDataFengShenScheduleInfo = ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(fengShenRoundInfo.Schedule);
		if (configDataFengShenScheduleInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (!configDataFengShenScheduleInfo.IsLoopStart)
		{
			p2 = 14873;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(fengShenRoundInfo.Round) == null)
		{
			p2 = -111;
			return false;
		}
		ConfigDataFengShenRoundChiefRelationInfo relationInfo = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(fengShenRoundInfo.Round, fengShenRoundInfo.ChiefId);
		if (relationInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (fengShenRoundInfo.Loop < 0 || fengShenRoundInfo.Loop >= relationInfo.LoopAssistList.Count)
		{
			p2 = 14863;
			return false;
		}
		int p3 = relationInfo.LoopAssistList.get_Item(fengShenRoundInfo.Loop);
		ConfigDataFengShenAssistListInfo configDataFengShenAssistListInfo = ConfigDataLoader.Instance.GetConfigDataFengShenAssistListInfo(p3);
		if (configDataFengShenAssistListInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (!configDataFengShenAssistListInfo.SelectList.Contains(p1))
		{
			p2 = 14863;
			return false;
		}
		return true;
	}

	public bool _0024MuD(int p1, int p2, bool p3, out int p4)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FengShen, out p4))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		if (fengShenRoundInfo == null)
		{
			p4 = 14850;
			return false;
		}
		ConfigDataFengShenSkillInfo skillInfo = ConfigDataFengShenSkillInfo.GetSkillInfo(fengShenRoundInfo.Round, p1, fengShenRoundInfo.TeamLevel);
		if (skillInfo == null)
		{
			p4 = 1025;
			return false;
		}
		if (!(p3 ? skillInfo.Skills : skillInfo.PassiveSkills).Contains(p2))
		{
			p4 = 1025;
			return false;
		}
		IStaticActor staticActor = _0024mTB(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		return staticActor._0024niC(p3, p2, out p4);
	}

	public bool _0024nuD(int p1, int p2, bool p3, out int p4)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FengShen, out p4))
		{
			return false;
		}
		if (m_dcBase._0024Wze() == null)
		{
			p4 = 14850;
			return false;
		}
		IStaticActor staticActor = _0024mTB(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		return staticActor._0024qnd(p3, p2, out p4);
	}

	public bool _0024NuD(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FengShen, out p2))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		if (fengShenRoundInfo == null)
		{
			p2 = 14850;
			return false;
		}
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(p1);
		if (configDataFengShenPracticeNodeInfo == null)
		{
			p2 = 14864;
			return false;
		}
		if (configDataFengShenPracticeNodeInfo.ChiefId != fengShenRoundInfo.ChiefId)
		{
			p2 = 14865;
			return false;
		}
		if (configDataFengShenPracticeNodeInfo.RoundId != fengShenRoundInfo.Round)
		{
			p2 = 14883;
			return false;
		}
		if (m_dcBase._0024hZe(p1))
		{
			p2 = 14866;
			return false;
		}
		foreach (int preNode in configDataFengShenPracticeNodeInfo.PreNodes)
		{
			if (!m_dcBase._0024hZe(preNode))
			{
				p2 = 14867;
				return false;
			}
		}
		foreach (FengShenTrainingProperty item in configDataFengShenPracticeNodeInfo.NeedTrainingProperty)
		{
			if (_0024oTB(item.Type) < item.Value)
			{
				p2 = 14868;
				return false;
			}
		}
		return true;
	}

	public bool _0024ouD(out int p1)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FengShen, out p1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		if (fengShenRoundInfo == null)
		{
			p1 = 14850;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(fengShenRoundInfo.Round) == null)
		{
			p1 = -111;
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
			p1 = -111;
			return false;
		}
		if (configDataFengShenScheduleInfo.IsBattleSchedule && !fengShenRoundInfo.IsBattleWin)
		{
			p1 = 14869;
			return false;
		}
		foreach (FengShenMapEventInfo mapEvent in fengShenRoundInfo.MapEvents)
		{
			if (!mapEvent.IsFinished)
			{
				ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(mapEvent.Id);
				if (configDataFengShenMapEventInfo == null)
				{
					p1 = -111;
					return false;
				}
				if (configDataFengShenMapEventInfo.MustHandle)
				{
					p1 = 14882;
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024OuD(List<int> p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FengShen, out p2))
		{
			return false;
		}
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024KuD();
		if (configDataFengShenEntryInfo == null)
		{
			p2 = 14857;
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		if (fengShenRoundInfo == null)
		{
			p2 = 14850;
			return false;
		}
		if (p1 != null && p1.Count > 0)
		{
			if (p1.Count > configDataFengShenEntryInfo.MaxSelectFaBaoCount)
			{
				p2 = 14870;
				return false;
			}
			HashSet<int> hashSet = new HashSet<int>();
			foreach (int item in p1)
			{
				if (!fengShenRoundInfo.GainedFaBao.Contains(item))
				{
					p2 = 14871;
					return false;
				}
				if (!hashSet.Add(item))
				{
					p2 = 14872;
					return false;
				}
			}
		}
		return true;
	}

	public bool _0024puD(out int p1)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FengShen, out p1))
		{
			return false;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		if (fengShenRoundInfo == null)
		{
			p1 = 14850;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(fengShenRoundInfo.Round) == null)
		{
			p1 = -111;
			return false;
		}
		if (fengShenRoundInfo.Schedule == -1)
		{
			p1 = 14880;
			return false;
		}
		ConfigDataFengShenScheduleInfo configDataFengShenScheduleInfo = ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(fengShenRoundInfo.Schedule);
		if (configDataFengShenScheduleInfo == null)
		{
			p1 = -111;
			return false;
		}
		if (!configDataFengShenScheduleInfo.IsBattleSchedule)
		{
			p1 = 14881;
			return false;
		}
		ConfigDataFengShenRoundChiefRelationInfo relationInfo = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(fengShenRoundInfo.Round, fengShenRoundInfo.ChiefId);
		if (relationInfo == null)
		{
			p1 = -111;
			return false;
		}
		if (fengShenRoundInfo.Loop < 0 || fengShenRoundInfo.Loop >= relationInfo.LoopBattleScenes.Count)
		{
			p1 = -111;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p1 = 8946;
			return false;
		}
		return true;
	}

	public IEnumerable<FengShenTrainingPropertyType> _0024PuD(int p1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo == null)
		{
			yield break;
		}
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in fengShenTrainingInfo.Properties)
		{
			if (property.Key != FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale && property.Value >= p1)
			{
				yield return property.Key;
			}
		}
	}

	public IEnumerable<int> _0024quD(int p1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo == null)
		{
			yield break;
		}
		foreach (FengShenTrainingInstructionInfo instructionInfo in fengShenTrainingInfo.InstructionInfos)
		{
			if (ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(instructionInfo.Id).Level >= p1)
			{
				yield return instructionInfo.Id;
			}
		}
	}

	public IStaticActor _0024QuD(int p1)
	{
		return _0024mTB(p1);
	}

	public IEnumerable<IStaticActor> _0024ruD()
	{
		return _0024MTB();
	}

	public int _0024RuD()
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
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

	public void _0024suD()
	{
		m_dcBase._0024vze();
	}

	public bool _0024SuD(int p1, out int p2)
	{
		if (m_dcBase._0024Wze() == null)
		{
			p2 = 14850;
			return false;
		}
		_0024KTB(p1);
		p2 = 0;
		return true;
	}

	public bool _0024tuD(int p1, out int p2)
	{
		if (m_dcBase._0024Wze() == null)
		{
			p2 = 14850;
			return false;
		}
		m_dcBase._0024iZe(p1);
		p2 = 0;
		return true;
	}

	public bool _0024TuD(int p1, int p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FengShen, out p3))
		{
			return false;
		}
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024KuD();
		if (configDataFengShenEntryInfo == null)
		{
			p3 = 14857;
			return false;
		}
		if (!configDataFengShenEntryInfo.OptionalChiefs.Contains(p1))
		{
			p3 = 14861;
			return false;
		}
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(p2);
		if (configDataFengShenRoundInfo == null)
		{
			p3 = 14858;
			return false;
		}
		int num = configDataFengShenEntryInfo.StartRoundId;
		int num2 = 20;
		while (num2-- > 0 && num != p2)
		{
			configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(num);
			if (configDataFengShenRoundInfo == null)
			{
				break;
			}
			num = configDataFengShenRoundInfo.NextRoundId;
		}
		if (num != p2)
		{
			p3 = 14858;
			return false;
		}
		m_dcBase._0024MZe(p1, p2);
		return true;
	}

	public bool _0024uuD(FengShenTrainingPropertyType p1, int p2, out int p3)
	{
		if (m_dcBase._0024Wze() == null)
		{
			p3 = 14850;
			return false;
		}
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo != null)
		{
			_0024pTB(p1, p2);
			fengShenTrainingInfo.PropertiesDailyBase.set_Item(p1, p2);
			m_dcBase._0024kZe(fengShenTrainingInfo);
		}
		p3 = 0;
		return true;
	}

	public void _0024UuD(int p1)
	{
		m_dcBase._0024yze(p1);
	}

	public void _0024vuD(bool p1, int p2, int p3)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo == null)
		{
			return;
		}
		if (p1)
		{
			fengShenTrainingInfo.EventEffectGroups.Add(new FengShenEffectGroupInfo
			{
				GroupId = p2,
				LifeTime = p3
			});
		}
		else
		{
			fengShenTrainingInfo.EventEffectGroups.Remove((FengShenEffectGroupInfo fengShenEffectGroupInfo) => fengShenEffectGroupInfo.GroupId == p2);
		}
		m_dcBase._0024kZe(fengShenTrainingInfo);
	}

	public void _0024VuD(bool p1, int p2, int p3)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo == null)
		{
			return;
		}
		if (p1)
		{
			fengShenTrainingInfo.InstructionInfos.Add(new FengShenTrainingInstructionInfo
			{
				Id = p2,
				LifeTime = p3
			});
		}
		else
		{
			fengShenTrainingInfo.InstructionInfos.Remove((FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo) => fengShenTrainingInstructionInfo.Id == p2);
		}
		m_dcBase._0024kZe(fengShenTrainingInfo);
	}

	public void _0024wuD(bool p1, int p2)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo != null)
		{
			if (p1)
			{
				fengShenTrainingInfo.TrainingSkillIds.Add(p2);
			}
			else
			{
				fengShenTrainingInfo.TrainingSkillIds.Remove(p2);
			}
			m_dcBase._0024kZe(fengShenTrainingInfo);
		}
	}

	public void _0024WuD(int p1, int p2)
	{
		m_dcBase._0024NZe(p1, p2, p3: false);
	}

	private void _0024ETB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_FengShen)
		{
			_0024RTB(p1);
		}
	}

	private void _0024fTB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_FengShen)
		{
			_0024sTB(p1);
			m_dcBase._0024vze();
		}
	}

	protected void _0024FTB(int p1, int p2)
	{
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(p1);
		int initTeamLevel = configDataFengShenRoundInfo.InitTeamLevel;
		bool isSixSkillPoint = configDataFengShenRoundInfo.IsSixSkillPoint;
		m_dcBase._0024Vze(p1, p2, initTeamLevel);
		FengShenActorInfo p3 = _0024LTB(p1, p2, initTeamLevel, isSixSkillPoint);
		m_dcBase._0024dZe(p3);
		ConfigDataFengShenRoundChiefRelationInfo relationInfo = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(p1, p2);
		foreach (int soldier in relationInfo.Soldiers)
		{
			p3 = _0024LTB(p1, soldier, initTeamLevel, isSixSkillPoint);
			m_dcBase._0024dZe(p3);
		}
		_0024OTB(relationInfo.InitTrainingProperty);
		_0024qTB(configDataFengShenRoundInfo.InitTrainingInstructions);
		foreach (int missionId in _0024KuD().MissionIds)
		{
			m_compMissionBase._0024syD(missionId);
		}
	}

	protected void _0024gTB()
	{
		FengShenRoundInfo p = m_dcBase._0024Wze();
		m_staticActors.Clear();
		m_dcBase._0024wze();
		m_operateLog.OutputFengShenOperateLog(p, null, null, false);
	}

	protected void _0024GTB(int p1)
	{
		m_dcBase._0024Yze(p1);
		int p2 = m_dcBase._0024xze();
		int p3 = m_dcBase._0024Zze();
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(p2);
		FengShenActorInfo p4 = _0024LTB(p2, p1, p3, configDataFengShenRoundInfo.IsSixSkillPoint);
		m_dcBase._0024dZe(p4);
		ConfigDataFengShenAssistInfo configDataFengShenAssistInfo = ConfigDataLoader.Instance.GetConfigDataFengShenAssistInfo(p1);
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		fengShenTrainingInfo.TrainingSkillIds.Insert(0, configDataFengShenAssistInfo.TrainingSkill);
		m_dcBase._0024kZe(fengShenTrainingInfo);
	}

	protected void _0024hTB(int p1, int p2, bool p3)
	{
		_0024mTB(p1)._0024Pnd(p3, p2, out var _);
		m_dcBase._0024eZe(p1, p2, p3);
	}

	protected void _0024HTB(int p1, int p2, bool p3)
	{
		_0024mTB(p1)._0024rnd(p3, p2, out var _);
		m_dcBase._0024EZe(p1, p2, p3);
	}

	protected void _0024iTB(int p1)
	{
		ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(p1);
		m_dcBase._0024HZe(p1);
		if (configDataFengShenPracticeNodeInfo.UnlockFaBaoId > 0)
		{
			int p2 = _0024KuD()?.MaxSelectFaBaoCount ?? 0;
			m_dcBase._0024gZe(configDataFengShenPracticeNodeInfo.UnlockFaBaoId, p2);
		}
		_0024KTB(configDataFengShenPracticeNodeInfo.AddTeamExp);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.FengShenPractice, p1));
		string p3 = JsonConvert.SerializeObject(new Dictionary<string, int> { { "experience", configDataFengShenPracticeNodeInfo.AddTeamExp } });
		m_operateLog.OutputFengShenOperateLog(m_dcBase._0024Wze(), FengShenLogAction.Practice, p3);
	}

	protected void _0024ITB()
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		int schedule = fengShenRoundInfo.Schedule;
		int p;
		if (schedule == -1)
		{
			p = ConfigDataFengShenScheduleInfo.GetLoopStartId();
		}
		else
		{
			ConfigDataFengShenScheduleInfo configDataFengShenScheduleInfo = ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(schedule);
			p = configDataFengShenScheduleInfo.NextScheduleId;
			if (configDataFengShenScheduleInfo.IsLoopEnd)
			{
				int assistId = fengShenRoundInfo.AssistId;
				m_dcBase._0024zze();
				m_dcBase._0024DZe(assistId);
				m_staticActors.Remove(assistId);
				int p2 = fengShenRoundInfo.Loop + 1;
				m_dcBase._0024Xze(p2);
			}
		}
		_0024xuD(p);
	}

	protected void _0024jTB(List<int> p1)
	{
		m_dcBase._0024FZe(p1);
	}

	protected void _0024JTB()
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		int num = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(fengShenRoundInfo.Round, fengShenRoundInfo.ChiefId).LoopBattleScenes.get_Item(fengShenRoundInfo.Loop);
		m_compBattleBase._0024LKd(BattleType.BattleType_FengShen, fengShenRoundInfo.Round, fengShenRoundInfo.ChiefId, fengShenRoundInfo.Loop, num);
	}

	protected void _0024kTB(int p1, bool p2, List<int> p3)
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		bool? p4 = null;
		if (p2)
		{
			m_dcBase._0024bZe(p1: true);
			m_dcBase._0024PZe();
			if (ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(fengShenRoundInfo.Schedule).IsLoopEnd)
			{
				int num = fengShenRoundInfo.Loop + 1;
				ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(fengShenRoundInfo.Round);
				if (num >= configDataFengShenRoundInfo.MaxLoopCount)
				{
					m_dcBase._0024MZe(fengShenRoundInfo.ChiefId, fengShenRoundInfo.Round);
					m_dcBase._0024wze();
					m_staticActors.Clear();
					p4 = true;
				}
			}
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.FengShenBattleFinish, p1, p2 ? 1 : 0));
		m_compBattleBase._0024rKd();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("result", (!p2) ? 1 : 0);
		if (p3 != null)
		{
			dictionary.Add("heroid", p3);
		}
		string p5 = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFengShenOperateLog(fengShenRoundInfo, FengShenLogAction.Battle, p5, p4);
	}

	private void _0024KTB(int p1)
	{
		if (p1 > 0)
		{
			int num = m_dcBase._0024Zze();
			int num2 = _0024lTB(p1);
			if (num < num2)
			{
				_0024NTB(num2);
			}
		}
	}

	private int _0024lTB(int p1)
	{
		m_dcBase._0024aZe(out var p2, out var p3);
		int maxLevel = ConfigDataFengShenLevelInfo.GetMaxLevel();
		if (p2 >= maxLevel)
		{
			return maxLevel;
		}
		p3 += p1;
		ConfigDataFengShenLevelInfo configDataFengShenLevelInfo = ConfigDataLoader.Instance.GetConfigDataFengShenLevelInfo(p2);
		while (p2 < maxLevel && configDataFengShenLevelInfo != null && p3 >= configDataFengShenLevelInfo.Exp)
		{
			p3 -= configDataFengShenLevelInfo.Exp;
			p2++;
			configDataFengShenLevelInfo = ConfigDataLoader.Instance.GetConfigDataFengShenLevelInfo(p2);
		}
		if (p2 >= maxLevel)
		{
			p3 = 0;
		}
		m_dcBase._0024AZe(p2, p3);
		return p2;
	}

	private FengShenActorInfo _0024LTB(int p1, int p2, int p3, bool p4)
	{
		FengShenActorInfo fengShenActorInfo = new FengShenActorInfo
		{
			CharId = p2
		};
		ConfigDataFengShenSkillInfo skillInfo = ConfigDataFengShenSkillInfo.GetSkillInfo(p1, p2, p3);
		if (skillInfo == null)
		{
			return fengShenActorInfo;
		}
		IStaticActor staticActor = StaticActor.Builder._0024XOB(p2, p3, p4, StaticActorSourceFromType.FengShen);
		if (staticActor == null)
		{
			return fengShenActorInfo;
		}
		staticActor._0024Rnd();
		int p5;
		foreach (int skill in skillInfo.Skills)
		{
			if (staticActor._0024niC(p1: true, skill, out p5))
			{
				staticActor._0024Pnd(p1: true, skill, out p5);
				fengShenActorInfo.Skills.Add(skill);
			}
		}
		foreach (int passiveSkill in skillInfo.PassiveSkills)
		{
			if (staticActor._0024niC(p1: false, passiveSkill, out p5))
			{
				staticActor._0024Pnd(p1: false, passiveSkill, out p5);
				fengShenActorInfo.PassiveSkills.Add(passiveSkill);
			}
		}
		return fengShenActorInfo;
	}

	protected IStaticActor _0024mTB(int p1)
	{
		if (m_staticActors.TryGetValue(p1, out var value))
		{
			return value;
		}
		value = _0024nTB(p1);
		if (value != null)
		{
			m_staticActors.Add(p1, value);
		}
		return value;
	}

	protected IEnumerable<IStaticActor> _0024MTB()
	{
		foreach (int item in m_dcBase._0024CZe())
		{
			yield return _0024mTB(item);
		}
	}

	private IStaticActor _0024nTB(int p1)
	{
		FengShenActorInfo fengShenActorInfo = m_dcBase._0024cZe(p1);
		if (fengShenActorInfo == null)
		{
			return null;
		}
		int p2 = m_dcBase._0024xze();
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(p2);
		if (configDataFengShenRoundInfo == null)
		{
			return null;
		}
		IStaticActor staticActor = StaticActor.Builder._0024XOB(p1, m_dcBase._0024Zze(), configDataFengShenRoundInfo.IsSixSkillPoint, StaticActorSourceFromType.FengShen);
		if (staticActor == null)
		{
			return null;
		}
		staticActor._0024Rnd();
		staticActor._0024hiC(fengShenActorInfo.Skills);
		staticActor._0024KiC(fengShenActorInfo.PassiveSkills);
		return staticActor;
	}

	private void _0024NTB(int p1)
	{
		int p2 = m_dcBase._0024xze();
		foreach (int item in m_dcBase._0024CZe())
		{
			IStaticActor staticActor = _0024mTB(item);
			if (staticActor == null)
			{
				continue;
			}
			staticActor._0024gmd(p1);
			ConfigDataFengShenSkillInfo skillInfo = ConfigDataFengShenSkillInfo.GetSkillInfo(p2, item, p1);
			if (skillInfo == null)
			{
				continue;
			}
			int p3;
			foreach (int skill in skillInfo.Skills)
			{
				if (staticActor._0024niC(p1: true, skill, out p3))
				{
					staticActor._0024Pnd(p1: true, skill, out p3);
					m_dcBase._0024eZe(item, skill, p3: true);
				}
			}
			foreach (int passiveSkill in skillInfo.PassiveSkills)
			{
				if (staticActor._0024niC(p1: false, passiveSkill, out p3))
				{
					staticActor._0024Pnd(p1: false, passiveSkill, out p3);
					m_dcBase._0024eZe(item, passiveSkill, p3: false);
				}
			}
		}
	}

	protected virtual void _0024xuD(int p1)
	{
		ConfigDataFengShenScheduleInfo configDataFengShenScheduleInfo = ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(p1);
		if (configDataFengShenScheduleInfo == null)
		{
			return;
		}
		m_dcBase._0024yze(p1);
		m_dcBase._0024bZe(p1: false);
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(m_dcBase._0024xze());
		if (configDataFengShenRoundInfo != null)
		{
			if (configDataFengShenScheduleInfo.IsLoopStart)
			{
				_0024pTB(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, configDataFengShenRoundInfo.LoopInitMorale);
			}
			if (!configDataFengShenScheduleInfo.IsBattleSchedule)
			{
				m_dcBase._0024iZe(_0024RuD());
				m_dcBase._0024jZe();
			}
		}
	}

	private int _0024oTB(FengShenTrainingPropertyType p1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo == null)
		{
			return 0;
		}
		fengShenTrainingInfo.Properties.TryGetValue(p1, out var value);
		return value;
	}

	private void _0024OTB(List<FengShenTrainingProperty> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo == null)
		{
			fengShenTrainingInfo = new FengShenTrainingInfo();
		}
		foreach (FengShenTrainingProperty item in p1)
		{
			fengShenTrainingInfo.Properties.set_Item(item.Type, item.Value);
		}
		m_dcBase._0024kZe(fengShenTrainingInfo);
	}

	protected void _0024pTB(FengShenTrainingPropertyType p1, int p2)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo == null)
		{
			fengShenTrainingInfo = new FengShenTrainingInfo();
		}
		fengShenTrainingInfo.Properties.set_Item(p1, p2);
		m_dcBase._0024kZe(fengShenTrainingInfo);
	}

	protected void _0024PTB(FengShenTrainingPropertyType p1, int p2)
	{
		if (p2 == 0)
		{
			return;
		}
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo == null)
		{
			if (p2 < 0)
			{
				return;
			}
			fengShenTrainingInfo = new FengShenTrainingInfo();
		}
		fengShenTrainingInfo.Properties.TryGetValue(p1, out var value);
		p2 += value;
		if (p2 < 0)
		{
			p2 = 0;
		}
		fengShenTrainingInfo.Properties.set_Item(p1, p2);
		_0024KuB(fengShenTrainingInfo);
		m_dcBase._0024kZe(fengShenTrainingInfo);
	}

	private void _0024qTB(List<int> p1)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo == null)
		{
			fengShenTrainingInfo = new FengShenTrainingInfo();
			m_dcBase._0024kZe(fengShenTrainingInfo);
		}
		foreach (int item in p1)
		{
			FengShenTrainingInstructionInfo p2 = new FengShenTrainingInstructionInfo
			{
				Id = item
			};
			m_dcBase._0024lZe(p2);
		}
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_FengShen;
	}

	private bool _0024XuD(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XuD
		return this._0024XuD(p1, out p2);
	}

	private IEnumerable<int> _0024yuD(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yuD
		return this._0024yuD(p1);
	}

	private BattleBase _0024YuD(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YuD
		return this._0024YuD(p1, p2);
	}

	private void _0024zuD(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zuD
		this._0024zuD(p1);
	}

	private void _0024ZuD(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZuD
		this._0024ZuD(p1, out p2);
	}

	private BattleCamp _0024aUD(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aUD
		return this._0024aUD(p1);
	}

	private bool _0024AUD(BattleType p1)
	{
		if (p1 == BattleType.BattleType_FengShen)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AUD
		return this._0024AUD(p1);
	}

	private bool _0024bUD(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		if (p1 == BattleType.BattleType_FengShen)
		{
			p3 = 0;
			FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
			if (fengShenRoundInfo == null)
			{
				p3 = 14850;
				return false;
			}
			bool flag = false;
			foreach (PlayerTeamBattleFormationInfo.Item item in p2)
			{
				if (item.m_charIntanceInfo == null)
				{
					p3 = 14875;
					return false;
				}
				IStaticActor staticActor = _0024mTB(item.m_charIntanceInfo.m_charId);
				if (staticActor == null)
				{
					p3 = 14875;
					return false;
				}
				if (!staticActor._0024OMD().Equals(item.m_charIntanceInfo))
				{
					p3 = 14875;
					return false;
				}
				if (item.m_charIntanceInfo.m_charId == fengShenRoundInfo.ChiefId)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				p3 = 14875;
				return false;
			}
			return true;
		}
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bUD
		return this._0024bUD(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024BUD(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BUD
		this._0024BUD(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024cUD(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cUD
		this._0024cUD(p1, ref p2, ref p3, p4);
	}

	private void _0024CUD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		if (p1 != BattleType.BattleType_FengShen)
		{
			return;
		}
		foreach (ConfigDataFengShenPracticeNodeInfo item2 in _0024QTB())
		{
			if (item2.SpecifyBuff > 0)
			{
				ParticularBufInfo item = new ParticularBufInfo
				{
					BufId = item2.SpecifyBuff,
					BufSrcType = BufSrcType.FengShen,
					CharId = item2.SpecifyCharId
				};
				p3.Add(item);
			}
		}
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CUD
		this._0024CUD(p1, p2, ref p3, ref p4);
	}

	private void _0024dUD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		if (p1 != BattleType.BattleType_FengShen)
		{
			return;
		}
		foreach (ConfigDataFengShenPracticeNodeInfo item in _0024QTB())
		{
			if (item.UnlockAffixType == AffixType.AffixType_Buff)
			{
				switch (item.EffectType)
				{
				case AffixEffectTarget.AffixEffectTarget_Side:
					p3.Add(item.Param);
					break;
				case AffixEffectTarget.AffixEffectTarget_Enemy:
					p4.Add(item.Param);
					break;
				case AffixEffectTarget.AffixEffectTarget_Both:
					p3.Add(item.Param);
					p4.Add(item.Param);
					break;
				}
			}
		}
		foreach (FengShenBattleScheduleInfo item2 in m_dcBase._0024qZe())
		{
			p3.Add(item2.AssistId);
		}
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dUD
		this._0024dUD(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024DUD(BattleType p1)
	{
		if (p1 != BattleType.BattleType_FengShen)
		{
			yield break;
		}
		foreach (ConfigDataFengShenPracticeNodeInfo item in _0024QTB())
		{
			if (item.UnlockAffixType == AffixType.AffixType_EventTrigger)
			{
				yield return item.Param;
			}
		}
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DUD
		return this._0024DUD(p1);
	}

	private List<ConfigDataFengShenPracticeNodeInfo> _0024QTB()
	{
		List<ConfigDataFengShenPracticeNodeInfo> list = new List<ConfigDataFengShenPracticeNodeInfo>();
		foreach (int item in m_dcBase._0024GZe())
		{
			ConfigDataFengShenPracticeNodeInfo configDataFengShenPracticeNodeInfo = ConfigDataLoader.Instance.GetConfigDataFengShenPracticeNodeInfo(item);
			if (configDataFengShenPracticeNodeInfo != null && (configDataFengShenPracticeNodeInfo.SpecifyBuff != 0 || configDataFengShenPracticeNodeInfo.UnlockAffixType != AffixType.AffixType_None))
			{
				list.Add(configDataFengShenPracticeNodeInfo);
			}
		}
		return list;
	}

	private IEnumerable<BattleType> _0024eUD()
	{
		yield return BattleType.BattleType_FengShen;
	}

	IEnumerable<BattleType> ICustomizedFaBaoProviderForBattle._0024cLd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eUD
		return this._0024eUD();
	}

	private bool _0024EUD(BattleType p1)
	{
		if (p1 == BattleType.BattleType_FengShen)
		{
			return true;
		}
		return false;
	}

	bool ICustomizedFaBaoProviderForBattle._0024CLd(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EUD
		return this._0024EUD(p1);
	}

	private void _0024fUD(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		if (p1 != BattleType.BattleType_FengShen)
		{
			return;
		}
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024rTB();
		if (list != null)
		{
			if (list.Count > 0)
			{
				p2.m_fabaoItems.AddRange(list);
			}
			ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024KuD();
			if (configDataFengShenEntryInfo != null && configDataFengShenEntryInfo.FaBaoRuleId > 0)
			{
				p2.m_fabaoRuleId = configDataFengShenEntryInfo.FaBaoRuleId;
			}
		}
	}

	void ICustomizedFaBaoProviderForBattle._0024dLd(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fUD
		this._0024fUD(p1, p2);
	}

	private bool _0024FUD(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		p3 = 0;
		if (p1 == BattleType.BattleType_FengShen)
		{
			List<PlayerTeamBattleFormationInfo.FaBaoItem> list = _0024rTB();
			if (list.Count != p2.m_fabaoItems.Count)
			{
				p3 = 14874;
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				PlayerTeamBattleFormationInfo.FaBaoItem faBaoItem = list.get_Item(i);
				if (!p2.m_fabaoItems.get_Item(i).m_faBaoInstanceInfo.Equals(faBaoItem.m_faBaoInstanceInfo))
				{
					p3 = 14874;
					return false;
				}
			}
			int num = 0;
			ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = _0024KuD();
			if (configDataFengShenEntryInfo != null)
			{
				num = configDataFengShenEntryInfo.FaBaoRuleId;
			}
			if (num != p2.m_fabaoRuleId)
			{
				p3 = 14874;
				return false;
			}
			if (p2.m_fabaoCarryId != 0)
			{
				p3 = 14874;
				return false;
			}
		}
		return true;
	}

	bool ICustomizedFaBaoProviderForBattle._0024DLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FUD
		return this._0024FUD(p1, p2, out p3);
	}

	private List<PlayerTeamBattleFormationInfo.FaBaoItem> _0024rTB()
	{
		List<PlayerTeamBattleFormationInfo.FaBaoItem> list = new List<PlayerTeamBattleFormationInfo.FaBaoItem>();
		IEnumerable<int> enumerable = m_dcBase._0024fZe();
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

	private void _0024RTB(ILBOperationalActivityBase p1)
	{
		int p2 = p1._0024Fke().OperationalActivityParms.get_Item(0).P1;
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEntryInfo(p2);
		if (configDataFengShenEntryInfo == null)
		{
			return;
		}
		foreach (int missionId in configDataFengShenEntryInfo.MissionIds)
		{
			if (!m_compMissionBase._0024VYD(missionId, out var _, out var p4, p4: false) && p4 != 4601)
			{
				_0024qrB("StartActivityTasks mission:{0} Accept failed, err:{1}", missionId, p4);
			}
		}
		_0024OrB("StartActivityTasks");
	}

	private void _0024sTB(ILBOperationalActivityBase p1)
	{
		int p2 = p1._0024Fke().OperationalActivityParms.get_Item(0).P1;
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEntryInfo(p2);
		if (configDataFengShenEntryInfo != null)
		{
			_0024gUD(configDataFengShenEntryInfo);
			m_compMissionBase._0024LIe(MissionType.MissionType_Fengshen);
		}
	}

	protected virtual void _0024gUD(ConfigDataFengShenEntryInfo p1)
	{
	}

	public bool _0024GUD(int p1, int p2, int p3, out int p4)
	{
		ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(p1);
		if (configDataFengShenMapEventInfo == null)
		{
			p4 = 14878;
			return false;
		}
		FengShenMapEventInfo fengShenMapEventInfo = _0024STB(p1, p2);
		if (fengShenMapEventInfo == null)
		{
			p4 = 14876;
			return false;
		}
		if (fengShenMapEventInfo.IsFinished)
		{
			p4 = 14877;
			return false;
		}
		if (p3 < 0 || p3 >= configDataFengShenMapEventInfo.DialogSelectedEffects.Count)
		{
			p4 = 14879;
			return false;
		}
		p4 = 0;
		return true;
	}

	public void _0024hUD(int p1, int p2, int p3)
	{
		FengShenMapEventInfo fengShenMapEventInfo = _0024STB(p1, p2);
		fengShenMapEventInfo.IsFinished = true;
		m_dcBase._0024nZe(fengShenMapEventInfo);
		ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(p1);
		int p4 = configDataFengShenMapEventInfo.DialogSelectedEffects.get_Item(p3);
		int p5 = 0;
		if (configDataFengShenMapEventInfo.DialogSelectedEffectLifeTimes.Count > p3)
		{
			p5 = configDataFengShenMapEventInfo.DialogSelectedEffectLifeTimes.get_Item(p3);
		}
		ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(p4);
		foreach (int effectId in configDataFengShenEffectGroupInfo.EffectIds)
		{
			_0024tTB(effectId, p5, configDataFengShenEffectGroupInfo.ID);
		}
		if (configDataFengShenEffectGroupInfo.IsTrainingEffectGroup)
		{
			_0024juB(p4, p5);
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.FengShenMapEventComplete, p1));
		string p6 = JsonConvert.SerializeObject(new Dictionary<string, int>
		{
			{ "profitid", p1 },
			{ "selectindex", p3 }
		});
		m_operateLog.OutputFengShenOperateLog(m_dcBase._0024Wze(), FengShenLogAction.Event, p6);
	}

	protected FengShenMapEventInfo _0024STB(int p1, int p2)
	{
		return m_dcBase._0024Wze()?.MapEvents.Find((FengShenMapEventInfo fengShenMapEventInfo) => fengShenMapEventInfo.Id == p1 && fengShenMapEventInfo.Location == p2);
	}

	protected void _0024tTB(int p1, int p2, int p3)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p1);
		if (configDataFengShenEffectInfo != null)
		{
			switch (configDataFengShenEffectInfo.FuncType)
			{
			case FengShenEffectType.FengShenEffectType_BattleScheduleEffect:
				_0024TTB(configDataFengShenEffectInfo, p3);
				break;
			case FengShenEffectType.FengShenEffectType_AddTrainingProperty:
				_0024PTB((FengShenTrainingPropertyType)configDataFengShenEffectInfo.P1, configDataFengShenEffectInfo.P2);
				break;
			case FengShenEffectType.FengShenEffectType_AddGoldImmediately:
				m_dcBase._0024iZe(configDataFengShenEffectInfo.P1);
				break;
			case FengShenEffectType.FengShenEffectType_AddSoldier:
				_0024uTB(configDataFengShenEffectInfo.P1);
				break;
			case FengShenEffectType.FengShenEffectType_AddTrainingInstruction:
				_0024UTB(configDataFengShenEffectInfo);
				break;
			case FengShenEffectType.FengShenEffectType_AddGold:
				_0024vTB(configDataFengShenEffectInfo.P1, configDataFengShenEffectInfo.P2);
				break;
			case FengShenEffectType.FengShenEffectType_ReplaceSoldier:
				_0024VTB(configDataFengShenEffectInfo.P1, configDataFengShenEffectInfo.P2);
				break;
			}
		}
	}

	private void _0024TTB(ConfigDataFengShenEffectInfo p1, int p2)
	{
		m_dcBase._0024pZe(p1.ID, p2);
	}

	private void _0024uTB(int p1)
	{
		if (m_dcBase._0024BZe(p1))
		{
			return;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		if (fengShenRoundInfo != null)
		{
			int round = fengShenRoundInfo.Round;
			ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(round);
			if (configDataFengShenRoundInfo != null)
			{
				FengShenActorInfo p2 = _0024LTB(round, p1, fengShenRoundInfo.TeamLevel, configDataFengShenRoundInfo.IsSixSkillPoint);
				m_dcBase._0024dZe(p2);
			}
		}
	}

	private void _0024UTB(ConfigDataFengShenEffectInfo p1)
	{
		int p2 = p1.P1;
		if (ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p2) != null)
		{
			FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
			if (fengShenTrainingInfo != null)
			{
				FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo = new FengShenTrainingInstructionInfo();
				fengShenTrainingInstructionInfo.Id = p2;
				fengShenTrainingInstructionInfo.LifeTime = p1.P2;
				fengShenTrainingInfo.InstructionInfos.Add(fengShenTrainingInstructionInfo);
				m_dcBase._0024kZe(fengShenTrainingInfo);
			}
		}
	}

	private void _0024vTB(int p1, int p2)
	{
		if (p1 != 0 && p2 >= 0)
		{
			FengShenDailyExtraAddGoldEffectInfo p3 = new FengShenDailyExtraAddGoldEffectInfo
			{
				Value = p1,
				LeftTime = p2
			};
			m_dcBase._0024IZe(p3);
		}
	}

	private void _0024VTB(int p1, int p2)
	{
		if (!m_dcBase._0024BZe(p1) || m_dcBase._0024BZe(p2))
		{
			return;
		}
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		if (fengShenRoundInfo == null || p1 == fengShenRoundInfo.ChiefId || p1 == fengShenRoundInfo.AssistId)
		{
			return;
		}
		int round = fengShenRoundInfo.Round;
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(round);
		if (configDataFengShenRoundInfo != null)
		{
			FengShenActorInfo fengShenActorInfo = _0024LTB(round, p2, fengShenRoundInfo.TeamLevel, configDataFengShenRoundInfo.IsSixSkillPoint);
			if (fengShenActorInfo != null)
			{
				m_dcBase._0024DZe(p1);
				m_staticActors.Remove(p1);
				m_dcBase._0024dZe(fengShenActorInfo);
			}
		}
	}

	public bool _0024HUD(int p1, out int p2)
	{
		FengShenRoundInfo fengShenRoundInfo = m_dcBase._0024Wze();
		if (fengShenRoundInfo == null)
		{
			p2 = 14850;
			return false;
		}
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p1);
		if (configDataFengShenTrainingInstructionInfo == null)
		{
			p2 = 14851;
			return false;
		}
		if (configDataFengShenTrainingInstructionInfo.Type != FengShenTrainingInstructionType.FengShenTrainingInstructionType_Normal)
		{
			p2 = 14851;
			return false;
		}
		if (!fengShenRoundInfo.TrainingInfo.InstructionInfos.Exists((FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo) => fengShenTrainingInstructionInfo.Id == p1))
		{
			p2 = 14851;
			return false;
		}
		if (configDataFengShenTrainingInstructionInfo.NextLevel == 0)
		{
			p2 = 14852;
			return false;
		}
		if (configDataFengShenTrainingInstructionInfo.UpgradeCostGold > fengShenRoundInfo.Gold)
		{
			p2 = 14853;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024iUD(int p1)
	{
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p1);
		m_dcBase._0024KZe(p1, configDataFengShenTrainingInstructionInfo.NextLevel);
		m_dcBase._0024iZe(-configDataFengShenTrainingInstructionInfo.UpgradeCostGold);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.FengShenTrainingInstructionUpgrade, p1, configDataFengShenTrainingInstructionInfo.NextLevel));
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (FengShenTrainingPropertyInfo propertyValue in configDataFengShenTrainingInstructionInfo.PropertyValueList)
		{
			dictionary.Add(((int)propertyValue.Key).ToString(), propertyValue.Value);
		}
		string p2 = JsonConvert.SerializeObject(dictionary);
		m_operateLog.OutputFengShenOperateLog(m_dcBase._0024Wze(), FengShenLogAction.TrainingInstructionUpgrade, p2);
	}

	public bool _0024IUD(List<int> p1, int p2, out int p3)
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		if (fengShenTrainingInfo == null)
		{
			p3 = 14850;
			return false;
		}
		if (fengShenTrainingInfo.ExecInstructionInfos.Count > 0)
		{
			p3 = 14854;
			return false;
		}
		int trainingInstructionCount = _0024KuD().TrainingInstructionCount;
		if (p1.Count != trainingInstructionCount)
		{
			p3 = 14855;
			return false;
		}
		foreach (int id in p1)
		{
			if (!fengShenTrainingInfo.InstructionInfos.Exists((FengShenTrainingInstructionInfo fengShenTrainingInstructionInfo) => fengShenTrainingInstructionInfo.Id == id))
			{
				p3 = 14851;
				return false;
			}
		}
		if (p2 > 0 && !fengShenTrainingInfo.TrainingSkillIds.Contains(p2))
		{
			p3 = 14856;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected void _0024wTB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2)
	{
		if (p2.IsTrainingEvent)
		{
			_0024xTB(p1, p2.Id);
		}
		else
		{
			_0024XTB(p1, p2);
		}
		if (_0024iuB(p1, p2))
		{
			_0024EuB(p1);
		}
	}

	protected FengShenTrainingEffectMultipleResultInfo _0024WTB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2)
	{
		FengShenTrainingEffectMultipleResultInfo fengShenTrainingEffectMultipleResultInfo = null;
		if (p2.IsTrainingEvent)
		{
			_0024xTB(p1, p2.Id);
		}
		else
		{
			fengShenTrainingEffectMultipleResultInfo = _0024XTB(p1, p2);
		}
		if (_0024iuB(p1, p2) && _0024LuB(p1))
		{
			Dictionary<FengShenTrainingPropertyType, int> dictionary = new Dictionary<FengShenTrainingPropertyType, int>();
			foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in p1.Properties)
			{
				dictionary.set_Item(property.Key, property.Value);
			}
			_0024EuB(p1);
			if (fengShenTrainingEffectMultipleResultInfo == null)
			{
				fengShenTrainingEffectMultipleResultInfo = new FengShenTrainingEffectMultipleResultInfo();
			}
			foreach (KeyValuePair<FengShenTrainingPropertyType, int> property2 in p1.Properties)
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

	private void _0024xTB(FengShenTrainingInfo p1, int p2)
	{
		foreach (FengShenTrainingPropertyInfo propertyValue in ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p2).PropertyValueList)
		{
			int value = propertyValue.Value;
			p1.Properties.get_Item(propertyValue.Key) += value;
		}
		_0024KuB(p1);
	}

	private FengShenTrainingEffectMultipleResultInfo _0024XTB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2)
	{
		ConfigDataFengShenTrainingInstructionInfo configDataFengShenTrainingInstructionInfo = ConfigDataLoader.Instance.GetConfigDataFengShenTrainingInstructionInfo(p2.Id);
		_0024YTB(p1, p2, out var p3);
		foreach (FengShenTrainingPropertyInfo propertyValue in configDataFengShenTrainingInstructionInfo.PropertyValueList)
		{
			FengShenTrainingPropertyType key = propertyValue.Key;
			int value = propertyValue.Value;
			float num = (p3.PropertyMultiple + 10000f) / 10000f;
			float num2 = 0f;
			if (key == FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale)
			{
				num2 = (float)value * num;
				p1.Properties.set_Item(key, Math.Max(p1.Properties.get_Item(key) + (int)Math.Round(num2), 0));
			}
			else
			{
				float num3 = _0024yTB(p1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale));
				num2 = (float)value * num * num3;
				p1.Properties.get_Item(key) += (int)Math.Round(num2);
			}
		}
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> item in p3.FixedPropertyValue)
		{
			p1.Properties.get_Item(item.Key) += item.Value;
		}
		_0024KuB(p1);
		if (configDataFengShenTrainingInstructionInfo.TrainingCostMorale > 0)
		{
			float num4 = Math.Max((p3.CostMoraleMultiple + 10000f) / 10000f, 0f);
			int num5 = (int)Math.Round((float)configDataFengShenTrainingInstructionInfo.TrainingCostMorale * num4);
			int num6 = p1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale);
			p1.Properties.set_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, Math.Max(0, num6 - num5));
		}
		return p3;
	}

	private float _0024yTB(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataFengShenTrainingMoraleMultipleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFengShenTrainingMoraleMultipleInfo())
		{
			if (item.Value.LeftEndPoint <= p1 && item.Value.RightEndPoint > p1)
			{
				return (float)item.Value.Multiple / 10000f;
			}
		}
		return 1f;
	}

	protected virtual void _0024jUD()
	{
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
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
		_0024luB(fengShenTrainingInfo);
		m_dcBase._0024kZe(fengShenTrainingInfo);
	}

	protected void _0024YTB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, out FengShenTrainingEffectMultipleResultInfo p3)
	{
		p3 = new FengShenTrainingEffectMultipleResultInfo();
		foreach (int item in _0024JuB(p1))
		{
			_0024zTB(p1, p2, item, ref p3);
		}
	}

	protected void _0024zTB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, int p3, ref FengShenTrainingEffectMultipleResultInfo p4)
	{
		switch (ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p3).FuncType)
		{
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFix:
			_0024ZTB(p1, p2, p3, ref p4);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyValueFix:
			_0024auB(p1, p2, p3, ref p4);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixAfterMorale:
			_0024AuB(p1, p2, p3, ref p4);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixOnIdentical:
			_0024buB(p1, p2, p3, ref p4);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixOnDifferent:
			_0024BuB(p1, p2, p3, ref p4);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByIndex:
			_0024cuB(p1, p2, p3, ref p4);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyValueFixByIndex:
			_0024CuB(p1, p2, p3, ref p4);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByCount:
			_0024duB(p1, p2, p3, ref p4);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyValueFixByCountOnEnd:
			_0024DuB(p1, p2, p3, ref p4);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByMorale:
			_0024euB(p1, p2, p3, ref p4);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionMoraleToPropertyOnScheduleEnd:
		case FengShenEffectType.FengShenEffectType_TrainingInstructionCostMoraleToPropertyOnScheduleEnd:
			break;
		}
	}

	protected void _0024ZTB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, int p3, ref FengShenTrainingEffectMultipleResultInfo p4)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p3);
		if (_0024huB(p2, configDataFengShenEffectInfo.P5))
		{
			p4._0024Lib(configDataFengShenEffectInfo.P2);
			p4._0024mib(configDataFengShenEffectInfo.P3);
		}
	}

	protected void _0024auB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, int p3, ref FengShenTrainingEffectMultipleResultInfo p4)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p3);
		if (_0024huB(p2, configDataFengShenEffectInfo.P5))
		{
			p4._0024mib(configDataFengShenEffectInfo.P3);
			p4._0024nib(configDataFengShenEffectInfo.PropertyValueList);
		}
	}

	protected void _0024AuB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, int p3, ref FengShenTrainingEffectMultipleResultInfo p4)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p3);
		if (_0024huB(p2, configDataFengShenEffectInfo.P5))
		{
			FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo = _0024HuB(p1, p2);
			if (fengShenTrainingExecInstructionInfo != null && fengShenTrainingExecInstructionInfo._0024Kib().Type == FengShenTrainingInstructionType.FengShenTrainingInstructionType_Morale)
			{
				p4._0024Lib(configDataFengShenEffectInfo.P2);
				p4._0024mib(configDataFengShenEffectInfo.P3);
			}
		}
	}

	protected void _0024buB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, int p3, ref FengShenTrainingEffectMultipleResultInfo p4)
	{
		if (!_0024LuB(p1))
		{
			return;
		}
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p3);
		if (!_0024huB(p2, configDataFengShenEffectInfo.P5))
		{
			return;
		}
		int num = 0;
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in p1.ExecInstructionInfos)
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
		p4._0024Lib(configDataFengShenEffectInfo.P2);
		p4._0024mib(configDataFengShenEffectInfo.P3);
	}

	protected void _0024BuB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, int p3, ref FengShenTrainingEffectMultipleResultInfo p4)
	{
		if (!_0024LuB(p1))
		{
			return;
		}
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p3);
		if (!_0024huB(p2, configDataFengShenEffectInfo.P5))
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in p1.ExecInstructionInfos)
		{
			if (!execInstructionInfo.IsTrainingEvent && !hashSet.Add(execInstructionInfo.Id))
			{
				return;
			}
		}
		p4._0024Lib(configDataFengShenEffectInfo.P2);
		p4._0024mib(configDataFengShenEffectInfo.P3);
	}

	protected void _0024cuB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, int p3, ref FengShenTrainingEffectMultipleResultInfo p4)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p3);
		if (_0024huB(p2, configDataFengShenEffectInfo.P5) && configDataFengShenEffectInfo.P4.Contains(p2.Index + 1))
		{
			p4._0024Lib(configDataFengShenEffectInfo.P2);
			p4._0024mib(configDataFengShenEffectInfo.P3);
		}
	}

	protected void _0024CuB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, int p3, ref FengShenTrainingEffectMultipleResultInfo p4)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p3);
		if (_0024huB(p2, configDataFengShenEffectInfo.P5) && configDataFengShenEffectInfo.P4.Contains(p2.Index + 1))
		{
			p4._0024nib(configDataFengShenEffectInfo.PropertyValueList);
		}
	}

	protected void _0024duB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, int p3, ref FengShenTrainingEffectMultipleResultInfo p4)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p3);
		if (!_0024huB(p2, configDataFengShenEffectInfo.P5))
		{
			return;
		}
		int num = 0;
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in p1.ExecInstructionInfos)
		{
			if (!execInstructionInfo.IsTrainingEvent && _0024huB(execInstructionInfo, configDataFengShenEffectInfo.P4))
			{
				num++;
			}
		}
		if (num >= configDataFengShenEffectInfo.P1)
		{
			p4._0024Lib(configDataFengShenEffectInfo.P2);
		}
	}

	protected void _0024DuB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, int p3, ref FengShenTrainingEffectMultipleResultInfo p4)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p3);
		int num = 0;
		FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo = null;
		for (int i = 0; i < p1.ExecInstructionInfos.Count; i++)
		{
			FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo2 = p1.ExecInstructionInfos.get_Item(i);
			if (!fengShenTrainingExecInstructionInfo2.IsTrainingEvent)
			{
				if (_0024huB(fengShenTrainingExecInstructionInfo2, configDataFengShenEffectInfo.P4))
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
		if (fengShenTrainingExecInstructionInfo == p2)
		{
			p4._0024nib(configDataFengShenEffectInfo.PropertyValueList);
		}
	}

	protected void _0024euB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2, int p3, ref FengShenTrainingEffectMultipleResultInfo p4)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p3);
		if (_0024huB(p2, configDataFengShenEffectInfo.P5))
		{
			int p5 = configDataFengShenEffectInfo.P1;
			if (p1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale) >= p5)
			{
				p4._0024Lib(configDataFengShenEffectInfo.P2);
				p4._0024mib(configDataFengShenEffectInfo.P3);
			}
		}
	}

	protected void _0024EuB(FengShenTrainingInfo p1)
	{
		foreach (int item in _0024JuB(p1))
		{
			_0024fuB(p1, item);
		}
	}

	protected void _0024fuB(FengShenTrainingInfo p1, int p2)
	{
		switch (ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p2).FuncType)
		{
		case FengShenEffectType.FengShenEffectType_TrainingInstructionMoraleFixAndConvertToPropertyWhenFull:
			_0024FuB(p1, p2);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionMoraleToPropertyOnScheduleEnd:
			_0024guB(p1, p2);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionCostMoraleToPropertyOnScheduleEnd:
			_0024GuB(p1, p2);
			break;
		case FengShenEffectType.FengShenEffectType_TrainingInstructionPropertyPercentFixByMorale:
			break;
		}
	}

	protected void _0024FuB(FengShenTrainingInfo p1, int p2)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p2);
		if (configDataFengShenEffectInfo.P4.Count == 0)
		{
			return;
		}
		int p3 = configDataFengShenEffectInfo.P4.First() - 1;
		FengShenTrainingExecInstructionInfo fengShenTrainingExecInstructionInfo = _0024IuB(p1, p3);
		if (fengShenTrainingExecInstructionInfo == null || !_0024huB(fengShenTrainingExecInstructionInfo, configDataFengShenEffectInfo.P5))
		{
			return;
		}
		int num = p1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale);
		int num2 = _0024kuB();
		int num3 = configDataFengShenEffectInfo.P1;
		int num4 = 0;
		if (num + num3 > num2)
		{
			num3 = num2 - num;
			num4 = configDataFengShenEffectInfo.P1 - num3;
		}
		p1.Properties.set_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, num + num3);
		if (num4 > 0)
		{
			int num5 = ((configDataFengShenEffectInfo.P2 == 0) ? 1 : configDataFengShenEffectInfo.P2);
			int num6 = num4 / num5;
			foreach (FengShenTrainingPropertyInfo propertyValue in configDataFengShenEffectInfo.PropertyValueList)
			{
				p1.Properties.get_Item(propertyValue.Key) += propertyValue.Value * num6;
			}
		}
		_0024KuB(p1);
	}

	protected void _0024guB(FengShenTrainingInfo p1, int p2)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p2);
		int num = p1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale);
		if (num <= 0)
		{
			return;
		}
		int num2 = num / configDataFengShenEffectInfo.P1;
		foreach (FengShenTrainingPropertyInfo propertyValue in configDataFengShenEffectInfo.PropertyValueList)
		{
			p1.Properties.get_Item(propertyValue.Key) += propertyValue.Value * num2;
		}
	}

	protected void _0024GuB(FengShenTrainingInfo p1, int p2)
	{
		ConfigDataFengShenEffectInfo configDataFengShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectInfo(p2);
		int num = p1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale);
		if (num <= 0)
		{
			return;
		}
		int num2 = num / configDataFengShenEffectInfo.P1;
		foreach (FengShenTrainingPropertyInfo propertyValue in configDataFengShenEffectInfo.PropertyValueList)
		{
			p1.Properties.get_Item(propertyValue.Key) += propertyValue.Value * num2;
		}
		p1.Properties.set_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, 0);
	}

	protected bool _0024huB(FengShenTrainingExecInstructionInfo p1, List<int> p2)
	{
		if (p2 == null || p2.Count == 0)
		{
			return true;
		}
		return p1._0024Kib().Tags.Any((FengShenTrainingInstructionTag item) => p2.Contains((int)item));
	}

	protected FengShenTrainingExecInstructionInfo _0024HuB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2)
	{
		FengShenTrainingExecInstructionInfo result = null;
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in p1.ExecInstructionInfos)
		{
			if (!execInstructionInfo.IsTrainingEvent)
			{
				if (execInstructionInfo == p2)
				{
					return result;
				}
				result = execInstructionInfo;
			}
		}
		return null;
	}

	protected bool _0024iuB(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2)
	{
		return p1.ExecInstructionInfos.LastOrDefault() == p2;
	}

	protected FengShenTrainingExecInstructionInfo _0024IuB(FengShenTrainingInfo p1, int p2)
	{
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in p1.ExecInstructionInfos)
		{
			if (execInstructionInfo.Index == p2 && !execInstructionInfo.IsTrainingEvent)
			{
				return execInstructionInfo;
			}
		}
		return null;
	}

	protected void _0024juB(int p1, int p2)
	{
		FengShenEffectGroupInfo item = new FengShenEffectGroupInfo
		{
			GroupId = p1,
			LifeTime = p2
		};
		FengShenTrainingInfo fengShenTrainingInfo = m_dcBase._0024JZe();
		fengShenTrainingInfo.EventEffectGroups.Add(item);
		m_dcBase._0024kZe(fengShenTrainingInfo);
	}

	protected List<int> _0024JuB(FengShenTrainingInfo p1)
	{
		List<int> list = new List<int>();
		if (p1.UsedTrainingSkillId != 0)
		{
			ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(p1.UsedTrainingSkillId);
			if (configDataFengShenEffectGroupInfo != null)
			{
				list.AddRange(configDataFengShenEffectGroupInfo.EffectIds);
			}
		}
		foreach (FengShenEffectGroupInfo eventEffectGroup in p1.EventEffectGroups)
		{
			ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(eventEffectGroup.GroupId);
			if (configDataFengShenEffectGroupInfo2 != null)
			{
				list.AddRange(configDataFengShenEffectGroupInfo2.EffectIds);
			}
		}
		return list;
	}

	protected int _0024kuB()
	{
		return _0024KuD()?.TrainingMoraleMax ?? 0;
	}

	protected void _0024KuB(FengShenTrainingInfo p1)
	{
		int val = _0024kuB();
		int value = Math.Max(Math.Min(p1.Properties.get_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale), val), 0);
		p1.Properties.set_Item(FengShenTrainingPropertyType.FengShenTrainingPropertyType_Morale, value);
	}

	protected void _0024luB(FengShenTrainingInfo p1)
	{
		p1.PropertiesDailyBase.Clear();
		foreach (KeyValuePair<FengShenTrainingPropertyType, int> property in p1.Properties)
		{
			p1.PropertiesDailyBase.set_Item(property.Key, property.Value);
		}
	}

	protected bool _0024LuB(FengShenTrainingInfo p1)
	{
		int num = _0024KuD().TrainingInstructionCount;
		foreach (FengShenTrainingExecInstructionInfo execInstructionInfo in p1.ExecInstructionInfos)
		{
			if (!execInstructionInfo.IsTrainingEvent)
			{
				num--;
			}
		}
		return num == 0;
	}
}
