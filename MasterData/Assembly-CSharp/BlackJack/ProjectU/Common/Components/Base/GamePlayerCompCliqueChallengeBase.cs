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

	private IGamePlayerCompEventPipeBase _0024Khb;

	protected IOperateLog m_operateLog;

	protected Random m_random;

	protected CliqueChallenge m_cliqueChallenge;

	public GamePlayerCompCliqueChallengeBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compResourceBase != null)
		{
			m_compResourceBase.MonthCardValidEvent -= (int num2, bool flag) =>
			{
				if (!flag)
				{
					int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes, num2);
					int num3 = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes, num2);
					if (num != 0 || num3 != 0)
					{
						m_cliqueChallenge.OnDailyRefresh(num, num3);
					}
				}
			};
		}
		if (m_compFuncOpenBase != null)
		{
			m_compFuncOpenBase.EventGameFuncOpen -= (GameFunctionType gameFunctionType) =>
			{
				switch (gameFunctionType)
				{
				case GameFunctionType.GameFunctionType_CliqueChallenge:
					m_cliqueChallenge.ResetSweepAndCollectTimes(_0024xjD(), _0024yjD());
					break;
				case GameFunctionType.GameFunctionType_FuSangShu:
					m_cliqueChallenge.ResetCollectTimes(_0024yjD());
					break;
				}
			};
		}
		if (m_compBasicCtxBase != null)
		{
			m_compBasicCtxBase.EventOnDailyRefresh -= () =>
			{
				if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_CliqueChallenge))
				{
					int val = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeSweepTimesDailyRecoverCount) + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes);
					val = Math.Max(0, Math.Min(val, _0024xjD() - m_cliqueChallenge.LeftSweepTimes));
					int num = _0024MpB();
					m_cliqueChallenge.OnDailyRefresh(val, num);
				}
			};
		}
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024ECe();
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
			{
				_0024qpB(configDataOperationalActivityInfo);
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024ECe();
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
			{
				_0024ppB(configDataOperationalActivityInfo);
			}
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_JiangHuShouJi)
			{
				int num = _0024BJD();
				int num2 = m_cliqueChallenge.IncCollectTimesByActivity(num);
				_0024lPB("ActivityId:{0} Type:JiangHuShouJi LeftCollectTimes:{1} IncTimes:{2}", configDataOperationalActivityInfo.ID, num2, num);
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		IGamePlayerCompOwner gamePlayerCompOwner = _0024kPB();
		m_dc = gamePlayerCompOwner._0024wLd();
		m_compConditionBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compBasicCtxBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBagBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compResourceBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompResourceBase>("Resource");
		m_compEventDispatcherBase = _0024kPB()._0024ikD<IGamePlayerCompEventDispatcherBase>("EventDispatcher");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compBackFlowBase = _0024kPB()._0024ikD<IGamePlayerCompBackFlowBase>("BackFlow");
		m_compFaBaoBase = _0024kPB()._0024ikD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compMissionBase = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		_0024Khb = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_random = m_compBasicCtxBase._0024yDD();
		m_operateLog = gamePlayerCompOwner._0024jkD().GetOperateLog();
		m_cliqueChallenge = m_dc._0024Zpe();
		m_compResourceBase.MonthCardValidEvent += (int num2, bool flag) =>
		{
			if (!flag)
			{
				int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes, num2);
				int num3 = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes, num2);
				if (num != 0 || num3 != 0)
				{
					m_cliqueChallenge.OnDailyRefresh(num, num3);
				}
			}
		};
		m_compFuncOpenBase.EventGameFuncOpen += (GameFunctionType gameFunctionType) =>
		{
			switch (gameFunctionType)
			{
			case GameFunctionType.GameFunctionType_CliqueChallenge:
				m_cliqueChallenge.ResetSweepAndCollectTimes(_0024xjD(), _0024yjD());
				break;
			case GameFunctionType.GameFunctionType_FuSangShu:
				m_cliqueChallenge.ResetCollectTimes(_0024yjD());
				break;
			}
		};
		_0024Khb._0024ZMD(this);
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_CliqueChallenge))
			{
				int val = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeSweepTimesDailyRecoverCount) + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes);
				val = Math.Max(0, Math.Min(val, _0024xjD() - m_cliqueChallenge.LeftSweepTimes));
				int num = _0024MpB();
				m_cliqueChallenge.OnDailyRefresh(val, num);
			}
		};
		m_compBasicCtxBase.EventOnWeekRefresh += () =>
		{
			m_cliqueChallenge.ResetWeeklyLimitStatus();
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024ECe();
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
			{
				_0024qpB(configDataOperationalActivityInfo);
			}
		};
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024ECe();
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
			{
				_0024ppB(configDataOperationalActivityInfo);
			}
			if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_JiangHuShouJi)
			{
				int num = _0024BJD();
				int num2 = m_cliqueChallenge.IncCollectTimesByActivity(num);
				_0024lPB("ActivityId:{0} Type:JiangHuShouJi LeftCollectTimes:{1} IncTimes:{2}", configDataOperationalActivityInfo.ID, num2, num);
			}
		};
		return true;
	}

	public override string GetName()
	{
		return "CliqueChallenge";
	}

	protected void _0024cpB(int _1, bool _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		BattleType battleTypeByLevelType = CliqueChallengeHelper.GetBattleTypeByLevelType(configDataCliqueChallengeLevelInfo.LevelType);
		m_compBattleBase._0024Hfd(battleTypeByLevelType, (int)configDataCliqueChallengeLevelInfo.CliqueType, _1, _1 ? 1 : 0, configDataCliqueChallengeLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, battleTypeByLevelType, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024CpB(int _1, bool _1, bool _1, List<int> _1, int _1, List<int> _1)
	{
		if (_1)
		{
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
			if (_1)
			{
				string text = _1.ToString();
				m_compBasicCtxBase._0024deD(-configDataCliqueChallengeLevelInfo.EnergyCost, GameFunctionType.GameFunctionType_CliqueChallenge, _1: true, text);
				m_compBasicCtxBase._0024CeD(configDataCliqueChallengeLevelInfo.PlayerExp, GameFunctionType.GameFunctionType_CliqueChallenge, text);
				if (_1 != null)
				{
					foreach (int item in _1)
					{
						m_compCharacterBase._0024chD(item, configDataCliqueChallengeLevelInfo.CharExp, GameFunctionType.GameFunctionType_CliqueChallenge);
					}
				}
				m_cliqueChallenge.AfterFirstPass(CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType), configDataCliqueChallengeLevelInfo.CliqueType, _1);
			}
			if (_1 != null)
			{
				foreach (int item2 in _1)
				{
					m_compBattleBase._0024Ufd(item2);
				}
			}
			List<CharSimpleInfo> list = new List<CharSimpleInfo>();
			foreach (int item3 in _1)
			{
				IStaticActor staticActor = m_compCharacterBase._0024ahD(item3);
				if (staticActor != null)
				{
					list.Add(staticActor._0024OGD());
				}
			}
			bool flag = m_compFaBaoBase._0024PnD(configDataCliqueChallengeLevelInfo.BattleSceneId, out var _);
			int cliqueChallengeHighestScoreByCliqueType = m_cliqueChallenge.GetCliqueChallengeHighestScoreByCliqueType(configDataCliqueChallengeLevelInfo.CliqueType, flag);
			_0024JJD(_1, _1, list, flag);
			_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.CliqueChallengeVictory, _1, _1 ? 1 : 0, cliqueChallengeHighestScoreByCliqueType, flag ? 1 : 0));
			_0024KpB(configDataCliqueChallengeLevelInfo, _1);
		}
		m_compBattleBase._0024nfd();
	}

	protected void _0024dpB(CliqueChallengeEventInfo _1)
	{
		m_cliqueChallenge.AfterCompleteEvent(_1);
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1.LevelId);
		string text = ((_1.CharIds.Count == 0) ? "1" : "2");
		List<CliqueChallengeOperateLogHeroInfo> list = new List<CliqueChallengeOperateLogHeroInfo>();
		foreach (int charId in _1.CharIds)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(charId);
			if (staticActor != null)
			{
				list.Add(new CliqueChallengeOperateLogHeroInfo
				{
					HeroId = charId,
					HeroLevel = staticActor._0024fbC(),
					Star = staticActor._0024FbC()
				});
			}
		}
		m_operateLog.OutputCliqueChallengeEventOperateLog(configDataCliqueChallengeLevelInfo.EventId, text, m_cliqueChallenge.GetAllCompleteEventIds(), list, 0);
	}

	protected void _0024DpB(List<CliqueChallengeEventInfo> _1)
	{
		m_cliqueChallenge.AfterUpdateEvents(_1);
		int curWeekLeftEventEditTimes = m_cliqueChallenge.GetCurWeekLeftEventEditTimes();
		List<int> allCompleteEventIds = m_cliqueChallenge.GetAllCompleteEventIds();
		foreach (CliqueChallengeEventInfo item in _1)
		{
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item.LevelId);
			List<CliqueChallengeOperateLogHeroInfo> list = new List<CliqueChallengeOperateLogHeroInfo>();
			foreach (int charId in item.CharIds)
			{
				IStaticActor staticActor = m_compCharacterBase._0024ahD(charId);
				if (staticActor != null)
				{
					list.Add(new CliqueChallengeOperateLogHeroInfo
					{
						HeroId = charId,
						HeroLevel = staticActor._0024fbC(),
						Star = staticActor._0024FbC()
					});
				}
			}
			m_operateLog.OutputCliqueChallengeEventOperateLog(configDataCliqueChallengeLevelInfo.EventId, "3", allCompleteEventIds, list, curWeekLeftEventEditTimes);
		}
	}

	private bool _0024epB(int _1, List<int> _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + _1);
		int num = paramList.First();
		if (_1.Count < num)
		{
			_1 = 12216;
			return false;
		}
		List<IStaticActor> source = m_compCharacterBase._0024bhD(_1).ToList();
		CareerType career1 = (CareerType)paramList.get_Item(1);
		CareerType career2 = (CareerType)paramList.Last();
		int num2 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024mGd().Career == career1);
		int num3 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024mGd().Career == career2);
		int num4 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024IbC() == Rarity.Rarity_SSR);
		bool flag = num2 >= num;
		bool flag2 = num3 >= num;
		bool flag3 = num4 >= num;
		if (!((flag | flag2) & flag3))
		{
			_1 = 12216;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024EpB(int _1, List<int> _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + _1);
		int num = paramList.First();
		ActorGender needGender = (ActorGender)paramList.Last();
		if (Enumerable.Count(_1) < num)
		{
			_1 = 12216;
			return false;
		}
		if (m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor) => staticActor._0024mGd().Gender == needGender) < num)
		{
			_1 = 12229;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024fpB(int _1, List<int> _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + _1);
		int num = paramList.First();
		if (_1.Count < num)
		{
			_1 = 12216;
			return false;
		}
		List<IStaticActor> source = m_compCharacterBase._0024bhD(_1).ToList();
		CareerType career1 = (CareerType)paramList.get_Item(1);
		CareerType career2 = (CareerType)paramList.Last();
		int num2 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024mGd().Career == career1);
		int num3 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024mGd().Career == career2);
		if (num2 < num && num3 < num)
		{
			_1 = 12228;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024FpB(List<int> _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		if (paramList == null || paramList.Count != 3)
		{
			_1 = 12206;
			return false;
		}
		int num = paramList.get_Item(0);
		if (_1.Count < num)
		{
			_1 = 12216;
			return false;
		}
		List<IStaticActor> source = m_compCharacterBase._0024bhD(_1).ToList();
		CareerType career1 = (CareerType)paramList.get_Item(1);
		CareerType career2 = (CareerType)paramList.get_Item(2);
		int num2 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024mGd().Career == career1 && staticActor._0024IbC() == Rarity.Rarity_SSR);
		int num3 = Enumerable.Count(source, (IStaticActor staticActor) => staticActor._0024mGd().Career == career2 && staticActor._0024IbC() == Rarity.Rarity_SSR);
		if (num2 < num && num3 < num)
		{
			_1 = 12216;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024gpB(int _1, List<int> _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + _1);
		int num = paramList.First();
		if (_1.Count < num)
		{
			_1 = 12216;
			return false;
		}
		IEnumerable<IStaticActor> enumerable = m_compCharacterBase._0024bhD(_1.Distinct());
		int num2 = paramList.get_Item(1);
		int num3 = paramList.Last();
		int num4 = 0;
		foreach (IStaticActor item in enumerable)
		{
			bool flag = true;
			ConfigDataCharacterInfo configDataCharacterInfo = item._0024mGd();
			if (item._0024IbC() != Rarity.Rarity_SSR)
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
			_1 = 12228;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024GpB(int _1, List<int> _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 3, "completedConf.ParamList.Count != 3, 配置错误, 配置 id：" + _1);
		if (_1.Count == 0)
		{
			_1 = 12228;
			return false;
		}
		foreach (IStaticActor item in m_compCharacterBase._0024bhD(_1))
		{
			ConfigDataCharacterInfo configDataCharacterInfo = item._0024mGd();
			bool flag = paramList.First() == -1 || configDataCharacterInfo.Gender != (ActorGender)paramList.First();
			bool flag2 = paramList.get_Item(1) == -1 || configDataCharacterInfo.ActorSign != (ActorSign)paramList.get_Item(1);
			bool flag3 = paramList.Last() == -1 || configDataCharacterInfo.Career != (CareerType)paramList.Last();
			if (!(flag & flag3 & flag2))
			{
				_1 = 12218;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024hpB(int _1, List<int> _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + _1);
		int num = paramList.First();
		int rarityType = paramList.Last();
		if (_1.Count < num)
		{
			_1 = 12216;
			return false;
		}
		if (m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor) => staticActor._0024IbC() == (Rarity)rarityType) < num)
		{
			_1 = 12218;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024HpB(List<int> _1, int _1, out int _1, ConfigDataCliqueChallengeEventCompleteInfo _1)
	{
		RepeatedField<int> paramList = _1.ParamList;
		Debug.Assert(paramList.Count == 2, "completedConf.ParamList.Count != 2, 配置错误, 配置 id：" + _1);
		int num = paramList.First();
		ActorSign genusType = (ActorSign)paramList.Last();
		if (_1.Count < num)
		{
			_1 = 12216;
			return false;
		}
		if (m_compCharacterBase._0024bhD(_1).Count((IStaticActor staticActor) => staticActor._0024mGd().ActorSign == genusType) < num)
		{
			_1 = 12217;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected virtual void _0024ojD()
	{
		if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_CliqueChallenge))
		{
			int val = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeSweepTimesDailyRecoverCount) + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes);
			val = Math.Max(0, Math.Min(val, _0024xjD() - m_cliqueChallenge.LeftSweepTimes));
			int num = _0024MpB();
			m_cliqueChallenge.OnDailyRefresh(val, num);
		}
	}

	protected virtual void _0024OjD()
	{
		m_cliqueChallenge.ResetWeeklyLimitStatus();
	}

	protected void _0024ipB(GameFunctionType _1)
	{
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_CliqueChallenge:
			m_cliqueChallenge.ResetSweepAndCollectTimes(_0024xjD(), _0024yjD());
			break;
		case GameFunctionType.GameFunctionType_FuSangShu:
			m_cliqueChallenge.ResetCollectTimes(_0024yjD());
			break;
		}
	}

	protected void _0024IpB(int _1, bool _1)
	{
		if (!_1)
		{
			int num = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes, _1);
			int num2 = m_compResourceBase._0024AEe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes, _1);
			if (num != 0 || num2 != 0)
			{
				m_cliqueChallenge.OnDailyRefresh(num, num2);
			}
		}
	}

	public bool _0024pjD(int _1, int _1, out int _1)
	{
		if (!Enum.IsDefined(typeof(CliqueChallengeCliqueType), _1))
		{
			_1 = -41;
			return false;
		}
		if (m_cliqueChallenge.GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)_1) == null)
		{
			_1 = 12203;
			return false;
		}
		if (!m_compBasicCtxBase._0024bDD(m_cliqueChallenge.GetSweepNormalLevelNeedEnergy(_1)))
		{
			_1 = 2005;
			return false;
		}
		if (!m_cliqueChallenge.IsNormalSweepMaterialContainerIdxValid(_1, _1))
		{
			_1 = -41;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1) == null)
		{
			_1 = 3101;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024PjD(List<CliqueChallengeCliqueType> _1, int _1, out int _1)
	{
		if (_1 == null || _1.Count == 0 || _1.Count > 2)
		{
			_1 = -33;
			return false;
		}
		if (s_challengeBinds.ContainsKey(_1.get_Item(0)))
		{
			if (_1.Count != 2)
			{
				_1 = -33;
				return false;
			}
			if (!s_challengeBinds.TryGetValue(_1.get_Item(0), out var value) || value != _1.get_Item(1))
			{
				_1 = -33;
				return false;
			}
		}
		else if (_1.Count != 1)
		{
			_1 = -33;
			return false;
		}
		int num = 0;
		bool flag = false;
		for (int i = 0; i < _1.Count; i++)
		{
			CliqueChallengeCliqueType cliqueChallengeCliqueType = _1.get_Item(i);
			if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo((int)cliqueChallengeCliqueType) == null)
			{
				_1 = 3101;
				return false;
			}
			ConfigDataCliqueChallengeLevelInfo currentLevelConfInfoByCliqueType = m_cliqueChallenge.GetCurrentLevelConfInfoByCliqueType(cliqueChallengeCliqueType);
			if (currentLevelConfInfoByCliqueType != null)
			{
				flag = true;
				if (num == 0)
				{
					num += currentLevelConfInfoByCliqueType.SweepEnergyCost;
				}
				if (_1 < 0 || _1 >= currentLevelConfInfoByCliqueType.CollectDropList.Count)
				{
					_1 = 12232;
					return false;
				}
				if (!m_compConditionBase._0024kkD(currentLevelConfInfoByCliqueType.UnlockCond, out _1))
				{
					return false;
				}
			}
		}
		if (!flag)
		{
			_1 = 12235;
			return false;
		}
		if (!m_compBasicCtxBase._0024bDD(num))
		{
			_1 = 2005;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024qjD(out int _1)
	{
		ConfigDataCliqueChallengeLinBaoMatCollectInfo value = ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLinBaoMatCollectInfo().FirstOrDefault().Value;
		if (!m_compConditionBase._0024kkD(value.Conditions, out _1))
		{
			return false;
		}
		if (value.SweepEnergyCost > 0 && !m_compBasicCtxBase._0024bDD(value.SweepEnergyCost))
		{
			_1 = 2005;
			return false;
		}
		return true;
	}

	public void _0024jpB()
	{
		ConfigDataCliqueChallengeLinBaoMatCollectInfo value = ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLinBaoMatCollectInfo().FirstOrDefault().Value;
		int sweepEnergyCost = value.SweepEnergyCost;
		if (sweepEnergyCost > 0)
		{
			m_compBasicCtxBase._0024deD(-sweepEnergyCost, GameFunctionType.GameFunctionType_CliqueChallenge);
		}
		if (value.SweepPlayerExp > 0)
		{
			m_compBasicCtxBase._0024CeD(value.SweepPlayerExp, GameFunctionType.GameFunctionType_CliqueChallenge);
		}
		m_cliqueChallenge.AfterCollect(value.IsAccumulateTimes);
	}

	public virtual void _0024oqd(int _1, int _1, out bool _1, out List<BagItem> _1)
	{
		_1 = false;
		_1 = new List<BagItem>();
		_0024lPB("门派挑战扫荡, cliqueType: {0}, materialContainerIndex: {1}, 完成后剩余次数:{2}", _1, _1, _0024WjD() - 1);
		m_compBasicCtxBase._0024deD(-m_cliqueChallenge.GetSweepNormalLevelNeedEnergy(_1), GameFunctionType.GameFunctionType_CliqueChallenge);
		ConfigDataCliqueChallengeLevelInfo currentLevelConfInfoByCliqueType = m_cliqueChallenge.GetCurrentLevelConfInfoByCliqueType((CliqueChallengeCliqueType)_1);
		m_compBasicCtxBase._0024CeD(currentLevelConfInfoByCliqueType.SweepPlayerExp, GameFunctionType.GameFunctionType_CliqueChallenge);
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.CliqueChallengeSweepFinished, _1, _1));
	}

	public void _0024JpB(List<CliqueChallengeCliqueType> _1, int _1)
	{
		if (_1 == null || _1.Count > 2)
		{
			return;
		}
		bool flag = false;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < _1.Count; i++)
		{
			CliqueChallengeCliqueType cliqueChallengeCliqueType = _1.get_Item(i);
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
					flag = true;
				}
				_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.CliqueChallengeCollectFinished, (int)cliqueChallengeCliqueType, _1));
				_0024lPB("CliqueChallengeCollect cliqueType={0} materialContainerIndex={1} leftCollectTimes={2}", cliqueChallengeCliqueType, _1, _0024XjD());
			}
		}
		m_compBasicCtxBase._0024deD(-num, GameFunctionType.GameFunctionType_CliqueChallenge);
		m_compBasicCtxBase._0024CeD(num2, GameFunctionType.GameFunctionType_CliqueChallenge);
		m_cliqueChallenge.AfterCollect(flag);
	}

	public int _0024QjD(CliqueChallengeCliqueType _1, bool _1)
	{
		return m_cliqueChallenge.GetCliqueChallengeHighestScoreByCliqueType(_1, _1);
	}

	public bool _0024rjD(int _1, List<int> _1, out int _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			_1 = 12203;
			return false;
		}
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(configDataCliqueChallengeLevelInfo.EventId);
		if (configDataCliqueChallengeEventInfo == null)
		{
			_1 = 3101;
			return false;
		}
		foreach (int completeCond in configDataCliqueChallengeEventInfo.CompleteCondList)
		{
			if (!_0024RjD(completeCond, _1, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024RjD(int _1, List<int> _1, out int _1)
	{
		ConfigDataCliqueChallengeEventCompleteInfo configDataCliqueChallengeEventCompleteInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventCompleteInfo(_1);
		if (configDataCliqueChallengeEventCompleteInfo == null)
		{
			_1 = int.MinValue;
			return false;
		}
		_1 = 0;
		switch (configDataCliqueChallengeEventCompleteInfo.CompleteType)
		{
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndGenus:
			return _0024HpB(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndRarity:
			return _0024hpB(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterNotGenderAndCareerAndGenus:
			return _0024GpB(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_SSRCharacterCountAndCareerAndGenus:
			return _0024gpB(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndCareer1OrCareer2:
			return _0024fpB(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_CharacterCountAndGender:
			return _0024EpB(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_SSRCharacterCountAndCareer1OrCareer2:
			return _0024epB(_1, _1, out _1, configDataCliqueChallengeEventCompleteInfo);
		case CliqueChallengeEventCompleteType.CliqueChallengeEventCompleteType_SSRCareer1OrSSRCareer2CharacterCount:
			return _0024FpB(_1, out _1, configDataCliqueChallengeEventCompleteInfo);
		default:
			_1 = 12214;
			return false;
		}
	}

	public bool _0024sjD(int _1, out int _1, out bool _1)
	{
		_1 = false;
		_1 = 0;
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			_1 = 12203;
			return false;
		}
		if (m_compBasicCtxBase._0024Jpd() < configDataCliqueChallengeLevelInfo.StartTime)
		{
			_1 = 12233;
			return false;
		}
		if (configDataCliqueChallengeLevelInfo.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_NormalBattle && configDataCliqueChallengeLevelInfo.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle)
		{
			_1 = 12204;
			return false;
		}
		if (!m_cliqueChallenge.IsLevelValid(_1, out _1))
		{
			_1 = 12205;
			return false;
		}
		CliqueChallengeMode modeByLevelType = CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType);
		if (_1)
		{
			if (!m_compConditionBase._0024kkD(configDataCliqueChallengeLevelInfo.UnlockCond, out _1))
			{
				return false;
			}
			if (!m_compBasicCtxBase._0024bDD(configDataCliqueChallengeLevelInfo.EnergyCost))
			{
				_1 = 2005;
				return false;
			}
			if (m_compBagBase._0024tcD())
			{
				_1 = 3001;
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		if (modeByLevelType == CliqueChallengeMode.CliqueChallengeMode_Challenge)
		{
			if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_CliqueChallengeHard, out _1))
			{
				return false;
			}
			if (!m_cliqueChallenge.IsUnlockChallengeMode(configDataCliqueChallengeLevelInfo.CliqueType))
			{
				_1 = 12225;
				return false;
			}
		}
		return true;
	}

	public bool _0024SjD(CliqueChallengeEventInfo _1, out int _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1.LevelId);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			_1 = 12203;
			return false;
		}
		if (_1.CliqueType != configDataCliqueChallengeLevelInfo.CliqueType)
		{
			_1 = 12210;
			return false;
		}
		if (!m_cliqueChallenge.IsLevelValid(_1.LevelId, out var _2) || !_2)
		{
			_1 = 12205;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataCliqueChallengeLevelInfo.UnlockCond, out _1))
		{
			return false;
		}
		if (configDataCliqueChallengeLevelInfo.LevelType != CliqueChallengeLevelType.CliqueChallengeLevelType_NormalEvent)
		{
			_1 = 12208;
			return false;
		}
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(configDataCliqueChallengeLevelInfo.EventId);
		if (_1.CharIds.Count > configDataCliqueChallengeEventInfo.FormationCount)
		{
			_1 = 12223;
			return false;
		}
		if (!m_cliqueChallenge.CheckCharIdsValid(_1.CliqueType, _1.CharIds))
		{
			_1 = 12209;
			return false;
		}
		if (_1.IsComplete != _0024rjD(_1.LevelId, _1.CharIds, out var _3))
		{
			DebugUtility._0024Odb("CliqueChallenge event is complete not match client={0} server={1} errCode={2}", _1.IsComplete, !_1.IsComplete, _3);
			_1 = 12226;
			return false;
		}
		return true;
	}

	public bool _0024tjD(List<CliqueChallengeEventInfo> _1, out int _1)
	{
		_1 = 0;
		if (m_cliqueChallenge.GetCurWeekLeftEventEditTimes() <= 0)
		{
			_1 = 12215;
			return false;
		}
		if (_1.Count > 0)
		{
			CliqueChallengeCliqueType cliqueType = _1.get_Item(0).CliqueType;
			ConfigDataCliqueChallengeLevelInfo curLevelInfo = m_cliqueChallenge.GetCurLevelInfo(cliqueType, CliqueChallengeMode.CliqueChallengeMode_Normal);
			if (curLevelInfo == null)
			{
				_1 = 12211;
				return false;
			}
			HashSet<int> hashSet = new HashSet<int>();
			foreach (CliqueChallengeEventInfo item in _1)
			{
				hashSet.Add(item.LevelId);
			}
			HashSet<int> occupiedCharIds = m_cliqueChallenge.GetOccupiedCharIds(cliqueType, hashSet);
			foreach (CliqueChallengeEventInfo item2 in _1)
			{
				if (item2.LevelId > curLevelInfo.ID)
				{
					_1 = 12212;
					return false;
				}
				ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item2.LevelId);
				if (configDataCliqueChallengeLevelInfo == null)
				{
					_1 = 12203;
					return false;
				}
				if (configDataCliqueChallengeLevelInfo.CliqueType != cliqueType)
				{
					_1 = 12210;
					return false;
				}
				ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(configDataCliqueChallengeLevelInfo.EventId);
				if (item2.CharIds.Count > configDataCliqueChallengeEventInfo.FormationCount)
				{
					_1 = 12223;
					return false;
				}
				if (item2.IsComplete != _0024rjD(item2.LevelId, item2.CharIds, out var _2))
				{
					DebugUtility._0024Odb("CliqueChallenge event is complete not match client={0} server={1} errCode={2}", item2.IsComplete, !item2.IsComplete, _2);
					_1 = 12226;
					return false;
				}
				foreach (int charId in item2.CharIds)
				{
					if (occupiedCharIds.Contains(charId))
					{
						_1 = 12209;
						return false;
					}
					occupiedCharIds.Add(charId);
				}
			}
		}
		return true;
	}

	public int _0024TjD(int _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return 0;
		}
		if (!m_cliqueChallenge.LevelId2Events.TryGetValue(_1, out var value))
		{
			return 0;
		}
		_0024VjD(_1);
		if (!value.IsComplete)
		{
			return 0;
		}
		int starCount = 0;
		foreach (int charId in value.CharIds)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(charId);
			if (staticActor._0024IbC() == Rarity.Rarity_SSR)
			{
				starCount += staticActor._0024FbC();
			}
		}
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(configDataCliqueChallengeLevelInfo.EventId);
		return ConfigDataLoader.Instance.GetCliqueChallengeAscSortedStarBonusInfosByGroupId(configDataCliqueChallengeEventInfo.StarGroupId).Last((ConfigDataCliqueChallengeStarBonusInfo configDataCliqueChallengeStarBonusInfo) => starCount >= configDataCliqueChallengeStarBonusInfo.StarCount).BattleAssistId;
	}

	public bool _0024ujD(int _1, IList<int> _1, out int _1)
	{
		CliqueChallengeEventInfo cliqueChallengeEventInfo = m_cliqueChallenge.GetCliqueChallengeEventInfo(_1);
		if (cliqueChallengeEventInfo == null)
		{
			_1 = 12219;
			return false;
		}
		_0024VjD(_1);
		if (!cliqueChallengeEventInfo.IsComplete)
		{
			_1 = 12220;
			return false;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		Debug.Assert(configDataCliqueChallengeLevelInfo != null, "levelInfo is null, levelId = " + _1);
		int eventId = configDataCliqueChallengeLevelInfo.EventId;
		ConfigDataCliqueChallengeEventInfo configDataCliqueChallengeEventInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(eventId);
		Debug.Assert(configDataCliqueChallengeEventInfo != null, "evenConf is null, eventId = " + eventId);
		int starCount = ConfigDataLoader.Instance.GetCliqueChallengeAscSortedStarBonusInfosByGroupId(configDataCliqueChallengeEventInfo.StarGroupId).First().StarCount;
		List<IStaticActor> list = new List<IStaticActor>();
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(item);
			if (staticActor == null)
			{
				_1 = 4145;
				return false;
			}
			list.Add(staticActor);
		}
		if (list.Sum((IStaticActor staticActor2) => staticActor2._0024FbC()) < starCount)
		{
			_1 = 12221;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024UjD(int _1, IList<int> _1)
	{
		if (m_cliqueChallenge.GetCliqueChallengeEventInfo(_1) == null)
		{
			return 0;
		}
		int eventId = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1).EventId;
		int starGroupId = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(eventId).StarGroupId;
		IEnumerable<IStaticActor> source = m_compCharacterBase._0024bhD(_1);
		int charStarCount = source.Sum((IStaticActor staticActor) => staticActor._0024FbC());
		return ConfigDataLoader.Instance.GetCliqueChallengeAscSortedStarBonusInfosByGroupId(starGroupId).Last((ConfigDataCliqueChallengeStarBonusInfo configDataCliqueChallengeStarBonusInfo) => charStarCount >= configDataCliqueChallengeStarBonusInfo.StarCount).BattleAssistId;
	}

	public void _0024vjD()
	{
		bool flag = false;
		foreach (CliqueChallengeEventInfo value in m_cliqueChallenge.LevelId2Events.Values)
		{
			if (value != null)
			{
				bool flag2 = _0024rjD(value.LevelId, value.CharIds, out var _);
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

	public void _0024VjD(int _1)
	{
		if (m_cliqueChallenge.LevelId2Events.TryGetValue(_1, out var value) && value != null)
		{
			bool flag = _0024rjD(value.LevelId, value.CharIds, out var _);
			if (value.IsComplete != flag)
			{
				value.IsComplete = flag;
				m_cliqueChallenge.SetDirty();
			}
		}
	}

	public ICliqueChallenge _0024wjD()
	{
		return m_cliqueChallenge;
	}

	public int _0024WjD()
	{
		return 1;
	}

	public int _0024xjD()
	{
		return 10;
	}

	public int _0024XjD()
	{
		return 1;
	}

	public int _0024yjD()
	{
		return 10;
	}

	protected int _0024kpB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return 0;
		}
		return iLBOperationalActivityBase._0024dCe();
	}

	protected void _0024KpB(ConfigDataCliqueChallengeLevelInfo _1, int _1)
	{
		if (_1 != null && _1 > 0 && _1.LevelType == CliqueChallengeLevelType.CliqueChallengeLevelType_ChallengeBattle)
		{
			ConfigDataCliqueChallengeSMatchInfo configDataCliqueChallengeSMatchInfo = _0024YjD();
			if (configDataCliqueChallengeSMatchInfo != null && configDataCliqueChallengeSMatchInfo.RacingCliqueType == _1.CliqueType && configDataCliqueChallengeSMatchInfo.RacingLevelIds.Contains(_1.ID))
			{
				m_dc._0024aPe(configDataCliqueChallengeSMatchInfo.ActivityId, _1: true);
				int num = _0024zjD(_1.CliqueType);
				int num2 = _0024ZjD(_1.CliqueType, _1.ID);
				m_dc._0024APe(configDataCliqueChallengeSMatchInfo.ActivityId, _1.ID, _1);
				m_dc._0024bPe(configDataCliqueChallengeSMatchInfo.ActivityId, configDataCliqueChallengeSMatchInfo.RacingLevelIds, m_compBasicCtxBase._0024Jpd());
				_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.CliqueChallengeVictorySMatch, configDataCliqueChallengeSMatchInfo.ID, (int)_1.CliqueType, _1.ID, num, num2));
			}
		}
	}

	public ConfigDataCliqueChallengeSMatchInfo _0024YjD()
	{
		int num = _0024kpB();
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

	public int _0024zjD(CliqueChallengeCliqueType _1)
	{
		ConfigDataCliqueChallengeSMatchInfo configDataCliqueChallengeSMatchInfo = _0024YjD();
		if (configDataCliqueChallengeSMatchInfo == null || configDataCliqueChallengeSMatchInfo.RacingCliqueType != _1)
		{
			return 0;
		}
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = m_dc._0024aPe(configDataCliqueChallengeSMatchInfo.ActivityId, _1: false);
		if (cliqueChallengeSparringMatchInfo == null || !cliqueChallengeSparringMatchInfo.IsRacingPass())
		{
			return 0;
		}
		return Enumerable.Count(cliqueChallengeSparringMatchInfo.RacingFastPassInfo);
	}

	public int _0024ZjD(CliqueChallengeCliqueType _1, int _1)
	{
		ConfigDataCliqueChallengeSMatchInfo configDataCliqueChallengeSMatchInfo = _0024YjD();
		if (configDataCliqueChallengeSMatchInfo == null || configDataCliqueChallengeSMatchInfo.RacingCliqueType != _1)
		{
			return 0;
		}
		CliqueChallengeSparringMatchInfo cliqueChallengeSparringMatchInfo = m_dc._0024aPe(configDataCliqueChallengeSMatchInfo.ActivityId, _1: false);
		if (cliqueChallengeSparringMatchInfo == null)
		{
			return 0;
		}
		int value = 0;
		if (cliqueChallengeSparringMatchInfo.RacingFastPassInfo.TryGetValue(_1, out value))
		{
			return 99999 - value;
		}
		return value;
	}

	public bool _0024aJD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataCliqueChallengeSMatchInfo configDataCliqueChallengeSMatchInfo = _0024YjD();
		if (configDataCliqueChallengeSMatchInfo == null)
		{
			_1 = 12236;
			return false;
		}
		if (configDataCliqueChallengeSMatchInfo.RacingCliqueType != (CliqueChallengeCliqueType)_1)
		{
			_1 = -33;
			return false;
		}
		if (_1 < 1 || _1 > configDataCliqueChallengeSMatchInfo.RacingRewards.Count)
		{
			_1 = -33;
			return false;
		}
		if (m_dc._0024aPe(configDataCliqueChallengeSMatchInfo.ActivityId, _1: true).RacingRewardIndex >= _1)
		{
			_1 = 12237;
			return false;
		}
		if (configDataCliqueChallengeSMatchInfo.RacingRewards.get_Item(_1 - 1).UserNum > _1)
		{
			_1 = 12238;
			return false;
		}
		return true;
	}

	protected int _0024lpB()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchChallenge);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return 0;
		}
		return iLBOperationalActivityBase._0024dCe();
	}

	public List<ConfigDataCliqueChallengeSMatchChallengeInfo> _0024AJD()
	{
		List<ConfigDataCliqueChallengeSMatchChallengeInfo> list = new List<ConfigDataCliqueChallengeSMatchChallengeInfo>();
		int num = _0024lpB();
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

	public bool _0024bJD(int _1, int _1, out int _1)
	{
		_1 = 0;
		List<ConfigDataCliqueChallengeSMatchChallengeInfo> list = _0024AJD();
		if (list.Count == 0)
		{
			_1 = 12242;
			return false;
		}
		ConfigDataCliqueChallengeSMatchChallengeInfo configDataCliqueChallengeSMatchChallengeInfo = list.Find((ConfigDataCliqueChallengeSMatchChallengeInfo configDataCliqueChallengeSMatchChallengeInfo2) => configDataCliqueChallengeSMatchChallengeInfo2.ID == _1);
		if (configDataCliqueChallengeSMatchChallengeInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (_1 < 1 || _1 > configDataCliqueChallengeSMatchChallengeInfo.ChallengeRewards.Count)
		{
			_1 = -33;
			return false;
		}
		DateTime dateTime = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_CliqueChallengeSMatchChallenge)._0024FCe();
		DateTime dateTime2 = m_compBasicCtxBase._0024Jpd();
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
			_1 = 12241;
			return false;
		}
		if (dateTime4 != DateTime.MinValue && dateTime2 > dateTime4)
		{
			_1 = 12241;
			return false;
		}
		CliqueChallengeSMatchChallengeInfo cliqueChallengeSMatchChallengeInfo = m_dc._0024cPe(configDataCliqueChallengeSMatchChallengeInfo.ActivityId, _1: true);
		if (cliqueChallengeSMatchChallengeInfo.ChallengeRewards.ContainsKey(_1) && cliqueChallengeSMatchChallengeInfo.ChallengeRewards.get_Item(_1) >= _1)
		{
			_1 = 12240;
			return false;
		}
		int num = 0;
		foreach (int challengeAchievementId in configDataCliqueChallengeSMatchChallengeInfo.ChallengeAchievementIds)
		{
			if (m_compBattleBase._0024ufd(challengeAchievementId))
			{
				num++;
			}
		}
		if (configDataCliqueChallengeSMatchChallengeInfo.ChallengeRewards.get_Item(_1 - 1).AchievementNum > num)
		{
			_1 = 12239;
			return false;
		}
		return true;
	}

	public int _0024BJD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_JiangHuShouJi);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return 0;
		}
		RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024ECe().OperationalActivityParms;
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

	public bool _0024cJD(CliqueChallengeCliqueType _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024FTD(OperationalActivityType.OperationalActivityType_JiangHuShouJi);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return false;
		}
		RepeatedField<ActivityParam> operationalActivityParms = iLBOperationalActivityBase._0024ECe().OperationalActivityParms;
		if (operationalActivityParms == null || operationalActivityParms.Count != 1)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCollectActivityExtInfo(operationalActivityParms.get_Item(0).P1)?.ChallengeIds.Contains(_1) ?? false;
	}

	public bool _0024CJD(CliqueChallengeCliqueType _1)
	{
		return m_dc._0024DPe(_1)?.IsValid(m_compBasicCtxBase._0024Jpd()) ?? false;
	}

	private List<int> _0024LpB(CliqueChallengeCliqueType _1)
	{
		return m_cliqueChallenge.GetCliqueChallengeBannedCharIds(_1);
	}

	private List<int> _0024mpB(CliqueChallengeCliqueType _1)
	{
		_0024vjD();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, CliqueChallengeEventInfo> levelId2Event in m_cliqueChallenge.LevelId2Events)
		{
			CliqueChallengeEventInfo value = levelId2Event.Value;
			if (value == null || value.CliqueType != _1)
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
			int num = m_compCharacterBase._0024bhD(value.CharIds).Sum((IStaticActor staticActor) => staticActor._0024FbC());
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

	public void _0024dJD(int _1)
	{
		m_cliqueChallenge.GmSetCollectTimes(_1);
	}

	public void _0024DJD(int _1)
	{
		m_cliqueChallenge.GmSetSweepTimes(_1);
	}

	public void _0024eJD(int _1)
	{
		m_cliqueChallenge.GmUnlockAllEventLevels(_1);
	}

	public void _0024EJD(int _1)
	{
		m_cliqueChallenge.GmUnlockChallengeLevel(_1);
	}

	public void _0024fJD(int _1)
	{
		m_cliqueChallenge.GmSetAccumulateSweepTimes(_1);
	}

	public void _0024FJD(int _1)
	{
		m_cliqueChallenge.GmSetAccumulateCollectTimes(_1);
	}

	public void _0024gJD(CliqueChallengeMode _1, CliqueChallengeCliqueType _1, int _1)
	{
		m_cliqueChallenge.GmSetLevel(_1, _1, _1);
	}

	public void _0024GJD(int _1)
	{
		m_cliqueChallenge.GmSetEventEditTimes(_1);
	}

	public bool _0024hJD(CliqueChallengeCliqueType _1, CliqueChallengeMode _1)
	{
		ICliqueChallenge cliqueChallenge = _0024wjD();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode = cliqueChallenge.GetPassDictByMode(_1);
		if (passDictByMode != null && passDictByMode.TryGetValue(_1, out var value))
		{
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value);
			if (configDataCliqueChallengeLevelInfo != null)
			{
				num3 = configDataCliqueChallengeLevelInfo.Level;
			}
		}
		foreach (KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLevelInfo())
		{
			if (item.Value.CliqueType == _1 && CliqueChallengeHelper.GetModeByLevelType(item.Value.LevelType) == _1)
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

	public bool _0024HJD(int _1, out int _1)
	{
		if (_0024WjD() + _1 > _0024xjD())
		{
			_1 = 12230;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024iJD(int _1)
	{
		m_cliqueChallenge.AddSweepTimes(_1);
	}

	public bool _0024IJD(int _1, out int _1)
	{
		if (_0024XjD() + _1 > _0024yjD())
		{
			_1 = 12234;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024jJD(int _1)
	{
		m_cliqueChallenge.AddCollectTimes(_1);
	}

	protected virtual void _0024JJD(int _1, int _1, List<CharSimpleInfo> _1, bool _1)
	{
	}

	private int _0024MpB()
	{
		int num = m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes);
		num = ((!m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_FuSangShu)) ? (num + ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount2)) : (num + ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount)));
		int val = _0024yjD() - m_cliqueChallenge.LeftCollectTimes;
		return Math.Max(0, Math.Min(num, val));
	}

	public bool _0024kJD(CliqueChallengeCliqueType _1, int _1, int _1)
	{
		if (m_compBattleBase._0024gfd() != BattleType.BattleType_CliqueChallengeNormal)
		{
			return false;
		}
		if (m_compBattleBase._0024Gfd(0) != (int)_1)
		{
			return false;
		}
		int num = m_compBattleBase._0024Gfd(1);
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(num);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return false;
		}
		if (configDataCliqueChallengeLevelInfo.Level < _1 || configDataCliqueChallengeLevelInfo.Level > _1)
		{
			return false;
		}
		return true;
	}

	public bool _0024KJD(CliqueChallengeCliqueType _1, int _1)
	{
		CliqueChallenge cliqueChallenge = m_dc._0024Zpe();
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
		if (!passDictByMode.TryGetValue(_1, out value))
		{
			return false;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return false;
		}
		return configDataCliqueChallengeLevelInfo.Level >= _1;
	}

	public bool _0024lJD(CliqueChallengeCliqueType _1, int _1)
	{
		CliqueChallenge cliqueChallenge = m_dc._0024Zpe();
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
		if (!passDictByMode.TryGetValue(_1, out value))
		{
			return false;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return false;
		}
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo2 == null)
		{
			return false;
		}
		return configDataCliqueChallengeLevelInfo.Level >= configDataCliqueChallengeLevelInfo2.Level;
	}

	private IEnumerable<BattleType> _0024LJD()
	{
		return new List<BattleType>
		{
			BattleType.BattleType_CliqueChallengeNormal,
			BattleType.BattleType_CliqueChallengeChallenge
		};
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LJD
		return this._0024LJD();
	}

	private bool _0024mJD(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_CliqueChallengeNormal)
		{
			_1 = 0;
			return true;
		}
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mJD
		return this._0024mJD(_1, out _1);
	}

	private IEnumerable<int> _0024MJD(BattleType _1)
	{
		if (_1 == BattleType.BattleType_CliqueChallengeNormal)
		{
			CliqueChallengeCliqueType cliqueChallengeCliqueType = (CliqueChallengeCliqueType)m_compBattleBase._0024Gfd(0);
			return _0024LpB(cliqueChallengeCliqueType);
		}
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MJD
		return this._0024MJD(_1);
	}

	private BattleBase _0024nJD(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nJD
		return this._0024nJD(_1, _1);
	}

	private void _0024NJD(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NJD
		this._0024NJD(_1);
	}

	private void _0024oJD(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oJD
		this._0024oJD(_1, out _1);
	}

	private BattleCamp _0024OJD(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OJD
		return this._0024OJD(_1);
	}

	private bool _0024pJD(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pJD
		return this._0024pJD(_1);
	}

	private bool _0024PJD(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PJD
		return this._0024PJD(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024qJD(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qJD
		this._0024qJD(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024QJD(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QJD
		this._0024QJD(_1, ref _1, ref _1, _1);
	}

	private void _0024rJD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rJD
		this._0024rJD(_1, _1, ref _1, ref _1);
	}

	private void _0024RJD(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		switch (_1)
		{
		case BattleType.BattleType_CliqueChallengeNormal:
		{
			List<int> list = m_compBackFlowBase._0024kcD(BackFlowBlessFunType.BackFlowBlessFunType_CliqueChallenge);
			if (list != null && list.Count > 0)
			{
				_0024lPB("GetBattleCustomizedAssists - backflow.bless:{0} supported", list);
				_1.AddRange(list);
			}
			CliqueChallengeCliqueType cliqueChallengeCliqueType = (CliqueChallengeCliqueType)m_compBattleBase._0024Gfd(0);
			_1.AddRange(_0024mpB(cliqueChallengeCliqueType));
			int num2 = m_compBattleBase._0024Gfd(1);
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(num2);
			if (configDataCliqueChallengeLevelInfo2 != null && configDataCliqueChallengeLevelInfo2.BattleAssistId > 0)
			{
				_1.Add(configDataCliqueChallengeLevelInfo2.BattleAssistId);
			}
			break;
		}
		case BattleType.BattleType_CliqueChallengeChallenge:
		{
			int num = m_compBattleBase._0024Gfd(1);
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(num);
			if (configDataCliqueChallengeLevelInfo != null && configDataCliqueChallengeLevelInfo.BattleAssistId > 0)
			{
				_1.Add(configDataCliqueChallengeLevelInfo.BattleAssistId);
			}
			break;
		}
		}
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RJD
		this._0024RJD(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024sJD(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sJD
		return this._0024sJD(_1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.PlayerLevelUp };
	}

	public virtual void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId == GameEventIdDefine.PlayerLevelUp && _1 is GameEventDefault gameEventDefault)
		{
			_0024npB(gameEventDefault.m_p1);
		}
	}

	private void _0024npB(int _1)
	{
		ConfigDataCliqueChallengeCollectLimitOpenInfo openLimitOfPlayerLevel = ConfigDataCliqueChallengeCollectLimitOpenInfo.GetOpenLimitOfPlayerLevel(_1);
		if (openLimitOfPlayerLevel != null)
		{
			_0024NpB(openLimitOfPlayerLevel);
		}
	}

	private void _0024NpB(ConfigDataCliqueChallengeCollectLimitOpenInfo _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (CliqueChallengeCliqueType challengeId in _1.ChallengeIds)
		{
			DateTime dateTime2 = m_dc._0024dPe(challengeId, dateTime, _1.OpenHours, _1.ID);
			_0024lPB("[CliqueChallenge] add CliqueType:{0} enddate:{1} sourcefrom:{2}", challengeId, dateTime2, _1.ID);
		}
	}

	private void _0024opB(ILBOperationalActivityBase _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = _1._0024ECe();
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
		{
			_0024qpB(configDataOperationalActivityInfo);
		}
	}

	private void _0024OpB(ILBOperationalActivityBase _1)
	{
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = _1._0024ECe();
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_CliqueChallengeSparringMatch)
		{
			_0024ppB(configDataOperationalActivityInfo);
		}
		if (configDataOperationalActivityInfo.ActivityType == OperationalActivityType.OperationalActivityType_JiangHuShouJi)
		{
			int num = _0024BJD();
			int num2 = m_cliqueChallenge.IncCollectTimesByActivity(num);
			_0024lPB("ActivityId:{0} Type:JiangHuShouJi LeftCollectTimes:{1} IncTimes:{2}", configDataOperationalActivityInfo.ID, num2, num);
		}
	}

	private void _0024ppB(ConfigDataOperationalActivityInfo _1)
	{
		if (_1 != null)
		{
			_0024PpB(_1.ID);
		}
	}

	private void _0024PpB(int _1)
	{
		if (!ConfigDataCliqueChallengeSMatchInfo.ActivityId2ContentDict.TryGetValue(_1, out var value))
		{
			return;
		}
		foreach (int racingTaskId in value.RacingTaskIds)
		{
			if (!m_compMissionBase._0024cSD(racingTaskId, out var _, out var _3, _1: false) && _3 != 4601)
			{
				_0024MPB("CreateSMatchRacingTasks mission:{0} Accept failed, err:{1}", racingTaskId, _3);
			}
		}
		_0024lPB("CreateSMatchRacingTasks");
	}

	private void _0024qpB(ConfigDataOperationalActivityInfo _1)
	{
		if (_1 != null)
		{
			_0024QpB(_1.ID);
		}
	}

	private void _0024QpB(int _1)
	{
		if (ConfigDataCliqueChallengeSMatchInfo.ActivityId2ContentDict.TryGetValue(_1, out var value))
		{
			_0024SJD(value);
			m_compMissionBase._0024Kbe(MissionType.MissionType_CliqueChallengeSMatchRacing);
		}
	}

	protected virtual void _0024SJD(ConfigDataCliqueChallengeSMatchInfo _1)
	{
	}
}
