using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompXiyouBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompXiyouBase, IGamePlayerComp, IGamePlayerXiyouBase, IXiyouGameEnv, ICustomizedProviderForBattle, ISouShenProviderForBattle
{
	protected EventPipe<XiyouEvent> m_eventPipe = new EventPipe<XiyouEvent>();

	protected LBXiyouGame m_lbGame;

	private IXiyouDataContainerBase _0024WQb;

	protected IGamePlayerCompBagBase m_compBagBase;

	private IGamePlayerCompUnrealSeaBase _0024xQb;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompSouShenBase m_compSouShenBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IOperateLog m_operateLog;

	public override string GetName()
	{
		return "Xiyou";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024fQB()._0024ypD<GamePlayerCompBattleBase>("Battle");
		_0024xQb = _0024fQB()._0024ypD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compSouShenBase = _0024fQB()._0024ypD<IGamePlayerCompSouShenBase>("SouShen");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		_0024WQb = _0024fQB()._0024IQd();
		_0024cQc();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compBattleBase._0024Ikd(this);
		m_compBattleBase._0024Jkd(this);
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		return true;
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_lbGame != null)
		{
			_0024Zqe(m_lbGame);
		}
	}

	protected void _0024cQc()
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo != null)
		{
			m_lbGame = new LBXiyouGame(xiyouGameInfo, this);
		}
	}

	public bool _0024hae(int _1, int _1, int _1, int _1, out int _1)
	{
		if (_1 != ConfigDataXiyouConstInfo.ConstValue.GameConfID)
		{
			_1 = 14305;
			return false;
		}
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(_1);
		if (configDataXiyouGameInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!configDataXiyouGameInfo.DifficultyEffectInfoList.Contains(_1))
		{
			_1 = 14305;
			return false;
		}
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(_1);
		if (configDataXiyouDifficultyEffectInfo == null)
		{
			_1 = -111;
			return false;
		}
		if ((_0024WQb._0024dlE(_1)?.HighestPassedLevel ?? 0) < configDataXiyouDifficultyEffectInfo.PreDifficulty)
		{
			_1 = 14318;
			return false;
		}
		if (!_0024Mae(_1).Contains(_1))
		{
			_1 = 14308;
			return false;
		}
		if (!_0024nae(_1).Contains(_1))
		{
			_1 = 14307;
			return false;
		}
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo != null && !xiyouGameInfo.IsFinish)
		{
			_1 = 14306;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Hae(out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null)
		{
			_1 = 14301;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId) == null)
		{
			_1 = -111;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024iae(int _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			_1 = 14301;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId) == null)
		{
			_1 = -111;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint != null)
		{
			_1 = 14309;
			return false;
		}
		if (xiyouGameInfo.Level >= xiyouGameInfo.MapInfo.WayPointGroupConfIdList.Count)
		{
			_1 = 14305;
			return false;
		}
		if (_1 < 0 || _1 >= xiyouGameInfo.MapInfo.WayPointGroupConfIdList.get_Item(xiyouGameInfo.Level).Count)
		{
			_1 = 14305;
			return false;
		}
		if (xiyouGameInfo.Level > 0 && xiyouGameInfo.SelectedWayPointIdxList.Count != 0)
		{
			int num = xiyouGameInfo.SelectedWayPointIdxList.get_Item(xiyouGameInfo.SelectedWayPointIdxList.Count - 1);
			int item = _0024MQc(num, _1);
			if (!xiyouGameInfo.MapInfo.LinkInfoList.get_Item(xiyouGameInfo.Level - 1).Contains(item))
			{
				_1 = 14314;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024Iae(int _1, List<int> _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			_1 = 14301;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint == null || xiyouGameInfo.CurWayPoint.EventInfo == null || xiyouGameInfo.CurWayPoint.EventInfo.EventType != XiyouEventType.XiyouEventType_Shop)
		{
			_1 = 14312;
			return false;
		}
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId);
		if (configDataXiyouGameInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!(xiyouGameInfo.CurWayPoint.EventInfo is XiyouShopEventInfo xiyouShopEventInfo))
		{
			_1 = 14312;
			return false;
		}
		XiyouShopEventInfo.ShopItem shopItem = xiyouShopEventInfo.ShopItems.Find((XiyouShopEventInfo.ShopItem shopItem2) => shopItem2.Id == _1);
		if (shopItem == null)
		{
			_1 = 14313;
			return false;
		}
		if (xiyouGameInfo.Gold < shopItem.Price)
		{
			_1 = 14315;
			return false;
		}
		if (shopItem.BuyTimes >= shopItem.BuyTimesMax)
		{
			_1 = 14319;
			return false;
		}
		ConfigDataXiyouShopItemInfo configDataXiyouShopItemInfo = ConfigDataLoader.Instance.GetConfigDataXiyouShopItemInfo(_1);
		switch (configDataXiyouShopItemInfo.Type)
		{
		case XiyouShopItemType.XiyouShopItemType_RemoveCard:
		{
			if (_1.Count <= 0 || _1.Count > configDataXiyouShopItemInfo.P2)
			{
				_1 = -33;
				return false;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (int item in _1)
			{
				if (dictionary.ContainsKey(item))
				{
					dictionary.get_Item(item)++;
				}
				else
				{
					dictionary.set_Item(item, 1);
				}
			}
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				if (xiyouGameInfo.CardGroupInfo._0024qLb(item2.Key) < item2.Value)
				{
					_1 = 14316;
					return false;
				}
			}
			break;
		}
		case XiyouShopItemType.XiyouShopItemType_CustomizeCard:
			if (xiyouGameInfo.CardShopInfo.CustomizeCardTimes >= configDataXiyouGameInfo.CanCustomizeCardCount + _0024oFe())
			{
				_1 = 14319;
				return false;
			}
			if (_1.Count <= 0 || _1.Count > configDataXiyouShopItemInfo.P2)
			{
				_1 = -33;
				return false;
			}
			foreach (int item3 in _1)
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item3);
				if (configDataSouShenCardInfo == null)
				{
					_1 = -111;
					return false;
				}
				if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character && xiyouGameInfo.CardGroupInfo._0024OLb(item3))
				{
					_1 = 14317;
					return false;
				}
			}
			break;
		}
		_1 = 0;
		return true;
	}

	public bool _0024jae(List<XiyouGetRewardReqParam> _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			_1 = 14301;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint == null || xiyouGameInfo.CurWayPoint.EventInfo == null || xiyouGameInfo.CurWayPoint.EventInfo.EventType != XiyouEventType.XiyouEventType_Reward)
		{
			_1 = 14312;
			return false;
		}
		ConfigDataXiyouRewardEventInfo configDataXiyouRewardEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRewardEventInfo(xiyouGameInfo.CurWayPoint.EventInfo.EventId);
		if (configDataXiyouRewardEventInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!(xiyouGameInfo.CurWayPoint.EventInfo is XiyouRewardEventInfo xiyouRewardEventInfo))
		{
			_1 = 14312;
			return false;
		}
		if (_1.Count == 0)
		{
			_1 = 14305;
			return false;
		}
		if (_1.Count > 1 && !configDataXiyouRewardEventInfo.CanGetAll)
		{
			_1 = 14305;
			return false;
		}
		List<XiyouRewardEventInfo.RewardItem> rewardItems = xiyouRewardEventInfo.RewardItems;
		if (_1.Count > rewardItems.Count)
		{
			_1 = 14305;
			return false;
		}
		if ((from xiyouGetRewardReqParam in _1
			group xiyouGetRewardReqParam by xiyouGetRewardReqParam.Index).Any((IGrouping<int, XiyouGetRewardReqParam> source) => source.Count() > 1))
		{
			_1 = 14305;
			return false;
		}
		foreach (XiyouGetRewardReqParam item in _1)
		{
			if (item.Index < 0 || item.Index >= rewardItems.Count)
			{
				_1 = 14305;
				return false;
			}
			XiyouRewardEventInfo.RewardItem rewardItem = rewardItems.get_Item(item.Index);
			if (!rewardItem.IsSelect && rewardItem.Type == XiyouRewardType.XiyouRewardType_RelicChest && (item.SubIndex < 0 || item.SubIndex >= rewardItem.Relics.Count))
			{
				_1 = 14305;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024Jae(int _1, List<int> _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			_1 = 14301;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint == null || xiyouGameInfo.CurWayPoint.EventInfo == null)
		{
			_1 = 14305;
			return false;
		}
		switch (xiyouGameInfo.CurWayPoint.EventInfo.EventType)
		{
		case XiyouEventType.XiyouEventType_Choose:
		{
			if (!(xiyouGameInfo.CurWayPoint.EventInfo is XiyouChooseEventInfo xiyouChooseEventInfo))
			{
				_1 = 14312;
				return false;
			}
			ConfigDataXiyouChooseEventInfo configDataXiyouChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(xiyouChooseEventInfo.EventId);
			if (configDataXiyouChooseEventInfo == null)
			{
				_1 = 14312;
				return false;
			}
			if (_1 < 0 || _1 >= configDataXiyouChooseEventInfo.XiyouEffectList.Count)
			{
				_1 = 14305;
				return false;
			}
			ConfigDataXiyouChooseEffectInfo configDataXiyouChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEffectInfo(configDataXiyouChooseEventInfo.XiyouEffectList.get_Item(_1));
			if (configDataXiyouChooseEffectInfo == null)
			{
				_1 = -111;
				return false;
			}
			if (!_0024LQc(configDataXiyouChooseEffectInfo.ConditionList))
			{
				_1 = 14321;
				return false;
			}
			if (!_0024mQc(configDataXiyouChooseEffectInfo, _1, _1, out _1))
			{
				return false;
			}
			break;
		}
		case XiyouEventType.XiyouEventType_NormalBattle:
		case XiyouEventType.XiyouEventType_EliteBattle:
		case XiyouEventType.XiyouEventType_BossBattle:
			if (!(xiyouGameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo))
			{
				_1 = 14312;
				return false;
			}
			if (xiyouBattleEventInfo.State != XiyouBattleEventInfo.EventState.BattleFinish)
			{
				_1 = 14320;
				return false;
			}
			break;
		default:
			_1 = 14305;
			return false;
		case XiyouEventType.XiyouEventType_Shop:
		case XiyouEventType.XiyouEventType_Reward:
			break;
		}
		_1 = 0;
		return true;
	}

	public bool _0024kae(int _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			_1 = 14301;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(_1) == null)
		{
			_1 = 14300;
			return false;
		}
		if (xiyouGameInfo.CardShopInfo.OpenedPackInfo != null)
		{
			_1 = 14311;
			return false;
		}
		switch (_0024iQc(_1))
		{
		case XiyouOpenPackCostType.Invalid:
			_1 = 14303;
			return false;
		case XiyouOpenPackCostType.PackCoin:
			if (!_0024mae(xiyouGameInfo.GameConfId).Contains(_1))
			{
				_1 = 14302;
				return false;
			}
			break;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Kae(List<int> _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			_1 = 14301;
			return false;
		}
		XiyouCardShopInfo cardShopInfo = xiyouGameInfo.CardShopInfo;
		if (cardShopInfo.OpenedPackInfo == null)
		{
			_1 = 14304;
			return false;
		}
		if (_1.Distinct().Count() != Enumerable.Count(_1))
		{
			_1 = 14305;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(cardShopInfo.OpenedPackInfo.PackId) == null)
		{
			_1 = 3101;
			return false;
		}
		if (_1.Count > cardShopInfo.OpenedPackInfo.SelectCount)
		{
			_1 = 14305;
			return false;
		}
		foreach (int item in _1)
		{
			if (item < 0 || item > cardShopInfo.OpenedPackInfo.PackCards.Count)
			{
				_1 = 14305;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public XiyouGameInfo _0024lae()
	{
		return _0024WQb._0024ClE();
	}

	public XiyouGlobalInfo _0024Lae(int _1)
	{
		return _0024WQb._0024dlE(_1);
	}

	public int _0024CQc()
	{
		return ConfigDataXiyouConstInfo.ConstValue.GameConfID;
	}

	public IEnumerable<int> _0024mae(int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null)
		{
			yield break;
		}
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId);
		foreach (int canBuyPackId in configDataXiyouGameInfo.CanBuyPackIdList)
		{
			yield return canBuyPackId;
		}
		XiyouGlobalInfo xiyouGlobalInfo = _0024WQb._0024dlE(_1);
		if (xiyouGlobalInfo != null)
		{
			foreach (int unlockedCanByCardPackId in xiyouGlobalInfo.UnlockedCanByCardPackIds)
			{
				yield return unlockedCanByCardPackId;
			}
		}
		if (m_lbGame == null)
		{
			yield break;
		}
		foreach (int item in m_lbGame._0024Yrc())
		{
			yield return item;
		}
	}

	public IEnumerable<int> _0024Mae(int _1)
	{
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(_1);
		foreach (int initMonsterRefinerId in configDataXiyouGameInfo.InitMonsterRefinerIdList)
		{
			yield return initMonsterRefinerId;
		}
		XiyouGlobalInfo xiyouGlobalInfo = _0024WQb._0024dlE(_1);
		if (xiyouGlobalInfo == null)
		{
			yield break;
		}
		foreach (int unlockedInitMonsterRefinerId in xiyouGlobalInfo.UnlockedInitMonsterRefinerIds)
		{
			yield return unlockedInitMonsterRefinerId;
		}
	}

	public IEnumerable<int> _0024nae(int _1)
	{
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(_1);
		foreach (int initRelicId in configDataXiyouGameInfo.InitRelicIdList)
		{
			yield return initRelicId;
		}
		XiyouGlobalInfo xiyouGlobalInfo = _0024WQb._0024dlE(_1);
		if (xiyouGlobalInfo == null)
		{
			yield break;
		}
		foreach (int unlockedInitRelicId in xiyouGlobalInfo.UnlockedInitRelicIds)
		{
			yield return unlockedInitRelicId;
		}
	}

	public bool _0024HFe(int _1, out int _1)
	{
		_1 = 0;
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null)
		{
			_1 = 14301;
			return false;
		}
		if (!xiyouGameInfo.IsFinish)
		{
			_1 = 14310;
			return false;
		}
		if (xiyouGameInfo.GameRecordSaved)
		{
			_1 = 14553;
			return false;
		}
		if (_1 != 0 && _0024WQb._0024ulE(_1) == null)
		{
			_1 = 14554;
			return false;
		}
		if (_1 == 0 && _0024WQb._0024TlE().Count() >= ConfigDataXiyouConstInfo.ConstValue.GameRecordMax)
		{
			_1 = 14550;
			return false;
		}
		return true;
	}

	public bool _0024iFe(int _1, out int _1)
	{
		_1 = 0;
		if (_0024WQb._0024ulE(_1) == null)
		{
			_1 = 14551;
			return false;
		}
		return true;
	}

	public IEnumerable<XiyouGameRecordInfo> _0024IFe()
	{
		return _0024WQb._0024TlE();
	}

	public XiyouGameRecordInfo _0024jFe(int _1)
	{
		return _0024WQb._0024ulE(_1);
	}

	public void _0024yqe(int _1)
	{
		_0024gQB("[xiyou] AddGold count={0} curCount={1}", _1, _0024KQe());
		_0024WQb._0024MlE(_1);
		if (_1 >= 0)
		{
			return;
		}
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo != null)
		{
			ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
			if (configDataXiyouDifficultyEffectInfo != null)
			{
				m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.XiyouUseGold, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, -_1));
			}
		}
	}

	protected void _0024dQc(XiyouGameInfo _1)
	{
		_0024WQb._0024FlE(_1);
		_0024cQc();
	}

	protected void _0024DQc()
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		int num = 0;
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId);
		if (configDataXiyouGameInfo.CompleteFacultyPoint.Count >= xiyouGameInfo.Level && xiyouGameInfo.Level > 0)
		{
			num = configDataXiyouGameInfo.CompleteFacultyPoint.get_Item(xiyouGameInfo.Level - 1);
			m_compBasicCtxBase._0024eID(CurrencyType.CurrencyType_XiyouFacultyPoint, num, GameFunctionType.GameFunctionType_Xiyou);
		}
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		if (xiyouGameInfo.IsFinish)
		{
			_0024WQb._0024DlE(xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level);
			_0024tQc();
		}
		int num2 = 0;
		int num3 = 0;
		if (xiyouGameInfo.CardGroupInfo != null)
		{
			num2 = xiyouGameInfo.MonsterRefinerId;
			num3 = xiyouGameInfo.CardGroupInfo._0024ILb();
		}
		int num4 = (int)((double)xiyouGameInfo.MosterRefinerCurHp * 10000.0 / (double)xiyouGameInfo.MosterRefinerHpMax);
		HashSet<int> hashSet = new HashSet<int>();
		int num5 = 0;
		foreach (XiyouRelicInfo relicInfo in xiyouGameInfo.RelicInfos)
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = relicInfo._0024Rnb();
			if (configDataXiyouRelicsInfo != null && configDataXiyouRelicsInfo.RelicsType == XiyouRelicsType.XiyouRelicsType_Normal)
			{
				hashSet.Add(relicInfo.m_id);
				num5++;
			}
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int completedWayPointId in xiyouGameInfo.CompletedWayPointIdList)
		{
			ConfigDataXiyouWayPointInfo configDataXiyouWayPointInfo = ConfigDataLoader.Instance.GetConfigDataXiyouWayPointInfo(completedWayPointId);
			if (configDataXiyouWayPointInfo != null)
			{
				int type = (int)configDataXiyouWayPointInfo.Type;
				if (dictionary.ContainsKey(type))
				{
					int key = type;
					int value = dictionary.get_Item(key) + 1;
					dictionary.set_Item(key, value);
				}
				else
				{
					dictionary.set_Item(type, 1);
				}
			}
		}
		int num6 = 1;
		ObjectGameEvent objectGameEvent = new ObjectGameEvent(GameEventIdDefine.XiyouFinishGame, 10);
		objectGameEvent._0024chb(0, xiyouGameInfo.GameConfId);
		objectGameEvent._0024chb(1, configDataXiyouDifficultyEffectInfo.Level);
		objectGameEvent._0024chb(2, num2);
		objectGameEvent._0024chb(3, num4);
		objectGameEvent._0024chb(4, hashSet);
		objectGameEvent._0024chb(5, num3);
		objectGameEvent._0024chb(6, num5);
		objectGameEvent._0024chb(7, dictionary);
		objectGameEvent._0024chb(8, xiyouGameInfo.IsFinish);
		objectGameEvent._0024chb(9, num6);
		m_compPipeBase._0024QsD(objectGameEvent);
		m_operateLog.OutputXiyouLingYang(xiyouGameInfo, 2, null, 0, num);
		_0024WQb._0024FlE(null);
		if (m_lbGame != null)
		{
			_0024Zqe(m_lbGame);
		}
	}

	protected void _0024eQc(XiyouWayPointInfo _1)
	{
		_0024WQb._0024GlE(_1);
		_0024PQc(new XiyouEventSelectWayPoint());
	}

	protected void _0024EQc(int _1, List<int> _1)
	{
		XiyouShopEventInfo.ShopItem shopItem = (_0024WQb._0024ClE().CurWayPoint.EventInfo as XiyouShopEventInfo).ShopItems.Find((XiyouShopEventInfo.ShopItem shopItem2) => shopItem2.Id == _1);
		_0024yqe(-shopItem.Price);
		ConfigDataXiyouShopItemInfo configDataXiyouShopItemInfo = ConfigDataLoader.Instance.GetConfigDataXiyouShopItemInfo(_1);
		switch (configDataXiyouShopItemInfo.Type)
		{
		case XiyouShopItemType.XiyouShopItemType_CardPack:
			_0024jQc(configDataXiyouShopItemInfo.P1, 1);
			break;
		case XiyouShopItemType.XiyouShopItemType_Relic:
			_0024OQc(shopItem.Relic);
			break;
		case XiyouShopItemType.XiyouShopItemType_CustomizeCard:
			foreach (int item in _1)
			{
				_0024JQc(item);
			}
			_0024WQb._0024mlE();
			break;
		case XiyouShopItemType.XiyouShopItemType_RemoveCard:
			foreach (int item2 in _1)
			{
				_0024kQc(item2);
			}
			break;
		}
		_0024WQb._0024nlE(_1);
	}

	protected void _0024fQc(List<XiyouGetRewardReqParam> _1)
	{
		List<XiyouRewardEventInfo.RewardItem> rewardItems = (_0024WQb._0024ClE().CurWayPoint.EventInfo as XiyouRewardEventInfo).RewardItems;
		foreach (XiyouGetRewardReqParam item in _1)
		{
			XiyouRewardEventInfo.RewardItem rewardItem = rewardItems.get_Item(item.Index);
			if (rewardItem.IsSelect)
			{
				continue;
			}
			switch (rewardItem.Type)
			{
			case XiyouRewardType.XiyouRewardType_Gold:
				_0024yqe(rewardItem.Count);
				break;
			case XiyouRewardType.XiyouRewardType_CardPack:
				_0024jQc(rewardItem.Id, rewardItem.Count);
				break;
			case XiyouRewardType.XiyouRewardType_Relic:
				if (rewardItem.Relics.Count != 0)
				{
					_0024OQc(rewardItem.Relics.get_Item(0));
				}
				break;
			case XiyouRewardType.XiyouRewardType_RelicChest:
				_0024OQc(rewardItem.Relics.get_Item(item.SubIndex));
				break;
			case XiyouRewardType.XiyouRewardType_PackCoin:
				_0024IQc(rewardItem.Count);
				break;
			}
		}
		_0024WQb._0024NlE(_1);
	}

	protected void _0024FQc(int _1, List<int> _1, XiyouEventInfo _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		XiyouEventInfo eventInfo = xiyouGameInfo.CurWayPoint.EventInfo;
		if (eventInfo.EventType == XiyouEventType.XiyouEventType_Choose)
		{
			_0024hQc(_1, _1, eventInfo as XiyouChooseEventInfo);
		}
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.XiyouCompleteEvent, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, eventInfo.EventId));
		m_operateLog.OutputXiyouLingYang(xiyouGameInfo, 3, null, _1);
		if (_1 == null)
		{
			m_operateLog.OutputXiyouLingYang(xiyouGameInfo, 4);
		}
		_0024HQc(_1);
	}

	protected void _0024gQc(XiyouOpenedCardPackInfo _1)
	{
		_0024WQb._0024jlE(_1);
		switch (_0024iQc(_1.PackId))
		{
		case XiyouOpenPackCostType.Pack:
			_0024jQc(_1.PackId, -1);
			break;
		case XiyouOpenPackCostType.PackCoin:
		{
			ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(_1.PackId);
			_0024IQc(-configDataXiyouCardPackInfo.PackShopCoinCount);
			break;
		}
		}
		_0024PQc(new XiyouEventOpenCardPackage());
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.XiyouOpenCardPackage, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, _1.PackId));
	}

	protected void _0024GQc(List<int> _1)
	{
		List<int> list = new List<int>();
		XiyouOpenedCardPackInfo openedPackInfo = _0024WQb._0024ClE().CardShopInfo.OpenedPackInfo;
		foreach (int item in _1)
		{
			_0024JQc(openedPackInfo.PackCards.get_Item(item));
			list.Add(openedPackInfo.PackCards.get_Item(item));
		}
		_0024WQb._0024jlE(null);
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		m_operateLog.OutputXiyouLingYang(xiyouGameInfo, 5, list);
	}

	protected void _0024hQc(int _1, List<int> _1, XiyouChooseEventInfo _1)
	{
		ConfigDataXiyouChooseEventInfo configDataXiyouChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(_1.EventId);
		ConfigDataXiyouChooseEffectInfo configDataXiyouChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEffectInfo(configDataXiyouChooseEventInfo.XiyouEffectList.get_Item(_1));
		int i;
		for (i = 0; i < configDataXiyouChooseEffectInfo.EffectList.Count; i++)
		{
			XiyouChooseEffectItemInfo xiyouChooseEffectItemInfo = configDataXiyouChooseEffectInfo.EffectList.get_Item(i);
			switch (xiyouChooseEffectItemInfo.Type)
			{
			case XiyouChooseEffectType.XiyouChooseEffectType_TriggerEffect:
			{
				XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo2 = _1.EffectExtraInfos.Find((XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo3) => effectExtraInfo3.Index == _1 && effectExtraInfo3.EffectIndex == i);
				if (effectExtraInfo2 != null)
				{
					_1.AddRange(effectExtraInfo2.IntParams);
				}
				_0024kQe(xiyouChooseEffectItemInfo.P1, _1);
				break;
			}
			case XiyouChooseEffectType.XiyouChooseEffectType_UpgradeMonsterRefinerSkill:
			{
				int monsterRefinerId = _0024WQb._0024ClE().MonsterRefinerId;
				ConfigDataXiyouMonsterRefinerInfo configDataXiyouMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataXiyouMonsterRefinerInfo(monsterRefinerId);
				_0024WQb._0024qlE(configDataXiyouMonsterRefinerInfo.ReplaceMonsterRefinerList.get_Item(_1));
				break;
			}
			case XiyouChooseEffectType.XiyouChooseEffectType_DropRelic:
			{
				XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo = _1.EffectExtraInfos.Find((XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo3) => effectExtraInfo3.Index == _1 && effectExtraInfo3.EffectIndex == i);
				if (effectExtraInfo != null)
				{
					_0024OQc(effectExtraInfo.Relic);
				}
				break;
			}
			}
		}
	}

	protected void _0024HQc(XiyouEventInfo _1)
	{
		if (_1 == null)
		{
			_0024WQb._0024hlE();
		}
		else
		{
			_0024WQb._0024HlE(_1);
		}
	}

	protected XiyouOpenPackCostType _0024iQc(int _1)
	{
		ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(_1);
		XiyouCardShopInfo cardShopInfo = _0024WQb._0024ClE().CardShopInfo;
		if (cardShopInfo.PackId2Count.TryGetValue(_1, out var value) && value > 0)
		{
			return XiyouOpenPackCostType.Pack;
		}
		if (cardShopInfo.PackCoinCount < configDataXiyouCardPackInfo.PackShopCoinCount)
		{
			return XiyouOpenPackCostType.Invalid;
		}
		return XiyouOpenPackCostType.PackCoin;
	}

	protected void _0024IQc(int _1)
	{
		_0024gQB("[xiyou] AddPackCoin count={0} curCount={1}", _1, _0024lQe());
		_0024WQb._0024klE(_1);
	}

	protected void _0024jQc(int _1, int _1)
	{
		_0024gQB("[xiyou] AddCardPack count={0} count={1} curCount={2}", _1, _1, _0024xQc(_1));
		_0024WQb._0024KlE(_1, _1);
	}

	protected void _0024JQc(int _1)
	{
		_0024gQB($"[xiyou] AddCard cardId={_1}");
		_0024WQb._0024llE(_1);
	}

	protected void _0024kQc(int _1)
	{
		_0024gQB($"[xiyou] RemoveCard cardId={_1}");
		_0024WQb._0024LlE(_1);
	}

	protected bool _0024KQc(int _1, int _1, int _1)
	{
		return _1 switch
		{
			0 => _1 >= _1, 
			1 => _1 > _1, 
			2 => _1 <= _1, 
			3 => _1 < _1, 
			4 => _1 == _1, 
			_ => false, 
		};
	}

	protected bool _0024lQc(XiyouConditionInfo _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		switch (_1.Type)
		{
		case XiyouConditionType.XiyouConditionType_Gold:
		{
			int num2 = xiyouGameInfo?.Gold ?? 0;
			return _0024KQc(_1.P1, num2, _1.P2);
		}
		case XiyouConditionType.XiyouConditionType_MonsterRefinerHp:
		{
			int num = xiyouGameInfo?.MosterRefinerCurHp ?? 0;
			return _0024KQc(_1.P1, num, _1.P2);
		}
		case XiyouConditionType.XiyouConditionType_OwnCard:
		{
			bool flag2 = _1.P1 == 1;
			return (xiyouGameInfo?.CardGroupInfo._0024OLb(_1.P2) ?? false) == flag2;
		}
		case XiyouConditionType.XiyouConditionType_OwnRelic:
		{
			bool flag = _1.P1 == 1;
			return (xiyouGameInfo?.RelicInfos.Exists((XiyouRelicInfo xiyouRelicInfo) => xiyouRelicInfo.m_id == _1.P2) ?? false) == flag;
		}
		default:
			return true;
		}
	}

	protected bool _0024LQc(List<XiyouConditionInfo> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (XiyouConditionInfo item in _1)
		{
			if (!_0024lQc(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024mQc(ConfigDataXiyouChooseEffectInfo _1, int _1, List<int> _1, out int _1)
	{
		foreach (XiyouChooseEffectItemInfo effect in _1.EffectList)
		{
			switch (effect.Type)
			{
			case XiyouChooseEffectType.XiyouChooseEffectType_UpgradeMonsterRefinerSkill:
			{
				ConfigDataXiyouMonsterRefinerInfo configDataXiyouMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataXiyouMonsterRefinerInfo(_0024WQb._0024ClE().MonsterRefinerId);
				if (_1 < 0 || _1 >= configDataXiyouMonsterRefinerInfo.ReplaceMonsterRefinerList.Count)
				{
					_1 = 14305;
					return false;
				}
				break;
			}
			case XiyouChooseEffectType.XiyouChooseEffectType_TriggerEffect:
				if (!_0024WQc(effect.P1, out _1, _1))
				{
					return false;
				}
				break;
			}
		}
		_1 = 0;
		return true;
	}

	protected int _0024MQc(int _1, int _1)
	{
		return (_1 << 16) + _1;
	}

	protected void _0024nQc(int _1, out int _1, out int _1)
	{
		_1 >>= 16;
		_1 &= 0xFFFF;
	}

	protected Dictionary<int, int> _0024NQc()
	{
		XiyouGameInfo xiyouGameInfo = _0024lae();
		if (xiyouGameInfo == null)
		{
			return EnumerableEmptyRefs.EmptyDictionary;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (XiyouRelicInfo relicInfo in xiyouGameInfo.RelicInfos)
		{
			if (dictionary.ContainsKey(relicInfo.m_id))
			{
				dictionary.get_Item(relicInfo.m_id)++;
			}
			else
			{
				dictionary.set_Item(relicInfo.m_id, 1);
			}
		}
		return dictionary;
	}

	protected XiyouRelicInfo _0024oQc(ulong _1)
	{
		return _0024lae()?.RelicInfos.Find((XiyouRelicInfo xiyouRelicInfo) => xiyouRelicInfo.m_insId == _1);
	}

	protected void _0024OQc(XiyouRelicInfo _1)
	{
		if (_1 == null || m_lbGame == null)
		{
			return;
		}
		if (_0024NQc().TryGetValue(_1.m_id, out var value))
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(_1.m_id);
			if (configDataXiyouRelicsInfo.StackLimit > 0 && value >= configDataXiyouRelicsInfo.StackLimit)
			{
				_0024HQB($"GamePlayerCompXiyouBase.AddNewRelic id:{_1.m_id} insId{_1.m_insId} already StackLimit");
				return;
			}
		}
		m_lbGame._0024Urc(_1);
		_0024WQb._0024rlE(_1);
		_0024FQB($"GamePlayerCompXiyouBase.AddRelic id:{_1.m_id} insId{_1.m_insId}");
	}

	protected void _0024pQc(ulong _1)
	{
		if (m_lbGame != null)
		{
			LBXiyouRelic lBXiyouRelic = m_lbGame._0024vrc(_1);
			if (lBXiyouRelic != null)
			{
				_0024WQb._0024RlE(_1);
				_0024FQB($"GamePlayerCompXiyouBase.RemoveRelic id:{lBXiyouRelic._0024jrc()} insId:{lBXiyouRelic._0024Jrc()}");
			}
		}
	}

	public void _0024Yqe(XiyouRelicInfo _1)
	{
		_0024WQb._0024QlE(_1);
	}

	public void _0024zqe(IEventListener<XiyouEvent> _1)
	{
		m_eventPipe._0024dhb(_1);
	}

	public void _0024Zqe(IEventListener<XiyouEvent> _1)
	{
		m_eventPipe._0024Dhb(_1);
	}

	protected void _0024PQc(XiyouEvent _1)
	{
		m_eventPipe._0024ehb(_1);
	}

	public bool _0024GFe(int _1, out int _1)
	{
		_1 = 0;
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			_1 = 14301;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint == null || xiyouGameInfo.CurWayPoint.EventInfo == null)
		{
			_1 = 14312;
			return false;
		}
		if (!(xiyouGameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo))
		{
			_1 = 14312;
			return false;
		}
		if (xiyouBattleEventInfo.State >= XiyouBattleEventInfo.EventState.BattleFinish)
		{
			_1 = 14322;
			return false;
		}
		if (xiyouBattleEventInfo.EventId != _1)
		{
			_1 = 14325;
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

	protected void _0024qQc(int _1)
	{
		ConfigDataXiyouEventInfo configDataXiyouEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouEventInfo(_1);
		ConfigDataXiyouBattleEventInfo configDataXiyouBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(_1);
		BattleType battleType = BattleType.BattleType_XiyouStory;
		if (configDataXiyouEventInfo.Type == XiyouEventType.XiyouEventType_BossBattle)
		{
			battleType = BattleType.BattleType_XiyouStoryBoss;
		}
		m_compBattleBase._0024JJd(battleType, configDataXiyouBattleEventInfo.BattleSceneId, _1);
		_0024gQB("[Xiyou] WayPoint Battle Start, battleType:{0} battleScene:{1} eventId:{2}", battleType, _0024QQc(), _0024rQc());
		BattleType battleType2 = BattleType.BattleType_SouShenBoss;
		if (configDataXiyouEventInfo.Type == XiyouEventType.XiyouEventType_NormalBattle)
		{
			battleType2 = BattleType.BattleType_SouShenNormal;
		}
		else if (configDataXiyouEventInfo.Type == XiyouEventType.XiyouEventType_EliteBattle)
		{
			battleType2 = BattleType.BattleType_SouShenMonsterRefiner;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("battlesceneid", (object)configDataXiyouBattleEventInfo.BattleSceneId);
		m_operateLog.OutputSouShenDiTuFight(1, battleType2, 3, 1, 0, null, null, JsonConvert.SerializeObject(dictionary));
	}

	protected int _0024QQc()
	{
		return m_compBattleBase._0024IJd(0);
	}

	protected int _0024rQc()
	{
		return m_compBattleBase._0024IJd(1);
	}

	protected XiyouEventType _0024RQc()
	{
		int num = _0024rQc();
		return ConfigDataLoader.Instance.GetConfigDataXiyouEventInfo(num)?.Type ?? XiyouEventType.XiyouEventType_None;
	}

	protected int _0024sQc()
	{
		int num = _0024rQc();
		ConfigDataXiyouBattleEventInfo configDataXiyouBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(num);
		if (configDataXiyouBattleEventInfo == null || configDataXiyouBattleEventInfo.NPCInfoId <= 0)
		{
			return 0;
		}
		return configDataXiyouBattleEventInfo.NPCInfoId;
	}

	public bool _0024hFe(BattleRecord _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		if (_0024uQc() != _1.m_battleSceneId)
		{
			_1 = 1042;
			return false;
		}
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			_1 = 14301;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint == null || xiyouGameInfo.CurWayPoint.EventInfo == null)
		{
			_1 = 14312;
			return false;
		}
		if (!(xiyouGameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo))
		{
			_1 = 14312;
			return false;
		}
		if (xiyouBattleEventInfo.State >= XiyouBattleEventInfo.EventState.BattleFinish)
		{
			_1 = 14322;
			return false;
		}
		int num = _0024rQc();
		if (xiyouBattleEventInfo.EventId != num)
		{
			_1 = 14325;
			return false;
		}
		BattleType battleType = BattleType.BattleType_XiyouStory;
		if (xiyouBattleEventInfo.EventType == XiyouEventType.XiyouEventType_BossBattle)
		{
			battleType = BattleType.BattleType_XiyouStoryBoss;
		}
		BattleType battleType2 = m_compBattleBase._0024iJd();
		if (battleType != battleType2)
		{
			_1 = 1041;
			return false;
		}
		return true;
	}

	protected void _0024SQc(XiyouWayPointBattleResultInfo _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1.IsWin)
		{
			_0024gQB($"WayPointBattleFinishBase curHp={_1.MosterRefinerCurHp}");
			_0024WQb._0024olE(_1.MosterRefinerCurHp);
		}
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		_0024PQc(new XiyouEventBattleWin());
		BattleType battleType = m_compBattleBase._0024iJd();
		BattleResultXiyouExtraInfo battleResultXiyouExtraInfo = new BattleResultXiyouExtraInfo
		{
			GameConfId = xiyouGameInfo.GameConfId,
			DifficultyLevel = configDataXiyouDifficultyEffectInfo.Level
		};
		m_compBattleBase._0024Ckd(battleType, _1, _1, battleResultXiyouExtraInfo);
		int num = _0024rQc();
		_0024gQB("[Xiyou] WayPoint Battle Finish, battleType:{0} battleScene:{1} eventId:{2}", battleType, _0024QQc(), num);
		int num2 = _1?.BattleTurnCount ?? int.MaxValue;
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.XiyouFinishBattle, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, num2, num));
	}

	protected void _0024tQc()
	{
		XiyouBossInfo xiyouBossInfo = _0024WQb._0024WlE();
		if (xiyouBossInfo != null && !xiyouBossInfo._0024Pnb() && _0024HFe(0, out var _))
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = _0024WQb._0024ClE()._0024Mnb();
			_0024WQb._0024IlE();
			_0024WQb._0024UlE(xiyouGameRecordInfo);
			_0024WQb._0024xlE(m_compBasicCtxBase._0024NTd());
		}
	}

	public bool _0024JFe()
	{
		XiyouBossInfo xiyouBossInfo = _0024WQb._0024WlE();
		if (xiyouBossInfo == null || xiyouBossInfo.UnlockTime == DateTime.MinValue)
		{
			return false;
		}
		return true;
	}

	public bool _0024kFe(int _1)
	{
		if (!_0024JFe())
		{
			return false;
		}
		XiyouBossInfo xiyouBossInfo = _0024WQb._0024WlE();
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024qnb(_1);
		if (xiyouBossBattleInfo == null)
		{
			return false;
		}
		int num = xiyouBossBattleInfo._0024pnb();
		if (num > 0)
		{
			DateTime dateTime = xiyouBossInfo.UnlockTime.AddDays(num);
			if (m_compBasicCtxBase._0024NTd() < dateTime)
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<XiyouBossBattleInfo> _0024KFe()
	{
		XiyouBossInfo xiyouBossInfo = _0024WQb._0024WlE();
		if (xiyouBossInfo == null)
		{
			yield break;
		}
		foreach (XiyouBossBattleInfo value in xiyouBossInfo.BossBattleInfos.Values)
		{
			yield return value;
		}
	}

	public bool _0024lFe(int _1, int _1, out int _1)
	{
		_1 = 0;
		XiyouBossInfo xiyouBossInfo = _0024WQb._0024WlE();
		if (xiyouBossInfo == null || !xiyouBossInfo._0024Pnb())
		{
			_1 = 14560;
			return false;
		}
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024qnb(_1);
		if (xiyouBossBattleInfo == null)
		{
			_1 = 14561;
			return false;
		}
		int num = xiyouBossBattleInfo._0024pnb();
		if (num > 0)
		{
			DateTime dateTime = xiyouBossInfo.UnlockTime.AddDays(num);
			if (m_compBasicCtxBase._0024NTd() < dateTime)
			{
				_1 = 14561;
				return false;
			}
		}
		XiyouGameRecordInfo xiyouGameRecordInfo = _0024WQb._0024ulE(_1);
		if (xiyouGameRecordInfo == null || !xiyouGameRecordInfo._0024onb())
		{
			_1 = 14552;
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

	protected void _0024TQc(int _1, int _1)
	{
		XiyouBossInfo xiyouBossInfo = _0024WQb._0024WlE();
		if (xiyouBossInfo == null)
		{
			return;
		}
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024qnb(_1);
		if (xiyouBossBattleInfo != null)
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = _0024WQb._0024ulE(_1);
			if (xiyouGameRecordInfo != null)
			{
				ConfigDataXiyouBossChallengeInfo bossConf = xiyouBossBattleInfo.BossConf;
				m_compBattleBase._0024JJd(BattleType.BattleType_XiyouBoss, bossConf.BattleSceneId, _1, _1);
				_0024gQB("[Xiyou] Boss Battle Start, battleScene:{0} bossId:{1} gameRecordId:{2}", _0024uQc(), _1, _0024VQc());
				BattleType battleType = BattleType.BattleType_SouShenBoss;
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				dictionary.set_Item("bossid", _1);
				dictionary.set_Item("difficult", ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameRecordInfo.DifficultyConfId)?.Level ?? 0);
				dictionary.set_Item("score", 0);
				m_operateLog.OutputSouShenDiTuFight(1, battleType, 4, 1, 0, null, null, JsonConvert.SerializeObject(dictionary));
			}
		}
	}

	protected int _0024uQc()
	{
		return m_compBattleBase._0024IJd(0);
	}

	protected int _0024UQc()
	{
		return m_compBattleBase._0024IJd(1);
	}

	protected int _0024vQc()
	{
		return m_compBattleBase._0024IJd(2);
	}

	protected XiyouGameRecordInfo _0024VQc()
	{
		int num = _0024vQc();
		return _0024WQb._0024ulE(num);
	}

	public bool _0024LFe(BattleRecord _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		if (_0024uQc() != _1.m_battleSceneId)
		{
			_1 = 1042;
			return false;
		}
		if (m_compBattleBase._0024iJd() != BattleType.BattleType_XiyouBoss)
		{
			_1 = 1041;
			return false;
		}
		XiyouBossInfo xiyouBossInfo = _0024WQb._0024WlE();
		if (xiyouBossInfo == null)
		{
			_1 = 14563;
			return false;
		}
		if (xiyouBossInfo._0024qnb(_0024UQc()) == null)
		{
			_1 = 14563;
			return false;
		}
		return true;
	}

	protected void _0024wQc(XiyouBossBattleResultInfo _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		int num = _0024UQc();
		_0024WQb._0024XlE(num, _1.BattleDamage);
		if (_1.AchievementIds != null)
		{
			foreach (int achievementId in _1.AchievementIds)
			{
				m_compBattleBase._0024WJd(achievementId);
			}
		}
		BattleType battleType = m_compBattleBase._0024iJd();
		m_compBattleBase._0024Ckd(battleType, _1, _1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.XiyouBossBattleFinish, num, _1.BattleDamage);
		m_compPipeBase._0024QsD(gameEventDefault);
		_0024gQB("[Xiyou] Boss Battle Finish, battleScene:{0} bossId:{1} gameRecordId:{2}", _0024uQc(), num, _0024VQc());
	}

	public int _0024mFe(int _1)
	{
		XiyouBossInfo xiyouBossInfo = _0024WQb._0024WlE();
		if (xiyouBossInfo == null)
		{
			return 0;
		}
		return xiyouBossInfo._0024qnb(_1)?.DamageMax ?? 0;
	}

	public IEnumerable<BattleType> _0024Pkd()
	{
		yield return BattleType.BattleType_XiyouStory;
		yield return BattleType.BattleType_XiyouStoryBoss;
		yield return BattleType.BattleType_XiyouBoss;
	}

	private bool _0024aQe(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024qkd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aQe
		return this._0024aQe(_1, out _1);
	}

	private IEnumerable<int> _0024AQe(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Qkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AQe
		return this._0024AQe(_1);
	}

	private BattleBase _0024bQe(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SouShenCard(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024rkd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bQe
		return this._0024bQe(_1, _1);
	}

	private void _0024BQe(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024Rkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BQe
		this._0024BQe(_1);
	}

	private void _0024cQe(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024skd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cQe
		this._0024cQe(_1, out _1);
	}

	private BattleCamp _0024CQe(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Skd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CQe
		return this._0024CQe(_1);
	}

	private bool _0024dQe(BattleType _1)
	{
		return true;
	}

	bool ICustomizedProviderForBattle._0024tkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dQe
		return this._0024dQe(_1);
	}

	private bool _0024DQe(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		_1 = 0;
		switch (_1)
		{
		case BattleType.BattleType_XiyouStory:
		case BattleType.BattleType_XiyouStoryBoss:
			if (_1 != null && _1.Count > 0)
			{
				_1 = 13844;
				return false;
			}
			break;
		case BattleType.BattleType_XiyouBoss:
			if (_1 != null && _1.Count > 0)
			{
				_1 = 13844;
				return false;
			}
			break;
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024Tkd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DQe
		return this._0024DQe(_1, _1, out _1);
	}

	public bool _0024wjd(BattleType _1)
	{
		return false;
	}

	public bool _0024Wjd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024eQe(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		if (_1 == BattleType.BattleType_XiyouStory || _1 == BattleType.BattleType_XiyouStoryBoss)
		{
			XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
			if (xiyouGameInfo != null)
			{
				_1.Add(ConfigDataSouShenCardGameRuleInfo.Instance.AtkMonsterRefinerActorId, xiyouGameInfo.MosterRefinerCurHp);
			}
		}
	}

	void ICustomizedProviderForBattle._0024ukd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eQe
		this._0024eQe(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024EQe(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024Ukd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EQe
		this._0024EQe(_1, ref _1, ref _1, _1);
	}

	private void _0024fQe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fQe
		this._0024fQe(_1, _1, ref _1, ref _1);
	}

	private void _0024FQe(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != BattleType.BattleType_XiyouStory && _1 != BattleType.BattleType_XiyouStoryBoss)
		{
			return;
		}
		int num = _0024rQc();
		if (ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(num) == null || !(_0024lae().CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo))
		{
			return;
		}
		ConfigDataXiyouBattleEventLevelExtraInfo configDataXiyouBattleEventLevelExtraInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventLevelExtraInfo(xiyouBattleEventInfo.ExtraInfoId);
		if (configDataXiyouBattleEventLevelExtraInfo != null)
		{
			if (configDataXiyouBattleEventLevelExtraInfo.AttackBattleAssistIdList.Count != 0)
			{
				_1.AddRange(configDataXiyouBattleEventLevelExtraInfo.AttackBattleAssistIdList);
			}
			if (configDataXiyouBattleEventLevelExtraInfo.DefendBattleAssistIdList.Count != 0)
			{
				_1.AddRange(configDataXiyouBattleEventLevelExtraInfo.DefendBattleAssistIdList);
			}
		}
		m_lbGame._0024BRc(ref _1, ref _1);
	}

	void ICustomizedProviderForBattle._0024Vkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FQe
		this._0024FQe(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024gQe(BattleType _1)
	{
		List<int> list = new List<int>();
		int num = _0024rQc();
		if (ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(num) == null)
		{
			return list;
		}
		if (!(_0024lae().CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo))
		{
			return list;
		}
		ConfigDataXiyouBattleEventLevelExtraInfo configDataXiyouBattleEventLevelExtraInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventLevelExtraInfo(xiyouBattleEventInfo.ExtraInfoId);
		if (configDataXiyouBattleEventLevelExtraInfo != null && configDataXiyouBattleEventLevelExtraInfo.EventTriggerIdList.Count != 0)
		{
			list.AddRange(configDataXiyouBattleEventLevelExtraInfo.EventTriggerIdList);
		}
		return list;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024wkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gQe
		return this._0024gQe(_1);
	}

	private IEnumerable<BattleType> _0024GQe()
	{
		yield return BattleType.BattleType_XiyouStory;
		yield return BattleType.BattleType_XiyouStoryBoss;
		yield return BattleType.BattleType_XiyouBoss;
	}

	IEnumerable<BattleType> ISouShenProviderForBattle._0024Wkd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GQe
		return this._0024GQe();
	}

	private bool _0024hQe(BattleType _1)
	{
		return true;
	}

	bool ISouShenProviderForBattle._0024xkd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hQe
		return this._0024hQe(_1);
	}

	private void _0024HQe(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_XiyouBoss:
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = _0024VQc();
			if (xiyouGameRecordInfo == null || xiyouGameRecordInfo.CardGroupInfo == null)
			{
				_0024HQB("[xiyou] SouShenPrepareAttackFormation - GetGameRecordOfBossBattle == null");
				break;
			}
			SouShenCardGroupInfo souShenCardGroupInfo2 = xiyouGameRecordInfo.CardGroupInfo._0024hLb();
			m_compSouShenBase._0024LEe(souShenCardGroupInfo2);
			_1.m_cardGroupInfo = souShenCardGroupInfo2;
			_1.m_souShenNPCMonsterRefinerId = 0;
			_1.m_xiyouRelicInfos.AddRange(xiyouGameRecordInfo._0024Onb());
			break;
		}
		case BattleType.BattleType_XiyouStory:
		case BattleType.BattleType_XiyouStoryBoss:
		{
			XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
			if (xiyouGameInfo == null || xiyouGameInfo.CardGroupInfo == null)
			{
				_0024HQB("[xiyou] SouShenPrepareAttackFormation - GetCurGameInfo == null || gameInfo.CardGroupInfo == null");
				break;
			}
			SouShenCardGroupInfo souShenCardGroupInfo = xiyouGameInfo.CardGroupInfo._0024hLb();
			m_compSouShenBase._0024LEe(souShenCardGroupInfo);
			_1.m_cardGroupInfo = souShenCardGroupInfo;
			_1.m_souShenNPCMonsterRefinerId = 0;
			_1.m_xiyouRelicInfos.AddRange(xiyouGameInfo._0024Nnb());
			break;
		}
		}
	}

	void ISouShenProviderForBattle._0024Xkd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HQe
		this._0024HQe(_1, _1);
	}

	private bool _0024iQe(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = 1087;
			return false;
		}
		switch (_1)
		{
		case BattleType.BattleType_XiyouBoss:
		{
			SouShenCardGroupInfo cardGroupInfo2 = _1.m_cardGroupInfo;
			if (cardGroupInfo2 == null)
			{
				_1 = 14562;
				return false;
			}
			XiyouGameRecordInfo xiyouGameRecordInfo = _0024VQc();
			if (xiyouGameRecordInfo == null || xiyouGameRecordInfo.CardGroupInfo == null)
			{
				_1 = 14562;
				return false;
			}
			SouShenCardGroupInfo souShenCardGroupInfo2 = xiyouGameRecordInfo.CardGroupInfo._0024hLb();
			m_compSouShenBase._0024LEe(souShenCardGroupInfo2);
			if (!cardGroupInfo2._0024oLb(souShenCardGroupInfo2))
			{
				_1 = 14562;
				return false;
			}
			if (!BattleHepler._0024Peb(_1.m_xiyouRelicInfos, xiyouGameRecordInfo._0024Onb()))
			{
				_1 = 14562;
				return false;
			}
			return true;
		}
		case BattleType.BattleType_XiyouStory:
		case BattleType.BattleType_XiyouStoryBoss:
		{
			SouShenCardGroupInfo cardGroupInfo = _1.m_cardGroupInfo;
			if (cardGroupInfo == null)
			{
				_1 = 14562;
				return false;
			}
			XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
			if (xiyouGameInfo == null || xiyouGameInfo.CardGroupInfo == null)
			{
				_1 = 14562;
				return false;
			}
			SouShenCardGroupInfo souShenCardGroupInfo = xiyouGameInfo.CardGroupInfo._0024hLb();
			m_compSouShenBase._0024LEe(souShenCardGroupInfo);
			if (!cardGroupInfo._0024oLb(souShenCardGroupInfo))
			{
				_1 = 14562;
				return false;
			}
			if (!BattleHepler._0024Peb(_1.m_xiyouRelicInfos, xiyouGameInfo._0024Nnb()))
			{
				_1 = 14562;
				return false;
			}
			return true;
		}
		default:
			return true;
		}
	}

	bool ISouShenProviderForBattle._0024ykd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iQe
		return this._0024iQe(_1, _1, out _1);
	}

	private bool _0024IQe(BattleType _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_XiyouBoss:
			return false;
		case BattleType.BattleType_XiyouStory:
			if (_0024RQc() == XiyouEventType.XiyouEventType_EliteBattle)
			{
				return true;
			}
			return false;
		default:
			_ = 52;
			return false;
		}
	}

	bool ISouShenProviderForBattle._0024Ykd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IQe
		return this._0024IQe(_1);
	}

	private void _0024jQe(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		if (_1 == BattleType.BattleType_XiyouStory && _0024RQc() == XiyouEventType.XiyouEventType_EliteBattle)
		{
			_1.m_souShenNPCMonsterRefinerId = _0024sQc();
			_1.m_cardGroupInfo = SouShenCardGroupInfo._0024FLb(_1.m_souShenNPCMonsterRefinerId);
		}
	}

	void ISouShenProviderForBattle._0024zkd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jQe
		this._0024jQe(_1, _1);
	}

	private bool _0024JQe(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == BattleType.BattleType_XiyouStory && _0024RQc() == XiyouEventType.XiyouEventType_EliteBattle)
		{
			if (_1 == null)
			{
				_1 = 1087;
				return false;
			}
			int num = _0024sQc();
			if (_1.m_souShenNPCMonsterRefinerId != num || num <= 0)
			{
				_1 = 14565;
				return false;
			}
			SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024FLb(num);
			if (_1.m_cardGroupInfo == null || souShenCardGroupInfo == null || !_1.m_cardGroupInfo._0024oLb(souShenCardGroupInfo))
			{
				_1 = 13842;
				return false;
			}
			return true;
		}
		if (_1 != null)
		{
			_1 = 1087;
			return false;
		}
		return true;
	}

	bool ISouShenProviderForBattle._0024Zkd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JQe
		return this._0024JQe(_1, _1, out _1);
	}

	public bool _0024WQc(int _1, out int _1, List<int> _1 = null)
	{
		ConfigDataXiyouEffectInfo configDataXiyouEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouEffectInfo(_1);
		if (configDataXiyouEffectInfo == null)
		{
			_1 = -111;
			return false;
		}
		switch (configDataXiyouEffectInfo.FuncType)
		{
		case XiyouEffectType.XiyouEffectType_ChangeGold:
			if (configDataXiyouEffectInfo.P1 < 0 && configDataXiyouEffectInfo.P2 == 1 && _0024KQe() + configDataXiyouEffectInfo.P1 < 0)
			{
				_1 = 14315;
				return false;
			}
			break;
		case XiyouEffectType.XiyouEffectType_ChangePackCoin:
			if (configDataXiyouEffectInfo.P1 < 0 && configDataXiyouEffectInfo.P2 == 1 && _0024lQe() + configDataXiyouEffectInfo.P1 < 0)
			{
				_1 = 14324;
				return false;
			}
			break;
		case XiyouEffectType.XiyouEffectType_RemoveCard:
		{
			if (_1 == null || _1.Count != configDataXiyouEffectInfo.P1)
			{
				_1 = 14305;
				return false;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (int item in _1)
			{
				if (dictionary.ContainsKey(item))
				{
					dictionary.get_Item(item)++;
				}
				else
				{
					dictionary.set_Item(item, 1);
				}
			}
			XiyouGameInfo xiyouGameInfo3 = _0024WQb._0024ClE();
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				if (xiyouGameInfo3.CardGroupInfo._0024qLb(item2.Key) < item2.Value)
				{
					_1 = 14316;
					return false;
				}
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_CopyCardFromCardGroup:
		{
			if (_1 == null || _1.Count != configDataXiyouEffectInfo.P1)
			{
				_1 = 14305;
				return false;
			}
			if (_1.Distinct().Count() != Enumerable.Count(_1))
			{
				_1 = 14305;
				return false;
			}
			XiyouGameInfo xiyouGameInfo4 = _0024WQb._0024ClE();
			foreach (int item3 in _1)
			{
				if (!xiyouGameInfo4.CardGroupInfo._0024OLb(item3))
				{
					_1 = 14316;
					return false;
				}
				if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item3).CardType == SouShenCardType.SouShenCardType_Character)
				{
					_1 = 14305;
					return false;
				}
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_RecoverHp:
			if (configDataXiyouEffectInfo.P2 < 0 && configDataXiyouEffectInfo.P3 == 1)
			{
				XiyouGameInfo xiyouGameInfo2 = _0024WQb._0024ClE();
				int mosterRefinerHpMax2 = xiyouGameInfo2.MosterRefinerHpMax;
				int num2 = 0;
				if (configDataXiyouEffectInfo.P1 == 1)
				{
					num2 = (int)((double)mosterRefinerHpMax2 * ((double)configDataXiyouEffectInfo.P2 / 10000.0));
				}
				else if (configDataXiyouEffectInfo.P1 == 2)
				{
					num2 = configDataXiyouEffectInfo.P2;
				}
				if (xiyouGameInfo2.MosterRefinerCurHp + num2 <= 0)
				{
					_1 = 14326;
					return false;
				}
			}
			break;
		case XiyouEffectType.XiyouEffectType_ChangeHpLimit:
			if (configDataXiyouEffectInfo.P2 < 0 && configDataXiyouEffectInfo.P3 == 1)
			{
				XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
				int mosterRefinerHpMax = xiyouGameInfo.MosterRefinerHpMax;
				int num = 0;
				if (configDataXiyouEffectInfo.P1 == 1)
				{
					num = (int)((double)mosterRefinerHpMax * ((double)configDataXiyouEffectInfo.P2 / 10000.0));
				}
				else if (configDataXiyouEffectInfo.P1 == 2)
				{
					num = configDataXiyouEffectInfo.P2;
				}
				if (xiyouGameInfo.MosterRefinerHpMax + num <= 0)
				{
					_1 = 14327;
					return false;
				}
			}
			break;
		default:
			_1 = 0;
			return true;
		}
		_1 = 0;
		return true;
	}

	public void _0024kQe(int _1, List<int> _1 = null)
	{
		ConfigDataXiyouEffectInfo configDataXiyouEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouEffectInfo(_1);
		if (configDataXiyouEffectInfo == null)
		{
			return;
		}
		switch (configDataXiyouEffectInfo.FuncType)
		{
		case XiyouEffectType.XiyouEffectType_ChangeGold:
		{
			int num5 = configDataXiyouEffectInfo.P1;
			if (m_lbGame != null && num5 > 0)
			{
				num5 = (int)((double)num5 * (1.0 + (double)m_lbGame._0024ARc() / 10000.0));
			}
			_0024yqe(num5);
			break;
		}
		case XiyouEffectType.XiyouEffectType_ChangePackCoin:
		{
			int num4 = ((configDataXiyouEffectInfo.P1 < 0) ? Math.Max(configDataXiyouEffectInfo.P1, -_0024WQb._0024JlE()) : configDataXiyouEffectInfo.P1);
			_0024IQc(num4);
			break;
		}
		case XiyouEffectType.XiyouEffectType_RecoverHp:
		{
			XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
			int mosterRefinerCurHp = xiyouGameInfo.MosterRefinerCurHp;
			int mosterRefinerHpMax2 = xiyouGameInfo.MosterRefinerHpMax;
			int num2 = 0;
			num2 = ((configDataXiyouEffectInfo.P1 != 1) ? configDataXiyouEffectInfo.P2 : ((int)((double)mosterRefinerHpMax2 * ((double)configDataXiyouEffectInfo.P2 / 10000.0))));
			int num3 = ((m_lbGame != null && num2 >= 0) ? m_lbGame._0024bRc() : 0);
			mosterRefinerCurHp += (int)((double)num2 * (1.0 + (double)num3 / 10000.0));
			mosterRefinerCurHp = Math.Min(mosterRefinerCurHp, mosterRefinerHpMax2);
			_0024WQb._0024OlE(mosterRefinerCurHp);
			_0024gQB($"TriggerXiyouEffect RecoverHp curHp={mosterRefinerCurHp} addValue={num2} fixRatio={num3}");
			break;
		}
		case XiyouEffectType.XiyouEffectType_GetCardRandom:
		{
			foreach (int item in _1)
			{
				_0024JQc(item);
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_GetCard:
		{
			for (int j = 0; j < configDataXiyouEffectInfo.P2; j++)
			{
				_0024JQc(configDataXiyouEffectInfo.P1);
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_RemoveCard:
		{
			foreach (int item2 in _1)
			{
				_0024kQc(item2);
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_CopyCardFromCardGroup:
		{
			foreach (int item3 in _1)
			{
				for (int i = 0; i < configDataXiyouEffectInfo.P2; i++)
				{
					_0024JQc(item3);
				}
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_ChangeHpLimit:
		{
			int mosterRefinerHpMax = _0024WQb._0024ClE().MosterRefinerHpMax;
			int num = ((configDataXiyouEffectInfo.P1 != 1) ? configDataXiyouEffectInfo.P2 : ((int)((double)mosterRefinerHpMax * ((double)configDataXiyouEffectInfo.P2 / 10000.0))));
			_0024LQe(num);
			break;
		}
		}
	}

	public int _0024KQe()
	{
		return _0024lae()?.Gold ?? 0;
	}

	public int _0024lQe()
	{
		XiyouGameInfo xiyouGameInfo = _0024lae();
		if (xiyouGameInfo != null && xiyouGameInfo.CardShopInfo != null)
		{
			return xiyouGameInfo.CardShopInfo.PackCoinCount;
		}
		return 0;
	}

	public int _0024xQc(int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024lae();
		if (xiyouGameInfo == null || xiyouGameInfo.CardShopInfo == null)
		{
			return 0;
		}
		xiyouGameInfo.CardShopInfo.PackId2Count.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024LQe(int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		int mosterRefinerCurHp = xiyouGameInfo.MosterRefinerCurHp;
		int mosterRefinerHpMax = xiyouGameInfo.MosterRefinerHpMax;
		mosterRefinerHpMax += _1;
		if (_1 >= 0)
		{
			mosterRefinerCurHp += _1;
		}
		else
		{
			mosterRefinerHpMax = Math.Max(1, mosterRefinerHpMax);
			mosterRefinerCurHp = Math.Min(mosterRefinerHpMax, mosterRefinerCurHp);
		}
		_0024gQB($"ChangeHpMax curHp={mosterRefinerCurHp} maxHp={mosterRefinerHpMax}");
		_0024WQb._0024plE(mosterRefinerHpMax);
		_0024WQb._0024OlE(mosterRefinerCurHp);
	}

	public bool _0024MFe(int _1, out int _1)
	{
		if (_0024WQb._0024SlE().Contains(_1))
		{
			_1 = 14580;
			return false;
		}
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(_1);
		if (configDataXiyouFacultyInfo == null)
		{
			_1 = 14581;
			return false;
		}
		if (!_0024NFe(_1, out _1))
		{
			return false;
		}
		if (!m_compBagBase._0024ShD(configDataXiyouFacultyInfo.NeedItems))
		{
			_1 = 14583;
			return false;
		}
		return true;
	}

	public void _0024nFe(int _1)
	{
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(_1);
		string text = $"facultyid:{_1}";
		m_compBagBase._0024PhD(configDataXiyouFacultyInfo.NeedItems, GameFunctionType.GameFunctionType_Xiyou, text);
		_0024XQc(_1);
		m_operateLog.OutputXiyouBenYuan(configDataXiyouFacultyInfo);
	}

	private void _0024XQc(int _1)
	{
		_0024WQb._0024slE(_1);
		_0024yQc(_1);
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.XiyouStudyFaculty, _1));
	}

	protected void _0024yQc(int _1)
	{
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(_1);
		switch (configDataXiyouFacultyInfo.FuncType)
		{
		case XiyouFacultyType.XiyouFacultyType_UnlockXiyouMonsterRefiner:
			_0024WQb._0024elE(_0024CQc(), configDataXiyouFacultyInfo.P1);
			break;
		case XiyouFacultyType.XiyouFacultyType_UnlockInitRelic:
			_0024WQb._0024ElE(_0024CQc(), configDataXiyouFacultyInfo.P1);
			break;
		case XiyouFacultyType.XiyouFacultyType_UnlockStoreBuyPermissionForCardPack:
			_0024WQb._0024flE(_0024CQc(), configDataXiyouFacultyInfo.P1);
			break;
		case XiyouFacultyType.XiyouFacultyType_GetCurrency:
			break;
		}
	}

	public bool _0024NFe(int _1, out int _1)
	{
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(_1);
		if (configDataXiyouFacultyInfo == null)
		{
			_1 = 14581;
			return false;
		}
		if (_0024zQc() < configDataXiyouFacultyInfo.UnlockFacultyTotalLevel)
		{
			_1 = 14582;
			return false;
		}
		if (!m_compConditionBase._0024aPD(configDataXiyouFacultyInfo.UnlockConds, out _1))
		{
			return false;
		}
		return true;
	}

	public int _0024oFe()
	{
		int num = 0;
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null)
		{
			return 0;
		}
		foreach (int facultyId in xiyouGameInfo.FacultyIds)
		{
			ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(facultyId);
			if (configDataXiyouFacultyInfo.FuncType == XiyouFacultyType.XiyouFacultyType_AddStoreBuyCountForSpecialCard)
			{
				num += configDataXiyouFacultyInfo.P1;
			}
		}
		return num;
	}

	protected void _0024YQc()
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo == null)
		{
			return;
		}
		foreach (int facultyId in xiyouGameInfo.FacultyIds)
		{
			ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(facultyId);
			if (configDataXiyouFacultyInfo.FuncType == XiyouFacultyType.XiyouFacultyType_GetCurrency)
			{
				_0024yqe(configDataXiyouFacultyInfo.P1);
			}
			else if (configDataXiyouFacultyInfo.FuncType == XiyouFacultyType.XiyouFacultyType_GetPackCoin)
			{
				_0024IQc(configDataXiyouFacultyInfo.P1);
			}
		}
	}

	protected int _0024zQc()
	{
		return _0024WQb._0024SlE().Count;
	}

	public void _0024mQe()
	{
		XiyouBossInfo xiyouBossInfo = _0024WQb._0024WlE();
		if (xiyouBossInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (XiyouBossBattleInfo value in xiyouBossInfo.BossBattleInfos.Values)
		{
			if (value._0024pnb() > num)
			{
				num = value._0024pnb();
			}
		}
		num++;
		DateTime dateTime = m_compBasicCtxBase._0024NTd().AddDays(-1 * num);
		_0024WQb._0024ylE(dateTime);
	}

	public bool _0024MQe(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 > 0 && _0024WQb._0024ulE(_1) == null)
		{
			_1 = 14551;
			return false;
		}
		XiyouGameRecordInfo xiyouGameRecordInfo;
		if (_1 > 0)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024FLb(_1);
			if (souShenCardGroupInfo == null)
			{
				_1 = -33;
				return false;
			}
			int num = 199999999;
			if (souShenCardGroupInfo._0024kLb(num) == null)
			{
				List<int> collection = new List<int> { 69999997, 69999998, 69999999 };
				souShenCardGroupInfo._0024KLb(num).ActiveSkillIds.AddRange(collection);
			}
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
			if (configDataSouShenCardInfo != null)
			{
				configDataSouShenCardInfo.IsDisabled = false;
			}
			xiyouGameRecordInfo = new XiyouGameRecordInfo(souShenCardGroupInfo);
			xiyouGameRecordInfo.DifficultyConfId = 0;
			xiyouGameRecordInfo.GameConfId = 1;
		}
		else
		{
			XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
			if (xiyouGameInfo == null)
			{
				_1 = 14301;
				return false;
			}
			if (xiyouGameInfo.CardGroupInfo == null)
			{
				_1 = 14552;
				return false;
			}
			xiyouGameRecordInfo = xiyouGameInfo._0024Mnb();
		}
		if (_1 > 0)
		{
			xiyouGameRecordInfo.RecordId = _1;
			_0024WQb._0024vlE(xiyouGameRecordInfo);
		}
		else
		{
			_0024WQb._0024UlE(xiyouGameRecordInfo);
		}
		return true;
	}

	public void _0024nQe()
	{
		_0024WQb._0024wlE();
		_0024WQb._0024ylE(DateTime.MinValue);
	}

	public void _0024NQe()
	{
		if (_0024WQb._0024ClE() != null)
		{
			int num = 199999999;
			List<int> list = new List<int> { 69999997, 69999998, 69999999 };
			_0024WQb._0024YlE(num, list, null);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
			if (configDataSouShenCardInfo != null)
			{
				configDataSouShenCardInfo.IsDisabled = false;
			}
		}
	}

	public void _0024oQe()
	{
		if (_0024WQb._0024ClE() == null)
		{
			return;
		}
		List<LBXiyouRelic> list = new List<LBXiyouRelic>();
		foreach (LBXiyouRelic item in m_lbGame._0024wrc())
		{
			if (item._0024Irc().RelicsType == XiyouRelicsType.XiyouRelicsType_Normal)
			{
				list.Add(item);
			}
		}
		foreach (LBXiyouRelic item2 in list)
		{
			_0024pQc(item2._0024Jrc());
		}
	}

	public void _0024OQe(int _1)
	{
		_0024XQc(_1);
	}

	public void _0024pQe()
	{
		_0024WQb._0024tlE();
	}

	public void _0024PQe(int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo != null)
		{
			if (_1 >= xiyouGameInfo.MosterRefinerHpMax)
			{
				_1 = xiyouGameInfo.MosterRefinerHpMax;
			}
			_0024WQb._0024OlE(_1);
		}
	}

	public void _0024qQe(int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024WQb._0024ClE();
		if (xiyouGameInfo != null && _1 > 0)
		{
			int num = _1 - xiyouGameInfo.MosterRefinerHpMax;
			_0024LQe(num);
		}
	}

	public void _0024QQe(int _1, int _1)
	{
		if (_1 == 0)
		{
			_0024IQc(_1);
		}
		else
		{
			_0024jQc(_1, _1);
		}
	}

	public void _0024rQe(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1) != null)
		{
			_0024JQc(_1);
		}
	}

	public void _0024RQe(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1) != null)
		{
			_0024kQc(_1);
		}
	}

	public void _0024sQe()
	{
		_0024WQb._0024FlE(null);
		if (m_lbGame != null)
		{
			_0024Zqe(m_lbGame);
		}
	}

	public void _0024SQe()
	{
		_0024WQb._0024hlE();
	}

	public void _0024tQe()
	{
		_0024WQb._0024zlE();
	}

	public void _0024TQe(int _1)
	{
		_0024WQb._0024ZlE(_1);
	}
}
