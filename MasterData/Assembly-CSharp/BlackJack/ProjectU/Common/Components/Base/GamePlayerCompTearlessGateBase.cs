using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;
using BlackJack.UtilityTools;
using FixMath.NET;
using ProjectU.LogicBase.Common;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompTearlessGateBase : GamePlayerCompBase, IGamePlayerCompTearlessGateBase, IGamePlayerComp, IGamePlayerTearlessGateBase, IGamePlayerTearlessGateEnv, IGameEventPipeListener, ICustomizedProviderForBattle, ITearlessGateBufOwner, ITearlessGateDamageEnv, IGridEnv<TearlessGateGridInfo>
{
	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private IGamePlayerCompFaBaoBase _0024Ypb;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	private IGamePlayerCompConditionBase _0024zpb;

	private IGamePlayerCompProgressRewardBase _0024Zpb;

	protected IOperateLog m_operateLog;

	protected Random m_random;

	private ITearlessGateDataContainerBase _0024aPb;

	private bool _0024APb;

	protected TearlessGateOptContext m_context = new TearlessGateOptContext();

	protected List<ProTearlessGateCommonResultInfo> m_pbResultInfoList = new List<ProTearlessGateCommonResultInfo>();

	protected static int[] AdjacentDirsX = new int[4] { 0, 1, 0, -1 };

	protected static int[] AdjacentDirsY = new int[4] { 1, 0, -1, 0 };

	protected static int[] SurroundDirsX = new int[8] { -1, -1, -1, 0, 0, 1, 1, 1 };

	protected static int[] SurroundDirsY = new int[8] { -1, 0, 1, -1, 1, -1, 0, 1 };

	private static readonly List<GameEventIdDefine> _0024bPb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.FaBaoLevelUp,
		GameEventIdDefine.CompleteMission
	};

	private TearlessGatePropertiesProviderBufs _0024BPb;

	protected List<ITearlessGateBuf> m_bufs = new List<ITearlessGateBuf>();

	protected List<ITearlessGateBuf> m_curLevelBufs = new List<ITearlessGateBuf>();

	private List<ITearlessGateBuf> _0024cPb = new List<ITearlessGateBuf>(0);

	public Dictionary<int, TearlessGateDamage> m_dicDamage = new Dictionary<int, TearlessGateDamage>();

	private ListPool<TearlessGateGridInfo> _0024CPb = new ListPool<TearlessGateGridInfo>();

	private Dictionary<int, ITearlessGateBuf> _0024dPb = new Dictionary<int, ITearlessGateBuf>();

	private Dictionary<int, List<ITearlessGateBuf>> _0024DPb = new Dictionary<int, List<ITearlessGateBuf>>();

	private Dictionary<int, ITearlessGateBuf> _0024ePb = new Dictionary<int, ITearlessGateBuf>();

	private int _0024EPb;

	private bool _0024fPb = true;

	private List<int> _0024FPb = new List<int>();

	private bool _0024gPb = true;

	protected List<TearlessItem> m_items = new List<TearlessItem>();

	protected Dictionary<Grid2D, TearlessGateMonster> m_monsters = new Dictionary<Grid2D, TearlessGateMonster>();

	protected Dictionary<int, Dictionary<Grid2D, TearlessGateMonster>> m_levelToMonstersCache = new Dictionary<int, Dictionary<Grid2D, TearlessGateMonster>>();

	protected static readonly Dictionary<Grid2D, TearlessGateMonster> s_emptyMonsters = new Dictionary<Grid2D, TearlessGateMonster>(0);

	protected IPropertiesCalculaterPool m_propertiesCalculaterPool;

	protected PropertiesCalculater m_propertiesCalculater;

	protected GamePlayerCompTearlessGateBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "TearlessGate";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		IGamePlayerCompOwner gamePlayerCompOwner = _0024fQB();
		_0024aPb = gamePlayerCompOwner._0024CQd();
		m_compBasicCtxBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compBagBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compFuncOpenBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024Ypb = gamePlayerCompOwner._0024ypD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compMissionBase = gamePlayerCompOwner._0024ypD<IGamePlayerCompMissionBase>("Mission");
		_0024zpb = gamePlayerCompOwner._0024ypD<IGamePlayerCompConditionBase>("Condition");
		_0024Zpb = gamePlayerCompOwner._0024ypD<IGamePlayerCompProgressRewardBase>("ProgressReward");
		m_random = m_compBasicCtxBase._0024WID();
		m_operateLog = gamePlayerCompOwner._0024zpD().GetOperateLog();
		if (!_0024APb)
		{
			_0024amc();
			_0024elc();
			_0024pKc();
			_0024nlc();
		}
		m_compEventPipeBase._0024PsD(this);
		_0024Ypb.EventOnFaBaoCompInitEnd += () =>
		{
			if (!_0024xlc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
			{
				return;
			}
			foreach (int item in _0024Ulc())
			{
				int  = 0;
				if (_0024Ypb._0024nSD(item, out ))
				{
					_0024Wlc(item, );
				}
			}
		};
		m_compBagBase._0024BHD((BagItem bagItem) =>
		{
			if (_0024aPb._0024tIE() != null && bagItem.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
			{
				bool flag = _0024aPb._0024aJE().Contains(bagItem.m_itemId);
				_0024aPb._0024AJE(bagItem.m_itemId);
				if (!flag)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add(bagItem.m_itemId.ToString(), 1.ToString());
					int num = ((_0024aPb._0024tIE() != null) ? _0024aPb._0024tIE().GameConfId : 0);
					m_operateLog.OutputTearlessGateEventOperateLog(num, _0024aPb._0024YIE(), "HandbookCollect", 0, 0, dictionary, 0, null);
				}
			}
		}, ItemType.ItemType_TearlessGateSecret, 0);
		_0024Zpb._0024Wke(ProgressRewardType.ProgressRewardType_TearlessGateFaBaoFacultyTotalLevel, delegate
		{
			return _0024Kce();
		});
		_0024APb = true;
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		m_compBasicCtxBase.EventOnWeekRefresh += () =>
		{
			int num = _0024Ece();
			if (num > 0)
			{
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint);
				m_compBagBase._0024MhD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_TearlessGate);
			}
			_0024aPb._0024FjE();
			_0024aPb._0024ejE(0);
		};
		m_compBagBase._0024BHD((BagItem bagItem) =>
		{
			if (_0024aPb._0024tIE() != null && bagItem.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
			{
				for (int i = 0; i < bagItem.m_count; i++)
				{
					TearlessItem tearlessItem = _0024JLc(bagItem.m_itemId);
					if (tearlessItem == null)
					{
						break;
					}
					_0024ilc(tearlessItem._0024woe());
				}
				_0024aPb._0024sjE(TearlessGateStatType.AddItem, bagItem.m_itemId, bagItem.m_count);
			}
		}, ItemType.ItemType_TearlessGateSecret, 0);
		m_compBagBase._0024BHD((BagItem bagItem) =>
		{
			if (_0024aPb._0024tIE() != null && bagItem.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
			{
				for (int i = 0; i < bagItem.m_count; i++)
				{
					TearlessItem tearlessItem = _0024JLc(bagItem.m_itemId);
					if (tearlessItem == null)
					{
						break;
					}
					_0024ilc(tearlessItem._0024woe());
				}
				_0024aPb._0024sjE(TearlessGateStatType.AddItem, bagItem.m_itemId, bagItem.m_count);
			}
		}, ItemType.ItemType_Item, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint));
		return true;
	}

	protected void _0024pKc(bool _1 = true)
	{
		if (_0024aPb._0024tIE() != null)
		{
			_0024Elc();
			_0024aLc();
			_0024plc();
			_0024ILc();
			if (_1)
			{
				_0024PLc();
			}
		}
	}

	protected void _0024PKc()
	{
		_0024jLc();
		_0024rlc();
		_0024flc();
		_0024QLc();
	}

	protected virtual void _0024xNe()
	{
		int num = _0024Ece();
		if (num > 0)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint);
			m_compBagBase._0024MhD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_TearlessGate);
		}
		_0024aPb._0024FjE();
		_0024aPb._0024ejE(0);
	}

	public TearlessGateGridInfo _0024ZBe(Grid2D _1)
	{
		return _0024aPb._0024jjE(_1);
	}

	public bool _0024ace(int _1, List<int> _1, out int _1)
	{
		if (_0024aPb._0024tIE() != null)
		{
			_1 = 12700;
			return false;
		}
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(_1);
		if (configDataTearlessGateGameInfo == null)
		{
			_1 = 12707;
			return false;
		}
		if (!_0024zpb._0024aPD(configDataTearlessGateGameInfo.UnlockCondList, out _1))
		{
			return false;
		}
		if (!m_compBasicCtxBase._0024ZiD(TearlessGateHelper._0024eMb(_1, _0024aPb._0024DjE())))
		{
			_1 = 2005;
			return false;
		}
		if (_1.Count > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateGameFabaoCount))
		{
			_1 = 12708;
			return false;
		}
		foreach (int item in _1)
		{
			if (ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(item) == null)
			{
				_1 = 12708;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024Ace(out int _1)
	{
		if (_0024aPb._0024tIE() == null)
		{
			_1 = 12709;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024bce(Grid2D _1, out int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024aPb._0024jjE(_1);
		if (tearlessGateGridInfo == null)
		{
			_1 = 12701;
			return false;
		}
		if (tearlessGateGridInfo.GridState >= TearlessGateGridState.Reveal)
		{
			_1 = 12702;
			return false;
		}
		bool canReveal = false;
		bool isLocked = false;
		_0024UKc(tearlessGateGridInfo.Pos, (TearlessGateGridInfo tearlessGateGridInfo2) =>
		{
			canReveal |= tearlessGateGridInfo2.GridState >= TearlessGateGridState.Reveal;
			isLocked |= tearlessGateGridInfo2.GridType == TearlessGateGridType.Battle && tearlessGateGridInfo2.GridState == TearlessGateGridState.Reveal;
		});
		if (!canReveal)
		{
			_1 = 12704;
			return false;
		}
		if (isLocked)
		{
			_1 = 12705;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Bce(Grid2D _1, int _1, int _1, out int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024aPb._0024jjE(_1);
		if (tearlessGateGridInfo == null || !TearlessGateHelper._0024FMb(tearlessGateGridInfo.GridType))
		{
			_1 = 12701;
			return false;
		}
		if (tearlessGateGridInfo.EventId != _1)
		{
			_1 = 12701;
			return false;
		}
		if (tearlessGateGridInfo.GridType == TearlessGateGridType.Battle && !(tearlessGateGridInfo as TearlessGateBattleGridInfo)._0024Zmb())
		{
			if (tearlessGateGridInfo.GridState != TearlessGateGridState.WaitForComplete)
			{
				_1 = 12722;
				return false;
			}
		}
		else if (tearlessGateGridInfo.GridType == TearlessGateGridType.Choose)
		{
			if (!_0024WKc(tearlessGateGridInfo, _1, _1, out _1))
			{
				return false;
			}
		}
		else if (tearlessGateGridInfo.GridState != TearlessGateGridState.Reveal)
		{
			_1 = 12722;
			return false;
		}
		if (!_0024wKc(_1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024cce(Grid2D _1, List<int> _1, int _1, out int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024aPb._0024jjE(_1);
		if (tearlessGateGridInfo == null)
		{
			_1 = 12701;
			return false;
		}
		if (tearlessGateGridInfo.GridState != TearlessGateGridState.Reveal)
		{
			_1 = 12703;
			return false;
		}
		TearlessGateGameInfo tearlessGateGameInfo = _0024aPb._0024tIE();
		ConfigDataTearlessGateFatigueRuleInfo tearlessGateFatigueRuleInfo = ConfigDataLoader.Instance.GetTearlessGateFatigueRuleInfo(tearlessGateGameInfo.GameConfId, _0024aPb._0024cjE());
		if (tearlessGateFatigueRuleInfo == null)
		{
			_1 = 12707;
			return false;
		}
		if (!tearlessGateFatigueRuleInfo.CanStartBattle)
		{
			_1 = 12752;
			return false;
		}
		if (tearlessGateGridInfo.GridType == TearlessGateGridType.Battle)
		{
			TearlessGateMonster tearlessGateMonster = _0024dOe(_1);
			if (tearlessGateMonster == null || tearlessGateMonster._0024Cnc())
			{
				_1 = 12712;
				return false;
			}
			if (tearlessGateMonster._0024gnc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanBattle))
			{
				_1 = 12716;
				return false;
			}
			if (_1 != null && _1.Count > 0)
			{
				if (_0024NLc())
				{
					_1 = 12739;
					return false;
				}
				if (_1.Distinct().ToList().Count != _1.Count)
				{
					_1 = 12713;
					return false;
				}
				foreach (int item in _1)
				{
					ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(item);
					if (configDataTearlessGateItemInfo == null || configDataTearlessGateItemInfo.ItemType != TearlessGateItemType.TearlessGateItemType_BattleActive)
					{
						_1 = 12714;
						return false;
					}
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item);
					if (!m_compBagBase._0024WhD(configDataItemInfo.ItemType, item, 1))
					{
						_1 = 12715;
						return false;
					}
				}
			}
		}
		else
		{
			if (tearlessGateGridInfo.GridType != TearlessGateGridType.Choose)
			{
				_1 = 12710;
				return false;
			}
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(tearlessGateGridInfo.EventId);
			if (configDataTearlessGateEventInfo == null)
			{
				_1 = 12707;
				return false;
			}
			ConfigDataTearlessGateChooseEventInfo chooseEventInfo = configDataTearlessGateEventInfo.ChooseEventInfo;
			if (chooseEventInfo == null)
			{
				_1 = 12707;
				return false;
			}
			if (_1 < 0 || _1 >= chooseEventInfo.ChooseEffectList.Count)
			{
				_1 = 12708;
				return false;
			}
			ConfigDataTearlessGateChooseEventEffectInfo configDataTearlessGateChooseEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventEffectInfo(chooseEventInfo.ChooseEffectList.get_Item(_1));
			if (configDataTearlessGateChooseEventEffectInfo == null)
			{
				_1 = 12707;
				return false;
			}
			if (configDataTearlessGateChooseEventEffectInfo.EffectType != TearlessGateChooseEventEffectType.TearlessGateChooseEventEffectType_EnterBattle)
			{
				_1 = 12708;
				return false;
			}
			if (_1.Count > 0)
			{
				_1 = 12714;
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Cce(out int _1)
	{
		List<ConfigDataTearlessGateWeeklyRewardRuleInfo> tearlessGateWeeklyRewardRuleInfos = ConfigDataLoader.Instance.GetTearlessGateWeeklyRewardRuleInfos();
		if (tearlessGateWeeklyRewardRuleInfos == null)
		{
			_1 = 12707;
			return false;
		}
		int num = _0024Ece();
		List<int> list = new List<int>();
		foreach (ConfigDataTearlessGateWeeklyRewardRuleInfo item in tearlessGateWeeklyRewardRuleInfos)
		{
			if (num >= item.MinScore && !_0024aPb._0024EjE().Contains(item.Index))
			{
				list.Add(item.Index);
			}
		}
		if (list.Count == 0)
		{
			_1 = 12750;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024dce(Grid2D _1, out int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024aPb._0024jjE(_1);
		if (tearlessGateGridInfo == null || tearlessGateGridInfo.GridType != TearlessGateGridType.EnterHiddenLevel)
		{
			_1 = 12701;
			return false;
		}
		if (_0024aPb._0024xIE() >= 16)
		{
			_1 = 12708;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Dce(Grid2D _1, out int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024aPb._0024jjE(_1);
		if (tearlessGateGridInfo == null || tearlessGateGridInfo.GridType != TearlessGateGridType.ExitHiddenLevel)
		{
			_1 = 12701;
			return false;
		}
		if (_0024aPb._0024xIE() <= 0)
		{
			_1 = 12708;
			return false;
		}
		_1 = 0;
		return true;
	}

	public HashSet<int> _0024ece()
	{
		return _0024aPb._0024AjE();
	}

	public int _0024Ece()
	{
		return m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_Item, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint))?.m_count ?? 0;
	}

	public bool _0024Fce(Grid2D _1, int _1, int _1, out TearlessGateStoreItem _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		TearlessGateGridInfo tearlessGateGridInfo = _0024aPb._0024jjE(_1);
		if (tearlessGateGridInfo == null)
		{
			_1 = 12701;
			return false;
		}
		if (!(tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo))
		{
			_1 = 12701;
			return false;
		}
		if (tearlessGateRandomShopGridInfo.GridState == TearlessGateGridState.Init)
		{
			_1 = 12703;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		if (_1 != 1)
		{
			_1 = 5006;
			return false;
		}
		_1 = tearlessGateRandomShopGridInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem) => tearlessGateStoreItem.Id == _1);
		if (_1 == null)
		{
			_1 = 5001;
			return false;
		}
		ConfigDataTearlessGateRandomStoreItemInfo configDataTearlessGateRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(_1.StoreId);
		if (configDataTearlessGateRandomStoreItemInfo == null)
		{
			_1 = 5001;
			return false;
		}
		if (configDataTearlessGateRandomStoreItemInfo.SellNumMax != 0 && _1.SellNum >= configDataTearlessGateRandomStoreItemInfo.SellNumMax)
		{
			_1 = 5003;
			return false;
		}
		if (configDataTearlessGateRandomStoreItemInfo.SellNumMax != 0 && _1.SellNum + _1 > configDataTearlessGateRandomStoreItemInfo.SellNumMax)
		{
			_1 = 5007;
			return false;
		}
		int num = _0024fce();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			if (!m_compBagBase._0024WhD(needItem.ItemType, needItem.ItemId, count * _1))
			{
				_1 = 5603;
				return false;
			}
		}
		return true;
	}

	public bool _0024gce(out int _1)
	{
		_1 = 0;
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024aPb._0024ojE();
		if (tearlessGateResidentShopInfo == null)
		{
			return false;
		}
		ConfigDataTearlessGateRandomStoreInitRuleInfo configDataTearlessGateRandomStoreInitRuleInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreInitRuleInfo(tearlessGateResidentShopInfo.RandomRuleId);
		if (configDataTearlessGateRandomStoreInitRuleInfo == null)
		{
			return false;
		}
		if (!configDataTearlessGateRandomStoreInitRuleInfo.CanRefreshShop)
		{
			return false;
		}
		if (configDataTearlessGateRandomStoreInitRuleInfo.RefreshPrices.Count > 0)
		{
			if (tearlessGateResidentShopInfo.RefreshNum < configDataTearlessGateRandomStoreInitRuleInfo.RefreshPrices.Count)
			{
				_1 = configDataTearlessGateRandomStoreInitRuleInfo.RefreshPrices.get_Item(tearlessGateResidentShopInfo.RefreshNum);
			}
			else
			{
				_1 = configDataTearlessGateRandomStoreInitRuleInfo.RefreshPrices.get_Item(configDataTearlessGateRandomStoreInitRuleInfo.RefreshPrices.Count - 1);
			}
		}
		return true;
	}

	public bool _0024Gce(out int _1)
	{
		_1 = 0;
		int _2 = 0;
		if (!_0024gce(out _2))
		{
			_1 = 12759;
			return false;
		}
		if (_2 > 0)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateFishCoin);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			if (configDataItemInfo == null)
			{
				_1 = 3003;
				return false;
			}
			if (!m_compBagBase._0024WhD(configDataItemInfo.ItemType, configDataConfigableConstInt, _2))
			{
				_1 = 12760;
				return false;
			}
		}
		return true;
	}

	public bool _0024hce(int _1, int _1, out TearlessGateStoreItem _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024aPb._0024ojE();
		if (tearlessGateResidentShopInfo == null)
		{
			_1 = 12756;
			return false;
		}
		_1 = tearlessGateResidentShopInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem) => tearlessGateStoreItem.Id == _1);
		if (_1 == null)
		{
			_1 = 5001;
			return false;
		}
		ConfigDataTearlessGateRandomStoreItemInfo configDataTearlessGateRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(_1.StoreId);
		if (configDataTearlessGateRandomStoreItemInfo == null)
		{
			_1 = 5001;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		if (_1 <= 0)
		{
			_1 = 5006;
			return false;
		}
		if (configDataTearlessGateRandomStoreItemInfo.SellNumMax != 0 && _1.SellNum >= configDataTearlessGateRandomStoreItemInfo.SellNumMax)
		{
			_1 = 5003;
			return false;
		}
		if (configDataTearlessGateRandomStoreItemInfo.SellNumMax != 0 && _1.SellNum + _1 > configDataTearlessGateRandomStoreItemInfo.SellNumMax)
		{
			_1 = 5007;
			return false;
		}
		int num = _0024fce();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			if (!m_compBagBase._0024WhD(needItem.ItemType, needItem.ItemId, count * _1))
			{
				_1 = 12757;
				return false;
			}
		}
		return true;
	}

	public int _0024fce()
	{
		return _0024BLc();
	}

	public void _0024qKc()
	{
		m_pbResultInfoList.Clear();
	}

	public void _0024XNe()
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024aPb._0024tIE();
		if (tearlessGateGameInfo == null)
		{
			return;
		}
		int num = _0024blc(tearlessGateGameInfo.GameConfId, 0);
		_0024aPb._0024djE(-num);
		int num2 = m_compBattleBase._0024IJd(1);
		int num3 = m_compBattleBase._0024IJd(2);
		int num4 = m_compBattleBase._0024IJd(3);
		int num5 = m_compBattleBase._0024IJd(4);
		TearlessGateGridInfo tearlessGateGridInfo = _0024aPb._0024jjE(new Grid2D(num2, num3));
		if (tearlessGateGridInfo != null)
		{
			ConfigDataTearlessGateBattleEventInfo configDataTearlessGateBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(num5);
			if (configDataTearlessGateBattleEventInfo != null)
			{
				int num6 = _0024aPb._0024YIE();
				bool flag = configDataTearlessGateBattleEventInfo.MonsterType == TearlessGateMonsterType.TearlessGateMonsterType_Elite || configDataTearlessGateBattleEventInfo.MonsterType == TearlessGateMonsterType.TearlessGateMonsterType_Boss;
				TearlessGateEventType tearlessGateEventType = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(tearlessGateGridInfo.EventId)?.EventType ?? TearlessGateEventType.TearlessGateEventType_Invalid;
				m_operateLog.OutputTearlessGateBattleOperateLog(tearlessGateGameInfo.GameConfId, num6, tearlessGateEventType, tearlessGateGridInfo.EventId, num4, flag, null, null, _1: false, 0, -num, null);
			}
		}
	}

	public Dictionary<int, int> _0024yNe(Grid2D _1, int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (!(_0024aPb._0024jjE(_1) is TearlessGateBattleGridInfo { MaxHp: not 0 } tearlessGateBattleGridInfo))
		{
			return dictionary;
		}
		TearlessGateGameInfo tearlessGateGameInfo = _0024aPb._0024tIE();
		if (tearlessGateGameInfo == null)
		{
			return dictionary;
		}
		int num = Math.Max(1, (int)(long)(new Fix64(tearlessGateBattleGridInfo.Hp) * Formula.Fix64_100 / new Fix64(tearlessGateBattleGridInfo.MaxHp)));
		ConfigDataTearlessGateBattleGridHpRuleInfo tearlessGateBattleGridHpRuleInfo = ConfigDataLoader.Instance.GetTearlessGateBattleGridHpRuleInfo(tearlessGateGameInfo.GameConfId, num);
		if (tearlessGateBattleGridHpRuleInfo == null)
		{
			return dictionary;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return dictionary;
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in configDataBattleSceneInfo.CharActorSetups)
		{
			if (BattleCampHelper._0024Aeb((BattleTeamType)charActorSetup.TeamType) == BattleCamp.Defend)
			{
				dictionary.set_Item(charActorSetup.ActorId, tearlessGateBattleGridHpRuleInfo.InternalHpPercent * 100);
			}
		}
		foreach (int battleEventTriggerInfo in configDataBattleSceneInfo.BattleEventTriggerInfos)
		{
			ConfigDataBattleEventTriggerInfo configDataBattleEventTriggerInfo = ConfigDataLoader.Instance.GetConfigDataBattleEventTriggerInfo(battleEventTriggerInfo);
			if (configDataBattleEventTriggerInfo == null)
			{
				continue;
			}
			foreach (int item in configDataBattleEventTriggerInfo.SceneActionGroupIdLst)
			{
				ConfigDataBattleSceneActionGroup configDataBattleSceneActionGroup = ConfigDataLoader.Instance.GetConfigDataBattleSceneActionGroup(item);
				if (configDataBattleSceneActionGroup == null)
				{
					continue;
				}
				foreach (int actionId in configDataBattleSceneActionGroup.ActionIdList)
				{
					ConfigDataBattleSceneActionInfo configDataBattleSceneActionInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneActionInfo(actionId);
					if (configDataBattleSceneActionInfo == null || configDataBattleSceneActionInfo.ActionType != BattleSceneActionType.BattleSceneActionType_SummonNear)
					{
						continue;
					}
					int count = configDataBattleSceneActionInfo.Param1.Count;
					for (int i = 0; i < count; i++)
					{
						if (BattleCampHelper._0024Aeb((BattleTeamType)configDataBattleSceneActionInfo.Param1.get_Item(i)) != BattleCamp.Defend || configDataBattleSceneActionInfo.Param10.Count <= i)
						{
							continue;
						}
						int num2 = configDataBattleSceneActionInfo.Param10.get_Item(i);
						if (num2 > 0)
						{
							int num3 = configDataBattleSceneActionInfo.Param9.get_Item(i);
							for (int j = 0; j < num3; j++)
							{
								int key = num2 + j;
								dictionary.set_Item(key, tearlessGateBattleGridHpRuleInfo.InternalHpPercent * 100);
							}
						}
					}
				}
			}
		}
		return dictionary;
	}

	public void _0024YNe(Grid2D _1, List<int> _1, List<int> _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024aPb._0024tIE();
		if (tearlessGateGameInfo != null)
		{
			ConfigDataTearlessGateFatigueRuleInfo tearlessGateFatigueRuleInfo = ConfigDataLoader.Instance.GetTearlessGateFatigueRuleInfo(tearlessGateGameInfo.GameConfId, _0024aPb._0024cjE());
			if (tearlessGateFatigueRuleInfo != null && tearlessGateFatigueRuleInfo.BattleAssistId > 0)
			{
				_1.Add(tearlessGateFatigueRuleInfo.BattleAssistId);
			}
			_0024LLc(_0024aPb._0024GjE(), TearlessGateItemType.TearlessGateItemType_BattleActive, ref _1, ref _1);
			IEnumerable<BagItem> enumerable = m_compBagBase._0024khD<BagItem>(ItemType.ItemType_TearlessGateSecret);
			_0024mLc(enumerable, TearlessGateItemType.TearlessGateItemType_BattlePassive, ref _1, ref _1);
			_0024QKc(_1, ref _1, ref _1);
			_0024Ylc(ref _1, ref _1);
		}
	}

	public int _0024zNe()
	{
		int num = 0;
		TearlessGateGridInfo[,] array = _0024aPb._0024IjE();
		int upperBound = array.GetUpperBound(0);
		int upperBound2 = array.GetUpperBound(1);
		for (int i = array.GetLowerBound(0); i <= upperBound; i++)
		{
			for (int j = array.GetLowerBound(1); j <= upperBound2; j++)
			{
				if (array[i, j].GridState >= TearlessGateGridState.Reveal)
				{
					num++;
				}
			}
		}
		return num;
	}

	private void _0024QKc(Grid2D _1, ref List<int> _1, ref List<int> _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024dOe(_1);
		if (tearlessGateMonster == null)
		{
			return;
		}
		foreach (TearlessGateMonster value in _0024sLc().Values)
		{
			if (value._0024Bnc().GridState != TearlessGateGridState.Reveal || value._0024Cnc())
			{
				continue;
			}
			List<TearlessGateBufMonsterBattleAssist> list = value._0024Dnc<TearlessGateBufMonsterBattleAssist>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_BattleAssist);
			if (list == null)
			{
				continue;
			}
			foreach (TearlessGateBufMonsterBattleAssist item in list)
			{
				if (item._0024GMc(tearlessGateMonster))
				{
					_1.Add(item._0024hMc());
				}
			}
		}
	}

	protected bool _0024rKc(TearlessGateGridType _1, Grid2D? _1 = null)
	{
		return _0024RKc((TearlessGateGridInfo tearlessGateGridInfo) =>
		{
			if (tearlessGateGridInfo != null && tearlessGateGridInfo.GridType == _1)
			{
				if (_1.HasValue)
				{
					Grid2D? grid2D = _1;
					Grid2D pos = tearlessGateGridInfo.Pos;
					if (grid2D.HasValue && (!grid2D.HasValue || Grid2D._0024bfb(grid2D.GetValueOrDefault(), pos)))
					{
						goto IL_0053;
					}
				}
				return tearlessGateGridInfo.GridState == TearlessGateGridState.Complete;
			}
			goto IL_0053;
			IL_0053:
			return true;
		});
	}

	protected bool _0024RKc(Func<TearlessGateGridInfo, bool> _1)
	{
		TearlessGateGridInfo[,] array = _0024aOe();
		foreach (TearlessGateGridInfo arg in array)
		{
			if (!_1(arg))
			{
				return false;
			}
		}
		return true;
	}

	protected int _0024sKc(Func<TearlessGateGridInfo, bool> _1)
	{
		int num = 0;
		TearlessGateGridInfo[,] array = _0024aOe();
		foreach (TearlessGateGridInfo arg in array)
		{
			if (_1(arg))
			{
				num++;
			}
		}
		return num;
	}

	protected bool _0024SKc(Func<TearlessGateGridInfo, bool> _1)
	{
		TearlessGateGridInfo[,] array = _0024aOe();
		foreach (TearlessGateGridInfo arg in array)
		{
			if (_1(arg))
			{
				return true;
			}
		}
		return false;
	}

	protected IEnumerable<TearlessGateGridInfo> _0024tKc(Grid2D _1, int _1)
	{
		ConfigDataTearlessGateGridFilterInfo configDataTearlessGateGridFilterInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGridFilterInfo(_1);
		if (configDataTearlessGateGridFilterInfo == null)
		{
			yield break;
		}
		TearlessGateGridInfo[,] array = _0024aOe();
		if (array.Length == 0)
		{
			yield break;
		}
		TearlessGateGridInfo tearlessGateGridInfo = _0024aPb._0024jjE(_1);
		if (tearlessGateGridInfo == null && (configDataTearlessGateGridFilterInfo.FilterType == TearlessGateGridFilterType.TearlessGateGridFilterType_Target || configDataTearlessGateGridFilterInfo.FilterType == TearlessGateGridFilterType.TearlessGateGridFilterType_TargetAdjacent || configDataTearlessGateGridFilterInfo.FilterType == TearlessGateGridFilterType.TearlessGateGridFilterType_TargetSurround))
		{
			_0024HQB("GetGridInfos pos=null filterId=" + _1);
			yield break;
		}
		switch (configDataTearlessGateGridFilterInfo.FilterType)
		{
		case TearlessGateGridFilterType.TearlessGateGridFilterType_None:
		case TearlessGateGridFilterType.TearlessGateGridFilterType_All:
		{
			TearlessGateGridInfo[,] array2 = array;
			int upperBound = array2.GetUpperBound(0);
			int i = array2.GetUpperBound(1);
			for (int j = array2.GetLowerBound(0); j <= upperBound; j++)
			{
				for (int k = array2.GetLowerBound(1); k <= i; k++)
				{
					yield return array2[j, k];
				}
			}
			break;
		}
		case TearlessGateGridFilterType.TearlessGateGridFilterType_Target:
			yield return tearlessGateGridInfo;
			break;
		case TearlessGateGridFilterType.TearlessGateGridFilterType_TargetAdjacent:
			foreach (TearlessGateGridInfo item in _0024TKc(_1))
			{
				yield return item;
			}
			break;
		case TearlessGateGridFilterType.TearlessGateGridFilterType_TargetSurround:
		{
			for (int i = 0; i < SurroundDirsX.Length; i++)
			{
				TearlessGateGridInfo tearlessGateGridInfo2 = _0024aPb._0024jjE(new Grid2D(_1.X + SurroundDirsX[i], _1.Y + SurroundDirsY[i]));
				if (tearlessGateGridInfo2 != null)
				{
					yield return tearlessGateGridInfo2;
				}
			}
			break;
		}
		case TearlessGateGridFilterType.TearlessGateGridFilterType_SpecificEventType:
		{
			TearlessGateGridInfo[,] array2 = array;
			foreach (TearlessGateGridInfo tearlessGateGridInfo3 in array2)
			{
				ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(tearlessGateGridInfo3.EventId);
				if (configDataTearlessGateEventInfo != null && configDataTearlessGateEventInfo.EventType == (TearlessGateEventType)configDataTearlessGateGridFilterInfo.P1 && (configDataTearlessGateEventInfo.EventType != TearlessGateEventType.TearlessGateEventType_Battle || configDataTearlessGateGridFilterInfo.P2 == 0 || (configDataTearlessGateEventInfo.BattleEventInfo != null && configDataTearlessGateEventInfo.BattleEventInfo.MonsterType == (TearlessGateMonsterType)configDataTearlessGateGridFilterInfo.P2)))
				{
					yield return tearlessGateGridInfo3;
				}
			}
			break;
		}
		case TearlessGateGridFilterType.TearlessGateGridFilterType_SkillFormType:
		{
			SkillFormType p = (SkillFormType)configDataTearlessGateGridFilterInfo.P1;
			if (p != SkillFormType.SkillFormType_All && tearlessGateGridInfo == null)
			{
				_0024HQB("GetGridInfos pos=null filterId=" + _1);
				break;
			}
			ListUsePool<TearlessGateGridInfo> listUsePool = SkillFormHelper._0024by(this, tearlessGateGridInfo, p);
			foreach (TearlessGateGridInfo item2 in listUsePool)
			{
				yield return item2;
			}
			listUsePool._0024if();
			break;
		}
		}
	}

	protected IEnumerable<TearlessGateGridInfo> _0024TKc(Grid2D _1)
	{
		if (_0024aOe().Length == 0)
		{
			yield break;
		}
		for (int i = 0; i < AdjacentDirsX.Length; i++)
		{
			TearlessGateGridInfo tearlessGateGridInfo = _0024aPb._0024jjE(new Grid2D(_1.X + AdjacentDirsX[i], _1.Y + AdjacentDirsY[i]));
			if (tearlessGateGridInfo != null)
			{
				yield return tearlessGateGridInfo;
			}
		}
	}

	protected void _0024uKc(Action<TearlessGateGridInfo> _1)
	{
		TearlessGateGridInfo[,] array = _0024aOe();
		foreach (TearlessGateGridInfo obj in array)
		{
			_1(obj);
		}
	}

	protected void _0024UKc(Grid2D _1, Action<TearlessGateGridInfo> _1)
	{
		foreach (TearlessGateGridInfo item in _0024TKc(_1))
		{
			_1(item);
		}
	}

	protected bool _0024vKc(List<TearlessGateCondInfo> _1, out int _1)
	{
		foreach (TearlessGateCondInfo item in _1)
		{
			if (item == null || item.Type == TearlessGateConditionType.TearlessGateConditionType_None)
			{
				continue;
			}
			switch (item.Type)
			{
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEvent:
				if (_0024aPb._0024ujE(TearlessGateStatType.CompleteEvent, item.P1) < item.P2)
				{
					_1 = 12720;
					return false;
				}
				break;
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEventWithType:
			{
				TearlessGateGameInfo tearlessGateGameInfo = _0024aPb._0024tIE();
				if (tearlessGateGameInfo == null || tearlessGateGameInfo.StatInfo == null)
				{
					_1 = 12720;
					return false;
				}
				int num = 0;
				foreach (KeyValuePair<int, int> item2 in _0024aPb._0024UjE(TearlessGateStatType.CompleteEvent))
				{
					ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(item2.Key);
					if (configDataTearlessGateEventInfo != null && configDataTearlessGateEventInfo.EventType == (TearlessGateEventType)item.P1 && (item.P1 != 7 || item.P2 == 0 || (configDataTearlessGateEventInfo.BattleEventInfo != null && configDataTearlessGateEventInfo.BattleEventInfo.MonsterType == (TearlessGateMonsterType)item.P2)))
					{
						num += item2.Value;
					}
				}
				if (num < item.P3)
				{
					_1 = 12720;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEventLessThan:
				if (_0024aPb._0024ujE(TearlessGateStatType.CompleteEvent, item.P1) > item.P2)
				{
					_1 = 12720;
					return false;
				}
				break;
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEventCurLevel:
				if (_0024aPb._0024XjE(TearlessGateStatType.CompleteEventCurLevel, item.P1) < item.P2)
				{
					_1 = 12720;
					return false;
				}
				break;
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEventWithTypeCurLevel:
			{
				TearlessGateGameInfo tearlessGateGameInfo3 = _0024aPb._0024tIE();
				if (tearlessGateGameInfo3 == null || tearlessGateGameInfo3.StatInfo == null)
				{
					_1 = 12709;
					return false;
				}
				int num4 = 0;
				foreach (KeyValuePair<int, int> item3 in _0024aPb._0024yjE(TearlessGateStatType.CompleteEventCurLevel))
				{
					ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(item3.Key);
					if (configDataTearlessGateEventInfo2 != null && configDataTearlessGateEventInfo2.EventType == (TearlessGateEventType)item.P1 && (item.P1 != 7 || item.P2 == 0 || (configDataTearlessGateEventInfo2.BattleEventInfo != null && configDataTearlessGateEventInfo2.BattleEventInfo.MonsterType == (TearlessGateMonsterType)item.P2)))
					{
						num4 += item3.Value;
					}
				}
				if (num4 < item.P3)
				{
					_1 = 12720;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_PlaceEvent:
			{
				TearlessGateGameInfo tearlessGateGameInfo2 = _0024aPb._0024tIE();
				if (tearlessGateGameInfo2 == null || tearlessGateGameInfo2.StatInfo == null)
				{
					_1 = 12709;
					return false;
				}
				int num3 = _0024aPb._0024ujE(TearlessGateStatType.ServerOnlyPlaceEvent, item.P1);
				if ((item.P2 == 1 && num3 <= item.P3) || (item.P2 == 2 && num3 >= item.P3) || item.P2 == 3)
				{
					_1 = 12755;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_CompleteAllEventWithTypeCurGrids:
			{
				TearlessGateGridType tearlessGateGridType = TearlessGateHelper._0024KMb((TearlessGateEventType)item.P1);
				TearlessGateGridInfo[,] array = _0024aPb._0024IjE();
				foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
				{
					if (tearlessGateGridInfo != null && tearlessGateGridInfo.GridType == tearlessGateGridType && tearlessGateGridInfo.GridState < TearlessGateGridState.Complete)
					{
						_1 = 12720;
						return false;
					}
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_ItemCount:
			{
				int num2 = 0;
				BagItem bagItem = m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_TearlessGateSecret, item.P1);
				if (bagItem != null)
				{
					num2 = bagItem.m_count;
				}
				if (!_0024VKc(item.P2, num2, item.P3))
				{
					_1 = 3002;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_FabaoLevel:
			{
				int _2 = 0;
				_0024Ypb._0024nSD(item.P1, out _2);
				if (!_0024VKc(item.P2, _2, item.P3))
				{
					_1 = 12723;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_CarryFabao:
			{
				List<int> list = _0024aPb._0024eJE();
				if (list.Count == 0 || (item.P1 != 0 && !list.Contains(item.P1)))
				{
					_1 = 12764;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_Mission:
			{
				bool flag = item.P2 == 1;
				if (m_compMissionBase._0024rxD(item.P1) != flag)
				{
					_1 = 4605;
					return false;
				}
				break;
			}
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024VKc(int _1, int _1, int _1)
	{
		return _1 switch
		{
			0 => true, 
			1 => _1 >= _1, 
			2 => _1 > _1, 
			3 => _1 <= _1, 
			4 => _1 < _1, 
			5 => _1 == _1, 
			6 => _1 != _1, 
			_ => false, 
		};
	}

	protected bool _0024wKc(int _1, int _1, out int _1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1);
		if (configDataTearlessGateEventInfo == null)
		{
			_1 = 12707;
			return false;
		}
		if (!_0024vKc(configDataTearlessGateEventInfo.CompleteCondInfoList, out _1))
		{
			return false;
		}
		switch (configDataTearlessGateEventInfo.EventType)
		{
		case TearlessGateEventType.TearlessGateEventType_Drop:
			if (m_compBagBase._0024RhD())
			{
				_1 = 3001;
				return false;
			}
			break;
		case TearlessGateEventType.TearlessGateEventType_Cost:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTearlessGateEventInfo.Param1);
			if (!m_compBagBase._0024WhD(configDataItemInfo.ItemType, configDataTearlessGateEventInfo.Param1, configDataTearlessGateEventInfo.Param2))
			{
				_1 = 12711;
				return false;
			}
			break;
		}
		case TearlessGateEventType.TearlessGateEventType_ChangeFatigue:
			if (configDataTearlessGateEventInfo.Param1 < 0 && _0024aPb._0024cjE() + configDataTearlessGateEventInfo.Param1 < 0)
			{
				_1 = 12762;
				return false;
			}
			break;
		case TearlessGateEventType.TearlessGateEventType_ChangeFabaoEnergy:
			if (configDataTearlessGateEventInfo.Param1 < 0 && _0024aPb._0024EJE() + configDataTearlessGateEventInfo.Param1 < 0)
			{
				_1 = 12763;
				return false;
			}
			break;
		case TearlessGateEventType.TearlessGateEventType_ChangeItemRarity:
		{
			ConfigDataTearlessGateChangeItemRarityPoolInfo changeItemRarityPoolInfo = configDataTearlessGateEventInfo.ChangeItemRarityPoolInfo;
			HashSet<int> hashSet = new HashSet<int>(from bagItem in m_compBagBase._0024khD<BagItem>(ItemType.ItemType_TearlessGateSecret)
				select bagItem.m_itemId);
			HashSet<int> hashSet2 = new HashSet<int>(changeItemRarityPoolInfo.ToItemIdSet);
			hashSet2.ExceptWith(hashSet);
			hashSet.IntersectWith(changeItemRarityPoolInfo.FromItemIdSet);
			if (hashSet.Count < configDataTearlessGateEventInfo.Param1 || hashSet2.Count < configDataTearlessGateEventInfo.Param1)
			{
				_1 = 12711;
				return false;
			}
			break;
		}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024WKc(TearlessGateGridInfo _1, int _1, int _1, out int _1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1);
		if (configDataTearlessGateEventInfo == null)
		{
			_1 = 12707;
			return false;
		}
		ConfigDataTearlessGateChooseEventInfo chooseEventInfo = configDataTearlessGateEventInfo.ChooseEventInfo;
		if (chooseEventInfo == null)
		{
			_1 = 12707;
			return false;
		}
		if (!(_1 is TearlessGateChooseGridInfo tearlessGateChooseGridInfo))
		{
			_1 = 12708;
			return false;
		}
		if (_1.GridState == TearlessGateGridState.WaitForComplete && _1 != tearlessGateChooseGridInfo.ChosenIdx)
		{
			_1 = 12708;
			return false;
		}
		if (_1 < 0 || _1 >= chooseEventInfo.ChooseEffectList.Count)
		{
			_1 = 12708;
			return false;
		}
		ConfigDataTearlessGateChooseEventEffectInfo configDataTearlessGateChooseEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventEffectInfo(chooseEventInfo.ChooseEffectList.get_Item(_1));
		if (configDataTearlessGateChooseEventEffectInfo == null)
		{
			_1 = 12707;
			return false;
		}
		if (_1.GridState == TearlessGateGridState.Reveal)
		{
			if (configDataTearlessGateChooseEventEffectInfo.EffectType == TearlessGateChooseEventEffectType.TearlessGateChooseEventEffectType_EnterBattle)
			{
				_1 = 12753;
				return false;
			}
		}
		else
		{
			if (_1.GridState != TearlessGateGridState.WaitForComplete)
			{
				_1 = 12722;
				return false;
			}
			if (configDataTearlessGateChooseEventEffectInfo.EffectType != TearlessGateChooseEventEffectType.TearlessGateChooseEventEffectType_EnterBattle)
			{
				_1 = 12708;
				return false;
			}
		}
		switch (configDataTearlessGateChooseEventEffectInfo.EffectType)
		{
		case TearlessGateChooseEventEffectType.TearlessGateChooseEventEffectType_TriggerEvent:
			if (!_0024wKc(configDataTearlessGateChooseEventEffectInfo.P1, int.MinValue, out _1))
			{
				return false;
			}
			break;
		case TearlessGateChooseEventEffectType.TearlessGateChooseEventEffectType_EnterBattle:
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(configDataTearlessGateChooseEventEffectInfo.P1);
			if (configDataTearlessGateEventInfo2 == null)
			{
				_1 = 12707;
				return false;
			}
			if (configDataTearlessGateEventInfo2.BattleEventInfo == null)
			{
				_1 = 12707;
				return false;
			}
			if (!_0024wKc(configDataTearlessGateChooseEventEffectInfo.P1, int.MinValue, out _1))
			{
				return false;
			}
			break;
		}
		}
		_1 = 0;
		return true;
	}

	protected void _0024xKc(TearlessGateGameInfo _1)
	{
		_0024aPb._0024uIE(_1);
		_0024pKc(_1: false);
		int num = TearlessGateHelper._0024eMb(_1.GameConfId, _0024aPb._0024DjE());
		if (num > 0)
		{
			m_compBasicCtxBase._0024BjD(-num, GameFunctionType.GameFunctionType_JiuruTower, _1: false, _1.GameConfId.ToString());
		}
		_0024aPb._0024ejE(_0024aPb._0024DjE() + 1);
	}

	protected void _0024XKc()
	{
		int num = ((_0024aPb._0024vIE() == null) ? _0024aPb._0024YIE() : (_0024aPb._0024YIE() - 1));
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.TearlessGateCompleteGame, _0024aPb._0024TIE(), num));
		_0024aPb._0024uIE(null);
		_0024PKc();
	}

	protected void _0024yKc(Grid2D _1, List<int> _1, int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024aPb._0024jjE(_1);
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(tearlessGateGridInfo.EventId);
		int battleSceneId;
		int iD;
		if (tearlessGateGridInfo.GridType == TearlessGateGridType.Battle)
		{
			battleSceneId = configDataTearlessGateEventInfo.BattleEventInfo.BattleSceneId;
			iD = configDataTearlessGateEventInfo.BattleEventInfo.ID;
		}
		else
		{
			ConfigDataTearlessGateChooseEventEffectInfo configDataTearlessGateChooseEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventEffectInfo(configDataTearlessGateEventInfo.ChooseEventInfo.ChooseEffectList.get_Item(_1));
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(configDataTearlessGateChooseEventEffectInfo.P1);
			battleSceneId = configDataTearlessGateEventInfo2.BattleEventInfo.BattleSceneId;
			iD = configDataTearlessGateEventInfo2.BattleEventInfo.ID;
			_0024aPb._0024ljE(_1, _1);
		}
		m_compBattleBase._0024JJd(BattleType.BattleType_TearlessGate, tearlessGateGridInfo.EventId, _1.X, _1.Y, _1, iD, battleSceneId);
		_0024aPb._0024gjE(_1);
		m_operateLog.OutputFightOperateLog(tearlessGateGridInfo.EventId, BattleType.BattleType_TearlessGate, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024YKc(Grid2D _1, bool _1, int _1, List<int> _1, List<int> _1, List<int> _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024aPb._0024jjE(_1);
		_0024aPb._0024djE(-_1);
		if (_1)
		{
			if (_1 != null)
			{
				foreach (int item in _1)
				{
					m_compBattleBase._0024WJd(item);
				}
			}
			_0024aPb._0024BjE(_1);
			if (_0024aPb._0024GjE().Any())
			{
				foreach (int item2 in _0024aPb._0024GjE())
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2);
					m_compBagBase._0024MhD(configDataItemInfo.ItemType, item2, 1, GameFunctionType.GameFunctionType_TearlessGate);
				}
				_0024aPb._0024hjE();
			}
			_0024aPb._0024KjE(_1, TearlessGateGridState.WaitForComplete);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.TearlessGateVictory, _0024aPb._0024TIE(), tearlessGateGridInfo.EventId));
		}
		m_compBattleBase._0024pJd();
	}

	protected void _0024zKc(List<int> _1)
	{
		foreach (int item in _1)
		{
			ConfigDataTearlessGateWeeklyRewardRuleInfo configDataTearlessGateWeeklyRewardRuleInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateWeeklyRewardRuleInfo(item);
			_0024aPb._0024fjE(configDataTearlessGateWeeklyRewardRuleInfo.Index);
		}
	}

	protected void _0024ZKc()
	{
		int num = _0024aPb._0024xIE();
		int num2 = num - 1;
		_0024TLc(num, num2);
		_0024aPb._0024XIE(num2);
	}

	protected void _0024alc(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1) != null)
		{
			_0024aPb._0024sjE(TearlessGateStatType.CompleteEvent, _1);
			_0024aPb._0024VjE(TearlessGateStatType.CompleteEventCurLevel, _1);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.TearlessGateCompleteEvent, _0024aPb._0024TIE(), _1));
		}
	}

	public void _0024ZNe(TearlessGateResultInfo _1)
	{
		if (_1 != null)
		{
			m_pbResultInfoList.Add(PBTransformer._0024uFB(_1));
		}
	}

	protected bool _0024Alc()
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024aPb._0024tIE();
		if (tearlessGateGameInfo != null)
		{
			return tearlessGateGameInfo.LevelInfos.Count > tearlessGateGameInfo.CurLevelIndex + 1;
		}
		return false;
	}

	protected int _0024blc(int _1, int _1)
	{
		int _2 = ConfigDataLoader.Instance.GetTearlessGateFatigueCost(_1, _1);
		List<TearlessGateBufBattleCostFatigueFix> list = _0024klc<TearlessGateBufBattleCostFatigueFix>(TearlessGateBufFuncType.TearlessGateBufFuncType_BattleCostFatigueFix);
		if (list != null)
		{
			foreach (TearlessGateBufBattleCostFatigueFix item in list)
			{
				item._0024FMc(ref _2);
			}
		}
		return _2;
	}

	protected virtual void _0024aoe()
	{
	}

	protected virtual void _0024Aoe()
	{
		_0024QLc();
		_0024bOe();
		_0024Klc();
		_0024aPb._0024YjE();
		m_compEventPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.TearlessGateCompleteLevel, _0024aPb._0024TIE(), _0024aPb._0024YIE(), 0, 0, 0, 0, _0024aPb._0024eJE()));
	}

	protected void _0024Blc(Grid2D _1, int _1)
	{
		_0024dlc();
		m_context.SelectGrid = _1;
		m_context.UseItemId = _1;
	}

	protected void _0024clc(Grid2D _1, int _1, int _1)
	{
		_0024dlc();
		m_context.UseFaBaoId = _1;
		m_context.SelectGrid = _1;
		m_context.UseItemId = _1;
	}

	protected void _0024Clc(Grid2D _1)
	{
		_0024dlc();
		m_context.SelectGrid = _1;
	}

	protected void _0024dlc()
	{
		m_context.SelectGrid = Grid2D.Null;
		m_context.UseItemId = 0;
		m_context.UseFaBaoId = 0;
		m_context.CurrDamageTarget = Grid2D.Null;
		m_context.CurrDamageId = 0;
		m_context.MonsterDeadCount = 0;
		m_context.Targets.Clear();
	}

	public void _0024boe(int _1, List<TearlessGateBattleGridInfo> _1)
	{
		m_context.CurrDamageId = _1;
		m_context.Targets.Clear();
		m_context.Targets.AddRange(_1);
	}

	public void _0024Boe(int _1, Grid2D _1)
	{
		m_context.CurrDamageId = _1;
		m_context.CurrDamageTarget = _1;
	}

	public Grid2D _0024coe()
	{
		if (Grid2D._0024Bfb(m_context.CurrDamageTarget, Grid2D.Null))
		{
			return m_context.CurrDamageTarget;
		}
		return m_context.SelectGrid;
	}

	public int _0024Coe()
	{
		return m_context.UseItemId;
	}

	protected void _0024Dlc(int _1 = 1)
	{
		m_context.MonsterDeadCount += _1;
	}

	public TearlessGateOptContext _0024doe()
	{
		return m_context;
	}

	public virtual void _0024Doe(int _1, int _1, int _1 = 1)
	{
	}

	public virtual bool _0024eoe()
	{
		return false;
	}

	public Random _0024Eoe()
	{
		return m_compBasicCtxBase._0024WID();
	}

	public int _0024foe()
	{
		return _0024aPb._0024YIE();
	}

	public virtual void _0024Foe(Grid2D _1, int _1)
	{
	}

	public virtual TearlessGateGridInfo _0024goe(int _1, List<Grid2D> _1)
	{
		return null;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CompleteMission:
			_0024zlc(((GameEventDefault)_1).m_p1);
			break;
		case GameEventIdDefine.FaBaoLevelUp:
		{
			GameEventDefault gameEventDefault = _1 as GameEventDefault;
			_0024Zlc(gameEventDefault.m_p1, gameEventDefault.m_p2);
			break;
		}
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024bPb;
	}

	public int _0024Goe(TearlessGateStatType _1)
	{
		return _0024aPb._0024TjE(_1);
	}

	public int _0024hoe(TearlessGateStatType _1, int _1)
	{
		return _0024aPb._0024ujE(_1, _1);
	}

	public int _0024Hoe(TearlessGateStatType _1, int _1)
	{
		return _0024aPb._0024XjE(_1, _1);
	}

	private void _0024ioe(string _1, params object[] _1)
	{
		_0024gQB(_1, _1);
	}

	void IGamePlayerTearlessGateEnv._0024bpe(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ioe
		this._0024ioe(_1, _1);
	}

	private void _0024Ioe(string _1, params object[] _1)
	{
		_0024HQB(_1, _1);
	}

	void IGamePlayerTearlessGateEnv._0024Bpe(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ioe
		this._0024Ioe(_1, _1);
	}

	public void _0024joe()
	{
		_0024aPb._0024uIE(null);
		_0024aPb._0024FjE();
		_0024aPb._0024ejE(0);
		int num = _0024Ece();
		if (num > 0)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint);
			m_compBagBase._0024MhD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_TearlessGate);
		}
		_0024PKc();
	}

	public void _0024Joe(int _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024aPb._0024tIE();
		if (tearlessGateGameInfo != null)
		{
			_0024aPb._0024CjE(Math.Min(tearlessGateGameInfo.MaxFatigueValue, Math.Max(0, _1)));
		}
	}

	public void _0024koe(int _1)
	{
		if (_1 >= 0)
		{
			_0024aPb._0024fJE(_1);
		}
	}

	public void _0024Koe(Grid2D _1, int _1)
	{
		_0024dOe(_1)?._0024Enc(_1);
	}

	public void _0024loe(Grid2D _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024dOe(_1);
		if (tearlessGateMonster == null)
		{
			return;
		}
		_0024gQB("[TearlessGate][GM] Monster:{0} ------bufList------", _1.ToString());
		foreach (ITearlessGateBuf item in tearlessGateMonster._0024woe())
		{
			_0024gQB("[TearlessGate][GM] bufId:{0} FuncType:{1}", item._0024Cpe(), item._0024dpe());
		}
	}

	public void _0024Loe(int _1)
	{
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024fMc(_1, this, this);
		if (tearlessGateBuf != null)
		{
			_0024Hlc(tearlessGateBuf);
		}
	}

	public void _0024moe()
	{
		_0024gQB("[TearlessGate][GM] Player -----bufList------");
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			_0024gQB("[TearlessGate][GM] bufId:{0} FuncType:{1}", buf._0024Cpe(), buf._0024dpe());
		}
	}

	public void _0024Moe()
	{
		_0024aPb._0024rjE();
	}

	public void _0024noe(int _1, int _1)
	{
		ConfigDataTearlessGateFacultyInfo configDataTearlessGateFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(_1);
		if (configDataTearlessGateFacultyInfo == null)
		{
			return;
		}
		bool flag = false;
		foreach (ConfigDataTearlessGateFacultyLevelInfo levelConf in configDataTearlessGateFacultyInfo.LevelConfs)
		{
			if (levelConf.Level == _1)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_0024aPb._0024qjE(_1, _1);
		}
	}

	private IEnumerable<BattleType> _0024Noe()
	{
		return new List<BattleType> { BattleType.BattleType_TearlessGate };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Pkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Noe
		return this._0024Noe();
	}

	private bool _0024ooe(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_TearlessGate)
		{
			_1 = 0;
			return true;
		}
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ooe
		return this._0024ooe(_1, out _1);
	}

	private IEnumerable<int> _0024Ooe(BattleType _1)
	{
		return _0024ece();
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ooe
		return this._0024Ooe(_1);
	}

	private BattleBase _0024poe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $poe
		return this._0024poe(_1, _1);
	}

	private void _0024Poe(BattleType _1)
	{
		_0024XNe();
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Poe
		this._0024Poe(_1);
	}

	private void _0024qoe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qoe
		this._0024qoe(_1, out _1);
	}

	private BattleCamp _0024Qoe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qoe
		return this._0024Qoe(_1);
	}

	private bool _0024roe(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $roe
		return this._0024roe(_1);
	}

	private bool _0024Roe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Roe
		return this._0024Roe(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024soe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		int num = m_compBattleBase._0024IJd(1);
		int num2 = m_compBattleBase._0024IJd(2);
		int num3 = m_compBattleBase._0024IJd(5);
		_1 = _0024yNe(new Grid2D(num, num2), num3);
		_0024gQB("GetHpInheritInfoActorIdDic ActorId2HpRemainPercent:{0}", _1.ToString('|'));
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $soe
		this._0024soe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Soe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Soe
		this._0024Soe(_1, ref _1, ref _1, _1);
	}

	private void _0024toe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $toe
		this._0024toe(_1, _1, ref _1, ref _1);
	}

	private void _0024Toe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024IJd(1);
		int num2 = m_compBattleBase._0024IJd(2);
		_0024YNe(new Grid2D(num, num2), _1, _1);
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Toe
		this._0024Toe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024uoe(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uoe
		return this._0024uoe(_1);
	}

	protected void _0024elc()
	{
		_0024BPb = new TearlessGatePropertiesProviderBufs();
		_0024BPb._0024Jnc(m_bufs);
		_0024Amc(_0024BPb);
	}

	protected void _0024Elc()
	{
		m_bufs.Clear();
	}

	protected void _0024flc()
	{
		m_bufs.Clear();
	}

	public List<ITearlessGateBuf> _0024Flc(TearlessGateStageType _1)
	{
		List<ITearlessGateBuf> list = null;
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024Dpe() == _1)
			{
				if (list == null)
				{
					list = new List<ITearlessGateBuf>();
				}
				list.Add(buf);
			}
		}
		if (list == null)
		{
			return _0024cPb;
		}
		return list;
	}

	public void _0024Uoe(TearlessGateStageType _1)
	{
		_0024glc(_1);
		_0024uLc(_1);
	}

	public void _0024glc(TearlessGateStageType _1)
	{
		List<ITearlessGateBuf> list = _0024Flc(_1);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_SilenceTargetOnStage);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerDamate);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnEnterLayer);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnStage);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnKillAllMonster);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnUsedActiveItem);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropByBuyItemCountOnStage);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropByBuyOpenGridCountOnStage);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropByItemGroupItemCount);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOrTriggerEventByFishCoinCountOnStage);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventOnStage);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByUseFaBaoCountOnStage);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByUseItemCountOnStage);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByBuyOpenGridCountOnStage);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_AttachLayerBufOnStage);
		_0024Glc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_AttachBufToMonsterOnStage);
	}

	private bool _0024Glc(List<ITearlessGateBuf> _1, TearlessGateBufFuncType _1)
	{
		bool flag = false;
		List<ITearlessGateBufTriggerAble> list = new List<ITearlessGateBufTriggerAble>();
		foreach (ITearlessGateBuf item2 in _1)
		{
			if (item2._0024dpe() == _1 && item2 is ITearlessGateBufTriggerAble item)
			{
				list.Add(item);
			}
		}
		foreach (ITearlessGateBufTriggerAble item3 in list)
		{
			flag |= item3._0024Ppe();
		}
		return flag;
	}

	public ITearlessGateBuf _0024hlc(int _1)
	{
		return m_bufs.Find((ITearlessGateBuf tearlessGateBuf) => tearlessGateBuf._0024Cpe() == _1);
	}

	protected void _0024Hlc(ITearlessGateBuf _1)
	{
		if (_1 != null && _0024hlc(_1._0024Cpe()) == null)
		{
			m_bufs.Add(_1);
		}
	}

	protected void _0024ilc(IEnumerable<ITearlessGateBuf> _1)
	{
		foreach (ITearlessGateBuf item in _1)
		{
			_0024Hlc(item);
		}
	}

	protected void _0024Ilc(ITearlessGateBuf _1)
	{
		m_bufs.Remove(_1);
	}

	protected bool _0024jlc(TearlessGateBufFuncType _1)
	{
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024dpe() == _1 && buf._0024epe())
			{
				return true;
			}
		}
		return false;
	}

	protected List<T> _0024Jlc<T>(TearlessGateBufFuncType _1) where T : TearlessGateBufBase
	{
		List<T> list = null;
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024dpe() == _1 && buf._0024epe())
			{
				if (list == null)
				{
					list = new List<T>();
				}
				list.Add(buf as T);
			}
		}
		return list;
	}

	protected List<T> _0024klc<T>(TearlessGateBufFuncType _1) where T : TearlessGateBufBase
	{
		List<T> list = null;
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024dpe() == _1 && buf._0024epe())
			{
				if (list == null)
				{
					list = new List<T>();
				}
				list.Add(buf as T);
			}
		}
		foreach (TearlessGateMonster item in _0024tLc())
		{
			List<T> list2 = item._0024Dnc<T>(_1);
			if (list2 != null)
			{
				if (list == null)
				{
					list = new List<T>();
				}
				list.AddRange(list2);
			}
		}
		return list;
	}

	public void _0024voe(int _1)
	{
		if (_0024hlc(_1) == null)
		{
			ITearlessGateBuf item = TearlessGateBufFactory._0024fMc(_1, this, this);
			m_curLevelBufs.Add(item);
			m_bufs.Add(item);
			_0024aPb._0024FJE(_1);
		}
	}

	protected void _0024Klc()
	{
		m_bufs.RemoveAll((ITearlessGateBuf item) => m_curLevelBufs.Contains(item));
		m_curLevelBufs.Clear();
	}

	public void _0024Voe(ITearlessGateBuf _1)
	{
	}

	public List<ITearlessGateBuf> _0024woe()
	{
		return m_bufs;
	}

	public Grid2D _0024Woe()
	{
		return _0024doe().SelectGrid;
	}

	public bool _0024xoe(List<int> _1, Grid2D _1)
	{
		if (_1.Count == 0)
		{
			return true;
		}
		bool flag = true;
		foreach (int item in _1)
		{
			flag &= _0024llc(item, _1);
		}
		return flag;
	}

	public bool _0024llc(int _1, Grid2D _1)
	{
		if (_1 == 0)
		{
			return true;
		}
		ConfigDataTearlessGateCondInfo configDataTearlessGateCondInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateCondInfo(_1);
		if (configDataTearlessGateCondInfo == null)
		{
			return false;
		}
		Grid2D grid2D = _0024Llc(configDataTearlessGateCondInfo, _1);
		TearlessGateBattleGridInfo tearlessGateBattleGridInfo = _0024ZBe(grid2D) as TearlessGateBattleGridInfo;
		switch (configDataTearlessGateCondInfo.CondType)
		{
		case TearlessGateCondType.TearlessGateCondType_MonsterDead:
			if (tearlessGateBattleGridInfo != null && tearlessGateBattleGridInfo._0024BMb())
			{
				return true;
			}
			return false;
		case TearlessGateCondType.TearlessGateCondType_MonsterHpPercentCompare:
		{
			if (tearlessGateBattleGridInfo == null)
			{
				return false;
			}
			int num2 = tearlessGateBattleGridInfo._0024cMb();
			return _0024mlc(configDataTearlessGateCondInfo, num2);
		}
		case TearlessGateCondType.TearlessGateCondType_MonsterSignCompare:
		{
			if (tearlessGateBattleGridInfo == null)
			{
				return false;
			}
			int actSign = (int)tearlessGateBattleGridInfo._0024DMb().ActSign;
			return _0024mlc(configDataTearlessGateCondInfo, actSign);
		}
		case TearlessGateCondType.TearlessGateCondType_ItemGroup:
		{
			int useItemId = m_context.UseItemId;
			if (useItemId == 0)
			{
				return false;
			}
			return ConfigDataLoader.Instance.GetConfigDataTearlessGateItemGroupInfo(configDataTearlessGateCondInfo.P1)?.Items.Contains(useItemId) ?? false;
		}
		case TearlessGateCondType.TearlessGateCondType_MonsterDeadCountCompare:
			return _0024mlc(configDataTearlessGateCondInfo, m_context.MonsterDeadCount);
		case TearlessGateCondType.TearlessGateCondType_MonsterCountCompare:
		{
			int num3 = _0024Mlc(configDataTearlessGateCondInfo.P1, configDataTearlessGateCondInfo.P2);
			return _0024mlc(configDataTearlessGateCondInfo, num3);
		}
		case TearlessGateCondType.TearlessGateCondType_DamageSign:
		{
			ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(m_context.CurrDamageId);
			if (configDataTearlessGateDamageInfo == null)
			{
				return false;
			}
			return configDataTearlessGateDamageInfo.Sign == (ActorSign)configDataTearlessGateCondInfo.P1;
		}
		case TearlessGateCondType.TearlessGateCondType_DamageFlag:
		{
			ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(m_context.CurrDamageId);
			if (configDataTearlessGateDamageInfo == null)
			{
				return false;
			}
			if (configDataTearlessGateCondInfo.P2 == 1)
			{
				return configDataTearlessGateDamageInfo.HasDamageFlag((TearlessGateDamageFlag)configDataTearlessGateCondInfo.P1);
			}
			if (configDataTearlessGateCondInfo.P2 == 2)
			{
				return !configDataTearlessGateDamageInfo.HasDamageFlag((TearlessGateDamageFlag)configDataTearlessGateCondInfo.P1);
			}
			return false;
		}
		case TearlessGateCondType.TearlessGateCondType_ItemType:
		{
			int useItemId = m_context.UseItemId;
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(useItemId);
			if (configDataTearlessGateItemInfo == null)
			{
				return false;
			}
			return _0024mlc(configDataTearlessGateCondInfo, (int)configDataTearlessGateItemInfo.ItemType);
		}
		case TearlessGateCondType.TearlessGateCondType_ExistSignRestrained:
		{
			if (tearlessGateBattleGridInfo == null)
			{
				return false;
			}
			ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(m_context.CurrDamageId);
			ActorSign actSign2 = tearlessGateBattleGridInfo._0024DMb().ActSign;
			return (ActorSignMultHelper.GetActorSignRestraint(configDataTearlessGateDamageInfo.Sign, actSign2) == 0) ^ (configDataTearlessGateCondInfo.P1 == 1);
		}
		case TearlessGateCondType.TearlessGateCondType_FaBaoId:
		{
			int useFaBaoId = m_context.UseFaBaoId;
			if (configDataTearlessGateCondInfo.P1 == 0)
			{
				return useFaBaoId != 0;
			}
			return useFaBaoId == configDataTearlessGateCondInfo.P1;
		}
		case TearlessGateCondType.TearlessGateCondType_MonsterType:
			if (tearlessGateBattleGridInfo == null)
			{
				return false;
			}
			return _0024mlc(configDataTearlessGateCondInfo, (int)tearlessGateBattleGridInfo._0024DMb().MonsterType);
		case TearlessGateCondType.TearlessGateCondType_FishCoinCount:
		{
			int num = _0024COe();
			return _0024mlc(configDataTearlessGateCondInfo, num);
		}
		default:
			_0024HQB("GamePlayerCompTearlessGateBase::CheckConditions condId:{0} condType:{1} not implement", _1, configDataTearlessGateCondInfo.CondType);
			return false;
		}
	}

	private Grid2D _0024Llc(ConfigDataTearlessGateCondInfo _1, Grid2D _1)
	{
		if (_1.TargetType == 1)
		{
			return _0024coe();
		}
		if (_1.TargetType == 2)
		{
			return _1;
		}
		return Grid2D.Null;
	}

	private bool _0024mlc(ConfigDataTearlessGateCondInfo _1, int _1)
	{
		return _1.CompareType switch
		{
			0 => true, 
			1 => _1 >= _1.CompareValue, 
			2 => _1 > _1.CompareValue, 
			3 => _1 <= _1.CompareValue, 
			4 => _1 < _1.CompareValue, 
			5 => _1 == _1.CompareValue, 
			6 => _1 != _1.CompareValue, 
			_ => false, 
		};
	}

	private int _0024Mlc(int _1, int _1)
	{
		int num = 0;
		TearlessGateGridInfo[,] array = _0024aOe();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo.GridState != TearlessGateGridState.Reveal || tearlessGateGridInfo.GridType != TearlessGateGridType.Battle || !(tearlessGateGridInfo is TearlessGateBattleGridInfo tearlessGateBattleGridInfo) || tearlessGateBattleGridInfo._0024BMb() || (_1 != 0 && tearlessGateBattleGridInfo._0024DMb().ActSign != (ActorSign)_1))
			{
				continue;
			}
			if (_1 != 0)
			{
				ConfigDataTearlessGateMonsterGroupInfo configDataTearlessGateMonsterGroupInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateMonsterGroupInfo(_1);
				if (configDataTearlessGateMonsterGroupInfo == null || !configDataTearlessGateMonsterGroupInfo.BattleEvents.Contains(tearlessGateBattleGridInfo.MonsterId))
				{
					continue;
				}
			}
			num++;
		}
		return num;
	}

	private void _0024nlc()
	{
		foreach (KeyValuePair<int, ConfigDataTearlessGateDamageInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateDamageInfo())
		{
			m_dicDamage.set_Item(item.Key, new TearlessGateDamage(item.Key, this));
		}
	}

	public bool _0024Xoe(int _1, Grid2D _1)
	{
		TearlessGateDamage value = null;
		if (m_dicDamage.TryGetValue(_1, out value))
		{
			return value._0024jmc(_1);
		}
		return false;
	}

	protected TearlessGateDamageInfo _0024Nlc(TearlessGateBattleGridInfo _1, int _1, int _1)
	{
		return new TearlessGateDamageInfo
		{
			Damage = _1,
			ReduceMaxHp = _1,
			Target = _1.Pos
		};
	}

	public void _0024yoe(int _1, int _1, List<Grid2D> _1)
	{
		TearlessGateDamageUnitResultInfo tearlessGateDamageUnitResultInfo = new TearlessGateDamageUnitResultInfo();
		foreach (Grid2D item2 in _1)
		{
			if (_0024ZBe(item2) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				TearlessGateDamageViewInfo item = TearlessGateHelper._0024LMb(_0024olc(_1, _1, item2), tearlessGateBattleGridInfo);
				tearlessGateDamageUnitResultInfo.DamageViewInfos.Add(item);
			}
		}
		_0024ZNe(tearlessGateDamageUnitResultInfo);
		_0024VLc(_1);
	}

	protected TearlessGateDamageInfo _0024olc(int _1, int _1, Grid2D _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024dOe(_1);
		if (tearlessGateMonster == null)
		{
			return null;
		}
		TearlessGateDamageInfo tearlessGateDamageInfo = _0024Nlc(tearlessGateMonster._0024Bnc(), _1, _1);
		tearlessGateMonster._0024Bnc()._0024CMb(tearlessGateDamageInfo);
		return tearlessGateDamageInfo;
	}

	public void _0024Yoe(int _1, int _1, List<Grid2D> _1, Grid2D _1)
	{
		TearlessGateHealResultInfo tearlessGateHealResultInfo = new TearlessGateHealResultInfo();
		foreach (Grid2D item2 in _1)
		{
			if (_0024ZBe(item2) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				TearlessGateHealViewInfo item = TearlessGateHelper._0024mMb(_0024Olc(_1, _1, item2, _1), tearlessGateBattleGridInfo);
				tearlessGateHealResultInfo.HealViewInfos.Add(item);
			}
		}
		_0024ZNe(tearlessGateHealResultInfo);
	}

	public void _0024zoe(int _1, int _1, Grid2D _1, Grid2D _1)
	{
		if (_0024ZBe(_1) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			TearlessGateHealViewInfo item = TearlessGateHelper._0024mMb(_0024Olc(_1, _1, _1, _1), tearlessGateBattleGridInfo);
			TearlessGateHealResultInfo tearlessGateHealResultInfo = new TearlessGateHealResultInfo();
			tearlessGateHealResultInfo.HealViewInfos.Add(item);
			_0024ZNe(tearlessGateHealResultInfo);
		}
	}

	protected TearlessGateHealInfo _0024Olc(int _1, int _1, Grid2D _1, Grid2D _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024dOe(_1);
		if (tearlessGateMonster == null)
		{
			return null;
		}
		TearlessGateHealInfo tearlessGateHealInfo = new TearlessGateHealInfo();
		tearlessGateHealInfo.SrcGrid = _1;
		tearlessGateHealInfo.DestGrid = _1;
		tearlessGateHealInfo.HealHp = _1;
		tearlessGateHealInfo.HealMaxHp = _1;
		tearlessGateMonster._0024bnc(tearlessGateHealInfo);
		return tearlessGateHealInfo;
	}

	public IPropertiesProvider _0024Zoe()
	{
		return m_propertiesCalculater;
	}

	public TearlessGateGridInfo[,] _0024aOe()
	{
		return _0024aPb._0024IjE();
	}

	public TearlessGateGridInfo _0024jzc(int _1, int _1)
	{
		return _0024aPb._0024JjE(_1, _1);
	}

	public IEnumerable<TearlessGateGridInfo> _0024Jzc()
	{
		TearlessGateGridInfo[,] array = _0024aOe();
		int upperBound = array.GetUpperBound(0);
		int upperBound2 = array.GetUpperBound(1);
		for (int i = array.GetLowerBound(0); i <= upperBound; i++)
		{
			for (int j = array.GetLowerBound(1); j <= upperBound2; j++)
			{
				yield return array[i, j];
			}
		}
	}

	public ListPool<TearlessGateGridInfo> _0024kzc()
	{
		return _0024CPb;
	}

	public bool _0024Jce(int _1, Grid2D _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
		{
			return false;
		}
		if (_0024ulc())
		{
			_1 = 12783;
			return false;
		}
		TearlessGateGameInfo tearlessGateGameInfo = _0024aPb._0024tIE();
		if (tearlessGateGameInfo == null)
		{
			_1 = 12709;
			return false;
		}
		if (!tearlessGateGameInfo.UsedFaBaoList.Contains(_1))
		{
			_1 = 12781;
			return false;
		}
		int num = _0024kce(_1);
		if (num == 0)
		{
			_1 = int.MinValue;
			return false;
		}
		try
		{
			_0024clc(_1, _1, num);
			if (_0024Rlc(_1) > tearlessGateGameInfo.FabaoEnergy)
			{
				_1 = 12782;
				return false;
			}
			if (!_0024HLc(num, _1, out _1))
			{
				return false;
			}
		}
		finally
		{
			_0024dlc();
		}
		_1 = 0;
		return true;
	}

	protected void _0024plc()
	{
		if (_0024xlc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
		{
			_0024Plc();
			_0024qlc();
			_0024Qlc();
		}
	}

	private void _0024Plc()
	{
		foreach (int item in _0024Ulc())
		{
			foreach (int missionId in ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(item).MissionIds)
			{
				_0024vlc(missionId);
			}
		}
	}

	private void _0024qlc()
	{
		int num = _0024Kce();
		foreach (KeyValuePair<int, ConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo())
		{
			int key = item.Key;
			if (key > num || _0024DPb.ContainsKey(key))
			{
				continue;
			}
			foreach (int effectId in item.Value.EffectIds)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(effectId);
				if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
				{
					_0024wlc(key, configDataTearlessGateFacultyEffectInfo.P1);
				}
			}
		}
	}

	private void _0024Qlc()
	{
		if (!_0024xlc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
		{
			return;
		}
		foreach (int item in _0024Ulc())
		{
			int  = 0;
			if (_0024Ypb._0024nSD(item, out ))
			{
				_0024Wlc(item, );
			}
		}
	}

	private void _0024rlc()
	{
		foreach (KeyValuePair<int, ITearlessGateBuf> item in _0024dPb)
		{
			_0024Ilc(item.Value);
		}
		_0024dPb.Clear();
		foreach (KeyValuePair<int, List<ITearlessGateBuf>> item2 in _0024DPb)
		{
			foreach (ITearlessGateBuf item3 in item2.Value)
			{
				_0024Ilc(item3);
			}
		}
		_0024DPb.Clear();
		foreach (KeyValuePair<int, ITearlessGateBuf> item4 in _0024ePb)
		{
			_0024Ilc(item4.Value);
		}
		_0024ePb.Clear();
		_0024EPb = 0;
		_0024fPb = true;
		_0024FPb.Clear();
		_0024gPb = true;
	}

	protected int _0024Rlc(int _1)
	{
		ConfigDataTearlessGateFaBaoFacultyInfo configDataTearlessGateFaBaoFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(_1);
		if (configDataTearlessGateFaBaoFacultyInfo == null)
		{
			return 0;
		}
		int _2 = configDataTearlessGateFaBaoFacultyInfo.EnergyCost;
		List<TearlessGateBufFaBaoEnergyCostFix> list = _0024klc<TearlessGateBufFaBaoEnergyCostFix>(TearlessGateBufFuncType.TearlessGateBufFuncType_FaBaoEnergyCostFix);
		if (list != null)
		{
			foreach (TearlessGateBufFaBaoEnergyCostFix item in list)
			{
				item._0024dMc(ref _2);
			}
		}
		return _2;
	}

	protected int _0024slc()
	{
		int  = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateGameFaBaoEnergyMax);
		List<TearlessGateBufFaBaoEnergyMaxFix> list = _0024klc<TearlessGateBufFaBaoEnergyMaxFix>(TearlessGateBufFuncType.TearlessGateBufFuncType_FaBaoEnergyMaxFix);
		if (list != null)
		{
			foreach (TearlessGateBufFaBaoEnergyMaxFix item in list)
			{
				item._0024eMc(ref );
			}
		}
		return ;
	}

	protected bool _0024Slc(int _1)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
		if (configDataTearlessGateItemInfo == null)
		{
			return false;
		}
		return configDataTearlessGateItemInfo.ItemType == TearlessGateItemType.TearlessGateItemType_FaBaoActive;
	}

	private IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024tlc(TearlessGateFacultyFuncType _1)
	{
		foreach (int item in _0024ylc())
		{
			ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(item);
			if (configDataTearlessGateFacultyEffectInfo.FuncType == _1)
			{
				yield return configDataTearlessGateFacultyEffectInfo;
			}
		}
	}

	private int _0024Tlc(int _1)
	{
		return _0024Kce();
	}

	protected bool _0024ulc()
	{
		return _0024jlc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanFaBao);
	}

	protected List<int> _0024Ulc()
	{
		if (_0024aPb._0024tIE() == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _0024aPb._0024tIE().UsedFaBaoList;
	}

	protected void _0024vlc(int _1)
	{
		ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo configDataTearlessGateFaBaoFacultyMissionEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(_1);
		if (configDataTearlessGateFaBaoFacultyMissionEffectInfo != null && m_compMissionBase._0024rxD(_1) && !_0024dPb.ContainsKey(_1))
		{
			ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoFacultyMissionEffectInfo.EffectId);
			if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
			{
				_0024Vlc(_1, configDataTearlessGateFacultyEffectInfo.P1);
			}
		}
	}

	private void _0024Vlc(int _1, int _1)
	{
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024fMc(_1, this, this);
		if (tearlessGateBuf != null)
		{
			_0024dPb.set_Item(_1, tearlessGateBuf);
			_0024Hlc(tearlessGateBuf);
		}
	}

	public int _0024Kce()
	{
		if (!_0024fPb)
		{
			return _0024EPb;
		}
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataTearlessGateFaBaoFacultyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoFacultyInfo())
		{
			foreach (int missionId in item.Value.MissionIds)
			{
				if (m_compMissionBase._0024rxD(missionId))
				{
					num++;
				}
			}
		}
		_0024EPb = num;
		_0024fPb = false;
		return _0024EPb;
	}

	private void _0024wlc(int _1, int _1)
	{
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024fMc(_1, this, this);
		if (tearlessGateBuf != null)
		{
			List<ITearlessGateBuf> value = null;
			if (!_0024DPb.TryGetValue(_1, out value))
			{
				value = new List<ITearlessGateBuf>(4);
				_0024DPb.Add(_1, value);
			}
			value.Add(tearlessGateBuf);
			_0024Hlc(tearlessGateBuf);
		}
	}

	protected void _0024Wlc(int _1, int _1)
	{
		ConfigDataTearlessGateFaBaoLevelEffectInfo configDataTearlessGateFaBaoLevelEffectInfo = _0024Xlc(_1);
		if (configDataTearlessGateFaBaoLevelEffectInfo == null || configDataTearlessGateFaBaoLevelEffectInfo.EffectId == 0)
		{
			return;
		}
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoLevelEffectInfo.EffectId);
		if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
		{
			ITearlessGateBuf value = null;
			if (_0024ePb.TryGetValue(_1, out value))
			{
				_0024Ilc(value);
			}
			ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024fMc(configDataTearlessGateFacultyEffectInfo.P1, this, this);
			_0024ePb.set_Item(_1, tearlessGateBuf);
			_0024Hlc(tearlessGateBuf);
		}
	}

	protected bool _0024xlc(TearlessGateGameVersionType _1)
	{
		if (_0024aPb._0024tIE() == null)
		{
			return false;
		}
		int gameConfId = _0024aPb._0024tIE().GameConfId;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(gameConfId);
		if (configDataTearlessGateGameInfo == null)
		{
			return false;
		}
		return configDataTearlessGateGameInfo.VersionType == _1;
	}

	protected ConfigDataTearlessGateFaBaoLevelEffectInfo _0024Xlc(int _1)
	{
		int _2 = 0;
		if (!_0024Ypb._0024nSD(_1, out _2))
		{
			return null;
		}
		int num = 0;
		ConfigDataTearlessGateFaBaoLevelEffectInfo result = null;
		foreach (KeyValuePair<int, ConfigDataTearlessGateFaBaoLevelEffectInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoLevelEffectInfo())
		{
			ConfigDataTearlessGateFaBaoLevelEffectInfo value = item.Value;
			if (value.FaBaoId == _1)
			{
				if (value.Level == _2)
				{
					return item.Value;
				}
				if (value.Level < _2 && value.Level > num)
				{
					num = value.Level;
					result = item.Value;
				}
			}
		}
		return result;
	}

	public int _0024kce(int _1)
	{
		return _0024Xlc(_1)?.ItemId ?? 0;
	}

	protected List<int> _0024ylc()
	{
		if (!_0024gPb)
		{
			return _0024FPb;
		}
		_0024FPb.Clear();
		int num = _0024Kce();
		foreach (KeyValuePair<int, ConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo())
		{
			if (item.Key > num)
			{
				continue;
			}
			foreach (int effectId in item.Value.EffectIds)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(effectId);
				if (configDataTearlessGateFacultyEffectInfo.FuncType != TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
				{
					_0024FPb.Add(configDataTearlessGateFacultyEffectInfo.ID);
				}
			}
		}
		foreach (int item2 in _0024aPb._0024eJE())
		{
			foreach (int missionId in ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(item2).MissionIds)
			{
				if (m_compMissionBase._0024rxD(missionId))
				{
					ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo configDataTearlessGateFaBaoFacultyMissionEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(missionId);
					ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoFacultyMissionEffectInfo.EffectId);
					if (configDataTearlessGateFacultyEffectInfo2.FuncType != TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
					{
						_0024FPb.Add(configDataTearlessGateFacultyEffectInfo2.ID);
					}
				}
			}
		}
		foreach (int item3 in _0024aPb._0024eJE())
		{
			ConfigDataTearlessGateFaBaoLevelEffectInfo configDataTearlessGateFaBaoLevelEffectInfo = _0024Xlc(item3);
			if (configDataTearlessGateFaBaoLevelEffectInfo != null && configDataTearlessGateFaBaoLevelEffectInfo.EffectId != 0)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo3 = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoLevelEffectInfo.EffectId);
				if (configDataTearlessGateFacultyEffectInfo3.FuncType != TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
				{
					_0024FPb.Add(configDataTearlessGateFacultyEffectInfo3.ID);
				}
			}
		}
		_0024gPb = false;
		return _0024FPb;
	}

	protected void _0024Ylc(ref List<int> _1, ref List<int> _1)
	{
		List<TearlessGateBufPlayerBattleAssist> list = _0024Jlc<TearlessGateBufPlayerBattleAssist>(TearlessGateBufFuncType.TearlessGateBufFuncType_PlayerBattleAssist);
		if (list == null)
		{
			return;
		}
		foreach (TearlessGateBufPlayerBattleAssist item in list)
		{
			if (item._0024QMc() != 0)
			{
				_1.Add(item._0024QMc());
			}
		}
	}

	private void _0024zlc(int _1)
	{
		if (_0024xlc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty) && ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(_1) != null)
		{
			_0024fPb = true;
			_0024gPb = true;
			_0024vlc(_1);
			_0024qlc();
		}
	}

	private void _0024Zlc(int _1, int _1)
	{
		if (_0024xlc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty) && _0024Ulc().Contains(_1))
		{
			_0024gPb = true;
			_0024Wlc(_1, _1);
		}
	}

	public int _0024Hce(int _1)
	{
		return _0024aPb._0024PjE(_1);
	}

	public bool _0024jdD(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(_1) == null)
		{
			_1 = 12740;
			return false;
		}
		ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024KdD(_1, out _1);
		if (configDataTearlessGateFacultyLevelInfo == null)
		{
			return false;
		}
		if (!_0024mdD(configDataTearlessGateFacultyLevelInfo))
		{
			_1 = 12742;
			return false;
		}
		if (!m_compBagBase._0024ShD(configDataTearlessGateFacultyLevelInfo.NeedItems))
		{
			_1 = 3002;
			return false;
		}
		if (_0024aPb._0024tIE() != null)
		{
			_1 = 12743;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024JdD(int _1)
	{
		ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024KdD(_1, out var _);
		if (configDataTearlessGateFacultyLevelInfo != null)
		{
			m_compBagBase._0024PhD(configDataTearlessGateFacultyLevelInfo.NeedItems, GameFunctionType.GameFunctionType_TearlessGate, configDataTearlessGateFacultyLevelInfo.ID.ToString());
		}
		int num = _0024Hce(_1);
		_0024aPb._0024qjE(_1, num + 1);
	}

	public int _0024ice()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in _0024aPb._0024QjE())
		{
			num += item.Value;
		}
		return num;
	}

	protected void _0024aLc()
	{
		if (!_0024xlc(TearlessGateGameVersionType.TearlessGateGameVersionType_Faculty))
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in _0024aPb._0024QjE())
		{
			ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024kdD(item.Key);
			if (configDataTearlessGateFacultyLevelInfo == null)
			{
				continue;
			}
			foreach (int effectId in configDataTearlessGateFacultyLevelInfo.EffectIds)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(effectId);
				if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
				{
					ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024fMc(configDataTearlessGateFacultyEffectInfo.P1, this, this);
					ITearlessGateBuf tearlessGateBuf2 = TearlessGateBufFactory._0024fMc(configDataTearlessGateFacultyEffectInfo.P2, this, this);
					_0024Hlc(tearlessGateBuf);
					_0024Hlc(tearlessGateBuf2);
				}
			}
		}
	}

	public int _0024ldD(int _1)
	{
		return _0024LdD(ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(_1));
	}

	public int _0024LdD(ConfigDataTearlessGateFacultyInfo _1)
	{
		return _1?.LevelConfs.Count ?? 0;
	}

	public bool _0024Ice(int _1)
	{
		ConfigDataTearlessGateFacultyInfo configDataTearlessGateFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(_1);
		if (configDataTearlessGateFacultyInfo == null)
		{
			return false;
		}
		return _0024Hce(_1) >= _0024LdD(configDataTearlessGateFacultyInfo);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024kdD(int _1)
	{
		ConfigDataTearlessGateFacultyInfo configDataTearlessGateFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(_1);
		if (configDataTearlessGateFacultyInfo == null)
		{
			return null;
		}
		int num = _0024Hce(_1);
		return configDataTearlessGateFacultyInfo.GetLevelCfg(num);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024KdD(int _1, out int _1)
	{
		ConfigDataTearlessGateFacultyInfo configDataTearlessGateFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(_1);
		if (configDataTearlessGateFacultyInfo == null)
		{
			_1 = 12740;
			return null;
		}
		if (_0024Ice(_1))
		{
			_1 = 12741;
			return null;
		}
		int num = _0024aPb._0024PjE(_1) + 1;
		_1 = 0;
		return configDataTearlessGateFacultyInfo.GetLevelCfg(num);
	}

	public IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024AOe(TearlessGateFacultyFuncType _1)
	{
		if (_0024xlc(TearlessGateGameVersionType.TearlessGateGameVersionType_Faculty))
		{
			return _0024ALc(_1);
		}
		if (_0024xlc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
		{
			return _0024tlc(_1);
		}
		return Enumerable.Empty<ConfigDataTearlessGateFacultyEffectInfo>();
	}

	private IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024ALc(TearlessGateFacultyFuncType _1)
	{
		foreach (KeyValuePair<int, int> item in _0024aPb._0024QjE())
		{
			ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024kdD(item.Key);
			foreach (int effectId in configDataTearlessGateFacultyLevelInfo.EffectIds)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(effectId);
				if (configDataTearlessGateFacultyEffectInfo != null && configDataTearlessGateFacultyEffectInfo.FuncType == _1)
				{
					yield return configDataTearlessGateFacultyEffectInfo;
				}
			}
		}
	}

	public bool _0024mdD(ConfigDataTearlessGateFacultyLevelInfo _1)
	{
		if (_1 == null)
		{
			return true;
		}
		if (_1.UnlockConds.Count > 0)
		{
			foreach (KeyValueInfo unlockCond in _1.UnlockConds)
			{
				if (_0024Hce(unlockCond.Key) < unlockCond.Value)
				{
					return false;
				}
			}
		}
		if (_1.UnlockFacultyLevel > 0 && _0024ice() < _1.UnlockFacultyLevel)
		{
			return false;
		}
		return true;
	}

	protected int _0024bLc()
	{
		int num = 0;
		foreach (ConfigDataTearlessGateFacultyEffectInfo item in _0024AOe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_StoreSellingCountAdd))
		{
			num += item.P1;
		}
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	protected int _0024BLc()
	{
		int num = 100;
		m_compBasicCtxBase._0024WID();
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = _0024AOe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_StoreItemDiscountOnSell).FirstOrDefault();
		if (configDataTearlessGateFacultyEffectInfo != null)
		{
			num = configDataTearlessGateFacultyEffectInfo.P1;
		}
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo2 = _0024AOe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_StoreItemDiscountOnSellByPassiveItemCount).FirstOrDefault();
		if (configDataTearlessGateFacultyEffectInfo2 != null)
		{
			int num2 = Math.Min(_0024oLc(TearlessGateItemType.TearlessGateItemType_Passive, TearlessGateItemType.TearlessGateItemType_BattlePassive) * configDataTearlessGateFacultyEffectInfo2.P1, configDataTearlessGateFacultyEffectInfo2.P2);
			num -= num2;
		}
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	protected bool _0024cLc(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
		{
			return false;
		}
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
		if (configDataTearlessGateItemInfo == null)
		{
			_1 = 12730;
			return false;
		}
		if (configDataTearlessGateItemInfo.Reward == 0)
		{
			_1 = 12771;
			return false;
		}
		if (!_0024aPb._0024aJE().Contains(_1))
		{
			_1 = 12770;
			return false;
		}
		if (_0024aPb._0024bJE().Contains(_1))
		{
			_1 = 12772;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024CLc(int _1)
	{
		_0024aPb._0024BJE(_1);
	}

	protected bool _0024dLc(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookSeriesInfo(_1) == null)
		{
			_1 = 12773;
			return false;
		}
		if (_0024aPb._0024cJE().Contains(_1))
		{
			_1 = 12774;
			return false;
		}
		if (!_0024fLc(_1))
		{
			_1 = 12775;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024DLc(int _1)
	{
		_0024aPb._0024CJE(_1);
	}

	protected bool _0024eLc(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
		{
			return false;
		}
		ConfigDataTearlessGateHandbookChapterInfo configDataTearlessGateHandbookChapterInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookChapterInfo(_1);
		if (configDataTearlessGateHandbookChapterInfo == null)
		{
			_1 = 12776;
			return false;
		}
		if (!configDataTearlessGateHandbookChapterInfo.Rewards.Exists((KeyValueInfo keyValueInfo) => keyValueInfo.Key == _1))
		{
			_1 = 12779;
			return false;
		}
		if (_0024FLc(_1, _1))
		{
			_1 = 12777;
			return false;
		}
		if (_0024gLc(_1) < _1)
		{
			_1 = 12778;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024ELc(int _1, int _1)
	{
		_0024aPb._0024DJE(_1, _1);
	}

	protected bool _0024fLc(int _1)
	{
		ConfigDataTearlessGateHandbookSeriesInfo configDataTearlessGateHandbookSeriesInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookSeriesInfo(_1);
		List<int> list = _0024aPb._0024aJE();
		foreach (int itemId in configDataTearlessGateHandbookSeriesInfo.ItemIds)
		{
			if (!list.Contains(itemId))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024FLc(int _1, int _1)
	{
		ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookChapterInfo(_1);
		return _0024aPb._0024dJE(_1)?.Contains(_1) ?? false;
	}

	protected int _0024gLc(int _1)
	{
		ConfigDataTearlessGateHandbookChapterInfo configDataTearlessGateHandbookChapterInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookChapterInfo(_1);
		List<int> list = _0024aPb._0024aJE();
		int num = 0;
		foreach (ConfigDataTearlessGateHandbookSeriesInfo seriesConfig in configDataTearlessGateHandbookChapterInfo.SeriesConfigs)
		{
			foreach (int itemId in seriesConfig.ItemIds)
			{
				if (list.Contains(itemId))
				{
					num++;
				}
			}
		}
		return num;
	}

	protected void _0024GLc(BagItem _1)
	{
		if (_0024aPb._0024tIE() != null && _1.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
		{
			bool flag = _0024aPb._0024aJE().Contains(_1.m_itemId);
			_0024aPb._0024AJE(_1.m_itemId);
			if (!flag)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(_1.m_itemId.ToString(), 1.ToString());
				int num = ((_0024aPb._0024tIE() != null) ? _0024aPb._0024tIE().GameConfId : 0);
				m_operateLog.OutputTearlessGateEventOperateLog(num, _0024aPb._0024YIE(), "HandbookCollect", 0, 0, dictionary, 0, null);
			}
		}
	}

	public bool _0024hLc(int _1, Grid2D _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
		{
			return false;
		}
		if (_0024nLc())
		{
			_1 = 12738;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			_1 = 12730;
			return false;
		}
		if (!m_compBagBase._0024WhD(configDataItemInfo.ItemType, _1, 1))
		{
			_1 = 3002;
			return false;
		}
		if (!_0024HLc(_1, _1, out _1))
		{
			return false;
		}
		if (!_0024iLc(_1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024HLc(int _1, Grid2D _1, out int _1)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
		if (configDataTearlessGateItemInfo == null)
		{
			_1 = 12730;
			return false;
		}
		if (!_0024OLc(configDataTearlessGateItemInfo.ItemType))
		{
			_1 = 12731;
			return false;
		}
		if (configDataTearlessGateItemInfo.Effects.Count > 0)
		{
			int num = configDataTearlessGateItemInfo.Effects.get_Item(0);
			ConfigDataTearlessGateEffectInfo configDataTearlessGateEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEffectInfo(num);
			if (!_0024xoe(configDataTearlessGateEffectInfo.Conditions, Grid2D.Null))
			{
				_1 = 12736;
				return false;
			}
			if (configDataTearlessGateEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Damage)
			{
				if (!_0024lLc(_1, configDataTearlessGateEffectInfo.P1, _1, out _1))
				{
					return false;
				}
			}
			else if (configDataTearlessGateEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_RandomDamage && !_0024lLc(_1, configDataTearlessGateEffectInfo.P3.get_Item(0), _1, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024iLc(int _1, Grid2D _1, out int _1)
	{
		foreach (ConfigDataTearlessGateEffectInfo effectConf in ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1).EffectConfs)
		{
			if (effectConf.EffectType != TearlessGateItemEffectType.TearlessGateItemEffectType_Event)
			{
				continue;
			}
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(effectConf.P1);
			if (configDataTearlessGateEventInfo == null)
			{
				_1 = int.MinValue;
				return false;
			}
			TearlessGateGameInfo tearlessGateGameInfo = _0024aPb._0024tIE();
			switch (configDataTearlessGateEventInfo.EventType)
			{
			case TearlessGateEventType.TearlessGateEventType_ChangeFabaoEnergy:
				if (configDataTearlessGateEventInfo.Param1 > 0 && tearlessGateGameInfo.FabaoEnergy >= _0024slc())
				{
					_1 = 12784;
					return false;
				}
				break;
			case TearlessGateEventType.TearlessGateEventType_ChangeFatigue:
				if (configDataTearlessGateEventInfo.Param1 > 0 && tearlessGateGameInfo.FatigueValue >= tearlessGateGameInfo.MaxFatigueValue)
				{
					_1 = 12765;
					return false;
				}
				break;
			}
		}
		_1 = 0;
		return true;
	}

	protected void _0024ILc()
	{
		m_items.Clear();
		foreach (BagItem item in m_compBagBase._0024khD<BagItem>(ItemType.ItemType_TearlessGateSecret))
		{
			if (item.m_count <= 0)
			{
				continue;
			}
			for (int i = 0; i < item.m_count; i++)
			{
				TearlessItem tearlessItem = _0024JLc(item.m_itemId);
				if (tearlessItem == null)
				{
					break;
				}
				_0024ilc(tearlessItem._0024woe());
			}
		}
	}

	protected void _0024jLc()
	{
		m_compBagBase._0024qhD(ItemType.ItemType_TearlessGateSecret, GameFunctionType.GameFunctionType_TearlessGate);
		m_items.Clear();
	}

	protected TearlessItem _0024JLc(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1) == null)
		{
			return null;
		}
		TearlessItem tearlessItem = new TearlessItem(_1, this);
		m_items.Add(tearlessItem);
		return tearlessItem;
	}

	protected void _0024kLc(int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return;
		}
		m_compBagBase._0024MhD(configDataItemInfo.ItemType, _1, _1, GameFunctionType.GameFunctionType_TearlessGate);
		for (int i = 0; i < _1; i++)
		{
			TearlessItem tearlessItem = m_items.Find((TearlessItem tearlessItem2) => tearlessItem2.Config.ID == _1);
			if (tearlessItem == null)
			{
				break;
			}
			m_items.Remove(tearlessItem);
			foreach (ITearlessGateBuf item in tearlessItem._0024woe())
			{
				_0024Ilc(item);
			}
		}
	}

	protected int _0024KLc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1)?.MaxCount ?? 0;
	}

	protected bool _0024lLc(int _1, int _1, Grid2D _1, out int _1)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(_1);
		if (configDataTearlessGateDamageInfo == null)
		{
			_1 = int.MinValue;
			return false;
		}
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
		switch (configDataTearlessGateDamageInfo.SelectType)
		{
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Specific:
			if (!_0024xLc(_1, out _1))
			{
				return false;
			}
			break;
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_NoSelect:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Random:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_EveryTimeRandom:
			if (Grid2D._0024Bfb(_1, Grid2D.Null))
			{
				_1 = int.MinValue;
				return false;
			}
			if (_0024DOe().Count == 0)
			{
				_1 = 12737;
				return false;
			}
			break;
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Grid:
			if (configDataTearlessGateItemInfo.IsMustHit && _0024eOe(configDataTearlessGateDamageInfo.DamageFormType, _1).Count == 0)
			{
				_1 = 12737;
				return false;
			}
			break;
		default:
			_1 = int.MinValue;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024LLc(IEnumerable<int> _1, TearlessGateItemType _1, ref List<int> _1, ref List<int> _1)
	{
		foreach (int item in _1)
		{
			_0024MLc(item, _1, ref _1, ref _1);
		}
	}

	protected void _0024mLc(IEnumerable<BagItem> _1, TearlessGateItemType _1, ref List<int> _1, ref List<int> _1)
	{
		foreach (BagItem item in _1)
		{
			for (int i = 0; i < item.m_count; i++)
			{
				_0024MLc(item.m_itemId, _1, ref _1, ref _1);
			}
		}
	}

	protected void _0024MLc(int _1, TearlessGateItemType _1, ref List<int> _1, ref List<int> _1)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
		if (configDataTearlessGateItemInfo == null || configDataTearlessGateItemInfo.ItemType != _1)
		{
			return;
		}
		foreach (ConfigDataTearlessGateEffectInfo effectConf in configDataTearlessGateItemInfo.EffectConfs)
		{
			if (effectConf.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Assist && ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(effectConf.P1) != null)
			{
				int p = effectConf.P2;
				if (p == 1 || p == 3)
				{
					_1.Add(effectConf.P1);
				}
				if (p == 2 || p == 3)
				{
					_1.Add(effectConf.P1);
				}
			}
		}
	}

	protected virtual void _0024bOe()
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (BagItem item in m_compBagBase._0024khD<BagItem>(ItemType.ItemType_TearlessGateSecret))
		{
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(item.m_itemId);
			if (configDataTearlessGateItemInfo == null)
			{
				continue;
			}
			int num = _0024KLc(item.m_itemId);
			if (num == 0 || item.m_count <= num)
			{
				continue;
			}
			int num2 = item.m_count - num;
			_0024kLc(item.m_itemId, num2);
			foreach (ItemInfo recycleExchangeItem in configDataTearlessGateItemInfo.RecycleExchangeItems)
			{
				ItemInfo itemInfo = recycleExchangeItem.Copy();
				itemInfo.Count *= num2;
				list.Add(itemInfo);
			}
		}
		_0024BOe(list);
	}

	protected virtual void _0024BOe(IEnumerable<ItemInfo> _1)
	{
	}

	protected bool _0024nLc()
	{
		return _0024jlc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanActiveItem);
	}

	protected bool _0024NLc()
	{
		return _0024jlc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanBattleActiveItem);
	}

	private int _0024oLc(params TearlessGateItemType[] _1)
	{
		int num = 0;
		foreach (BagItem item in m_compBagBase._0024khD<BagItem>(ItemType.ItemType_TearlessGateSecret))
		{
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(item.m_itemId);
			if (configDataTearlessGateItemInfo != null && _1.Contains(configDataTearlessGateItemInfo.ItemType))
			{
				num += item.m_count;
			}
		}
		return num;
	}

	private bool _0024OLc(TearlessGateItemType _1)
	{
		if (_1 == TearlessGateItemType.TearlessGateItemType_Active || _1 == TearlessGateItemType.TearlessGateItemType_FaBaoActive || _1 == TearlessGateItemType.TearlessGateItemType_MissionActive)
		{
			return true;
		}
		return false;
	}

	protected void _0024pLc(BagItem _1)
	{
		if (_0024aPb._0024tIE() == null || _1.ItemConfig.ItemType != ItemType.ItemType_TearlessGateSecret)
		{
			return;
		}
		for (int i = 0; i < _1.m_count; i++)
		{
			TearlessItem tearlessItem = _0024JLc(_1.m_itemId);
			if (tearlessItem == null)
			{
				break;
			}
			_0024ilc(tearlessItem._0024woe());
		}
		_0024aPb._0024sjE(TearlessGateStatType.AddItem, _1.m_itemId, _1.m_count);
	}

	public int _0024cOe(int _1)
	{
		return m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_TearlessGateSecret, _1)?.m_count ?? 0;
	}

	public int _0024COe()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateFishCoin);
		return _0024cOe(configDataConfigableConstInt);
	}

	protected void _0024PLc()
	{
		if (_0024aPb._0024tIE() != null)
		{
			_0024qLc(_0024aPb._0024IjE());
		}
	}

	protected void _0024qLc(TearlessGateGridInfo[,] _1)
	{
		int upperBound = _1.GetUpperBound(0);
		int upperBound2 = _1.GetUpperBound(1);
		for (int i = _1.GetLowerBound(0); i <= upperBound; i++)
		{
			for (int j = _1.GetLowerBound(1); j <= upperBound2; j++)
			{
				if (_1[i, j] is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
				{
					_0024RLc(tearlessGateBattleGridInfo);
				}
			}
		}
	}

	protected void _0024QLc()
	{
		m_monsters.Clear();
		m_levelToMonstersCache.Clear();
	}

	protected TearlessGateBattleGridInfo _0024rLc(int _1, Grid2D _1)
	{
		ConfigDataTearlessGateBattleEventInfo configDataTearlessGateBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(_1);
		TearlessGateBattleGridInfo tearlessGateBattleGridInfo = new TearlessGateBattleGridInfo
		{
			GridType = TearlessGateGridType.Battle,
			Pos = _1
		};
		tearlessGateBattleGridInfo.MonsterId = configDataTearlessGateBattleEventInfo.ID;
		tearlessGateBattleGridInfo.MaxHp = configDataTearlessGateBattleEventInfo.MonsterHp;
		tearlessGateBattleGridInfo.Hp = tearlessGateBattleGridInfo.MaxHp;
		tearlessGateBattleGridInfo.BufIds.AddRange(configDataTearlessGateBattleEventInfo.Bufs);
		int num = Math.Max(0, _0024aPb._0024YIE());
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = _0024ULc(configDataTearlessGateBattleEventInfo.MonsterType);
		if (configDataTearlessGateFacultyEffectInfo != null && configDataTearlessGateFacultyEffectInfo.P1 >= num)
		{
			tearlessGateBattleGridInfo._0024AMb(TearlessGateGridFlag.CanSkip);
		}
		_0024RLc(tearlessGateBattleGridInfo);
		return tearlessGateBattleGridInfo;
	}

	protected TearlessGateMonster _0024RLc(TearlessGateBattleGridInfo _1)
	{
		TearlessGateMonster tearlessGateMonster = new TearlessGateMonster(_1, this);
		m_monsters.set_Item(_1.Pos, tearlessGateMonster);
		return tearlessGateMonster;
	}

	public TearlessGateMonster _0024jce(Grid2D _1)
	{
		return _0024dOe(_1);
	}

	public TearlessGateMonster _0024dOe(Grid2D _1)
	{
		TearlessGateMonster value = null;
		if (_0024sLc().TryGetValue(_1, out value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<Grid2D, TearlessGateMonster> _0024sLc()
	{
		_0024ZLc();
		return m_monsters;
	}

	public Dictionary<Grid2D, TearlessGateMonster> _0024SLc()
	{
		return new Dictionary<Grid2D, TearlessGateMonster>(_0024sLc());
	}

	private IEnumerable<TearlessGateMonster> _0024tLc()
	{
		foreach (KeyValuePair<Grid2D, TearlessGateMonster> item in _0024sLc())
		{
			if (item.Value._0024Bnc()._0024Qid())
			{
				yield return item.Value;
			}
		}
	}

	protected void _0024TLc(int _1, int _1)
	{
		if (_1 < 0 || _1 < 0 || _1 == _1)
		{
			return;
		}
		m_levelToMonstersCache.set_Item(_1, m_monsters);
		Dictionary<Grid2D, TearlessGateMonster> value = null;
		if (m_levelToMonstersCache.TryGetValue(_1, out value))
		{
			m_monsters = value;
			return;
		}
		m_monsters = new Dictionary<Grid2D, TearlessGateMonster>();
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024aPb._0024VIE(_1);
		if (tearlessGateLevelInfo != null)
		{
			_0024qLc(tearlessGateLevelInfo.GridInfos);
		}
	}

	protected void _0024uLc(TearlessGateStageType _1)
	{
		foreach (TearlessGateMonster value in _0024SLc().Values)
		{
			value._0024Gnc(_1);
		}
	}

	public List<Grid2D> _0024DOe()
	{
		List<Grid2D> list = new List<Grid2D>();
		TearlessGateGridInfo[,] array = _0024aOe();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (_0024GOe(tearlessGateGridInfo.Pos))
			{
				list.Add(tearlessGateGridInfo.Pos);
			}
		}
		return list;
	}

	public List<TearlessGateBattleGridInfo> _0024eOe(SkillFormType _1, Grid2D _1)
	{
		List<TearlessGateBattleGridInfo> list = new List<TearlessGateBattleGridInfo>();
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZBe(_1);
		ListUsePool<TearlessGateGridInfo> listUsePool = SkillFormHelper._0024by(this, tearlessGateGridInfo, _1);
		foreach (TearlessGateGridInfo item in listUsePool)
		{
			if (item is TearlessGateBattleGridInfo tearlessGateBattleGridInfo && _0024GOe(tearlessGateBattleGridInfo.Pos))
			{
				list.Add(tearlessGateBattleGridInfo);
			}
		}
		listUsePool._0024if();
		return list;
	}

	protected ConfigDataTearlessGateFacultyEffectInfo _0024ULc(TearlessGateMonsterType _1)
	{
		IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> enumerable = ((_1 != TearlessGateMonsterType.TearlessGateMonsterType_Boss && _1 != TearlessGateMonsterType.TearlessGateMonsterType_Elite) ? _0024AOe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_SkipNormalMonster) : _0024AOe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_SkipBossMonster));
		int num = 0;
		ConfigDataTearlessGateFacultyEffectInfo result = null;
		foreach (ConfigDataTearlessGateFacultyEffectInfo item in enumerable)
		{
			if (item.P1 > num)
			{
				num = item.P1;
				result = item;
			}
		}
		return result;
	}

	protected void _0024vLc(Grid2D _1)
	{
		if (_0024ZBe(_1) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			_0024EOe(tearlessGateBattleGridInfo);
		}
	}

	protected virtual void _0024EOe(TearlessGateBattleGridInfo _1)
	{
		_0024FOe(_1);
		_0024Uoe(TearlessGateStageType.TearlessGateStageType_MonsterDeadAfter);
	}

	protected void _0024VLc(List<Grid2D> _1)
	{
		List<TearlessGateBattleGridInfo> list = null;
		foreach (Grid2D item in _1)
		{
			if (_0024ZBe(item) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo && !tearlessGateBattleGridInfo._0024aMb())
			{
				if (list == null)
				{
					list = new List<TearlessGateBattleGridInfo>();
				}
				list.Add(tearlessGateBattleGridInfo);
			}
		}
		if (list != null)
		{
			_0024fOe(list);
		}
	}

	public virtual void _0024fOe(List<TearlessGateBattleGridInfo> _1)
	{
		bool flag = false;
		foreach (TearlessGateBattleGridInfo item in _1)
		{
			if (item._0024BMb() && !item._0024aMb())
			{
				flag = true;
				_0024FOe(item);
			}
		}
		if (flag)
		{
			_0024Uoe(TearlessGateStageType.TearlessGateStageType_MonsterDeadAfter);
		}
	}

	protected virtual void _0024FOe(TearlessGateBattleGridInfo _1)
	{
		_0024Dlc();
	}

	public void _0024gOe(List<Grid2D> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		TearlessGateDamageUnitResultInfo _2 = new TearlessGateDamageUnitResultInfo();
		foreach (Grid2D item in _1)
		{
			_0024WLc(item, ref _2);
		}
		_0024ZNe(_2);
		_0024VLc(_1);
	}

	protected void _0024wLc(Grid2D _1)
	{
		TearlessGateDamageUnitResultInfo _2 = new TearlessGateDamageUnitResultInfo();
		_0024WLc(_1, ref _2);
		_0024ZNe(_2);
		_0024vLc(_1);
	}

	private void _0024WLc(Grid2D _1, ref TearlessGateDamageUnitResultInfo _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024dOe(_1);
		if (tearlessGateMonster != null && !tearlessGateMonster._0024Cnc() && !tearlessGateMonster._0024Bnc()._0024aMb())
		{
			TearlessGateDamageViewInfo item = TearlessGateHelper._0024LMb(_0024olc(tearlessGateMonster._0024Bnc().Hp, 0, _1), tearlessGateMonster._0024Bnc());
			_1.DamageViewInfos.Add(item);
		}
	}

	protected bool _0024xLc(Grid2D _1, out int _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024dOe(_1);
		if (tearlessGateMonster == null)
		{
			_1 = 12733;
			return false;
		}
		return _0024XLc(tearlessGateMonster, out _1);
	}

	protected bool _0024XLc(TearlessGateMonster _1, out int _1)
	{
		if (!_0024yLc(_1))
		{
			_1 = 12734;
			return false;
		}
		List<TearlessGateMonster> list = _0024YLc();
		if (list != null && !list.Contains(_1))
		{
			_1 = 12735;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024GOe(Grid2D _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024dOe(_1);
		if (tearlessGateMonster == null)
		{
			return false;
		}
		return _0024yLc(tearlessGateMonster);
	}

	protected bool _0024yLc(TearlessGateMonster _1)
	{
		return _1._0024inc();
	}

	protected List<TearlessGateMonster> _0024YLc()
	{
		List<TearlessGateMonster> list = null;
		foreach (KeyValuePair<Grid2D, TearlessGateMonster> item in _0024sLc())
		{
			TearlessGateMonster value = item.Value;
			if (!value._0024Cnc() && _0024yLc(value) && value._0024gnc(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Mock))
			{
				if (list == null)
				{
					list = new List<TearlessGateMonster>();
				}
				list.Add(value);
			}
		}
		return list;
	}

	protected void _0024zLc(Grid2D _1)
	{
		if (_0024dOe(_1) == null)
		{
			return;
		}
		foreach (KeyValuePair<Grid2D, TearlessGateMonster> item in _0024sLc())
		{
			if (!Grid2D._0024bfb(item.Value._0024Bnc().Pos, _1))
			{
				item.Value._0024Hnc(_1);
			}
		}
	}

	public void _0024hOe(Grid2D _1, int _1)
	{
		_0024aPb._0024zjE(_1, _1);
	}

	public void _0024HOe(Grid2D _1, int _1)
	{
		_0024aPb._0024ZjE(_1, _1);
	}

	private void _0024ZLc()
	{
		TearlessGateGridInfo[,] array = _0024aPb._0024IjE();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				TearlessGateMonster value = null;
				if (!m_monsters.TryGetValue(tearlessGateGridInfo.Pos, out value) || value._0024Bnc() != tearlessGateBattleGridInfo)
				{
					_0024RLc(tearlessGateBattleGridInfo);
				}
			}
		}
	}

	protected void _0024amc()
	{
		m_propertiesCalculaterPool = PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true);
		m_propertiesCalculater = m_propertiesCalculaterPool._0024ppC() as PropertiesCalculater;
	}

	protected void _0024Amc(IPropertiesProvider _1)
	{
		m_propertiesCalculater._0024Lw(_1);
	}

	protected void _0024bmc(IPropertiesProvider _1)
	{
		m_propertiesCalculater._0024mw(_1);
	}

	public Fix64 _0024iOe(PropertiesId _1)
	{
		return m_propertiesCalculater._0024qFC(_1);
	}

	public IPropertiesCalculaterPool _0024IOe()
	{
		return m_propertiesCalculaterPool;
	}
}
