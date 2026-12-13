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

public abstract class GamePlayerCompOperationalActivityBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompOperationalActivityBase, IGamePlayerComp, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer, IGameEventPipeListener, ILBOperationalActivityEnv
{
	protected IGamePlayerEnvBase m_playerEnv;

	protected IOperationalActivityDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	private IGamePlayerCompBagBase _0024lNb;

	protected IGamePlayerConditionBase m_conditionBase;

	protected IGamePlayerCompSelectCardBase m_compSelectCardBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerBattleBase m_compBattleBase;

	protected IOperateLog m_operateLog;

	[CompilerGenerated]
	private Action<ILBOperationalActivityBase> _0024LNb;

	[CompilerGenerated]
	private Action<ILBOperationalActivityBase> _0024mNb;

	[CompilerGenerated]
	private Action<ILBOperationalActivityBase> _0024MNb;

	private static readonly HashSet<GameEventIdDefine> _0024nNb = new HashSet<GameEventIdDefine>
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
			Action<ILBOperationalActivityBase> action = _0024LNb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024LNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBOperationalActivityBase> action = _0024LNb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024LNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBOperationalActivityBase> EventOnRuntimeRemoveOperationActivity
	{
		[CompilerGenerated]
		add
		{
			Action<ILBOperationalActivityBase> action = _0024mNb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024mNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBOperationalActivityBase> action = _0024mNb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024mNb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBOperationalActivityBase> EventOnOperationalActivityStarted
	{
		[CompilerGenerated]
		add
		{
			Action<ILBOperationalActivityBase> action = _0024MNb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024MNb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBOperationalActivityBase> action = _0024MNb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024MNb, value2, action2);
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
		m_dcBase = _0024fQB()._0024mqd();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024lNb = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compGiftStoreBase = _0024fQB()._0024ypD<IGamePlayerCompGiftStoreBase>("GiftStore");
		m_compSelectCardBase = _0024fQB()._0024ypD<IGamePlayerCompSelectCardBase>("SelectCard");
		m_conditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_playerEnv = _0024fQB()._0024YpD();
		m_compMission = _0024fQB()._0024ypD<IGamePlayerCompMissionBase>("Mission");
		m_compDataStatisticsBase = _0024fQB()._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compMailBase = _0024fQB()._0024ypD<IGamePlayerCompMailBase>("Mail");
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			DateTime dateTime = m_compBasicCtxBase._0024NTd();
			foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
			{
				if (item._0024tIe(dateTime))
				{
					item._0024YIe();
				}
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
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compEventPipeBase._0024PsD(this);
		_0024hDc();
		_0024FDc();
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		_0024WDc(dateTime);
	}

	public override string GetName()
	{
		return "OperationalActivity";
	}

	public ILBOperationalActivityBase _0024BJe(int _1)
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024TYD(OperationalActivityType.OperationalActivityType_OmenSelectCard);
		if (enumerable == null)
		{
			return null;
		}
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = item._0024QIe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.FirstOrDefault().P1 == _1)
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024Yae(int _1)
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024TYD(OperationalActivityType.OperationalActivityType_SelectCard);
		if (enumerable == null)
		{
			return null;
		}
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = item._0024QIe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.FirstOrDefault().P1 == _1)
			{
				return item;
			}
		}
		return null;
	}

	public bool _0024kAe(OperationalActivityType _1, out int _1, ActivtyOpenLimitFlag _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024xYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		return _0024cDc(iLBOperationalActivityBase, out _1, _1);
	}

	public bool _0024KAe(int _1, out int _1, ActivtyOpenLimitFlag _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		return _0024cDc(iLBOperationalActivityBase, out _1, _1);
	}

	public GameFunctionType _0024lAe(OperationalActivityType _1)
	{
		GameFunctionType result = GameFunctionType.GameFunctionType_OperationalActivity;
		switch (_1)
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
			KeyValuePair<int, ConfigDataIntegrationActivityFuncRed> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataIntegrationActivityFuncRed().LastOrDefault((KeyValuePair<int, ConfigDataIntegrationActivityFuncRed> keyValuePair2) => keyValuePair2.Value.ActivityType == _1);
			if (keyValuePair.Key > 0)
			{
				return keyValuePair.Value.GameFunctionType;
			}
			break;
		}
		}
		return result;
	}

	public bool _0024LAe(int _1, out int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		if (!iLBOperationalActivityBase._0024QIe().IsResident)
		{
			_1 = 6956;
			return false;
		}
		if (iLBOperationalActivityBase._0024XIe())
		{
			_1 = 6954;
			return false;
		}
		if (!_0024lNb._0024ShD(iLBOperationalActivityBase._0024QIe().ResidentUnlockItem))
		{
			_1 = 3002;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024cDc(ILBOperationalActivityBase _1, out int _1, ActivtyOpenLimitFlag _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = 6906;
			return false;
		}
		if (!Enum.IsDefined(typeof(ActivtyOpenLimitFlag), _1))
		{
			_1 = int.MinValue;
			return false;
		}
		OperationalActivityType operationalActivityType = _1._0024qIe();
		GameFunctionType gameFunctionType = _0024lAe(operationalActivityType);
		if (gameFunctionType != GameFunctionType.GameFunctionType_None && !m_compBasicCtxBase._0024RID(gameFunctionType))
		{
			_1 = 2019;
			return false;
		}
		if (_1._0024xIe())
		{
			_1 = 6928;
			return false;
		}
		if (!_1._0024XIe())
		{
			_1 = 6915;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (!_1._0024VIe(dateTime))
		{
			_1 = 6915;
			return false;
		}
		if (_1 == ActivtyOpenLimitFlag.InOperation && _1._0024uIe(dateTime))
		{
			_1 = 6916;
			return false;
		}
		if (_1 == ActivtyOpenLimitFlag.RewardEnd && _1._0024UIe(dateTime))
		{
			_1 = 6916;
			return false;
		}
		return true;
	}

	public IEnumerable<ILBOperationalActivityBase> _0024tYD()
	{
		return m_lbOperationalActivityBase;
	}

	public IEnumerable<ILBOperationalActivityBase> _0024TYD(OperationalActivityType _1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024qIe() == _1)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<ILBOperationalActivityBase> _0024uYD(OperationalActivityType _1, ActivtyOpenLimitFlag _1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024qIe() == _1 && _0024cDc(item, out var _, _1))
			{
				yield return item;
			}
		}
	}

	public ILBOperationalActivityBase _0024UYD(OperationalActivityType _1, ActivtyOpenLimitFlag _1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024qIe() == _1 && _0024cDc(item, out var _, _1))
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024vYD(ulong _1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024PIe() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024VYD(int _1, Predicate<ILBOperationalActivityBase> _1 = null)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024pIe() == _1 && (_1 == null || _1(item)))
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024wYD(int _1, ActivtyOpenLimitFlag _1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024pIe() == _1 && _0024cDc(item, out var _, _1))
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024xYD(OperationalActivityType _1, Predicate<ILBOperationalActivityBase> _1 = null)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024qIe() == _1 && (_1 == null || _1(item)))
			{
				return item;
			}
		}
		return null;
	}

	public T _0024WYD<T>(OperationalActivityType _1) where T : class, ILBOperationalActivityBase
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024qIe() == _1)
			{
				return item as T;
			}
		}
		return null;
	}

	public bool _0024XYD()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024CDc();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
		{
			return true;
		}
		return false;
	}

	public bool _0024yYD()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024CDc();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024nIe())
		{
			return true;
		}
		return false;
	}

	public bool _0024YYD()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024CDc();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024nIe() && iLBMissionOperationalActivityBase._0024MIe(0))
		{
			return true;
		}
		return false;
	}

	public bool _0024zYD(int _1, out int _1)
	{
		_1 = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		if (!OperationalActivityHelper._0024vjb(iLBOperationalActivityBase._0024QIe()))
		{
			_1 = 6920;
			return false;
		}
		_0024sDc(iLBOperationalActivityBase._0024PIe());
		return true;
	}

	public void _0024ZYD(bool _1)
	{
		m_dcBase._0024QdE(_1);
	}

	public bool _0024azD()
	{
		return m_dcBase._0024rdE();
	}

	private ILBMissionOperationalActivityBase _0024CDc()
	{
		return _0024xYD(OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow) as ILBMissionOperationalActivityBase;
	}

	protected ILBMissionOperationalActivityBase _0024dDc()
	{
		return _0024xYD(OperationalActivityType.OperationalActivityType_Survey) as ILBMissionOperationalActivityBase;
	}

	public bool _0024DDc()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024dDc();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
		{
			return true;
		}
		return false;
	}

	public bool _0024AzD(ulong _1, int _1, List<ProDictionary> _1, out int _1)
	{
		_1 = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024vYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6916;
			return false;
		}
		if (_1 < 0 || _1 >= iLBOperationalActivityBase._0024QIe().Reward.Count)
		{
			_1 = -33;
			return false;
		}
		if (iLBOperationalActivityBase._0024QIe().IsRechargeRebatesMultiRewardMode(_1))
		{
			int num = -1;
			foreach (ProDictionary item in _1)
			{
				if (item.Key == 1)
				{
					num = item.Value;
					break;
				}
			}
			if (num == -1)
			{
				_1 = -33;
				return false;
			}
			int rechargeRebatesMultiRewards = iLBOperationalActivityBase._0024QIe().GetRechargeRebatesMultiRewards(_1);
			ConfigDataRechargeRebatesMultiRewardsInfo configDataRechargeRebatesMultiRewardsInfo = ConfigDataLoader.Instance.GetConfigDataRechargeRebatesMultiRewardsInfo(rechargeRebatesMultiRewards);
			if (configDataRechargeRebatesMultiRewardsInfo == null)
			{
				_1 = 6957;
				return false;
			}
			if (!configDataRechargeRebatesMultiRewardsInfo.MultiRewards.Contains(num))
			{
				_1 = 6957;
				return false;
			}
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (!iLBOperationalActivityBase._0024VIe(dateTime))
		{
			_1 = 6915;
			return false;
		}
		if (!(iLBOperationalActivityBase is ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase))
		{
			_1 = -33;
			return false;
		}
		if (!iLBMissionOperationalActivityBase._0024KIe(_1))
		{
			_1 = 6912;
			return false;
		}
		if (!iLBMissionOperationalActivityBase._0024mIe(_1))
		{
			_1 = 6900;
			return false;
		}
		if (iLBMissionOperationalActivityBase._0024MIe(_1))
		{
			_1 = 6901;
			return false;
		}
		if (_0024lNb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	public bool _0024bzD(ulong _1, int _1)
	{
		m_dcBase._0024NdE(_1, _1, OperationalActivityMissionStatus.GetReward);
		return true;
	}

	protected ILBTurntableOperationalActivityBase _0024eDc(int _1)
	{
		if (!(_0024VYD(_1) is ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase) || iLBTurntableOperationalActivityBase._0024qIe() != OperationalActivityType.OperationalActivityType_FateTurntableActivity)
		{
			return null;
		}
		return iLBTurntableOperationalActivityBase;
	}

	public bool _0024BzD(int _1, out int _1)
	{
		ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase = _0024eDc(_1);
		if (iLBTurntableOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (!iLBTurntableOperationalActivityBase._0024tIe(dateTime))
		{
			_1 = 6907;
			return false;
		}
		int num = iLBTurntableOperationalActivityBase._0024bje();
		ConfigDataFateTurntablePool configDataFateTurntablePool = ConfigDataLoader.Instance.GetConfigDataFateTurntablePool(num);
		if (configDataFateTurntablePool == null)
		{
			_1 = 3101;
			return false;
		}
		if (iLBTurntableOperationalActivityBase._0024aje() >= configDataFateTurntablePool.LotteryTime)
		{
			_1 = 6917;
			return false;
		}
		ConfigDataFateTurntableLotteryCostInfo configDataFateTurntableLotteryCostInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableLotteryCostInfo(iLBTurntableOperationalActivityBase._0024aje() + 1);
		if (!m_compBasicCtxBase._0024PjD(configDataFateTurntableLotteryCostInfo.CurrencyType, configDataFateTurntableLotteryCostInfo.Cost))
		{
			_1 = 2008;
			return false;
		}
		if (_0024lNb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024EDc()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024tIe(dateTime))
			{
				item._0024YIe();
			}
		}
	}

	private void _0024fDc(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_OmenSelectCard && !m_dcBase._0024UdE().Contains(_1._0024pIe()))
		{
			_0024gQB($"OnActivityRewardEnd Disposable Operational id={_1._0024pIe()} Done");
			m_dcBase._0024FDE(_1._0024pIe());
		}
	}

	private void _0024FDc()
	{
		foreach (ILBOperationalActivityBase item in _0024TYD(OperationalActivityType.OperationalActivityType_OmenSelectCard))
		{
			if (!item._0024xIe() && !item._0024XIe() && item._0024QIe() != null)
			{
				int p = item._0024QIe().OperationalActivityParms.First().P1;
				RepeatedField<ConditionInfo> unLockCondition = ConfigDataHelper.ConfigDataLoader.GetConfigDataCardPoolInfo(p).UnLockCondition;
				if (m_conditionBase._0024aPD(unLockCondition, out var _))
				{
					_0024GDc(item);
				}
			}
		}
	}

	private bool _0024gDc(GameEventIdDefine _1)
	{
		return _0024nNb.Contains(_1);
	}

	private void _0024GDc(ILBOperationalActivityBase _1)
	{
		ActivityParam activityParam = ConfigDataHelper.ConfigDataLoader.GetConfigDataOperationalActivityInfo(_1._0024pIe()).OperationalActivityParms.FirstOrDefault();
		if (activityParam != null)
		{
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCardPoolInfo(activityParam.P1);
			DateTime dateTime = m_playerEnv._0024NTd();
			DateTime dateTime2 = dateTime.AddDays(configDataCardPoolInfo.Duration);
			ulong num = _1._0024PIe();
			m_dcBase._0024udE(num, _1: true);
			m_dcBase._0024KdE(num, dateTime);
			m_dcBase._0024ldE(num, dateTime2);
			m_dcBase._0024LdE(num, dateTime2);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.CardPoolOpen, configDataCardPoolInfo.ID));
			_0024gQB($"UpdateOmenSelectCardActivityInfo Open OmenSelectCard InsId={_1._0024PIe()}, ActivityId={_1._0024pIe()}");
		}
	}

	private void _0024hDc()
	{
		List<OperationalActivityInfoBase> list = null;
		foreach (OperationalActivityInfoBase item in m_dcBase._0024JdE())
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024RDc(item);
			if (iLBOperationalActivityBase != null)
			{
				_0024xDc(iLBOperationalActivityBase);
				iLBOperationalActivityBase._0024OIe();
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
			_0024YDc(item2.InstanceId, item2.ActivityId);
		}
	}

	private ILBOperationalActivityBase _0024HDc(OperationalActivityInfoBase _1)
	{
		return new LBOperationalActivityBase(_1, this);
	}

	private ILBMissionOperationalActivityBase _0024iDc(MissionOperationalActivityInfo _1)
	{
		return new LBMissionOperationalActivityBase(_1, this);
	}

	private ILBTurntableOperationalActivityBase _0024IDc(TurntableOperationalActivityInfo _1)
	{
		return new LBTurntableOperationalActivityBase(_1, this);
	}

	private ILBShowOperationalActivityBase _0024jDc(ShowOperationalActivityInfo _1)
	{
		return new LBShowOperationalActivityBase(_1, this);
	}

	private ILBRechargeBenefitOperationalActivityBase _0024JDc(RechargeBenefitOperationActivityInfo _1)
	{
		return new LBRechargeBenefitOperationalActivityBase(_1, this);
	}

	private LBShareOperationalActivityBase _0024kDc(ShareOperationalActivityInfo _1)
	{
		return new LBShareOperationalActivityBase(_1, this);
	}

	private LBBackFlowOperationalActivityBase _0024KDc(BackFlowOperationalActivityInfo _1)
	{
		return new LBBackFlowOperationalActivityBase(_1, this);
	}

	private LBSpringFestivalOperationalActivityBase _0024lDc(SpringFestivalActivityInfo _1)
	{
		return new LBSpringFestivalOperationalActivityBase(_1, this);
	}

	private LBSpringFestivalLionDanceOperationalActivityBase _0024LDc(LionDanceInfo _1)
	{
		return new LBSpringFestivalLionDanceOperationalActivityBase(_1, this);
	}

	private LBSpringFestivalMakeMoneyOperationalActivityBase _0024mDc(MakeMoneyInfo _1)
	{
		return new LBSpringFestivalMakeMoneyOperationalActivityBase(_1, this);
	}

	private LBEnchantmentScrollSelectOperationalActivityBase _0024MDc(EnchantmentScrollSelectActivityInfo _1)
	{
		return new LBEnchantmentScrollSelectOperationalActivityBase(_1, this);
	}

	private LBGuildConveneOperationalActivityBase _0024nDc(ConveneOperationalActivityInfo _1)
	{
		return new LBGuildConveneOperationalActivityBase(_1, this);
	}

	private LBFreeTenSelectOperationalActivity _0024NDc(FreeTenSelectOperationalActivityInfo _1)
	{
		return new LBFreeTenSelectOperationalActivity(_1, this);
	}

	private ILBRechargeSignOperationalActivityBase _0024oDc(RechargeSignOperationalActivityInfo _1)
	{
		return new LBRechargeSignOperationalActivityBase(_1, this);
	}

	private ILBOperationalActivityBase _0024ODc(OperationalActivityInfoBase _1)
	{
		return new LBFeiHuaLingOperationalActivity(_1, this);
	}

	private ILBOperationalActivityBase _0024pDc(OperationalActivityInfoBase _1)
	{
		return new LBJinDanZengLiOperationalActivity(_1, this);
	}

	private ILBOperationalActivityBase _0024PDc(LinearGiftOperationalActivityInfo _1)
	{
		return new LBLinearGiftOperationalActivityBase(_1, this);
	}

	private ILBOperationalActivityBase _0024qDc(AccumulateSelectCardActivityInfo _1)
	{
		return new LBAccumulateSelectCardOperationalActivityBase(_1, this);
	}

	private ILBOperationalActivityBase _0024QDc(SelectWishJewelryActivityInfo _1)
	{
		return new LBSelectWishJewelryOperationalActivityBase(_1, this);
	}

	private ILBOperationalActivityBase _0024rDc(CharacterSkinReClaimActivityInfo _1)
	{
		return new LBCharacterSkinReClaimOperationalActivityBase(_1, this);
	}

	protected ILBOperationalActivityBase _0024RDc(OperationalActivityInfoBase _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = null;
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1.ActivityId);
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
			if (!(_1 is MissionOperationalActivityInfo missionOperationalActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024iDc(missionOperationalActivityInfo);
			m_compEventPipeBase._0024PsD(iLBOperationalActivityBase as LBMissionOperationalActivityBase);
			break;
		case OperationalActivityType.OperationalActivityType_FateTurntableActivity:
			if (!(_1 is TurntableOperationalActivityInfo turntableOperationalActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024IDc(turntableOperationalActivityInfo);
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
			if (!(_1 is ShowOperationalActivityInfo showOperationalActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024jDc(showOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_RechargeBenefit:
			if (!(_1 is RechargeBenefitOperationActivityInfo rechargeBenefitOperationActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024JDc(rechargeBenefitOperationActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_ShareActivity:
			if (!(_1 is ShareOperationalActivityInfo shareOperationalActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024kDc(shareOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_BackFlow:
			if (!(_1 is BackFlowOperationalActivityInfo backFlowOperationalActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024KDc(backFlowOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			if (!(_1 is SpringFestivalActivityInfo springFestivalActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024lDc(springFestivalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
			if (!(_1 is LionDanceInfo lionDanceInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024LDc(lionDanceInfo);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
			if (!(_1 is MakeMoneyInfo makeMoneyInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024mDc(makeMoneyInfo);
			break;
		case OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect:
			if (!(_1 is EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024MDc(enchantmentScrollSelectActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_GuildConvene:
			if (!(_1 is ConveneOperationalActivityInfo conveneOperationalActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024nDc(conveneOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			if (!(_1 is FreeTenSelectOperationalActivityInfo freeTenSelectOperationalActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024NDc(freeTenSelectOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_RechargeSign:
			if (!(_1 is RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024oDc(rechargeSignOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_FeiHuaLing:
			iLBOperationalActivityBase = _0024ODc(_1);
			break;
		case OperationalActivityType.OperationalActivityType_LinearGift:
			if (!(_1 is LinearGiftOperationalActivityInfo linearGiftOperationalActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024PDc(linearGiftOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_ShenLinJinDanZengLi:
			iLBOperationalActivityBase = _0024pDc(_1);
			break;
		case OperationalActivityType.OperationalActivityType_AccumulateSelectCard:
			if (!(_1 is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024qDc(accumulateSelectCardActivityInfo);
			m_compEventPipeBase._0024PsD(iLBOperationalActivityBase as LBAccumulateSelectCardOperationalActivityBase);
			break;
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			if (!(_1 is SelectWishJewelryActivityInfo selectWishJewelryActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024QDc(selectWishJewelryActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_CharacterSkinReClaim:
			if (!(_1 is CharacterSkinReClaimActivityInfo characterSkinReClaimActivityInfo))
			{
				_0024HQB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024rDc(characterSkinReClaimActivityInfo);
			break;
		default:
			iLBOperationalActivityBase = _0024HDc(_1);
			break;
		}
		return iLBOperationalActivityBase;
	}

	protected bool _0024sDc(ulong _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024vYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		if (iLBOperationalActivityBase is IGameEventPipeListener gameEventPipeListener)
		{
			m_compEventPipeBase._0024qsD(gameEventPipeListener);
		}
		_0024fDc(iLBOperationalActivityBase);
		_0024XDc(iLBOperationalActivityBase);
		_0024gQB("RemoveOperationalActivity Success! UserId={0}, ActivityId={1} InstanceId={2} ShowTime={3} StartTime={4} EndTime={5} RewardTime={6}", m_compBasicCtxBase._0024ojD(), iLBOperationalActivityBase._0024pIe(), iLBOperationalActivityBase._0024PIe(), iLBOperationalActivityBase._0024rIe(), iLBOperationalActivityBase._0024RIe(), iLBOperationalActivityBase._0024sIe(), iLBOperationalActivityBase._0024SIe());
		return true;
	}

	protected void _0024SDc(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024VYD(_1);
		GameFunctionType gameFunctionType = _0024lAe(iLBOperationalActivityBase._0024qIe());
		_0024lNb._0024PhD(iLBOperationalActivityBase._0024QIe().ResidentUnlockItem, gameFunctionType);
		m_dcBase._0024udE(iLBOperationalActivityBase._0024PIe(), _1: true);
	}

	protected void _0024tDc()
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.WeChatOfficialAccountsFollow);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	protected void _0024TDc(int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SurveyCommit, _1);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	private void _0024uDc(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_OmenSelectCard)
		{
			_0024FDc();
		}
	}

	public bool _0024cJe(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_0024hQB("GmRemoveOperationalActivityById failed, not existed, acitivityId={0}", _1);
			return false;
		}
		return _0024sDc(iLBOperationalActivityBase._0024PIe());
	}

	public void _0024CJe(int _1)
	{
		m_dcBase._0024TdE(_1);
	}

	public bool _0024dJe(int _1, out int _1)
	{
		if (_0024azD())
		{
			_1 = 6924;
			return false;
		}
		if (!(_0024UYD(OperationalActivityType.OperationalActivityType_BackFlow, ActivtyOpenLimitFlag.InOperation) is ILBBackFlowOperationalActivityBase iLBBackFlowOperationalActivityBase))
		{
			_1 = 6906;
			return false;
		}
		BackFlowActivityInfo backFlowActivityInfo = iLBBackFlowOperationalActivityBase._0024fIe();
		backFlowActivityInfo.OfflineDays = _1;
		m_dcBase._0024RdE(iLBBackFlowOperationalActivityBase._0024PIe(), backFlowActivityInfo);
		_1 = 0;
		return true;
	}

	private void _0024UDc()
	{
		_0024Bec();
	}

	protected void _0024vDc(ILBOperationalActivityBase _1)
	{
		if (_0024mNb != null)
		{
			_0024mNb(_1);
		}
	}

	protected bool _0024VDc(OperationalActivityInfoBase _1, out ILBOperationalActivityBase _1)
	{
		_1 = null;
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1.ActivityId);
		if (configDataOperationalActivityInfo == null)
		{
			_0024HQB("AddNewOperationalActivity GetConfigDataOperationalActivityInfo Failed,UserIdID={0} ActivityId={1}", m_compBasicCtxBase._0024ojD(), _1.ActivityId);
			return false;
		}
		_0024yDc(_1);
		_1 = _0024RDc(_1);
		if (_1 == null)
		{
			_0024HQB("AddNewOperationalActivity CreateLBOperationalActivity Failed,UserIdID={0} ActivityId={1}", m_compBasicCtxBase._0024ojD(), _1.ActivityId);
			return false;
		}
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_OmenSelectCard || (configDataOperationalActivityInfo.IsResident && configDataOperationalActivityInfo.ResidentUnlockItem.Count > 0))
		{
			m_dcBase._0024udE(_1._0024PIe(), _1: false);
		}
		_0024xDc(_1);
		_1._0024OIe();
		_0024wDc(_1);
		if (_0024LNb != null)
		{
			_0024LNb(_1);
			_0024uDc(_1);
		}
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.OperationalActivityAdded, _1._0024pIe()));
		return true;
	}

	private void _0024wDc(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024qIe() == OperationalActivityType.OperationalActivityType_AccumulateDaysLogin && !_1._0024WIe())
		{
			DateTime dateTime = m_compBasicCtxBase._0024NTd();
			if (dateTime.Hour >= 5 && _1._0024tIe(dateTime) && !m_compBasicCtxBase._0024xID() && _1 is ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase)
			{
				iLBMissionOperationalActivityBase._0024oIe();
			}
		}
	}

	private void _0024WDc(DateTime _1)
	{
		List<ulong> list = new List<ulong>();
		foreach (ILBOperationalActivityBase item in _0024tYD())
		{
			if (item._0024XIe())
			{
				item._0024wIe();
				if (item._0024UIe(_1))
				{
					list.Add(item._0024PIe());
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (ulong item2 in list)
		{
			_0024sDc(item2);
		}
	}

	protected void _0024xDc(ILBOperationalActivityBase _1)
	{
		m_lbOperationalActivityBase.Add(_1);
	}

	protected void _0024XDc(ILBOperationalActivityBase _1)
	{
		m_lbOperationalActivityBase.Remove(_1);
		ulong num = _1._0024PIe();
		int num2 = _1._0024pIe();
		_0024YDc(num, num2);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.OperationalActivityRemoved, num2));
		_0024vDc(_1);
	}

	protected void _0024yDc(OperationalActivityInfoBase _1)
	{
		m_dcBase._0024IdE(_1);
	}

	protected void _0024YDc(ulong _1, int _1)
	{
		m_dcBase._0024jdE(_1);
		m_compGiftStoreBase._0024MzD(_1);
		m_compSelectCardBase._0024Ole(_1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024nNb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (!_0024gDc(_1.m_eventId))
		{
			return;
		}
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.RiftSectionPass:
			_0024FDc();
			break;
		case GameEventIdDefine.RefreshWeeklyMission:
			_0024UDc();
			break;
		case GameEventIdDefine.BuyItemFromGiftStore:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024Cec(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.PlayerLogin:
			_0024Dec();
			break;
		}
	}

	public bool _0024zae(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1, out int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024vYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6916;
			return false;
		}
		if (!iLBOperationalActivityBase._0024VIe(m_compBasicCtxBase._0024NTd()))
		{
			_1 = 6915;
			return false;
		}
		if (!(iLBOperationalActivityBase is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			_1 = -33;
			return false;
		}
		if (!iLBAccumulateSelectCardOperationalActivityBase._0024cIe(_1, _1, out _1))
		{
			return false;
		}
		if (_0024lNb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Zae(ulong _1, out int _1)
	{
		_1 = 0;
		ConfigDataItemInfo configDataItemInfo = null;
		int num = 0;
		int num2 = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024vYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		if (!(iLBOperationalActivityBase is LBCharacterSkinReClaimOperationalActivityBase lBCharacterSkinReClaimOperationalActivityBase))
		{
			_1 = 6906;
			return false;
		}
		if (!lBCharacterSkinReClaimOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
		{
			_1 = 6907;
			return false;
		}
		if (iLBOperationalActivityBase._0024QIe().OperationalActivityParms.Count <= 0)
		{
			_1 = -111;
			return false;
		}
		int p = iLBOperationalActivityBase._0024QIe().OperationalActivityParms.get_Item(0).P1;
		configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p);
		if (configDataItemInfo == null || configDataItemInfo.ItemType != ItemType.ItemType_CharacterSkin)
		{
			_1 = -111;
			return false;
		}
		num = configDataItemInfo.FunParams.get_Item(0);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataItemInfo.FunParams.get_Item(0));
		if (configDataCharacterShowInfo == null)
		{
			_1 = -111;
			return false;
		}
		num2 = configDataCharacterShowInfo.OwnerCharId;
		IStaticActor staticActor = m_compCharacterBase._0024qmD(num2);
		if (staticActor != null && staticActor._0024Lld().Contains(num))
		{
			_1 = 3237;
			return false;
		}
		BagItem bagItem = _0024lNb._0024jhD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
		if (bagItem != null && bagItem.m_count > 0)
		{
			_1 = 6961;
			return false;
		}
		if ((_0024vYD(_1) as ILBCharacterSkinReClaimOperationalActivityBase)._0024Bje())
		{
			_1 = 6959;
			return false;
		}
		foreach (Mail item in m_compMailBase._0024fxD())
		{
			if (item._0024ljb() || !item._0024QHd())
			{
				continue;
			}
			foreach (ItemInfo item2 in item._0024sHd())
			{
				if (item2.ItemId == configDataItemInfo.ID)
				{
					_1 = 6960;
					return false;
				}
			}
		}
		return true;
	}

	protected void _0024zDc(ulong _1)
	{
		if (_0024vYD(_1) is ILBCharacterSkinReClaimOperationalActivityBase iLBCharacterSkinReClaimOperationalActivityBase)
		{
			iLBCharacterSkinReClaimOperationalActivityBase._0024cje();
		}
	}

	public void _0024DJe()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024xYD(OperationalActivityType.OperationalActivityType_AccumulateSelectCard);
		if (iLBOperationalActivityBase != null)
		{
			m_dcBase._0024lDE(iLBOperationalActivityBase._0024PIe());
		}
	}

	protected void _0024ZDc(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1, int _1 = 0)
	{
		if (_0024vYD(_1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase)
		{
			switch (_1)
			{
			case AccumulateSelectCardReceiveRewardType.PhaseReward:
				m_dcBase._0024kDE(_1, _1, _1: true);
				break;
			case AccumulateSelectCardReceiveRewardType.MilestoneReward:
			{
				AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo2 = iLBAccumulateSelectCardOperationalActivityBase._0024DIe(_1);
				m_dcBase._0024KDE(_1, _1, _1: true, accumulateSelectCardMilestoneInfo2.ClaimedTopRewardIndex);
				break;
			}
			case AccumulateSelectCardReceiveRewardType.MilestoneNodeReward:
			{
				AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = iLBAccumulateSelectCardOperationalActivityBase._0024DIe(_1);
				m_dcBase._0024KDE(_1, _1, accumulateSelectCardMilestoneInfo.HasClaimedMilestoneReward, _1);
				break;
			}
			default:
				_0024HQB("GamePlayerCompOperationalActivityBase::OnAccumulateSelectCardReceiveRewards Unknown AccumulateSelectCardReceiveRewardType");
				break;
			}
		}
	}

	public bool _0024czD(out int _1)
	{
		if (!_0024kAe(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024WYD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = iLBEnchantmentScrollSelectOperationalActivityBase._0024HIe();
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024FIe() <= 0 && !_0024lNb._0024ShD(configDataEnchantmentScrollSelectInfo.NeedItems))
		{
			_1 = 3002;
			return false;
		}
		if (_0024lNb._0024QhD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024CzD(int _1, out int _1)
	{
		if (!_0024kAe(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024WYD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = iLBEnchantmentScrollSelectOperationalActivityBase._0024HIe();
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024hIe(_1))
		{
			_1 = 6946;
			return false;
		}
		if (_1 < 0 || _1 >= configDataEnchantmentScrollSelectInfo.SelectTimesRewardInfos.Count)
		{
			_1 = -33;
			return false;
		}
		SelectTimesRewardInfo selectTimesRewardInfo = configDataEnchantmentScrollSelectInfo.SelectTimesRewardInfos.get_Item(_1);
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024gIe() < selectTimesRewardInfo.SelectTimes)
		{
			_1 = 6947;
			return false;
		}
		if (_0024lNb._0024QhD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024aec()
	{
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024WYD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = iLBEnchantmentScrollSelectOperationalActivityBase._0024HIe();
		int num = 1;
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024FIe() <= 0)
		{
			num = 0;
			_0024lNb._0024PhD(configDataEnchantmentScrollSelectInfo.NeedItems, GameFunctionType.GameFunctionType_EnchantmentScrollSelect);
		}
		m_dcBase._0024cDE(iLBEnchantmentScrollSelectOperationalActivityBase._0024PIe(), 1, num);
	}

	protected void _0024Aec(int _1)
	{
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024WYD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		m_dcBase._0024CDE(iLBEnchantmentScrollSelectOperationalActivityBase._0024PIe(), _1);
	}

	private int _0024eJe()
	{
		return m_compBasicCtxBase._0024uiD();
	}

	int ILBOperationalActivityEnv._0024ZJe()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eJe
		return this._0024eJe();
	}

	private DateTime _0024EJe()
	{
		return m_compBasicCtxBase._0024NTd();
	}

	DateTime ILBOperationalActivityEnv._0024ake()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EJe
		return this._0024EJe();
	}

	public DateTime _0024fJe()
	{
		return m_compBasicCtxBase._0024cID();
	}

	private bool _0024FJe(int _1)
	{
		return m_compMission._0024rxD(_1);
	}

	bool ILBOperationalActivityEnv._0024Ake(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FJe
		return this._0024FJe(_1);
	}

	private void _0024gJe(ILBMissionOperationalActivityBase _1, int _1)
	{
		m_dcBase._0024NdE(_1._0024PIe(), _1, OperationalActivityMissionStatus.Completed);
	}

	void ILBOperationalActivityEnv._0024bke(ILBMissionOperationalActivityBase _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gJe
		this._0024gJe(_1, _1);
	}

	private void _0024GJe(ILBMissionOperationalActivityBase _1, int _1, int _1)
	{
		m_dcBase._0024ndE(_1._0024PIe(), _1, _1);
	}

	void ILBOperationalActivityEnv._0024Bke(ILBMissionOperationalActivityBase _1, int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GJe
		this._0024GJe(_1, _1, _1);
	}

	private void _0024hJe()
	{
		_0024Dec();
	}

	void ILBOperationalActivityEnv._0024cke()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hJe
		this._0024hJe();
	}

	private bool _0024HJe(int _1, out ILBGamePlayerProcessingMissionBase _1, out int _1, bool _1, bool _1)
	{
		return m_compMission._0024TXD(_1, out _1, out _1, _1, _1);
	}

	bool ILBOperationalActivityEnv._0024Cke(int _1, out ILBGamePlayerProcessingMissionBase _1, out int _1, bool _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HJe
		return this._0024HJe(_1, out _1, out _1, _1, _1);
	}

	private void _0024iJe(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024qIe() == OperationalActivityType.OperationalActivityType_BackFlow)
		{
			DateTime dateTime = UnnaturalTimeCalculator._0024vMb(m_compBasicCtxBase._0024NTd());
			m_dcBase._0024sdE(_1._0024PIe(), dateTime);
		}
	}

	void ILBOperationalActivityEnv._0024dke(ILBOperationalActivityBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iJe
		this._0024iJe(_1);
	}

	private void _0024IJe(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024qIe() == OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney)
		{
			m_dcBase._0024bDE(_1._0024PIe(), 0);
		}
	}

	void ILBOperationalActivityEnv._0024Dke(ILBOperationalActivityBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IJe
		this._0024IJe(_1);
	}

	private void _0024jJe(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024qIe() == OperationalActivityType.OperationalActivityType_SpringFestivalLionDance)
		{
			m_dcBase._0024ydE(_1._0024PIe(), 0);
		}
	}

	void ILBOperationalActivityEnv._0024eke(ILBOperationalActivityBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jJe
		this._0024jJe(_1);
	}

	private bool _0024JJe(int _1)
	{
		GiftStoreItem giftStoreItem = m_compGiftStoreBase._0024lzD(_1);
		if (giftStoreItem == null || giftStoreItem.BoughtNum == 0)
		{
			return false;
		}
		return true;
	}

	bool ILBOperationalActivityEnv._0024Eke(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JJe
		return this._0024JJe(_1);
	}

	public void _0024kJe(ILBOperationalActivityBase _1, int _1, int _1)
	{
		if (_1 != null && _1._0024qIe() == OperationalActivityType.OperationalActivityType_AccumulateSelectCard)
		{
			m_dcBase._0024jDE(_1._0024PIe(), _1, _1);
		}
	}

	public void _0024KJe(ILBOperationalActivityBase _1, int _1, DateTime _1)
	{
		if (_1 != null && _1._0024qIe() == OperationalActivityType.OperationalActivityType_AccumulateSelectCard)
		{
			m_dcBase._0024JDE(_1._0024PIe(), _1, _1);
		}
	}

	public void _0024lJe(ILBOperationalActivityBase _1, int _1)
	{
		if (_1 != null && _1._0024qIe() == OperationalActivityType.OperationalActivityType_SelectWishJewelry)
		{
			m_dcBase._0024LDE(_1._0024PIe(), _1);
		}
	}

	public void _0024LJe(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024qIe() == OperationalActivityType.OperationalActivityType_SelectWishJewelry)
		{
			m_dcBase._0024mDE(_1._0024PIe());
		}
	}

	public void _0024mJe(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024qIe() == OperationalActivityType.OperationalActivityType_CharacterSkinReClaim)
		{
			m_dcBase._0024MDE(_1._0024PIe());
		}
	}

	public void _0024MJe(ILBOperationalActivityBase _1, OperationalActivityEventTriggerStatus _1)
	{
		if (_1 != null)
		{
			m_dcBase._0024MdE(_1._0024PIe(), _1);
		}
	}

	public void _0024nJe(ILBOperationalActivityBase _1)
	{
		if (_1 != null)
		{
			if (_0024MNb != null)
			{
				_0024MNb(_1);
			}
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.OperationalActivityStarted, _1._0024pIe()));
		}
	}

	public virtual void _0024NJe(ILBOperationalActivityBase _1, int _1)
	{
	}

	public bool _0024oJe(int _1)
	{
		return m_compBattleBase._0024wJd(_1);
	}

	public bool _0024DzD(int _1, bool _1, DateTime _1, out int _1)
	{
		ILBFreeTenSelectOperationalActivity iLBFreeTenSelectOperationalActivity = _0024WYD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect);
		if (iLBFreeTenSelectOperationalActivity == null)
		{
			_1 = 6906;
			return false;
		}
		if (!iLBFreeTenSelectOperationalActivity._0024tIe(_1))
		{
			_1 = 6907;
			return false;
		}
		if (!iLBFreeTenSelectOperationalActivity._0024iIe(_1, _1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public DateTime _0024ezD(int _1, DateTime _1)
	{
		return _0024WYD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect)?._0024IIe(_1, _1) ?? DateTime.MinValue;
	}

	public void _0024OJe(DateTime _1)
	{
		ILBFreeTenSelectOperationalActivity iLBFreeTenSelectOperationalActivity = _0024WYD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect);
		if (iLBFreeTenSelectOperationalActivity != null)
		{
			m_dcBase._0024EDE(iLBFreeTenSelectOperationalActivity._0024PIe(), _1);
		}
	}

	public void _0024pJe(int _1)
	{
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024WYD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (iLBSpringFestivalOperationalBase == null)
		{
			_0024HQB("AddFestivelValue::userId={0}, failed, activity not found.", m_compBasicCtxBase._0024ojD());
		}
		else
		{
			m_dcBase._0024VdE(iLBSpringFestivalOperationalBase._0024PIe(), iLBSpringFestivalOperationalBase._0024Rje() + _1);
		}
	}

	public bool _0024dzD(int _1, int _1, out int _1)
	{
		if (!_0024kAe(OperationalActivityType.OperationalActivityType_GuildConvene, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024WYD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		ConfigDataGuildConveneInfo configDataGuildConveneInfo = iLBGuildConveneOperationalActivityBase._0024kIe();
		if (_1 < 0 || _1 >= configDataGuildConveneInfo.ContributionRewardInfos.Count)
		{
			_1 = -33;
			return false;
		}
		if (iLBGuildConveneOperationalActivityBase._0024jIe(_1))
		{
			_1 = 6948;
			return false;
		}
		GuildConveneContributionRewardInfo guildConveneContributionRewardInfo = configDataGuildConveneInfo.ContributionRewardInfos.get_Item(_1);
		if (_1 < guildConveneContributionRewardInfo.Contribution)
		{
			_1 = 6949;
			return false;
		}
		if (_0024lNb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024bec(int _1)
	{
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024WYD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		m_dcBase._0024dDE(iLBGuildConveneOperationalActivityBase._0024PIe(), _1);
	}

	public void _0024PJe()
	{
		ILBFreeTenSelectOperationalActivity iLBFreeTenSelectOperationalActivity = _0024WYD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect);
		if (iLBFreeTenSelectOperationalActivity != null)
		{
			m_dcBase._0024fDE(iLBFreeTenSelectOperationalActivity._0024PIe());
		}
	}

	public void _0024qJe(int _1)
	{
		if (_1 <= 0)
		{
			_0024HQB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution pram err. addContribution={0}", _1);
			return;
		}
		int _2 = 0;
		if (!_0024kAe(OperationalActivityType.OperationalActivityType_GuildConvene, out _2, ActivtyOpenLimitFlag.RewardEnd))
		{
			_0024HQB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution activity state err. errCode={0}", _2);
			return;
		}
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024WYD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		int num = Math.Min(iLBGuildConveneOperationalActivityBase._0024kIe().PlayerContributionLimit - iLBGuildConveneOperationalActivityBase._0024JIe(), _1);
		if (num <= 0)
		{
			_0024gQB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution player contribution limit. addContribution={0}", _1);
			return;
		}
		m_dcBase._0024DDE(iLBGuildConveneOperationalActivityBase._0024PIe(), num);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.AddGuildConveneContribution, 4);
		objectGameEvent._0024chb(0, iLBGuildConveneOperationalActivityBase._0024pIe());
		objectGameEvent._0024chb(1, iLBGuildConveneOperationalActivityBase._0024PIe());
		objectGameEvent._0024chb(2, num);
		objectGameEvent._0024chb(3, m_compBasicCtxBase._0024ojD());
		m_compEventPipeBase._0024QsD(objectGameEvent);
		_0024gQB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution addContribution={0} realAdd={1} currContribution={2}", _1, num, iLBGuildConveneOperationalActivityBase._0024JIe());
	}

	public bool _0024QJe(int _1, out int _1)
	{
		if (_1 <= 0)
		{
			_0024HQB("GamePlayerCompOperationalActivityBase::AddGuildConveneContributionGM pram err. addContribution={0}", _1);
			_1 = 4002;
			return false;
		}
		if (!_0024kAe(OperationalActivityType.OperationalActivityType_GuildConvene, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			_0024HQB("GamePlayerCompOperationalActivityBase::AddGuildConveneContributionGM activity state err. errCode={0}", _1);
			return false;
		}
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024WYD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.AddGuildConveneContribution, 4);
		objectGameEvent._0024chb(0, iLBGuildConveneOperationalActivityBase._0024pIe());
		objectGameEvent._0024chb(1, iLBGuildConveneOperationalActivityBase._0024PIe());
		objectGameEvent._0024chb(2, _1);
		m_compEventPipeBase._0024QsD(objectGameEvent);
		objectGameEvent._0024chb(3, "GM");
		_1 = 0;
		return true;
	}

	protected void _0024Bec()
	{
		int  = 0;
		if (_0024kAe(OperationalActivityType.OperationalActivityType_GuildConvene, out , ActivtyOpenLimitFlag.RewardEnd))
		{
			ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024WYD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
			m_dcBase._0024eDE(iLBGuildConveneOperationalActivityBase._0024PIe());
		}
	}

	public bool _0024mAe(ulong _1, int _1, int _1, out int _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (!(_0024vYD(_1) is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase))
		{
			_1 = 6906;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024VIe(dateTime))
		{
			_1 = 6955;
			return false;
		}
		if (lBRechargeSignOperationalActivityBase._0024UIe(dateTime))
		{
			_1 = 6916;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024Eje(_1))
		{
			_1 = 12353;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024Fje(_1, _1))
		{
			_1 = 12351;
			return false;
		}
		if (lBRechargeSignOperationalActivityBase._0024hje(_1, _1))
		{
			_1 = 12352;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024MAe(ulong _1, int _1, int _1)
	{
		m_dcBase._0024iDE(_1, _1, _1);
	}

	public UTuple<bool, int> _0024nAe(MultiDropFuncType _1)
	{
		UTuple<bool, int> result = new UTuple<bool, int>(_1: false, 0);
		LBShowOperationalActivityBase lBShowOperationalActivityBase = _0024WYD<LBShowOperationalActivityBase>(OperationalActivityType.OperationalActivityType_MultiDrop);
		if (lBShowOperationalActivityBase == null)
		{
			return result;
		}
		if (!lBShowOperationalActivityBase._0024TIe(m_compBasicCtxBase._0024NTd()))
		{
			return result;
		}
		ConfigDataMultiDropInfo configDataMultiDropInfo = ConfigDataLoader.Instance.GetConfigDataMultiDropInfo((int)_1);
		if (configDataMultiDropInfo == null)
		{
			return result;
		}
		DayOfWeek dayOfWeek = m_compBasicCtxBase._0024NTd().DayOfWeek;
		int item = (int)((dayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dayOfWeek);
		if (!configDataMultiDropInfo.DayOfWeek.Contains(item))
		{
			return result;
		}
		return new UTuple<bool, int>(_1: true, configDataMultiDropInfo.DropRate);
	}

	public int _0024NAe(int _1)
	{
		return (int)m_compDataStatisticsBase._0024MPD(StatisticalDataType.ActivityActiveValue, _1);
	}

	public List<LinearGiftItem> _0024oAe(ulong _1)
	{
		if (!(_0024vYD(_1) is LBLinearGiftOperationalActivityBase lBLinearGiftOperationalActivityBase))
		{
			return null;
		}
		return lBLinearGiftOperationalActivityBase._0024dje();
	}

	public IEnumerable<ItemInfo> _0024cec(int _1, int _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataWeekRechargeSignInfo configDataWeekRechargeSignInfo = ConfigDataLoader.Instance.GetConfigDataWeekRechargeSignInfo(_1);
		if (configDataWeekRechargeSignInfo == null)
		{
			return list;
		}
		List<ItemInfo> list2 = null;
		switch (_1)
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

	protected virtual void _0024rJe(ulong _1, int _1, DateTime _1)
	{
		m_dcBase._0024hDE(_1, _1, _1: true, _1);
	}

	protected bool _0024Cec(int _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo == null || configDataGiftStoreItemInfo.GiftType != GiftType.GiftType_RechargeSign)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (!(_0024xYD(OperationalActivityType.OperationalActivityType_RechargeSign) is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase) || !lBRechargeSignOperationalActivityBase._0024tIe(dateTime))
		{
			return false;
		}
		foreach (ActivityParam operationalActivityParm in lBRechargeSignOperationalActivityBase._0024QIe().OperationalActivityParms)
		{
			if (operationalActivityParm.P2 == 4 && operationalActivityParm.P1 == _1)
			{
				_0024rJe(lBRechargeSignOperationalActivityBase._0024PIe(), configDataGiftStoreItemInfo.GiftParams1, dateTime);
				return true;
			}
		}
		return false;
	}

	protected void _0024dec(ulong _1, int _1)
	{
		m_dcBase._0024IDE(_1, _1);
	}

	private void _0024Dec()
	{
		_0024FQB("DailySignRechargeSignActivity try sign");
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		foreach (ILBOperationalActivityBase item in _0024TYD(OperationalActivityType.OperationalActivityType_RechargeSign))
		{
			if (!(item is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase) || !lBRechargeSignOperationalActivityBase._0024TIe(dateTime))
			{
				continue;
			}
			int num = lBRechargeSignOperationalActivityBase._0024fje();
			ulong num2 = lBRechargeSignOperationalActivityBase._0024PIe();
			foreach (RechargeSignActivityInfo item2 in lBRechargeSignOperationalActivityBase._0024Gje())
			{
				if (!(dateTime < UnnaturalTimeCalculator._0024YMb(item2.LastSignTime)) && item2.SignedDays < num)
				{
					int num3 = item2.SignedDays + 1;
					m_dcBase._0024HDE(num2, item2.Id, num3, dateTime);
					_0024FQB($"DailySignRechargeSignActivity sign insId:{num2} activeId:{lBRechargeSignOperationalActivityBase._0024pIe()} signId:{item2.Id} day:{num3}");
				}
			}
		}
	}

	public bool _0024gzD(out int _1)
	{
		if (!_0024kAe(OperationalActivityType.OperationalActivityType_SpringFestival, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024WYD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		int num = iLBSpringFestivalOperationalBase._0024rje();
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(num);
		if (configDataSpringFestivalInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (ConfigDataFestiveValueInfo.GetMaxLevel(num) > iLBSpringFestivalOperationalBase._0024sje())
		{
			_1 = 6934;
			return false;
		}
		int decorateBoxNeedFestiveValue = configDataSpringFestivalInfo.DecorateBoxNeedFestiveValue;
		if (iLBSpringFestivalOperationalBase._0024Rje() < decorateBoxNeedFestiveValue)
		{
			_1 = 6933;
			return false;
		}
		if (_0024lNb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024EzD()
	{
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024WYD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalOperationalBase._0024rje());
		_0024pJe(-configDataSpringFestivalInfo.DecorateBoxNeedFestiveValue);
	}

	public void _0024pAe()
	{
		LBSpringFestivalOperationalActivityBase lBSpringFestivalOperationalActivityBase = _0024WYD<LBSpringFestivalOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		ulong num = lBSpringFestivalOperationalActivityBase._0024PIe();
		int num2 = lBSpringFestivalOperationalActivityBase._0024Rje();
		int num3 = lBSpringFestivalOperationalActivityBase._0024sje();
		ConfigDataFestiveValueInfo config = ConfigDataFestiveValueInfo.GetConfig(lBSpringFestivalOperationalActivityBase._0024rje(), num3);
		int num4 = num2 - config.NeedFestiveValue;
		int num5 = num3 + 1;
		m_dcBase._0024wdE(num, num5);
		m_dcBase._0024VdE(num, num4);
	}

	public bool _0024fzD(out int _1)
	{
		if (!_0024kAe(OperationalActivityType.OperationalActivityType_SpringFestival, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024WYD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (iLBSpringFestivalOperationalBase == null)
		{
			_1 = 6906;
			return false;
		}
		int num = iLBSpringFestivalOperationalBase._0024rje();
		int num2 = iLBSpringFestivalOperationalBase._0024sje();
		if (ConfigDataFestiveValueInfo.GetMaxLevel(num) <= num2)
		{
			_1 = 6932;
			return false;
		}
		ConfigDataFestiveValueInfo config = ConfigDataFestiveValueInfo.GetConfig(num, num2);
		if (config == null)
		{
			_1 = 3101;
			return false;
		}
		if (config.NeedFestiveValue > iLBSpringFestivalOperationalBase._0024Rje())
		{
			_1 = 6933;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024RJe(int _1)
	{
		m_dcBase._0024VdE(_0024xYD(OperationalActivityType.OperationalActivityType_SpringFestival)._0024PIe(), _1);
	}

	public bool _0024FzD(int _1, int _1, out int _1)
	{
		if (!_0024kAe(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ILBSpringFestivalLionDanceOperationalActivityBase iLBSpringFestivalLionDanceOperationalActivityBase = _0024WYD<ILBSpringFestivalLionDanceOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance);
		if (!iLBSpringFestivalLionDanceOperationalActivityBase._0024mje().Contains(_1))
		{
			_1 = 6940;
			return false;
		}
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalLionDanceOperationalActivityBase._0024Jje());
		if (configDataSpringFestivalInfo == null)
		{
			_1 = 3101;
			return false;
		}
		ConfigDataSpringFestivalLionDanceInfo configDataSpringFestivalLionDanceInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalLionDanceInfo(_1);
		if (configDataSpringFestivalLionDanceInfo == null)
		{
			_1 = 6938;
			return false;
		}
		if (iLBSpringFestivalLionDanceOperationalActivityBase._0024Kje() >= configDataSpringFestivalInfo.PlayLionDanceCount)
		{
			_1 = 6937;
			return false;
		}
		if (_1 >= configDataSpringFestivalLionDanceInfo.HighestScore)
		{
			_1 = 6939;
			return false;
		}
		if (_0024lNb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024OAe(int _1, int _1, int _1, int _1, int _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("songConfId={0}, score={1}, evaluation={2}, blowCount={3}, batterCount={4}", _1, _1, _1, _1, _1);
		_0024gQB("CompletedLionDance: {0}", stringBuilder.ToString());
		ILBSpringFestivalLionDanceOperationalActivityBase iLBSpringFestivalLionDanceOperationalActivityBase = _0024WYD<ILBSpringFestivalLionDanceOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance);
		ulong num = iLBSpringFestivalLionDanceOperationalActivityBase._0024PIe();
		int num2 = iLBSpringFestivalLionDanceOperationalActivityBase._0024kje(_1);
		bool flag = false;
		if (!iLBSpringFestivalLionDanceOperationalActivityBase._0024lje().Contains(_1))
		{
			m_dcBase._0024XdE(num, _1, _1);
			flag = true;
			num2 = 0;
		}
		else
		{
			num2 = iLBSpringFestivalLionDanceOperationalActivityBase._0024kje(_1);
		}
		if (iLBSpringFestivalLionDanceOperationalActivityBase._0024kje(_1) < _1)
		{
			m_dcBase._0024xdE(num, _1, _1);
		}
		int num3 = iLBSpringFestivalLionDanceOperationalActivityBase._0024kje(_1);
		int num4 = iLBSpringFestivalLionDanceOperationalActivityBase._0024Kje() + 1;
		m_dcBase._0024ydE(num, num4);
		m_dcBase._0024YdE(num, iLBSpringFestivalLionDanceOperationalActivityBase._0024Lje() + 1);
		ConfigDataMusicalSongInfo configDataMusicalSongInfo = ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(_1);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("bgm: ", _1.ToString());
		dictionary.Add("difficulty", configDataMusicalSongInfo.Difficulty.ToString());
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_MusicGame, null, ScoreChangeType.ScoreChangeType_None, _1, 0, num2, num3, JsonConvert.SerializeObject(dictionary));
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.LionDanceCompleted, 5);
		objectGameEvent._0024chb(0, _1);
		objectGameEvent._0024chb(1, _1);
		objectGameEvent._0024chb(2, _1);
		objectGameEvent._0024chb(3, _1);
		objectGameEvent._0024chb(4, flag);
		m_compEventPipeBase._0024QsD(objectGameEvent);
	}

	public void _0024sJe()
	{
		ulong num = _0024xYD(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance)._0024PIe();
		m_dcBase._0024bDE(num, 0);
	}

	public bool _0024IAe(Dictionary<int, int> _1, out int _1, int _1)
	{
		if (_1 < 0)
		{
			_0024HQB("scoreOffset={0} invalid, it must be positive", _1);
			_1 = 6944;
			return false;
		}
		if (!_0024kAe(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ILBSpringFestivalMakeMoneyOperationalActivityBase iLBSpringFestivalMakeMoneyOperationalActivityBase = _0024WYD<ILBSpringFestivalMakeMoneyOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney);
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalMakeMoneyOperationalActivityBase._0024Nje());
		if (configDataSpringFestivalInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (configDataSpringFestivalInfo.PlayMakeMoneyCount <= iLBSpringFestivalMakeMoneyOperationalActivityBase._0024pje())
		{
			_1 = 6941;
			return false;
		}
		foreach (KeyValuePair<int, int> item in _1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiDropInfo(item.Key) == null)
			{
				_1 = 3101;
				return false;
			}
		}
		ConfigDataSpringFestivalMakeMoneyInfo value = ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalMakeMoneyInfo().FirstOrDefault().Value;
		if (value == null)
		{
			_1 = 3101;
			return false;
		}
		int num = 0;
		foreach (KeyValuePair<int, int> kvPair in _1)
		{
			Id2Count id2Count = value.MonstersKilledLimitInfo.Find((Id2Count id2Count2) => id2Count2.Id == kvPair.Key);
			if (id2Count == null)
			{
				_1 = 6942;
				return false;
			}
			if (kvPair.Value < 0)
			{
				_1 = 6945;
				return false;
			}
			if (id2Count.Count <= kvPair.Value)
			{
				_1 = 6943;
				return false;
			}
			num += ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiDropInfo(kvPair.Key).Score * kvPair.Value;
		}
		num += _1;
		int maxScore = ConfigDataLoader.Instance.GetAllConfigDataSpringFestivalMakeMoneyInfo().FirstOrDefault().Value.MaxScore;
		if (num >= maxScore || num < 0)
		{
			_1 = 6944;
			return false;
		}
		if (_0024lNb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024jAe(int _1, int _1, int _1, out int _1, out int _1)
	{
		_1 = _1;
		_1 = _1;
		if (_1 <= 0)
		{
			return;
		}
		int num = ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiLevelInfo(_1)?.Exp ?? 0;
		if (num <= 0)
		{
			_1 = 0;
			return;
		}
		_1 += _1;
		while (_1 >= num)
		{
			_1 -= num;
			_1++;
			num = ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiLevelInfo(_1)?.Exp ?? 0;
			if (num <= 0)
			{
				_1 = 0;
				break;
			}
		}
	}

	public void _0024JAe(Dictionary<int, int> _1, int _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, int> item in _1)
		{
			stringBuilder.AppendFormat("monster Id={0}, kill count={1}", item.Key, item.Value);
		}
		stringBuilder.AppendFormat("score offset = {0}", _1);
		_0024gQB("CompletedMakeMoney: {0}", stringBuilder.ToString());
		ILBSpringFestivalMakeMoneyOperationalActivityBase iLBSpringFestivalMakeMoneyOperationalActivityBase = _0024WYD<ILBSpringFestivalMakeMoneyOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney);
		ulong num = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024PIe();
		int num2 = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024oje();
		int num3 = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024Oje();
		int num4 = 0;
		int num5 = 0;
		foreach (KeyValuePair<int, int> item2 in _1)
		{
			ConfigDataTianLuNaCaiDropInfo configDataTianLuNaCaiDropInfo = ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiDropInfo(item2.Key);
			num5 += configDataTianLuNaCaiDropInfo.CollectedValue * item2.Value;
			num4 += configDataTianLuNaCaiDropInfo.Score * item2.Value;
		}
		num4 += _1;
		_0024jAe(num2, num3, num5, out var _2, out var _3);
		m_dcBase._0024ZdE(num, _2);
		m_dcBase._0024aDE(num, _3);
		int num6 = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024pje() + 1;
		m_dcBase._0024bDE(num, num6);
		if (num4 > iLBSpringFestivalMakeMoneyOperationalActivityBase._0024Pje())
		{
			m_dcBase._0024zdE(num, num4);
		}
		m_dcBase._0024ADE(num, _1);
		m_dcBase._0024BDE(num, iLBSpringFestivalMakeMoneyOperationalActivityBase._0024Qje() + 1);
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_MakeMoney, null, ScoreChangeType.ScoreChangeType_None, num4, 0, num2, _2);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.MakeMoneyCompleted, 3);
		objectGameEvent._0024chb(0, _2 - num2);
		objectGameEvent._0024chb(1, num4);
		objectGameEvent._0024chb(2, _1);
		m_compEventPipeBase._0024QsD(objectGameEvent);
	}

	public void _0024SJe()
	{
		ulong num = _0024xYD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney)._0024PIe();
		m_dcBase._0024bDE(num, 0);
	}

	public void _0024tJe(int _1)
	{
		ulong num = _0024xYD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney)._0024PIe();
		m_dcBase._0024ZdE(num, _1);
	}

	public bool _0024GzD(out int _1)
	{
		if (!_0024kAe(OperationalActivityType.OperationalActivityType_SpringFestival, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024WYD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (iLBSpringFestivalOperationalBase == null)
		{
			_1 = 6906;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalOperationalBase._0024rje()) == null)
		{
			_1 = 3101;
			return false;
		}
		if (!iLBSpringFestivalOperationalBase._0024Uje(out _1))
		{
			return false;
		}
		if (_0024lNb._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024hzD(bool _1)
	{
		LBSpringFestivalOperationalActivityBase lBSpringFestivalOperationalActivityBase = _0024WYD<LBSpringFestivalOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (lBSpringFestivalOperationalActivityBase != null)
		{
			m_dcBase._0024WdE(lBSpringFestivalOperationalActivityBase._0024PIe(), _1);
		}
	}

	public void _0024HzD(int _1, int _1)
	{
		LBSpringFestivalOperationalActivityBase lBSpringFestivalOperationalActivityBase = _0024WYD<LBSpringFestivalOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (lBSpringFestivalOperationalActivityBase != null)
		{
			m_dcBase._0024vdE(lBSpringFestivalOperationalActivityBase._0024PIe(), _1, _1);
		}
	}
}
