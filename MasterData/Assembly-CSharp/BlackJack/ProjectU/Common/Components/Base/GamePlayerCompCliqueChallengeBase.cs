using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompCliqueChallengeBase : GamePlayerCompBase, IGamePlayerCompCliqueChallengeBase, IGamePlayerComp, IGamePlayerCliqueChallengeBase, ICustomizedProviderForBattle, IGameEventPipeListener
{
	protected static Dictionary<CliqueChallengeCliqueType, CliqueChallengeCliqueType> s_challengeBinds = new Dictionary<CliqueChallengeCliqueType, CliqueChallengeCliqueType>
	{
		{
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_DiJie,
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_JinGuo
		},
		{
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_JinGuo,
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_DiJie
		},
		{
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_SiXiangMen,
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_DiTing
		},
		{
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_DiTing,
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_SiXiangMen
		},
		{
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_ShenShu,
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_MoJu
		},
		{
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_MoJu,
			CliqueChallengeCliqueType.CliqueChallengeCliqueType_ShenShu
		}
	};

	protected ICliqueChallengeDataContainerBase m_dc;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompResourceBase m_compResourceBase;

	protected IGamePlayerCompEventDispatcherBase m_compEventDispatcherBase;

	protected IGamePlayerCompBackFlowBase m_compBackFlowBase;

	protected IGamePlayerCompFaBaoBase m_compFaBaoBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	private IGamePlayerCompEventPipeBase _0024iJb;

	protected IOperateLog m_operateLog;

	protected Random m_random;

	protected CliqueChallenge m_cliqueChallenge;

	public GamePlayerCompCliqueChallengeBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compResourceBase != null)
		{
			m_compResourceBase.MonthCardValidEvent -= (int p1, bool p2) =>
			{
				if (!p2)
				{
					int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes, p1);
					int num2 = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes, p1);
					if (num != 0 || num2 != 0)
					{
						m_cliqueChallenge.OnDailyRefresh(num, num2);
					}
				}
			};
		}
		if (m_compFuncOpenBase != null)
		{
			m_compFuncOpenBase.EventGameFuncOpen -= (GameFunctionType p1) =>
			{
				switch (p1)
				{
				case GameFunctionType.GameFunctionType_CliqueChallenge:
					m_cliqueChallenge.ResetSweepAndCollectTimes(_0024pPD(), _0024qPD());
					break;
				case GameFunctionType.GameFunctionType_FuSangShu:
					m_cliqueChallenge.ResetCollectTimes(_0024qPD());
					break;
				}
			};
		}
		if (m_compBasicCtxBase != null)
		{
			m_compBasicCtxBase.EventOnDailyRefresh -= () =>
			{
				if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_CliqueChallenge))
				{
					int val = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeSweepTimesDailyRecoverCount) + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes);
					val = Math.Max(0, Math.Min(val, _0024pPD() - m_cliqueChallenge.LeftSweepTimes));
					int p = _0024qQB();
					m_cliqueChallenge.OnDailyRefresh(val, p);
				}
			};
		}
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
			{
				_0024TQB(configDataOperationalActivityInfo);
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
			{
				_0024SQB(configDataOperationalActivityInfo);
			}
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_JiangHuShouJi)
			{
				int num = _0024TPD();
				int num2 = m_cliqueChallenge.IncCollectTimesByActivity(num);
				_0024OrB("ActivityId:{0} Type:JiangHuShouJi LeftCollectTimes:{1} IncTimes:{2}", configDataOperationalActivityInfo.ID, num2, num);
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		IGamePlayerCompOwner gamePlayerCompOwner = _0024NrB();
		m_dc = gamePlayerCompOwner._0024bRd();
		m_compConditionBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicCtxBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compResourceBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompResourceBase>("Resource");
		m_compEventDispatcherBase = _0024NrB()._0024aQD<IGamePlayerCompEventDispatcherBase>("EventDispatcher");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBackFlowBase = _0024NrB()._0024aQD<IGamePlayerCompBackFlowBase>("BackFlow");
		m_compFaBaoBase = _0024NrB()._0024aQD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMissionBase = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		_0024iJb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_random = m_compBasicCtxBase._0024YJD();
		m_operateLog = gamePlayerCompOwner._0024bQD().GetOperateLog();
		m_cliqueChallenge = m_dc._0024Ixe();
		m_compResourceBase.MonthCardValidEvent += (int p1, bool p2) =>
		{
			if (!p2)
			{
				int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes, p1);
				int num2 = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes, p1);
				if (num != 0 || num2 != 0)
				{
					m_cliqueChallenge.OnDailyRefresh(num, num2);
				}
			}
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType p1) =>
		{
			switch (p1)
			{
			case GameFunctionType.GameFunctionType_CliqueChallenge:
				m_cliqueChallenge.ResetSweepAndCollectTimes(_0024pPD(), _0024qPD());
				break;
			case GameFunctionType.GameFunctionType_FuSangShu:
				m_cliqueChallenge.ResetCollectTimes(_0024qPD());
				break;
			}
		};
		_0024iJb._0024RtD(this);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_CliqueChallenge))
			{
				int val = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeSweepTimesDailyRecoverCount) + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes);
				val = Math.Max(0, Math.Min(val, _0024pPD() - m_cliqueChallenge.LeftSweepTimes));
				int p = _0024qQB();
				m_cliqueChallenge.OnDailyRefresh(val, p);
			}
		};
		m_compBasicCtxBase.EventOnWeekRefresh += () =>
		{
			m_cliqueChallenge.ResetWeeklyLimitStatus();
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
			{
				_0024TQB(configDataOperationalActivityInfo);
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
			{
				_0024SQB(configDataOperationalActivityInfo);
			}
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_JiangHuShouJi)
			{
				int num = _0024TPD();
				int num2 = m_cliqueChallenge.IncCollectTimesByActivity(num);
				_0024OrB("ActivityId:{0} Type:JiangHuShouJi LeftCollectTimes:{1} IncTimes:{2}", configDataOperationalActivityInfo.ID, num2, num);
			}
		};
		return true;
	}

	public override string GetName()
	{
		return "CliqueChallenge";
	}

	protected void _0024FQB(int p1, bool p2)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		BattleType battleTypeByLevelType = CliqueChallengeHelper.GetBattleTypeByLevelType(configDataCliqueChallengeLevelInfo.LevelType);
		m_compBattleBase._0024LKd(battleTypeByLevelType, (int)configDataCliqueChallengeLevelInfo.CliqueType, p1, p2 ? 1 : 0, configDataCliqueChallengeLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(p1, battleTypeByLevelType, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024gQB(int p1, bool p2, bool p3, List<int> p4, int p5, List<int> p6)
	{
		if (p2)
		{
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
			if (p3)
			{
				string text = p1.ToString();
				m_compBasicCtxBase._0024DkD(-configDataCliqueChallengeLevelInfo.EnergyCost, GameFunctionType.GameFunctionType_CliqueChallenge, p3: true, text);
				m_compBasicCtxBase._0024dkD(configDataCliqueChallengeLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_CliqueChallenge, text);
				if (p6 != null)
				{
					foreach (int item in p6)
					{
						m_compCharacterBase._0024unD(item, configDataCliqueChallengeLevelInfo.CharExp, GameFunctionType.GameFunctionType_CliqueChallenge);
					}
				}
				m_cliqueChallenge.AfterFirstPass(CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType), configDataCliqueChallengeLevelInfo.CliqueType, p1);
			}
			if (p4 != null)
			{
				foreach (int item2 in p4)
				{
					m_compBattleBase._0024YKd(item2);
				}
			}
			List<CharSimpleInfo> list = new List<CharSimpleInfo>();
			foreach (int item3 in p6)
			{
				IStaticActor staticActor = m_compCharacterBase._0024snD(item3);
				if (staticActor != null)
				{
					list.Add(staticActor._0024pMD());
				}
			}
			bool flag = m_compFaBaoBase._0024HTD(configDataCliqueChallengeLevelInfo.BattleSceneId, out var _);
			int cliqueChallengeHighestScoreByCliqueType = m_cliqueChallenge.GetCliqueChallengeHighestScoreByCliqueType(configDataCliqueChallengeLevelInfo.CliqueType, flag);
			_0024BqD(p1, p5, list, flag);
			_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.CliqueChallengeVictory, p1, p3 ? 1 : 0, cliqueChallengeHighestScoreByCliqueType, flag ? 1 : 0));
			_0024oQB(configDataCliqueChallengeLevelInfo, p5);
		}
		m_compBattleBase._0024rKd();
	}

	protected void _0024GQB(CliqueChallengeEventInfo p1)
	{
		m_cliqueChallenge.AfterCompleteEvent(p1);
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1.LevelId);
		string p2 = ((p1.CharIds.Count == 0) ? "1" : "2");
		List<CliqueChallengeOperateLogHeroInfo> list = new List<CliqueChallengeOperateLogHeroInfo>();
		foreach (int charId in p1.CharIds)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(charId);
			if (staticActor != null)
			{
				list.Add(new CliqueChallengeOperateLogHeroInfo
				{
					HeroId = charId,
					HeroLevel = staticActor._0024WgC(),
					Star = staticActor._0024xgC()
				});
			}
		}
		m_operateLog.OutputCliqueChallengeEventOperateLog(configDataCliqueChallengeLevelInfo.EventId, p2, m_cliqueChallenge.GetAllCompleteEventIds(), list, 0);
	}

	protected void _0024hQB(List<CliqueChallengeEventInfo> p1)
	{
		m_cliqueChallenge.AfterUpdateEvents(p1);
		int curWeekLeftEventEditTimes = m_cliqueChallenge.GetCurWeekLeftEventEditTimes();
		List<int> allCompleteEventIds = m_cliqueChallenge.GetAllCompleteEventIds();
		foreach (CliqueChallengeEventInfo item in p1)
		{
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item.LevelId);
			List<CliqueChallengeOperateLogHeroInfo> list = new List<CliqueChallengeOperateLogHeroInfo>();
			foreach (int charId in item.CharIds)
			{
				IStaticActor staticActor = m_compCharacterBase._0024snD(charId);
				if (staticActor != null)
				{
					list.Add(new CliqueChallengeOperateLogHeroInfo
					{
						HeroId = charId,
						HeroLevel = staticActor._0024WgC(),
						Star = staticActor._0024xgC()
					});
				}
			}
			m_operateLog.OutputCliqueChallengeEventOperateLog(configDataCliqueChallengeLevelInfo.EventId, "3", allCompleteEventIds, list, curWeekLeftEventEditTimes);
		}
	}

	private bool _0024HQB(int p1, List<int> p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + p1);
		int num = paramList.First();
		if (p2.Count < num)
		{
			p3 = 12216;
			return false;
		}
		List<IStaticActor> source = m_compCharacterBase._0024tnD(p2).ToList();
		CareerType career1 = (CareerType)paramList.get_Item(1);
		CareerType career2 = (CareerType)paramList.Last();
		int num2 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024Qmd().Career == career1);
		int num3 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024Qmd().Career == career2);
		int num4 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024aGC() == Rarity.Rarity_SSR);
		bool flag = num2 >= num;
		bool flag2 = num3 >= num;
		bool flag3 = num4 >= num;
		if (!((flag | flag2) & flag3))
		{
			p3 = 12216;
			return false;
		}
		p3 = 0;
		return true;
	}

	private bool _0024iQB(int p1, List<int> p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + p1);
		int num = paramList.First();
		ActorGender needGender = (ActorGender)paramList.Last();
		if (Enumerable.Count(p2) < num)
		{
			p3 = 12216;
			return false;
		}
		if (m_compCharacterBase._0024tnD(p2).Count((IStaticActor staticActor) => staticActor._0024Qmd().Gender == needGender) < num)
		{
			p3 = 12229;
			return false;
		}
		p3 = 0;
		return true;
	}

	private bool _0024IQB(int p1, List<int> p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + p1);
		int num = paramList.First();
		if (p2.Count < num)
		{
			p3 = 12216;
			return false;
		}
		List<IStaticActor> source = m_compCharacterBase._0024tnD(p2).ToList();
		CareerType career1 = (CareerType)paramList.get_Item(1);
		CareerType career2 = (CareerType)paramList.Last();
		int num2 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024Qmd().Career == career1);
		int num3 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024Qmd().Career == career2);
		if (num2 < num && num3 < num)
		{
			p3 = 12228;
			return false;
		}
		p3 = 0;
		return true;
	}

	private bool _0024jQB(List<int> p1, out int p2, ConfigDataCliqueChallengeEventCompleteInfo p3)
	{
		RepeatedField<int> paramList = p3.ParamList;
		if (paramList == null || paramList.Count != 3)
		{
			p2 = 12206;
			return false;
		}
		int num = paramList.get_Item(0);
		if (p1.Count < num)
		{
			p2 = 12216;
			return false;
		}
		List<IStaticActor> source = m_compCharacterBase._0024tnD(p1).ToList();
		CareerType career1 = (CareerType)paramList.get_Item(1);
		CareerType career2 = (CareerType)paramList.get_Item(2);
		int num2 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024Qmd().Career == career1 && staticActor._0024aGC() == Rarity.Rarity_SSR);
		int num3 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024Qmd().Career == career2 && staticActor._0024aGC() == Rarity.Rarity_SSR);
		if (num2 < num && num3 < num)
		{
			p2 = 12216;
			return false;
		}
		p2 = 0;
		return true;
	}

	private bool _0024JQB(int p1, List<int> p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + p1);
		int num = paramList.First();
		if (p2.Count < num)
		{
			p3 = 12216;
			return false;
		}
		IEnumerable<IStaticActor> enumerable = m_compCharacterBase._0024tnD(p2.Distinct());
		int num2 = paramList.get_Item(1);
		int num3 = paramList.Last();
		int num4 = 0;
		foreach (IStaticActor item in enumerable)
		{
			bool flag = true;
			ConfigDataCharacterInfo configDataCharacterInfo = item._0024Qmd();
			if (item._0024aGC() != Rarity.Rarity_SSR)
			{
				flag = false;
			}
			bool flag2 = true;
			if (num3 != -1 && configDataCharacterInfo.Career != (CareerType)num3)
			{
				flag2 = false;
			}
			bool flag3 = true;
			if (num2 != -1 && configDataCharacterInfo.ActorSign != (ActorSign)num2)
			{
				flag3 = false;
			}
			if (flag & flag2 & flag3)
			{
				num4++;
			}
		}
		if (num4 < num)
		{
			p3 = 12228;
			return false;
		}
		p3 = 0;
		return true;
	}

	private bool _0024kQB(int p1, List<int> p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + p1);
		if (p2.Count == 0)
		{
			p3 = 12228;
			return false;
		}
		foreach (IStaticActor item in m_compCharacterBase._0024tnD(p2))
		{
			ConfigDataCharacterInfo configDataCharacterInfo = item._0024Qmd();
			bool flag = paramList.First() == -1 || configDataCharacterInfo.Gender != (ActorGender)paramList.First();
			bool flag2 = paramList.get_Item(1) == -1 || configDataCharacterInfo.ActorSign != (ActorSign)paramList.get_Item(1);
			bool flag3 = paramList.Last() == -1 || configDataCharacterInfo.Career != (CareerType)paramList.Last();
			if (!(flag & flag3 & flag2))
			{
				p3 = 12218;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	private bool _0024KQB(int p1, List<int> p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + p1);
		int num = paramList.First();
		int rarityType = paramList.Last();
		if (p2.Count < num)
		{
			p3 = 12216;
			return false;
		}
		if (m_compCharacterBase._0024tnD(p2).Count((IStaticActor staticActor) => staticActor._0024aGC() == (Rarity)rarityType) < num)
		{
			p3 = 12218;
			return false;
		}
		p3 = 0;
		return true;
	}

	private bool _0024lQB(List<int> p1, int p2, out int p3, ConfigDataCliqueChallengeEventCompleteInfo p4)
	{
		RepeatedField<int> paramList = p4.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + p2);
		int num = paramList.First();
		ActorSign genusType = (ActorSign)paramList.Last();
		if (p1.Count < num)
		{
			p3 = 12216;
			return false;
		}
		if (m_compCharacterBase._0024tnD(p1).Count((IStaticActor staticActor) => staticActor._0024Qmd().ActorSign == genusType) < num)
		{
			p3 = 12217;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected virtual void _0024gPD()
	{
		if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_CliqueChallenge))
		{
			int val = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeSweepTimesDailyRecoverCount) + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes);
			val = Math.Max(0, Math.Min(val, _0024pPD() - m_cliqueChallenge.LeftSweepTimes));
			int p = _0024qQB();
			m_cliqueChallenge.OnDailyRefresh(val, p);
		}
	}

	protected virtual void _0024GPD()
	{
		m_cliqueChallenge.ResetWeeklyLimitStatus();
	}

	protected void _0024LQB(GameFunctionType p1)
	{
		switch (p1)
		{
		case GameFunctionType.GameFunctionType_CliqueChallenge:
			m_cliqueChallenge.ResetSweepAndCollectTimes(_0024pPD(), _0024qPD());
			break;
		case GameFunctionType.GameFunctionType_FuSangShu:
			m_cliqueChallenge.ResetCollectTimes(_0024qPD());
			break;
		}
	}

	protected void _0024mQB(int p1, bool p2)
	{
		if (!p2)
		{
			int num = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes, p1);
			int num2 = m_compResourceBase._0024Bme(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes, p1);
			if (num != 0 || num2 != 0)
			{
				m_cliqueChallenge.OnDailyRefresh(num, num2);
			}
		}
	}

	public bool _0024hPD(int p1, int p2, out int p3)
	{
		if (!Enum.IsDefined(typeof(CliqueChallengeCliqueType), p1))
		{
			p3 = -41;
			return false;
		}
		if (m_cliqueChallenge.GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)p1) == null)
		{
			p3 = 12203;
			return false;
		}
		if (!m_compBasicCtxBase._0024BJD(m_cliqueChallenge.GetSweepNormalLevelNeedEnergy(p1)))
		{
			p3 = 2005;
			return false;
		}
		if (!m_cliqueChallenge.IsNormalSweepMaterialContainerIdxValid(p1, p2))
		{
			p3 = -41;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1) == null)
		{
			p3 = 3101;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024HPD(List<CliqueChallengeCliqueType> p1, int p2, out int p3)
	{
		if (p1 == null || p1.Count == 0 || p1.Count > 2)
		{
			p3 = -33;
			return false;
		}
		if (s_challengeBinds.ContainsKey(p1.get_Item(0)))
		{
			if (p1.Count != 2)
			{
				p3 = -33;
				return false;
			}
			if (!s_challengeBinds.TryGetValue(p1.get_Item(0), out var value) || value != p1.get_Item(1))
			{
				p3 = -33;
				return false;
			}
		}
		else if (p1.Count != 1)
		{
			p3 = -33;
			return false;
		}
		int num = 0;
		bool flag = false;
		for (int i = 0; i < p1.Count; i++)
		{
			CliqueChallengeCliqueType p4 = p1.get_Item(i);
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)p4) == null)
			{
				p3 = 3101;
				return false;
			}
			ConfigDataCliqueChallengeLevelInfo currentLevelConfInfoByCliqueType = m_cliqueChallenge.GetCurrentLevelConfInfoByCliqueType(p4);
			if (currentLevelConfInfoByCliqueType != null)
			{
				flag = true;
				if (num == 0)
				{
					num += currentLevelConfInfoByCliqueType.SweepEnergyCost;
				}
				if (p2 < 0 || p2 >= currentLevelConfInfoByCliqueType.CollectDropList.Count)
				{
					p3 = 12232;
					return false;
				}
				if (!m_compConditionBase._0024cQD(currentLevelConfInfoByCliqueType.UnlockCond, out p3))
				{
					return false;
				}
			}
		}
		if (!flag)
		{
			p3 = 12235;
			return false;
		}
		if (!m_compBasicCtxBase._0024BJD(num))
		{
			p3 = 2005;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024iPD(out int p1)
	{
		ConfigDataCliqueChallengeLinBaoMatCollectInfo value = ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLinBaoMatCollectInfo().FirstOrDefault().Value;
		if (!m_compConditionBase._0024cQD(value.Conditions, out p1))
		{
			return false;
		}
		if (value.SweepEnergyCost > 0 && !m_compBasicCtxBase._0024BJD(value.SweepEnergyCost))
		{
			p1 = 2005;
			return false;
		}
		return true;
	}

	public void _0024MQB()
	{
		ConfigDataCliqueChallengeLinBaoMatCollectInfo value = ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLinBaoMatCollectInfo().FirstOrDefault().Value;
		int sweepEnergyCost = value.SweepEnergyCost;
		if (sweepEnergyCost > 0)
		{
			m_compBasicCtxBase._0024DkD(-sweepEnergyCost, GameFunctionType.GameFunctionType_CliqueChallenge);
		}
		if (value.SweepPlayerExp > 0)
		{
			m_compBasicCtxBase._0024dkD(value.SweepPlayerExp, GameFunctionType.GameFunctionType_CliqueChallenge);
		}
		m_cliqueChallenge.AfterCollect(value.IsAccumulateTimes);
	}

	public virtual void _0024uVd(int p1, int p2, out bool p3, out List<BagItem> p4)
	{
		p3 = false;
		p4 = new List<BagItem>();
		_0024OrB("门派挑战扫荡, cliqueType: {0}, materialContainerIndex: {1}, 完成后剩余次数:{2}", p1, p2, _0024OPD() - 1);
		m_compBasicCtxBase._0024DkD(-m_cliqueChallenge.GetSweepNormalLevelNeedEnergy(p1), GameFunctionType.GameFunctionType_CliqueChallenge);
		ConfigDataCliqueChallengeLevelInfo currentLevelConfInfoByCliqueType = m_cliqueChallenge.GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)p1);
		m_compBasicCtxBase._0024dkD(currentLevelConfInfoByCliqueType.SweepPlayerExp, GameFunctionType.GameFunctionType_CliqueChallenge);
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.CliqueChallengeSweepFinished, p1, p2));
	}

	public void _0024nQB(List<CliqueChallengeCliqueType> p1, int p2)
	{
		if (p1 == null || p1.Count > 2)
		{
			return;
		}
		bool p3 = false;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < p1.Count; i++)
		{
			CliqueChallengeCliqueType cliqueChallengeCliqueType = p1.get_Item(i);
			ConfigDataCliqueChallengeLevelInfo currentLevelConfInfoByCliqueType = m_cliqueChallenge.GetCurrentLevelConfInfoByCliqueType(cliqueChallengeCliqueType);
			if (currentLevelConfInfoByCliqueType != null)
			{
				if (num == 0)
				{
					num += currentLevelConfInfoByCliqueType.SweepEnergyCost;
					num2 += currentLevelConfInfoByCliqueType.SweepPlayerExp;
				}
				if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)cliqueChallengeCliqueType).IsAccumulateTimes)
				{
					p3 = true;
				}
				_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.CliqueChallengeCollectFinished, (int)cliqueChallengeCliqueType, p2));
				_0024OrB("CliqueChallengeCollect cliqueType={0} materialContainerIndex={1} leftCollectTimes={2}", cliqueChallengeCliqueType, p2, _0024PPD());
			}
		}
		m_compBasicCtxBase._0024DkD(-num, GameFunctionType.GameFunctionType_CliqueChallenge);
		m_compBasicCtxBase._0024dkD(num2, GameFunctionType.GameFunctionType_CliqueChallenge);
		m_cliqueChallenge.AfterCollect(p3);
	}

	public int _0024IPD(CliqueChallengeCliqueType p1, bool p2)
	{
		return m_cliqueChallenge.GetCliqueChallengeHighestScoreByCliqueType(p1, p2);
	}

	public bool _0024jPD(int p1, List<int> p2, out int p3)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			p3 = 12203;
			return false;
		}
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(configDataCliqueChallengeLevelInfo.EventId);
		if (configDataCliqueChallengeEventInfo == null)
		{
			p3 = 3101;
			return false;
		}
		foreach (int completeCond in configDataCliqueChallengeEventInfo.CompleteCondList)
		{
			if (!_0024JPD(completeCond, p2, out p3))
			{
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024JPD(int p1, List<int> p2, out int p3)
	{
		ConfigDataCliqueChallengeEventCompleteInfo configDataCliqueChallengeEventCompleteInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventCompleteInfo(p1);
		if (configDataCliqueChallengeEventCompleteInfo == null)
		{
			p3 = int.MinValue;
			return false;
		}
		p3 = 0;
		switch (configDataCliqueChallengeEventCompleteInfo.CompleteType)
		{
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndGenus:
			return _0024lQB(p2, p1, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndRarity:
			return _0024KQB(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterNotGenderAndCareerAndGenus:
			return _0024kQB(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_SSRCharacterCountAndCareerAndGenus:
			return _0024JQB(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndCareer1OrCareer2:
			return _0024IQB(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndGender:
			return _0024iQB(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_SSRCharacterCountAndCareer1OrCareer2:
			return _0024HQB(p1, p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_SSRCareer1OrSSRCareer2CharacterCount:
			return _0024jQB(p2, out p3, configDataCliqueChallengeEventCompleteInfo);
		default:
			p3 = 12214;
			return false;
		}
	}

	public bool _0024kPD(int p1, out int p2, out bool p3)
	{
		p3 = false;
		p2 = 0;
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			p2 = 12203;
			return false;
		}
		if (m_compBasicCtxBase._0024PUd() < configDataCliqueChallengeLevelInfo.StartTime)
		{
			p2 = 12233;
			return false;
		}
		if (configDataCliqueChallengeLevelInfo.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_NormalBattle && configDataCliqueChallengeLevelInfo.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle)
		{
			p2 = 12204;
			return false;
		}
		if (!m_cliqueChallenge.IsLevelValid(p1, out p3))
		{
			p2 = 12205;
			return false;
		}
		CliqueChallengeMode modeByLevelType = CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType);
		if (p3)
		{
			if (!m_compConditionBase._0024cQD(configDataCliqueChallengeLevelInfo.UnlockCond, out p2))
			{
				return false;
			}
			if (!m_compBasicCtxBase._0024BJD(configDataCliqueChallengeLevelInfo.EnergyCost))
			{
				p2 = 2005;
				return false;
			}
			if (m_compBagBase._0024TiD())
			{
				p2 = 3001;
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		if (modeByLevelType == CliqueChallengeMode.CliqueChallengeMode_Challenge)
		{
			if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_CliqueChallengeHard, out p2))
			{
				return false;
			}
			if (!m_cliqueChallenge.IsUnlockChallengeMode(configDataCliqueChallengeLevelInfo.CliqueType))
			{
				p2 = 12225;
				return false;
			}
		}
		return true;
	}

	public bool _0024KPD(CliqueChallengeEventInfo p1, out int p2)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1.LevelId);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			p2 = 12203;
			return false;
		}
		if (p1.CliqueType != configDataCliqueChallengeLevelInfo.CliqueType)
		{
			p2 = 12210;
			return false;
		}
		if (!m_cliqueChallenge.IsLevelValid(p1.LevelId, out var p3) || !p3)
		{
			p2 = 12205;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataCliqueChallengeLevelInfo.UnlockCond, out p2))
		{
			return false;
		}
		if (configDataCliqueChallengeLevelInfo.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent)
		{
			p2 = 12208;
			return false;
		}
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(configDataCliqueChallengeLevelInfo.EventId);
		if (p1.CharIds.Count > configDataCliqueChallengeEventInfo.FormationCount)
		{
			p2 = 12223;
			return false;
		}
		if (!m_cliqueChallenge.CheckCharIdsValid(p1.CliqueType, p1.CharIds))
		{
			p2 = 12209;
			return false;
		}
		if (p1.IsComplete != _0024jPD(p1.LevelId, p1.CharIds, out var p4))
		{
			DebugUtility._0024VDb("CliqueChallenge event is complete not match client={0} server={1} errCode={2}", p1.IsComplete, !p1.IsComplete, p4);
			p2 = 12226;
			return false;
		}
		return true;
	}

	public bool _0024lPD(List<CliqueChallengeEventInfo> p1, out int p2)
	{
		p2 = 0;
		if (m_cliqueChallenge.GetCurWeekLeftEventEditTimes() <= 0)
		{
			p2 = 12215;
			return false;
		}
		if (p1.Count > 0)
		{
			CliqueChallengeCliqueType cliqueType = p1.get_Item(0).CliqueType;
			ConfigDataCliqueChallengeLevelInfo curLevelInfo = m_cliqueChallenge.GetCurLevelInfo(cliqueType, CliqueChallengeMode.CliqueChallengeMode_Normal);
			if (curLevelInfo == null)
			{
				p2 = 12211;
				return false;
			}
			HashSet<int> hashSet = new HashSet<int>();
			foreach (CliqueChallengeEventInfo item in p1)
			{
				hashSet.Add(item.LevelId);
			}
			HashSet<int> occupiedCharIds = m_cliqueChallenge.GetOccupiedCharIds(cliqueType, hashSet);
			foreach (CliqueChallengeEventInfo item2 in p1)
			{
				if (item2.LevelId > curLevelInfo.ID)
				{
					p2 = 12212;
					return false;
				}
				ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item2.LevelId);
				if (configDataCliqueChallengeLevelInfo == null)
				{
					p2 = 12203;
					return false;
				}
				if (configDataCliqueChallengeLevelInfo.CliqueType != cliqueType)
				{
					p2 = 12210;
					return false;
				}
				ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(configDataCliqueChallengeLevelInfo.EventId);
				if (item2.CharIds.Count > configDataCliqueChallengeEventInfo.FormationCount)
				{
					p2 = 12223;
					return false;
				}
				if (item2.IsComplete != _0024jPD(item2.LevelId, item2.CharIds, out var p3))
				{
					DebugUtility._0024VDb("CliqueChallenge event is complete not match client={0} server={1} errCode={2}", item2.IsComplete, !item2.IsComplete, p3);
					p2 = 12226;
					return false;
				}
				foreach (int charId in item2.CharIds)
				{
					if (occupiedCharIds.Contains(charId))
					{
						p2 = 12209;
						return false;
					}
					occupiedCharIds.Add(charId);
				}
			}
		}
		return true;
	}

	public int _0024LPD(int p1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return 0;
		}
		if (!m_cliqueChallenge.LevelId2Events.TryGetValue(p1, out var value))
		{
			return 0;
		}
		_0024NPD(p1);
		if (!value.IsComplete)
		{
			return 0;
		}
		int starCount = 0;
		foreach (int charId in value.CharIds)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(charId);
			if (staticActor._0024aGC() == Rarity.Rarity_SSR)
			{
				starCount += staticActor._0024xgC();
			}
		}
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(configDataCliqueChallengeLevelInfo.EventId);
		return ConfigDataLoader.Instance.GetCliqueChallengeAscSortedStarBonusInfosByGroupId(configDataCliqueChallengeEventInfo.StarGroupId).Last((ConfigDataCliqueChallengeStarBonusInfo configDataCliqueChallengeStarBonusInfo) => starCount >= configDataCliqueChallengeStarBonusInfo.StarCount).BattleAssistId;
	}

	public bool _0024mPD(int p1, IList<int> p2, out int p3)
	{
		CliqueChallengeEventInfo cliqueChallengeEventInfo = m_cliqueChallenge.GetCliqueChallengeEventInfo(p1);
		if (cliqueChallengeEventInfo == null)
		{
			p3 = 12219;
			return false;
		}
		_0024NPD(p1);
		if (!cliqueChallengeEventInfo.IsComplete)
		{
			p3 = 12220;
			return false;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		Debug.Assert(configDataCliqueChallengeLevelInfo != null, "levelInfo is null, levelId = " + p1);
		int eventId = configDataCliqueChallengeLevelInfo.EventId;
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(eventId);
		Debug.Assert(configDataCliqueChallengeEventInfo != null, "evenConf is null, eventId = " + eventId);
		int starCount = ConfigDataLoader.Instance.GetCliqueChallengeAscSortedStarBonusInfosByGroupId(configDataCliqueChallengeEventInfo.StarGroupId).First().StarCount;
		List<IStaticActor> list = new List<IStaticActor>();
		foreach (int item in p2)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(item);
			if (staticActor == null)
			{
				p3 = 4145;
				return false;
			}
			list.Add(staticActor);
		}
		if (list.Sum((IStaticActor staticActor2) => staticActor2._0024xgC()) < starCount)
		{
			p3 = 12221;
			return false;
		}
		p3 = 0;
		return true;
	}

	public int _0024MPD(int p1, IList<int> p2)
	{
		if (m_cliqueChallenge.GetCliqueChallengeEventInfo(p1) == null)
		{
			return 0;
		}
		int eventId = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1).EventId;
		int starGroupId = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(eventId).StarGroupId;
		IEnumerable<IStaticActor> source = m_compCharacterBase._0024tnD(p2);
		int charStarCount = source.Sum((IStaticActor staticActor) => staticActor._0024xgC());
		return ConfigDataLoader.Instance.GetCliqueChallengeAscSortedStarBonusInfosByGroupId(starGroupId).Last((ConfigDataCliqueChallengeStarBonusInfo configDataCliqueChallengeStarBonusInfo) => charStarCount >= configDataCliqueChallengeStarBonusInfo.StarCount).BattleAssistId;
	}

	public void _0024nPD()
	{
		bool flag = false;
		foreach (CliqueChallengeEventInfo value in m_cliqueChallenge.LevelId2Events.Values)
		{
			if (value != null)
			{
				bool flag2 = _0024jPD(value.LevelId, value.CharIds, out var _);
				if (value.IsComplete != flag2)
				{
					flag = true;
					value.IsComplete = flag2;
				}
			}
		}
		if (flag)
		{
			m_cliqueChallenge.SetDirty();
		}
	}

	public void _0024NPD(int p1)
	{
		if (m_cliqueChallenge.LevelId2Events.TryGetValue(p1, out var value) && value != null)
		{
			bool flag = _0024jPD(value.LevelId, value.CharIds, out var _);
			if (value.IsComplete != flag)
			{
				value.IsComplete = flag;
				m_cliqueChallenge.SetDirty();
			}
		}
	}

	public ICliqueChallenge _0024oPD()
	{
		return m_cliqueChallenge;
	}

	public int _0024OPD()
	{
		return 1;
	}

	public int _0024pPD()
	{
		return 10;
	}

	public int _0024PPD()
	{
		return 1;
	}

	public int _0024qPD()
	{
		return 10;
	}

	protected int _0024NQB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return 0;
		}
		return iLBOperationalActivityBase._0024eke();
	}

	protected void _0024oQB(ConfigDataCliqueChallengeLevelInfo p1, int p2)
	{
		if (p1 != null && p2 > 0 && p1.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle)
		{
			ConfigDataCliqueChallengeSMatchInfo configDataCliqueChallengeSMatchInfo = _0024QPD();
			if (configDataCliqueChallengeSMatchInfo != null && configDataCliqueChallengeSMatchInfo.RacingCliqueType == p1.CliqueType && configDataCliqueChallengeSMatchInfo.RacingLevelIds.Contains(p1.ID))
			{
				m_dc._0024jxe(configDataCliqueChallengeSMatchInfo.ActivityId, p2: true);
				int p3 = _0024rPD(p1.CliqueType);
				int p4 = _0024RPD(p1.CliqueType, p1.ID);
				m_dc._0024Jxe(configDataCliqueChallengeSMatchInfo.ActivityId, p1.ID, p2);
				m_dc._0024kxe(configDataCliqueChallengeSMatchInfo.ActivityId, configDataCliqueChallengeSMatchInfo.RacingLevelIds, m_compBasicCtxBase._0024PUd());
				_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.CliqueChallengeVictorySMatch, configDataCliqueChallengeSMatchInfo.ID, (int)p1.CliqueType, p1.ID, p3, p4));
			}
		}
	}

	public ConfigDataCliqueChallengeSMatchInfo _0024QPD()
	{
		int num = _0024NQB();
		if (num == 0)
		{
			return null;
		}
		if (!ConfigDataCliqueChallengeSMatchInfo.ActivityId2ContentDict.TryGetValue(num, out var value))
		{
			return null;
		}
		return value;
	}

	public int _0024rPD(CliqueChallengeCliqueType p1)
	{
		ConfigDataCliqueChallengeSMatchInfo configDataCliqueChallengeSMatchInfo = _0024QPD();
		if (configDataCliqueChallengeSMatchInfo == null || configDataCliqueChallengeSMatchInfo.RacingCliqueType != p1)
		{
			return 0;
		}
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = m_dc._0024jxe(configDataCliqueChallengeSMatchInfo.ActivityId, p2: false);
		if (cliqueChallengeSparringMatchInfo == null || !cliqueChallengeSparringMatchInfo.IsRacingPass())
		{
			return 0;
		}
		return Enumerable.Count(cliqueChallengeSparringMatchInfo.RacingFastPassInfo);
	}

	public int _0024RPD(CliqueChallengeCliqueType p1, int p2)
	{
		ConfigDataCliqueChallengeSMatchInfo configDataCliqueChallengeSMatchInfo = _0024QPD();
		if (configDataCliqueChallengeSMatchInfo == null || configDataCliqueChallengeSMatchInfo.RacingCliqueType != p1)
		{
			return 0;
		}
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = m_dc._0024jxe(configDataCliqueChallengeSMatchInfo.ActivityId, p2: false);
		if (cliqueChallengeSparringMatchInfo == null)
		{
			return 0;
		}
		int value = 0;
		if (cliqueChallengeSparringMatchInfo.RacingFastPassInfo.TryGetValue(p2, out value))
		{
			return 99999 - value;
		}
		return value;
	}

	public bool _0024sPD(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		ConfigDataCliqueChallengeSMatchInfo configDataCliqueChallengeSMatchInfo = _0024QPD();
		if (configDataCliqueChallengeSMatchInfo == null)
		{
			p4 = 12236;
			return false;
		}
		if (configDataCliqueChallengeSMatchInfo.RacingCliqueType != (CliqueChallengeCliqueType)p1)
		{
			p4 = -33;
			return false;
		}
		if (p2 < 1 || p2 > configDataCliqueChallengeSMatchInfo.RacingRewards.Count)
		{
			p4 = -33;
			return false;
		}
		if (m_dc._0024jxe(configDataCliqueChallengeSMatchInfo.ActivityId, p2: true).RacingRewardIndex >= p2)
		{
			p4 = 12237;
			return false;
		}
		if (configDataCliqueChallengeSMatchInfo.RacingRewards.get_Item(p2 - 1).UserNum > p3)
		{
			p4 = 12238;
			return false;
		}
		return true;
	}

	protected int _0024OQB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return 0;
		}
		return iLBOperationalActivityBase._0024eke();
	}

	public List<ConfigDataCliqueChallengeSMatchChallengeInfo> _0024SPD()
	{
		List<ConfigDataCliqueChallengeSMatchChallengeInfo> list = new List<ConfigDataCliqueChallengeSMatchChallengeInfo>();
		int num = _0024OQB();
		if (num == 0)
		{
			return list;
		}
		if (ConfigDataCliqueChallengeSMatchChallengeInfo.ActivityId2ContentDict.TryGetValue(num, out var value) && value != null && value.Count > 0)
		{
			list.AddRange(value);
		}
		return list;
	}

	public bool _0024tPD(int p1, int p2, out int p3)
	{
		p3 = 0;
		List<ConfigDataCliqueChallengeSMatchChallengeInfo> list = _0024SPD();
		if (list.Count == 0)
		{
			p3 = 12242;
			return false;
		}
		ConfigDataCliqueChallengeSMatchChallengeInfo configDataCliqueChallengeSMatchChallengeInfo = list.Find((ConfigDataCliqueChallengeSMatchChallengeInfo configDataCliqueChallengeSMatchChallengeInfo2) => configDataCliqueChallengeSMatchChallengeInfo2.ID == p1);
		if (configDataCliqueChallengeSMatchChallengeInfo == null)
		{
			p3 = -33;
			return false;
		}
		if (p2 < 1 || p2 > configDataCliqueChallengeSMatchChallengeInfo.ChallengeRewards.Count)
		{
			p3 = -33;
			return false;
		}
		DateTime dateTime = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchChallenge)._0024Gke();
		DateTime dateTime2 = m_compBasicCtxBase._0024PUd();
		DateTime dateTime3 = DateTime.MinValue;
		DateTime dateTime4 = DateTime.MinValue;
		if (configDataCliqueChallengeSMatchChallengeInfo.StartHours > 0)
		{
			dateTime3 = dateTime.AddHours(configDataCliqueChallengeSMatchChallengeInfo.StartHours);
		}
		if (configDataCliqueChallengeSMatchChallengeInfo.EndHours > 0)
		{
			dateTime4 = dateTime.AddHours(configDataCliqueChallengeSMatchChallengeInfo.EndHours);
		}
		if (dateTime3 != DateTime.MinValue && dateTime2 < dateTime3)
		{
			p3 = 12241;
			return false;
		}
		if (dateTime4 != DateTime.MinValue && dateTime2 > dateTime4)
		{
			p3 = 12241;
			return false;
		}
		CliqueChallengeSMatchChallengeInfo cliqueChallengeSMatchChallengeInfo = m_dc._0024lxe(configDataCliqueChallengeSMatchChallengeInfo.ActivityId, p2: true);
		if (cliqueChallengeSMatchChallengeInfo.ChallengeRewards.ContainsKey(p1) && cliqueChallengeSMatchChallengeInfo.ChallengeRewards.get_Item(p1) >= p2)
		{
			p3 = 12240;
			return false;
		}
		int num = 0;
		foreach (int challengeAchievementId in configDataCliqueChallengeSMatchChallengeInfo.ChallengeAchievementIds)
		{
			if (m_compBattleBase._0024yKd(challengeAchievementId))
			{
				num++;
			}
		}
		if (configDataCliqueChallengeSMatchChallengeInfo.ChallengeRewards.get_Item(p2 - 1).AchievementNum > num)
		{
			p3 = 12239;
			return false;
		}
		return true;
	}

	public int _0024TPD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_JiangHuShouJi);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return 0;
		}
		RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024Fke().OperationalActivityParms;
		if (operationalActivityParms == null || operationalActivityParms.Count != 1)
		{
			return 0;
		}
		ConfigDataCliqueChallengeCollectActivityExtInfo configDataCliqueChallengeCollectActivityExtInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCollectActivityExtInfo(operationalActivityParms.get_Item(0).P1);
		if (configDataCliqueChallengeCollectActivityExtInfo == null)
		{
			return 0;
		}
		if (configDataCliqueChallengeCollectActivityExtInfo.IncCollectNum <= 0)
		{
			return 0;
		}
		return configDataCliqueChallengeCollectActivityExtInfo.IncCollectNum;
	}

	public bool _0024uPD(CliqueChallengeCliqueType p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024zZD(OperationalActivityType.OperationalActivityType_JiangHuShouJi);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return false;
		}
		RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024Fke().OperationalActivityParms;
		if (operationalActivityParms == null || operationalActivityParms.Count != 1)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCollectActivityExtInfo(operationalActivityParms.get_Item(0).P1)?.ChallengeIds.Contains(p1) ?? false;
	}

	public bool _0024UPD(CliqueChallengeCliqueType p1)
	{
		return m_dc._0024Mxe(p1)?.IsValid(m_compBasicCtxBase._0024PUd()) ?? false;
	}

	private List<int> _0024pQB(CliqueChallengeCliqueType p1)
	{
		return m_cliqueChallenge.GetCliqueChallengeBannedCharIds(p1);
	}

	private List<int> _0024PQB(CliqueChallengeCliqueType p1)
	{
		_0024nPD();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in m_cliqueChallenge.LevelId2Events)
		{
			CliqueChallengeEventInfo value = levelId2Event.Value;
			if (value == null || value.CliqueType != p1)
			{
				continue;
			}
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value.LevelId);
			if (configDataCliqueChallengeLevelInfo == null)
			{
				continue;
			}
			ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(configDataCliqueChallengeLevelInfo.EventId);
			if (configDataCliqueChallengeEventInfo == null)
			{
				continue;
			}
			if ((configDataCliqueChallengeEventInfo.CliqueEventType == CliqueChallengeEventType.CliqueChallengeEventType_Buff && value.IsComplete) || (configDataCliqueChallengeEventInfo.CliqueEventType == CliqueChallengeEventType.CliqueChallengeEventType_Debuff && !value.IsComplete))
			{
				list.Add(configDataCliqueChallengeEventInfo.BattleAssistId);
			}
			if (!value.IsComplete)
			{
				continue;
			}
			int num = m_compCharacterBase._0024tnD(value.CharIds).Sum((IStaticActor staticActor) => staticActor._0024xgC());
			IList<ConfigDataCliqueChallengeStarBonusInfo> cliqueChallengeAscSortedStarBonusInfosByGroupId = ConfigDataLoader.Instance.GetCliqueChallengeAscSortedStarBonusInfosByGroupId(configDataCliqueChallengeEventInfo.StarGroupId);
			if (cliqueChallengeAscSortedStarBonusInfosByGroupId == null || cliqueChallengeAscSortedStarBonusInfosByGroupId.Count <= 0)
			{
				continue;
			}
			ConfigDataCliqueChallengeStarBonusInfo configDataCliqueChallengeStarBonusInfo = null;
			foreach (ConfigDataCliqueChallengeStarBonusInfo item in cliqueChallengeAscSortedStarBonusInfosByGroupId)
			{
				if (item.StarCount > num)
				{
					break;
				}
				configDataCliqueChallengeStarBonusInfo = item;
			}
			if (configDataCliqueChallengeStarBonusInfo != null)
			{
				list.Add(configDataCliqueChallengeStarBonusInfo.BattleAssistId);
			}
		}
		return list;
	}

	public void _0024vPD(int p1)
	{
		m_cliqueChallenge.GmSetCollectTimes(p1);
	}

	public void _0024VPD(int p1)
	{
		m_cliqueChallenge.GmSetSweepTimes(p1);
	}

	public void _0024wPD(int p1)
	{
		m_cliqueChallenge.GmUnlockAllEventLevels(p1);
	}

	public void _0024WPD(int p1)
	{
		m_cliqueChallenge.GmUnlockChallengeLevel(p1);
	}

	public void _0024xPD(int p1)
	{
		m_cliqueChallenge.GmSetAccumulateSweepTimes(p1);
	}

	public void _0024XPD(int p1)
	{
		m_cliqueChallenge.GmSetAccumulateCollectTimes(p1);
	}

	public void _0024yPD(CliqueChallengeMode p1, CliqueChallengeCliqueType p2, int p3)
	{
		m_cliqueChallenge.GmSetLevel(p1, p2, p3);
	}

	public void _0024YPD(int p1)
	{
		m_cliqueChallenge.GmSetEventEditTimes(p1);
	}

	public bool _0024zPD(CliqueChallengeCliqueType p1, CliqueChallengeMode p2)
	{
		ICliqueChallenge cliqueChallenge = _0024oPD();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = cliqueChallenge.GetPassDictByMode(p2);
		if (passDictByMode != null && passDictByMode.TryGetValue(p1, out var value))
		{
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value);
			if (configDataCliqueChallengeLevelInfo != null)
			{
				num3 = configDataCliqueChallengeLevelInfo.Level;
			}
		}
		foreach (KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLevelInfo())
		{
			if (item.Value.CliqueType == p1 && CliqueChallengeHelper.GetModeByLevelType(item.Value.LevelType) == p2)
			{
				if (item.Value.Level <= num3)
				{
					num++;
				}
				num2++;
			}
		}
		return num >= num2;
	}

	public bool _0024ZPD(int p1, out int p2)
	{
		if (_0024OPD() + p1 > _0024pPD())
		{
			p2 = 12230;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024aqD(int p1)
	{
		m_cliqueChallenge.AddSweepTimes(p1);
	}

	public bool _0024AqD(int p1, out int p2)
	{
		if (_0024PPD() + p1 > _0024qPD())
		{
			p2 = 12234;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024bqD(int p1)
	{
		m_cliqueChallenge.AddCollectTimes(p1);
	}

	protected virtual void _0024BqD(int p1, int p2, List<CharSimpleInfo> p3, bool p4)
	{
	}

	private int _0024qQB()
	{
		int num = m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes);
		num = ((!m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_FuSangShu)) ? (num + ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount2)) : (num + ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount)));
		int val = _0024qPD() - m_cliqueChallenge.LeftCollectTimes;
		return Math.Max(0, Math.Min(num, val));
	}

	public bool _0024cqD(CliqueChallengeCliqueType p1, int p2, int p3)
	{
		if (m_compBattleBase._0024kKd() != BattleType.BattleType_CliqueChallengeNormal)
		{
			return false;
		}
		if (m_compBattleBase._0024KKd(0) != (int)p1)
		{
			return false;
		}
		int p4 = m_compBattleBase._0024KKd(1);
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p4);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return false;
		}
		if (configDataCliqueChallengeLevelInfo.Level < p2 || configDataCliqueChallengeLevelInfo.Level > p3)
		{
			return false;
		}
		return true;
	}

	public bool _0024CqD(CliqueChallengeCliqueType p1, int p2)
	{
		CliqueChallenge cliqueChallenge = m_dc._0024Ixe();
		if (cliqueChallenge == null)
		{
			return false;
		}
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = cliqueChallenge.GetPassDictByMode(CliqueChallengeMode.CliqueChallengeMode_Normal);
		if (passDictByMode == null)
		{
			return false;
		}
		int value = 0;
		if (!passDictByMode.TryGetValue(p1, out value))
		{
			return false;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return false;
		}
		return configDataCliqueChallengeLevelInfo.Level >= p2;
	}

	public bool _0024dqD(CliqueChallengeCliqueType p1, int p2)
	{
		CliqueChallenge cliqueChallenge = m_dc._0024Ixe();
		if (cliqueChallenge == null)
		{
			return false;
		}
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = cliqueChallenge.GetPassDictByMode(CliqueChallengeMode.CliqueChallengeMode_Challenge);
		if (passDictByMode == null)
		{
			return false;
		}
		int value = 0;
		if (!passDictByMode.TryGetValue(p1, out value))
		{
			return false;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return false;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p2);
		if (configDataCliqueChallengeLevelInfo2 == null)
		{
			return false;
		}
		return configDataCliqueChallengeLevelInfo.Level >= configDataCliqueChallengeLevelInfo2.Level;
	}

	private IEnumerable<BattleType> _0024DqD()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_CliqueChallengeNormal,
			BattleType.BattleType_CliqueChallengeChallenge
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DqD
		return this._0024DqD();
	}

	private bool _0024eqD(BattleType p1, out int p2)
	{
		if (p1 == BattleType.BattleType_CliqueChallengeNormal)
		{
			p2 = 0;
			return true;
		}
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eqD
		return this._0024eqD(p1, out p2);
	}

	private IEnumerable<int> _0024EqD(BattleType p1)
	{
		if (p1 == BattleType.BattleType_CliqueChallengeNormal)
		{
			CliqueChallengeCliqueType p2 = (CliqueChallengeCliqueType)m_compBattleBase._0024KKd(0);
			return _0024pQB(p2);
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EqD
		return this._0024EqD(p1);
	}

	private BattleBase _0024fqD(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fqD
		return this._0024fqD(p1, p2);
	}

	private void _0024FqD(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FqD
		this._0024FqD(p1);
	}

	private void _0024gqD(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gqD
		this._0024gqD(p1, out p2);
	}

	private BattleCamp _0024GqD(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GqD
		return this._0024GqD(p1);
	}

	private bool _0024hqD(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hqD
		return this._0024hqD(p1);
	}

	private bool _0024HqD(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HqD
		return this._0024HqD(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024iqD(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iqD
		this._0024iqD(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024IqD(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IqD
		this._0024IqD(p1, ref p2, ref p3, p4);
	}

	private void _0024jqD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jqD
		this._0024jqD(p1, p2, ref p3, ref p4);
	}

	private void _0024JqD(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		if (p3 == null)
		{
			return;
		}
		switch (p1)
		{
		case BattleType.BattleType_CliqueChallengeNormal:
		{
			List<int> list = m_compBackFlowBase._0024KiD(BackFlowBlessFunType.BackFlowBlessFunType_CliqueChallenge);
			if (list != null && list.Count > 0)
			{
				_0024OrB("GetBattleCustomizedAssists - backflow.bless:{0} supported", list);
				p3.AddRange(list);
			}
			CliqueChallengeCliqueType p6 = (CliqueChallengeCliqueType)m_compBattleBase._0024KKd(0);
			p3.AddRange(_0024PQB(p6));
			int p7 = m_compBattleBase._0024KKd(1);
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p7);
			if (configDataCliqueChallengeLevelInfo2 != null && configDataCliqueChallengeLevelInfo2.BattleAssistId > 0)
			{
				p3.Add(configDataCliqueChallengeLevelInfo2.BattleAssistId);
			}
			break;
		}
		case BattleType.BattleType_CliqueChallengeChallenge:
		{
			int p5 = m_compBattleBase._0024KKd(1);
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p5);
			if (configDataCliqueChallengeLevelInfo != null && configDataCliqueChallengeLevelInfo.BattleAssistId > 0)
			{
				p3.Add(configDataCliqueChallengeLevelInfo.BattleAssistId);
			}
			break;
		}
		}
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JqD
		this._0024JqD(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024kqD(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kqD
		return this._0024kqD(p1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.PlayerLevelUp };
	}

	public virtual void OnEvent(GameEvent p1)
	{
		if (p1.m_eventId == GameEventIdDefine.PlayerLevelUp && p1 is GameEventDefault gameEventDefault)
		{
			_0024QQB(gameEventDefault.m_p1);
		}
	}

	private void _0024QQB(int p1)
	{
		ConfigDataCliqueChallengeCollectLimitOpenInfo openLimitOfPlayerLevel = ConfigDataCliqueChallengeCollectLimitOpenInfo.GetOpenLimitOfPlayerLevel(p1);
		if (openLimitOfPlayerLevel != null)
		{
			_0024rQB(openLimitOfPlayerLevel);
		}
	}

	private void _0024rQB(ConfigDataCliqueChallengeCollectLimitOpenInfo p1)
	{
		DateTime p2 = m_compBasicCtxBase._0024PUd();
		foreach (CliqueChallengeCliqueType challengeId in p1.ChallengeIds)
		{
			DateTime dateTime = m_dc._0024mxe(challengeId, p2, p1.OpenHours, p1.ID);
			_0024OrB("[CliqueChallenge] add CliqueType:{0} enddate:{1} sourcefrom:{2}", challengeId, dateTime, p1.ID);
		}
	}

	private void _0024RQB(ILBOperationalActivityBase p1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
		{
			_0024TQB(configDataOperationalActivityInfo);
		}
	}

	private void _0024sQB(ILBOperationalActivityBase p1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = p1._0024Fke();
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
		{
			_0024SQB(configDataOperationalActivityInfo);
		}
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_JiangHuShouJi)
		{
			int num = _0024TPD();
			int num2 = m_cliqueChallenge.IncCollectTimesByActivity(num);
			_0024OrB("ActivityId:{0} Type:JiangHuShouJi LeftCollectTimes:{1} IncTimes:{2}", configDataOperationalActivityInfo.ID, num2, num);
		}
	}

	private void _0024SQB(ConfigDataOperationalActivityInfo p1)
	{
		if (p1 != null)
		{
			_0024tQB(p1.ID);
		}
	}

	private void _0024tQB(int p1)
	{
		if (!ConfigDataCliqueChallengeSMatchInfo.ActivityId2ContentDict.TryGetValue(p1, out var value))
		{
			return;
		}
		foreach (int racingTaskId in value.RacingTaskIds)
		{
			if (!m_compMissionBase._0024VYD(racingTaskId, out var _, out var p3, p4: false) && p3 != 4601)
			{
				_0024qrB("CreateSMatchRacingTasks mission:{0} Accept failed, err:{1}", racingTaskId, p3);
			}
		}
		_0024OrB("CreateSMatchRacingTasks");
	}

	private void _0024TQB(ConfigDataOperationalActivityInfo p1)
	{
		if (p1 != null)
		{
			_0024uQB(p1.ID);
		}
	}

	private void _0024uQB(int p1)
	{
		if (ConfigDataCliqueChallengeSMatchInfo.ActivityId2ContentDict.TryGetValue(p1, out var value))
		{
			_0024KqD(value);
			m_compMissionBase._0024LIe(MissionType.MissionType_CliqueChallengeSMatchRacing);
		}
	}

	protected virtual void _0024KqD(ConfigDataCliqueChallengeSMatchInfo p1)
	{
	}
}
