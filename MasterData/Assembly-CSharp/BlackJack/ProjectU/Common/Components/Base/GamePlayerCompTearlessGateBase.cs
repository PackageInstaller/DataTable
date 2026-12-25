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

	private IGamePlayerCompFaBaoBase _0024wPb;

	protected IGamePlayerCompMissionBase m_compMissionBase;

	private IGamePlayerCompConditionBase _0024WPb;

	private IGamePlayerCompProgressRewardBase _0024xPb;

	protected IOperateLog m_operateLog;

	protected Random m_random;

	private ITearlessGateDataContainerBase _0024XPb;

	private bool _0024yPb;

	protected TearlessGateOptContext m_context = new TearlessGateOptContext();

	protected List<ProTearlessGateCommonResultInfo> m_pbResultInfoList = new List<ProTearlessGateCommonResultInfo>();

	protected static int[] AdjacentDirsX = new int[4] { 0, 1, 0, -1 };

	protected static int[] AdjacentDirsY = new int[4] { 1, 0, -1, 0 };

	protected static int[] SurroundDirsX = new int[8] { -1, -1, -1, 0, 0, 1, 1, 1 };

	protected static int[] SurroundDirsY = new int[8] { -1, 0, 1, -1, 1, -1, 0, 1 };

	private static readonly List<GameEventIdDefine> _0024YPb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.FaBaoLevelUp,
		GameEventIdDefine.CompleteMission
	};

	private TearlessGatePropertiesProviderBufs _0024zPb;

	protected List<ITearlessGateBuf> m_bufs = new List<ITearlessGateBuf>();

	protected List<ITearlessGateBuf> m_curLevelBufs = new List<ITearlessGateBuf>();

	private List<ITearlessGateBuf> _0024ZPb = new List<ITearlessGateBuf>(0);

	public Dictionary<int, TearlessGateDamage> m_dicDamage = new Dictionary<int, TearlessGateDamage>();

	private ListPool<TearlessGateGridInfo> _0024aqb = new ListPool<TearlessGateGridInfo>();

	private Dictionary<int, ITearlessGateBuf> _0024Aqb = new Dictionary<int, ITearlessGateBuf>();

	private Dictionary<int, List<ITearlessGateBuf>> _0024bqb = new Dictionary<int, List<ITearlessGateBuf>>();

	private Dictionary<int, ITearlessGateBuf> _0024Bqb = new Dictionary<int, ITearlessGateBuf>();

	private int _0024cqb;

	private bool _0024Cqb = true;

	private List<int> _0024dqb = new List<int>();

	private bool _0024Dqb = true;

	protected List<TearlessItem> m_items = new List<TearlessItem>();

	protected Dictionary<Grid2D, TearlessGateMonster> m_monsters = new Dictionary<Grid2D, TearlessGateMonster>();

	protected Dictionary<int, Dictionary<Grid2D, TearlessGateMonster>> m_levelToMonstersCache = new Dictionary<int, Dictionary<Grid2D, TearlessGateMonster>>();

	protected static readonly Dictionary<Grid2D, TearlessGateMonster> s_emptyMonsters = new Dictionary<Grid2D, TearlessGateMonster>(0);

	protected IPropertiesCalculaterPool m_propertiesCalculaterPool;

	protected PropertiesCalculater m_propertiesCalculater;

	protected GamePlayerCompTearlessGateBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		IGamePlayerCompOwner gamePlayerCompOwner = _0024NrB();
		_0024XPb = gamePlayerCompOwner._0024ERd();
		m_compBasicCtxBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compEventPipeBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBattleBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compBagBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compFuncOpenBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024wPb = gamePlayerCompOwner._0024aQD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compMissionBase = gamePlayerCompOwner._0024aQD<IGamePlayerCompMissionBase>("Mission");
		_0024WPb = gamePlayerCompOwner._0024aQD<IGamePlayerCompConditionBase>("Condition");
		_0024xPb = gamePlayerCompOwner._0024aQD<IGamePlayerCompProgressRewardBase>("ProgressReward");
		m_random = m_compBasicCtxBase._0024YJD();
		m_operateLog = gamePlayerCompOwner._0024bQD().GetOperateLog();
		if (!_0024yPb)
		{
			_0024oMc();
			_0024sLc();
			_0024dLc();
			_0024bmc();
		}
		m_compEventPipeBase._0024RtD(this);
		_0024wPb.EventOnFaBaoCompInitEnd += () =>
		{
			if (!_0024lmc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
			{
				return;
			}
			foreach (int item in _0024Imc())
			{
				int p = 0;
				if (_0024wPb._0024pTD(item, out p))
				{
					_0024Kmc(item, p);
				}
			}
		};
		m_compBagBase._0024DID((BagItem p1) =>
		{
			if (_0024XPb._0024JkE() != null && p1.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
			{
				bool flag = _0024XPb._0024QKE().Contains(p1.m_itemId);
				_0024XPb._0024rKE(p1.m_itemId);
				if (!flag)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					dictionary.Add(p1.m_itemId.ToString(), 1.ToString());
					int p2 = ((_0024XPb._0024JkE() != null) ? _0024XPb._0024JkE().GameConfId : 0);
					m_operateLog.OutputTearlessGateEventOperateLog(p2, _0024XPb._0024pkE(), "HandbookCollect", 0, 0, dictionary, 0, null);
				}
			}
		}, ItemType.ItemType_TearlessGateSecret, 0);
		_0024xPb._0024LLe(ProgressRewardType.ProgressRewardType_TearlessGateFaBaoFacultyTotalLevel, (int p1) => _0024Mde());
		_0024yPb = true;
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		m_compBasicCtxBase.EventOnWeekRefresh += () =>
		{
			int num = _0024Gde();
			if (num > 0)
			{
				int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint);
				m_compBagBase._0024OiD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_TearlessGate);
			}
			_0024XPb._0024wkE();
			_0024XPb._0024UkE(0);
		};
		m_compBagBase._0024DID((BagItem p1) =>
		{
			if (_0024XPb._0024JkE() != null && p1.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
			{
				for (int i = 0; i < p1.m_count; i++)
				{
					TearlessItem tearlessItem = _0024Xmc(p1.m_itemId);
					if (tearlessItem == null)
					{
						break;
					}
					_0024wLc(tearlessItem._0024lPe());
				}
				_0024XPb._0024IKE(TearlessGateStatType.AddItem, p1.m_itemId, p1.m_count);
			}
		}, ItemType.ItemType_TearlessGateSecret, 0);
		m_compBagBase._0024DID((BagItem p1) =>
		{
			if (_0024XPb._0024JkE() != null && p1.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
			{
				for (int i = 0; i < p1.m_count; i++)
				{
					TearlessItem tearlessItem = _0024Xmc(p1.m_itemId);
					if (tearlessItem == null)
					{
						break;
					}
					_0024wLc(tearlessItem._0024lPe());
				}
				_0024XPb._0024IKE(TearlessGateStatType.AddItem, p1.m_itemId, p1.m_count);
			}
		}, ItemType.ItemType_Item, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint));
		return true;
	}

	protected void _0024dLc(bool p1 = true)
	{
		if (_0024XPb._0024JkE() != null)
		{
			_0024SLc();
			_0024omc();
			_0024dmc();
			_0024Wmc();
			if (p1)
			{
				_0024DMc();
			}
		}
	}

	protected void _0024DLc()
	{
		_0024xmc();
		_0024fmc();
		_0024tLc();
		_0024EMc();
	}

	protected virtual void _0024mpe()
	{
		int num = _0024Gde();
		if (num > 0)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint);
			m_compBagBase._0024OiD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_TearlessGate);
		}
		_0024XPb._0024wkE();
		_0024XPb._0024UkE(0);
	}

	public TearlessGateGridInfo _0024Bde(Grid2D p1)
	{
		return _0024XPb._0024ZkE(p1);
	}

	public bool _0024cde(int p1, List<int> p2, out int p3)
	{
		if (_0024XPb._0024JkE() != null)
		{
			p3 = 12700;
			return false;
		}
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(p1);
		if (configDataTearlessGateGameInfo == null)
		{
			p3 = 12707;
			return false;
		}
		if (!_0024WPb._0024cQD(configDataTearlessGateGameInfo.UnlockCondList, out p3))
		{
			return false;
		}
		if (!m_compBasicCtxBase._0024BJD(TearlessGateHelper._0024knb(p1, _0024XPb._0024ukE())))
		{
			p3 = 2005;
			return false;
		}
		if (p2.Count > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateGameFabaoCount))
		{
			p3 = 12708;
			return false;
		}
		foreach (int item in p2)
		{
			if (ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(item) == null)
			{
				p3 = 12708;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024Cde(out int p1)
	{
		if (_0024XPb._0024JkE() == null)
		{
			p1 = 12709;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024dde(Grid2D p1, out int p2)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024XPb._0024ZkE(p1);
		if (tearlessGateGridInfo == null)
		{
			p2 = 12701;
			return false;
		}
		if (tearlessGateGridInfo.GridState >= TearlessGateGridState.Reveal)
		{
			p2 = 12702;
			return false;
		}
		bool canReveal = false;
		bool isLocked = false;
		_0024ILc(tearlessGateGridInfo.Pos, (TearlessGateGridInfo tearlessGateGridInfo2) =>
		{
			canReveal |= tearlessGateGridInfo2.GridState >= TearlessGateGridState.Reveal;
			isLocked |= tearlessGateGridInfo2.GridType == TearlessGateGridType.Battle && tearlessGateGridInfo2.GridState == TearlessGateGridState.Reveal;
		});
		if (!canReveal)
		{
			p2 = 12704;
			return false;
		}
		if (isLocked)
		{
			p2 = 12705;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024Dde(Grid2D p1, int p2, int p3, out int p4)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024XPb._0024ZkE(p1);
		if (tearlessGateGridInfo == null || !TearlessGateHelper._0024Lnb(tearlessGateGridInfo.GridType))
		{
			p4 = 12701;
			return false;
		}
		if (tearlessGateGridInfo.EventId != p2)
		{
			p4 = 12701;
			return false;
		}
		if (tearlessGateGridInfo.GridType == TearlessGateGridType.Battle && !(tearlessGateGridInfo as TearlessGateBattleGridInfo)._0024Fnb())
		{
			if (tearlessGateGridInfo.GridState != TearlessGateGridState.WaitForComplete)
			{
				p4 = 12722;
				return false;
			}
		}
		else if (tearlessGateGridInfo.GridType == TearlessGateGridType.Choose)
		{
			if (!_0024KLc(tearlessGateGridInfo, p2, p3, out p4))
			{
				return false;
			}
		}
		else if (tearlessGateGridInfo.GridState != TearlessGateGridState.Reveal)
		{
			p4 = 12722;
			return false;
		}
		if (!_0024kLc(p2, p3, out p4))
		{
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024ede(Grid2D p1, List<int> p2, int p3, out int p4)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024XPb._0024ZkE(p1);
		if (tearlessGateGridInfo == null)
		{
			p4 = 12701;
			return false;
		}
		if (tearlessGateGridInfo.GridState != TearlessGateGridState.Reveal)
		{
			p4 = 12703;
			return false;
		}
		TearlessGateGameInfo tearlessGateGameInfo = _0024XPb._0024JkE();
		ConfigDataTearlessGateFatigueRuleInfo tearlessGateFatigueRuleInfo = ConfigDataLoader.Instance.GetTearlessGateFatigueRuleInfo(tearlessGateGameInfo.GameConfId, _0024XPb._0024SkE());
		if (tearlessGateFatigueRuleInfo == null)
		{
			p4 = 12707;
			return false;
		}
		if (!tearlessGateFatigueRuleInfo.CanStartBattle)
		{
			p4 = 12752;
			return false;
		}
		if (tearlessGateGridInfo.GridType == TearlessGateGridType.Battle)
		{
			TearlessGateMonster tearlessGateMonster = _0024sPe(p1);
			if (tearlessGateMonster == null || tearlessGateMonster._0024QNc())
			{
				p4 = 12712;
				return false;
			}
			if (tearlessGateMonster._0024uNc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanBattle))
			{
				p4 = 12716;
				return false;
			}
			if (p2 != null && p2.Count > 0)
			{
				if (_0024BMc())
				{
					p4 = 12739;
					return false;
				}
				if (p2.Distinct().ToList().Count != p2.Count)
				{
					p4 = 12713;
					return false;
				}
				foreach (int item in p2)
				{
					ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(item);
					if (configDataTearlessGateItemInfo == null || configDataTearlessGateItemInfo.ItemType != TearlessGateItemType.TearlessGateItemType_BattleActive)
					{
						p4 = 12714;
						return false;
					}
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item);
					if (!m_compBagBase._0024YiD(configDataItemInfo.ItemType, item, 1))
					{
						p4 = 12715;
						return false;
					}
				}
			}
		}
		else
		{
			if (tearlessGateGridInfo.GridType != TearlessGateGridType.Choose)
			{
				p4 = 12710;
				return false;
			}
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(tearlessGateGridInfo.EventId);
			if (configDataTearlessGateEventInfo == null)
			{
				p4 = 12707;
				return false;
			}
			ConfigDataTearlessGateChooseEventInfo chooseEventInfo = configDataTearlessGateEventInfo.ChooseEventInfo;
			if (chooseEventInfo == null)
			{
				p4 = 12707;
				return false;
			}
			if (p3 < 0 || p3 >= chooseEventInfo.ChooseEffectList.Count)
			{
				p4 = 12708;
				return false;
			}
			ConfigDataTearlessGateChooseEventEffectInfo configDataTearlessGateChooseEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventEffectInfo(chooseEventInfo.ChooseEffectList.get_Item(p3));
			if (configDataTearlessGateChooseEventEffectInfo == null)
			{
				p4 = 12707;
				return false;
			}
			if (configDataTearlessGateChooseEventEffectInfo.EffectType != TearlessGateChooseEventEffectType.TearlessGateChooseEventEffectType_EnterBattle)
			{
				p4 = 12708;
				return false;
			}
			if (p2.Count > 0)
			{
				p4 = 12714;
				return false;
			}
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p4 = 8946;
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024Ede(out int p1)
	{
		List<ConfigDataTearlessGateWeeklyRewardRuleInfo> tearlessGateWeeklyRewardRuleInfos = ConfigDataLoader.Instance.GetTearlessGateWeeklyRewardRuleInfos();
		if (tearlessGateWeeklyRewardRuleInfos == null)
		{
			p1 = 12707;
			return false;
		}
		int num = _0024Gde();
		List<int> list = new List<int>();
		foreach (ConfigDataTearlessGateWeeklyRewardRuleInfo item in tearlessGateWeeklyRewardRuleInfos)
		{
			if (num >= item.MinScore && !_0024XPb._0024vkE().Contains(item.Index))
			{
				list.Add(item.Index);
			}
		}
		if (list.Count == 0)
		{
			p1 = 12750;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024fde(Grid2D p1, out int p2)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024XPb._0024ZkE(p1);
		if (tearlessGateGridInfo == null || tearlessGateGridInfo.GridType != TearlessGateGridType.EnterHiddenLevel)
		{
			p2 = 12701;
			return false;
		}
		if (_0024XPb._0024NkE() >= 16)
		{
			p2 = 12708;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024Fde(Grid2D p1, out int p2)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024XPb._0024ZkE(p1);
		if (tearlessGateGridInfo == null || tearlessGateGridInfo.GridType != TearlessGateGridType.ExitHiddenLevel)
		{
			p2 = 12701;
			return false;
		}
		if (_0024XPb._0024NkE() <= 0)
		{
			p2 = 12708;
			return false;
		}
		p2 = 0;
		return true;
	}

	public HashSet<int> _0024gde()
	{
		return _0024XPb._0024rkE();
	}

	public int _0024Gde()
	{
		return m_compBagBase._0024liD<BagItem>(ItemType.ItemType_Item, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint))?.m_count ?? 0;
	}

	public bool _0024Hde(Grid2D p1, int p2, int p3, out TearlessGateStoreItem p4, out int p5)
	{
		p5 = 0;
		p4 = null;
		TearlessGateGridInfo tearlessGateGridInfo = _0024XPb._0024ZkE(p1);
		if (tearlessGateGridInfo == null)
		{
			p5 = 12701;
			return false;
		}
		if (!(tearlessGateGridInfo is TearlessGateRandomShopGridInfo tearlessGateRandomShopGridInfo))
		{
			p5 = 12701;
			return false;
		}
		if (tearlessGateRandomShopGridInfo.GridState == TearlessGateGridState.Init)
		{
			p5 = 12703;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p5 = 3001;
			return false;
		}
		if (p3 != 1)
		{
			p5 = 5006;
			return false;
		}
		p4 = tearlessGateRandomShopGridInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem) => tearlessGateStoreItem.Id == p2);
		if (p4 == null)
		{
			p5 = 5001;
			return false;
		}
		ConfigDataTearlessGateRandomStoreItemInfo configDataTearlessGateRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(p4.StoreId);
		if (configDataTearlessGateRandomStoreItemInfo == null)
		{
			p5 = 5001;
			return false;
		}
		if (configDataTearlessGateRandomStoreItemInfo.SellNumMax != 0 && p4.SellNum >= configDataTearlessGateRandomStoreItemInfo.SellNumMax)
		{
			p5 = 5003;
			return false;
		}
		if (configDataTearlessGateRandomStoreItemInfo.SellNumMax != 0 && p4.SellNum + p3 > configDataTearlessGateRandomStoreItemInfo.SellNumMax)
		{
			p5 = 5007;
			return false;
		}
		int num = _0024hde();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			if (!m_compBagBase._0024YiD(needItem.ItemType, needItem.ItemId, count * p3))
			{
				p5 = 5603;
				return false;
			}
		}
		return true;
	}

	public bool _0024ide(out int p1)
	{
		p1 = 0;
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024XPb._0024EKE();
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
				p1 = configDataTearlessGateRandomStoreInitRuleInfo.RefreshPrices.get_Item(tearlessGateResidentShopInfo.RefreshNum);
			}
			else
			{
				p1 = configDataTearlessGateRandomStoreInitRuleInfo.RefreshPrices.get_Item(configDataTearlessGateRandomStoreInitRuleInfo.RefreshPrices.Count - 1);
			}
		}
		return true;
	}

	public bool _0024Ide(out int p1)
	{
		p1 = 0;
		int p2 = 0;
		if (!_0024ide(out p2))
		{
			p1 = 12759;
			return false;
		}
		if (p2 > 0)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateFishCoin);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			if (configDataItemInfo == null)
			{
				p1 = 3003;
				return false;
			}
			if (!m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataConfigableConstInt, p2))
			{
				p1 = 12760;
				return false;
			}
		}
		return true;
	}

	public bool _0024jde(int p1, int p2, out TearlessGateStoreItem p3, out int p4)
	{
		p4 = 0;
		p3 = null;
		TearlessGateResidentShopInfo tearlessGateResidentShopInfo = _0024XPb._0024EKE();
		if (tearlessGateResidentShopInfo == null)
		{
			p4 = 12756;
			return false;
		}
		p3 = tearlessGateResidentShopInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem) => tearlessGateStoreItem.Id == p1);
		if (p3 == null)
		{
			p4 = 5001;
			return false;
		}
		ConfigDataTearlessGateRandomStoreItemInfo configDataTearlessGateRandomStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(p3.StoreId);
		if (configDataTearlessGateRandomStoreItemInfo == null)
		{
			p4 = 5001;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p4 = 3001;
			return false;
		}
		if (p2 <= 0)
		{
			p4 = 5006;
			return false;
		}
		if (configDataTearlessGateRandomStoreItemInfo.SellNumMax != 0 && p3.SellNum >= configDataTearlessGateRandomStoreItemInfo.SellNumMax)
		{
			p4 = 5003;
			return false;
		}
		if (configDataTearlessGateRandomStoreItemInfo.SellNumMax != 0 && p3.SellNum + p2 > configDataTearlessGateRandomStoreItemInfo.SellNumMax)
		{
			p4 = 5007;
			return false;
		}
		int num = _0024hde();
		foreach (ItemInfo needItem in configDataTearlessGateRandomStoreItemInfo.NeedItems)
		{
			int count = needItem.Count;
			count = num * count / 100;
			if (!m_compBagBase._0024YiD(needItem.ItemType, needItem.ItemId, count * p2))
			{
				p4 = 12757;
				return false;
			}
		}
		return true;
	}

	public int _0024hde()
	{
		return _0024Pmc();
	}

	public void _0024eLc()
	{
		m_pbResultInfoList.Clear();
	}

	public void _0024Mpe()
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024XPb._0024JkE();
		if (tearlessGateGameInfo == null)
		{
			return;
		}
		int num = _0024pLc(tearlessGateGameInfo.GameConfId, 0);
		_0024XPb._0024TkE(-num);
		int p = m_compBattleBase._0024KKd(1);
		int p2 = m_compBattleBase._0024KKd(2);
		int p3 = m_compBattleBase._0024KKd(3);
		int p4 = m_compBattleBase._0024KKd(4);
		TearlessGateGridInfo tearlessGateGridInfo = _0024XPb._0024ZkE(new Grid2D(p, p2));
		if (tearlessGateGridInfo != null)
		{
			ConfigDataTearlessGateBattleEventInfo configDataTearlessGateBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(p4);
			if (configDataTearlessGateBattleEventInfo != null)
			{
				int p5 = _0024XPb._0024pkE();
				bool p6 = configDataTearlessGateBattleEventInfo.MonsterType == TearlessGateMonsterType.TearlessGateMonsterType_Elite || configDataTearlessGateBattleEventInfo.MonsterType == TearlessGateMonsterType.TearlessGateMonsterType_Boss;
				TearlessGateEventType p7 = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(tearlessGateGridInfo.EventId)?.EventType ?? TearlessGateEventType.TearlessGateEventType_Invalid;
				m_operateLog.OutputTearlessGateBattleOperateLog(tearlessGateGameInfo.GameConfId, p5, p7, tearlessGateGridInfo.EventId, p3, p6, null, null, p9: false, 0, -num, null);
			}
		}
	}

	public Dictionary<int, int> _0024npe(Grid2D p1, int p2)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (!(_0024XPb._0024ZkE(p1) is TearlessGateBattleGridInfo { MaxHp: not 0 } tearlessGateBattleGridInfo))
		{
			return dictionary;
		}
		TearlessGateGameInfo tearlessGateGameInfo = _0024XPb._0024JkE();
		if (tearlessGateGameInfo == null)
		{
			return dictionary;
		}
		int p3 = Math.Max(1, (int)(long)(new Fix64(tearlessGateBattleGridInfo.Hp) * Formula.Fix64_100 / new Fix64(tearlessGateBattleGridInfo.MaxHp)));
		ConfigDataTearlessGateBattleGridHpRuleInfo tearlessGateBattleGridHpRuleInfo = ConfigDataLoader.Instance.GetTearlessGateBattleGridHpRuleInfo(tearlessGateGameInfo.GameConfId, p3);
		if (tearlessGateBattleGridHpRuleInfo == null)
		{
			return dictionary;
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p2);
		if (configDataBattleSceneInfo == null)
		{
			return dictionary;
		}
		foreach (BattleSceneActorSetupInfo charActorSetup in configDataBattleSceneInfo.CharActorSetups)
		{
			if (BattleCampHelper._0024gEb((BattleTeamType)charActorSetup.TeamType) == BattleCamp.Defend)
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
						if (BattleCampHelper._0024gEb((BattleTeamType)configDataBattleSceneActionInfo.Param1.get_Item(i)) != BattleCamp.Defend || configDataBattleSceneActionInfo.Param10.Count <= i)
						{
							continue;
						}
						int num = configDataBattleSceneActionInfo.Param10.get_Item(i);
						if (num > 0)
						{
							int num2 = configDataBattleSceneActionInfo.Param9.get_Item(i);
							for (int j = 0; j < num2; j++)
							{
								int key = num + j;
								dictionary.set_Item(key, tearlessGateBattleGridHpRuleInfo.InternalHpPercent * 100);
							}
						}
					}
				}
			}
		}
		return dictionary;
	}

	public void _0024Npe(Grid2D p1, List<int> p2, List<int> p3)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024XPb._0024JkE();
		if (tearlessGateGameInfo != null)
		{
			ConfigDataTearlessGateFatigueRuleInfo tearlessGateFatigueRuleInfo = ConfigDataLoader.Instance.GetTearlessGateFatigueRuleInfo(tearlessGateGameInfo.GameConfId, _0024XPb._0024SkE());
			if (tearlessGateFatigueRuleInfo != null && tearlessGateFatigueRuleInfo.BattleAssistId > 0)
			{
				p2.Add(tearlessGateFatigueRuleInfo.BattleAssistId);
			}
			_0024Zmc(_0024XPb._0024xkE(), TearlessGateItemType.TearlessGateItemType_BattleActive, ref p2, ref p3);
			IEnumerable<BagItem> p4 = m_compBagBase._0024miD<BagItem>(ItemType.ItemType_TearlessGateSecret);
			_0024aMc(p4, TearlessGateItemType.TearlessGateItemType_BattlePassive, ref p2, ref p3);
			_0024ELc(p1, ref p2, ref p3);
			_0024Mmc(ref p2, ref p3);
		}
	}

	public int _0024ope()
	{
		int num = 0;
		TearlessGateGridInfo[,] array = _0024XPb._0024zkE();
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

	private void _0024ELc(Grid2D p1, ref List<int> p2, ref List<int> p3)
	{
		TearlessGateMonster tearlessGateMonster = _0024sPe(p1);
		if (tearlessGateMonster == null)
		{
			return;
		}
		foreach (TearlessGateMonster value in _0024gMc().Values)
		{
			if (value._0024PNc().GridState != TearlessGateGridState.Reveal || value._0024QNc())
			{
				continue;
			}
			List<TearlessGateBufMonsterBattleAssist> list = value._0024RNc<TearlessGateBufMonsterBattleAssist>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_BattleAssist);
			if (list == null)
			{
				continue;
			}
			foreach (TearlessGateBufMonsterBattleAssist item in list)
			{
				if (item._0024Unc(tearlessGateMonster))
				{
					p3.Add(item._0024vnc());
				}
			}
		}
	}

	protected bool _0024fLc(TearlessGateGridType p1, Grid2D? p2 = null)
	{
		return _0024FLc((TearlessGateGridInfo tearlessGateGridInfo) =>
		{
			if (tearlessGateGridInfo != null && tearlessGateGridInfo.GridType == p1)
			{
				if (p2.HasValue)
				{
					Grid2D? grid2D = p2;
					Grid2D pos = tearlessGateGridInfo.Pos;
					if (grid2D.HasValue && (!grid2D.HasValue || Grid2D._0024hFb(grid2D.GetValueOrDefault(), pos)))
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

	protected bool _0024FLc(Func<TearlessGateGridInfo, bool> p1)
	{
		TearlessGateGridInfo[,] array = _0024pPe();
		foreach (TearlessGateGridInfo arg in array)
		{
			if (!p1(arg))
			{
				return false;
			}
		}
		return true;
	}

	protected int _0024gLc(Func<TearlessGateGridInfo, bool> p1)
	{
		int num = 0;
		TearlessGateGridInfo[,] array = _0024pPe();
		foreach (TearlessGateGridInfo arg in array)
		{
			if (p1(arg))
			{
				num++;
			}
		}
		return num;
	}

	protected bool _0024GLc(Func<TearlessGateGridInfo, bool> p1)
	{
		TearlessGateGridInfo[,] array = _0024pPe();
		foreach (TearlessGateGridInfo arg in array)
		{
			if (p1(arg))
			{
				return true;
			}
		}
		return false;
	}

	protected IEnumerable<TearlessGateGridInfo> _0024hLc(Grid2D p1, int p2)
	{
		ConfigDataTearlessGateGridFilterInfo configDataTearlessGateGridFilterInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGridFilterInfo(p2);
		if (configDataTearlessGateGridFilterInfo == null)
		{
			yield break;
		}
		TearlessGateGridInfo[,] array = _0024pPe();
		if (array.Length == 0)
		{
			yield break;
		}
		TearlessGateGridInfo tearlessGateGridInfo = _0024XPb._0024ZkE(p1);
		if (tearlessGateGridInfo == null && (configDataTearlessGateGridFilterInfo.FilterType == TearlessGateGridFilterType.TearlessGateGridFilterType_Target || configDataTearlessGateGridFilterInfo.FilterType == TearlessGateGridFilterType.TearlessGateGridFilterType_TargetAdjacent || configDataTearlessGateGridFilterInfo.FilterType == TearlessGateGridFilterType.TearlessGateGridFilterType_TargetSurround))
		{
			_0024qrB("GetGridInfos pos=null filterId=" + p2);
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
			foreach (TearlessGateGridInfo item in _0024HLc(p1))
			{
				yield return item;
			}
			break;
		case TearlessGateGridFilterType.TearlessGateGridFilterType_TargetSurround:
		{
			for (int i = 0; i < SurroundDirsX.Length; i++)
			{
				TearlessGateGridInfo tearlessGateGridInfo2 = _0024XPb._0024ZkE(new Grid2D(p1.X + SurroundDirsX[i], p1.Y + SurroundDirsY[i]));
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
			SkillFormType p3 = (SkillFormType)configDataTearlessGateGridFilterInfo.P1;
			if (p3 != SkillFormType.SkillFormType_All && tearlessGateGridInfo == null)
			{
				_0024qrB("GetGridInfos pos=null filterId=" + p2);
				break;
			}
			ListUsePool<TearlessGateGridInfo> listUsePool = SkillFormHelper._0024Dy(this, tearlessGateGridInfo, p3);
			foreach (TearlessGateGridInfo item2 in listUsePool)
			{
				yield return item2;
			}
			listUsePool._0024if();
			break;
		}
		}
	}

	protected IEnumerable<TearlessGateGridInfo> _0024HLc(Grid2D p1)
	{
		if (_0024pPe().Length == 0)
		{
			yield break;
		}
		for (int i = 0; i < AdjacentDirsX.Length; i++)
		{
			TearlessGateGridInfo tearlessGateGridInfo = _0024XPb._0024ZkE(new Grid2D(p1.X + AdjacentDirsX[i], p1.Y + AdjacentDirsY[i]));
			if (tearlessGateGridInfo != null)
			{
				yield return tearlessGateGridInfo;
			}
		}
	}

	protected void _0024iLc(Action<TearlessGateGridInfo> p1)
	{
		TearlessGateGridInfo[,] array = _0024pPe();
		foreach (TearlessGateGridInfo obj in array)
		{
			p1(obj);
		}
	}

	protected void _0024ILc(Grid2D p1, Action<TearlessGateGridInfo> p2)
	{
		foreach (TearlessGateGridInfo item in _0024HLc(p1))
		{
			p2(item);
		}
	}

	protected bool _0024jLc(List<TearlessGateCondInfo> p1, out int p2)
	{
		foreach (TearlessGateCondInfo item in p1)
		{
			if (item == null || item.Type == TearlessGateConditionType.TearlessGateConditionType_None)
			{
				continue;
			}
			switch (item.Type)
			{
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEvent:
				if (_0024XPb._0024KKE(TearlessGateStatType.CompleteEvent, item.P1) < item.P2)
				{
					p2 = 12720;
					return false;
				}
				break;
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEventWithType:
			{
				TearlessGateGameInfo tearlessGateGameInfo = _0024XPb._0024JkE();
				if (tearlessGateGameInfo == null || tearlessGateGameInfo.StatInfo == null)
				{
					p2 = 12720;
					return false;
				}
				int num = 0;
				foreach (KeyValuePair<int, int> item2 in _0024XPb._0024lKE(TearlessGateStatType.CompleteEvent))
				{
					ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(item2.Key);
					if (configDataTearlessGateEventInfo != null && configDataTearlessGateEventInfo.EventType == (TearlessGateEventType)item.P1 && (item.P1 != 7 || item.P2 == 0 || (configDataTearlessGateEventInfo.BattleEventInfo != null && configDataTearlessGateEventInfo.BattleEventInfo.MonsterType == (TearlessGateMonsterType)item.P2)))
					{
						num += item2.Value;
					}
				}
				if (num < item.P3)
				{
					p2 = 12720;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEventLessThan:
				if (_0024XPb._0024KKE(TearlessGateStatType.CompleteEvent, item.P1) > item.P2)
				{
					p2 = 12720;
					return false;
				}
				break;
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEventCurLevel:
				if (_0024XPb._0024oKE(TearlessGateStatType.CompleteEventCurLevel, item.P1) < item.P2)
				{
					p2 = 12720;
					return false;
				}
				break;
			case TearlessGateConditionType.TearlessGateConditionType_CompleteEventWithTypeCurLevel:
			{
				TearlessGateGameInfo tearlessGateGameInfo3 = _0024XPb._0024JkE();
				if (tearlessGateGameInfo3 == null || tearlessGateGameInfo3.StatInfo == null)
				{
					p2 = 12709;
					return false;
				}
				int num3 = 0;
				foreach (KeyValuePair<int, int> item3 in _0024XPb._0024OKE(TearlessGateStatType.CompleteEventCurLevel))
				{
					ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(item3.Key);
					if (configDataTearlessGateEventInfo2 != null && configDataTearlessGateEventInfo2.EventType == (TearlessGateEventType)item.P1 && (item.P1 != 7 || item.P2 == 0 || (configDataTearlessGateEventInfo2.BattleEventInfo != null && configDataTearlessGateEventInfo2.BattleEventInfo.MonsterType == (TearlessGateMonsterType)item.P2)))
					{
						num3 += item3.Value;
					}
				}
				if (num3 < item.P3)
				{
					p2 = 12720;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_PlaceEvent:
			{
				TearlessGateGameInfo tearlessGateGameInfo2 = _0024XPb._0024JkE();
				if (tearlessGateGameInfo2 == null || tearlessGateGameInfo2.StatInfo == null)
				{
					p2 = 12709;
					return false;
				}
				int num2 = _0024XPb._0024KKE(TearlessGateStatType.ServerOnlyPlaceEvent, item.P1);
				if ((item.P2 == 1 && num2 <= item.P3) || (item.P2 == 2 && num2 >= item.P3) || item.P2 == 3)
				{
					p2 = 12755;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_CompleteAllEventWithTypeCurGrids:
			{
				TearlessGateGridType tearlessGateGridType = TearlessGateHelper._0024Qnb((TearlessGateEventType)item.P1);
				TearlessGateGridInfo[,] array = _0024XPb._0024zkE();
				foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
				{
					if (tearlessGateGridInfo != null && tearlessGateGridInfo.GridType == tearlessGateGridType && tearlessGateGridInfo.GridState < TearlessGateGridState.Complete)
					{
						p2 = 12720;
						return false;
					}
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_ItemCount:
			{
				int p3 = 0;
				BagItem bagItem = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_TearlessGateSecret, item.P1);
				if (bagItem != null)
				{
					p3 = bagItem.m_count;
				}
				if (!_0024JLc(item.P2, p3, item.P3))
				{
					p2 = 3002;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_FabaoLevel:
			{
				int p4 = 0;
				_0024wPb._0024pTD(item.P1, out p4);
				if (!_0024JLc(item.P2, p4, item.P3))
				{
					p2 = 12723;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_CarryFabao:
			{
				List<int> list = _0024XPb._0024UKE();
				if (list.Count == 0 || (item.P1 != 0 && !list.Contains(item.P1)))
				{
					p2 = 12764;
					return false;
				}
				break;
			}
			case TearlessGateConditionType.TearlessGateConditionType_Mission:
			{
				bool flag = item.P2 == 1;
				if (m_compMissionBase._0024tyD(item.P1) != flag)
				{
					p2 = 4605;
					return false;
				}
				break;
			}
			}
		}
		p2 = 0;
		return true;
	}

	protected bool _0024JLc(int p1, int p2, int p3)
	{
		return p1 switch
		{
			0 => true, 
			1 => p2 >= p3, 
			2 => p2 > p3, 
			3 => p2 <= p3, 
			4 => p2 < p3, 
			5 => p2 == p3, 
			6 => p2 != p3, 
			_ => false, 
		};
	}

	protected bool _0024kLc(int p1, int p2, out int p3)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1);
		if (configDataTearlessGateEventInfo == null)
		{
			p3 = 12707;
			return false;
		}
		if (!_0024jLc(configDataTearlessGateEventInfo.CompleteCondInfoList, out p3))
		{
			return false;
		}
		switch (configDataTearlessGateEventInfo.EventType)
		{
		case TearlessGateEventType.TearlessGateEventType_Drop:
			if (m_compBagBase._0024TiD())
			{
				p3 = 3001;
				return false;
			}
			break;
		case TearlessGateEventType.TearlessGateEventType_Cost:
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataTearlessGateEventInfo.Param1);
			if (!m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataTearlessGateEventInfo.Param1, configDataTearlessGateEventInfo.Param2))
			{
				p3 = 12711;
				return false;
			}
			break;
		}
		case TearlessGateEventType.TearlessGateEventType_ChangeFatigue:
			if (configDataTearlessGateEventInfo.Param1 < 0 && _0024XPb._0024SkE() + configDataTearlessGateEventInfo.Param1 < 0)
			{
				p3 = 12762;
				return false;
			}
			break;
		case TearlessGateEventType.TearlessGateEventType_ChangeFabaoEnergy:
			if (configDataTearlessGateEventInfo.Param1 < 0 && _0024XPb._0024vKE() + configDataTearlessGateEventInfo.Param1 < 0)
			{
				p3 = 12763;
				return false;
			}
			break;
		case TearlessGateEventType.TearlessGateEventType_ChangeItemRarity:
		{
			ConfigDataTearlessGateChangeItemRarityPoolInfo changeItemRarityPoolInfo = configDataTearlessGateEventInfo.ChangeItemRarityPoolInfo;
			HashSet<int> hashSet = new HashSet<int>(from bagItem in m_compBagBase._0024miD<BagItem>(ItemType.ItemType_TearlessGateSecret)
				select bagItem.m_itemId);
			HashSet<int> hashSet2 = new HashSet<int>(changeItemRarityPoolInfo.ToItemIdSet);
			hashSet2.ExceptWith(hashSet);
			hashSet.IntersectWith(changeItemRarityPoolInfo.FromItemIdSet);
			if (hashSet.Count < configDataTearlessGateEventInfo.Param1 || hashSet2.Count < configDataTearlessGateEventInfo.Param1)
			{
				p3 = 12711;
				return false;
			}
			break;
		}
		}
		p3 = 0;
		return true;
	}

	protected bool _0024KLc(TearlessGateGridInfo p1, int p2, int p3, out int p4)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p2);
		if (configDataTearlessGateEventInfo == null)
		{
			p4 = 12707;
			return false;
		}
		ConfigDataTearlessGateChooseEventInfo chooseEventInfo = configDataTearlessGateEventInfo.ChooseEventInfo;
		if (chooseEventInfo == null)
		{
			p4 = 12707;
			return false;
		}
		if (!(p1 is TearlessGateChooseGridInfo tearlessGateChooseGridInfo))
		{
			p4 = 12708;
			return false;
		}
		if (p1.GridState == TearlessGateGridState.WaitForComplete && p3 != tearlessGateChooseGridInfo.ChosenIdx)
		{
			p4 = 12708;
			return false;
		}
		if (p3 < 0 || p3 >= chooseEventInfo.ChooseEffectList.Count)
		{
			p4 = 12708;
			return false;
		}
		ConfigDataTearlessGateChooseEventEffectInfo configDataTearlessGateChooseEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventEffectInfo(chooseEventInfo.ChooseEffectList.get_Item(p3));
		if (configDataTearlessGateChooseEventEffectInfo == null)
		{
			p4 = 12707;
			return false;
		}
		if (p1.GridState == TearlessGateGridState.Reveal)
		{
			if (configDataTearlessGateChooseEventEffectInfo.EffectType == TearlessGateChooseEventEffectType.TearlessGateChooseEventEffectType_EnterBattle)
			{
				p4 = 12753;
				return false;
			}
		}
		else
		{
			if (p1.GridState != TearlessGateGridState.WaitForComplete)
			{
				p4 = 12722;
				return false;
			}
			if (configDataTearlessGateChooseEventEffectInfo.EffectType != TearlessGateChooseEventEffectType.TearlessGateChooseEventEffectType_EnterBattle)
			{
				p4 = 12708;
				return false;
			}
		}
		switch (configDataTearlessGateChooseEventEffectInfo.EffectType)
		{
		case TearlessGateChooseEventEffectType.TearlessGateChooseEventEffectType_TriggerEvent:
			if (!_0024kLc(configDataTearlessGateChooseEventEffectInfo.P1, int.MinValue, out p4))
			{
				return false;
			}
			break;
		case TearlessGateChooseEventEffectType.TearlessGateChooseEventEffectType_EnterBattle:
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(configDataTearlessGateChooseEventEffectInfo.P1);
			if (configDataTearlessGateEventInfo2 == null)
			{
				p4 = 12707;
				return false;
			}
			if (configDataTearlessGateEventInfo2.BattleEventInfo == null)
			{
				p4 = 12707;
				return false;
			}
			if (!_0024kLc(configDataTearlessGateChooseEventEffectInfo.P1, int.MinValue, out p4))
			{
				return false;
			}
			break;
		}
		}
		p4 = 0;
		return true;
	}

	protected void _0024lLc(TearlessGateGameInfo p1)
	{
		_0024XPb._0024KkE(p1);
		_0024dLc(p1: false);
		int num = TearlessGateHelper._0024knb(p1.GameConfId, _0024XPb._0024ukE());
		if (num > 0)
		{
			m_compBasicCtxBase._0024DkD(-num, GameFunctionType.GameFunctionType_JiuruTower, p3: false, p1.GameConfId.ToString());
		}
		_0024XPb._0024UkE(_0024XPb._0024ukE() + 1);
	}

	protected void _0024LLc()
	{
		int p = ((_0024XPb._0024LkE() == null) ? _0024XPb._0024pkE() : (_0024XPb._0024pkE() - 1));
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.TearlessGateCompleteGame, _0024XPb._0024kkE(), p));
		_0024XPb._0024KkE(null);
		_0024DLc();
	}

	protected void _0024mLc(Grid2D p1, List<int> p2, int p3)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024XPb._0024ZkE(p1);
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
			ConfigDataTearlessGateChooseEventEffectInfo configDataTearlessGateChooseEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventEffectInfo(configDataTearlessGateEventInfo.ChooseEventInfo.ChooseEffectList.get_Item(p3));
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(configDataTearlessGateChooseEventEffectInfo.P1);
			battleSceneId = configDataTearlessGateEventInfo2.BattleEventInfo.BattleSceneId;
			iD = configDataTearlessGateEventInfo2.BattleEventInfo.ID;
			_0024XPb._0024BKE(p1, p3);
		}
		m_compBattleBase._0024LKd(BattleType.BattleType_TearlessGate, tearlessGateGridInfo.EventId, p1.X, p1.Y, p3, iD, battleSceneId);
		_0024XPb._0024WkE(p2);
		m_operateLog.OutputFightOperateLog(tearlessGateGridInfo.EventId, BattleType.BattleType_TearlessGate, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024MLc(Grid2D p1, bool p2, int p3, List<int> p4, List<int> p5, List<int> p6)
	{
		TearlessGateGridInfo tearlessGateGridInfo = _0024XPb._0024ZkE(p1);
		_0024XPb._0024TkE(-p3);
		if (p2)
		{
			if (p6 != null)
			{
				foreach (int item in p6)
				{
					m_compBattleBase._0024YKd(item);
				}
			}
			_0024XPb._0024skE(p5);
			if (_0024XPb._0024xkE().Any())
			{
				foreach (int item2 in _0024XPb._0024xkE())
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2);
					m_compBagBase._0024OiD(configDataItemInfo.ItemType, item2, 1, GameFunctionType.GameFunctionType_TearlessGate);
				}
				_0024XPb._0024XkE();
			}
			_0024XPb._0024bKE(p1, TearlessGateGridState.WaitForComplete);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.TearlessGateVictory, _0024XPb._0024kkE(), tearlessGateGridInfo.EventId));
		}
		m_compBattleBase._0024rKd();
	}

	protected void _0024nLc(List<int> p1)
	{
		foreach (int item in p1)
		{
			ConfigDataTearlessGateWeeklyRewardRuleInfo configDataTearlessGateWeeklyRewardRuleInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateWeeklyRewardRuleInfo(item);
			_0024XPb._0024VkE(configDataTearlessGateWeeklyRewardRuleInfo.Index);
		}
	}

	protected void _0024NLc()
	{
		int num = _0024XPb._0024NkE();
		int num2 = num - 1;
		_0024HMc(num, num2);
		_0024XPb._0024okE(num2);
	}

	protected void _0024oLc(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(p1) != null)
		{
			_0024XPb._0024IKE(TearlessGateStatType.CompleteEvent, p1);
			_0024XPb._0024mKE(TearlessGateStatType.CompleteEventCurLevel, p1);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.TearlessGateCompleteEvent, _0024XPb._0024kkE(), p1));
		}
	}

	public void _0024Ope(TearlessGateResultInfo p1)
	{
		if (p1 != null)
		{
			m_pbResultInfoList.Add(PBTransformer._0024BGB(p1));
		}
	}

	protected bool _0024OLc()
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024XPb._0024JkE();
		if (tearlessGateGameInfo != null)
		{
			return tearlessGateGameInfo.LevelInfos.Count > tearlessGateGameInfo.CurLevelIndex + 1;
		}
		return false;
	}

	protected int _0024pLc(int p1, int p2)
	{
		int p3 = ConfigDataLoader.Instance.GetTearlessGateFatigueCost(p1, p2);
		List<TearlessGateBufBattleCostFatigueFix> list = _0024yLc<TearlessGateBufBattleCostFatigueFix>(TearlessGateBufFuncType.TearlessGateBufFuncType_BattleCostFatigueFix);
		if (list != null)
		{
			foreach (TearlessGateBufBattleCostFatigueFix item in list)
			{
				item._0024Tnc(ref p3);
			}
		}
		return p3;
	}

	protected virtual void _0024ppe()
	{
	}

	protected virtual void _0024Ppe()
	{
		_0024EMc();
		_0024qPe();
		_0024YLc();
		_0024XPb._0024pKE();
		m_compEventPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.TearlessGateCompleteLevel, _0024XPb._0024kkE(), _0024XPb._0024pkE(), 0, 0, 0, 0, _0024XPb._0024UKE()));
	}

	protected void _0024PLc(Grid2D p1, int p2)
	{
		_0024rLc();
		m_context.SelectGrid = p1;
		m_context.UseItemId = p2;
	}

	protected void _0024qLc(Grid2D p1, int p2, int p3)
	{
		_0024rLc();
		m_context.UseFaBaoId = p2;
		m_context.SelectGrid = p1;
		m_context.UseItemId = p3;
	}

	protected void _0024QLc(Grid2D p1)
	{
		_0024rLc();
		m_context.SelectGrid = p1;
	}

	protected void _0024rLc()
	{
		m_context.SelectGrid = Grid2D.Null;
		m_context.UseItemId = 0;
		m_context.UseFaBaoId = 0;
		m_context.CurrDamageTarget = Grid2D.Null;
		m_context.CurrDamageId = 0;
		m_context.MonsterDeadCount = 0;
		m_context.Targets.Clear();
	}

	public void _0024qpe(int p1, List<TearlessGateBattleGridInfo> p2)
	{
		m_context.CurrDamageId = p1;
		m_context.Targets.Clear();
		m_context.Targets.AddRange(p2);
	}

	public void _0024Qpe(int p1, Grid2D p2)
	{
		m_context.CurrDamageId = p1;
		m_context.CurrDamageTarget = p2;
	}

	public Grid2D _0024rpe()
	{
		if (Grid2D._0024HFb(m_context.CurrDamageTarget, Grid2D.Null))
		{
			return m_context.CurrDamageTarget;
		}
		return m_context.SelectGrid;
	}

	public int _0024Rpe()
	{
		return m_context.UseItemId;
	}

	protected void _0024RLc(int p1 = 1)
	{
		m_context.MonsterDeadCount += p1;
	}

	public TearlessGateOptContext _0024spe()
	{
		return m_context;
	}

	public virtual void _0024Spe(int p1, int p2, int p3 = 1)
	{
	}

	public virtual bool _0024tpe()
	{
		return false;
	}

	public Random _0024Tpe()
	{
		return m_compBasicCtxBase._0024YJD();
	}

	public int _0024upe()
	{
		return _0024XPb._0024pkE();
	}

	public virtual void _0024Upe(Grid2D p1, int p2)
	{
	}

	public virtual TearlessGateGridInfo _0024vpe(int p1, List<Grid2D> p2)
	{
		return null;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.CompleteMission:
			_0024nmc(((GameEventDefault)p1).m_p1);
			break;
		case GameEventIdDefine.FaBaoLevelUp:
		{
			GameEventDefault gameEventDefault = p1 as GameEventDefault;
			_0024Nmc(gameEventDefault.m_p1, gameEventDefault.m_p2);
			break;
		}
		}
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024YPb;
	}

	public int _0024Vpe(TearlessGateStatType p1)
	{
		return _0024XPb._0024kKE(p1);
	}

	public int _0024wpe(TearlessGateStatType p1, int p2)
	{
		return _0024XPb._0024KKE(p1, p2);
	}

	public int _0024Wpe(TearlessGateStatType p1, int p2)
	{
		return _0024XPb._0024oKE(p1, p2);
	}

	private void _0024xpe(string p1, params object[] p2)
	{
		_0024OrB(p1, p2);
	}

	void IGamePlayerTearlessGateEnv._0024qqe(string p1, params object[] p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xpe
		this._0024xpe(p1, p2);
	}

	private void _0024Xpe(string p1, params object[] p2)
	{
		_0024qrB(p1, p2);
	}

	void IGamePlayerTearlessGateEnv._0024Qqe(string p1, params object[] p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Xpe
		this._0024Xpe(p1, p2);
	}

	public void _0024ype()
	{
		_0024XPb._0024KkE(null);
		_0024XPb._0024wkE();
		_0024XPb._0024UkE(0);
		int num = _0024Gde();
		if (num > 0)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateWeeklyPoint);
			m_compBagBase._0024OiD(ItemType.ItemType_Item, configDataConfigableConstInt, num, GameFunctionType.GameFunctionType_TearlessGate);
		}
		_0024DLc();
	}

	public void _0024Ype(int p1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = _0024XPb._0024JkE();
		if (tearlessGateGameInfo != null)
		{
			_0024XPb._0024tkE(Math.Min(tearlessGateGameInfo.MaxFatigueValue, Math.Max(0, p1)));
		}
	}

	public void _0024zpe(int p1)
	{
		if (p1 >= 0)
		{
			_0024XPb._0024VKE(p1);
		}
	}

	public void _0024Zpe(Grid2D p1, int p2)
	{
		_0024sPe(p1)?._0024SNc(p2);
	}

	public void _0024aPe(Grid2D p1)
	{
		TearlessGateMonster tearlessGateMonster = _0024sPe(p1);
		if (tearlessGateMonster == null)
		{
			return;
		}
		_0024OrB("[TearlessGate][GM] Monster:{0} ------bufList------", p1.ToString());
		foreach (ITearlessGateBuf item in tearlessGateMonster._0024lPe())
		{
			_0024OrB("[TearlessGate][GM] bufId:{0} FuncType:{1}", item._0024Rqe(), item._0024sqe());
		}
	}

	public void _0024APe(int p1)
	{
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024tnc(p1, this, this);
		if (tearlessGateBuf != null)
		{
			_0024VLc(tearlessGateBuf);
		}
	}

	public void _0024bPe()
	{
		_0024OrB("[TearlessGate][GM] Player -----bufList------");
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			_0024OrB("[TearlessGate][GM] bufId:{0} FuncType:{1}", buf._0024Rqe(), buf._0024sqe());
		}
	}

	public void _0024BPe()
	{
		_0024XPb._0024HKE();
	}

	public void _0024cPe(int p1, int p2)
	{
		ConfigDataTearlessGateFacultyInfo configDataTearlessGateFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(p1);
		if (configDataTearlessGateFacultyInfo == null)
		{
			return;
		}
		bool flag = false;
		foreach (ConfigDataTearlessGateFacultyLevelInfo levelConf in configDataTearlessGateFacultyInfo.LevelConfs)
		{
			if (levelConf.Level == p2)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_0024XPb._0024GKE(p1, p2);
		}
	}

	private IEnumerable<BattleType> _0024CPe()
	{
		return new List<BattleType> { BattleType.BattleType_TearlessGate };
	}

	IEnumerable<BattleType> ICustomizedProviderForBattle._0024Rld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CPe
		return this._0024CPe();
	}

	private bool _0024dPe(BattleType p1, out int p2)
	{
		if (p1 == BattleType.BattleType_TearlessGate)
		{
			p2 = 0;
			return true;
		}
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dPe
		return this._0024dPe(p1, out p2);
	}

	private IEnumerable<int> _0024DPe(BattleType p1)
	{
		return _0024gde();
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DPe
		return this._0024DPe(p1);
	}

	private BattleBase _0024ePe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SinglePlayer(p2);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ePe
		return this._0024ePe(p1, p2);
	}

	private void _0024EPe(BattleType p1)
	{
		_0024Mpe();
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EPe
		this._0024EPe(p1);
	}

	private void _0024fPe(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fPe
		this._0024fPe(p1, out p2);
	}

	private BattleCamp _0024FPe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FPe
		return this._0024FPe(p1);
	}

	private bool _0024gPe(BattleType p1)
	{
		return false;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gPe
		return this._0024gPe(p1);
	}

	private bool _0024GPe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		throw new NotImplementedException();
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GPe
		return this._0024GPe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024hPe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		int p6 = m_compBattleBase._0024KKd(1);
		int p7 = m_compBattleBase._0024KKd(2);
		int p8 = m_compBattleBase._0024KKd(5);
		p2 = _0024npe(new Grid2D(p6, p7), p8);
		_0024OrB("GetHpInheritInfoActorIdDic ActorId2HpRemainPercent:{0}", p2.ToString('|'));
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hPe
		this._0024hPe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024HPe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HPe
		this._0024HPe(p1, ref p2, ref p3, p4);
	}

	private void _0024iPe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iPe
		this._0024iPe(p1, p2, ref p3, ref p4);
	}

	private void _0024IPe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		int p5 = m_compBattleBase._0024KKd(1);
		int p6 = m_compBattleBase._0024KKd(2);
		_0024Npe(new Grid2D(p5, p6), p3, p4);
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IPe
		this._0024IPe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024jPe(BattleType p1)
	{
		return EnumerableEmptyRefs.EmptyInts;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jPe
		return this._0024jPe(p1);
	}

	protected void _0024sLc()
	{
		_0024zPb = new TearlessGatePropertiesProviderBufs();
		_0024zPb._0024XNc(m_bufs);
		_0024OMc(_0024zPb);
	}

	protected void _0024SLc()
	{
		m_bufs.Clear();
	}

	protected void _0024tLc()
	{
		m_bufs.Clear();
	}

	public List<ITearlessGateBuf> _0024TLc(TearlessGateStageType p1)
	{
		List<ITearlessGateBuf> list = null;
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024Sqe() == p1)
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
			return _0024ZPb;
		}
		return list;
	}

	public void _0024JPe(TearlessGateStageType p1)
	{
		_0024uLc(p1);
		_0024iMc(p1);
	}

	public void _0024uLc(TearlessGateStageType p1)
	{
		List<ITearlessGateBuf> p2 = _0024TLc(p1);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_SilenceTargetOnStage);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerDamate);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnEnterLayer);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnStage);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnKillAllMonster);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOnUsedActiveItem);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_DropByBuyItemCountOnStage);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_DropByBuyOpenGridCountOnStage);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_DropByItemGroupItemCount);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_DropOrTriggerEventByFishCoinCountOnStage);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventOnStage);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByUseFaBaoCountOnStage);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByUseItemCountOnStage);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_TriggerEventByBuyOpenGridCountOnStage);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_AttachLayerBufOnStage);
		_0024ULc(p2, TearlessGateBufFuncType.TearlessGateBufFuncType_AttachBufToMonsterOnStage);
	}

	private bool _0024ULc(List<ITearlessGateBuf> p1, TearlessGateBufFuncType p2)
	{
		bool flag = false;
		List<ITearlessGateBufTriggerAble> list = new List<ITearlessGateBufTriggerAble>();
		foreach (ITearlessGateBuf item2 in p1)
		{
			if (item2._0024sqe() == p2 && item2 is ITearlessGateBufTriggerAble item)
			{
				list.Add(item);
			}
		}
		foreach (ITearlessGateBufTriggerAble item3 in list)
		{
			flag |= item3._0024EQe();
		}
		return flag;
	}

	public ITearlessGateBuf _0024vLc(int p1)
	{
		return m_bufs.Find((ITearlessGateBuf tearlessGateBuf) => tearlessGateBuf._0024Rqe() == p1);
	}

	protected void _0024VLc(ITearlessGateBuf p1)
	{
		if (p1 != null && _0024vLc(p1._0024Rqe()) == null)
		{
			m_bufs.Add(p1);
		}
	}

	protected void _0024wLc(IEnumerable<ITearlessGateBuf> p1)
	{
		foreach (ITearlessGateBuf item in p1)
		{
			_0024VLc(item);
		}
	}

	protected void _0024WLc(ITearlessGateBuf p1)
	{
		m_bufs.Remove(p1);
	}

	protected bool _0024xLc(TearlessGateBufFuncType p1)
	{
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024sqe() == p1 && buf._0024tqe())
			{
				return true;
			}
		}
		return false;
	}

	protected List<T> _0024XLc<T>(TearlessGateBufFuncType p1) where T : TearlessGateBufBase
	{
		List<T> list = null;
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024sqe() == p1 && buf._0024tqe())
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

	protected List<T> _0024yLc<T>(TearlessGateBufFuncType p1) where T : TearlessGateBufBase
	{
		List<T> list = null;
		foreach (ITearlessGateBuf buf in m_bufs)
		{
			if (buf._0024sqe() == p1 && buf._0024tqe())
			{
				if (list == null)
				{
					list = new List<T>();
				}
				list.Add(buf as T);
			}
		}
		foreach (TearlessGateMonster item in _0024hMc())
		{
			List<T> list2 = item._0024RNc<T>(p1);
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

	public void _0024kPe(int p1)
	{
		if (_0024vLc(p1) == null)
		{
			ITearlessGateBuf item = TearlessGateBufFactory._0024tnc(p1, this, this);
			m_curLevelBufs.Add(item);
			m_bufs.Add(item);
			_0024XPb._0024wKE(p1);
		}
	}

	protected void _0024YLc()
	{
		m_bufs.RemoveAll((ITearlessGateBuf p1) => m_curLevelBufs.Contains(p1));
		m_curLevelBufs.Clear();
	}

	public void _0024KPe(ITearlessGateBuf p1)
	{
	}

	public List<ITearlessGateBuf> _0024lPe()
	{
		return m_bufs;
	}

	public Grid2D _0024LPe()
	{
		return _0024spe().SelectGrid;
	}

	public bool _0024mPe(List<int> p1, Grid2D p2)
	{
		if (p1.Count == 0)
		{
			return true;
		}
		bool flag = true;
		foreach (int item in p1)
		{
			flag &= _0024zLc(item, p2);
		}
		return flag;
	}

	public bool _0024zLc(int p1, Grid2D p2)
	{
		if (p1 == 0)
		{
			return true;
		}
		ConfigDataTearlessGateCondInfo configDataTearlessGateCondInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateCondInfo(p1);
		if (configDataTearlessGateCondInfo == null)
		{
			return false;
		}
		Grid2D p3 = _0024ZLc(configDataTearlessGateCondInfo, p2);
		TearlessGateBattleGridInfo tearlessGateBattleGridInfo = _0024Bde(p3) as TearlessGateBattleGridInfo;
		switch (configDataTearlessGateCondInfo.CondType)
		{
		case TearlessGateCondType.TearlessGateCondType_MonsterDead:
			if (tearlessGateBattleGridInfo != null && tearlessGateBattleGridInfo._0024Hnb())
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
			int p5 = tearlessGateBattleGridInfo._0024inb();
			return _0024amc(configDataTearlessGateCondInfo, p5);
		}
		case TearlessGateCondType.TearlessGateCondType_MonsterSignCompare:
		{
			if (tearlessGateBattleGridInfo == null)
			{
				return false;
			}
			int actSign = (int)tearlessGateBattleGridInfo._0024Jnb().ActSign;
			return _0024amc(configDataTearlessGateCondInfo, actSign);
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
			return _0024amc(configDataTearlessGateCondInfo, m_context.MonsterDeadCount);
		case TearlessGateCondType.TearlessGateCondType_MonsterCountCompare:
		{
			int p6 = _0024Amc(configDataTearlessGateCondInfo.P1, configDataTearlessGateCondInfo.P2);
			return _0024amc(configDataTearlessGateCondInfo, p6);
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
			return _0024amc(configDataTearlessGateCondInfo, (int)configDataTearlessGateItemInfo.ItemType);
		}
		case TearlessGateCondType.TearlessGateCondType_ExistSignRestrained:
		{
			if (tearlessGateBattleGridInfo == null)
			{
				return false;
			}
			ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(m_context.CurrDamageId);
			ActorSign actSign2 = tearlessGateBattleGridInfo._0024Jnb().ActSign;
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
			return _0024amc(configDataTearlessGateCondInfo, (int)tearlessGateBattleGridInfo._0024Jnb().MonsterType);
		case TearlessGateCondType.TearlessGateCondType_FishCoinCount:
		{
			int p4 = _0024RPe();
			return _0024amc(configDataTearlessGateCondInfo, p4);
		}
		default:
			_0024qrB("GamePlayerCompTearlessGateBase::CheckConditions condId:{0} condType:{1} not implement", p1, configDataTearlessGateCondInfo.CondType);
			return false;
		}
	}

	private Grid2D _0024ZLc(ConfigDataTearlessGateCondInfo p1, Grid2D p2)
	{
		if (p1.TargetType == 1)
		{
			return _0024rpe();
		}
		if (p1.TargetType == 2)
		{
			return p2;
		}
		return Grid2D.Null;
	}

	private bool _0024amc(ConfigDataTearlessGateCondInfo p1, int p2)
	{
		return p1.CompareType switch
		{
			0 => true, 
			1 => p2 >= p1.CompareValue, 
			2 => p2 > p1.CompareValue, 
			3 => p2 <= p1.CompareValue, 
			4 => p2 < p1.CompareValue, 
			5 => p2 == p1.CompareValue, 
			6 => p2 != p1.CompareValue, 
			_ => false, 
		};
	}

	private int _0024Amc(int p1, int p2)
	{
		int num = 0;
		TearlessGateGridInfo[,] array = _0024pPe();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo.GridState != TearlessGateGridState.Reveal || tearlessGateGridInfo.GridType != TearlessGateGridType.Battle || !(tearlessGateGridInfo is TearlessGateBattleGridInfo tearlessGateBattleGridInfo) || tearlessGateBattleGridInfo._0024Hnb() || (p1 != 0 && tearlessGateBattleGridInfo._0024Jnb().ActSign != (ActorSign)p1))
			{
				continue;
			}
			if (p2 != 0)
			{
				ConfigDataTearlessGateMonsterGroupInfo configDataTearlessGateMonsterGroupInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateMonsterGroupInfo(p2);
				if (configDataTearlessGateMonsterGroupInfo == null || !configDataTearlessGateMonsterGroupInfo.BattleEvents.Contains(tearlessGateBattleGridInfo.MonsterId))
				{
					continue;
				}
			}
			num++;
		}
		return num;
	}

	private void _0024bmc()
	{
		foreach (KeyValuePair<int, ConfigDataTearlessGateDamageInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateDamageInfo())
		{
			m_dicDamage.set_Item(item.Key, new TearlessGateDamage(item.Key, this));
		}
	}

	public bool _0024MPe(int p1, Grid2D p2)
	{
		TearlessGateDamage value = null;
		if (m_dicDamage.TryGetValue(p1, out value))
		{
			return value._0024xMc(p2);
		}
		return false;
	}

	protected TearlessGateDamageInfo _0024Bmc(TearlessGateBattleGridInfo p1, int p2, int p3)
	{
		return new TearlessGateDamageInfo
		{
			Damage = p2,
			ReduceMaxHp = p3,
			Target = p1.Pos
		};
	}

	public void _0024nPe(int p1, int p2, List<Grid2D> p3)
	{
		TearlessGateDamageUnitResultInfo tearlessGateDamageUnitResultInfo = new TearlessGateDamageUnitResultInfo();
		foreach (Grid2D item2 in p3)
		{
			if (_0024Bde(item2) is TearlessGateBattleGridInfo p4)
			{
				TearlessGateDamageViewInfo item = TearlessGateHelper._0024Rnb(_0024cmc(p1, p2, item2), p4);
				tearlessGateDamageUnitResultInfo.DamageViewInfos.Add(item);
			}
		}
		_0024Ope(tearlessGateDamageUnitResultInfo);
		_0024JMc(p3);
	}

	protected TearlessGateDamageInfo _0024cmc(int p1, int p2, Grid2D p3)
	{
		TearlessGateMonster tearlessGateMonster = _0024sPe(p3);
		if (tearlessGateMonster == null)
		{
			return null;
		}
		TearlessGateDamageInfo tearlessGateDamageInfo = _0024Bmc(tearlessGateMonster._0024PNc(), p1, p2);
		tearlessGateMonster._0024PNc()._0024Inb(tearlessGateDamageInfo);
		return tearlessGateDamageInfo;
	}

	public void _0024NPe(int p1, int p2, List<Grid2D> p3, Grid2D p4)
	{
		TearlessGateHealResultInfo tearlessGateHealResultInfo = new TearlessGateHealResultInfo();
		foreach (Grid2D item2 in p3)
		{
			if (_0024Bde(item2) is TearlessGateBattleGridInfo p5)
			{
				TearlessGateHealViewInfo item = TearlessGateHelper._0024snb(_0024Cmc(p1, p2, item2, p4), p5);
				tearlessGateHealResultInfo.HealViewInfos.Add(item);
			}
		}
		_0024Ope(tearlessGateHealResultInfo);
	}

	public void _0024oPe(int p1, int p2, Grid2D p3, Grid2D p4)
	{
		if (_0024Bde(p3) is TearlessGateBattleGridInfo p5)
		{
			TearlessGateHealViewInfo item = TearlessGateHelper._0024snb(_0024Cmc(p1, p2, p3, p4), p5);
			TearlessGateHealResultInfo tearlessGateHealResultInfo = new TearlessGateHealResultInfo();
			tearlessGateHealResultInfo.HealViewInfos.Add(item);
			_0024Ope(tearlessGateHealResultInfo);
		}
	}

	protected TearlessGateHealInfo _0024Cmc(int p1, int p2, Grid2D p3, Grid2D p4)
	{
		TearlessGateMonster tearlessGateMonster = _0024sPe(p3);
		if (tearlessGateMonster == null)
		{
			return null;
		}
		TearlessGateHealInfo tearlessGateHealInfo = new TearlessGateHealInfo();
		tearlessGateHealInfo.SrcGrid = p4;
		tearlessGateHealInfo.DestGrid = p3;
		tearlessGateHealInfo.HealHp = p1;
		tearlessGateHealInfo.HealMaxHp = p2;
		tearlessGateMonster._0024pNc(tearlessGateHealInfo);
		return tearlessGateHealInfo;
	}

	public IPropertiesProvider _0024OPe()
	{
		return m_propertiesCalculater;
	}

	public TearlessGateGridInfo[,] _0024pPe()
	{
		return _0024XPb._0024zkE();
	}

	public TearlessGateGridInfo _0024eaC(int p1, int p2)
	{
		return _0024XPb._0024aKE(p1, p2);
	}

	public IEnumerable<TearlessGateGridInfo> _0024EaC()
	{
		TearlessGateGridInfo[,] array = _0024pPe();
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

	public ListPool<TearlessGateGridInfo> _0024faC()
	{
		return _0024aqb;
	}

	public bool _0024Lde(int p1, Grid2D p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_TearlessGate, out p3))
		{
			return false;
		}
		if (_0024imc())
		{
			p3 = 12783;
			return false;
		}
		TearlessGateGameInfo tearlessGateGameInfo = _0024XPb._0024JkE();
		if (tearlessGateGameInfo == null)
		{
			p3 = 12709;
			return false;
		}
		if (!tearlessGateGameInfo.UsedFaBaoList.Contains(p1))
		{
			p3 = 12781;
			return false;
		}
		int num = _0024mde(p1);
		if (num == 0)
		{
			p3 = int.MinValue;
			return false;
		}
		try
		{
			_0024qLc(p2, p1, num);
			if (_0024Fmc(p1) > tearlessGateGameInfo.FabaoEnergy)
			{
				p3 = 12782;
				return false;
			}
			if (!_0024Vmc(num, p2, out p3))
			{
				return false;
			}
		}
		finally
		{
			_0024rLc();
		}
		p3 = 0;
		return true;
	}

	protected void _0024dmc()
	{
		if (_0024lmc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
		{
			_0024Dmc();
			_0024emc();
			_0024Emc();
		}
	}

	private void _0024Dmc()
	{
		foreach (int item in _0024Imc())
		{
			foreach (int missionId in ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(item).MissionIds)
			{
				_0024jmc(missionId);
			}
		}
	}

	private void _0024emc()
	{
		int num = _0024Mde();
		foreach (KeyValuePair<int, ConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo())
		{
			int key = item.Key;
			if (key > num || _0024bqb.ContainsKey(key))
			{
				continue;
			}
			foreach (int effectId in item.Value.EffectIds)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(effectId);
				if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
				{
					_0024kmc(key, configDataTearlessGateFacultyEffectInfo.P1);
				}
			}
		}
	}

	private void _0024Emc()
	{
		if (!_0024lmc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
		{
			return;
		}
		foreach (int item in _0024Imc())
		{
			int p = 0;
			if (_0024wPb._0024pTD(item, out p))
			{
				_0024Kmc(item, p);
			}
		}
	}

	private void _0024fmc()
	{
		foreach (KeyValuePair<int, ITearlessGateBuf> item in _0024Aqb)
		{
			_0024WLc(item.Value);
		}
		_0024Aqb.Clear();
		foreach (KeyValuePair<int, List<ITearlessGateBuf>> item2 in _0024bqb)
		{
			foreach (ITearlessGateBuf item3 in item2.Value)
			{
				_0024WLc(item3);
			}
		}
		_0024bqb.Clear();
		foreach (KeyValuePair<int, ITearlessGateBuf> item4 in _0024Bqb)
		{
			_0024WLc(item4.Value);
		}
		_0024Bqb.Clear();
		_0024cqb = 0;
		_0024Cqb = true;
		_0024dqb.Clear();
		_0024Dqb = true;
	}

	protected int _0024Fmc(int p1)
	{
		ConfigDataTearlessGateFaBaoFacultyInfo configDataTearlessGateFaBaoFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(p1);
		if (configDataTearlessGateFaBaoFacultyInfo == null)
		{
			return 0;
		}
		int p2 = configDataTearlessGateFaBaoFacultyInfo.EnergyCost;
		List<TearlessGateBufFaBaoEnergyCostFix> list = _0024yLc<TearlessGateBufFaBaoEnergyCostFix>(TearlessGateBufFuncType.TearlessGateBufFuncType_FaBaoEnergyCostFix);
		if (list != null)
		{
			foreach (TearlessGateBufFaBaoEnergyCostFix item in list)
			{
				item._0024rnc(ref p2);
			}
		}
		return p2;
	}

	protected int _0024gmc()
	{
		int p = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateGameFaBaoEnergyMax);
		List<TearlessGateBufFaBaoEnergyMaxFix> list = _0024yLc<TearlessGateBufFaBaoEnergyMaxFix>(TearlessGateBufFuncType.TearlessGateBufFuncType_FaBaoEnergyMaxFix);
		if (list != null)
		{
			foreach (TearlessGateBufFaBaoEnergyMaxFix item in list)
			{
				item._0024snc(ref p);
			}
		}
		return p;
	}

	protected bool _0024Gmc(int p1)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1);
		if (configDataTearlessGateItemInfo == null)
		{
			return false;
		}
		return configDataTearlessGateItemInfo.ItemType == TearlessGateItemType.TearlessGateItemType_FaBaoActive;
	}

	private IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024hmc(TearlessGateFacultyFuncType p1)
	{
		foreach (int item in _0024mmc())
		{
			ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(item);
			if (configDataTearlessGateFacultyEffectInfo.FuncType == p1)
			{
				yield return configDataTearlessGateFacultyEffectInfo;
			}
		}
	}

	private int _0024Hmc(int p1)
	{
		return _0024Mde();
	}

	protected bool _0024imc()
	{
		return _0024xLc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanFaBao);
	}

	protected List<int> _0024Imc()
	{
		if (_0024XPb._0024JkE() == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _0024XPb._0024JkE().UsedFaBaoList;
	}

	protected void _0024jmc(int p1)
	{
		ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo configDataTearlessGateFaBaoFacultyMissionEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(p1);
		if (configDataTearlessGateFaBaoFacultyMissionEffectInfo != null && m_compMissionBase._0024tyD(p1) && !_0024Aqb.ContainsKey(p1))
		{
			ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoFacultyMissionEffectInfo.EffectId);
			if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
			{
				_0024Jmc(p1, configDataTearlessGateFacultyEffectInfo.P1);
			}
		}
	}

	private void _0024Jmc(int p1, int p2)
	{
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024tnc(p2, this, this);
		if (tearlessGateBuf != null)
		{
			_0024Aqb.set_Item(p1, tearlessGateBuf);
			_0024VLc(tearlessGateBuf);
		}
	}

	public int _0024Mde()
	{
		if (!_0024Cqb)
		{
			return _0024cqb;
		}
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataTearlessGateFaBaoFacultyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoFacultyInfo())
		{
			foreach (int missionId in item.Value.MissionIds)
			{
				if (m_compMissionBase._0024tyD(missionId))
				{
					num++;
				}
			}
		}
		_0024cqb = num;
		_0024Cqb = false;
		return _0024cqb;
	}

	private void _0024kmc(int p1, int p2)
	{
		ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024tnc(p2, this, this);
		if (tearlessGateBuf != null)
		{
			List<ITearlessGateBuf> value = null;
			if (!_0024bqb.TryGetValue(p1, out value))
			{
				value = new List<ITearlessGateBuf>(4);
				_0024bqb.Add(p1, value);
			}
			value.Add(tearlessGateBuf);
			_0024VLc(tearlessGateBuf);
		}
	}

	protected void _0024Kmc(int p1, int p2)
	{
		ConfigDataTearlessGateFaBaoLevelEffectInfo configDataTearlessGateFaBaoLevelEffectInfo = _0024Lmc(p1);
		if (configDataTearlessGateFaBaoLevelEffectInfo == null || configDataTearlessGateFaBaoLevelEffectInfo.EffectId == 0)
		{
			return;
		}
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoLevelEffectInfo.EffectId);
		if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
		{
			ITearlessGateBuf value = null;
			if (_0024Bqb.TryGetValue(p1, out value))
			{
				_0024WLc(value);
			}
			ITearlessGateBuf tearlessGateBuf = TearlessGateBufFactory._0024tnc(configDataTearlessGateFacultyEffectInfo.P1, this, this);
			_0024Bqb.set_Item(p1, tearlessGateBuf);
			_0024VLc(tearlessGateBuf);
		}
	}

	protected bool _0024lmc(TearlessGateGameVersionType p1)
	{
		if (_0024XPb._0024JkE() == null)
		{
			return false;
		}
		int gameConfId = _0024XPb._0024JkE().GameConfId;
		ConfigDataTearlessGateGameInfo configDataTearlessGateGameInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(gameConfId);
		if (configDataTearlessGateGameInfo == null)
		{
			return false;
		}
		return configDataTearlessGateGameInfo.VersionType == p1;
	}

	protected ConfigDataTearlessGateFaBaoLevelEffectInfo _0024Lmc(int p1)
	{
		int p2 = 0;
		if (!_0024wPb._0024pTD(p1, out p2))
		{
			return null;
		}
		int num = 0;
		ConfigDataTearlessGateFaBaoLevelEffectInfo result = null;
		foreach (KeyValuePair<int, ConfigDataTearlessGateFaBaoLevelEffectInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFaBaoLevelEffectInfo())
		{
			ConfigDataTearlessGateFaBaoLevelEffectInfo value = item.Value;
			if (value.FaBaoId == p1)
			{
				if (value.Level == p2)
				{
					return item.Value;
				}
				if (value.Level < p2 && value.Level > num)
				{
					num = value.Level;
					result = item.Value;
				}
			}
		}
		return result;
	}

	public int _0024mde(int p1)
	{
		return _0024Lmc(p1)?.ItemId ?? 0;
	}

	protected List<int> _0024mmc()
	{
		if (!_0024Dqb)
		{
			return _0024dqb;
		}
		_0024dqb.Clear();
		int num = _0024Mde();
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
					_0024dqb.Add(configDataTearlessGateFacultyEffectInfo.ID);
				}
			}
		}
		foreach (int item2 in _0024XPb._0024UKE())
		{
			foreach (int missionId in ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(item2).MissionIds)
			{
				if (m_compMissionBase._0024tyD(missionId))
				{
					ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo configDataTearlessGateFaBaoFacultyMissionEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(missionId);
					ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo2 = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoFacultyMissionEffectInfo.EffectId);
					if (configDataTearlessGateFacultyEffectInfo2.FuncType != TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
					{
						_0024dqb.Add(configDataTearlessGateFacultyEffectInfo2.ID);
					}
				}
			}
		}
		foreach (int item3 in _0024XPb._0024UKE())
		{
			ConfigDataTearlessGateFaBaoLevelEffectInfo configDataTearlessGateFaBaoLevelEffectInfo = _0024Lmc(item3);
			if (configDataTearlessGateFaBaoLevelEffectInfo != null && configDataTearlessGateFaBaoLevelEffectInfo.EffectId != 0)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo3 = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoLevelEffectInfo.EffectId);
				if (configDataTearlessGateFacultyEffectInfo3.FuncType != TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
				{
					_0024dqb.Add(configDataTearlessGateFacultyEffectInfo3.ID);
				}
			}
		}
		_0024Dqb = false;
		return _0024dqb;
	}

	protected void _0024Mmc(ref List<int> p1, ref List<int> p2)
	{
		List<TearlessGateBufPlayerBattleAssist> list = _0024XLc<TearlessGateBufPlayerBattleAssist>(TearlessGateBufFuncType.TearlessGateBufFuncType_PlayerBattleAssist);
		if (list == null)
		{
			return;
		}
		foreach (TearlessGateBufPlayerBattleAssist item in list)
		{
			if (item._0024ENc() != 0)
			{
				p1.Add(item._0024ENc());
			}
		}
	}

	private void _0024nmc(int p1)
	{
		if (_0024lmc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty) && ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(p1) != null)
		{
			_0024Cqb = true;
			_0024Dqb = true;
			_0024jmc(p1);
			_0024emc();
		}
	}

	private void _0024Nmc(int p1, int p2)
	{
		if (_0024lmc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty) && _0024Imc().Contains(p1))
		{
			_0024Dqb = true;
			_0024Kmc(p1, p2);
		}
	}

	public int _0024Jde(int p1)
	{
		return _0024XPb._0024gKE(p1);
	}

	public bool _0024leD(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_TearlessGate, out p2))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(p1) == null)
		{
			p2 = 12740;
			return false;
		}
		ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024MeD(p1, out p2);
		if (configDataTearlessGateFacultyLevelInfo == null)
		{
			return false;
		}
		if (!_0024oeD(configDataTearlessGateFacultyLevelInfo))
		{
			p2 = 12742;
			return false;
		}
		if (!m_compBagBase._0024UiD(configDataTearlessGateFacultyLevelInfo.NeedItems))
		{
			p2 = 3002;
			return false;
		}
		if (_0024XPb._0024JkE() != null)
		{
			p2 = 12743;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024LeD(int p1)
	{
		ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024MeD(p1, out var _);
		if (configDataTearlessGateFacultyLevelInfo != null)
		{
			m_compBagBase._0024RiD(configDataTearlessGateFacultyLevelInfo.NeedItems, GameFunctionType.GameFunctionType_TearlessGate, configDataTearlessGateFacultyLevelInfo.ID.ToString());
		}
		int num = _0024Jde(p1);
		_0024XPb._0024GKE(p1, num + 1);
	}

	public int _0024kde()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in _0024XPb._0024hKE())
		{
			num += item.Value;
		}
		return num;
	}

	protected void _0024omc()
	{
		if (!_0024lmc(TearlessGateGameVersionType.TearlessGateGameVersionType_Faculty))
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in _0024XPb._0024hKE())
		{
			ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024meD(item.Key);
			if (configDataTearlessGateFacultyLevelInfo == null)
			{
				continue;
			}
			foreach (int effectId in configDataTearlessGateFacultyLevelInfo.EffectIds)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(effectId);
				if (configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
				{
					ITearlessGateBuf p = TearlessGateBufFactory._0024tnc(configDataTearlessGateFacultyEffectInfo.P1, this, this);
					ITearlessGateBuf p2 = TearlessGateBufFactory._0024tnc(configDataTearlessGateFacultyEffectInfo.P2, this, this);
					_0024VLc(p);
					_0024VLc(p2);
				}
			}
		}
	}

	public int _0024neD(int p1)
	{
		return _0024NeD(ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(p1));
	}

	public int _0024NeD(ConfigDataTearlessGateFacultyInfo p1)
	{
		return p1?.LevelConfs.Count ?? 0;
	}

	public bool _0024Kde(int p1)
	{
		ConfigDataTearlessGateFacultyInfo configDataTearlessGateFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(p1);
		if (configDataTearlessGateFacultyInfo == null)
		{
			return false;
		}
		return _0024Jde(p1) >= _0024NeD(configDataTearlessGateFacultyInfo);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024meD(int p1)
	{
		ConfigDataTearlessGateFacultyInfo configDataTearlessGateFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(p1);
		if (configDataTearlessGateFacultyInfo == null)
		{
			return null;
		}
		int p2 = _0024Jde(p1);
		return configDataTearlessGateFacultyInfo.GetLevelCfg(p2);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024MeD(int p1, out int p2)
	{
		ConfigDataTearlessGateFacultyInfo configDataTearlessGateFacultyInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyInfo(p1);
		if (configDataTearlessGateFacultyInfo == null)
		{
			p2 = 12740;
			return null;
		}
		if (_0024Kde(p1))
		{
			p2 = 12741;
			return null;
		}
		int p3 = _0024XPb._0024gKE(p1) + 1;
		p2 = 0;
		return configDataTearlessGateFacultyInfo.GetLevelCfg(p3);
	}

	public IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024PPe(TearlessGateFacultyFuncType p1)
	{
		if (_0024lmc(TearlessGateGameVersionType.TearlessGateGameVersionType_Faculty))
		{
			return _0024Omc(p1);
		}
		if (_0024lmc(TearlessGateGameVersionType.TearlessGateGameVersionType_FaBaoFaculty))
		{
			return _0024hmc(p1);
		}
		return Enumerable.Empty<ConfigDataTearlessGateFacultyEffectInfo>();
	}

	private IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> _0024Omc(TearlessGateFacultyFuncType p1)
	{
		foreach (KeyValuePair<int, int> item in _0024XPb._0024hKE())
		{
			ConfigDataTearlessGateFacultyLevelInfo configDataTearlessGateFacultyLevelInfo = _0024meD(item.Key);
			foreach (int effectId in configDataTearlessGateFacultyLevelInfo.EffectIds)
			{
				ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(effectId);
				if (configDataTearlessGateFacultyEffectInfo != null && configDataTearlessGateFacultyEffectInfo.FuncType == p1)
				{
					yield return configDataTearlessGateFacultyEffectInfo;
				}
			}
		}
	}

	public bool _0024oeD(ConfigDataTearlessGateFacultyLevelInfo p1)
	{
		if (p1 == null)
		{
			return true;
		}
		if (p1.UnlockConds.Count > 0)
		{
			foreach (KeyValueInfo unlockCond in p1.UnlockConds)
			{
				if (_0024Jde(unlockCond.Key) < unlockCond.Value)
				{
					return false;
				}
			}
		}
		if (p1.UnlockFacultyLevel > 0 && _0024kde() < p1.UnlockFacultyLevel)
		{
			return false;
		}
		return true;
	}

	protected int _0024pmc()
	{
		int num = 0;
		foreach (ConfigDataTearlessGateFacultyEffectInfo item in _0024PPe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_StoreSellingCountAdd))
		{
			num += item.P1;
		}
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	protected int _0024Pmc()
	{
		int num = 100;
		m_compBasicCtxBase._0024YJD();
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = _0024PPe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_StoreItemDiscountOnSell).FirstOrDefault();
		if (configDataTearlessGateFacultyEffectInfo != null)
		{
			num = configDataTearlessGateFacultyEffectInfo.P1;
		}
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo2 = _0024PPe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_StoreItemDiscountOnSellByPassiveItemCount).FirstOrDefault();
		if (configDataTearlessGateFacultyEffectInfo2 != null)
		{
			int num2 = Math.Min(_0024cMc(TearlessGateItemType.TearlessGateItemType_Passive, TearlessGateItemType.TearlessGateItemType_BattlePassive) * configDataTearlessGateFacultyEffectInfo2.P1, configDataTearlessGateFacultyEffectInfo2.P2);
			num -= num2;
		}
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	protected bool _0024qmc(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_TearlessGate, out p2))
		{
			return false;
		}
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1);
		if (configDataTearlessGateItemInfo == null)
		{
			p2 = 12730;
			return false;
		}
		if (configDataTearlessGateItemInfo.Reward == 0)
		{
			p2 = 12771;
			return false;
		}
		if (!_0024XPb._0024QKE().Contains(p1))
		{
			p2 = 12770;
			return false;
		}
		if (_0024XPb._0024RKE().Contains(p1))
		{
			p2 = 12772;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected void _0024Qmc(int p1)
	{
		_0024XPb._0024sKE(p1);
	}

	protected bool _0024rmc(int p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_TearlessGate, out p2))
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookSeriesInfo(p1) == null)
		{
			p2 = 12773;
			return false;
		}
		if (_0024XPb._0024SKE().Contains(p1))
		{
			p2 = 12774;
			return false;
		}
		if (!_0024tmc(p1))
		{
			p2 = 12775;
			return false;
		}
		p2 = 0;
		return true;
	}

	protected void _0024Rmc(int p1)
	{
		_0024XPb._0024tKE(p1);
	}

	protected bool _0024smc(int p1, int p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_TearlessGate, out p3))
		{
			return false;
		}
		ConfigDataTearlessGateHandbookChapterInfo configDataTearlessGateHandbookChapterInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookChapterInfo(p1);
		if (configDataTearlessGateHandbookChapterInfo == null)
		{
			p3 = 12776;
			return false;
		}
		if (!configDataTearlessGateHandbookChapterInfo.Rewards.Exists((KeyValueInfo keyValueInfo) => keyValueInfo.Key == p2))
		{
			p3 = 12779;
			return false;
		}
		if (_0024Tmc(p1, p2))
		{
			p3 = 12777;
			return false;
		}
		if (_0024umc(p1) < p2)
		{
			p3 = 12778;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected void _0024Smc(int p1, int p2)
	{
		_0024XPb._0024uKE(p1, p2);
	}

	protected bool _0024tmc(int p1)
	{
		ConfigDataTearlessGateHandbookSeriesInfo configDataTearlessGateHandbookSeriesInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookSeriesInfo(p1);
		List<int> list = _0024XPb._0024QKE();
		foreach (int itemId in configDataTearlessGateHandbookSeriesInfo.ItemIds)
		{
			if (!list.Contains(itemId))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024Tmc(int p1, int p2)
	{
		ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookChapterInfo(p1);
		return _0024XPb._0024TKE(p1)?.Contains(p2) ?? false;
	}

	protected int _0024umc(int p1)
	{
		ConfigDataTearlessGateHandbookChapterInfo configDataTearlessGateHandbookChapterInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateHandbookChapterInfo(p1);
		List<int> list = _0024XPb._0024QKE();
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

	protected void _0024Umc(BagItem p1)
	{
		if (_0024XPb._0024JkE() != null && p1.ItemConfig.ItemType == ItemType.ItemType_TearlessGateSecret)
		{
			bool flag = _0024XPb._0024QKE().Contains(p1.m_itemId);
			_0024XPb._0024rKE(p1.m_itemId);
			if (!flag)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add(p1.m_itemId.ToString(), 1.ToString());
				int p2 = ((_0024XPb._0024JkE() != null) ? _0024XPb._0024JkE().GameConfId : 0);
				m_operateLog.OutputTearlessGateEventOperateLog(p2, _0024XPb._0024pkE(), "HandbookCollect", 0, 0, dictionary, 0, null);
			}
		}
	}

	public bool _0024vmc(int p1, Grid2D p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_TearlessGate, out p3))
		{
			return false;
		}
		if (_0024bMc())
		{
			p3 = 12738;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			p3 = 12730;
			return false;
		}
		if (!m_compBagBase._0024YiD(configDataItemInfo.ItemType, p1, 1))
		{
			p3 = 3002;
			return false;
		}
		if (!_0024Vmc(p1, p2, out p3))
		{
			return false;
		}
		if (!_0024wmc(p1, p2, out p3))
		{
			return false;
		}
		p3 = 0;
		return true;
	}

	protected bool _0024Vmc(int p1, Grid2D p2, out int p3)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1);
		if (configDataTearlessGateItemInfo == null)
		{
			p3 = 12730;
			return false;
		}
		if (!_0024CMc(configDataTearlessGateItemInfo.ItemType))
		{
			p3 = 12731;
			return false;
		}
		if (configDataTearlessGateItemInfo.Effects.Count > 0)
		{
			int p4 = configDataTearlessGateItemInfo.Effects.get_Item(0);
			ConfigDataTearlessGateEffectInfo configDataTearlessGateEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEffectInfo(p4);
			if (!_0024mPe(configDataTearlessGateEffectInfo.Conditions, Grid2D.Null))
			{
				p3 = 12736;
				return false;
			}
			if (configDataTearlessGateEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Damage)
			{
				if (!_0024zmc(p1, configDataTearlessGateEffectInfo.P1, p2, out p3))
				{
					return false;
				}
			}
			else if (configDataTearlessGateEffectInfo.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_RandomDamage && !_0024zmc(p1, configDataTearlessGateEffectInfo.P3.get_Item(0), p2, out p3))
			{
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	protected bool _0024wmc(int p1, Grid2D p2, out int p3)
	{
		foreach (ConfigDataTearlessGateEffectInfo effectConf in ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1).EffectConfs)
		{
			if (effectConf.EffectType != TearlessGateItemEffectType.TearlessGateItemEffectType_Event)
			{
				continue;
			}
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(effectConf.P1);
			if (configDataTearlessGateEventInfo == null)
			{
				p3 = int.MinValue;
				return false;
			}
			TearlessGateGameInfo tearlessGateGameInfo = _0024XPb._0024JkE();
			switch (configDataTearlessGateEventInfo.EventType)
			{
			case TearlessGateEventType.TearlessGateEventType_ChangeFabaoEnergy:
				if (configDataTearlessGateEventInfo.Param1 > 0 && tearlessGateGameInfo.FabaoEnergy >= _0024gmc())
				{
					p3 = 12784;
					return false;
				}
				break;
			case TearlessGateEventType.TearlessGateEventType_ChangeFatigue:
				if (configDataTearlessGateEventInfo.Param1 > 0 && tearlessGateGameInfo.FatigueValue >= tearlessGateGameInfo.MaxFatigueValue)
				{
					p3 = 12765;
					return false;
				}
				break;
			}
		}
		p3 = 0;
		return true;
	}

	protected void _0024Wmc()
	{
		m_items.Clear();
		foreach (BagItem item in m_compBagBase._0024miD<BagItem>(ItemType.ItemType_TearlessGateSecret))
		{
			if (item.m_count <= 0)
			{
				continue;
			}
			for (int i = 0; i < item.m_count; i++)
			{
				TearlessItem tearlessItem = _0024Xmc(item.m_itemId);
				if (tearlessItem == null)
				{
					break;
				}
				_0024wLc(tearlessItem._0024lPe());
			}
		}
	}

	protected void _0024xmc()
	{
		m_compBagBase._0024siD(ItemType.ItemType_TearlessGateSecret, GameFunctionType.GameFunctionType_TearlessGate);
		m_items.Clear();
	}

	protected TearlessItem _0024Xmc(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1) == null)
		{
			return null;
		}
		TearlessItem tearlessItem = new TearlessItem(p1, this);
		m_items.Add(tearlessItem);
		return tearlessItem;
	}

	protected void _0024ymc(int p1, int p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return;
		}
		m_compBagBase._0024OiD(configDataItemInfo.ItemType, p1, p2, GameFunctionType.GameFunctionType_TearlessGate);
		for (int i = 0; i < p2; i++)
		{
			TearlessItem tearlessItem = m_items.Find((TearlessItem tearlessItem2) => tearlessItem2.Config.ID == p1);
			if (tearlessItem == null)
			{
				break;
			}
			m_items.Remove(tearlessItem);
			foreach (ITearlessGateBuf item in tearlessItem._0024lPe())
			{
				_0024WLc(item);
			}
		}
	}

	protected int _0024Ymc(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1)?.MaxCount ?? 0;
	}

	protected bool _0024zmc(int p1, int p2, Grid2D p3, out int p4)
	{
		ConfigDataTearlessGateDamageInfo configDataTearlessGateDamageInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(p2);
		if (configDataTearlessGateDamageInfo == null)
		{
			p4 = int.MinValue;
			return false;
		}
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1);
		switch (configDataTearlessGateDamageInfo.SelectType)
		{
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Specific:
			if (!_0024lMc(p3, out p4))
			{
				return false;
			}
			break;
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_NoSelect:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Random:
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_EveryTimeRandom:
			if (Grid2D._0024HFb(p3, Grid2D.Null))
			{
				p4 = int.MinValue;
				return false;
			}
			if (_0024SPe().Count == 0)
			{
				p4 = 12737;
				return false;
			}
			break;
		case TearlessGateTargetSelectModeType.TearlessGateTargetSelectModeType_Grid:
			if (configDataTearlessGateItemInfo.IsMustHit && _0024tPe(configDataTearlessGateDamageInfo.DamageFormType, p3).Count == 0)
			{
				p4 = 12737;
				return false;
			}
			break;
		default:
			p4 = int.MinValue;
			return false;
		}
		p4 = 0;
		return true;
	}

	protected void _0024Zmc(IEnumerable<int> p1, TearlessGateItemType p2, ref List<int> p3, ref List<int> p4)
	{
		foreach (int item in p1)
		{
			_0024AMc(item, p2, ref p3, ref p4);
		}
	}

	protected void _0024aMc(IEnumerable<BagItem> p1, TearlessGateItemType p2, ref List<int> p3, ref List<int> p4)
	{
		foreach (BagItem item in p1)
		{
			for (int i = 0; i < item.m_count; i++)
			{
				_0024AMc(item.m_itemId, p2, ref p3, ref p4);
			}
		}
	}

	protected void _0024AMc(int p1, TearlessGateItemType p2, ref List<int> p3, ref List<int> p4)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(p1);
		if (configDataTearlessGateItemInfo == null || configDataTearlessGateItemInfo.ItemType != p2)
		{
			return;
		}
		foreach (ConfigDataTearlessGateEffectInfo effectConf in configDataTearlessGateItemInfo.EffectConfs)
		{
			if (effectConf.EffectType == TearlessGateItemEffectType.TearlessGateItemEffectType_Assist && ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(effectConf.P1) != null)
			{
				int p5 = effectConf.P2;
				if (p5 == 1 || p5 == 3)
				{
					p3.Add(effectConf.P1);
				}
				if (p5 == 2 || p5 == 3)
				{
					p4.Add(effectConf.P1);
				}
			}
		}
	}

	protected virtual void _0024qPe()
	{
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (BagItem item in m_compBagBase._0024miD<BagItem>(ItemType.ItemType_TearlessGateSecret))
		{
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(item.m_itemId);
			if (configDataTearlessGateItemInfo == null)
			{
				continue;
			}
			int num = _0024Ymc(item.m_itemId);
			if (num == 0 || item.m_count <= num)
			{
				continue;
			}
			int num2 = item.m_count - num;
			_0024ymc(item.m_itemId, num2);
			foreach (ItemInfo recycleExchangeItem in configDataTearlessGateItemInfo.RecycleExchangeItems)
			{
				ItemInfo itemInfo = recycleExchangeItem.Copy();
				itemInfo.Count *= num2;
				list.Add(itemInfo);
			}
		}
		_0024QPe(list);
	}

	protected virtual void _0024QPe(IEnumerable<ItemInfo> p1)
	{
	}

	protected bool _0024bMc()
	{
		return _0024xLc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanActiveItem);
	}

	protected bool _0024BMc()
	{
		return _0024xLc(TearlessGateBufFuncType.TearlessGateBufFuncType_BanBattleActiveItem);
	}

	private int _0024cMc(params TearlessGateItemType[] p1)
	{
		int num = 0;
		foreach (BagItem item in m_compBagBase._0024miD<BagItem>(ItemType.ItemType_TearlessGateSecret))
		{
			ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(item.m_itemId);
			if (configDataTearlessGateItemInfo != null && p1.Contains(configDataTearlessGateItemInfo.ItemType))
			{
				num += item.m_count;
			}
		}
		return num;
	}

	private bool _0024CMc(TearlessGateItemType p1)
	{
		if (p1 == TearlessGateItemType.TearlessGateItemType_Active || p1 == TearlessGateItemType.TearlessGateItemType_FaBaoActive || p1 == TearlessGateItemType.TearlessGateItemType_MissionActive)
		{
			return true;
		}
		return false;
	}

	protected void _0024dMc(BagItem p1)
	{
		if (_0024XPb._0024JkE() == null || p1.ItemConfig.ItemType != ItemType.ItemType_TearlessGateSecret)
		{
			return;
		}
		for (int i = 0; i < p1.m_count; i++)
		{
			TearlessItem tearlessItem = _0024Xmc(p1.m_itemId);
			if (tearlessItem == null)
			{
				break;
			}
			_0024wLc(tearlessItem._0024lPe());
		}
		_0024XPb._0024IKE(TearlessGateStatType.AddItem, p1.m_itemId, p1.m_count);
	}

	public int _0024rPe(int p1)
	{
		return m_compBagBase._0024liD<BagItem>(ItemType.ItemType_TearlessGateSecret, p1)?.m_count ?? 0;
	}

	public int _0024RPe()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TearlessGateFishCoin);
		return _0024rPe(configDataConfigableConstInt);
	}

	protected void _0024DMc()
	{
		if (_0024XPb._0024JkE() != null)
		{
			_0024eMc(_0024XPb._0024zkE());
		}
	}

	protected void _0024eMc(TearlessGateGridInfo[,] p1)
	{
		int upperBound = p1.GetUpperBound(0);
		int upperBound2 = p1.GetUpperBound(1);
		for (int i = p1.GetLowerBound(0); i <= upperBound; i++)
		{
			for (int j = p1.GetLowerBound(1); j <= upperBound2; j++)
			{
				if (p1[i, j] is TearlessGateBattleGridInfo p2)
				{
					_0024FMc(p2);
				}
			}
		}
	}

	protected void _0024EMc()
	{
		m_monsters.Clear();
		m_levelToMonstersCache.Clear();
	}

	protected TearlessGateBattleGridInfo _0024fMc(int p1, Grid2D p2)
	{
		ConfigDataTearlessGateBattleEventInfo configDataTearlessGateBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateBattleEventInfo(p1);
		TearlessGateBattleGridInfo tearlessGateBattleGridInfo = new TearlessGateBattleGridInfo
		{
			GridType = TearlessGateGridType.Battle,
			Pos = p2
		};
		tearlessGateBattleGridInfo.MonsterId = configDataTearlessGateBattleEventInfo.ID;
		tearlessGateBattleGridInfo.MaxHp = configDataTearlessGateBattleEventInfo.MonsterHp;
		tearlessGateBattleGridInfo.Hp = tearlessGateBattleGridInfo.MaxHp;
		tearlessGateBattleGridInfo.BufIds.AddRange(configDataTearlessGateBattleEventInfo.Bufs);
		int num = Math.Max(0, _0024XPb._0024pkE());
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = _0024IMc(configDataTearlessGateBattleEventInfo.MonsterType);
		if (configDataTearlessGateFacultyEffectInfo != null && configDataTearlessGateFacultyEffectInfo.P1 >= num)
		{
			tearlessGateBattleGridInfo._0024Gnb(TearlessGateGridFlag.CanSkip);
		}
		_0024FMc(tearlessGateBattleGridInfo);
		return tearlessGateBattleGridInfo;
	}

	protected TearlessGateMonster _0024FMc(TearlessGateBattleGridInfo p1)
	{
		TearlessGateMonster tearlessGateMonster = new TearlessGateMonster(p1, this);
		m_monsters.set_Item(p1.Pos, tearlessGateMonster);
		return tearlessGateMonster;
	}

	public TearlessGateMonster _0024lde(Grid2D p1)
	{
		return _0024sPe(p1);
	}

	public TearlessGateMonster _0024sPe(Grid2D p1)
	{
		TearlessGateMonster value = null;
		if (_0024gMc().TryGetValue(p1, out value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<Grid2D, TearlessGateMonster> _0024gMc()
	{
		_0024NMc();
		return m_monsters;
	}

	public Dictionary<Grid2D, TearlessGateMonster> _0024GMc()
	{
		return new Dictionary<Grid2D, TearlessGateMonster>(_0024gMc());
	}

	private IEnumerable<TearlessGateMonster> _0024hMc()
	{
		foreach (KeyValuePair<Grid2D, TearlessGateMonster> item in _0024gMc())
		{
			if (item.Value._0024PNc()._0024Sjd())
			{
				yield return item.Value;
			}
		}
	}

	protected void _0024HMc(int p1, int p2)
	{
		if (p1 < 0 || p2 < 0 || p1 == p2)
		{
			return;
		}
		m_levelToMonstersCache.set_Item(p1, m_monsters);
		Dictionary<Grid2D, TearlessGateMonster> value = null;
		if (m_levelToMonstersCache.TryGetValue(p2, out value))
		{
			m_monsters = value;
			return;
		}
		m_monsters = new Dictionary<Grid2D, TearlessGateMonster>();
		TearlessGateLevelInfo tearlessGateLevelInfo = _0024XPb._0024mkE(p2);
		if (tearlessGateLevelInfo != null)
		{
			_0024eMc(tearlessGateLevelInfo.GridInfos);
		}
	}

	protected void _0024iMc(TearlessGateStageType p1)
	{
		foreach (TearlessGateMonster value in _0024GMc().Values)
		{
			value._0024UNc(p1);
		}
	}

	public List<Grid2D> _0024SPe()
	{
		List<Grid2D> list = new List<Grid2D>();
		TearlessGateGridInfo[,] array = _0024pPe();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (_0024VPe(tearlessGateGridInfo.Pos))
			{
				list.Add(tearlessGateGridInfo.Pos);
			}
		}
		return list;
	}

	public List<TearlessGateBattleGridInfo> _0024tPe(SkillFormType p1, Grid2D p2)
	{
		List<TearlessGateBattleGridInfo> list = new List<TearlessGateBattleGridInfo>();
		TearlessGateGridInfo p3 = _0024Bde(p2);
		ListUsePool<TearlessGateGridInfo> listUsePool = SkillFormHelper._0024Dy(this, p3, p1);
		foreach (TearlessGateGridInfo item in listUsePool)
		{
			if (item is TearlessGateBattleGridInfo tearlessGateBattleGridInfo && _0024VPe(tearlessGateBattleGridInfo.Pos))
			{
				list.Add(tearlessGateBattleGridInfo);
			}
		}
		listUsePool._0024if();
		return list;
	}

	protected ConfigDataTearlessGateFacultyEffectInfo _0024IMc(TearlessGateMonsterType p1)
	{
		IEnumerable<ConfigDataTearlessGateFacultyEffectInfo> enumerable = ((p1 != TearlessGateMonsterType.TearlessGateMonsterType_Boss && p1 != TearlessGateMonsterType.TearlessGateMonsterType_Elite) ? _0024PPe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_SkipNormalMonster) : _0024PPe(TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_SkipBossMonster));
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

	protected void _0024jMc(Grid2D p1)
	{
		if (_0024Bde(p1) is TearlessGateBattleGridInfo p2)
		{
			_0024TPe(p2);
		}
	}

	protected virtual void _0024TPe(TearlessGateBattleGridInfo p1)
	{
		_0024UPe(p1);
		_0024JPe(TearlessGateStageType.TearlessGateStageType_MonsterDeadAfter);
	}

	protected void _0024JMc(List<Grid2D> p1)
	{
		List<TearlessGateBattleGridInfo> list = null;
		foreach (Grid2D item in p1)
		{
			if (_0024Bde(item) is TearlessGateBattleGridInfo tearlessGateBattleGridInfo && !tearlessGateBattleGridInfo._0024gnb())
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
			_0024uPe(list);
		}
	}

	public virtual void _0024uPe(List<TearlessGateBattleGridInfo> p1)
	{
		bool flag = false;
		foreach (TearlessGateBattleGridInfo item in p1)
		{
			if (item._0024Hnb() && !item._0024gnb())
			{
				flag = true;
				_0024UPe(item);
			}
		}
		if (flag)
		{
			_0024JPe(TearlessGateStageType.TearlessGateStageType_MonsterDeadAfter);
		}
	}

	protected virtual void _0024UPe(TearlessGateBattleGridInfo p1)
	{
		_0024RLc();
	}

	public void _0024vPe(List<Grid2D> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		TearlessGateDamageUnitResultInfo p2 = new TearlessGateDamageUnitResultInfo();
		foreach (Grid2D item in p1)
		{
			_0024KMc(item, ref p2);
		}
		_0024Ope(p2);
		_0024JMc(p1);
	}

	protected void _0024kMc(Grid2D p1)
	{
		TearlessGateDamageUnitResultInfo p2 = new TearlessGateDamageUnitResultInfo();
		_0024KMc(p1, ref p2);
		_0024Ope(p2);
		_0024jMc(p1);
	}

	private void _0024KMc(Grid2D p1, ref TearlessGateDamageUnitResultInfo p2)
	{
		TearlessGateMonster tearlessGateMonster = _0024sPe(p1);
		if (tearlessGateMonster != null && !tearlessGateMonster._0024QNc() && !tearlessGateMonster._0024PNc()._0024gnb())
		{
			TearlessGateDamageViewInfo item = TearlessGateHelper._0024Rnb(_0024cmc(tearlessGateMonster._0024PNc().Hp, 0, p1), tearlessGateMonster._0024PNc());
			p2.DamageViewInfos.Add(item);
		}
	}

	protected bool _0024lMc(Grid2D p1, out int p2)
	{
		TearlessGateMonster tearlessGateMonster = _0024sPe(p1);
		if (tearlessGateMonster == null)
		{
			p2 = 12733;
			return false;
		}
		return _0024LMc(tearlessGateMonster, out p2);
	}

	protected bool _0024LMc(TearlessGateMonster p1, out int p2)
	{
		if (!_0024mMc(p1))
		{
			p2 = 12734;
			return false;
		}
		List<TearlessGateMonster> list = _0024MMc();
		if (list != null && !list.Contains(p1))
		{
			p2 = 12735;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024VPe(Grid2D p1)
	{
		TearlessGateMonster tearlessGateMonster = _0024sPe(p1);
		if (tearlessGateMonster == null)
		{
			return false;
		}
		return _0024mMc(tearlessGateMonster);
	}

	protected bool _0024mMc(TearlessGateMonster p1)
	{
		return p1._0024wNc();
	}

	protected List<TearlessGateMonster> _0024MMc()
	{
		List<TearlessGateMonster> list = null;
		foreach (KeyValuePair<Grid2D, TearlessGateMonster> item in _0024gMc())
		{
			TearlessGateMonster value = item.Value;
			if (!value._0024QNc() && _0024mMc(value) && value._0024uNc(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Mock))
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

	protected void _0024nMc(Grid2D p1)
	{
		if (_0024sPe(p1) == null)
		{
			return;
		}
		foreach (KeyValuePair<Grid2D, TearlessGateMonster> item in _0024gMc())
		{
			if (!Grid2D._0024hFb(item.Value._0024PNc().Pos, p1))
			{
				item.Value._0024VNc(p1);
			}
		}
	}

	public void _0024wPe(Grid2D p1, int p2)
	{
		_0024XPb._0024PKE(p1, p2);
	}

	public void _0024WPe(Grid2D p1, int p2)
	{
		_0024XPb._0024qKE(p1, p2);
	}

	private void _0024NMc()
	{
		TearlessGateGridInfo[,] array = _0024XPb._0024zkE();
		foreach (TearlessGateGridInfo tearlessGateGridInfo in array)
		{
			if (tearlessGateGridInfo is TearlessGateBattleGridInfo tearlessGateBattleGridInfo)
			{
				TearlessGateMonster value = null;
				if (!m_monsters.TryGetValue(tearlessGateGridInfo.Pos, out value) || value._0024PNc() != tearlessGateBattleGridInfo)
				{
					_0024FMc(tearlessGateBattleGridInfo);
				}
			}
		}
	}

	protected void _0024oMc()
	{
		m_propertiesCalculaterPool = PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true);
		m_propertiesCalculater = m_propertiesCalculaterPool._0024NqC() as PropertiesCalculater;
	}

	protected void _0024OMc(IPropertiesProvider p1)
	{
		m_propertiesCalculater._0024nw(p1);
	}

	protected void _0024pMc(IPropertiesProvider p1)
	{
		m_propertiesCalculater._0024Nw(p1);
	}

	public Fix64 _0024xPe(PropertiesId p1)
	{
		return m_propertiesCalculater._0024LGC(p1);
	}

	public IPropertiesCalculaterPool _0024XPe()
	{
		return m_propertiesCalculaterPool;
	}
}
