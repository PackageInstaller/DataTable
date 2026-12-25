using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.ProjectU.Protocol;
using BlackJack.UtilityTools;
using Google.Protobuf.Collections;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompOperationalActivityBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompOperationalActivityBase, IGamePlayerComp, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer, IGameEventPipeListener, ILBOperationalActivityEnv
{
	protected IGamePlayerEnvBase m_playerEnv;

	protected IOperationalActivityDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	private IGamePlayerCompBagBase _0024Iob;

	protected IGamePlayerConditionBase m_conditionBase;

	protected IGamePlayerCompSelectCardBase m_compSelectCardBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerBattleBase m_compBattleBase;

	protected IOperateLog m_operateLog;

	[CompilerGenerated]
	private Action<ILBOperationalActivityBase> _0024job;

	[CompilerGenerated]
	private Action<ILBOperationalActivityBase> _0024Job;

	[CompilerGenerated]
	private Action<ILBOperationalActivityBase> _0024kob;

	private static readonly HashSet<GameEventIdDefine> _0024Kob = new HashSet<GameEventIdDefine>
	{
		GameEventIdDefine.RiftSectionPass,
		GameEventIdDefine.RefreshWeeklyMission,
		GameEventIdDefine.BuyItemFromGiftStore,
		GameEventIdDefine.PlayerLogin
	};

	protected List<ILBOperationalActivityBase> m_lbOperationalActivityBase = new List<ILBOperationalActivityBase>();

	protected IGamePlayerCompMissionBase m_compMission;

	protected IGamePlayerCompGiftStoreBase m_compGiftStoreBase;

	protected IGamePlayerCompDataStatisticsBase m_compDataStatisticsBase;

	protected IGamePlayerCompMailBase m_compMailBase;

	public event Action<ILBOperationalActivityBase> EventOnAddNewOperationActivity
	{
		[CompilerGenerated]
		add
		{
			Action<ILBOperationalActivityBase> action = _0024job;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024job, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBOperationalActivityBase> action = _0024job;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024job, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBOperationalActivityBase> EventOnRuntimeRemoveOperationActivity
	{
		[CompilerGenerated]
		add
		{
			Action<ILBOperationalActivityBase> action = _0024Job;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Job, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBOperationalActivityBase> action = _0024Job;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Job, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBOperationalActivityBase> EventOnOperationalActivityStarted
	{
		[CompilerGenerated]
		add
		{
			Action<ILBOperationalActivityBase> action = _0024kob;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024kob, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBOperationalActivityBase> action = _0024kob;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024kob, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_lbOperationalActivityBase.Clear();
		m_dcBase = _0024NrB()._0024ord();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Iob = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compGiftStoreBase = _0024NrB()._0024aQD<IGamePlayerCompGiftStoreBase>("GiftStore");
		m_compSelectCardBase = _0024NrB()._0024aQD<IGamePlayerCompSelectCardBase>("SelectCard");
		m_conditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_playerEnv = _0024NrB()._0024AQD();
		m_compMission = _0024NrB()._0024aQD<IGamePlayerCompMissionBase>("Mission");
		m_compDataStatisticsBase = _0024NrB()._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compMailBase = _0024NrB()._0024aQD<IGamePlayerCompMailBase>("Mail");
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			DateTime p = m_compBasicCtxBase._0024PUd();
			foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
			{
				if (item._0024ike(p))
				{
					item._0024Nke();
				}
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
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compEventPipeBase._0024RtD(this);
		_0024vec();
		_0024Tec();
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		DateTime p2 = m_compBasicCtxBase._0024PUd();
		_0024KEc(p2);
	}

	public override string GetName()
	{
		return "OperationalActivity";
	}

	public ILBOperationalActivityBase _0024QKe(int p1)
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024VZD(OperationalActivityType.OperationalActivityType_OmenSelectCard);
		if (enumerable == null)
		{
			return null;
		}
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = item._0024Fke();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.FirstOrDefault().P1 == p1)
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024ABe(int p1)
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024VZD(OperationalActivityType.OperationalActivityType_SelectCard);
		if (enumerable == null)
		{
			return null;
		}
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = item._0024Fke();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.FirstOrDefault().P1 == p1)
			{
				return item;
			}
		}
		return null;
	}

	public bool _0024mBe(OperationalActivityType p1, out int p2, ActivtyOpenLimitFlag p3)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024zZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6906;
			return false;
		}
		return _0024qec(iLBOperationalActivityBase, out p2, p3);
	}

	public bool _0024MBe(int p1, out int p2, ActivtyOpenLimitFlag p3)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6906;
			return false;
		}
		return _0024qec(iLBOperationalActivityBase, out p2, p3);
	}

	public GameFunctionType _0024nBe(OperationalActivityType p1)
	{
		GameFunctionType result = GameFunctionType.GameFunctionType_OperationalActivity;
		switch (p1)
		{
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			result = GameFunctionType.GameFunctionType_SpringFestival;
			break;
		case OperationalActivityType.OperationalActivityType_BattlePass:
			result = GameFunctionType.GameFunctionType_BattlePass;
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
			result = GameFunctionType.GameFunctionType_SpringFestivallMakeMoney;
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
			result = GameFunctionType.GameFunctionType_SpringFestivalLionDance;
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
			result = GameFunctionType.GameFunctionType_WordsAuspicious;
			break;
		case OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect:
			result = GameFunctionType.GameFunctionType_EnchantmentScrollSelect;
			break;
		case OperationalActivityType.OperationalActivityType_BossChallengeEx:
			result = GameFunctionType.GameFunctionType_BossChallengeExBattle;
			break;
		case OperationalActivityType.OperationalActivityType_TianDiZhanJi:
			result = GameFunctionType.GameFunctionType_TianDiZhanJi;
			break;
		case OperationalActivityType.OperationalActivityType_YunShan:
			result = GameFunctionType.GameFunctionType_YunShan;
			break;
		case OperationalActivityType.OperationalActivityType_FaBao:
		case OperationalActivityType.OperationalActivityType_FaBaoAttachEnergy:
			result = GameFunctionType.GameFunctionType_FaBao;
			break;
		case OperationalActivityType.OperationalActivityType_JiuruCompanion:
			result = GameFunctionType.GameFunctionType_JiuruCompanion;
			break;
		case OperationalActivityType.OperationalActivityType_EightDiagram:
			result = GameFunctionType.GameFunctionType_EightDiagram;
			break;
		case OperationalActivityType.OperationalActivityType_RiftReview:
		case OperationalActivityType.OperationalActivityType_NanKeYiMeng:
			result = GameFunctionType.GameFunctionType_RiftReview;
			break;
		case OperationalActivityType.OperationalActivityType_AbyssReappear:
			result = GameFunctionType.GameFunctionType_AbyssReappear;
			break;
		case OperationalActivityType.OperationalActivityType_FengShen:
			result = GameFunctionType.GameFunctionType_FengShen;
			break;
		case OperationalActivityType.OperationalActivityType_CloudGallery:
			result = GameFunctionType.GameFunctionType_CloudGallery;
			break;
		case OperationalActivityType.OperationalActivityType_HotSpring:
			result = GameFunctionType.GameFunctionType_HotSpring;
			break;
		case OperationalActivityType.OperationalActivityType_Buddha:
			result = GameFunctionType.GameFunctionType_Buddha;
			break;
		case OperationalActivityType.OperationalActivityType_GDTribulation:
			result = GameFunctionType.GameFunctionType_GDTribulation;
			break;
		case OperationalActivityType.OperationalActivityType_XiyouStory:
			result = GameFunctionType.GameFunctionType_Xiyou;
			break;
		case OperationalActivityType.OperationalActivityType_PeakArenaProtectStar:
			result = GameFunctionType.GameFunctionType_PeakArena;
			break;
		case OperationalActivityType.OperationalActivityType_RelicBattle:
			result = GameFunctionType.GameFunctionType_RelicBattle;
			break;
		case OperationalActivityType.OperationalActivityType_CTriditionalStyle:
			result = GameFunctionType.GameFunctionType_CTriditionalStyle;
			break;
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			result = GameFunctionType.GameFunctionType_YiJianLu;
			break;
		case OperationalActivityType.OperationalActivityType_JiuRuPro:
			result = GameFunctionType.GameFunctionType_JiuRuPro;
			break;
		case OperationalActivityType.OperationalActivityType_CelebrityStory:
			result = GameFunctionType.GameFunctionType_CelebrityStory;
			break;
		case OperationalActivityType.OperationalActivityType_LibaiStory:
			result = GameFunctionType.GameFunctionType_LibaiStory;
			break;
		case OperationalActivityType.OperationalActivityType_UnrealSeaAnniversary:
			result = GameFunctionType.GameFunctionType_UnrealSeaAnniversary;
			break;
		case OperationalActivityType.OperationalActivityType_SixXuanXu:
			result = GameFunctionType.GameFunctionType_SixXuanXu;
			break;
		default:
		{
			KeyValuePair<int, ConfigDataIntegrationActivityFuncRed> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataIntegrationActivityFuncRed().LastOrDefault((KeyValuePair<int, ConfigDataIntegrationActivityFuncRed> keyValuePair2) => keyValuePair2.Value.ActivityType == p1);
			if (keyValuePair.Key > 0)
			{
				return keyValuePair.Value.GameFunctionType;
			}
			break;
		}
		}
		return result;
	}

	public bool _0024NBe(int p1, out int p2)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6906;
			return false;
		}
		if (!iLBOperationalActivityBase._0024Fke().IsResident)
		{
			p2 = 6956;
			return false;
		}
		if (iLBOperationalActivityBase._0024Mke())
		{
			p2 = 6954;
			return false;
		}
		if (!_0024Iob._0024UiD(iLBOperationalActivityBase._0024Fke().ResidentUnlockItem))
		{
			p2 = 3002;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected bool _0024qec(ILBOperationalActivityBase p1, out int p2, ActivtyOpenLimitFlag p3)
	{
		p2 = 0;
		if (p1 == null)
		{
			p2 = 6906;
			return false;
		}
		if (!Enum.IsDefined(typeof(ActivtyOpenLimitFlag), p3))
		{
			p2 = int.MinValue;
			return false;
		}
		OperationalActivityType p4 = p1._0024fke();
		GameFunctionType gameFunctionType = _0024nBe(p4);
		if (gameFunctionType != GameFunctionType.GameFunctionType_None && !m_compBasicCtxBase._0024TJD(gameFunctionType))
		{
			p2 = 2019;
			return false;
		}
		if (p1._0024mke())
		{
			p2 = 6928;
			return false;
		}
		if (!p1._0024Mke())
		{
			p2 = 6915;
			return false;
		}
		DateTime p5 = m_compBasicCtxBase._0024PUd();
		if (!p1._0024Kke(p5))
		{
			p2 = 6915;
			return false;
		}
		if (p3 == ActivtyOpenLimitFlag.InOperation && p1._0024jke(p5))
		{
			p2 = 6916;
			return false;
		}
		if (p3 == ActivtyOpenLimitFlag.RewardEnd && p1._0024Jke(p5))
		{
			p2 = 6916;
			return false;
		}
		return true;
	}

	public IEnumerable<ILBOperationalActivityBase> _0024vZD()
	{
		return m_lbOperationalActivityBase;
	}

	public IEnumerable<ILBOperationalActivityBase> _0024VZD(OperationalActivityType p1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024fke() == p1)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<ILBOperationalActivityBase> _0024wZD(OperationalActivityType p1, ActivtyOpenLimitFlag p2)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024fke() == p1 && _0024qec(item, out var _, p2))
			{
				yield return item;
			}
		}
	}

	public ILBOperationalActivityBase _0024WZD(OperationalActivityType p1, ActivtyOpenLimitFlag p2)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024fke() == p1 && _0024qec(item, out var _, p2))
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024xZD(ulong p1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024Eke() == p1)
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024XZD(int p1, Predicate<ILBOperationalActivityBase> p2 = null)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024eke() == p1 && (p2 == null || p2(item)))
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024yZD(int p1, ActivtyOpenLimitFlag p2)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024eke() == p1 && _0024qec(item, out var _, p2))
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024zZD(OperationalActivityType p1, Predicate<ILBOperationalActivityBase> p2 = null)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024fke() == p1 && (p2 == null || p2(item)))
			{
				return item;
			}
		}
		return null;
	}

	public T _0024YZD<T>(OperationalActivityType p1) where T : class, ILBOperationalActivityBase
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024fke() == p1)
			{
				return item as T;
			}
		}
		return null;
	}

	public bool _0024ZZD()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024Qec();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return true;
		}
		return false;
	}

	public bool _0024aae()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024Qec();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024cke())
		{
			return true;
		}
		return false;
	}

	public bool _0024Aae()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024Qec();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024cke() && iLBMissionOperationalActivityBase._0024Bke(0))
		{
			return true;
		}
		return false;
	}

	public bool _0024bae(int p1, out int p2)
	{
		p2 = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6906;
			return false;
		}
		if (!OperationalActivityHelper._0024bkb(iLBOperationalActivityBase._0024Fke()))
		{
			p2 = 6920;
			return false;
		}
		_0024gEc(iLBOperationalActivityBase._0024Eke());
		return true;
	}

	public void _0024Bae(bool p1)
	{
		m_dcBase._0024hEE(p1);
	}

	public bool _0024cae()
	{
		return m_dcBase._0024HEE();
	}

	private ILBMissionOperationalActivityBase _0024Qec()
	{
		return _0024zZD(OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow) as ILBMissionOperationalActivityBase;
	}

	protected ILBMissionOperationalActivityBase _0024rec()
	{
		return _0024zZD(OperationalActivityType.OperationalActivityType_Survey) as ILBMissionOperationalActivityBase;
	}

	public bool _0024Rec()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024rec();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			return true;
		}
		return false;
	}

	public bool _0024Cae(ulong p1, int p2, List<ProDictionary> p3, out int p4)
	{
		p4 = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024xZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p4 = 6916;
			return false;
		}
		if (p2 < 0 || p2 >= iLBOperationalActivityBase._0024Fke().Reward.Count)
		{
			p4 = -33;
			return false;
		}
		if (iLBOperationalActivityBase._0024Fke().IsRechargeRebatesMultiRewardMode(p2))
		{
			int num = -1;
			foreach (ProDictionary item in p3)
			{
				if (item.Key == 1)
				{
					num = item.Value;
					break;
				}
			}
			if (num == -1)
			{
				p4 = -33;
				return false;
			}
			int rechargeRebatesMultiRewards = iLBOperationalActivityBase._0024Fke().GetRechargeRebatesMultiRewards(p2);
			ConfigDataRechargeRebatesMultiRewardsInfo configDataRechargeRebatesMultiRewardsInfo = ConfigDataLoader.Instance.GetConfigDataRechargeRebatesMultiRewardsInfo(rechargeRebatesMultiRewards);
			if (configDataRechargeRebatesMultiRewardsInfo == null)
			{
				p4 = 6957;
				return false;
			}
			if (!configDataRechargeRebatesMultiRewardsInfo.MultiRewards.Contains(num))
			{
				p4 = 6957;
				return false;
			}
		}
		DateTime p5 = m_compBasicCtxBase._0024PUd();
		if (!iLBOperationalActivityBase._0024Kke(p5))
		{
			p4 = 6915;
			return false;
		}
		if (!(iLBOperationalActivityBase is ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase))
		{
			p4 = -33;
			return false;
		}
		if (!iLBMissionOperationalActivityBase._0024ZJe(p2))
		{
			p4 = 6912;
			return false;
		}
		if (!iLBMissionOperationalActivityBase._0024bke(p2))
		{
			p4 = 6900;
			return false;
		}
		if (iLBMissionOperationalActivityBase._0024Bke(p2))
		{
			p4 = 6901;
			return false;
		}
		if (_0024Iob._0024TiD())
		{
			p4 = 3001;
			return false;
		}
		return true;
	}

	public bool _0024dae(ulong p1, int p2)
	{
		m_dcBase._0024eEE(p1, p2, OperationalActivityMissionStatus.GetReward);
		return true;
	}

	protected ILBTurntableOperationalActivityBase _0024sec(int p1)
	{
		if (!(_0024XZD(p1) is ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase) || iLBTurntableOperationalActivityBase._0024fke() != OperationalActivityType.OperationalActivityType_FateTurntableActivity)
		{
			return null;
		}
		return iLBTurntableOperationalActivityBase;
	}

	public bool _0024Dae(int p1, out int p2)
	{
		ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase = _0024sec(p1);
		if (iLBTurntableOperationalActivityBase == null)
		{
			p2 = 6906;
			return false;
		}
		DateTime p3 = m_compBasicCtxBase._0024PUd();
		if (!iLBTurntableOperationalActivityBase._0024ike(p3))
		{
			p2 = 6907;
			return false;
		}
		int p4 = iLBTurntableOperationalActivityBase._0024qke();
		ConfigDataFateTurntablePool configDataFateTurntablePool = ConfigDataLoader.Instance.GetConfigDataFateTurntablePool(p4);
		if (configDataFateTurntablePool == null)
		{
			p2 = 3101;
			return false;
		}
		if (iLBTurntableOperationalActivityBase._0024pke() >= configDataFateTurntablePool.LotteryTime)
		{
			p2 = 6917;
			return false;
		}
		ConfigDataFateTurntableLotteryCostInfo configDataFateTurntableLotteryCostInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableLotteryCostInfo(iLBTurntableOperationalActivityBase._0024pke() + 1);
		if (!m_compBasicCtxBase._0024RkD(configDataFateTurntableLotteryCostInfo.CurrencyType, configDataFateTurntableLotteryCostInfo.Cost))
		{
			p2 = 2008;
			return false;
		}
		if (_0024Iob._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		p2 = 0;
		return true;
	}

	private void _0024Sec()
	{
		DateTime p = m_compBasicCtxBase._0024PUd();
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024ike(p))
			{
				item._0024Nke();
			}
		}
	}

	private void _0024tec(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_OmenSelectCard && !m_dcBase._0024lEE().Contains(p1._0024eke()))
		{
			_0024OrB($"OnActivityRewardEnd Disposable Operational id={p1._0024eke()} Done");
			m_dcBase._0024wEE(p1._0024eke());
		}
	}

	private void _0024Tec()
	{
		foreach (ILBOperationalActivityBase item in _0024VZD(OperationalActivityType.OperationalActivityType_OmenSelectCard))
		{
			if (!item._0024mke() && !item._0024Mke() && item._0024Fke() != null)
			{
				int p = item._0024Fke().OperationalActivityParms.First().P1;
				RepeatedField<ConditionInfo> unLockCondition = ConfigDataHelper.ConfigDataLoader.GetConfigDataCardPoolInfo(p).UnLockCondition;
				if (m_conditionBase._0024cQD(unLockCondition, out var _))
				{
					_0024Uec(item);
				}
			}
		}
	}

	private bool _0024uec(GameEventIdDefine p1)
	{
		return _0024Kob.Contains(p1);
	}

	private void _0024Uec(ILBOperationalActivityBase p1)
	{
		ActivityParam activityParam = ConfigDataHelper.ConfigDataLoader.GetConfigDataOperationalActivityInfo(p1._0024eke()).OperationalActivityParms.FirstOrDefault();
		if (activityParam != null)
		{
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCardPoolInfo(activityParam.P1);
			DateTime p2 = m_playerEnv._0024PUd();
			DateTime p3 = p2.AddDays(configDataCardPoolInfo.Duration);
			ulong p4 = p1._0024Eke();
			m_dcBase._0024KEE(p4, p2: true);
			m_dcBase._0024bEE(p4, p2);
			m_dcBase._0024BEE(p4, p3);
			m_dcBase._0024cEE(p4, p3);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.CardPoolOpen, configDataCardPoolInfo.ID));
			_0024OrB($"UpdateOmenSelectCardActivityInfo Open OmenSelectCard InsId={p1._0024Eke()}, ActivityId={p1._0024eke()}");
		}
	}

	private void _0024vec()
	{
		List<OperationalActivityInfoBase> list = null;
		foreach (OperationalActivityInfoBase item in m_dcBase._0024aEE())
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024FEc(item);
			if (iLBOperationalActivityBase != null)
			{
				_0024lEc(iLBOperationalActivityBase);
				iLBOperationalActivityBase._0024Dke();
				continue;
			}
			if (list == null)
			{
				list = new List<OperationalActivityInfoBase>();
			}
			list.Add(item);
		}
		if (list == null)
		{
			return;
		}
		foreach (OperationalActivityInfoBase item2 in list)
		{
			_0024MEc(item2.InstanceId, item2.ActivityId);
		}
	}

	private ILBOperationalActivityBase _0024Vec(OperationalActivityInfoBase p1)
	{
		return new LBOperationalActivityBase(p1, this);
	}

	private ILBMissionOperationalActivityBase _0024wec(MissionOperationalActivityInfo p1)
	{
		return new LBMissionOperationalActivityBase(p1, this);
	}

	private ILBTurntableOperationalActivityBase _0024Wec(TurntableOperationalActivityInfo p1)
	{
		return new LBTurntableOperationalActivityBase(p1, this);
	}

	private ILBShowOperationalActivityBase _0024xec(ShowOperationalActivityInfo p1)
	{
		return new LBShowOperationalActivityBase(p1, this);
	}

	private ILBRechargeBenefitOperationalActivityBase _0024Xec(RechargeBenefitOperationActivityInfo p1)
	{
		return new LBRechargeBenefitOperationalActivityBase(p1, this);
	}

	private LBShareOperationalActivityBase _0024yec(ShareOperationalActivityInfo p1)
	{
		return new LBShareOperationalActivityBase(p1, this);
	}

	private LBBackFlowOperationalActivityBase _0024Yec(BackFlowOperationalActivityInfo p1)
	{
		return new LBBackFlowOperationalActivityBase(p1, this);
	}

	private LBSpringFestivalOperationalActivityBase _0024zec(SpringFestivalActivityInfo p1)
	{
		return new LBSpringFestivalOperationalActivityBase(p1, this);
	}

	private LBSpringFestivalLionDanceOperationalActivityBase _0024Zec(LionDanceInfo p1)
	{
		return new LBSpringFestivalLionDanceOperationalActivityBase(p1, this);
	}

	private LBSpringFestivalMakeMoneyOperationalActivityBase _0024aEc(MakeMoneyInfo p1)
	{
		return new LBSpringFestivalMakeMoneyOperationalActivityBase(p1, this);
	}

	private LBEnchantmentScrollSelectOperationalActivityBase _0024AEc(EnchantmentScrollSelectActivityInfo p1)
	{
		return new LBEnchantmentScrollSelectOperationalActivityBase(p1, this);
	}

	private LBGuildConveneOperationalActivityBase _0024bEc(ConveneOperationalActivityInfo p1)
	{
		return new LBGuildConveneOperationalActivityBase(p1, this);
	}

	private LBFreeTenSelectOperationalActivity _0024BEc(FreeTenSelectOperationalActivityInfo p1)
	{
		return new LBFreeTenSelectOperationalActivity(p1, this);
	}

	private ILBRechargeSignOperationalActivityBase _0024cEc(RechargeSignOperationalActivityInfo p1)
	{
		return new LBRechargeSignOperationalActivityBase(p1, this);
	}

	private ILBOperationalActivityBase _0024CEc(OperationalActivityInfoBase p1)
	{
		return new LBFeiHuaLingOperationalActivity(p1, this);
	}

	private ILBOperationalActivityBase _0024dEc(OperationalActivityInfoBase p1)
	{
		return new LBJinDanZengLiOperationalActivity(p1, this);
	}

	private ILBOperationalActivityBase _0024DEc(LinearGiftOperationalActivityInfo p1)
	{
		return new LBLinearGiftOperationalActivityBase(p1, this);
	}

	private ILBOperationalActivityBase _0024eEc(AccumulateSelectCardActivityInfo p1)
	{
		return new LBAccumulateSelectCardOperationalActivityBase(p1, this);
	}

	private ILBOperationalActivityBase _0024EEc(SelectWishJewelryActivityInfo p1)
	{
		return new LBSelectWishJewelryOperationalActivityBase(p1, this);
	}

	private ILBOperationalActivityBase _0024fEc(CharacterSkinReClaimActivityInfo p1)
	{
		return new LBCharacterSkinReClaimOperationalActivityBase(p1, this);
	}

	protected ILBOperationalActivityBase _0024FEc(OperationalActivityInfoBase p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = null;
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1.ActivityId);
		if (configDataOperationalActivityInfo == null)
		{
			return null;
		}
		switch (configDataOperationalActivityInfo.ActivityType)
		{
		case OperationalActivityType.OperationalActivityType_PlayerLevelUp:
		case OperationalActivityType.OperationalActivityType_AccumulateDaysLogin:
		case OperationalActivityType.OperationalActivityType_Survey:
		case OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow:
		case OperationalActivityType.OperationalActivityType_RechargeRebates:
		case OperationalActivityType.OperationalActivityType_FirstRechargeGift:
		case OperationalActivityType.OperationalActivityType_MonthCardBuy:
		case OperationalActivityType.OperationalActivityType_AppointmenteActivity:
		case OperationalActivityType.OperationalActivityType_RiftChallenge:
		case OperationalActivityType.OperationalActivityType_RiftNewChapter:
		case OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter:
			if (!(p1 is MissionOperationalActivityInfo p10))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024wec(p10);
			m_compEventPipeBase._0024RtD(iLBOperationalActivityBase as LBMissionOperationalActivityBase);
			break;
		case OperationalActivityType.OperationalActivityType_FateTurntableActivity:
			if (!(p1 is TurntableOperationalActivityInfo p3))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Wec(p3);
			break;
		case OperationalActivityType.OperationalActivityType_SelectCard:
		case OperationalActivityType.OperationalActivityType_UnrealSea:
		case OperationalActivityType.OperationalActivityType_RechargeAnnoncement:
		case OperationalActivityType.OperationalActivityType_WindowJump:
		case OperationalActivityType.OperationalActivityType_StrangeMaze:
		case OperationalActivityType.OperationalActivityType_WebActivityJump:
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
		case OperationalActivityType.OperationalActivityType_OldRegion:
		case OperationalActivityType.OperationalActivityType_Buddha:
		case OperationalActivityType.OperationalActivityType_XianJian:
		case OperationalActivityType.OperationalActivityType_BattlePass:
		case OperationalActivityType.OperationalActivityType_DiceTable:
		case OperationalActivityType.OperationalActivityType_NoviceSpeed:
		case OperationalActivityType.OperationalActivityType_ClimbTower:
		case OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious:
		case OperationalActivityType.OperationalActivityType_QianNv:
		case OperationalActivityType.OperationalActivityType_WeekFund:
		case OperationalActivityType.OperationalActivityType_BaoQingTian:
		case OperationalActivityType.OperationalActivityType_CustomGift:
		case OperationalActivityType.OperationalActivityType_BossChallengeEx:
		case OperationalActivityType.OperationalActivityType_GreenSnake:
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
		case OperationalActivityType.OperationalActivityType_TianDiZhanJi:
		case OperationalActivityType.OperationalActivityType_MultiDrop:
		case OperationalActivityType.OperationalActivityType_DunHuang:
		case OperationalActivityType.OperationalActivityType_FaBao:
		case OperationalActivityType.OperationalActivityType_YunShan:
		case OperationalActivityType.OperationalActivityType_ShilipoGame:
		case OperationalActivityType.OperationalActivityType_XiyouStory:
		case OperationalActivityType.OperationalActivityType_SouShenSelectCard:
		case OperationalActivityType.OperationalActivityType_SouShenActiveTask:
		case OperationalActivityType.OperationalActivityType_RiftReview:
		case OperationalActivityType.OperationalActivityType_MoziYunNiHeJi:
		case OperationalActivityType.OperationalActivityType_JiuruCompanion:
		case OperationalActivityType.OperationalActivityType_DianCang:
		case OperationalActivityType.OperationalActivityType_FaBaoChallenge:
		case OperationalActivityType.OperationalActivityType_EightDiagram:
		case OperationalActivityType.OperationalActivityType_FaBaoAttachEnergy:
		case OperationalActivityType.OperationalActivityType_DoubleRecharge:
		case OperationalActivityType.OperationalActivityType_AbyssReappear:
		case OperationalActivityType.OperationalActivityType_FengShen:
		case OperationalActivityType.OperationalActivityType_HotSpring:
		case OperationalActivityType.OperationalActivityType_UnrealSeaSanGuo:
		case OperationalActivityType.OperationalActivityType_TaiWuXiShuai:
		case OperationalActivityType.OperationalActivityType_KongShanLaiKe:
		case OperationalActivityType.OperationalActivityType_NoNameBook:
		case OperationalActivityType.OperationalActivityType_MajorBattleField:
			if (!(p1 is ShowOperationalActivityInfo p12))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024xec(p12);
			break;
		case OperationalActivityType.OperationalActivityType_RechargeBenefit:
			if (!(p1 is RechargeBenefitOperationActivityInfo p16))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Xec(p16);
			break;
		case OperationalActivityType.OperationalActivityType_ShareActivity:
			if (!(p1 is ShareOperationalActivityInfo p6))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024yec(p6);
			break;
		case OperationalActivityType.OperationalActivityType_BackFlow:
			if (!(p1 is BackFlowOperationalActivityInfo p15))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Yec(p15);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			if (!(p1 is SpringFestivalActivityInfo p7))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024zec(p7);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
			if (!(p1 is LionDanceInfo p18))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Zec(p18);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
			if (!(p1 is MakeMoneyInfo p13))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024aEc(p13);
			break;
		case OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect:
			if (!(p1 is EnchantmentScrollSelectActivityInfo p9))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024AEc(p9);
			break;
		case OperationalActivityType.OperationalActivityType_GuildConvene:
			if (!(p1 is ConveneOperationalActivityInfo p4))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024bEc(p4);
			break;
		case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			if (!(p1 is FreeTenSelectOperationalActivityInfo p17))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024BEc(p17);
			break;
		case OperationalActivityType.OperationalActivityType_RechargeSign:
			if (!(p1 is RechargeSignOperationalActivityInfo p14))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024cEc(p14);
			break;
		case OperationalActivityType.OperationalActivityType_FeiHuaLing:
			iLBOperationalActivityBase = _0024CEc(p1);
			break;
		case OperationalActivityType.OperationalActivityType_LinearGift:
			if (!(p1 is LinearGiftOperationalActivityInfo p11))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024DEc(p11);
			break;
		case OperationalActivityType.OperationalActivityType_ShenLinJinDanZengLi:
			iLBOperationalActivityBase = _0024dEc(p1);
			break;
		case OperationalActivityType.OperationalActivityType_AccumulateSelectCard:
			if (!(p1 is AccumulateSelectCardActivityInfo p8))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024eEc(p8);
			m_compEventPipeBase._0024RtD(iLBOperationalActivityBase as LBAccumulateSelectCardOperationalActivityBase);
			break;
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			if (!(p1 is SelectWishJewelryActivityInfo p5))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024EEc(p5);
			break;
		case OperationalActivityType.OperationalActivityType_CharacterSkinReClaim:
			if (!(p1 is CharacterSkinReClaimActivityInfo p2))
			{
				_0024qrB("operationalActivity invalid, id={0}", p1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024fEc(p2);
			break;
		default:
			iLBOperationalActivityBase = _0024Vec(p1);
			break;
		}
		return iLBOperationalActivityBase;
	}

	protected bool _0024gEc(ulong p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024xZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		if (iLBOperationalActivityBase is IGameEventPipeListener p2)
		{
			m_compEventPipeBase._0024stD(p2);
		}
		_0024tec(iLBOperationalActivityBase);
		_0024LEc(iLBOperationalActivityBase);
		_0024OrB("RemoveOperationalActivity Success! UserId={0}, ActivityId={1} InstanceId={2} ShowTime={3} StartTime={4} EndTime={5} RewardTime={6}", m_compBasicCtxBase._0024qkD(), iLBOperationalActivityBase._0024eke(), iLBOperationalActivityBase._0024Eke(), iLBOperationalActivityBase._0024gke(), iLBOperationalActivityBase._0024Gke(), iLBOperationalActivityBase._0024hke(), iLBOperationalActivityBase._0024Hke());
		return true;
	}

	protected void _0024GEc(int p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024XZD(p1);
		GameFunctionType p2 = _0024nBe(iLBOperationalActivityBase._0024fke());
		_0024Iob._0024RiD(iLBOperationalActivityBase._0024Fke().ResidentUnlockItem, p2);
		m_dcBase._0024KEE(iLBOperationalActivityBase._0024Eke(), p2: true);
	}

	protected void _0024hEc()
	{
		GameEventDefault p = new GameEventDefault(GameEventIdDefine.WeChatOfficialAccountsFollow);
		m_compEventPipeBase._0024StD(p);
	}

	protected void _0024HEc(int p1)
	{
		GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.SurveyCommit, p1);
		m_compEventPipeBase._0024StD(p2);
	}

	private void _0024iEc(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_OmenSelectCard)
		{
			_0024Tec();
		}
	}

	public bool _0024rKe(int p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			_0024PrB("GmRemoveOperationalActivityById failed, not existed, acitivityId={0}", p1);
			return false;
		}
		return _0024gEc(iLBOperationalActivityBase._0024Eke());
	}

	public void _0024RKe(int p1)
	{
		m_dcBase._0024kEE(p1);
	}

	public bool _0024sKe(int p1, out int p2)
	{
		if (_0024cae())
		{
			p2 = 6924;
			return false;
		}
		if (!(_0024WZD(OperationalActivityType.OperationalActivityType_BackFlow, ActivtyOpenLimitFlag.InOperation) is ILBBackFlowOperationalActivityBase iLBBackFlowOperationalActivityBase))
		{
			p2 = 6906;
			return false;
		}
		BackFlowActivityInfo backFlowActivityInfo = iLBBackFlowOperationalActivityBase._0024uJe();
		backFlowActivityInfo.OfflineDays = p1;
		m_dcBase._0024iEE(iLBBackFlowOperationalActivityBase._0024Eke(), backFlowActivityInfo);
		p2 = 0;
		return true;
	}

	private void _0024IEc()
	{
		_0024PEc();
	}

	protected void _0024jEc(ILBOperationalActivityBase p1)
	{
		if (_0024Job != null)
		{
			_0024Job(p1);
		}
	}

	protected bool _0024JEc(OperationalActivityInfoBase p1, out ILBOperationalActivityBase p2)
	{
		p2 = null;
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1.ActivityId);
		if (configDataOperationalActivityInfo == null)
		{
			_0024qrB("AddNewOperationalActivity GetConfigDataOperationalActivityInfo Failed,UserIdID={0} ActivityId={1}", m_compBasicCtxBase._0024qkD(), p1.ActivityId);
			return false;
		}
		_0024mEc(p1);
		p2 = _0024FEc(p1);
		if (p2 == null)
		{
			_0024qrB("AddNewOperationalActivity CreateLBOperationalActivity Failed,UserIdID={0} ActivityId={1}", m_compBasicCtxBase._0024qkD(), p1.ActivityId);
			return false;
		}
		if (p2._0024fke() == OperationalActivityType.OperationalActivityType_OmenSelectCard || (configDataOperationalActivityInfo.IsResident && configDataOperationalActivityInfo.ResidentUnlockItem.Count > 0))
		{
			m_dcBase._0024KEE(p2._0024Eke(), p2: false);
		}
		_0024lEc(p2);
		p2._0024Dke();
		_0024kEc(p2);
		if (_0024job != null)
		{
			_0024job(p2);
			_0024iEc(p2);
		}
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.OperationalActivityAdded, p2._0024eke()));
		return true;
	}

	private void _0024kEc(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_AccumulateDaysLogin && !p1._0024Lke())
		{
			DateTime p2 = m_compBasicCtxBase._0024PUd();
			if (p2.Hour >= 5 && p1._0024ike(p2) && !m_compBasicCtxBase._0024zJD() && p1 is ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase)
			{
				iLBMissionOperationalActivityBase._0024dke();
			}
		}
	}

	private void _0024KEc(DateTime p1)
	{
		List<ulong> list = new List<ulong>();
		foreach (ILBOperationalActivityBase item in _0024vZD())
		{
			if (item._0024Mke())
			{
				item._0024lke();
				if (item._0024Jke(p1))
				{
					list.Add(item._0024Eke());
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (ulong item2 in list)
		{
			_0024gEc(item2);
		}
	}

	protected void _0024lEc(ILBOperationalActivityBase p1)
	{
		m_lbOperationalActivityBase.Add(p1);
	}

	protected void _0024LEc(ILBOperationalActivityBase p1)
	{
		m_lbOperationalActivityBase.Remove(p1);
		ulong p2 = p1._0024Eke();
		int p3 = p1._0024eke();
		_0024MEc(p2, p3);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.OperationalActivityRemoved, p3));
		_0024jEc(p1);
	}

	protected void _0024mEc(OperationalActivityInfoBase p1)
	{
		m_dcBase._0024zeE(p1);
	}

	protected void _0024MEc(ulong p1, int p2)
	{
		m_dcBase._0024ZeE(p1);
		m_compGiftStoreBase._0024Oae(p2);
		m_compSelectCardBase._0024DMe(p2);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Kob.ToList();
	}

	public void OnEvent(GameEvent p1)
	{
		if (!_0024uec(p1.m_eventId))
		{
			return;
		}
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.RiftSectionPass:
			_0024Tec();
			break;
		case GameEventIdDefine.RefreshWeeklyMission:
			_0024IEc();
			break;
		case GameEventIdDefine.BuyItemFromGiftStore:
			if (p1 is GameEventDefault gameEventDefault)
			{
				_0024QEc(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.PlayerLogin:
			_0024REc();
			break;
		}
	}

	public bool _0024bBe(ulong p1, int p2, AccumulateSelectCardReceiveRewardType p3, out int p4)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024xZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p4 = 6916;
			return false;
		}
		if (!iLBOperationalActivityBase._0024Kke(m_compBasicCtxBase._0024PUd()))
		{
			p4 = 6915;
			return false;
		}
		if (!(iLBOperationalActivityBase is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			p4 = -33;
			return false;
		}
		if (!iLBAccumulateSelectCardOperationalActivityBase._0024rJe(p2, p3, out p4))
		{
			return false;
		}
		if (_0024Iob._0024TiD())
		{
			p4 = 3001;
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024BBe(ulong p1, out int p2)
	{
		p2 = 0;
		ConfigDataItemInfo configDataItemInfo = null;
		int num = 0;
		int num2 = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024xZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			p2 = 6906;
			return false;
		}
		if (!(iLBOperationalActivityBase is LBCharacterSkinReClaimOperationalActivityBase lBCharacterSkinReClaimOperationalActivityBase))
		{
			p2 = 6906;
			return false;
		}
		if (!lBCharacterSkinReClaimOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			p2 = 6907;
			return false;
		}
		if (iLBOperationalActivityBase._0024Fke().OperationalActivityParms.Count <= 0)
		{
			p2 = -111;
			return false;
		}
		int p3 = iLBOperationalActivityBase._0024Fke().OperationalActivityParms.get_Item(0).P1;
		configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3);
		if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_CharacterSkin)
		{
			p2 = -111;
			return false;
		}
		num = configDataItemInfo.FunParams.get_Item(0);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataItemInfo.FunParams.get_Item(0));
		if (configDataCharacterShowInfo == null)
		{
			p2 = -111;
			return false;
		}
		num2 = configDataCharacterShowInfo.OwnerCharId;
		IStaticActor staticActor = m_compCharacterBase._0024snD(num2);
		if (staticActor != null && staticActor._0024Nmd().Contains(num))
		{
			p2 = 3237;
			return false;
		}
		BagItem bagItem = _0024Iob._0024liD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
		if (bagItem != null && bagItem.m_count > 0)
		{
			p2 = 6961;
			return false;
		}
		if ((_0024xZD(p1) as ILBCharacterSkinReClaimOperationalActivityBase)._0024Qke())
		{
			p2 = 6959;
			return false;
		}
		foreach (Mail item in m_compMailBase._0024hyD())
		{
			if (item._0024rJb() || !item._0024SId())
			{
				continue;
			}
			foreach (ItemInfo item2 in item._0024uId())
			{
				if (item2.ItemId == configDataItemInfo.ID)
				{
					p2 = 6960;
					return false;
				}
			}
		}
		return true;
	}

	protected void _0024nEc(ulong p1)
	{
		if (_0024xZD(p1) is ILBCharacterSkinReClaimOperationalActivityBase iLBCharacterSkinReClaimOperationalActivityBase)
		{
			iLBCharacterSkinReClaimOperationalActivityBase._0024rke();
		}
	}

	public void _0024SKe()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024zZD(OperationalActivityType.OperationalActivityType_AccumulateSelectCard);
		if (iLBOperationalActivityBase != null)
		{
			m_dcBase._0024BfE(iLBOperationalActivityBase._0024Eke());
		}
	}

	protected void _0024NEc(ulong p1, int p2, AccumulateSelectCardReceiveRewardType p3, int p4 = 0)
	{
		if (_0024xZD(p1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase)
		{
			switch (p3)
			{
			case AccumulateSelectCardReceiveRewardType.PhaseReward:
				m_dcBase._0024AfE(p1, p2, p3: true);
				break;
			case AccumulateSelectCardReceiveRewardType.MilestoneReward:
			{
				AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo2 = iLBAccumulateSelectCardOperationalActivityBase._0024SJe(p2);
				m_dcBase._0024bfE(p1, p2, p3: true, accumulateSelectCardMilestoneInfo2.ClaimedTopRewardIndex);
				break;
			}
			case AccumulateSelectCardReceiveRewardType.MilestoneNodeReward:
			{
				AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = iLBAccumulateSelectCardOperationalActivityBase._0024SJe(p2);
				m_dcBase._0024bfE(p1, p2, accumulateSelectCardMilestoneInfo.HasClaimedMilestoneReward, p4);
				break;
			}
			default:
				_0024qrB("GamePlayerCompOperationalActivityBase::OnAccumulateSelectCardReceiveRewards Unknown AccumulateSelectCardReceiveRewardType");
				break;
			}
		}
	}

	public bool _0024eae(out int p1)
	{
		if (!_0024mBe(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect, out p1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024YZD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = iLBEnchantmentScrollSelectOperationalActivityBase._0024WJe();
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024UJe() <= 0 && !_0024Iob._0024UiD(configDataEnchantmentScrollSelectInfo.NeedItems))
		{
			p1 = 3002;
			return false;
		}
		if (_0024Iob._0024SiD(BagType.BagType_EnchantmentScroll))
		{
			p1 = 3001;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024Eae(int p1, out int p2)
	{
		if (!_0024mBe(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect, out p2, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024YZD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = iLBEnchantmentScrollSelectOperationalActivityBase._0024WJe();
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024wJe(p1))
		{
			p2 = 6946;
			return false;
		}
		if (p1 < 0 || p1 >= configDataEnchantmentScrollSelectInfo.SelectTimesRewardInfos.Count)
		{
			p2 = -33;
			return false;
		}
		SelectTimesRewardInfo selectTimesRewardInfo = configDataEnchantmentScrollSelectInfo.SelectTimesRewardInfos.get_Item(p1);
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024vJe() < selectTimesRewardInfo.SelectTimes)
		{
			p2 = 6947;
			return false;
		}
		if (_0024Iob._0024SiD(BagType.BagType_EnchantmentScroll))
		{
			p2 = 3001;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected void _0024oEc()
	{
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024YZD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = iLBEnchantmentScrollSelectOperationalActivityBase._0024WJe();
		int p = 1;
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024UJe() <= 0)
		{
			p = 0;
			_0024Iob._0024RiD(configDataEnchantmentScrollSelectInfo.NeedItems, GameFunctionType.GameFunctionType_EnchantmentScrollSelect);
		}
		m_dcBase._0024SEE(iLBEnchantmentScrollSelectOperationalActivityBase._0024Eke(), 1, p);
	}

	protected void _0024OEc(int p1)
	{
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024YZD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		m_dcBase._0024tEE(iLBEnchantmentScrollSelectOperationalActivityBase._0024Eke(), p1);
	}

	private int _0024tKe()
	{
		return m_compBasicCtxBase._0024wjD();
	}

	int ILBOperationalActivityEnv._0024Ole()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tKe
		return this._0024tKe();
	}

	private DateTime _0024TKe()
	{
		return m_compBasicCtxBase._0024PUd();
	}

	DateTime ILBOperationalActivityEnv._0024ple()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TKe
		return this._0024TKe();
	}

	public DateTime _0024uKe()
	{
		return m_compBasicCtxBase._0024eJD();
	}

	private bool _0024UKe(int p1)
	{
		return m_compMission._0024tyD(p1);
	}

	bool ILBOperationalActivityEnv._0024Ple(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UKe
		return this._0024UKe(p1);
	}

	private void _0024vKe(ILBMissionOperationalActivityBase p1, int p2)
	{
		m_dcBase._0024eEE(p1._0024Eke(), p2, OperationalActivityMissionStatus.Completed);
	}

	void ILBOperationalActivityEnv._0024qle(ILBMissionOperationalActivityBase p1, int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vKe
		this._0024vKe(p1, p2);
	}

	private void _0024VKe(ILBMissionOperationalActivityBase p1, int p2, int p3)
	{
		m_dcBase._0024DEE(p1._0024Eke(), p2, p3);
	}

	void ILBOperationalActivityEnv._0024Qle(ILBMissionOperationalActivityBase p1, int p2, int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VKe
		this._0024VKe(p1, p2, p3);
	}

	private void _0024wKe()
	{
		_0024REc();
	}

	void ILBOperationalActivityEnv._0024rle()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wKe
		this._0024wKe();
	}

	private bool _0024WKe(int p1, out ILBGamePlayerProcessingMissionBase p2, out int p3, bool p4, bool p5)
	{
		return m_compMission._0024VYD(p1, out p2, out p3, p4, p5);
	}

	bool ILBOperationalActivityEnv._0024Rle(int p1, out ILBGamePlayerProcessingMissionBase p2, out int p3, bool p4, bool p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WKe
		return this._0024WKe(p1, out p2, out p3, p4, p5);
	}

	private void _0024xKe(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_BackFlow)
		{
			DateTime p2 = UnnaturalTimeCalculator._0024bNb(m_compBasicCtxBase._0024PUd());
			m_dcBase._0024IEE(p1._0024Eke(), p2);
		}
	}

	void ILBOperationalActivityEnv._0024sle(ILBOperationalActivityBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xKe
		this._0024xKe(p1);
	}

	private void _0024XKe(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney)
		{
			m_dcBase._0024REE(p1._0024Eke(), 0);
		}
	}

	void ILBOperationalActivityEnv._0024Sle(ILBOperationalActivityBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XKe
		this._0024XKe(p1);
	}

	private void _0024yKe(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_SpringFestivalLionDance)
		{
			m_dcBase._0024OEE(p1._0024Eke(), 0);
		}
	}

	void ILBOperationalActivityEnv._0024tle(ILBOperationalActivityBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yKe
		this._0024yKe(p1);
	}

	private bool _0024YKe(int p1)
	{
		GiftStoreItem giftStoreItem = m_compGiftStoreBase._0024nae(p1);
		if (giftStoreItem == null || giftStoreItem.BoughtNum == 0)
		{
			return false;
		}
		return true;
	}

	bool ILBOperationalActivityEnv._0024Tle(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YKe
		return this._0024YKe(p1);
	}

	public void _0024zKe(ILBOperationalActivityBase p1, int p2, int p3)
	{
		if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_AccumulateSelectCard)
		{
			m_dcBase._0024ZEE(p1._0024Eke(), p2, p3);
		}
	}

	public void _0024ZKe(ILBOperationalActivityBase p1, int p2, DateTime p3)
	{
		if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_AccumulateSelectCard)
		{
			m_dcBase._0024afE(p1._0024Eke(), p2, p3);
		}
	}

	public void _0024ale(ILBOperationalActivityBase p1, int p2)
	{
		if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_SelectWishJewelry)
		{
			m_dcBase._0024cfE(p1._0024Eke(), p2);
		}
	}

	public void _0024Ale(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_SelectWishJewelry)
		{
			m_dcBase._0024CfE(p1._0024Eke());
		}
	}

	public void _0024ble(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_CharacterSkinReClaim)
		{
			m_dcBase._0024dfE(p1._0024Eke());
		}
	}

	public void _0024Ble(ILBOperationalActivityBase p1, OperationalActivityEventTriggerStatus p2)
	{
		if (p1 != null)
		{
			m_dcBase._0024dEE(p1._0024Eke(), p2);
		}
	}

	public void _0024cle(ILBOperationalActivityBase p1)
	{
		if (p1 != null)
		{
			if (_0024kob != null)
			{
				_0024kob(p1);
			}
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.OperationalActivityStarted, p1._0024eke()));
		}
	}

	public virtual void _0024Cle(ILBOperationalActivityBase p1, int p2)
	{
	}

	public bool _0024dle(int p1)
	{
		return m_compBattleBase._0024yKd(p1);
	}

	public bool _0024Fae(int p1, bool p2, DateTime p3, out int p4)
	{
		ILBFreeTenSelectOperationalActivity iLBFreeTenSelectOperationalActivity = _0024YZD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect);
		if (iLBFreeTenSelectOperationalActivity == null)
		{
			p4 = 6906;
			return false;
		}
		if (!iLBFreeTenSelectOperationalActivity._0024ike(p3))
		{
			p4 = 6907;
			return false;
		}
		if (!iLBFreeTenSelectOperationalActivity._0024xJe(p1, p2, p3, out p4))
		{
			return false;
		}
		p4 = 0;
		return true;
	}

	public DateTime _0024gae(int p1, DateTime p2)
	{
		return _0024YZD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect)?._0024XJe(p1, p2) ?? DateTime.MinValue;
	}

	public void _0024Dle(DateTime p1)
	{
		ILBFreeTenSelectOperationalActivity iLBFreeTenSelectOperationalActivity = _0024YZD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect);
		if (iLBFreeTenSelectOperationalActivity != null)
		{
			m_dcBase._0024vEE(iLBFreeTenSelectOperationalActivity._0024Eke(), p1);
		}
	}

	public void _0024ele(int p1)
	{
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024YZD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (iLBSpringFestivalOperationalBase == null)
		{
			_0024qrB("AddFestivelValue::userId={0}, failed, activity not found.", m_compBasicCtxBase._0024qkD());
		}
		else
		{
			m_dcBase._0024mEE(iLBSpringFestivalOperationalBase._0024Eke(), iLBSpringFestivalOperationalBase._0024GKe() + p1);
		}
	}

	public bool _0024fae(int p1, int p2, out int p3)
	{
		if (!_0024mBe(OperationalActivityType.OperationalActivityType_GuildConvene, out p3, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024YZD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		ConfigDataGuildConveneInfo configDataGuildConveneInfo = iLBGuildConveneOperationalActivityBase._0024zJe();
		if (p1 < 0 || p1 >= configDataGuildConveneInfo.ContributionRewardInfos.Count)
		{
			p3 = -33;
			return false;
		}
		if (iLBGuildConveneOperationalActivityBase._0024yJe(p1))
		{
			p3 = 6948;
			return false;
		}
		GuildConveneContributionRewardInfo guildConveneContributionRewardInfo = configDataGuildConveneInfo.ContributionRewardInfos.get_Item(p1);
		if (p2 < guildConveneContributionRewardInfo.Contribution)
		{
			p3 = 6949;
			return false;
		}
		if (_0024Iob._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected void _0024pEc(int p1)
	{
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024YZD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		m_dcBase._0024TEE(iLBGuildConveneOperationalActivityBase._0024Eke(), p1);
	}

	public void _0024Ele()
	{
		ILBFreeTenSelectOperationalActivity iLBFreeTenSelectOperationalActivity = _0024YZD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect);
		if (iLBFreeTenSelectOperationalActivity != null)
		{
			m_dcBase._0024VEE(iLBFreeTenSelectOperationalActivity._0024Eke());
		}
	}

	public void _0024fle(int p1)
	{
		if (p1 <= 0)
		{
			_0024qrB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution pram err. addContribution={0}", p1);
			return;
		}
		int p2 = 0;
		if (!_0024mBe(OperationalActivityType.OperationalActivityType_GuildConvene, out p2, ActivtyOpenLimitFlag.RewardEnd))
		{
			_0024qrB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution activity state err. errCode={0}", p2);
			return;
		}
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024YZD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		int num = Math.Min(iLBGuildConveneOperationalActivityBase._0024zJe().PlayerContributionLimit - iLBGuildConveneOperationalActivityBase._0024YJe(), p1);
		if (num <= 0)
		{
			_0024OrB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution player contribution limit. addContribution={0}", p1);
			return;
		}
		m_dcBase._0024uEE(iLBGuildConveneOperationalActivityBase._0024Eke(), num);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.AddGuildConveneContribution, 4);
		objectGameEvent._0024iHb(0, iLBGuildConveneOperationalActivityBase._0024eke());
		objectGameEvent._0024iHb(1, iLBGuildConveneOperationalActivityBase._0024Eke());
		objectGameEvent._0024iHb(2, num);
		objectGameEvent._0024iHb(3, m_compBasicCtxBase._0024qkD());
		m_compEventPipeBase._0024StD(objectGameEvent);
		_0024OrB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution addContribution={0} realAdd={1} currContribution={2}", p1, num, iLBGuildConveneOperationalActivityBase._0024YJe());
	}

	public bool _0024Fle(int p1, out int p2)
	{
		if (p1 <= 0)
		{
			_0024qrB("GamePlayerCompOperationalActivityBase::AddGuildConveneContributionGM pram err. addContribution={0}", p1);
			p2 = 4002;
			return false;
		}
		if (!_0024mBe(OperationalActivityType.OperationalActivityType_GuildConvene, out p2, ActivtyOpenLimitFlag.RewardEnd))
		{
			_0024qrB("GamePlayerCompOperationalActivityBase::AddGuildConveneContributionGM activity state err. errCode={0}", p2);
			return false;
		}
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024YZD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.AddGuildConveneContribution, 4);
		objectGameEvent._0024iHb(0, iLBGuildConveneOperationalActivityBase._0024eke());
		objectGameEvent._0024iHb(1, iLBGuildConveneOperationalActivityBase._0024Eke());
		objectGameEvent._0024iHb(2, p1);
		m_compEventPipeBase._0024StD(objectGameEvent);
		objectGameEvent._0024iHb(3, "GM");
		p2 = 0;
		return true;
	}

	protected void _0024PEc()
	{
		int p = 0;
		if (_0024mBe(OperationalActivityType.OperationalActivityType_GuildConvene, out p, ActivtyOpenLimitFlag.RewardEnd))
		{
			ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024YZD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
			m_dcBase._0024UEE(iLBGuildConveneOperationalActivityBase._0024Eke());
		}
	}

	public bool _0024oBe(ulong p1, int p2, int p3, out int p4)
	{
		DateTime p5 = m_compBasicCtxBase._0024PUd();
		if (!(_0024xZD(p1) is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase))
		{
			p4 = 6906;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024Kke(p5))
		{
			p4 = 6955;
			return false;
		}
		if (lBRechargeSignOperationalActivityBase._0024Jke(p5))
		{
			p4 = 6916;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024Tke(p2))
		{
			p4 = 12353;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024Uke(p2, p3))
		{
			p4 = 12351;
			return false;
		}
		if (lBRechargeSignOperationalActivityBase._0024wke(p2, p3))
		{
			p4 = 12352;
			return false;
		}
		p4 = 0;
		return true;
	}

	public void _0024OBe(ulong p1, int p2, int p3)
	{
		m_dcBase._0024YEE(p1, p2, p3);
	}

	public UTuple<bool, int> _0024pBe(MultiDropFuncType p1)
	{
		UTuple<bool, int> result = new UTuple<bool, int>(p1: false, 0);
		LBShowOperationalActivityBase lBShowOperationalActivityBase = _0024YZD<LBShowOperationalActivityBase>(OperationalActivityType.OperationalActivityType_MultiDrop);
		if (lBShowOperationalActivityBase == null)
		{
			return result;
		}
		if (!lBShowOperationalActivityBase._0024Ike(m_compBasicCtxBase._0024PUd()))
		{
			return result;
		}
		ConfigDataMultiDropInfo configDataMultiDropInfo = ConfigDataLoader.Instance.GetConfigDataMultiDropInfo((int)p1);
		if (configDataMultiDropInfo == null)
		{
			return result;
		}
		DayOfWeek dayOfWeek = m_compBasicCtxBase._0024PUd().DayOfWeek;
		int item = (int)((dayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dayOfWeek);
		if (!configDataMultiDropInfo.DayOfWeek.Contains(item))
		{
			return result;
		}
		return new UTuple<bool, int>(p1: true, configDataMultiDropInfo.DropRate);
	}

	public int _0024PBe(int p1)
	{
		return (int)m_compDataStatisticsBase._0024OQD(StatisticalDataType.ActivityActiveValue, p1);
	}

	public List<LinearGiftItem> _0024qBe(ulong p1)
	{
		if (!(_0024xZD(p1) is LBLinearGiftOperationalActivityBase lBLinearGiftOperationalActivityBase))
		{
			return null;
		}
		return lBLinearGiftOperationalActivityBase._0024ske();
	}

	public IEnumerable<ItemInfo> _0024qEc(int p1, int p2)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataWeekRechargeSignInfo configDataWeekRechargeSignInfo = ConfigDataLoader.Instance.GetConfigDataWeekRechargeSignInfo(p1);
		if (configDataWeekRechargeSignInfo == null)
		{
			return list;
		}
		List<ItemInfo> list2 = null;
		switch (p2)
		{
		case 1:
			list2 = configDataWeekRechargeSignInfo.Rewards1;
			break;
		case 2:
			list2 = configDataWeekRechargeSignInfo.Rewards2;
			break;
		case 3:
			list2 = configDataWeekRechargeSignInfo.Rewards3;
			break;
		case 4:
			list2 = configDataWeekRechargeSignInfo.Rewards4;
			break;
		case 5:
			list2 = configDataWeekRechargeSignInfo.Rewards5;
			break;
		case 6:
			list2 = configDataWeekRechargeSignInfo.Rewards6;
			break;
		case 7:
			list2 = configDataWeekRechargeSignInfo.Rewards7;
			break;
		}
		if (list2 == null || list2.Count == 0)
		{
			return list;
		}
		foreach (ItemInfo item in list2)
		{
			list.Add(item.Copy());
		}
		return list;
	}

	protected virtual void _0024gle(ulong p1, int p2, DateTime p3)
	{
		m_dcBase._0024XEE(p1, p2, p3: true, p3);
	}

	protected bool _0024QEc(int p1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
		if (configDataGiftStoreItemInfo == null || configDataGiftStoreItemInfo.GiftType != GiftType.GiftType_RechargeSign)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (!(_0024zZD(OperationalActivityType.OperationalActivityType_RechargeSign) is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase) || !lBRechargeSignOperationalActivityBase._0024ike(dateTime))
		{
			return false;
		}
		foreach (ActivityParam operationalActivityParm in lBRechargeSignOperationalActivityBase._0024Fke().OperationalActivityParms)
		{
			if (operationalActivityParm.P2 == 4 && operationalActivityParm.P1 == p1)
			{
				_0024gle(lBRechargeSignOperationalActivityBase._0024Eke(), configDataGiftStoreItemInfo.GiftParams1, dateTime);
				return true;
			}
		}
		return false;
	}

	protected void _0024rEc(ulong p1, int p2)
	{
		m_dcBase._0024zEE(p1, p2);
	}

	private void _0024REc()
	{
		_0024orB("DailySignRechargeSignActivity try sign");
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		foreach (ILBOperationalActivityBase item in _0024VZD(OperationalActivityType.OperationalActivityType_RechargeSign))
		{
			if (!(item is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase) || !lBRechargeSignOperationalActivityBase._0024Ike(dateTime))
			{
				continue;
			}
			int num = lBRechargeSignOperationalActivityBase._0024uke();
			ulong num2 = lBRechargeSignOperationalActivityBase._0024Eke();
			foreach (RechargeSignActivityInfo item2 in lBRechargeSignOperationalActivityBase._0024Vke())
			{
				if (!(dateTime < UnnaturalTimeCalculator._0024ENb(item2.LastSignTime)) && item2.SignedDays < num)
				{
					int num3 = item2.SignedDays + 1;
					m_dcBase._0024yEE(num2, item2.Id, num3, dateTime);
					_0024orB($"DailySignRechargeSignActivity sign insId:{num2} activeId:{lBRechargeSignOperationalActivityBase._0024eke()} signId:{item2.Id} day:{num3}");
				}
			}
		}
	}

	public bool _0024iae(out int p1)
	{
		if (!_0024mBe(OperationalActivityType.OperationalActivityType_SpringFestival, out p1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024YZD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		int p2 = iLBSpringFestivalOperationalBase._0024gKe();
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(p2);
		if (configDataSpringFestivalInfo == null)
		{
			p1 = 3101;
			return false;
		}
		if (ConfigDataFestiveValueInfo.GetMaxLevel(p2) > iLBSpringFestivalOperationalBase._0024hKe())
		{
			p1 = 6934;
			return false;
		}
		int decorateBoxNeedFestiveValue = configDataSpringFestivalInfo.DecorateBoxNeedFestiveValue;
		if (iLBSpringFestivalOperationalBase._0024GKe() < decorateBoxNeedFestiveValue)
		{
			p1 = 6933;
			return false;
		}
		if (_0024Iob._0024TiD())
		{
			p1 = 3001;
			return false;
		}
		p1 = 0;
		return true;
	}

	public void _0024Gae()
	{
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024YZD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalOperationalBase._0024gKe());
		_0024ele(-configDataSpringFestivalInfo.DecorateBoxNeedFestiveValue);
	}

	public void _0024rBe()
	{
		LBSpringFestivalOperationalActivityBase lBSpringFestivalOperationalActivityBase = _0024YZD<LBSpringFestivalOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		ulong p = lBSpringFestivalOperationalActivityBase._0024Eke();
		int num = lBSpringFestivalOperationalActivityBase._0024GKe();
		int num2 = lBSpringFestivalOperationalActivityBase._0024hKe();
		ConfigDataFestiveValueInfo config = ConfigDataFestiveValueInfo.GetConfig(lBSpringFestivalOperationalActivityBase._0024gKe(), num2);
		int p2 = num - config.NeedFestiveValue;
		int p3 = num2 + 1;
		m_dcBase._0024MEE(p, p3);
		m_dcBase._0024mEE(p, p2);
	}

	public bool _0024hae(out int p1)
	{
		if (!_0024mBe(OperationalActivityType.OperationalActivityType_SpringFestival, out p1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024YZD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (iLBSpringFestivalOperationalBase == null)
		{
			p1 = 6906;
			return false;
		}
		int p2 = iLBSpringFestivalOperationalBase._0024gKe();
		int num = iLBSpringFestivalOperationalBase._0024hKe();
		if (ConfigDataFestiveValueInfo.GetMaxLevel(p2) <= num)
		{
			p1 = 6932;
			return false;
		}
		ConfigDataFestiveValueInfo config = ConfigDataFestiveValueInfo.GetConfig(p2, num);
		if (config == null)
		{
			p1 = 3101;
			return false;
		}
		if (config.NeedFestiveValue > iLBSpringFestivalOperationalBase._0024GKe())
		{
			p1 = 6933;
			return false;
		}
		p1 = 0;
		return true;
	}

	public void _0024Gle(int p1)
	{
		m_dcBase._0024mEE(_0024zZD(OperationalActivityType.OperationalActivityType_SpringFestival)._0024Eke(), p1);
	}

	public bool _0024Hae(int p1, int p2, out int p3)
	{
		if (!_0024mBe(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance, out p3, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ILBSpringFestivalLionDanceOperationalActivityBase iLBSpringFestivalLionDanceOperationalActivityBase = _0024YZD<ILBSpringFestivalLionDanceOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance);
		if (!iLBSpringFestivalLionDanceOperationalActivityBase._0024bKe().Contains(p1))
		{
			p3 = 6940;
			return false;
		}
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalLionDanceOperationalActivityBase._0024Yke());
		if (configDataSpringFestivalInfo == null)
		{
			p3 = 3101;
			return false;
		}
		ConfigDataSpringFestivalLionDanceInfo configDataSpringFestivalLionDanceInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalLionDanceInfo(p1);
		if (configDataSpringFestivalLionDanceInfo == null)
		{
			p3 = 6938;
			return false;
		}
		if (iLBSpringFestivalLionDanceOperationalActivityBase._0024Zke() >= configDataSpringFestivalInfo.PlayLionDanceCount)
		{
			p3 = 6937;
			return false;
		}
		if (p2 >= configDataSpringFestivalLionDanceInfo.HighestScore)
		{
			p3 = 6939;
			return false;
		}
		if (_0024Iob._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024QBe(int p1, int p2, int p3, int p4, int p5)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("songConfId={0}, score={1}, evaluation={2}, blowCount={3}, batterCount={4}", p1, p2, p3, p4, p5);
		_0024OrB("CompletedLionDance: {0}", stringBuilder.ToString());
		ILBSpringFestivalLionDanceOperationalActivityBase iLBSpringFestivalLionDanceOperationalActivityBase = _0024YZD<ILBSpringFestivalLionDanceOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance);
		ulong p6 = iLBSpringFestivalLionDanceOperationalActivityBase._0024Eke();
		int num = iLBSpringFestivalLionDanceOperationalActivityBase._0024zke(p1);
		bool flag = false;
		if (!iLBSpringFestivalLionDanceOperationalActivityBase._0024aKe().Contains(p1))
		{
			m_dcBase._0024oEE(p6, p1, p2);
			flag = true;
			num = 0;
		}
		else
		{
			num = iLBSpringFestivalLionDanceOperationalActivityBase._0024zke(p1);
		}
		if (iLBSpringFestivalLionDanceOperationalActivityBase._0024zke(p1) < p2)
		{
			m_dcBase._0024NEE(p6, p1, p2);
		}
		int p7 = iLBSpringFestivalLionDanceOperationalActivityBase._0024zke(p1);
		int p8 = iLBSpringFestivalLionDanceOperationalActivityBase._0024Zke() + 1;
		m_dcBase._0024OEE(p6, p8);
		m_dcBase._0024pEE(p6, iLBSpringFestivalLionDanceOperationalActivityBase._0024AKe() + 1);
		ConfigDataMusicalSongInfo configDataMusicalSongInfo = ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(p1);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("bgm: ", p1.ToString());
		dictionary.Add("difficulty", configDataMusicalSongInfo.Difficulty.ToString());
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_MusicGame, null, ScoreChangeType.ScoreChangeType_None, p2, 0, num, p7, JsonConvert.SerializeObject(dictionary));
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.LionDanceCompleted, 5);
		objectGameEvent._0024iHb(0, p1);
		objectGameEvent._0024iHb(1, p3);
		objectGameEvent._0024iHb(2, p5);
		objectGameEvent._0024iHb(3, p4);
		objectGameEvent._0024iHb(4, flag);
		m_compEventPipeBase._0024StD(objectGameEvent);
	}

	public void _0024hle()
	{
		ulong p = _0024zZD(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance)._0024Eke();
		m_dcBase._0024REE(p, 0);
	}

	public bool _0024KBe(Dictionary<int, int> p1, out int p2, int p3)
	{
		if (p3 < 0)
		{
			_0024qrB("scoreOffset={0} invalid, it must be positive", p3);
			p2 = 6944;
			return false;
		}
		if (!_0024mBe(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney, out p2, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ILBSpringFestivalMakeMoneyOperationalActivityBase iLBSpringFestivalMakeMoneyOperationalActivityBase = _0024YZD<ILBSpringFestivalMakeMoneyOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney);
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalMakeMoneyOperationalActivityBase._0024CKe());
		if (configDataSpringFestivalInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (configDataSpringFestivalInfo.PlayMakeMoneyCount <= iLBSpringFestivalMakeMoneyOperationalActivityBase._0024eKe())
		{
			p2 = 6941;
			return false;
		}
		foreach (KeyValuePair<int, int> item in p1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiDropInfo(item.Key) == null)
			{
				p2 = 3101;
				return false;
			}
		}
		ConfigDataSpringFestivalMakeMoneyInfo value = ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalMakeMoneyInfo().FirstOrDefault().Value;
		if (value == null)
		{
			p2 = 3101;
			return false;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> kvPair in p1)
		{
			Id2Count id2Count = value.MonstersKilledLimitInfo.Find((Id2Count id2Count2) => id2Count2.Id == kvPair.Key);
			if (id2Count == null)
			{
				p2 = 6942;
				return false;
			}
			if (kvPair.Value < 0)
			{
				p2 = 6945;
				return false;
			}
			if (id2Count.Count <= kvPair.Value)
			{
				p2 = 6943;
				return false;
			}
			num += ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiDropInfo(kvPair.Key).Score * kvPair.Value;
		}
		num += p3;
		int maxScore = ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalMakeMoneyInfo().FirstOrDefault().Value.MaxScore;
		if (num >= maxScore || num < 0)
		{
			p2 = 6944;
			return false;
		}
		if (_0024Iob._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024lBe(int p1, int p2, int p3, out int p4, out int p5)
	{
		p4 = p1;
		p5 = p2;
		if (p3 <= 0)
		{
			return;
		}
		int num = ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiLevelInfo(p4)?.Exp ?? 0;
		if (num <= 0)
		{
			p5 = 0;
			return;
		}
		p5 = p3 + p2;
		while (p5 >= num)
		{
			p5 -= num;
			p4++;
			num = ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiLevelInfo(p4)?.Exp ?? 0;
			if (num <= 0)
			{
				p5 = 0;
				break;
			}
		}
	}

	public void _0024LBe(Dictionary<int, int> p1, int p2)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, int> item in p1)
		{
			stringBuilder.AppendFormat("monster Id={0}, kill count={1}", item.Key, item.Value);
		}
		stringBuilder.AppendFormat("score offset = {0}", p2);
		_0024OrB("CompletedMakeMoney: {0}", stringBuilder.ToString());
		ILBSpringFestivalMakeMoneyOperationalActivityBase iLBSpringFestivalMakeMoneyOperationalActivityBase = _0024YZD<ILBSpringFestivalMakeMoneyOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney);
		ulong p3 = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024Eke();
		int num = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024dKe();
		int p4 = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024DKe();
		int num2 = 0;
		int num3 = 0;
		foreach (KeyValuePair<int, int> item2 in p1)
		{
			ConfigDataTianLuNaCaiDropInfo configDataTianLuNaCaiDropInfo = ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiDropInfo(item2.Key);
			num3 += configDataTianLuNaCaiDropInfo.CollectedValue * item2.Value;
			num2 += configDataTianLuNaCaiDropInfo.Score * item2.Value;
		}
		num2 += p2;
		_0024lBe(num, p4, num3, out var p5, out var p6);
		m_dcBase._0024qEE(p3, p5);
		m_dcBase._0024QEE(p3, p6);
		int p7 = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024eKe() + 1;
		m_dcBase._0024REE(p3, p7);
		if (num2 > iLBSpringFestivalMakeMoneyOperationalActivityBase._0024EKe())
		{
			m_dcBase._0024PEE(p3, num2);
		}
		m_dcBase._0024rEE(p3, p1);
		m_dcBase._0024sEE(p3, iLBSpringFestivalMakeMoneyOperationalActivityBase._0024FKe() + 1);
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_MakeMoney, null, ScoreChangeType.ScoreChangeType_None, num2, 0, num, p5);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.MakeMoneyCompleted, 3);
		objectGameEvent._0024iHb(0, p5 - num);
		objectGameEvent._0024iHb(1, num2);
		objectGameEvent._0024iHb(2, p1);
		m_compEventPipeBase._0024StD(objectGameEvent);
	}

	public void _0024Hle()
	{
		ulong p = _0024zZD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney)._0024Eke();
		m_dcBase._0024REE(p, 0);
	}

	public void _0024ile(int p1)
	{
		ulong p2 = _0024zZD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney)._0024Eke();
		m_dcBase._0024qEE(p2, p1);
	}

	public bool _0024Iae(out int p1)
	{
		if (!_0024mBe(OperationalActivityType.OperationalActivityType_SpringFestival, out p1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024YZD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (iLBSpringFestivalOperationalBase == null)
		{
			p1 = 6906;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalOperationalBase._0024gKe()) == null)
		{
			p1 = 3101;
			return false;
		}
		if (!iLBSpringFestivalOperationalBase._0024JKe(out p1))
		{
			return false;
		}
		if (_0024Iob._0024TiD())
		{
			p1 = 3001;
			return false;
		}
		p1 = 0;
		return true;
	}

	public void _0024jae(bool p1)
	{
		LBSpringFestivalOperationalActivityBase lBSpringFestivalOperationalActivityBase = _0024YZD<LBSpringFestivalOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (lBSpringFestivalOperationalActivityBase != null)
		{
			m_dcBase._0024nEE(lBSpringFestivalOperationalActivityBase._0024Eke(), p1);
		}
	}

	public void _0024Jae(int p1, int p2)
	{
		LBSpringFestivalOperationalActivityBase lBSpringFestivalOperationalActivityBase = _0024YZD<LBSpringFestivalOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (lBSpringFestivalOperationalActivityBase != null)
		{
			m_dcBase._0024LEE(lBSpringFestivalOperationalActivityBase._0024Eke(), p1, p2);
		}
	}
}
