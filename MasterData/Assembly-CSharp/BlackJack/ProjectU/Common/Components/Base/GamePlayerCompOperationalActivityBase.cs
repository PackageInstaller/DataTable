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

	private IGamePlayerCompBagBase _0024Klb;

	protected IGamePlayerConditionBase m_conditionBase;

	protected IGamePlayerCompSelectCardBase m_compSelectCardBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerBattleBase m_compBattleBase;

	protected IOperateLog m_operateLog;

	[CompilerGenerated]
	private Action<ILBOperationalActivityBase> _0024llb;

	[CompilerGenerated]
	private Action<ILBOperationalActivityBase> _0024Llb;

	[CompilerGenerated]
	private Action<ILBOperationalActivityBase> _0024mlb;

	private static readonly HashSet<GameEventIdDefine> _0024Mlb = new HashSet<GameEventIdDefine>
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
			Action<ILBOperationalActivityBase> action = _0024llb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024llb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBOperationalActivityBase> action = _0024llb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024llb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBOperationalActivityBase> EventOnRuntimeRemoveOperationActivity
	{
		[CompilerGenerated]
		add
		{
			Action<ILBOperationalActivityBase> action = _0024Llb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Llb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBOperationalActivityBase> action = _0024Llb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Llb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBOperationalActivityBase> EventOnOperationalActivityStarted
	{
		[CompilerGenerated]
		add
		{
			Action<ILBOperationalActivityBase> action = _0024mlb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024mlb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBOperationalActivityBase> action = _0024mlb;
			Action<ILBOperationalActivityBase> action2;
			do
			{
				action2 = action;
				Action<ILBOperationalActivityBase> value2 = (Action<ILBOperationalActivityBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024mlb, value2, action2);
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
		m_dcBase = _0024kPB()._0024jLd();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Klb = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compGiftStoreBase = _0024kPB()._0024ikD<IGamePlayerCompGiftStoreBase>("GiftStore");
		m_compSelectCardBase = _0024kPB()._0024ikD<IGamePlayerCompSelectCardBase>("SelectCard");
		m_conditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_playerEnv = _0024kPB()._0024IkD();
		m_compMission = _0024kPB()._0024ikD<IGamePlayerCompMissionBase>("Mission");
		m_compDataStatisticsBase = _0024kPB()._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compMailBase = _0024kPB()._0024ikD<IGamePlayerCompMailBase>("Mail");
		m_compBasicCtxBase.EventOnDailyRefresh += () =>
		{
			DateTime dateTime = m_compBasicCtxBase._0024Jpd();
			foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
			{
				if (item._0024hCe(dateTime))
				{
					item._0024MCe();
				}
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
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compEventPipeBase._0024ZMD(this);
		_0024Hbc();
		_0024gbc();
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		_0024xbc(dateTime);
	}

	public override string GetName()
	{
		return "OperationalActivity";
	}

	public ILBOperationalActivityBase _0024Pde(int _1)
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024cTD(OperationalActivityType.OperationalActivityType_OmenSelectCard);
		if (enumerable == null)
		{
			return null;
		}
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = item._0024ECe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.FirstOrDefault().P1 == _1)
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024hvD(int _1)
	{
		IEnumerable<ILBOperationalActivityBase> enumerable = _0024cTD(OperationalActivityType.OperationalActivityType_SelectCard);
		if (enumerable == null)
		{
			return null;
		}
		foreach (ILBOperationalActivityBase item in enumerable)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = item._0024ECe();
			if (configDataOperationalActivityInfo != null && configDataOperationalActivityInfo.OperationalActivityParms.FirstOrDefault().P1 == _1)
			{
				return item;
			}
		}
		return null;
	}

	public bool _0024SvD(OperationalActivityType _1, out int _1, ActivtyOpenLimitFlag _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024FTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		return _0024Cbc(iLBOperationalActivityBase, out _1, _1);
	}

	public bool _0024tvD(int _1, out int _1, ActivtyOpenLimitFlag _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		return _0024Cbc(iLBOperationalActivityBase, out _1, _1);
	}

	public GameFunctionType _0024TvD(OperationalActivityType _1)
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

	public bool _0024uvD(int _1, out int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		if (!iLBOperationalActivityBase._0024ECe().IsResident)
		{
			_1 = 6956;
			return false;
		}
		if (iLBOperationalActivityBase._0024LCe())
		{
			_1 = 6954;
			return false;
		}
		if (!_0024Klb._0024ucD(iLBOperationalActivityBase._0024ECe().ResidentUnlockItem))
		{
			_1 = 3002;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024Cbc(ILBOperationalActivityBase _1, out int _1, ActivtyOpenLimitFlag _1)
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
		OperationalActivityType operationalActivityType = _1._0024eCe();
		GameFunctionType gameFunctionType = _0024TvD(operationalActivityType);
		if (gameFunctionType != GameFunctionType.GameFunctionType_None && !m_compBasicCtxBase._0024tDD(gameFunctionType))
		{
			_1 = 2019;
			return false;
		}
		if (_1._0024lCe())
		{
			_1 = 6928;
			return false;
		}
		if (!_1._0024LCe())
		{
			_1 = 6915;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (!_1._0024JCe(dateTime))
		{
			_1 = 6915;
			return false;
		}
		if (_1 == ActivtyOpenLimitFlag.InOperation && _1._0024iCe(dateTime))
		{
			_1 = 6916;
			return false;
		}
		if (_1 == ActivtyOpenLimitFlag.RewardEnd && _1._0024ICe(dateTime))
		{
			_1 = 6916;
			return false;
		}
		return true;
	}

	public IEnumerable<ILBOperationalActivityBase> _0024BTD()
	{
		return m_lbOperationalActivityBase;
	}

	public IEnumerable<ILBOperationalActivityBase> _0024cTD(OperationalActivityType _1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024eCe() == _1)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<ILBOperationalActivityBase> _0024CTD(OperationalActivityType _1, ActivtyOpenLimitFlag _1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024eCe() == _1 && _0024Cbc(item, out var _, _1))
			{
				yield return item;
			}
		}
	}

	public ILBOperationalActivityBase _0024dTD(OperationalActivityType _1, ActivtyOpenLimitFlag _1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024eCe() == _1 && _0024Cbc(item, out var _, _1))
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024DTD(ulong _1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024DCe() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024eTD(int _1, Predicate<ILBOperationalActivityBase> _1 = null)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024dCe() == _1 && (_1 == null || _1(item)))
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024ETD(int _1, ActivtyOpenLimitFlag _1)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024dCe() == _1 && _0024Cbc(item, out var _, _1))
			{
				return item;
			}
		}
		return null;
	}

	public ILBOperationalActivityBase _0024FTD(OperationalActivityType _1, Predicate<ILBOperationalActivityBase> _1 = null)
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024eCe() == _1 && (_1 == null || _1(item)))
			{
				return item;
			}
		}
		return null;
	}

	public T _0024fTD<T>(OperationalActivityType _1) where T : class, ILBOperationalActivityBase
	{
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024eCe() == _1)
			{
				return item as T;
			}
		}
		return null;
	}

	public bool _0024gTD()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024dbc();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return true;
		}
		return false;
	}

	public bool _0024GTD()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024dbc();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024bCe())
		{
			return true;
		}
		return false;
	}

	public bool _0024hTD()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024dbc();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024bCe() && iLBMissionOperationalActivityBase._0024ACe(0))
		{
			return true;
		}
		return false;
	}

	public bool _0024HTD(int _1, out int _1)
	{
		_1 = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		if (!OperationalActivityHelper._0024Rjb(iLBOperationalActivityBase._0024ECe()))
		{
			_1 = 6920;
			return false;
		}
		_0024Sbc(iLBOperationalActivityBase._0024DCe());
		return true;
	}

	public void _0024iTD(bool _1)
	{
		m_dcBase._0024iWe(_1);
	}

	public bool _0024ITD()
	{
		return m_dcBase._0024IWe();
	}

	private ILBMissionOperationalActivityBase _0024dbc()
	{
		return _0024FTD(OperationalActivityType.OperationalActivityType_WeChatOfficialAccountsFollow) as ILBMissionOperationalActivityBase;
	}

	protected ILBMissionOperationalActivityBase _0024Dbc()
	{
		return _0024FTD(OperationalActivityType.OperationalActivityType_Survey) as ILBMissionOperationalActivityBase;
	}

	public bool _0024ebc()
	{
		ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase = _0024Dbc();
		if (iLBMissionOperationalActivityBase != null && iLBMissionOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			return true;
		}
		return false;
	}

	public bool _0024jTD(ulong _1, int _1, List<ProDictionary> _1, out int _1)
	{
		_1 = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024DTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6916;
			return false;
		}
		if (_1 < 0 || _1 >= iLBOperationalActivityBase._0024ECe().Reward.Count)
		{
			_1 = -33;
			return false;
		}
		if (iLBOperationalActivityBase._0024ECe().IsRechargeRebatesMultiRewardMode(_1))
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
			int rechargeRebatesMultiRewards = iLBOperationalActivityBase._0024ECe().GetRechargeRebatesMultiRewards(_1);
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
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (!iLBOperationalActivityBase._0024JCe(dateTime))
		{
			_1 = 6915;
			return false;
		}
		if (!(iLBOperationalActivityBase is ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase))
		{
			_1 = -33;
			return false;
		}
		if (!iLBMissionOperationalActivityBase._0024Yce(_1))
		{
			_1 = 6912;
			return false;
		}
		if (!iLBMissionOperationalActivityBase._0024aCe(_1))
		{
			_1 = 6900;
			return false;
		}
		if (iLBMissionOperationalActivityBase._0024ACe(_1))
		{
			_1 = 6901;
			return false;
		}
		if (_0024Klb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	public bool _0024JTD(ulong _1, int _1)
	{
		m_dcBase._0024fWe(_1, _1, OperationalActivityMissionStatus.GetReward);
		return true;
	}

	protected ILBTurntableOperationalActivityBase _0024Ebc(int _1)
	{
		if (!(_0024eTD(_1) is ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase) || iLBTurntableOperationalActivityBase._0024eCe() != OperationalActivityType.OperationalActivityType_FateTurntableActivity)
		{
			return null;
		}
		return iLBTurntableOperationalActivityBase;
	}

	public bool _0024kTD(int _1, out int _1)
	{
		ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase = _0024Ebc(_1);
		if (iLBTurntableOperationalActivityBase == null)
		{
			_1 = 6906;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (!iLBTurntableOperationalActivityBase._0024hCe(dateTime))
		{
			_1 = 6907;
			return false;
		}
		int num = iLBTurntableOperationalActivityBase._0024pCe();
		ConfigDataFateTurntablePool configDataFateTurntablePool = ConfigDataLoader.Instance.GetConfigDataFateTurntablePool(num);
		if (configDataFateTurntablePool == null)
		{
			_1 = 3101;
			return false;
		}
		if (iLBTurntableOperationalActivityBase._0024oCe() >= configDataFateTurntablePool.LotteryTime)
		{
			_1 = 6917;
			return false;
		}
		ConfigDataFateTurntableLotteryCostInfo configDataFateTurntableLotteryCostInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableLotteryCostInfo(iLBTurntableOperationalActivityBase._0024oCe() + 1);
		if (!m_compBasicCtxBase._0024reD(configDataFateTurntableLotteryCostInfo.CurrencyType, configDataFateTurntableLotteryCostInfo.Cost))
		{
			_1 = 2008;
			return false;
		}
		if (_0024Klb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024fbc()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (ILBOperationalActivityBase item in m_lbOperationalActivityBase)
		{
			if (item._0024hCe(dateTime))
			{
				item._0024MCe();
			}
		}
	}

	private void _0024Fbc(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_OmenSelectCard && !m_dcBase._0024mWe().Contains(_1._0024dCe()))
		{
			_0024lPB($"OnActivityRewardEnd Disposable Operational id={_1._0024dCe()} Done");
			m_dcBase._0024xWe(_1._0024dCe());
		}
	}

	private void _0024gbc()
	{
		foreach (ILBOperationalActivityBase item in _0024cTD(OperationalActivityType.OperationalActivityType_OmenSelectCard))
		{
			if (!item._0024lCe() && !item._0024LCe() && item._0024ECe() != null)
			{
				int p = item._0024ECe().OperationalActivityParms.First().P1;
				RepeatedField<ConditionInfo> unLockCondition = ConfigDataHelper.ConfigDataLoader.GetConfigDataCardPoolInfo(p).UnLockCondition;
				if (m_conditionBase._0024kkD(unLockCondition, out var _))
				{
					_0024hbc(item);
				}
			}
		}
	}

	private bool _0024Gbc(GameEventIdDefine _1)
	{
		return _0024Mlb.Contains(_1);
	}

	private void _0024hbc(ILBOperationalActivityBase _1)
	{
		ActivityParam activityParam = ConfigDataHelper.ConfigDataLoader.GetConfigDataOperationalActivityInfo(_1._0024dCe()).OperationalActivityParms.FirstOrDefault();
		if (activityParam != null)
		{
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCardPoolInfo(activityParam.P1);
			DateTime dateTime = m_playerEnv._0024Jpd();
			DateTime dateTime2 = dateTime.AddDays(configDataCardPoolInfo.Duration);
			ulong num = _1._0024DCe();
			m_dcBase._0024LWe(num, _1: true);
			m_dcBase._0024cWe(num, dateTime);
			m_dcBase._0024CWe(num, dateTime2);
			m_dcBase._0024dWe(num, dateTime2);
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.CardPoolOpen, configDataCardPoolInfo.ID));
			_0024lPB($"UpdateOmenSelectCardActivityInfo Open OmenSelectCard InsId={_1._0024DCe()}, ActivityId={_1._0024dCe()}");
		}
	}

	private void _0024Hbc()
	{
		List<OperationalActivityInfoBase> list = null;
		foreach (OperationalActivityInfoBase item in m_dcBase._0024bWe())
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = _0024sbc(item);
			if (iLBOperationalActivityBase != null)
			{
				_0024Xbc(iLBOperationalActivityBase);
				iLBOperationalActivityBase._0024CCe();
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
			_0024zbc(item2.InstanceId, item2.ActivityId);
		}
	}

	private ILBOperationalActivityBase _0024ibc(OperationalActivityInfoBase _1)
	{
		return new LBOperationalActivityBase(_1, this);
	}

	private ILBMissionOperationalActivityBase _0024Ibc(MissionOperationalActivityInfo _1)
	{
		return new LBMissionOperationalActivityBase(_1, this);
	}

	private ILBTurntableOperationalActivityBase _0024jbc(TurntableOperationalActivityInfo _1)
	{
		return new LBTurntableOperationalActivityBase(_1, this);
	}

	private ILBShowOperationalActivityBase _0024Jbc(ShowOperationalActivityInfo _1)
	{
		return new LBShowOperationalActivityBase(_1, this);
	}

	private ILBRechargeBenefitOperationalActivityBase _0024kbc(RechargeBenefitOperationActivityInfo _1)
	{
		return new LBRechargeBenefitOperationalActivityBase(_1, this);
	}

	private LBShareOperationalActivityBase _0024Kbc(ShareOperationalActivityInfo _1)
	{
		return new LBShareOperationalActivityBase(_1, this);
	}

	private LBBackFlowOperationalActivityBase _0024lbc(BackFlowOperationalActivityInfo _1)
	{
		return new LBBackFlowOperationalActivityBase(_1, this);
	}

	private LBSpringFestivalOperationalActivityBase _0024Lbc(SpringFestivalActivityInfo _1)
	{
		return new LBSpringFestivalOperationalActivityBase(_1, this);
	}

	private LBSpringFestivalLionDanceOperationalActivityBase _0024mbc(LionDanceInfo _1)
	{
		return new LBSpringFestivalLionDanceOperationalActivityBase(_1, this);
	}

	private LBSpringFestivalMakeMoneyOperationalActivityBase _0024Mbc(MakeMoneyInfo _1)
	{
		return new LBSpringFestivalMakeMoneyOperationalActivityBase(_1, this);
	}

	private LBEnchantmentScrollSelectOperationalActivityBase _0024nbc(EnchantmentScrollSelectActivityInfo _1)
	{
		return new LBEnchantmentScrollSelectOperationalActivityBase(_1, this);
	}

	private LBGuildConveneOperationalActivityBase _0024Nbc(ConveneOperationalActivityInfo _1)
	{
		return new LBGuildConveneOperationalActivityBase(_1, this);
	}

	private LBFreeTenSelectOperationalActivity _0024obc(FreeTenSelectOperationalActivityInfo _1)
	{
		return new LBFreeTenSelectOperationalActivity(_1, this);
	}

	private ILBRechargeSignOperationalActivityBase _0024Obc(RechargeSignOperationalActivityInfo _1)
	{
		return new LBRechargeSignOperationalActivityBase(_1, this);
	}

	private ILBOperationalActivityBase _0024pbc(OperationalActivityInfoBase _1)
	{
		return new LBFeiHuaLingOperationalActivity(_1, this);
	}

	private ILBOperationalActivityBase _0024Pbc(OperationalActivityInfoBase _1)
	{
		return new LBJinDanZengLiOperationalActivity(_1, this);
	}

	private ILBOperationalActivityBase _0024qbc(LinearGiftOperationalActivityInfo _1)
	{
		return new LBLinearGiftOperationalActivityBase(_1, this);
	}

	private ILBOperationalActivityBase _0024Qbc(AccumulateSelectCardActivityInfo _1)
	{
		return new LBAccumulateSelectCardOperationalActivityBase(_1, this);
	}

	private ILBOperationalActivityBase _0024rbc(SelectWishJewelryActivityInfo _1)
	{
		return new LBSelectWishJewelryOperationalActivityBase(_1, this);
	}

	private ILBOperationalActivityBase _0024Rbc(CharacterSkinReClaimActivityInfo _1)
	{
		return new LBCharacterSkinReClaimOperationalActivityBase(_1, this);
	}

	protected ILBOperationalActivityBase _0024sbc(OperationalActivityInfoBase _1)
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
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Ibc(missionOperationalActivityInfo);
			m_compEventPipeBase._0024ZMD(iLBOperationalActivityBase as LBMissionOperationalActivityBase);
			break;
		case OperationalActivityType.OperationalActivityType_FateTurntableActivity:
			if (!(_1 is TurntableOperationalActivityInfo turntableOperationalActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024jbc(turntableOperationalActivityInfo);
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
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Jbc(showOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_RechargeBenefit:
			if (!(_1 is RechargeBenefitOperationActivityInfo rechargeBenefitOperationActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024kbc(rechargeBenefitOperationActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_ShareActivity:
			if (!(_1 is ShareOperationalActivityInfo shareOperationalActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Kbc(shareOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_BackFlow:
			if (!(_1 is BackFlowOperationalActivityInfo backFlowOperationalActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024lbc(backFlowOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestival:
			if (!(_1 is SpringFestivalActivityInfo springFestivalActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Lbc(springFestivalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalLionDance:
			if (!(_1 is LionDanceInfo lionDanceInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024mbc(lionDanceInfo);
			break;
		case OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney:
			if (!(_1 is MakeMoneyInfo makeMoneyInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Mbc(makeMoneyInfo);
			break;
		case OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect:
			if (!(_1 is EnchantmentScrollSelectActivityInfo enchantmentScrollSelectActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024nbc(enchantmentScrollSelectActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_GuildConvene:
			if (!(_1 is ConveneOperationalActivityInfo conveneOperationalActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Nbc(conveneOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			if (!(_1 is FreeTenSelectOperationalActivityInfo freeTenSelectOperationalActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024obc(freeTenSelectOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_RechargeSign:
			if (!(_1 is RechargeSignOperationalActivityInfo rechargeSignOperationalActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Obc(rechargeSignOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_FeiHuaLing:
			iLBOperationalActivityBase = _0024pbc(_1);
			break;
		case OperationalActivityType.OperationalActivityType_LinearGift:
			if (!(_1 is LinearGiftOperationalActivityInfo linearGiftOperationalActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024qbc(linearGiftOperationalActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_ShenLinJinDanZengLi:
			iLBOperationalActivityBase = _0024Pbc(_1);
			break;
		case OperationalActivityType.OperationalActivityType_AccumulateSelectCard:
			if (!(_1 is AccumulateSelectCardActivityInfo accumulateSelectCardActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Qbc(accumulateSelectCardActivityInfo);
			m_compEventPipeBase._0024ZMD(iLBOperationalActivityBase as LBAccumulateSelectCardOperationalActivityBase);
			break;
		case OperationalActivityType.OperationalActivityType_SelectWishJewelry:
			if (!(_1 is SelectWishJewelryActivityInfo selectWishJewelryActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024rbc(selectWishJewelryActivityInfo);
			break;
		case OperationalActivityType.OperationalActivityType_CharacterSkinReClaim:
			if (!(_1 is CharacterSkinReClaimActivityInfo characterSkinReClaimActivityInfo))
			{
				_0024MPB("operationalActivity invalid, id={0}", _1.ActivityId);
				return null;
			}
			iLBOperationalActivityBase = _0024Rbc(characterSkinReClaimActivityInfo);
			break;
		default:
			iLBOperationalActivityBase = _0024ibc(_1);
			break;
		}
		return iLBOperationalActivityBase;
	}

	protected bool _0024Sbc(ulong _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024DTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		if (iLBOperationalActivityBase is IGameEventPipeListener gameEventPipeListener)
		{
			m_compEventPipeBase._0024anD(gameEventPipeListener);
		}
		_0024Fbc(iLBOperationalActivityBase);
		_0024ybc(iLBOperationalActivityBase);
		_0024lPB("RemoveOperationalActivity Success! UserId={0}, ActivityId={1} InstanceId={2} ShowTime={3} StartTime={4} EndTime={5} RewardTime={6}", m_compBasicCtxBase._0024PeD(), iLBOperationalActivityBase._0024dCe(), iLBOperationalActivityBase._0024DCe(), iLBOperationalActivityBase._0024fCe(), iLBOperationalActivityBase._0024FCe(), iLBOperationalActivityBase._0024gCe(), iLBOperationalActivityBase._0024GCe());
		return true;
	}

	protected void _0024tbc(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024eTD(_1);
		GameFunctionType gameFunctionType = _0024TvD(iLBOperationalActivityBase._0024eCe());
		_0024Klb._0024rcD(iLBOperationalActivityBase._0024ECe().ResidentUnlockItem, gameFunctionType);
		m_dcBase._0024LWe(iLBOperationalActivityBase._0024DCe(), _1: true);
	}

	protected void _0024Tbc()
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.WeChatOfficialAccountsFollow);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	protected void _0024ubc(int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.SurveyCommit, _1);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	private void _0024Ubc(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_OmenSelectCard)
		{
			_0024gbc();
		}
	}

	public bool _0024qde(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024eTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_0024mPB("GmRemoveOperationalActivityById failed, not existed, acitivityId={0}", _1);
			return false;
		}
		return _0024Sbc(iLBOperationalActivityBase._0024DCe());
	}

	public void _0024Qde(int _1)
	{
		m_dcBase._0024lWe(_1);
	}

	public bool _0024rde(int _1, out int _1)
	{
		if (_0024ITD())
		{
			_1 = 6924;
			return false;
		}
		if (!(_0024dTD(OperationalActivityType.OperationalActivityType_BackFlow, ActivtyOpenLimitFlag.InOperation) is ILBBackFlowOperationalActivityBase iLBBackFlowOperationalActivityBase))
		{
			_1 = 6906;
			return false;
		}
		BackFlowActivityInfo backFlowActivityInfo = iLBBackFlowOperationalActivityBase._0024tce();
		backFlowActivityInfo.OfflineDays = _1;
		m_dcBase._0024jWe(iLBBackFlowOperationalActivityBase._0024DCe(), backFlowActivityInfo);
		_1 = 0;
		return true;
	}

	private void _0024vbc()
	{
		_0024cBc();
	}

	protected void _0024Vbc(ILBOperationalActivityBase _1)
	{
		if (_0024Llb != null)
		{
			_0024Llb(_1);
		}
	}

	protected bool _0024wbc(OperationalActivityInfoBase _1, out ILBOperationalActivityBase _1)
	{
		_1 = null;
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1.ActivityId);
		if (configDataOperationalActivityInfo == null)
		{
			_0024MPB("AddNewOperationalActivity GetConfigDataOperationalActivityInfo Failed,UserIdID={0} ActivityId={1}", m_compBasicCtxBase._0024PeD(), _1.ActivityId);
			return false;
		}
		_0024Ybc(_1);
		_1 = _0024sbc(_1);
		if (_1 == null)
		{
			_0024MPB("AddNewOperationalActivity CreateLBOperationalActivity Failed,UserIdID={0} ActivityId={1}", m_compBasicCtxBase._0024PeD(), _1.ActivityId);
			return false;
		}
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_OmenSelectCard || (configDataOperationalActivityInfo.IsResident && configDataOperationalActivityInfo.ResidentUnlockItem.Count > 0))
		{
			m_dcBase._0024LWe(_1._0024DCe(), _1: false);
		}
		_0024Xbc(_1);
		_1._0024CCe();
		_0024Wbc(_1);
		if (_0024llb != null)
		{
			_0024llb(_1);
			_0024Ubc(_1);
		}
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.OperationalActivityAdded, _1._0024dCe()));
		return true;
	}

	private void _0024Wbc(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_AccumulateDaysLogin && !_1._0024KCe())
		{
			DateTime dateTime = m_compBasicCtxBase._0024Jpd();
			if (dateTime.Hour >= 5 && _1._0024hCe(dateTime) && !m_compBasicCtxBase._0024YDD() && _1 is ILBMissionOperationalActivityBase iLBMissionOperationalActivityBase)
			{
				iLBMissionOperationalActivityBase._0024cCe();
			}
		}
	}

	private void _0024xbc(DateTime _1)
	{
		List<ulong> list = new List<ulong>();
		foreach (ILBOperationalActivityBase item in _0024BTD())
		{
			if (item._0024LCe())
			{
				item._0024kCe();
				if (item._0024ICe(_1))
				{
					list.Add(item._0024DCe());
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (ulong item2 in list)
		{
			_0024Sbc(item2);
		}
	}

	protected void _0024Xbc(ILBOperationalActivityBase _1)
	{
		m_lbOperationalActivityBase.Add(_1);
	}

	protected void _0024ybc(ILBOperationalActivityBase _1)
	{
		m_lbOperationalActivityBase.Remove(_1);
		ulong num = _1._0024DCe();
		int num2 = _1._0024dCe();
		_0024zbc(num, num2);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.OperationalActivityRemoved, num2));
		_0024Vbc(_1);
	}

	protected void _0024Ybc(OperationalActivityInfoBase _1)
	{
		m_dcBase._0024aWe(_1);
	}

	protected void _0024zbc(ulong _1, int _1)
	{
		m_dcBase._0024AWe(_1);
		m_compGiftStoreBase._0024vTD(_1);
		m_compSelectCardBase._0024Cfe(_1);
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Mlb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (!_0024Gbc(_1.m_eventId))
		{
			return;
		}
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.RiftSectionPass:
			_0024gbc();
			break;
		case GameEventIdDefine.RefreshWeeklyMission:
			_0024vbc();
			break;
		case GameEventIdDefine.BuyItemFromGiftStore:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024dBc(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.PlayerLogin:
			_0024eBc();
			break;
		}
	}

	public bool _0024HvD(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1, out int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024DTD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 6916;
			return false;
		}
		if (!iLBOperationalActivityBase._0024JCe(m_compBasicCtxBase._0024Jpd()))
		{
			_1 = 6915;
			return false;
		}
		if (!(iLBOperationalActivityBase is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			_1 = -33;
			return false;
		}
		if (!iLBAccumulateSelectCardOperationalActivityBase._0024qce(_1, _1, out _1))
		{
			return false;
		}
		if (_0024Klb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ivD(ulong _1, out int _1)
	{
		_1 = 0;
		ConfigDataItemInfo configDataItemInfo = null;
		int num = 0;
		int num2 = 0;
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024DTD(_1);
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
		if (!lBCharacterSkinReClaimOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			_1 = 6907;
			return false;
		}
		if (iLBOperationalActivityBase._0024ECe().OperationalActivityParms.Count <= 0)
		{
			_1 = -111;
			return false;
		}
		int p = iLBOperationalActivityBase._0024ECe().OperationalActivityParms.get_Item(0).P1;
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
		IStaticActor staticActor = m_compCharacterBase._0024ahD(num2);
		if (staticActor != null && staticActor._0024jGd().Contains(num))
		{
			_1 = 3237;
			return false;
		}
		BagItem bagItem = _0024Klb._0024KcD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
		if (bagItem != null && bagItem.m_count > 0)
		{
			_1 = 6961;
			return false;
		}
		if ((_0024DTD(_1) as ILBCharacterSkinReClaimOperationalActivityBase)._0024PCe())
		{
			_1 = 6959;
			return false;
		}
		foreach (Mail item in m_compMailBase._0024NRD())
		{
			if (item._0024Ijb() || !item._0024Odd())
			{
				continue;
			}
			foreach (ItemInfo item2 in item._0024qdd())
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

	protected void _0024Zbc(ulong _1)
	{
		if (_0024DTD(_1) is ILBCharacterSkinReClaimOperationalActivityBase iLBCharacterSkinReClaimOperationalActivityBase)
		{
			iLBCharacterSkinReClaimOperationalActivityBase._0024qCe();
		}
	}

	public void _0024Rde()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = _0024FTD(OperationalActivityType.OperationalActivityType_AccumulateSelectCard);
		if (iLBOperationalActivityBase != null)
		{
			m_dcBase._0024Cxe(iLBOperationalActivityBase._0024DCe());
		}
	}

	protected void _0024aBc(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1, int _1 = 0)
	{
		if (_0024DTD(_1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase)
		{
			switch (_1)
			{
			case AccumulateSelectCardReceiveRewardType.PhaseReward:
				m_dcBase._0024Bxe(_1, _1, _1: true);
				break;
			case AccumulateSelectCardReceiveRewardType.MilestoneReward:
			{
				AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo2 = iLBAccumulateSelectCardOperationalActivityBase._0024Rce(_1);
				m_dcBase._0024cxe(_1, _1, _1: true, accumulateSelectCardMilestoneInfo2.ClaimedTopRewardIndex);
				break;
			}
			case AccumulateSelectCardReceiveRewardType.MilestoneNodeReward:
			{
				AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = iLBAccumulateSelectCardOperationalActivityBase._0024Rce(_1);
				m_dcBase._0024cxe(_1, _1, accumulateSelectCardMilestoneInfo.HasClaimedMilestoneReward, _1);
				break;
			}
			default:
				_0024MPB("GamePlayerCompOperationalActivityBase::OnAccumulateSelectCardReceiveRewards Unknown AccumulateSelectCardReceiveRewardType");
				break;
			}
		}
	}

	public bool _0024KTD(out int _1)
	{
		if (!_0024SvD(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024fTD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = iLBEnchantmentScrollSelectOperationalActivityBase._0024Vce();
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024Tce() <= 0 && !_0024Klb._0024ucD(configDataEnchantmentScrollSelectInfo.NeedItems))
		{
			_1 = 3002;
			return false;
		}
		if (_0024Klb._0024scD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024lTD(int _1, out int _1)
	{
		if (!_0024SvD(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024fTD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = iLBEnchantmentScrollSelectOperationalActivityBase._0024Vce();
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024vce(_1))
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
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024uce() < selectTimesRewardInfo.SelectTimes)
		{
			_1 = 6947;
			return false;
		}
		if (_0024Klb._0024scD(BagType.BagType_EnchantmentScroll))
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024ABc()
	{
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024fTD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		ConfigDataEnchantmentScrollSelectInfo configDataEnchantmentScrollSelectInfo = iLBEnchantmentScrollSelectOperationalActivityBase._0024Vce();
		int num = 1;
		if (iLBEnchantmentScrollSelectOperationalActivityBase._0024Tce() <= 0)
		{
			num = 0;
			_0024Klb._0024rcD(configDataEnchantmentScrollSelectInfo.NeedItems, GameFunctionType.GameFunctionType_EnchantmentScrollSelect);
		}
		m_dcBase._0024TWe(iLBEnchantmentScrollSelectOperationalActivityBase._0024DCe(), 1, num);
	}

	protected void _0024bBc(int _1)
	{
		ILBEnchantmentScrollSelectOperationalActivityBase iLBEnchantmentScrollSelectOperationalActivityBase = _0024fTD<ILBEnchantmentScrollSelectOperationalActivityBase>(OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect);
		m_dcBase._0024uWe(iLBEnchantmentScrollSelectOperationalActivityBase._0024DCe(), _1);
	}

	private int _0024sde()
	{
		return m_compBasicCtxBase._0024VdD();
	}

	int ILBOperationalActivityEnv._0024NDe()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sde
		return this._0024sde();
	}

	private DateTime _0024Sde()
	{
		return m_compBasicCtxBase._0024Jpd();
	}

	DateTime ILBOperationalActivityEnv._0024oDe()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Sde
		return this._0024Sde();
	}

	public DateTime _0024tde()
	{
		return m_compBasicCtxBase._0024DDD();
	}

	private bool _0024Tde(int _1)
	{
		return m_compMission._0024ZRD(_1);
	}

	bool ILBOperationalActivityEnv._0024ODe(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Tde
		return this._0024Tde(_1);
	}

	private void _0024ude(ILBMissionOperationalActivityBase _1, int _1)
	{
		m_dcBase._0024fWe(_1._0024DCe(), _1, OperationalActivityMissionStatus.Completed);
	}

	void ILBOperationalActivityEnv._0024pDe(ILBMissionOperationalActivityBase _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ude
		this._0024ude(_1, _1);
	}

	private void _0024Ude(ILBMissionOperationalActivityBase _1, int _1, int _1)
	{
		m_dcBase._0024EWe(_1._0024DCe(), _1, _1);
	}

	void ILBOperationalActivityEnv._0024PDe(ILBMissionOperationalActivityBase _1, int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ude
		this._0024Ude(_1, _1, _1);
	}

	private void _0024vde()
	{
		_0024eBc();
	}

	void ILBOperationalActivityEnv._0024qDe()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vde
		this._0024vde();
	}

	private bool _0024Vde(int _1, out ILBGamePlayerProcessingMissionBase _1, out int _1, bool _1, bool _1)
	{
		return m_compMission._0024cSD(_1, out _1, out _1, _1, _1);
	}

	bool ILBOperationalActivityEnv._0024QDe(int _1, out ILBGamePlayerProcessingMissionBase _1, out int _1, bool _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Vde
		return this._0024Vde(_1, out _1, out _1, _1, _1);
	}

	private void _0024wde(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_BackFlow)
		{
			DateTime dateTime = UnnaturalTimeCalculator._0024RMb(m_compBasicCtxBase._0024Jpd());
			m_dcBase._0024JWe(_1._0024DCe(), dateTime);
		}
	}

	void ILBOperationalActivityEnv._0024rDe(ILBOperationalActivityBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wde
		this._0024wde(_1);
	}

	private void _0024Wde(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney)
		{
			m_dcBase._0024SWe(_1._0024DCe(), 0);
		}
	}

	void ILBOperationalActivityEnv._0024RDe(ILBOperationalActivityBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Wde
		this._0024Wde(_1);
	}

	private void _0024xde(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_SpringFestivalLionDance)
		{
			m_dcBase._0024PWe(_1._0024DCe(), 0);
		}
	}

	void ILBOperationalActivityEnv._0024sDe(ILBOperationalActivityBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xde
		this._0024xde(_1);
	}

	private bool _0024Xde(int _1)
	{
		GiftStoreItem giftStoreItem = m_compGiftStoreBase._0024TTD(_1);
		if (giftStoreItem == null || giftStoreItem.BoughtNum == 0)
		{
			return false;
		}
		return true;
	}

	bool ILBOperationalActivityEnv._0024SDe(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Xde
		return this._0024Xde(_1);
	}

	public void _0024yde(ILBOperationalActivityBase _1, int _1, int _1)
	{
		if (_1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_AccumulateSelectCard)
		{
			m_dcBase._0024Axe(_1._0024DCe(), _1, _1);
		}
	}

	public void _0024Yde(ILBOperationalActivityBase _1, int _1, DateTime _1)
	{
		if (_1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_AccumulateSelectCard)
		{
			m_dcBase._0024bxe(_1._0024DCe(), _1, _1);
		}
	}

	public void _0024zde(ILBOperationalActivityBase _1, int _1)
	{
		if (_1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_SelectWishJewelry)
		{
			m_dcBase._0024dxe(_1._0024DCe(), _1);
		}
	}

	public void _0024Zde(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_SelectWishJewelry)
		{
			m_dcBase._0024Dxe(_1._0024DCe());
		}
	}

	public void _0024aDe(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_CharacterSkinReClaim)
		{
			m_dcBase._0024exe(_1._0024DCe());
		}
	}

	public void _0024ADe(ILBOperationalActivityBase _1, OperationalActivityEventTriggerStatus _1)
	{
		if (_1 != null)
		{
			m_dcBase._0024eWe(_1._0024DCe(), _1);
		}
	}

	public void _0024bDe(ILBOperationalActivityBase _1)
	{
		if (_1 != null)
		{
			if (_0024mlb != null)
			{
				_0024mlb(_1);
			}
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.OperationalActivityStarted, _1._0024dCe()));
		}
	}

	public virtual void _0024BDe(ILBOperationalActivityBase _1, int _1)
	{
	}

	public bool _0024cDe(int _1)
	{
		return m_compBattleBase._0024ufd(_1);
	}

	public bool _0024mTD(int _1, bool _1, DateTime _1, out int _1)
	{
		ILBFreeTenSelectOperationalActivity iLBFreeTenSelectOperationalActivity = _0024fTD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect);
		if (iLBFreeTenSelectOperationalActivity == null)
		{
			_1 = 6906;
			return false;
		}
		if (!iLBFreeTenSelectOperationalActivity._0024hCe(_1))
		{
			_1 = 6907;
			return false;
		}
		if (!iLBFreeTenSelectOperationalActivity._0024wce(_1, _1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public DateTime _0024MTD(int _1, DateTime _1)
	{
		return _0024fTD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect)?._0024Wce(_1, _1) ?? DateTime.MinValue;
	}

	public void _0024CDe(DateTime _1)
	{
		ILBFreeTenSelectOperationalActivity iLBFreeTenSelectOperationalActivity = _0024fTD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect);
		if (iLBFreeTenSelectOperationalActivity != null)
		{
			m_dcBase._0024wWe(iLBFreeTenSelectOperationalActivity._0024DCe(), _1);
		}
	}

	public void _0024dDe(int _1)
	{
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024fTD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (iLBSpringFestivalOperationalBase == null)
		{
			_0024MPB("AddFestivelValue::userId={0}, failed, activity not found.", m_compBasicCtxBase._0024PeD());
		}
		else
		{
			m_dcBase._0024nWe(iLBSpringFestivalOperationalBase._0024DCe(), iLBSpringFestivalOperationalBase._0024Fde() + _1);
		}
	}

	public bool _0024LTD(int _1, int _1, out int _1)
	{
		if (!_0024SvD(OperationalActivityType.OperationalActivityType_GuildConvene, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024fTD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		ConfigDataGuildConveneInfo configDataGuildConveneInfo = iLBGuildConveneOperationalActivityBase._0024yce();
		if (_1 < 0 || _1 >= configDataGuildConveneInfo.ContributionRewardInfos.Count)
		{
			_1 = -33;
			return false;
		}
		if (iLBGuildConveneOperationalActivityBase._0024xce(_1))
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
		if (_0024Klb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024BBc(int _1)
	{
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024fTD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		m_dcBase._0024UWe(iLBGuildConveneOperationalActivityBase._0024DCe(), _1);
	}

	public void _0024DDe()
	{
		ILBFreeTenSelectOperationalActivity iLBFreeTenSelectOperationalActivity = _0024fTD<ILBFreeTenSelectOperationalActivity>(OperationalActivityType.OperationalActivityType_FreeTenSelect);
		if (iLBFreeTenSelectOperationalActivity != null)
		{
			m_dcBase._0024WWe(iLBFreeTenSelectOperationalActivity._0024DCe());
		}
	}

	public void _0024eDe(int _1)
	{
		if (_1 <= 0)
		{
			_0024MPB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution pram err. addContribution={0}", _1);
			return;
		}
		int _2 = 0;
		if (!_0024SvD(OperationalActivityType.OperationalActivityType_GuildConvene, out _2, ActivtyOpenLimitFlag.RewardEnd))
		{
			_0024MPB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution activity state err. errCode={0}", _2);
			return;
		}
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024fTD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		int num = Math.Min(iLBGuildConveneOperationalActivityBase._0024yce().PlayerContributionLimit - iLBGuildConveneOperationalActivityBase._0024Xce(), _1);
		if (num <= 0)
		{
			_0024lPB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution player contribution limit. addContribution={0}", _1);
			return;
		}
		m_dcBase._0024vWe(iLBGuildConveneOperationalActivityBase._0024DCe(), num);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.AddGuildConveneContribution, 4);
		objectGameEvent._0024ZGb(0, iLBGuildConveneOperationalActivityBase._0024dCe());
		objectGameEvent._0024ZGb(1, iLBGuildConveneOperationalActivityBase._0024DCe());
		objectGameEvent._0024ZGb(2, num);
		objectGameEvent._0024ZGb(3, m_compBasicCtxBase._0024PeD());
		m_compEventPipeBase._0024AnD(objectGameEvent);
		_0024lPB("GamePlayerCompOperationalActivityBase::AddGuildConveneContribution addContribution={0} realAdd={1} currContribution={2}", _1, num, iLBGuildConveneOperationalActivityBase._0024Xce());
	}

	public bool _0024EDe(int _1, out int _1)
	{
		if (_1 <= 0)
		{
			_0024MPB("GamePlayerCompOperationalActivityBase::AddGuildConveneContributionGM pram err. addContribution={0}", _1);
			_1 = 4002;
			return false;
		}
		if (!_0024SvD(OperationalActivityType.OperationalActivityType_GuildConvene, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			_0024MPB("GamePlayerCompOperationalActivityBase::AddGuildConveneContributionGM activity state err. errCode={0}", _1);
			return false;
		}
		ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024fTD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.AddGuildConveneContribution, 4);
		objectGameEvent._0024ZGb(0, iLBGuildConveneOperationalActivityBase._0024dCe());
		objectGameEvent._0024ZGb(1, iLBGuildConveneOperationalActivityBase._0024DCe());
		objectGameEvent._0024ZGb(2, _1);
		m_compEventPipeBase._0024AnD(objectGameEvent);
		objectGameEvent._0024ZGb(3, "GM");
		_1 = 0;
		return true;
	}

	protected void _0024cBc()
	{
		int  = 0;
		if (_0024SvD(OperationalActivityType.OperationalActivityType_GuildConvene, out , ActivtyOpenLimitFlag.RewardEnd))
		{
			ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase = _0024fTD<ILBGuildConveneOperationalActivityBase>(OperationalActivityType.OperationalActivityType_GuildConvene);
			m_dcBase._0024VWe(iLBGuildConveneOperationalActivityBase._0024DCe());
		}
	}

	public bool _0024UvD(ulong _1, int _1, int _1, out int _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (!(_0024DTD(_1) is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase))
		{
			_1 = 6906;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024JCe(dateTime))
		{
			_1 = 6955;
			return false;
		}
		if (lBRechargeSignOperationalActivityBase._0024ICe(dateTime))
		{
			_1 = 6916;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024SCe(_1))
		{
			_1 = 12353;
			return false;
		}
		if (!lBRechargeSignOperationalActivityBase._0024TCe(_1, _1))
		{
			_1 = 12351;
			return false;
		}
		if (lBRechargeSignOperationalActivityBase._0024vCe(_1, _1))
		{
			_1 = 12352;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024vvD(ulong _1, int _1, int _1)
	{
		m_dcBase._0024ZWe(_1, _1, _1);
	}

	public UTuple<bool, int> _0024VvD(MultiDropFuncType _1)
	{
		UTuple<bool, int> result = new UTuple<bool, int>(_1: false, 0);
		LBShowOperationalActivityBase lBShowOperationalActivityBase = _0024fTD<LBShowOperationalActivityBase>(OperationalActivityType.OperationalActivityType_MultiDrop);
		if (lBShowOperationalActivityBase == null)
		{
			return result;
		}
		if (!lBShowOperationalActivityBase._0024HCe(m_compBasicCtxBase._0024Jpd()))
		{
			return result;
		}
		ConfigDataMultiDropInfo configDataMultiDropInfo = ConfigDataLoader.Instance.GetConfigDataMultiDropInfo((int)_1);
		if (configDataMultiDropInfo == null)
		{
			return result;
		}
		DayOfWeek dayOfWeek = m_compBasicCtxBase._0024Jpd().DayOfWeek;
		int item = (int)((dayOfWeek == DayOfWeek.Sunday) ? ((DayOfWeek)7) : dayOfWeek);
		if (!configDataMultiDropInfo.DayOfWeek.Contains(item))
		{
			return result;
		}
		return new UTuple<bool, int>(_1: true, configDataMultiDropInfo.DropRate);
	}

	public int _0024wvD(int _1)
	{
		return (int)m_compDataStatisticsBase._0024WkD(StatisticalDataType.ActivityActiveValue, _1);
	}

	public List<LinearGiftItem> _0024WvD(ulong _1)
	{
		if (!(_0024DTD(_1) is LBLinearGiftOperationalActivityBase lBLinearGiftOperationalActivityBase))
		{
			return null;
		}
		return lBLinearGiftOperationalActivityBase._0024rCe();
	}

	public IEnumerable<ItemInfo> _0024CBc(int _1, int _1)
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

	protected virtual void _0024fDe(ulong _1, int _1, DateTime _1)
	{
		m_dcBase._0024YWe(_1, _1, _1: true, _1);
	}

	protected bool _0024dBc(int _1)
	{
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo == null || configDataGiftStoreItemInfo.GiftType != GiftType.GiftType_RechargeSign)
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (!(_0024FTD(OperationalActivityType.OperationalActivityType_RechargeSign) is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase) || !lBRechargeSignOperationalActivityBase._0024hCe(dateTime))
		{
			return false;
		}
		foreach (ActivityParam operationalActivityParm in lBRechargeSignOperationalActivityBase._0024ECe().OperationalActivityParms)
		{
			if (operationalActivityParm.P2 == 4 && operationalActivityParm.P1 == _1)
			{
				_0024fDe(lBRechargeSignOperationalActivityBase._0024DCe(), configDataGiftStoreItemInfo.GiftParams1, dateTime);
				return true;
			}
		}
		return false;
	}

	protected void _0024DBc(ulong _1, int _1)
	{
		m_dcBase._0024axe(_1, _1);
	}

	private void _0024eBc()
	{
		_0024KPB("DailySignRechargeSignActivity try sign");
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (ILBOperationalActivityBase item in _0024cTD(OperationalActivityType.OperationalActivityType_RechargeSign))
		{
			if (!(item is LBRechargeSignOperationalActivityBase lBRechargeSignOperationalActivityBase) || !lBRechargeSignOperationalActivityBase._0024HCe(dateTime))
			{
				continue;
			}
			int num = lBRechargeSignOperationalActivityBase._0024tCe();
			ulong num2 = lBRechargeSignOperationalActivityBase._0024DCe();
			foreach (RechargeSignActivityInfo item2 in lBRechargeSignOperationalActivityBase._0024UCe())
			{
				if (!(dateTime < UnnaturalTimeCalculator._0024vMb(item2.LastSignTime)) && item2.SignedDays < num)
				{
					int num3 = item2.SignedDays + 1;
					m_dcBase._0024zWe(num2, item2.Id, num3, dateTime);
					_0024KPB($"DailySignRechargeSignActivity sign insId:{num2} activeId:{lBRechargeSignOperationalActivityBase._0024dCe()} signId:{item2.Id} day:{num3}");
				}
			}
		}
	}

	public bool _0024OTD(out int _1)
	{
		if (!_0024SvD(OperationalActivityType.OperationalActivityType_SpringFestival, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024fTD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		int num = iLBSpringFestivalOperationalBase._0024fde();
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(num);
		if (configDataSpringFestivalInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (ConfigDataFestiveValueInfo.GetMaxLevel(num) > iLBSpringFestivalOperationalBase._0024gde())
		{
			_1 = 6934;
			return false;
		}
		int decorateBoxNeedFestiveValue = configDataSpringFestivalInfo.DecorateBoxNeedFestiveValue;
		if (iLBSpringFestivalOperationalBase._0024Fde() < decorateBoxNeedFestiveValue)
		{
			_1 = 6933;
			return false;
		}
		if (_0024Klb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024nTD()
	{
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024fTD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalOperationalBase._0024fde());
		_0024dDe(-configDataSpringFestivalInfo.DecorateBoxNeedFestiveValue);
	}

	public void _0024XvD()
	{
		LBSpringFestivalOperationalActivityBase lBSpringFestivalOperationalActivityBase = _0024fTD<LBSpringFestivalOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		ulong num = lBSpringFestivalOperationalActivityBase._0024DCe();
		int num2 = lBSpringFestivalOperationalActivityBase._0024Fde();
		int num3 = lBSpringFestivalOperationalActivityBase._0024gde();
		ConfigDataFestiveValueInfo config = ConfigDataFestiveValueInfo.GetConfig(lBSpringFestivalOperationalActivityBase._0024fde(), num3);
		int num4 = num2 - config.NeedFestiveValue;
		int num5 = num3 + 1;
		m_dcBase._0024NWe(num, num5);
		m_dcBase._0024nWe(num, num4);
	}

	public bool _0024NTD(out int _1)
	{
		if (!_0024SvD(OperationalActivityType.OperationalActivityType_SpringFestival, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024fTD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (iLBSpringFestivalOperationalBase == null)
		{
			_1 = 6906;
			return false;
		}
		int num = iLBSpringFestivalOperationalBase._0024fde();
		int num2 = iLBSpringFestivalOperationalBase._0024gde();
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
		if (config.NeedFestiveValue > iLBSpringFestivalOperationalBase._0024Fde())
		{
			_1 = 6933;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024FDe(int _1)
	{
		m_dcBase._0024nWe(_0024FTD(OperationalActivityType.OperationalActivityType_SpringFestival)._0024DCe(), _1);
	}

	public bool _0024oTD(int _1, int _1, out int _1)
	{
		if (!_0024SvD(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ILBSpringFestivalLionDanceOperationalActivityBase iLBSpringFestivalLionDanceOperationalActivityBase = _0024fTD<ILBSpringFestivalLionDanceOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance);
		if (!iLBSpringFestivalLionDanceOperationalActivityBase._0024ade().Contains(_1))
		{
			_1 = 6940;
			return false;
		}
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalLionDanceOperationalActivityBase._0024XCe());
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
		if (iLBSpringFestivalLionDanceOperationalActivityBase._0024YCe() >= configDataSpringFestivalInfo.PlayLionDanceCount)
		{
			_1 = 6937;
			return false;
		}
		if (_1 >= configDataSpringFestivalLionDanceInfo.HighestScore)
		{
			_1 = 6939;
			return false;
		}
		if (_0024Klb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024xvD(int _1, int _1, int _1, int _1, int _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("songConfId={0}, score={1}, evaluation={2}, blowCount={3}, batterCount={4}", _1, _1, _1, _1, _1);
		_0024lPB("CompletedLionDance: {0}", stringBuilder.ToString());
		ILBSpringFestivalLionDanceOperationalActivityBase iLBSpringFestivalLionDanceOperationalActivityBase = _0024fTD<ILBSpringFestivalLionDanceOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance);
		ulong num = iLBSpringFestivalLionDanceOperationalActivityBase._0024DCe();
		int num2 = iLBSpringFestivalLionDanceOperationalActivityBase._0024yCe(_1);
		bool flag = false;
		if (!iLBSpringFestivalLionDanceOperationalActivityBase._0024zCe().Contains(_1))
		{
			m_dcBase._0024pWe(num, _1, _1);
			flag = true;
			num2 = 0;
		}
		else
		{
			num2 = iLBSpringFestivalLionDanceOperationalActivityBase._0024yCe(_1);
		}
		if (iLBSpringFestivalLionDanceOperationalActivityBase._0024yCe(_1) < _1)
		{
			m_dcBase._0024OWe(num, _1, _1);
		}
		int num3 = iLBSpringFestivalLionDanceOperationalActivityBase._0024yCe(_1);
		int num4 = iLBSpringFestivalLionDanceOperationalActivityBase._0024YCe() + 1;
		m_dcBase._0024PWe(num, num4);
		m_dcBase._0024qWe(num, iLBSpringFestivalLionDanceOperationalActivityBase._0024ZCe() + 1);
		ConfigDataMusicalSongInfo configDataMusicalSongInfo = ConfigDataLoader.Instance.GetConfigDataMusicalSongInfo(_1);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("bgm: ", _1.ToString());
		dictionary.Add("difficulty", configDataMusicalSongInfo.Difficulty.ToString());
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_MusicGame, null, ScoreChangeType.ScoreChangeType_None, _1, 0, num2, num3, JsonConvert.SerializeObject(dictionary));
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.LionDanceCompleted, 5);
		objectGameEvent._0024ZGb(0, _1);
		objectGameEvent._0024ZGb(1, _1);
		objectGameEvent._0024ZGb(2, _1);
		objectGameEvent._0024ZGb(3, _1);
		objectGameEvent._0024ZGb(4, flag);
		m_compEventPipeBase._0024AnD(objectGameEvent);
	}

	public void _0024gDe()
	{
		ulong num = _0024FTD(OperationalActivityType.OperationalActivityType_SpringFestivalLionDance)._0024DCe();
		m_dcBase._0024SWe(num, 0);
	}

	public bool _0024rvD(Dictionary<int, int> _1, out int _1, int _1)
	{
		if (_1 < 0)
		{
			_0024MPB("scoreOffset={0} invalid, it must be positive", _1);
			_1 = 6944;
			return false;
		}
		if (!_0024SvD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ILBSpringFestivalMakeMoneyOperationalActivityBase iLBSpringFestivalMakeMoneyOperationalActivityBase = _0024fTD<ILBSpringFestivalMakeMoneyOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney);
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalMakeMoneyOperationalActivityBase._0024Bde());
		if (configDataSpringFestivalInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (configDataSpringFestivalInfo.PlayMakeMoneyCount <= iLBSpringFestivalMakeMoneyOperationalActivityBase._0024dde())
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
		if (_0024Klb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024RvD(int _1, int _1, int _1, out int _1, out int _1)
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

	public void _0024svD(Dictionary<int, int> _1, int _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, int> item in _1)
		{
			stringBuilder.AppendFormat("monster Id={0}, kill count={1}", item.Key, item.Value);
		}
		stringBuilder.AppendFormat("score offset = {0}", _1);
		_0024lPB("CompletedMakeMoney: {0}", stringBuilder.ToString());
		ILBSpringFestivalMakeMoneyOperationalActivityBase iLBSpringFestivalMakeMoneyOperationalActivityBase = _0024fTD<ILBSpringFestivalMakeMoneyOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney);
		ulong num = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024DCe();
		int num2 = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024cde();
		int num3 = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024Cde();
		int num4 = 0;
		int num5 = 0;
		foreach (KeyValuePair<int, int> item2 in _1)
		{
			ConfigDataTianLuNaCaiDropInfo configDataTianLuNaCaiDropInfo = ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiDropInfo(item2.Key);
			num5 += configDataTianLuNaCaiDropInfo.CollectedValue * item2.Value;
			num4 += configDataTianLuNaCaiDropInfo.Score * item2.Value;
		}
		num4 += _1;
		_0024RvD(num2, num3, num5, out var _2, out var _3);
		m_dcBase._0024rWe(num, _2);
		m_dcBase._0024RWe(num, _3);
		int num6 = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024dde() + 1;
		m_dcBase._0024SWe(num, num6);
		if (num4 > iLBSpringFestivalMakeMoneyOperationalActivityBase._0024Dde())
		{
			m_dcBase._0024QWe(num, num4);
		}
		m_dcBase._0024sWe(num, _1);
		m_dcBase._0024tWe(num, iLBSpringFestivalMakeMoneyOperationalActivityBase._0024Ede() + 1);
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_MakeMoney, null, ScoreChangeType.ScoreChangeType_None, num4, 0, num2, _2);
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.MakeMoneyCompleted, 3);
		objectGameEvent._0024ZGb(0, _2 - num2);
		objectGameEvent._0024ZGb(1, num4);
		objectGameEvent._0024ZGb(2, _1);
		m_compEventPipeBase._0024AnD(objectGameEvent);
	}

	public void _0024GDe()
	{
		ulong num = _0024FTD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney)._0024DCe();
		m_dcBase._0024SWe(num, 0);
	}

	public void _0024hDe(int _1)
	{
		ulong num = _0024FTD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney)._0024DCe();
		m_dcBase._0024rWe(num, _1);
	}

	public bool _0024pTD(out int _1)
	{
		if (!_0024SvD(OperationalActivityType.OperationalActivityType_SpringFestival, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		ILBSpringFestivalOperationalBase iLBSpringFestivalOperationalBase = _0024fTD<ILBSpringFestivalOperationalBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (iLBSpringFestivalOperationalBase == null)
		{
			_1 = 6906;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalOperationalBase._0024fde()) == null)
		{
			_1 = 3101;
			return false;
		}
		if (!iLBSpringFestivalOperationalBase._0024Ide(out _1))
		{
			return false;
		}
		if (_0024Klb._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024PTD(bool _1)
	{
		LBSpringFestivalOperationalActivityBase lBSpringFestivalOperationalActivityBase = _0024fTD<LBSpringFestivalOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (lBSpringFestivalOperationalActivityBase != null)
		{
			m_dcBase._0024oWe(lBSpringFestivalOperationalActivityBase._0024DCe(), _1);
		}
	}

	public void _0024qTD(int _1, int _1)
	{
		LBSpringFestivalOperationalActivityBase lBSpringFestivalOperationalActivityBase = _0024fTD<LBSpringFestivalOperationalActivityBase>(OperationalActivityType.OperationalActivityType_SpringFestival);
		if (lBSpringFestivalOperationalActivityBase != null)
		{
			m_dcBase._0024MWe(lBSpringFestivalOperationalActivityBase._0024DCe(), _1, _1);
		}
	}
}
