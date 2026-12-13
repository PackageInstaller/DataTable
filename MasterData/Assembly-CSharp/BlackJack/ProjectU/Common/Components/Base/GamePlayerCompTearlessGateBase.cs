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

	private IGamePlayerCompFaBaoBase _0024yMb;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	private IGamePlayerCompConditionBase _0024YMb;

	private IGamePlayerCompProgressRewardBase _0024zMb;

	protected IOperateLog m_operateLog;

	protected Random m_random;

	private ITearlessGateDataContainerBase _0024ZMb;

	private bool _0024anb;

	protected TearlessGateOptContext m_context = new TearlessGateOptContext();

	protected List<ProTearlessGateCommonResultInfo> m_pbResultInfoList = new List<ProTearlessGateCommonResultInfo>();

	protected static int[] AdjacentDirsX = new int[4] { 0, 1, 0, -1 };

	protected static int[] AdjacentDirsY = new int[4] { 1, 0, -1, 0 };

	protected static int[] SurroundDirsX = new int[8] { -1, -1, -1, 0, 0, 1, 1, 1 };

	protected static int[] SurroundDirsY = new int[8] { -1, 0, 1, -1, 1, -1, 0, 1 };

	private static readonly List<GameEventIdDefine> _0024Anb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.FaBaoLevelUp,
		GameEventIdDefine.CompleteMission
	};

	private TearlessGatePropertiesProviderBufs _0024bnb;

	protected List<ITearlessGateBuf> m_bufs = new List<ITearlessGateBuf>();

	protected List<ITearlessGateBuf> m_curLevelBufs = new List<ITearlessGateBuf>();

	private List<ITearlessGateBuf> _0024Bnb = new List<ITearlessGateBuf>(0);

	public Dictionary<int, TearlessGateDamage> m_dicDamage = new Dictionary<int, TearlessGateDamage>();

	private ListPool<TearlessGateGridInfo> _0024cnb = new ListPool<TearlessGateGridInfo>();

	private Dictionary<int, ITearlessGateBuf> _0024Cnb = new Dictionary<int, ITearlessGateBuf>();

	private Dictionary<int, List<ITearlessGateBuf>> _0024dnb = new Dictionary<int, List<ITearlessGateBuf>>();

	private Dictionary<int, ITearlessGateBuf> _0024Dnb = new Dictionary<int, ITearlessGateBuf>();

	private int _0024enb;

	private bool _0024Enb = true;

	private List<int> _0024fnb = new List<int>();

	private bool _0024Fnb = true;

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
		IGamePlayerCompOwner gamePlayerCompOwner = _0024kPB();
		_0024ZMb = gamePlayerCompOwner._0024ZLd();
		m_compBasicCtxBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compBagBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compFuncOpenBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024yMb = gamePlayerCompOwner._0024ikD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compMissionBase = gamePlayerCompOwner._0024ikD<IGamePlayerCompMissionBase>("Mission");
		_0024YMb = gamePlayerCompOwner._0024ikD<IGamePlayerCompConditionBase>("Condition");
		_0024zMb = gamePlayerCompOwner._0024ikD<IGamePlayerCompProgressRewardBase>("ProgressReward");
		m_random = m_compBasicCtxBase._0024yDD();
		m_operateLog = gamePlayerCompOwner._0024jkD().GetOperateLog();
		if (!_0024anb)
		{
			_0024AJc();
			_0024EIc();
			_0024Pic();
			_0024NIc();
		}
		m_compEventPipeBase._0024ZMD(this);
		_0024yMb.EventOnFaBaoCompInitEnd += () =>
		{
			if (!_0024XIc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
			{
				return;
			}
			foreach (int item in _0024vIc())
			{
				int  = 0;
				if (_0024yMb._0024xnD(item, out ))
				{
					_0024xIc(item, );
				}
			}
		};
		m_compBagBase._0024dCD((BagItem bagItem) =>
		{
			if (_0024ZMb._0024KcE() != null && bagItem.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
			{
				bool flag = _0024ZMb._0024RCE().Contains(bagItem.m_itemId);
				_0024ZMb._0024sCE(bagItem.m_itemId);
				if (!flag)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add(bagItem.m_itemId.ToString(), 1.ToString());
					int num = ((_0024ZMb._0024KcE() != null) ? _0024ZMb._0024KcE().GameConfId : 0);
					m_operateLog.OutputTearlessGateEventOperateLog(num, _0024ZMb._0024qcE(), "HandbookCollect", 0, 0, dictionary, 0, null);
				}
			}
		}, ItemType.ItemType_TearlessGateSecret, 0);
		_0024zMb._0024Kee(ProgressRewardType.ProgressRewardType_TearlessGateFaBaoFacultyTotalLevel, delegate
		{
			return _0024tWD();
		});
		_0024anb = true;
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		m_compBasicCtxBase.EventOnWeekRefresh += () =>
		{
			int num = _0024nWD();
			if (num > 0)
			{
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint);
				m_compBagBase._0024ocD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_TearlessGate);
			}
			_0024ZMb._0024xcE();
			_0024ZMb._0024VcE(0);
		};
		m_compBagBase._0024dCD((BagItem bagItem) =>
		{
			if (_0024ZMb._0024KcE() != null && bagItem.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
			{
				for (int i = 0; i < bagItem.m_count; i++)
				{
					TearlessItem tearlessItem = _0024kjc(bagItem.m_itemId);
					if (tearlessItem == null)
					{
						break;
					}
					_0024IIc(tearlessItem._0024kie());
				}
				_0024ZMb._0024JCE(TearlessGateStatType.AddItem, bagItem.m_itemId, bagItem.m_count);
			}
		}, ItemType.ItemType_TearlessGateSecret, 0);
		m_compBagBase._0024dCD((BagItem bagItem) =>
		{
			if (_0024ZMb._0024KcE() != null && bagItem.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
			{
				for (int i = 0; i < bagItem.m_count; i++)
				{
					TearlessItem tearlessItem = _0024kjc(bagItem.m_itemId);
					if (tearlessItem == null)
					{
						break;
					}
					_0024IIc(tearlessItem._0024kie());
				}
				_0024ZMb._0024JCE(TearlessGateStatType.AddItem, bagItem.m_itemId, bagItem.m_count);
			}
		}, ItemType.ItemType_Item, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint));
		return true;
	}

	protected void _0024Pic(bool _1 = true)
	{
		if (_0024ZMb._0024KcE() != null)
		{
			_0024fIc();
			_0024Ajc();
			_0024PIc();
			_0024jjc();
			if (_1)
			{
				_0024qjc();
			}
		}
	}

	protected void _0024qic()
	{
		_0024Jjc();
		_0024RIc();
		_0024FIc();
		_0024rjc();
	}

	protected virtual void _0024lHe()
	{
		int num = _0024nWD();
		if (num > 0)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint);
			m_compBagBase._0024ocD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_TearlessGate);
		}
		_0024ZMb._0024xcE();
		_0024ZMb._0024VcE(0);
	}

	public TearlessGateGridInfo _0024iWD(Grid2D _1)
	{
		return _0024ZMb._0024ACE(_1);
	}

	public bool _0024IWD(int _1, List<int> _1, out int _1)
	{
		if (_0024ZMb._0024KcE() != null)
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
		if (!_0024YMb._0024kkD(configDataTearlessGateGameInfo.UnlockCondList, out _1))
		{
			return false;
		}
		if (!m_compBasicCtxBase._0024bDD(TearlessGateHelper._0024AMb(_1, _0024ZMb._0024vcE())))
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

	public bool _0024jWD(out int _1)
	{
		if (_0024ZMb._0024KcE() == null)
		{
			_1 = 12709;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024JWD(Grid2D _1, out int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZMb._0024ACE(_1);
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
		_0024vic(tearlessGateGridInfo.Pos, (TearlessGateGridInfo tearlessGateGridInfo2) =>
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

	public bool _0024kWD(Grid2D _1, int _1, int _1, out int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZMb._0024ACE(_1);
		if (tearlessGateGridInfo == null || !TearlessGateHelper._0024cMb(tearlessGateGridInfo.GridType))
		{
			_1 = 12701;
			return false;
		}
		if (tearlessGateGridInfo.EventId != _1)
		{
			_1 = 12701;
			return false;
		}
		if (tearlessGateGridInfo.GridType == TearlessGateGridType.Battle && !(tearlessGateGridInfo as TearlessGateBattleGridInfo)._0024wmb())
		{
			if (tearlessGateGridInfo.GridState != TearlessGateGridState.WaitForComplete)
			{
				_1 = 12722;
				return false;
			}
		}
		else if (tearlessGateGridInfo.GridType == TearlessGateGridType.Choose)
		{
			if (!_0024xic(tearlessGateGridInfo, _1, _1, out _1))
			{
				return false;
			}
		}
		else if (tearlessGateGridInfo.GridState != TearlessGateGridState.Reveal)
		{
			_1 = 12722;
			return false;
		}
		if (!_0024Wic(_1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024KWD(Grid2D _1, List<int> _1, int _1, out int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZMb._0024ACE(_1);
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
		TearlessGateGameInfo tearlessGateGameInfo = _0024ZMb._0024KcE();
		ConfigDataTearlessGateFatigueRuleInfo tearlessGateFatigueRuleInfo = ConfigDataLoader.Instance.GetTearlessGateFatigueRuleInfo(tearlessGateGameInfo.GameConfId, _0024ZMb._0024TcE());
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
			TearlessGateMonster tearlessGateMonster = _0024rie(_1);
			if (tearlessGateMonster == null || tearlessGateMonster._0024dKc())
			{
				_1 = 12712;
				return false;
			}
			if (tearlessGateMonster._0024GKc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanBattle))
			{
				_1 = 12716;
				return false;
			}
			if (_1 != null && _1.Count > 0)
			{
				if (_0024ojc())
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
					if (!m_compBagBase._0024ycD(configDataItemInfo.ItemType, item, 1))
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
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024lWD(out int _1)
	{
		List<ConfigDataTearlessGateWeeklyRewardRuleInfo> tearlessGateWeeklyRewardRuleInfos = ConfigDataLoader.Instance.GetTearlessGateWeeklyRewardRuleInfos();
		if (tearlessGateWeeklyRewardRuleInfos == null)
		{
			_1 = 12707;
			return false;
		}
		int num = _0024nWD();
		List<int> list = new List<int>();
		foreach (ConfigDataTearlessGateWeeklyRewardRuleInfo item in tearlessGateWeeklyRewardRuleInfos)
		{
			if (num >= item.MinScore && !_0024ZMb._0024wcE().Contains(item.Index))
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

	public bool _0024LWD(Grid2D _1, out int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZMb._0024ACE(_1);
		if (tearlessGateGridInfo == null || tearlessGateGridInfo.GridType != TearlessGateGridType.EnterHiddenLevel)
		{
			_1 = 12701;
			return false;
		}
		if (_0024ZMb._0024OcE() >= 16)
		{
			_1 = 12708;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024mWD(Grid2D _1, out int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZMb._0024ACE(_1);
		if (tearlessGateGridInfo == null || tearlessGateGridInfo.GridType != TearlessGateGridType.ExitHiddenLevel)
		{
			_1 = 12701;
			return false;
		}
		if (_0024ZMb._0024OcE() <= 0)
		{
			_1 = 12708;
			return false;
		}
		_1 = 0;
		return true;
	}

	public HashSet<int> _0024MWD()
	{
		return _0024ZMb._0024scE();
	}

	public int _0024nWD()
	{
		return m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_Item, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint))?.m_count ?? 0;
	}

	public bool _0024oWD(Grid2D _1, int _1, int _1, out TearlessGateStoreItem _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZMb._0024ACE(_1);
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
		if (m_compBagBase._0024tcD())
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
		int num = _0024NWD();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			if (!m_compBagBase._0024ycD(needItem.ItemType, needItem.ItemId, count * _1))
			{
				_1 = 5603;
				return false;
			}
		}
		return true;
	}

	public bool _0024OWD(out int _1)
	{
		_1 = 0;
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024ZMb._0024FCE();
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

	public bool _0024pWD(out int _1)
	{
		_1 = 0;
		int _2 = 0;
		if (!_0024OWD(out _2))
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
			if (!m_compBagBase._0024ycD(configDataItemInfo.ItemType, configDataConfigableConstInt, _2))
			{
				_1 = 12760;
				return false;
			}
		}
		return true;
	}

	public bool _0024PWD(int _1, int _1, out TearlessGateStoreItem _1, out int _1)
	{
		_1 = 0;
		_1 = null;
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024ZMb._0024FCE();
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
		if (m_compBagBase._0024tcD())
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
		int num = _0024NWD();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			if (!m_compBagBase._0024ycD(needItem.ItemType, needItem.ItemId, count * _1))
			{
				_1 = 12757;
				return false;
			}
		}
		return true;
	}

	public int _0024NWD()
	{
		return _0024cjc();
	}

	public void _0024Qic()
	{
		m_pbResultInfoList.Clear();
	}

	public void _0024LHe()
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024ZMb._0024KcE();
		if (tearlessGateGameInfo == null)
		{
			return;
		}
		int num = _0024BIc(tearlessGateGameInfo.GameConfId, 0);
		_0024ZMb._0024UcE(-num);
		int num2 = m_compBattleBase._0024Gfd(1);
		int num3 = m_compBattleBase._0024Gfd(2);
		int num4 = m_compBattleBase._0024Gfd(3);
		int num5 = m_compBattleBase._0024Gfd(4);
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZMb._0024ACE(new Grid2D(num2, num3));
		if (tearlessGateGridInfo != null)
		{
			ConfigDataTearlessGateBattleEventInfo configDataTearlessGateBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(num5);
			if (configDataTearlessGateBattleEventInfo != null)
			{
				int num6 = _0024ZMb._0024qcE();
				bool flag = configDataTearlessGateBattleEventInfo.MonsterType == TearlessGateMonsterType.TearlessGateMonsterType_Elite || configDataTearlessGateBattleEventInfo.MonsterType == TearlessGateMonsterType.TearlessGateMonsterType_Boss;
				TearlessGateEventType tearlessGateEventType = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(tearlessGateGridInfo.EventId)?.EventType ?? TearlessGateEventType.TearlessGateEventType_Invalid;
				m_operateLog.OutputTearlessGateBattleOperateLog(tearlessGateGameInfo.GameConfId, num6, tearlessGateEventType, tearlessGateGridInfo.EventId, num4, flag, null, null, _1: false, 0, -num, null);
			}
		}
	}

	public Dictionary<int, int> _0024mHe(Grid2D _1, int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (!(_0024ZMb._0024ACE(_1) is TearlessGateBattleGridInfo { MaxHp: not 0 } tearlessGateBattleGridInfo))
		{
			return dictionary;
		}
		TearlessGateGameInfo tearlessGateGameInfo = _0024ZMb._0024KcE();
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
			if (BattleCampHelper._0024zDb((BattleTeamType)charActorSetup.TeamType) == BattleCamp.Defend)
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
						if (BattleCampHelper._0024zDb((BattleTeamType)configDataBattleSceneActionInfo.Param1.get_Item(i)) != BattleCamp.Defend || configDataBattleSceneActionInfo.Param10.Count <= i)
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

	public void _0024MHe(Grid2D _1, List<int> _1, List<int> _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024ZMb._0024KcE();
		if (tearlessGateGameInfo != null)
		{
			ConfigDataTearlessGateFatigueRuleInfo tearlessGateFatigueRuleInfo = ConfigDataLoader.Instance.GetTearlessGateFatigueRuleInfo(tearlessGateGameInfo.GameConfId, _0024ZMb._0024TcE());
			if (tearlessGateFatigueRuleInfo != null && tearlessGateFatigueRuleInfo.BattleAssistId > 0)
			{
				_1.Add(tearlessGateFatigueRuleInfo.BattleAssistId);
			}
			_0024mjc(_0024ZMb._0024ycE(), TearlessGateItemType.TearlessGateItemType_BattleActive, ref _1, ref _1);
			IEnumerable<BagItem> enumerable = m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_TearlessGateSecret);
			_0024Mjc(enumerable, TearlessGateItemType.TearlessGateItemType_BattlePassive, ref _1, ref _1);
			_0024ric(_1, ref _1, ref _1);
			_0024zIc(ref _1, ref _1);
		}
	}

	public int _0024nHe()
	{
		int num = 0;
		TearlessGateGridInfo[,] array = _0024ZMb._0024aCE();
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

	private void _0024ric(Grid2D _1, ref List<int> _1, ref List<int> _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024rie(_1);
		if (tearlessGateMonster == null)
		{
			return;
		}
		foreach (TearlessGateMonster value in _0024Sjc().Values)
		{
			if (value._0024cKc().GridState != TearlessGateGridState.Reveal || value._0024dKc())
			{
				continue;
			}
			List<TearlessGateBufMonsterBattleAssist> list = value._0024eKc<TearlessGateBufMonsterBattleAssist>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_BattleAssist);
			if (list == null)
			{
				continue;
			}
			foreach (TearlessGateBufMonsterBattleAssist item in list)
			{
				if (item._0024hkc(tearlessGateMonster))
				{
					_1.Add(item._0024Hkc());
				}
			}
		}
	}

	protected bool _0024Ric(TearlessGateGridType _1, Grid2D? _1 = null)
	{
		return _0024sic((TearlessGateGridInfo tearlessGateGridInfo) =>
		{
			if (tearlessGateGridInfo != null && tearlessGateGridInfo.GridType == _1)
			{
				if (_1.HasValue)
				{
					Grid2D? grid2D = _1;
					Grid2D pos = tearlessGateGridInfo.Pos;
					if (grid2D.HasValue && (!grid2D.HasValue || Grid2D._0024ZEb(grid2D.GetValueOrDefault(), pos)))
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

	protected bool _0024sic(Func<TearlessGateGridInfo, bool> _1)
	{
		TearlessGateGridInfo[,] array = _0024oie();
		foreach (TearlessGateGridInfo arg in array)
		{
			if (!_1(arg))
			{
				return false;
			}
		}
		return true;
	}

	protected int _0024Sic(Func<TearlessGateGridInfo, bool> _1)
	{
		int num = 0;
		TearlessGateGridInfo[,] array = _0024oie();
		foreach (TearlessGateGridInfo arg in array)
		{
			if (_1(arg))
			{
				num++;
			}
		}
		return num;
	}

	protected bool _0024tic(Func<TearlessGateGridInfo, bool> _1)
	{
		TearlessGateGridInfo[,] array = _0024oie();
		foreach (TearlessGateGridInfo arg in array)
		{
			if (_1(arg))
			{
				return true;
			}
		}
		return false;
	}

	protected IEnumerable<TearlessGateGridInfo> _0024Tic(Grid2D _1, int _1)
	{
		ConfigDataTearlessGateGridFilterInfo configDataTearlessGateGridFilterInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGridFilterInfo(_1);
		if (configDataTearlessGateGridFilterInfo == null)
		{
			yield break;
		}
		TearlessGateGridInfo[,] array = _0024oie();
		if (array.Length == 0)
		{
			yield break;
		}
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZMb._0024ACE(_1);
		if (tearlessGateGridInfo == null && (configDataTearlessGateGridFilterInfo.FilterType == TearlessGateGridFilterType.TearlessGateGridFilterType_Target || configDataTearlessGateGridFilterInfo.FilterType == TearlessGateGridFilterType.TearlessGateGridFilterType_TargetAdjacent || configDataTearlessGateGridFilterInfo.FilterType == TearlessGateGridFilterType.TearlessGateGridFilterType_TargetSurround))
		{
			_0024MPB("GetGridInfos pos=null filterId=" + _1);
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
			foreach (TearlessGateGridInfo item in _0024uic(_1))
			{
				yield return item;
			}
			break;
		case TearlessGateGridFilterType.TearlessGateGridFilterType_TargetSurround:
		{
			for (int i = 0; i < SurroundDirsX.Length; i++)
			{
				TearlessGateGridInfo tearlessGateGridInfo2 = _0024ZMb._0024ACE(new Grid2D(_1.X + SurroundDirsX[i], _1.Y + SurroundDirsY[i]));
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
				_0024MPB("GetGridInfos pos=null filterId=" + _1);
				break;
			}
			ListUsePool<TearlessGateGridInfo> listUsePool = SkillFormHelper._0024By(this, tearlessGateGridInfo, p);
			foreach (TearlessGateGridInfo item2 in listUsePool)
			{
				yield return item2;
			}
			listUsePool._0024Hf();
			break;
		}
		}
	}

	protected IEnumerable<TearlessGateGridInfo> _0024uic(Grid2D _1)
	{
		if (_0024oie().Length == 0)
		{
			yield break;
		}
		for (int i = 0; i < AdjacentDirsX.Length; i++)
		{
			TearlessGateGridInfo tearlessGateGridInfo = _0024ZMb._0024ACE(new Grid2D(_1.X + AdjacentDirsX[i], _1.Y + AdjacentDirsY[i]));
			if (tearlessGateGridInfo != null)
			{
				yield return tearlessGateGridInfo;
			}
		}
	}

	protected void _0024Uic(Action<TearlessGateGridInfo> _1)
	{
		TearlessGateGridInfo[,] array = _0024oie();
		foreach (TearlessGateGridInfo obj in array)
		{
			_1(obj);
		}
	}

	protected void _0024vic(Grid2D _1, Action<TearlessGateGridInfo> _1)
	{
		foreach (TearlessGateGridInfo item in _0024uic(_1))
		{
			_1(item);
		}
	}

	protected bool _0024Vic(List<TearlessGateCondInfo> _1, out int _1)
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
				if (_0024ZMb._0024LCE(TearlessGateStatType.CompleteEvent, item.P1) < item.P2)
				{
					_1 = 12720;
					return false;
				}
				break;
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEventWithType:
			{
				TearlessGateGameInfo tearlessGateGameInfo = _0024ZMb._0024KcE();
				if (tearlessGateGameInfo == null || tearlessGateGameInfo.StatInfo == null)
				{
					_1 = 12720;
					return false;
				}
				int num = 0;
				foreach (KeyValuePair<int, int> item2 in _0024ZMb._0024mCE(TearlessGateStatType.CompleteEvent))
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
				if (_0024ZMb._0024LCE(TearlessGateStatType.CompleteEvent, item.P1) > item.P2)
				{
					_1 = 12720;
					return false;
				}
				break;
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEventCurLevel:
				if (_0024ZMb._0024pCE(TearlessGateStatType.CompleteEventCurLevel, item.P1) < item.P2)
				{
					_1 = 12720;
					return false;
				}
				break;
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEventWithTypeCurLevel:
			{
				TearlessGateGameInfo tearlessGateGameInfo3 = _0024ZMb._0024KcE();
				if (tearlessGateGameInfo3 == null || tearlessGateGameInfo3.StatInfo == null)
				{
					_1 = 12709;
					return false;
				}
				int num4 = 0;
				foreach (KeyValuePair<int, int> item3 in _0024ZMb._0024PCE(TearlessGateStatType.CompleteEventCurLevel))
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
				TearlessGateGameInfo tearlessGateGameInfo2 = _0024ZMb._0024KcE();
				if (tearlessGateGameInfo2 == null || tearlessGateGameInfo2.StatInfo == null)
				{
					_1 = 12709;
					return false;
				}
				int num3 = _0024ZMb._0024LCE(TearlessGateStatType.ServerOnlyPlaceEvent, item.P1);
				if ((item.P2 == 1 && num3 <= item.P3) || (item.P2 == 2 && num3 >= item.P3) || item.P2 == 3)
				{
					_1 = 12755;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_CompleteAllEventWithTypeCurGrids:
			{
				TearlessGateGridType tearlessGateGridType = TearlessGateHelper._0024hMb((TearlessGateEventType)item.P1);
				TearlessGateGridInfo[,] array = _0024ZMb._0024aCE();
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
				BagItem bagItem = m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_TearlessGateSecret, item.P1);
				if (bagItem != null)
				{
					num2 = bagItem.m_count;
				}
				if (!_0024wic(item.P2, num2, item.P3))
				{
					_1 = 3002;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_FabaoLevel:
			{
				int _2 = 0;
				_0024yMb._0024xnD(item.P1, out _2);
				if (!_0024wic(item.P2, _2, item.P3))
				{
					_1 = 12723;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_CarryFabao:
			{
				List<int> list = _0024ZMb._0024VCE();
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
				if (m_compMissionBase._0024ZRD(item.P1) != flag)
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

	protected bool _0024wic(int _1, int _1, int _1)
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

	protected bool _0024Wic(int _1, int _1, out int _1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1);
		if (configDataTearlessGateEventInfo == null)
		{
			_1 = 12707;
			return false;
		}
		if (!_0024Vic(configDataTearlessGateEventInfo.CompleteCondInfoList, out _1))
		{
			return false;
		}
		switch (configDataTearlessGateEventInfo.EventType)
		{
		case TearlessGateEventType.TearlessGateEventType_Drop:
			if (m_compBagBase._0024tcD())
			{
				_1 = 3001;
				return false;
			}
			break;
		case TearlessGateEventType.TearlessGateEventType_Cost:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTearlessGateEventInfo.Param1);
			if (!m_compBagBase._0024ycD(configDataItemInfo.ItemType, configDataTearlessGateEventInfo.Param1, configDataTearlessGateEventInfo.Param2))
			{
				_1 = 12711;
				return false;
			}
			break;
		}
		case TearlessGateEventType.TearlessGateEventType_ChangeFatigue:
			if (configDataTearlessGateEventInfo.Param1 < 0 && _0024ZMb._0024TcE() + configDataTearlessGateEventInfo.Param1 < 0)
			{
				_1 = 12762;
				return false;
			}
			break;
		case TearlessGateEventType.TearlessGateEventType_ChangeFabaoEnergy:
			if (configDataTearlessGateEventInfo.Param1 < 0 && _0024ZMb._0024wCE() + configDataTearlessGateEventInfo.Param1 < 0)
			{
				_1 = 12763;
				return false;
			}
			break;
		case TearlessGateEventType.TearlessGateEventType_ChangeItemRarity:
		{
			ConfigDataTearlessGateChangeItemRarityPoolInfo changeItemRarityPoolInfo = configDataTearlessGateEventInfo.ChangeItemRarityPoolInfo;
			HashSet<int> hashSet = new HashSet<int>(from bagItem in m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_TearlessGateSecret)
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

	protected bool _0024xic(TearlessGateGridInfo _1, int _1, int _1, out int _1)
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
			if (!_0024Wic(configDataTearlessGateChooseEventEffectInfo.P1, int.MinValue, out _1))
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
			if (!_0024Wic(configDataTearlessGateChooseEventEffectInfo.P1, int.MinValue, out _1))
			{
				return false;
			}
			break;
		}
		}
		_1 = 0;
		return true;
	}

	protected void _0024Xic(TearlessGateGameInfo _1)
	{
		_0024ZMb._0024LcE(_1);
		_0024Pic(_1: false);
		int num = TearlessGateHelper._0024AMb(_1.GameConfId, _0024ZMb._0024vcE());
		if (num > 0)
		{
			m_compBasicCtxBase._0024deD(-num, GameFunctionType.GameFunctionType_JiuruTower, _1: false, _1.GameConfId.ToString());
		}
		_0024ZMb._0024VcE(_0024ZMb._0024vcE() + 1);
	}

	protected void _0024yic()
	{
		int num = ((_0024ZMb._0024McE() == null) ? _0024ZMb._0024qcE() : (_0024ZMb._0024qcE() - 1));
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.TearlessGateCompleteGame, _0024ZMb._0024lcE(), num));
		_0024ZMb._0024LcE(null);
		_0024qic();
	}

	protected void _0024Yic(Grid2D _1, List<int> _1, int _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZMb._0024ACE(_1);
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
			_0024ZMb._0024CCE(_1, _1);
		}
		m_compBattleBase._0024Hfd(BattleType.BattleType_TearlessGate, tearlessGateGridInfo.EventId, _1.X, _1.Y, _1, iD, battleSceneId);
		_0024ZMb._0024XcE(_1);
		m_operateLog.OutputFightOperateLog(tearlessGateGridInfo.EventId, BattleType.BattleType_TearlessGate, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024zic(Grid2D _1, bool _1, int _1, List<int> _1, List<int> _1, List<int> _1)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024ZMb._0024ACE(_1);
		_0024ZMb._0024UcE(-_1);
		if (_1)
		{
			if (_1 != null)
			{
				foreach (int item in _1)
				{
					m_compBattleBase._0024Ufd(item);
				}
			}
			_0024ZMb._0024tcE(_1);
			if (_0024ZMb._0024ycE().Any())
			{
				foreach (int item2 in _0024ZMb._0024ycE())
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2);
					m_compBagBase._0024ocD(configDataItemInfo.ItemType, item2, 1, GameFunctionType.GameFunctionType_TearlessGate);
				}
				_0024ZMb._0024YcE();
			}
			_0024ZMb._0024cCE(_1, TearlessGateGridState.WaitForComplete);
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.TearlessGateVictory, _0024ZMb._0024lcE(), tearlessGateGridInfo.EventId));
		}
		m_compBattleBase._0024nfd();
	}

	protected void _0024Zic(List<int> _1)
	{
		foreach (int item in _1)
		{
			ConfigDataTearlessGateWeeklyRewardRuleInfo configDataTearlessGateWeeklyRewardRuleInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateWeeklyRewardRuleInfo(item);
			_0024ZMb._0024WcE(configDataTearlessGateWeeklyRewardRuleInfo.Index);
		}
	}

	protected void _0024aIc()
	{
		int num = _0024ZMb._0024OcE();
		int num2 = num - 1;
		_0024ujc(num, num2);
		_0024ZMb._0024pcE(num2);
	}

	protected void _0024AIc(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1) != null)
		{
			_0024ZMb._0024JCE(TearlessGateStatType.CompleteEvent, _1);
			_0024ZMb._0024nCE(TearlessGateStatType.CompleteEventCurLevel, _1);
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.TearlessGateCompleteEvent, _0024ZMb._0024lcE(), _1));
		}
	}

	public void _0024NHe(TearlessGateResultInfo _1)
	{
		if (_1 != null)
		{
			m_pbResultInfoList.Add(PBTransformer._0024GFB(_1));
		}
	}

	protected bool _0024bIc()
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024ZMb._0024KcE();
		if (tearlessGateGameInfo != null)
		{
			return tearlessGateGameInfo.LevelInfos.Count > tearlessGateGameInfo.CurLevelIndex + 1;
		}
		return false;
	}

	protected int _0024BIc(int _1, int _1)
	{
		int _2 = ConfigDataLoader.Instance.GetTearlessGateFatigueCost(_1, _1);
		List<TearlessGateBufBattleCostFatigueFix> list = _0024KIc<TearlessGateBufBattleCostFatigueFix>(TearlessGateBufFuncType.TearlessGateBufFuncType_BattleCostFatigueFix);
		if (list != null)
		{
			foreach (TearlessGateBufBattleCostFatigueFix item in list)
			{
				item._0024gkc(ref _2);
			}
		}
		return _2;
	}

	protected virtual void _0024oHe()
	{
	}

	protected virtual void _0024OHe()
	{
		_0024rjc();
		_0024pie();
		_0024lIc();
		_0024ZMb._0024qCE();
		m_compEventPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.TearlessGateCompleteLevel, _0024ZMb._0024lcE(), _0024ZMb._0024qcE(), 0, 0, 0, 0, _0024ZMb._0024VCE()));
	}

	protected void _0024cIc(Grid2D _1, int _1)
	{
		_0024DIc();
		m_context.SelectGrid = _1;
		m_context.UseItemId = _1;
	}

	protected void _0024CIc(Grid2D _1, int _1, int _1)
	{
		_0024DIc();
		m_context.UseFaBaoId = _1;
		m_context.SelectGrid = _1;
		m_context.UseItemId = _1;
	}

	protected void _0024dIc(Grid2D _1)
	{
		_0024DIc();
		m_context.SelectGrid = _1;
	}

	protected void _0024DIc()
	{
		m_context.SelectGrid = Grid2D.Null;
		m_context.UseItemId = 0;
		m_context.UseFaBaoId = 0;
		m_context.CurrDamageTarget = Grid2D.Null;
		m_context.CurrDamageId = 0;
		m_context.MonsterDeadCount = 0;
		m_context.Targets.Clear();
	}

	public void _0024pHe(int _1, List<TearlessGateBattleGridInfo> _1)
	{
		m_context.CurrDamageId = _1;
		m_context.Targets.Clear();
		m_context.Targets.AddRange(_1);
	}

	public void _0024PHe(int _1, Grid2D _1)
	{
		m_context.CurrDamageId = _1;
		m_context.CurrDamageTarget = _1;
	}

	public Grid2D _0024qHe()
	{
		if (Grid2D._0024afb(m_context.CurrDamageTarget, Grid2D.Null))
		{
			return m_context.CurrDamageTarget;
		}
		return m_context.SelectGrid;
	}

	public int _0024QHe()
	{
		return m_context.UseItemId;
	}

	protected void _0024eIc(int _1 = 1)
	{
		m_context.MonsterDeadCount += _1;
	}

	public TearlessGateOptContext _0024rHe()
	{
		return m_context;
	}

	public virtual void _0024RHe(int _1, int _1, int _1 = 1)
	{
	}

	public virtual bool _0024sHe()
	{
		return false;
	}

	public Random _0024SHe()
	{
		return m_compBasicCtxBase._0024yDD();
	}

	public int _0024tHe()
	{
		return _0024ZMb._0024qcE();
	}

	public virtual void _0024THe(Grid2D _1, int _1)
	{
	}

	public virtual TearlessGateGridInfo _0024uHe(int _1, List<Grid2D> _1)
	{
		return null;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CompleteMission:
			_0024ZIc(((GameEventDefault)_1).m_p1);
			break;
		case GameEventIdDefine.FaBaoLevelUp:
		{
			GameEventDefault gameEventDefault = _1 as GameEventDefault;
			_0024ajc(gameEventDefault.m_p1, gameEventDefault.m_p2);
			break;
		}
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024Anb;
	}

	public int _0024UHe(TearlessGateStatType _1)
	{
		return _0024ZMb._0024lCE(_1);
	}

	public int _0024vHe(TearlessGateStatType _1, int _1)
	{
		return _0024ZMb._0024LCE(_1, _1);
	}

	public int _0024VHe(TearlessGateStatType _1, int _1)
	{
		return _0024ZMb._0024pCE(_1, _1);
	}

	private void _0024wHe(string _1, params object[] _1)
	{
		_0024lPB(_1, _1);
	}

	void IGamePlayerTearlessGateEnv._0024pIe(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wHe
		this._0024wHe(_1, _1);
	}

	private void _0024WHe(string _1, params object[] _1)
	{
		_0024MPB(_1, _1);
	}

	void IGamePlayerTearlessGateEnv._0024PIe(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WHe
		this._0024WHe(_1, _1);
	}

	public void _0024xHe()
	{
		_0024ZMb._0024LcE(null);
		_0024ZMb._0024xcE();
		_0024ZMb._0024VcE(0);
		int num = _0024nWD();
		if (num > 0)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint);
			m_compBagBase._0024ocD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_TearlessGate);
		}
		_0024qic();
	}

	public void _0024XHe(int _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024ZMb._0024KcE();
		if (tearlessGateGameInfo != null)
		{
			_0024ZMb._0024ucE(Math.Min(tearlessGateGameInfo.MaxFatigueValue, Math.Max(0, _1)));
		}
	}

	public void _0024yHe(int _1)
	{
		if (_1 >= 0)
		{
			_0024ZMb._0024WCE(_1);
		}
	}

	public void _0024YHe(Grid2D _1, int _1)
	{
		_0024rie(_1)?._0024fKc(_1);
	}

	public void _0024zHe(Grid2D _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024rie(_1);
		if (tearlessGateMonster == null)
		{
			return;
		}
		_0024lPB("[TearlessGate][GM] Monster:{0} ------bufList------", _1.ToString());
		foreach (ITearlessGateBuf item in tearlessGateMonster._0024kie())
		{
			_0024lPB("[TearlessGate][GM] bufId:{0} FuncType:{1}", item._0024QIe(), item._0024rIe());
		}
	}

	public void _0024ZHe(int _1)
	{
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024Fkc(_1, this, this);
		if (tearlessGateBuf != null)
		{
			_0024iIc(tearlessGateBuf);
		}
	}

	public void _0024aie()
	{
		_0024lPB("[TearlessGate][GM] Player -----bufList------");
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			_0024lPB("[TearlessGate][GM] bufId:{0} FuncType:{1}", buf._0024QIe(), buf._0024rIe());
		}
	}

	public void _0024Aie()
	{
		_0024ZMb._0024ICE();
	}

	public void _0024bie(int _1, int _1)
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
			_0024ZMb._0024HCE(_1, _1);
		}
	}

	private IEnumerable<BattleType> _0024Bie()
	{
		return new List<BattleType> { BattleType.BattleType_TearlessGate };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024nFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bie
		return this._0024Bie();
	}

	private bool _0024cie(BattleType _1, out int _1)
	{
		if (_1 == BattleType.BattleType_TearlessGate)
		{
			_1 = 0;
			return true;
		}
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cie
		return this._0024cie(_1, out _1);
	}

	private IEnumerable<int> _0024Cie(BattleType _1)
	{
		return _0024MWD();
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cie
		return this._0024Cie(_1);
	}

	private BattleBase _0024die(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SinglePlayer(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $die
		return this._0024die(_1, _1);
	}

	private void _0024Die(BattleType _1)
	{
		_0024LHe();
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Die
		this._0024Die(_1);
	}

	private void _0024eie(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eie
		this._0024eie(_1, out _1);
	}

	private BattleCamp _0024Eie(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Eie
		return this._0024Eie(_1);
	}

	private bool _0024fie(BattleType _1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fie
		return this._0024fie(_1);
	}

	private bool _0024Fie(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fie
		return this._0024Fie(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024gie(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		int num = m_compBattleBase._0024Gfd(1);
		int num2 = m_compBattleBase._0024Gfd(2);
		int num3 = m_compBattleBase._0024Gfd(5);
		_1 = _0024mHe(new Grid2D(num, num2), num3);
		_0024lPB("GetHpInheritInfoActorIdDic ActorId2HpRemainPercent:{0}", _1.ToString('|'));
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gie
		this._0024gie(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Gie(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gie
		this._0024Gie(_1, ref _1, ref _1, _1);
	}

	private void _0024hie(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hie
		this._0024hie(_1, _1, ref _1, ref _1);
	}

	private void _0024Hie(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		int num = m_compBattleBase._0024Gfd(1);
		int num2 = m_compBattleBase._0024Gfd(2);
		_0024MHe(new Grid2D(num, num2), _1, _1);
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hie
		this._0024Hie(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024iie(BattleType _1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iie
		return this._0024iie(_1);
	}

	protected void _0024EIc()
	{
		_0024bnb = new TearlessGatePropertiesProviderBufs();
		_0024bnb._0024kKc(m_bufs);
		_0024bJc(_0024bnb);
	}

	protected void _0024fIc()
	{
		m_bufs.Clear();
	}

	protected void _0024FIc()
	{
		m_bufs.Clear();
	}

	public List<ITearlessGateBuf> _0024gIc(TearlessGateStageType _1)
	{
		List<ITearlessGateBuf> list = null;
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024RIe() == _1)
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
			return _0024Bnb;
		}
		return list;
	}

	public void _0024Iie(TearlessGateStageType _1)
	{
		_0024GIc(_1);
		_0024Ujc(_1);
	}

	public void _0024GIc(TearlessGateStageType _1)
	{
		List<ITearlessGateBuf> list = _0024gIc(_1);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_SilenceTargetOnStage);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerDamate);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnEnterLayer);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnStage);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnKillAllMonster);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnUsedActiveItem);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropByBuyItemCountOnStage);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropByBuyOpenGridCountOnStage);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropByItemGroupItemCount);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOrTriggerEventByFishCoinCountOnStage);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventOnStage);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByUseFaBaoCountOnStage);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByUseItemCountOnStage);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByBuyOpenGridCountOnStage);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_AttachLayerBufOnStage);
		_0024hIc(list, TearlessGateBufFuncType.TearlessGateBufFuncType_AttachBufToMonsterOnStage);
	}

	private bool _0024hIc(List<ITearlessGateBuf> _1, TearlessGateBufFuncType _1)
	{
		bool flag = false;
		List<ITearlessGateBufTriggerAble> list = new List<ITearlessGateBufTriggerAble>();
		foreach (ITearlessGateBuf item2 in _1)
		{
			if (item2._0024rIe() == _1 && item2 is ITearlessGateBufTriggerAble item)
			{
				list.Add(item);
			}
		}
		foreach (ITearlessGateBufTriggerAble item3 in list)
		{
			flag |= item3._0024Dje();
		}
		return flag;
	}

	public ITearlessGateBuf _0024HIc(int _1)
	{
		return m_bufs.Find((ITearlessGateBuf tearlessGateBuf) => tearlessGateBuf._0024QIe() == _1);
	}

	protected void _0024iIc(ITearlessGateBuf _1)
	{
		if (_1 != null && _0024HIc(_1._0024QIe()) == null)
		{
			m_bufs.Add(_1);
		}
	}

	protected void _0024IIc(IEnumerable<ITearlessGateBuf> _1)
	{
		foreach (ITearlessGateBuf item in _1)
		{
			_0024iIc(item);
		}
	}

	protected void _0024jIc(ITearlessGateBuf _1)
	{
		m_bufs.Remove(_1);
	}

	protected bool _0024JIc(TearlessGateBufFuncType _1)
	{
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024rIe() == _1 && buf._0024sIe())
			{
				return true;
			}
		}
		return false;
	}

	protected List<T> _0024kIc<T>(TearlessGateBufFuncType _1) where T : TearlessGateBufBase
	{
		List<T> list = null;
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024rIe() == _1 && buf._0024sIe())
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

	protected List<T> _0024KIc<T>(TearlessGateBufFuncType _1) where T : TearlessGateBufBase
	{
		List<T> list = null;
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024rIe() == _1 && buf._0024sIe())
			{
				if (list == null)
				{
					list = new List<T>();
				}
				list.Add(buf as T);
			}
		}
		foreach (TearlessGateMonster item in _0024Tjc())
		{
			List<T> list2 = item._0024eKc<T>(_1);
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

	public void _0024jie(int _1)
	{
		if (_0024HIc(_1) == null)
		{
			ITearlessGateBuf item = TearlessGateBufFactory._0024Fkc(_1, this, this);
			m_curLevelBufs.Add(item);
			m_bufs.Add(item);
			_0024ZMb._0024xCE(_1);
		}
	}

	protected void _0024lIc()
	{
		m_bufs.RemoveAll((ITearlessGateBuf item) => m_curLevelBufs.Contains(item));
		m_curLevelBufs.Clear();
	}

	public void _0024Jie(ITearlessGateBuf _1)
	{
	}

	public List<ITearlessGateBuf> _0024kie()
	{
		return m_bufs;
	}

	public Grid2D _0024Kie()
	{
		return _0024rHe().SelectGrid;
	}

	public bool _0024lie(List<int> _1, Grid2D _1)
	{
		if (_1.Count == 0)
		{
			return true;
		}
		bool flag = true;
		foreach (int item in _1)
		{
			flag &= _0024LIc(item, _1);
		}
		return flag;
	}

	public bool _0024LIc(int _1, Grid2D _1)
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
		Grid2D grid2D = _0024mIc(configDataTearlessGateCondInfo, _1);
		TearlessGateBattleGridInfo tearlessGateBattleGridInfo = _0024iWD(grid2D) as TearlessGateBattleGridInfo;
		switch (configDataTearlessGateCondInfo.CondType)
		{
		case TearlessGateCondType.TearlessGateCondType_MonsterDead:
			if (tearlessGateBattleGridInfo != null && tearlessGateBattleGridInfo._0024ymb())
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
			int num2 = tearlessGateBattleGridInfo._0024Ymb();
			return _0024MIc(configDataTearlessGateCondInfo, num2);
		}
		case TearlessGateCondType.TearlessGateCondType_MonsterSignCompare:
		{
			if (tearlessGateBattleGridInfo == null)
			{
				return false;
			}
			int actSign = (int)tearlessGateBattleGridInfo._0024aMb().ActSign;
			return _0024MIc(configDataTearlessGateCondInfo, actSign);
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
			return _0024MIc(configDataTearlessGateCondInfo, m_context.MonsterDeadCount);
		case TearlessGateCondType.TearlessGateCondType_MonsterCountCompare:
		{
			int num3 = _0024nIc(configDataTearlessGateCondInfo.P1, configDataTearlessGateCondInfo.P2);
			return _0024MIc(configDataTearlessGateCondInfo, num3);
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
			return _0024MIc(configDataTearlessGateCondInfo, (int)configDataTearlessGateItemInfo.ItemType);
		}
		case TearlessGateCondType.TearlessGateCondType_ExistSignRestrained:
		{
			if (tearlessGateBattleGridInfo == null)
			{
				return false;
			}
			ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(m_context.CurrDamageId);
			ActorSign actSign2 = tearlessGateBattleGridInfo._0024aMb().ActSign;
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
			return _0024MIc(configDataTearlessGateCondInfo, (int)tearlessGateBattleGridInfo._0024aMb().MonsterType);
		case TearlessGateCondType.TearlessGateCondType_FishCoinCount:
		{
			int num = _0024Qie();
			return _0024MIc(configDataTearlessGateCondInfo, num);
		}
		default:
			_0024MPB("GamePlayerCompTearlessGateBase::CheckConditions condId:{0} condType:{1} not implement", _1, configDataTearlessGateCondInfo.CondType);
			return false;
		}
	}

	private Grid2D _0024mIc(ConfigDataTearlessGateCondInfo _1, Grid2D _1)
	{
		if (_1.TargetType == 1)
		{
			return _0024qHe();
		}
		if (_1.TargetType == 2)
		{
			return _1;
		}
		return Grid2D.Null;
	}

	private bool _0024MIc(ConfigDataTearlessGateCondInfo _1, int _1)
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

	private int _0024nIc(int _1, int _1)
	{
		int num = 0;
		TearlessGateGridInfo[,] array = _0024oie();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo.GridState != TearlessGateGridState.Reveal || tearlessGateGridInfo.GridType != TearlessGateGridType.Battle || !(tearlessGateGridInfo is TearlessGateBattleGridInfo tearlessGateBattleGridInfo) || tearlessGateBattleGridInfo._0024ymb() || (_1 != 0 && tearlessGateBattleGridInfo._0024aMb().ActSign != (ActorSign)_1))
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

	private void _0024NIc()
	{
		foreach (KeyValuePair<int, ConfigDataTearlessGateDamageInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateDamageInfo())
		{
			m_dicDamage.set_Item(item.Key, new TearlessGateDamage(item.Key, this));
		}
	}

	public bool _0024Lie(int _1, Grid2D _1)
	{
		TearlessGateDamage value = null;
		if (m_dicDamage.TryGetValue(_1, out value))
		{
			return value._0024JJc(_1);
		}
		return false;
	}

	protected TearlessGateDamageInfo _0024oIc(TearlessGateBattleGridInfo _1, int _1, int _1)
	{
		return new TearlessGateDamageInfo
		{
			Damage = _1,
			ReduceMaxHp = _1,
			Target = _1.Pos
		};
	}

	public void _0024mie(int _1, int _1, List<Grid2D> _1)
	{
		TearlessGateDamageUnitResultInfo tearlessGateDamageUnitResultInfo = new TearlessGateDamageUnitResultInfo();
		foreach (Grid2D item2 in _1)
		{
			if (_0024iWD(item2) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				TearlessGateDamageViewInfo item = TearlessGateHelper._0024iMb(_0024OIc(_1, _1, item2), tearlessGateBattleGridInfo);
				tearlessGateDamageUnitResultInfo.DamageViewInfos.Add(item);
			}
		}
		_0024NHe(tearlessGateDamageUnitResultInfo);
		_0024wjc(_1);
	}

	protected TearlessGateDamageInfo _0024OIc(int _1, int _1, Grid2D _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024rie(_1);
		if (tearlessGateMonster == null)
		{
			return null;
		}
		TearlessGateDamageInfo tearlessGateDamageInfo = _0024oIc(tearlessGateMonster._0024cKc(), _1, _1);
		tearlessGateMonster._0024cKc()._0024zmb(tearlessGateDamageInfo);
		return tearlessGateDamageInfo;
	}

	public void _0024Mie(int _1, int _1, List<Grid2D> _1, Grid2D _1)
	{
		TearlessGateHealResultInfo tearlessGateHealResultInfo = new TearlessGateHealResultInfo();
		foreach (Grid2D item2 in _1)
		{
			if (_0024iWD(item2) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				TearlessGateHealViewInfo item = TearlessGateHelper._0024IMb(_0024pIc(_1, _1, item2, _1), tearlessGateBattleGridInfo);
				tearlessGateHealResultInfo.HealViewInfos.Add(item);
			}
		}
		_0024NHe(tearlessGateHealResultInfo);
	}

	public void _0024nie(int _1, int _1, Grid2D _1, Grid2D _1)
	{
		if (_0024iWD(_1) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			TearlessGateHealViewInfo item = TearlessGateHelper._0024IMb(_0024pIc(_1, _1, _1, _1), tearlessGateBattleGridInfo);
			TearlessGateHealResultInfo tearlessGateHealResultInfo = new TearlessGateHealResultInfo();
			tearlessGateHealResultInfo.HealViewInfos.Add(item);
			_0024NHe(tearlessGateHealResultInfo);
		}
	}

	protected TearlessGateHealInfo _0024pIc(int _1, int _1, Grid2D _1, Grid2D _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024rie(_1);
		if (tearlessGateMonster == null)
		{
			return null;
		}
		TearlessGateHealInfo tearlessGateHealInfo = new TearlessGateHealInfo();
		tearlessGateHealInfo.SrcGrid = _1;
		tearlessGateHealInfo.DestGrid = _1;
		tearlessGateHealInfo.HealHp = _1;
		tearlessGateHealInfo.HealMaxHp = _1;
		tearlessGateMonster._0024BKc(tearlessGateHealInfo);
		return tearlessGateHealInfo;
	}

	public IPropertiesProvider _0024Nie()
	{
		return m_propertiesCalculater;
	}

	public TearlessGateGridInfo[,] _0024oie()
	{
		return _0024ZMb._0024aCE();
	}

	public TearlessGateGridInfo _0024nUc(int _1, int _1)
	{
		return _0024ZMb._0024bCE(_1, _1);
	}

	public IEnumerable<TearlessGateGridInfo> _0024NUc()
	{
		TearlessGateGridInfo[,] array = _0024oie();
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

	public ListPool<TearlessGateGridInfo> _0024oUc()
	{
		return _0024cnb;
	}

	public bool _0024sWD(int _1, Grid2D _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
		{
			return false;
		}
		if (_0024UIc())
		{
			_1 = 12783;
			return false;
		}
		TearlessGateGameInfo tearlessGateGameInfo = _0024ZMb._0024KcE();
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
		int num = _0024SWD(_1);
		if (num == 0)
		{
			_1 = int.MinValue;
			return false;
		}
		try
		{
			_0024CIc(_1, _1, num);
			if (_0024sIc(_1) > tearlessGateGameInfo.FabaoEnergy)
			{
				_1 = 12782;
				return false;
			}
			if (!_0024ijc(num, _1, out _1))
			{
				return false;
			}
		}
		finally
		{
			_0024DIc();
		}
		_1 = 0;
		return true;
	}

	protected void _0024PIc()
	{
		if (_0024XIc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
		{
			_0024qIc();
			_0024QIc();
			_0024rIc();
		}
	}

	private void _0024qIc()
	{
		foreach (int item in _0024vIc())
		{
			foreach (int missionId in ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(item).MissionIds)
			{
				_0024VIc(missionId);
			}
		}
	}

	private void _0024QIc()
	{
		int num = _0024tWD();
		foreach (KeyValuePair<int, ConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo())
		{
			int key = item.Key;
			if (key > num || _0024dnb.ContainsKey(key))
			{
				continue;
			}
			foreach (int effectId in item.Value.EffectIds)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(effectId);
				if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
				{
					_0024WIc(key, configDataTearlessGateFacultyEffectInfo.P1);
				}
			}
		}
	}

	private void _0024rIc()
	{
		if (!_0024XIc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
		{
			return;
		}
		foreach (int item in _0024vIc())
		{
			int  = 0;
			if (_0024yMb._0024xnD(item, out ))
			{
				_0024xIc(item, );
			}
		}
	}

	private void _0024RIc()
	{
		foreach (KeyValuePair<int, ITearlessGateBuf> item in _0024Cnb)
		{
			_0024jIc(item.Value);
		}
		_0024Cnb.Clear();
		foreach (KeyValuePair<int, List<ITearlessGateBuf>> item2 in _0024dnb)
		{
			foreach (ITearlessGateBuf item3 in item2.Value)
			{
				_0024jIc(item3);
			}
		}
		_0024dnb.Clear();
		foreach (KeyValuePair<int, ITearlessGateBuf> item4 in _0024Dnb)
		{
			_0024jIc(item4.Value);
		}
		_0024Dnb.Clear();
		_0024enb = 0;
		_0024Enb = true;
		_0024fnb.Clear();
		_0024Fnb = true;
	}

	protected int _0024sIc(int _1)
	{
		ConfigDataTearlessGateFaBaoFacultyInfo configDataTearlessGateFaBaoFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(_1);
		if (configDataTearlessGateFaBaoFacultyInfo == null)
		{
			return 0;
		}
		int _2 = configDataTearlessGateFaBaoFacultyInfo.EnergyCost;
		List<TearlessGateBufFaBaoEnergyCostFix> list = _0024KIc<TearlessGateBufFaBaoEnergyCostFix>(TearlessGateBufFuncType.TearlessGateBufFuncType_FaBaoEnergyCostFix);
		if (list != null)
		{
			foreach (TearlessGateBufFaBaoEnergyCostFix item in list)
			{
				item._0024Dkc(ref _2);
			}
		}
		return _2;
	}

	protected int _0024SIc()
	{
		int  = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateGameFaBaoEnergyMax);
		List<TearlessGateBufFaBaoEnergyMaxFix> list = _0024KIc<TearlessGateBufFaBaoEnergyMaxFix>(TearlessGateBufFuncType.TearlessGateBufFuncType_FaBaoEnergyMaxFix);
		if (list != null)
		{
			foreach (TearlessGateBufFaBaoEnergyMaxFix item in list)
			{
				item._0024Ekc(ref );
			}
		}
		return ;
	}

	protected bool _0024tIc(int _1)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
		if (configDataTearlessGateItemInfo == null)
		{
			return false;
		}
		return configDataTearlessGateItemInfo.ItemType == TearlessGateItemType.TearlessGateItemType_FaBaoActive;
	}

	private IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024TIc(TearlessGateFacultyFuncType _1)
	{
		foreach (int item in _0024YIc())
		{
			ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(item);
			if (configDataTearlessGateFacultyEffectInfo.FuncType == _1)
			{
				yield return configDataTearlessGateFacultyEffectInfo;
			}
		}
	}

	private int _0024uIc(int _1)
	{
		return _0024tWD();
	}

	protected bool _0024UIc()
	{
		return _0024JIc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanFaBao);
	}

	protected List<int> _0024vIc()
	{
		if (_0024ZMb._0024KcE() == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _0024ZMb._0024KcE().UsedFaBaoList;
	}

	protected void _0024VIc(int _1)
	{
		ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo configDataTearlessGateFaBaoFacultyMissionEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(_1);
		if (configDataTearlessGateFaBaoFacultyMissionEffectInfo != null && m_compMissionBase._0024ZRD(_1) && !_0024Cnb.ContainsKey(_1))
		{
			ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoFacultyMissionEffectInfo.EffectId);
			if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
			{
				_0024wIc(_1, configDataTearlessGateFacultyEffectInfo.P1);
			}
		}
	}

	private void _0024wIc(int _1, int _1)
	{
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024Fkc(_1, this, this);
		if (tearlessGateBuf != null)
		{
			_0024Cnb.set_Item(_1, tearlessGateBuf);
			_0024iIc(tearlessGateBuf);
		}
	}

	public int _0024tWD()
	{
		if (!_0024Enb)
		{
			return _0024enb;
		}
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataTearlessGateFaBaoFacultyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoFacultyInfo())
		{
			foreach (int missionId in item.Value.MissionIds)
			{
				if (m_compMissionBase._0024ZRD(missionId))
				{
					num++;
				}
			}
		}
		_0024enb = num;
		_0024Enb = false;
		return _0024enb;
	}

	private void _0024WIc(int _1, int _1)
	{
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024Fkc(_1, this, this);
		if (tearlessGateBuf != null)
		{
			List<ITearlessGateBuf> value = null;
			if (!_0024dnb.TryGetValue(_1, out value))
			{
				value = new List<ITearlessGateBuf>(4);
				_0024dnb.Add(_1, value);
			}
			value.Add(tearlessGateBuf);
			_0024iIc(tearlessGateBuf);
		}
	}

	protected void _0024xIc(int _1, int _1)
	{
		ConfigDataTearlessGateFaBaoLevelEffectInfo configDataTearlessGateFaBaoLevelEffectInfo = _0024yIc(_1);
		if (configDataTearlessGateFaBaoLevelEffectInfo == null || configDataTearlessGateFaBaoLevelEffectInfo.EffectId == 0)
		{
			return;
		}
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoLevelEffectInfo.EffectId);
		if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
		{
			ITearlessGateBuf value = null;
			if (_0024Dnb.TryGetValue(_1, out value))
			{
				_0024jIc(value);
			}
			ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024Fkc(configDataTearlessGateFacultyEffectInfo.P1, this, this);
			_0024Dnb.set_Item(_1, tearlessGateBuf);
			_0024iIc(tearlessGateBuf);
		}
	}

	protected bool _0024XIc(TearlessGateGameVersionType _1)
	{
		if (_0024ZMb._0024KcE() == null)
		{
			return false;
		}
		int gameConfId = _0024ZMb._0024KcE().GameConfId;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(gameConfId);
		if (configDataTearlessGateGameInfo == null)
		{
			return false;
		}
		return configDataTearlessGateGameInfo.VersionType == _1;
	}

	protected ConfigDataTearlessGateFaBaoLevelEffectInfo _0024yIc(int _1)
	{
		int _2 = 0;
		if (!_0024yMb._0024xnD(_1, out _2))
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

	public int _0024SWD(int _1)
	{
		return _0024yIc(_1)?.ItemId ?? 0;
	}

	protected List<int> _0024YIc()
	{
		if (!_0024Fnb)
		{
			return _0024fnb;
		}
		_0024fnb.Clear();
		int num = _0024tWD();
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
					_0024fnb.Add(configDataTearlessGateFacultyEffectInfo.ID);
				}
			}
		}
		foreach (int item2 in _0024ZMb._0024VCE())
		{
			foreach (int missionId in ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(item2).MissionIds)
			{
				if (m_compMissionBase._0024ZRD(missionId))
				{
					ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo configDataTearlessGateFaBaoFacultyMissionEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(missionId);
					ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoFacultyMissionEffectInfo.EffectId);
					if (configDataTearlessGateFacultyEffectInfo2.FuncType != TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
					{
						_0024fnb.Add(configDataTearlessGateFacultyEffectInfo2.ID);
					}
				}
			}
		}
		foreach (int item3 in _0024ZMb._0024VCE())
		{
			ConfigDataTearlessGateFaBaoLevelEffectInfo configDataTearlessGateFaBaoLevelEffectInfo = _0024yIc(item3);
			if (configDataTearlessGateFaBaoLevelEffectInfo != null && configDataTearlessGateFaBaoLevelEffectInfo.EffectId != 0)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo3 = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoLevelEffectInfo.EffectId);
				if (configDataTearlessGateFacultyEffectInfo3.FuncType != TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
				{
					_0024fnb.Add(configDataTearlessGateFacultyEffectInfo3.ID);
				}
			}
		}
		_0024Fnb = false;
		return _0024fnb;
	}

	protected void _0024zIc(ref List<int> _1, ref List<int> _1)
	{
		List<TearlessGateBufPlayerBattleAssist> list = _0024kIc<TearlessGateBufPlayerBattleAssist>(TearlessGateBufFuncType.TearlessGateBufFuncType_PlayerBattleAssist);
		if (list == null)
		{
			return;
		}
		foreach (TearlessGateBufPlayerBattleAssist item in list)
		{
			if (item._0024rkc() != 0)
			{
				_1.Add(item._0024rkc());
			}
		}
	}

	private void _0024ZIc(int _1)
	{
		if (_0024XIc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty) && ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(_1) != null)
		{
			_0024Enb = true;
			_0024Fnb = true;
			_0024VIc(_1);
			_0024QIc();
		}
	}

	private void _0024ajc(int _1, int _1)
	{
		if (_0024XIc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty) && _0024vIc().Contains(_1))
		{
			_0024Fnb = true;
			_0024xIc(_1, _1);
		}
	}

	public int _0024qWD(int _1)
	{
		return _0024ZMb._0024hCE(_1);
	}

	public bool _0024zyd(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(_1) == null)
		{
			_1 = 12740;
			return false;
		}
		ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024AYd(_1, out _1);
		if (configDataTearlessGateFacultyLevelInfo == null)
		{
			return false;
		}
		if (!_0024cYd(configDataTearlessGateFacultyLevelInfo))
		{
			_1 = 12742;
			return false;
		}
		if (!m_compBagBase._0024ucD(configDataTearlessGateFacultyLevelInfo.NeedItems))
		{
			_1 = 3002;
			return false;
		}
		if (_0024ZMb._0024KcE() != null)
		{
			_1 = 12743;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024Zyd(int _1)
	{
		ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024AYd(_1, out var _);
		if (configDataTearlessGateFacultyLevelInfo != null)
		{
			m_compBagBase._0024rcD(configDataTearlessGateFacultyLevelInfo.NeedItems, GameFunctionType.GameFunctionType_TearlessGate, configDataTearlessGateFacultyLevelInfo.ID.ToString());
		}
		int num = _0024qWD(_1);
		_0024ZMb._0024HCE(_1, num + 1);
	}

	public int _0024QWD()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in _0024ZMb._0024iCE())
		{
			num += item.Value;
		}
		return num;
	}

	protected void _0024Ajc()
	{
		if (!_0024XIc(TearlessGateGameVersionType.TearlessGateGameVersionType_Faculty))
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in _0024ZMb._0024iCE())
		{
			ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024aYd(item.Key);
			if (configDataTearlessGateFacultyLevelInfo == null)
			{
				continue;
			}
			foreach (int effectId in configDataTearlessGateFacultyLevelInfo.EffectIds)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(effectId);
				if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
				{
					ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024Fkc(configDataTearlessGateFacultyEffectInfo.P1, this, this);
					ITearlessGateBuf tearlessGateBuf2 = TearlessGateBufFactory._0024Fkc(configDataTearlessGateFacultyEffectInfo.P2, this, this);
					_0024iIc(tearlessGateBuf);
					_0024iIc(tearlessGateBuf2);
				}
			}
		}
	}

	public int _0024bYd(int _1)
	{
		return _0024BYd(ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(_1));
	}

	public int _0024BYd(ConfigDataTearlessGateFacultyInfo _1)
	{
		return _1?.LevelConfs.Count ?? 0;
	}

	public bool _0024rWD(int _1)
	{
		ConfigDataTearlessGateFacultyInfo configDataTearlessGateFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(_1);
		if (configDataTearlessGateFacultyInfo == null)
		{
			return false;
		}
		return _0024qWD(_1) >= _0024BYd(configDataTearlessGateFacultyInfo);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024aYd(int _1)
	{
		ConfigDataTearlessGateFacultyInfo configDataTearlessGateFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(_1);
		if (configDataTearlessGateFacultyInfo == null)
		{
			return null;
		}
		int num = _0024qWD(_1);
		return configDataTearlessGateFacultyInfo.GetLevelCfg(num);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024AYd(int _1, out int _1)
	{
		ConfigDataTearlessGateFacultyInfo configDataTearlessGateFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(_1);
		if (configDataTearlessGateFacultyInfo == null)
		{
			_1 = 12740;
			return null;
		}
		if (_0024rWD(_1))
		{
			_1 = 12741;
			return null;
		}
		int num = _0024ZMb._0024hCE(_1) + 1;
		_1 = 0;
		return configDataTearlessGateFacultyInfo.GetLevelCfg(num);
	}

	public IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024Oie(TearlessGateFacultyFuncType _1)
	{
		if (_0024XIc(TearlessGateGameVersionType.TearlessGateGameVersionType_Faculty))
		{
			return _0024bjc(_1);
		}
		if (_0024XIc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
		{
			return _0024TIc(_1);
		}
		return Enumerable.Empty<ConfigDataTearlessGateFacultyEffectInfo>();
	}

	private IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024bjc(TearlessGateFacultyFuncType _1)
	{
		foreach (KeyValuePair<int, int> item in _0024ZMb._0024iCE())
		{
			ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024aYd(item.Key);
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

	public bool _0024cYd(ConfigDataTearlessGateFacultyLevelInfo _1)
	{
		if (_1 == null)
		{
			return true;
		}
		if (_1.UnlockConds.Count > 0)
		{
			foreach (KeyValueInfo unlockCond in _1.UnlockConds)
			{
				if (_0024qWD(unlockCond.Key) < unlockCond.Value)
				{
					return false;
				}
			}
		}
		if (_1.UnlockFacultyLevel > 0 && _0024QWD() < _1.UnlockFacultyLevel)
		{
			return false;
		}
		return true;
	}

	protected int _0024Bjc()
	{
		int num = 0;
		foreach (ConfigDataTearlessGateFacultyEffectInfo item in _0024Oie(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_StoreSellingCountAdd))
		{
			num += item.P1;
		}
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	protected int _0024cjc()
	{
		int num = 100;
		m_compBasicCtxBase._0024yDD();
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = _0024Oie(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_StoreItemDiscountOnSell).FirstOrDefault();
		if (configDataTearlessGateFacultyEffectInfo != null)
		{
			num = configDataTearlessGateFacultyEffectInfo.P1;
		}
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo2 = _0024Oie(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_StoreItemDiscountOnSellByPassiveItemCount).FirstOrDefault();
		if (configDataTearlessGateFacultyEffectInfo2 != null)
		{
			int num2 = Math.Min(_0024Ojc(TearlessGateItemType.TearlessGateItemType_Passive, TearlessGateItemType.TearlessGateItemType_BattlePassive) * configDataTearlessGateFacultyEffectInfo2.P1, configDataTearlessGateFacultyEffectInfo2.P2);
			num -= num2;
		}
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	protected bool _0024Cjc(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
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
		if (!_0024ZMb._0024RCE().Contains(_1))
		{
			_1 = 12770;
			return false;
		}
		if (_0024ZMb._0024SCE().Contains(_1))
		{
			_1 = 12772;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024djc(int _1)
	{
		_0024ZMb._0024tCE(_1);
	}

	protected bool _0024Djc(int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookSeriesInfo(_1) == null)
		{
			_1 = 12773;
			return false;
		}
		if (_0024ZMb._0024TCE().Contains(_1))
		{
			_1 = 12774;
			return false;
		}
		if (!_0024Fjc(_1))
		{
			_1 = 12775;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024ejc(int _1)
	{
		_0024ZMb._0024uCE(_1);
	}

	protected bool _0024Ejc(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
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
		if (_0024gjc(_1, _1))
		{
			_1 = 12777;
			return false;
		}
		if (_0024Gjc(_1) < _1)
		{
			_1 = 12778;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected void _0024fjc(int _1, int _1)
	{
		_0024ZMb._0024vCE(_1, _1);
	}

	protected bool _0024Fjc(int _1)
	{
		ConfigDataTearlessGateHandbookSeriesInfo configDataTearlessGateHandbookSeriesInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookSeriesInfo(_1);
		List<int> list = _0024ZMb._0024RCE();
		foreach (int itemId in configDataTearlessGateHandbookSeriesInfo.ItemIds)
		{
			if (!list.Contains(itemId))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024gjc(int _1, int _1)
	{
		ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookChapterInfo(_1);
		return _0024ZMb._0024UCE(_1)?.Contains(_1) ?? false;
	}

	protected int _0024Gjc(int _1)
	{
		ConfigDataTearlessGateHandbookChapterInfo configDataTearlessGateHandbookChapterInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookChapterInfo(_1);
		List<int> list = _0024ZMb._0024RCE();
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

	protected void _0024hjc(BagItem _1)
	{
		if (_0024ZMb._0024KcE() != null && _1.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
		{
			bool flag = _0024ZMb._0024RCE().Contains(_1.m_itemId);
			_0024ZMb._0024sCE(_1.m_itemId);
			if (!flag)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(_1.m_itemId.ToString(), 1.ToString());
				int num = ((_0024ZMb._0024KcE() != null) ? _0024ZMb._0024KcE().GameConfId : 0);
				m_operateLog.OutputTearlessGateEventOperateLog(num, _0024ZMb._0024qcE(), "HandbookCollect", 0, 0, dictionary, 0, null);
			}
		}
	}

	public bool _0024Hjc(int _1, Grid2D _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_TearlessGate, out _1))
		{
			return false;
		}
		if (_0024Njc())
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
		if (!m_compBagBase._0024ycD(configDataItemInfo.ItemType, _1, 1))
		{
			_1 = 3002;
			return false;
		}
		if (!_0024ijc(_1, _1, out _1))
		{
			return false;
		}
		if (!_0024Ijc(_1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	protected bool _0024ijc(int _1, Grid2D _1, out int _1)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
		if (configDataTearlessGateItemInfo == null)
		{
			_1 = 12730;
			return false;
		}
		if (!_0024pjc(configDataTearlessGateItemInfo.ItemType))
		{
			_1 = 12731;
			return false;
		}
		if (configDataTearlessGateItemInfo.Effects.Count > 0)
		{
			int num = configDataTearlessGateItemInfo.Effects.get_Item(0);
			ConfigDataTearlessGateEffectInfo configDataTearlessGateEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEffectInfo(num);
			if (!_0024lie(configDataTearlessGateEffectInfo.Conditions, Grid2D.Null))
			{
				_1 = 12736;
				return false;
			}
			if (configDataTearlessGateEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Damage)
			{
				if (!_0024Ljc(_1, configDataTearlessGateEffectInfo.P1, _1, out _1))
				{
					return false;
				}
			}
			else if (configDataTearlessGateEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_RandomDamage && !_0024Ljc(_1, configDataTearlessGateEffectInfo.P3.get_Item(0), _1, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected bool _0024Ijc(int _1, Grid2D _1, out int _1)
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
			TearlessGateGameInfo tearlessGateGameInfo = _0024ZMb._0024KcE();
			switch (configDataTearlessGateEventInfo.EventType)
			{
			case TearlessGateEventType.TearlessGateEventType_ChangeFabaoEnergy:
				if (configDataTearlessGateEventInfo.Param1 > 0 && tearlessGateGameInfo.FabaoEnergy >= _0024SIc())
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

	protected void _0024jjc()
	{
		m_items.Clear();
		foreach (BagItem item in m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_TearlessGateSecret))
		{
			if (item.m_count <= 0)
			{
				continue;
			}
			for (int i = 0; i < item.m_count; i++)
			{
				TearlessItem tearlessItem = _0024kjc(item.m_itemId);
				if (tearlessItem == null)
				{
					break;
				}
				_0024IIc(tearlessItem._0024kie());
			}
		}
	}

	protected void _0024Jjc()
	{
		m_compBagBase._0024RcD(ItemType.ItemType_TearlessGateSecret, GameFunctionType.GameFunctionType_TearlessGate);
		m_items.Clear();
	}

	protected TearlessItem _0024kjc(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1) == null)
		{
			return null;
		}
		TearlessItem tearlessItem = new TearlessItem(_1, this);
		m_items.Add(tearlessItem);
		return tearlessItem;
	}

	protected void _0024Kjc(int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return;
		}
		m_compBagBase._0024ocD(configDataItemInfo.ItemType, _1, _1, GameFunctionType.GameFunctionType_TearlessGate);
		for (int i = 0; i < _1; i++)
		{
			TearlessItem tearlessItem = m_items.Find((TearlessItem tearlessItem2) => tearlessItem2.Config.ID == _1);
			if (tearlessItem == null)
			{
				break;
			}
			m_items.Remove(tearlessItem);
			foreach (ITearlessGateBuf item in tearlessItem._0024kie())
			{
				_0024jIc(item);
			}
		}
	}

	protected int _0024ljc(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1)?.MaxCount ?? 0;
	}

	protected bool _0024Ljc(int _1, int _1, Grid2D _1, out int _1)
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
			if (!_0024Xjc(_1, out _1))
			{
				return false;
			}
			break;
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_NoSelect:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Random:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_EveryTimeRandom:
			if (Grid2D._0024afb(_1, Grid2D.Null))
			{
				_1 = int.MinValue;
				return false;
			}
			if (_0024Rie().Count == 0)
			{
				_1 = 12737;
				return false;
			}
			break;
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Grid:
			if (configDataTearlessGateItemInfo.IsMustHit && _0024sie(configDataTearlessGateDamageInfo.DamageFormType, _1).Count == 0)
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

	protected void _0024mjc(IEnumerable<int> _1, TearlessGateItemType _1, ref List<int> _1, ref List<int> _1)
	{
		foreach (int item in _1)
		{
			_0024njc(item, _1, ref _1, ref _1);
		}
	}

	protected void _0024Mjc(IEnumerable<BagItem> _1, TearlessGateItemType _1, ref List<int> _1, ref List<int> _1)
	{
		foreach (BagItem item in _1)
		{
			for (int i = 0; i < item.m_count; i++)
			{
				_0024njc(item.m_itemId, _1, ref _1, ref _1);
			}
		}
	}

	protected void _0024njc(int _1, TearlessGateItemType _1, ref List<int> _1, ref List<int> _1)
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

	protected virtual void _0024pie()
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (BagItem item in m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_TearlessGateSecret))
		{
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(item.m_itemId);
			if (configDataTearlessGateItemInfo == null)
			{
				continue;
			}
			int num = _0024ljc(item.m_itemId);
			if (num == 0 || item.m_count <= num)
			{
				continue;
			}
			int num2 = item.m_count - num;
			_0024Kjc(item.m_itemId, num2);
			foreach (ItemInfo recycleExchangeItem in configDataTearlessGateItemInfo.RecycleExchangeItems)
			{
				ItemInfo itemInfo = recycleExchangeItem.Copy();
				itemInfo.Count *= num2;
				list.Add(itemInfo);
			}
		}
		_0024Pie(list);
	}

	protected virtual void _0024Pie(IEnumerable<ItemInfo> _1)
	{
	}

	protected bool _0024Njc()
	{
		return _0024JIc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanActiveItem);
	}

	protected bool _0024ojc()
	{
		return _0024JIc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanBattleActiveItem);
	}

	private int _0024Ojc(params TearlessGateItemType[] _1)
	{
		int num = 0;
		foreach (BagItem item in m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_TearlessGateSecret))
		{
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(item.m_itemId);
			if (configDataTearlessGateItemInfo != null && _1.Contains(configDataTearlessGateItemInfo.ItemType))
			{
				num += item.m_count;
			}
		}
		return num;
	}

	private bool _0024pjc(TearlessGateItemType _1)
	{
		if (_1 == TearlessGateItemType.TearlessGateItemType_Active || _1 == TearlessGateItemType.TearlessGateItemType_FaBaoActive || _1 == TearlessGateItemType.TearlessGateItemType_MissionActive)
		{
			return true;
		}
		return false;
	}

	protected void _0024Pjc(BagItem _1)
	{
		if (_0024ZMb._0024KcE() == null || _1.ItemConfig.ItemType != ItemType.ItemType_TearlessGateSecret)
		{
			return;
		}
		for (int i = 0; i < _1.m_count; i++)
		{
			TearlessItem tearlessItem = _0024kjc(_1.m_itemId);
			if (tearlessItem == null)
			{
				break;
			}
			_0024IIc(tearlessItem._0024kie());
		}
		_0024ZMb._0024JCE(TearlessGateStatType.AddItem, _1.m_itemId, _1.m_count);
	}

	public int _0024qie(int _1)
	{
		return m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_TearlessGateSecret, _1)?.m_count ?? 0;
	}

	public int _0024Qie()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateFishCoin);
		return _0024qie(configDataConfigableConstInt);
	}

	protected void _0024qjc()
	{
		if (_0024ZMb._0024KcE() != null)
		{
			_0024Qjc(_0024ZMb._0024aCE());
		}
	}

	protected void _0024Qjc(TearlessGateGridInfo[,] _1)
	{
		int upperBound = _1.GetUpperBound(0);
		int upperBound2 = _1.GetUpperBound(1);
		for (int i = _1.GetLowerBound(0); i <= upperBound; i++)
		{
			for (int j = _1.GetLowerBound(1); j <= upperBound2; j++)
			{
				if (_1[i, j] is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
				{
					_0024sjc(tearlessGateBattleGridInfo);
				}
			}
		}
	}

	protected void _0024rjc()
	{
		m_monsters.Clear();
		m_levelToMonstersCache.Clear();
	}

	protected TearlessGateBattleGridInfo _0024Rjc(int _1, Grid2D _1)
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
		int num = Math.Max(0, _0024ZMb._0024qcE());
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = _0024vjc(configDataTearlessGateBattleEventInfo.MonsterType);
		if (configDataTearlessGateFacultyEffectInfo != null && configDataTearlessGateFacultyEffectInfo.P1 >= num)
		{
			tearlessGateBattleGridInfo._0024xmb(TearlessGateGridFlag.CanSkip);
		}
		_0024sjc(tearlessGateBattleGridInfo);
		return tearlessGateBattleGridInfo;
	}

	protected TearlessGateMonster _0024sjc(TearlessGateBattleGridInfo _1)
	{
		TearlessGateMonster tearlessGateMonster = new TearlessGateMonster(_1, this);
		m_monsters.set_Item(_1.Pos, tearlessGateMonster);
		return tearlessGateMonster;
	}

	public TearlessGateMonster _0024RWD(Grid2D _1)
	{
		return _0024rie(_1);
	}

	public TearlessGateMonster _0024rie(Grid2D _1)
	{
		TearlessGateMonster value = null;
		if (_0024Sjc().TryGetValue(_1, out value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<Grid2D, TearlessGateMonster> _0024Sjc()
	{
		_0024aJc();
		return m_monsters;
	}

	public Dictionary<Grid2D, TearlessGateMonster> _0024tjc()
	{
		return new Dictionary<Grid2D, TearlessGateMonster>(_0024Sjc());
	}

	private IEnumerable<TearlessGateMonster> _0024Tjc()
	{
		foreach (KeyValuePair<Grid2D, TearlessGateMonster> item in _0024Sjc())
		{
			if (item.Value._0024cKc()._0024ODd())
			{
				yield return item.Value;
			}
		}
	}

	protected void _0024ujc(int _1, int _1)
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
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024ZMb._0024ncE(_1);
		if (tearlessGateLevelInfo != null)
		{
			_0024Qjc(tearlessGateLevelInfo.GridInfos);
		}
	}

	protected void _0024Ujc(TearlessGateStageType _1)
	{
		foreach (TearlessGateMonster value in _0024tjc().Values)
		{
			value._0024hKc(_1);
		}
	}

	public List<Grid2D> _0024Rie()
	{
		List<Grid2D> list = new List<Grid2D>();
		TearlessGateGridInfo[,] array = _0024oie();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (_0024Uie(tearlessGateGridInfo.Pos))
			{
				list.Add(tearlessGateGridInfo.Pos);
			}
		}
		return list;
	}

	public List<TearlessGateBattleGridInfo> _0024sie(SkillFormType _1, Grid2D _1)
	{
		List<TearlessGateBattleGridInfo> list = new List<TearlessGateBattleGridInfo>();
		TearlessGateGridInfo tearlessGateGridInfo = _0024iWD(_1);
		ListUsePool<TearlessGateGridInfo> listUsePool = SkillFormHelper._0024By(this, tearlessGateGridInfo, _1);
		foreach (TearlessGateGridInfo item in listUsePool)
		{
			if (item is TearlessGateBattleGridInfo tearlessGateBattleGridInfo && _0024Uie(tearlessGateBattleGridInfo.Pos))
			{
				list.Add(tearlessGateBattleGridInfo);
			}
		}
		listUsePool._0024Hf();
		return list;
	}

	protected ConfigDataTearlessGateFacultyEffectInfo _0024vjc(TearlessGateMonsterType _1)
	{
		IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> enumerable = ((_1 != TearlessGateMonsterType.TearlessGateMonsterType_Boss && _1 != TearlessGateMonsterType.TearlessGateMonsterType_Elite) ? _0024Oie(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_SkipNormalMonster) : _0024Oie(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_SkipBossMonster));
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

	protected void _0024Vjc(Grid2D _1)
	{
		if (_0024iWD(_1) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
		{
			_0024Sie(tearlessGateBattleGridInfo);
		}
	}

	protected virtual void _0024Sie(TearlessGateBattleGridInfo _1)
	{
		_0024Tie(_1);
		_0024Iie(TearlessGateStageType.TearlessGateStageType_MonsterDeadAfter);
	}

	protected void _0024wjc(List<Grid2D> _1)
	{
		List<TearlessGateBattleGridInfo> list = null;
		foreach (Grid2D item in _1)
		{
			if (_0024iWD(item) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo && !tearlessGateBattleGridInfo._0024Wmb())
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
			_0024tie(list);
		}
	}

	public virtual void _0024tie(List<TearlessGateBattleGridInfo> _1)
	{
		bool flag = false;
		foreach (TearlessGateBattleGridInfo item in _1)
		{
			if (item._0024ymb() && !item._0024Wmb())
			{
				flag = true;
				_0024Tie(item);
			}
		}
		if (flag)
		{
			_0024Iie(TearlessGateStageType.TearlessGateStageType_MonsterDeadAfter);
		}
	}

	protected virtual void _0024Tie(TearlessGateBattleGridInfo _1)
	{
		_0024eIc();
	}

	public void _0024uie(List<Grid2D> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		TearlessGateDamageUnitResultInfo _2 = new TearlessGateDamageUnitResultInfo();
		foreach (Grid2D item in _1)
		{
			_0024xjc(item, ref _2);
		}
		_0024NHe(_2);
		_0024wjc(_1);
	}

	protected void _0024Wjc(Grid2D _1)
	{
		TearlessGateDamageUnitResultInfo _2 = new TearlessGateDamageUnitResultInfo();
		_0024xjc(_1, ref _2);
		_0024NHe(_2);
		_0024Vjc(_1);
	}

	private void _0024xjc(Grid2D _1, ref TearlessGateDamageUnitResultInfo _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024rie(_1);
		if (tearlessGateMonster != null && !tearlessGateMonster._0024dKc() && !tearlessGateMonster._0024cKc()._0024Wmb())
		{
			TearlessGateDamageViewInfo item = TearlessGateHelper._0024iMb(_0024OIc(tearlessGateMonster._0024cKc().Hp, 0, _1), tearlessGateMonster._0024cKc());
			_1.DamageViewInfos.Add(item);
		}
	}

	protected bool _0024Xjc(Grid2D _1, out int _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024rie(_1);
		if (tearlessGateMonster == null)
		{
			_1 = 12733;
			return false;
		}
		return _0024yjc(tearlessGateMonster, out _1);
	}

	protected bool _0024yjc(TearlessGateMonster _1, out int _1)
	{
		if (!_0024Yjc(_1))
		{
			_1 = 12734;
			return false;
		}
		List<TearlessGateMonster> list = _0024zjc();
		if (list != null && !list.Contains(_1))
		{
			_1 = 12735;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Uie(Grid2D _1)
	{
		TearlessGateMonster tearlessGateMonster = _0024rie(_1);
		if (tearlessGateMonster == null)
		{
			return false;
		}
		return _0024Yjc(tearlessGateMonster);
	}

	protected bool _0024Yjc(TearlessGateMonster _1)
	{
		return _1._0024IKc();
	}

	protected List<TearlessGateMonster> _0024zjc()
	{
		List<TearlessGateMonster> list = null;
		foreach (KeyValuePair<Grid2D, TearlessGateMonster> item in _0024Sjc())
		{
			TearlessGateMonster value = item.Value;
			if (!value._0024dKc() && _0024Yjc(value) && value._0024GKc(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Mock))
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

	protected void _0024Zjc(Grid2D _1)
	{
		if (_0024rie(_1) == null)
		{
			return;
		}
		foreach (KeyValuePair<Grid2D, TearlessGateMonster> item in _0024Sjc())
		{
			if (!Grid2D._0024ZEb(item.Value._0024cKc().Pos, _1))
			{
				item.Value._0024iKc(_1);
			}
		}
	}

	public void _0024vie(Grid2D _1, int _1)
	{
		_0024ZMb._0024QCE(_1, _1);
	}

	public void _0024Vie(Grid2D _1, int _1)
	{
		_0024ZMb._0024rCE(_1, _1);
	}

	private void _0024aJc()
	{
		TearlessGateGridInfo[,] array = _0024ZMb._0024aCE();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				TearlessGateMonster value = null;
				if (!m_monsters.TryGetValue(tearlessGateGridInfo.Pos, out value) || value._0024cKc() != tearlessGateBattleGridInfo)
				{
					_0024sjc(tearlessGateBattleGridInfo);
				}
			}
		}
	}

	protected void _0024AJc()
	{
		m_propertiesCalculaterPool = PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true);
		m_propertiesCalculater = m_propertiesCalculaterPool._0024SKC() as PropertiesCalculater;
	}

	protected void _0024bJc(IPropertiesProvider _1)
	{
		m_propertiesCalculater._0024mw(_1);
	}

	protected void _0024BJc(IPropertiesProvider _1)
	{
		m_propertiesCalculater._0024Mw(_1);
	}

	public Fix64 _0024wie(PropertiesId _1)
	{
		return m_propertiesCalculater._0024ubC(_1);
	}

	public IPropertiesCalculaterPool _0024Wie()
	{
		return m_propertiesCalculaterPool;
	}
}
