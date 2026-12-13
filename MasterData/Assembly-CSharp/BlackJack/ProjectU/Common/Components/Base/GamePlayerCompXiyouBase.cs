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

	private IXiyouDataContainerBase _0024aob;

	protected IGamePlayerCompBagBase m_compBagBase;

	private IGamePlayerCompUnrealSeaBase _0024Aob;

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
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024kPB()._0024ikD<GamePlayerCompBattleBase>("Battle");
		_0024Aob = _0024kPB()._0024ikD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compSouShenBase = _0024kPB()._0024ikD<IGamePlayerCompSouShenBase>("SouShen");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		_0024aob = _0024kPB()._0024Fmd();
		_0024kMc();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compBattleBase._0024gFd(this);
		m_compBattleBase._0024hFd(this);
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_lbGame != null)
		{
			_0024Fke(m_lbGame);
		}
	}

	protected void _0024kMc()
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		if (xiyouGameInfo != null)
		{
			m_lbGame = new LBXiyouGame(xiyouGameInfo, this);
		}
	}

	public bool _0024PUD(int _1, int _1, int _1, int _1, out int _1)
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
		if ((_0024aob._0024MDE(_1)?.HighestPassedLevel ?? 0) < configDataXiyouDifficultyEffectInfo.PreDifficulty)
		{
			_1 = 14318;
			return false;
		}
		if (!_0024vUD(_1).Contains(_1))
		{
			_1 = 14308;
			return false;
		}
		if (!_0024VUD(_1).Contains(_1))
		{
			_1 = 14307;
			return false;
		}
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		if (xiyouGameInfo != null && !xiyouGameInfo.IsFinish)
		{
			_1 = 14306;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024qUD(out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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

	public bool _0024QUD(int _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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
			int item = _0024UMc(num, _1);
			if (!xiyouGameInfo.MapInfo.LinkInfoList.get_Item(xiyouGameInfo.Level - 1).Contains(item))
			{
				_1 = 14314;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024rUD(int _1, List<int> _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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
				if (xiyouGameInfo.CardGroupInfo._0024MLb(item2.Key) < item2.Value)
				{
					_1 = 14316;
					return false;
				}
			}
			break;
		}
		case XiyouShopItemType.XiyouShopItemType_CustomizeCard:
			if (xiyouGameInfo.CardShopInfo.CustomizeCardTimes >= configDataXiyouGameInfo.CanCustomizeCardCount + _0024rZD())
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
				if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character && xiyouGameInfo.CardGroupInfo._0024lLb(item3))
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

	public bool _0024RUD(List<XiyouGetRewardReqParam> _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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

	public bool _0024sUD(int _1, List<int> _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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
			if (!_0024TMc(configDataXiyouChooseEffectInfo.ConditionList))
			{
				_1 = 14321;
				return false;
			}
			if (!_0024uMc(configDataXiyouChooseEffectInfo, _1, _1, out _1))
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

	public bool _0024SUD(int _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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
		switch (_0024qMc(_1))
		{
		case XiyouOpenPackCostType.Invalid:
			_1 = 14303;
			return false;
		case XiyouOpenPackCostType.PackCoin:
			if (!_0024UUD(xiyouGameInfo.GameConfId).Contains(_1))
			{
				_1 = 14302;
				return false;
			}
			break;
		}
		_1 = 0;
		return true;
	}

	public bool _0024tUD(List<int> _1, out int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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

	public XiyouGameInfo _0024TUD()
	{
		return _0024aob._0024mDE();
	}

	public XiyouGlobalInfo _0024uUD(int _1)
	{
		return _0024aob._0024MDE(_1);
	}

	public int _0024KMc()
	{
		return ConfigDataXiyouConstInfo.ConstValue.GameConfID;
	}

	public IEnumerable<int> _0024UUD(int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		if (xiyouGameInfo == null)
		{
			yield break;
		}
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId);
		foreach (int canBuyPackId in configDataXiyouGameInfo.CanBuyPackIdList)
		{
			yield return canBuyPackId;
		}
		XiyouGlobalInfo xiyouGlobalInfo = _0024aob._0024MDE(_1);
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
		foreach (int item in m_lbGame._0024GNc())
		{
			yield return item;
		}
	}

	public IEnumerable<int> _0024vUD(int _1)
	{
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(_1);
		foreach (int initMonsterRefinerId in configDataXiyouGameInfo.InitMonsterRefinerIdList)
		{
			yield return initMonsterRefinerId;
		}
		XiyouGlobalInfo xiyouGlobalInfo = _0024aob._0024MDE(_1);
		if (xiyouGlobalInfo == null)
		{
			yield break;
		}
		foreach (int unlockedInitMonsterRefinerId in xiyouGlobalInfo.UnlockedInitMonsterRefinerIds)
		{
			yield return unlockedInitMonsterRefinerId;
		}
	}

	public IEnumerable<int> _0024VUD(int _1)
	{
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(_1);
		foreach (int initRelicId in configDataXiyouGameInfo.InitRelicIdList)
		{
			yield return initRelicId;
		}
		XiyouGlobalInfo xiyouGlobalInfo = _0024aob._0024MDE(_1);
		if (xiyouGlobalInfo == null)
		{
			yield break;
		}
		foreach (int unlockedInitRelicId in xiyouGlobalInfo.UnlockedInitRelicIds)
		{
			yield return unlockedInitRelicId;
		}
	}

	public bool _0024KZD(int _1, out int _1)
	{
		_1 = 0;
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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
		if (_1 != 0 && _0024aob._0024DeE(_1) == null)
		{
			_1 = 14554;
			return false;
		}
		if (_1 == 0 && _0024aob._0024deE().Count() >= ConfigDataXiyouConstInfo.ConstValue.GameRecordMax)
		{
			_1 = 14550;
			return false;
		}
		return true;
	}

	public bool _0024lZD(int _1, out int _1)
	{
		_1 = 0;
		if (_0024aob._0024DeE(_1) == null)
		{
			_1 = 14551;
			return false;
		}
		return true;
	}

	public IEnumerable<XiyouGameRecordInfo> _0024LZD()
	{
		return _0024aob._0024deE();
	}

	public XiyouGameRecordInfo _0024mZD(int _1)
	{
		return _0024aob._0024DeE(_1);
	}

	public void _0024eke(int _1)
	{
		_0024lPB("[xiyou] AddGold count={0} curCount={1}", _1, _0024Qke());
		_0024aob._0024wDE(_1);
		if (_1 >= 0)
		{
			return;
		}
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		if (xiyouGameInfo != null)
		{
			ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
			if (configDataXiyouDifficultyEffectInfo != null)
			{
				m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.XiyouUseGold, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, -_1));
			}
		}
	}

	protected void _0024lMc(XiyouGameInfo _1)
	{
		_0024aob._0024pDE(_1);
		_0024kMc();
	}

	protected void _0024LMc()
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		int num = 0;
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId);
		if (configDataXiyouGameInfo.CompleteFacultyPoint.Count >= xiyouGameInfo.Level && xiyouGameInfo.Level > 0)
		{
			num = configDataXiyouGameInfo.CompleteFacultyPoint.get_Item(xiyouGameInfo.Level - 1);
			m_compBasicCtxBase._0024FDD(CurrencyType.CurrencyType_XiyouFacultyPoint, num, GameFunctionType.GameFunctionType_Xiyou);
		}
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		if (xiyouGameInfo.IsFinish)
		{
			_0024aob._0024nDE(xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level);
			_0024bnc();
		}
		int num2 = 0;
		int num3 = 0;
		if (xiyouGameInfo.CardGroupInfo != null)
		{
			num2 = xiyouGameInfo.MonsterRefinerId;
			num3 = xiyouGameInfo.CardGroupInfo._0024fLb();
		}
		int num4 = (int)((double)xiyouGameInfo.MosterRefinerCurHp * 10000.0 / (double)xiyouGameInfo.MosterRefinerHpMax);
		HashSet<int> hashSet = new HashSet<int>();
		int num5 = 0;
		foreach (XiyouRelicInfo relicInfo in xiyouGameInfo.RelicInfos)
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = relicInfo._0024onb();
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
		objectGameEvent._0024ZGb(0, xiyouGameInfo.GameConfId);
		objectGameEvent._0024ZGb(1, configDataXiyouDifficultyEffectInfo.Level);
		objectGameEvent._0024ZGb(2, num2);
		objectGameEvent._0024ZGb(3, num4);
		objectGameEvent._0024ZGb(4, hashSet);
		objectGameEvent._0024ZGb(5, num3);
		objectGameEvent._0024ZGb(6, num5);
		objectGameEvent._0024ZGb(7, dictionary);
		objectGameEvent._0024ZGb(8, xiyouGameInfo.IsFinish);
		objectGameEvent._0024ZGb(9, num6);
		m_compPipeBase._0024AnD(objectGameEvent);
		m_operateLog.OutputXiyouLingYang(xiyouGameInfo, 2, null, 0, num);
		_0024aob._0024pDE(null);
		if (m_lbGame != null)
		{
			_0024Fke(m_lbGame);
		}
	}

	protected void _0024mMc(XiyouWayPointInfo _1)
	{
		_0024aob._0024qDE(_1);
		_0024XMc(new XiyouEventSelectWayPoint());
	}

	protected void _0024MMc(int _1, List<int> _1)
	{
		XiyouShopEventInfo.ShopItem shopItem = (_0024aob._0024mDE().CurWayPoint.EventInfo as XiyouShopEventInfo).ShopItems.Find((XiyouShopEventInfo.ShopItem shopItem2) => shopItem2.Id == _1);
		_0024eke(-shopItem.Price);
		ConfigDataXiyouShopItemInfo configDataXiyouShopItemInfo = ConfigDataLoader.Instance.GetConfigDataXiyouShopItemInfo(_1);
		switch (configDataXiyouShopItemInfo.Type)
		{
		case XiyouShopItemType.XiyouShopItemType_CardPack:
			_0024rMc(configDataXiyouShopItemInfo.P1, 1);
			break;
		case XiyouShopItemType.XiyouShopItemType_Relic:
			_0024WMc(shopItem.Relic);
			break;
		case XiyouShopItemType.XiyouShopItemType_CustomizeCard:
			foreach (int item in _1)
			{
				_0024RMc(item);
			}
			_0024aob._0024VDE();
			break;
		case XiyouShopItemType.XiyouShopItemType_RemoveCard:
			foreach (int item2 in _1)
			{
				_0024sMc(item2);
			}
			break;
		}
		_0024aob._0024WDE(_1);
	}

	protected void _0024nMc(List<XiyouGetRewardReqParam> _1)
	{
		List<XiyouRewardEventInfo.RewardItem> rewardItems = (_0024aob._0024mDE().CurWayPoint.EventInfo as XiyouRewardEventInfo).RewardItems;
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
				_0024eke(rewardItem.Count);
				break;
			case XiyouRewardType.XiyouRewardType_CardPack:
				_0024rMc(rewardItem.Id, rewardItem.Count);
				break;
			case XiyouRewardType.XiyouRewardType_Relic:
				if (rewardItem.Relics.Count != 0)
				{
					_0024WMc(rewardItem.Relics.get_Item(0));
				}
				break;
			case XiyouRewardType.XiyouRewardType_RelicChest:
				_0024WMc(rewardItem.Relics.get_Item(item.SubIndex));
				break;
			case XiyouRewardType.XiyouRewardType_PackCoin:
				_0024QMc(rewardItem.Count);
				break;
			}
		}
		_0024aob._0024xDE(_1);
	}

	protected void _0024NMc(int _1, List<int> _1, XiyouEventInfo _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		XiyouEventInfo eventInfo = xiyouGameInfo.CurWayPoint.EventInfo;
		if (eventInfo.EventType == XiyouEventType.XiyouEventType_Choose)
		{
			_0024pMc(_1, _1, eventInfo as XiyouChooseEventInfo);
		}
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.XiyouCompleteEvent, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, eventInfo.EventId));
		m_operateLog.OutputXiyouLingYang(xiyouGameInfo, 3, null, _1);
		if (_1 == null)
		{
			m_operateLog.OutputXiyouLingYang(xiyouGameInfo, 4);
		}
		_0024PMc(_1);
	}

	protected void _0024oMc(XiyouOpenedCardPackInfo _1)
	{
		_0024aob._0024SDE(_1);
		switch (_0024qMc(_1.PackId))
		{
		case XiyouOpenPackCostType.Pack:
			_0024rMc(_1.PackId, -1);
			break;
		case XiyouOpenPackCostType.PackCoin:
		{
			ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(_1.PackId);
			_0024QMc(-configDataXiyouCardPackInfo.PackShopCoinCount);
			break;
		}
		}
		_0024XMc(new XiyouEventOpenCardPackage());
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.XiyouOpenCardPackage, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, _1.PackId));
	}

	protected void _0024OMc(List<int> _1)
	{
		List<int> list = new List<int>();
		XiyouOpenedCardPackInfo openedPackInfo = _0024aob._0024mDE().CardShopInfo.OpenedPackInfo;
		foreach (int item in _1)
		{
			_0024RMc(openedPackInfo.PackCards.get_Item(item));
			list.Add(openedPackInfo.PackCards.get_Item(item));
		}
		_0024aob._0024SDE(null);
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		m_operateLog.OutputXiyouLingYang(xiyouGameInfo, 5, list);
	}

	protected void _0024pMc(int _1, List<int> _1, XiyouChooseEventInfo _1)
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
				_0024qke(xiyouChooseEffectItemInfo.P1, _1);
				break;
			}
			case XiyouChooseEffectType.XiyouChooseEffectType_UpgradeMonsterRefinerSkill:
			{
				int monsterRefinerId = _0024aob._0024mDE().MonsterRefinerId;
				ConfigDataXiyouMonsterRefinerInfo configDataXiyouMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataXiyouMonsterRefinerInfo(monsterRefinerId);
				_0024aob._0024ZDE(configDataXiyouMonsterRefinerInfo.ReplaceMonsterRefinerList.get_Item(_1));
				break;
			}
			case XiyouChooseEffectType.XiyouChooseEffectType_DropRelic:
			{
				XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo = _1.EffectExtraInfos.Find((XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo3) => effectExtraInfo3.Index == _1 && effectExtraInfo3.EffectIndex == i);
				if (effectExtraInfo != null)
				{
					_0024WMc(effectExtraInfo.Relic);
				}
				break;
			}
			}
		}
	}

	protected void _0024PMc(XiyouEventInfo _1)
	{
		if (_1 == null)
		{
			_0024aob._0024QDE();
		}
		else
		{
			_0024aob._0024rDE(_1);
		}
	}

	protected XiyouOpenPackCostType _0024qMc(int _1)
	{
		ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(_1);
		XiyouCardShopInfo cardShopInfo = _0024aob._0024mDE().CardShopInfo;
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

	protected void _0024QMc(int _1)
	{
		_0024lPB("[xiyou] AddPackCoin count={0} curCount={1}", _1, _0024rke());
		_0024aob._0024TDE(_1);
	}

	protected void _0024rMc(int _1, int _1)
	{
		_0024lPB("[xiyou] AddCardPack count={0} count={1} curCount={2}", _1, _1, _0024fnc(_1));
		_0024aob._0024uDE(_1, _1);
	}

	protected void _0024RMc(int _1)
	{
		_0024lPB($"[xiyou] AddCard cardId={_1}");
		_0024aob._0024UDE(_1);
	}

	protected void _0024sMc(int _1)
	{
		_0024lPB($"[xiyou] RemoveCard cardId={_1}");
		_0024aob._0024vDE(_1);
	}

	protected bool _0024SMc(int _1, int _1, int _1)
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

	protected bool _0024tMc(XiyouConditionInfo _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		switch (_1.Type)
		{
		case XiyouConditionType.XiyouConditionType_Gold:
		{
			int num2 = xiyouGameInfo?.Gold ?? 0;
			return _0024SMc(_1.P1, num2, _1.P2);
		}
		case XiyouConditionType.XiyouConditionType_MonsterRefinerHp:
		{
			int num = xiyouGameInfo?.MosterRefinerCurHp ?? 0;
			return _0024SMc(_1.P1, num, _1.P2);
		}
		case XiyouConditionType.XiyouConditionType_OwnCard:
		{
			bool flag2 = _1.P1 == 1;
			return (xiyouGameInfo?.CardGroupInfo._0024lLb(_1.P2) ?? false) == flag2;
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

	protected bool _0024TMc(List<XiyouConditionInfo> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		foreach (XiyouConditionInfo item in _1)
		{
			if (!_0024tMc(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024uMc(ConfigDataXiyouChooseEffectInfo _1, int _1, List<int> _1, out int _1)
	{
		foreach (XiyouChooseEffectItemInfo effect in _1.EffectList)
		{
			switch (effect.Type)
			{
			case XiyouChooseEffectType.XiyouChooseEffectType_UpgradeMonsterRefinerSkill:
			{
				ConfigDataXiyouMonsterRefinerInfo configDataXiyouMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataXiyouMonsterRefinerInfo(_0024aob._0024mDE().MonsterRefinerId);
				if (_1 < 0 || _1 >= configDataXiyouMonsterRefinerInfo.ReplaceMonsterRefinerList.Count)
				{
					_1 = 14305;
					return false;
				}
				break;
			}
			case XiyouChooseEffectType.XiyouChooseEffectType_TriggerEffect:
				if (!_0024Enc(effect.P1, out _1, _1))
				{
					return false;
				}
				break;
			}
		}
		_1 = 0;
		return true;
	}

	protected int _0024UMc(int _1, int _1)
	{
		return (_1 << 16) + _1;
	}

	protected void _0024vMc(int _1, out int _1, out int _1)
	{
		_1 >>= 16;
		_1 &= 0xFFFF;
	}

	protected Dictionary<int, int> _0024VMc()
	{
		XiyouGameInfo xiyouGameInfo = _0024TUD();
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

	protected XiyouRelicInfo _0024wMc(ulong _1)
	{
		return _0024TUD()?.RelicInfos.Find((XiyouRelicInfo xiyouRelicInfo) => xiyouRelicInfo.m_insId == _1);
	}

	protected void _0024WMc(XiyouRelicInfo _1)
	{
		if (_1 == null || m_lbGame == null)
		{
			return;
		}
		if (_0024VMc().TryGetValue(_1.m_id, out var value))
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(_1.m_id);
			if (configDataXiyouRelicsInfo.StackLimit > 0 && value >= configDataXiyouRelicsInfo.StackLimit)
			{
				_0024MPB($"GamePlayerCompXiyouBase.AddNewRelic id:{_1.m_id} insId{_1.m_insId} already StackLimit");
				return;
			}
		}
		m_lbGame._0024CNc(_1);
		_0024aob._0024AeE(_1);
		_0024KPB($"GamePlayerCompXiyouBase.AddRelic id:{_1.m_id} insId{_1.m_insId}");
	}

	protected void _0024xMc(ulong _1)
	{
		if (m_lbGame != null)
		{
			LBXiyouRelic lBXiyouRelic = m_lbGame._0024dNc(_1);
			if (lBXiyouRelic != null)
			{
				_0024aob._0024beE(_1);
				_0024KPB($"GamePlayerCompXiyouBase.RemoveRelic id:{lBXiyouRelic._0024rnc()} insId:{lBXiyouRelic._0024Rnc()}");
			}
		}
	}

	public void _0024Eke(XiyouRelicInfo _1)
	{
		_0024aob._0024aeE(_1);
	}

	public void _0024fke(IEventListener<XiyouEvent> _1)
	{
		m_eventPipe._0024Ahb(_1);
	}

	public void _0024Fke(IEventListener<XiyouEvent> _1)
	{
		m_eventPipe._0024bhb(_1);
	}

	protected void _0024XMc(XiyouEvent _1)
	{
		m_eventPipe._0024Bhb(_1);
	}

	public bool _0024JZD(int _1, out int _1)
	{
		_1 = 0;
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024yMc(int _1)
	{
		ConfigDataXiyouEventInfo configDataXiyouEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouEventInfo(_1);
		ConfigDataXiyouBattleEventInfo configDataXiyouBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(_1);
		BattleType battleType = BattleType.BattleType_XiyouStory;
		if (configDataXiyouEventInfo.Type == XiyouEventType.XiyouEventType_BossBattle)
		{
			battleType = BattleType.BattleType_XiyouStoryBoss;
		}
		m_compBattleBase._0024Hfd(battleType, configDataXiyouBattleEventInfo.BattleSceneId, _1);
		_0024lPB("[Xiyou] WayPoint Battle Start, battleType:{0} battleScene:{1} eventId:{2}", battleType, _0024YMc(), _0024zMc());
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

	protected int _0024YMc()
	{
		return m_compBattleBase._0024Gfd(0);
	}

	protected int _0024zMc()
	{
		return m_compBattleBase._0024Gfd(1);
	}

	protected XiyouEventType _0024ZMc()
	{
		int num = _0024zMc();
		return ConfigDataLoader.Instance.GetConfigDataXiyouEventInfo(num)?.Type ?? XiyouEventType.XiyouEventType_None;
	}

	protected int _0024anc()
	{
		int num = _0024zMc();
		ConfigDataXiyouBattleEventInfo configDataXiyouBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(num);
		if (configDataXiyouBattleEventInfo == null || configDataXiyouBattleEventInfo.NPCInfoId <= 0)
		{
			return 0;
		}
		return configDataXiyouBattleEventInfo.NPCInfoId;
	}

	public bool _0024kZD(BattleRecord _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		if (_0024cnc() != _1.m_battleSceneId)
		{
			_1 = 1042;
			return false;
		}
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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
		int num = _0024zMc();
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
		BattleType battleType2 = m_compBattleBase._0024gfd();
		if (battleType != battleType2)
		{
			_1 = 1041;
			return false;
		}
		return true;
	}

	protected void _0024Anc(XiyouWayPointBattleResultInfo _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1.IsWin)
		{
			_0024lPB($"WayPointBattleFinishBase curHp={_1.MosterRefinerCurHp}");
			_0024aob._0024XDE(_1.MosterRefinerCurHp);
		}
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		_0024XMc(new XiyouEventBattleWin());
		BattleType battleType = m_compBattleBase._0024gfd();
		BattleResultXiyouExtraInfo battleResultXiyouExtraInfo = new BattleResultXiyouExtraInfo
		{
			GameConfId = xiyouGameInfo.GameConfId,
			DifficultyLevel = configDataXiyouDifficultyEffectInfo.Level
		};
		m_compBattleBase._0024aFd(battleType, _1, _1, battleResultXiyouExtraInfo);
		int num = _0024zMc();
		_0024lPB("[Xiyou] WayPoint Battle Finish, battleType:{0} battleScene:{1} eventId:{2}", battleType, _0024YMc(), num);
		int num2 = _1?.BattleTurnCount ?? int.MaxValue;
		m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.XiyouFinishBattle, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, num2, num));
	}

	protected void _0024bnc()
	{
		XiyouBossInfo xiyouBossInfo = _0024aob._0024geE();
		if (xiyouBossInfo != null && !xiyouBossInfo._0024mnb() && _0024KZD(0, out var _))
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = _0024aob._0024mDE()._0024jnb();
			_0024aob._0024sDE();
			_0024aob._0024eeE(xiyouGameRecordInfo);
			_0024aob._0024GeE(m_compBasicCtxBase._0024Jpd());
		}
	}

	public bool _0024MZD()
	{
		XiyouBossInfo xiyouBossInfo = _0024aob._0024geE();
		if (xiyouBossInfo == null || xiyouBossInfo.UnlockTime == DateTime.MinValue)
		{
			return false;
		}
		return true;
	}

	public bool _0024nZD(int _1)
	{
		if (!_0024MZD())
		{
			return false;
		}
		XiyouBossInfo xiyouBossInfo = _0024aob._0024geE();
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024Mnb(_1);
		if (xiyouBossBattleInfo == null)
		{
			return false;
		}
		int num = xiyouBossBattleInfo._0024Lnb();
		if (num > 0)
		{
			DateTime dateTime = xiyouBossInfo.UnlockTime.AddDays(num);
			if (m_compBasicCtxBase._0024Jpd() < dateTime)
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<XiyouBossBattleInfo> _0024NZD()
	{
		XiyouBossInfo xiyouBossInfo = _0024aob._0024geE();
		if (xiyouBossInfo == null)
		{
			yield break;
		}
		foreach (XiyouBossBattleInfo value in xiyouBossInfo.BossBattleInfos.Values)
		{
			yield return value;
		}
	}

	public bool _0024oZD(int _1, int _1, out int _1)
	{
		_1 = 0;
		XiyouBossInfo xiyouBossInfo = _0024aob._0024geE();
		if (xiyouBossInfo == null || !xiyouBossInfo._0024mnb())
		{
			_1 = 14560;
			return false;
		}
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024Mnb(_1);
		if (xiyouBossBattleInfo == null)
		{
			_1 = 14561;
			return false;
		}
		int num = xiyouBossBattleInfo._0024Lnb();
		if (num > 0)
		{
			DateTime dateTime = xiyouBossInfo.UnlockTime.AddDays(num);
			if (m_compBasicCtxBase._0024Jpd() < dateTime)
			{
				_1 = 14561;
				return false;
			}
		}
		XiyouGameRecordInfo xiyouGameRecordInfo = _0024aob._0024DeE(_1);
		if (xiyouGameRecordInfo == null || !xiyouGameRecordInfo._0024Knb())
		{
			_1 = 14552;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024Bnc(int _1, int _1)
	{
		XiyouBossInfo xiyouBossInfo = _0024aob._0024geE();
		if (xiyouBossInfo == null)
		{
			return;
		}
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024Mnb(_1);
		if (xiyouBossBattleInfo != null)
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = _0024aob._0024DeE(_1);
			if (xiyouGameRecordInfo != null)
			{
				ConfigDataXiyouBossChallengeInfo bossConf = xiyouBossBattleInfo.BossConf;
				m_compBattleBase._0024Hfd(BattleType.BattleType_XiyouBoss, bossConf.BattleSceneId, _1, _1);
				_0024lPB("[Xiyou] Boss Battle Start, battleScene:{0} bossId:{1} gameRecordId:{2}", _0024cnc(), _1, _0024Dnc());
				BattleType battleType = BattleType.BattleType_SouShenBoss;
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				dictionary.set_Item("bossid", _1);
				dictionary.set_Item("difficult", ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameRecordInfo.DifficultyConfId)?.Level ?? 0);
				dictionary.set_Item("score", 0);
				m_operateLog.OutputSouShenDiTuFight(1, battleType, 4, 1, 0, null, null, JsonConvert.SerializeObject(dictionary));
			}
		}
	}

	protected int _0024cnc()
	{
		return m_compBattleBase._0024Gfd(0);
	}

	protected int _0024Cnc()
	{
		return m_compBattleBase._0024Gfd(1);
	}

	protected int _0024dnc()
	{
		return m_compBattleBase._0024Gfd(2);
	}

	protected XiyouGameRecordInfo _0024Dnc()
	{
		int num = _0024dnc();
		return _0024aob._0024DeE(num);
	}

	public bool _0024OZD(BattleRecord _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		if (_0024cnc() != _1.m_battleSceneId)
		{
			_1 = 1042;
			return false;
		}
		if (m_compBattleBase._0024gfd() != BattleType.BattleType_XiyouBoss)
		{
			_1 = 1041;
			return false;
		}
		XiyouBossInfo xiyouBossInfo = _0024aob._0024geE();
		if (xiyouBossInfo == null)
		{
			_1 = 14563;
			return false;
		}
		if (xiyouBossInfo._0024Mnb(_0024Cnc()) == null)
		{
			_1 = 14563;
			return false;
		}
		return true;
	}

	protected void _0024enc(XiyouBossBattleResultInfo _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		int num = _0024Cnc();
		_0024aob._0024heE(num, _1.BattleDamage);
		if (_1.AchievementIds != null)
		{
			foreach (int achievementId in _1.AchievementIds)
			{
				m_compBattleBase._0024Ufd(achievementId);
			}
		}
		BattleType battleType = m_compBattleBase._0024gfd();
		m_compBattleBase._0024aFd(battleType, _1, _1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.XiyouBossBattleFinish, num, _1.BattleDamage);
		m_compPipeBase._0024AnD(gameEventDefault);
		_0024lPB("[Xiyou] Boss Battle Finish, battleScene:{0} bossId:{1} gameRecordId:{2}", _0024cnc(), num, _0024Dnc());
	}

	public int _0024pZD(int _1)
	{
		XiyouBossInfo xiyouBossInfo = _0024aob._0024geE();
		if (xiyouBossInfo == null)
		{
			return 0;
		}
		return xiyouBossInfo._0024Mnb(_1)?.DamageMax ?? 0;
	}

	public IEnumerable<BattleType> _0024nFd()
	{
		yield return BattleType.BattleType_XiyouStory;
		yield return BattleType.BattleType_XiyouStoryBoss;
		yield return BattleType.BattleType_XiyouBoss;
	}

	private bool _0024gke(BattleType _1, out int _1)
	{
		_1 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024NFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gke
		return this._0024gke(_1, out _1);
	}

	private IEnumerable<int> _0024Gke(BattleType _1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024oFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gke
		return this._0024Gke(_1);
	}

	private BattleBase _0024hke(BattleType _1, IPropertiesCalculaterPool _1)
	{
		return new Battle4SouShenCard(_1);
	}

	BattleBase ICustomizedProviderForBattle._0024OFd(BattleType _1, IPropertiesCalculaterPool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hke
		return this._0024hke(_1, _1);
	}

	private void _0024Hke(BattleType _1)
	{
	}

	void ICustomizedProviderForBattle._0024pFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hke
		this._0024Hke(_1);
	}

	private void _0024ike(BattleType _1, out int _1)
	{
		_1 = 0;
	}

	void ICustomizedProviderForBattle._0024PFd(BattleType _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ike
		this._0024ike(_1, out _1);
	}

	private BattleCamp _0024Ike(BattleType _1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024qFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ike
		return this._0024Ike(_1);
	}

	private bool _0024jke(BattleType _1)
	{
		return true;
	}

	bool ICustomizedProviderForBattle._0024QFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jke
		return this._0024jke(_1);
	}

	private bool _0024Jke(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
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

	bool ICustomizedProviderForBattle._0024rFd(BattleType _1, List<PlayerTeamBattleFormationInfo.Item> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jke
		return this._0024Jke(_1, _1, out _1);
	}

	public bool _0024uEd(BattleType _1)
	{
		return false;
	}

	public bool _0024UEd(BattleType _1, int _1, out int _1)
	{
		throw new NotImplementedException();
	}

	private void _0024kke(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		if (_1 == BattleType.BattleType_XiyouStory || _1 == BattleType.BattleType_XiyouStoryBoss)
		{
			XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
			if (xiyouGameInfo != null)
			{
				_1.Add(ConfigDataSouShenCardGameRuleInfo.Instance.AtkMonsterRefinerActorId, xiyouGameInfo.MosterRefinerCurHp);
			}
		}
	}

	void ICustomizedProviderForBattle._0024RFd(BattleType _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1, ref Dictionary<int, int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kke
		this._0024kke(_1, ref _1, ref _1, ref _1, ref _1);
	}

	private void _0024Kke(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
	}

	void ICustomizedProviderForBattle._0024sFd(BattleType _1, ref PlayerEnvironmentInfo _1, ref int _1, params int[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kke
		this._0024Kke(_1, ref _1, ref _1, _1);
	}

	private void _0024lke(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
	}

	void ICustomizedProviderForBattle._0024SFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<ParticularBufInfo> _1, ref List<ParticularBufInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lke
		this._0024lke(_1, _1, ref _1, ref _1);
	}

	private void _0024Lke(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		if (_1 != BattleType.BattleType_XiyouStory && _1 != BattleType.BattleType_XiyouStoryBoss)
		{
			return;
		}
		int num = _0024zMc();
		if (ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(num) == null || !(_0024TUD().CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo))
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
		m_lbGame._0024JNc(ref _1, ref _1);
	}

	void ICustomizedProviderForBattle._0024tFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, ref List<int> _1, ref List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lke
		this._0024Lke(_1, _1, ref _1, ref _1);
	}

	private IEnumerable<int> _0024mke(BattleType _1)
	{
		List<int> list = new List<int>();
		int num = _0024zMc();
		if (ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(num) == null)
		{
			return list;
		}
		if (!(_0024TUD().CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo))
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

	IEnumerable<int> ICustomizedProviderForBattle._0024TFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mke
		return this._0024mke(_1);
	}

	private IEnumerable<BattleType> _0024Mke()
	{
		yield return BattleType.BattleType_XiyouStory;
		yield return BattleType.BattleType_XiyouStoryBoss;
		yield return BattleType.BattleType_XiyouBoss;
	}

	IEnumerable<BattleType> ISouShenProviderForBattle._0024uFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mke
		return this._0024Mke();
	}

	private bool _0024nke(BattleType _1)
	{
		return true;
	}

	bool ISouShenProviderForBattle._0024UFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nke
		return this._0024nke(_1);
	}

	private void _0024Nke(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_XiyouBoss:
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = _0024Dnc();
			if (xiyouGameRecordInfo == null || xiyouGameRecordInfo.CardGroupInfo == null)
			{
				_0024MPB("[xiyou] SouShenPrepareAttackFormation - GetGameRecordOfBossBattle == null");
				break;
			}
			SouShenCardGroupInfo souShenCardGroupInfo2 = xiyouGameRecordInfo.CardGroupInfo._0024DLb();
			m_compSouShenBase._0024NzD(souShenCardGroupInfo2);
			_1.m_cardGroupInfo = souShenCardGroupInfo2;
			_1.m_souShenNPCMonsterRefinerId = 0;
			_1.m_xiyouRelicInfos.AddRange(xiyouGameRecordInfo._0024lnb());
			break;
		}
		case BattleType.BattleType_XiyouStory:
		case BattleType.BattleType_XiyouStoryBoss:
		{
			XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
			if (xiyouGameInfo == null || xiyouGameInfo.CardGroupInfo == null)
			{
				_0024MPB("[xiyou] SouShenPrepareAttackFormation - GetCurGameInfo == null || gameInfo.CardGroupInfo == null");
				break;
			}
			SouShenCardGroupInfo souShenCardGroupInfo = xiyouGameInfo.CardGroupInfo._0024DLb();
			m_compSouShenBase._0024NzD(souShenCardGroupInfo);
			_1.m_cardGroupInfo = souShenCardGroupInfo;
			_1.m_souShenNPCMonsterRefinerId = 0;
			_1.m_xiyouRelicInfos.AddRange(xiyouGameInfo._0024knb());
			break;
		}
		}
	}

	void ISouShenProviderForBattle._0024vFd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Nke
		this._0024Nke(_1, _1);
	}

	private bool _0024oke(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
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
			XiyouGameRecordInfo xiyouGameRecordInfo = _0024Dnc();
			if (xiyouGameRecordInfo == null || xiyouGameRecordInfo.CardGroupInfo == null)
			{
				_1 = 14562;
				return false;
			}
			SouShenCardGroupInfo souShenCardGroupInfo2 = xiyouGameRecordInfo.CardGroupInfo._0024DLb();
			m_compSouShenBase._0024NzD(souShenCardGroupInfo2);
			if (!cardGroupInfo2._0024KLb(souShenCardGroupInfo2))
			{
				_1 = 14562;
				return false;
			}
			if (!BattleHepler._0024oeb(_1.m_xiyouRelicInfos, xiyouGameRecordInfo._0024lnb()))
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
			XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
			if (xiyouGameInfo == null || xiyouGameInfo.CardGroupInfo == null)
			{
				_1 = 14562;
				return false;
			}
			SouShenCardGroupInfo souShenCardGroupInfo = xiyouGameInfo.CardGroupInfo._0024DLb();
			m_compSouShenBase._0024NzD(souShenCardGroupInfo);
			if (!cardGroupInfo._0024KLb(souShenCardGroupInfo))
			{
				_1 = 14562;
				return false;
			}
			if (!BattleHepler._0024oeb(_1.m_xiyouRelicInfos, xiyouGameInfo._0024knb()))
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

	bool ISouShenProviderForBattle._0024VFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oke
		return this._0024oke(_1, _1, out _1);
	}

	private bool _0024Oke(BattleType _1)
	{
		switch (_1)
		{
		case BattleType.BattleType_XiyouBoss:
			return false;
		case BattleType.BattleType_XiyouStory:
			if (_0024ZMc() == XiyouEventType.XiyouEventType_EliteBattle)
			{
				return true;
			}
			return false;
		default:
			_ = 52;
			return false;
		}
	}

	bool ISouShenProviderForBattle._0024wFd(BattleType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Oke
		return this._0024Oke(_1);
	}

	private void _0024pke(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		if (_1 == BattleType.BattleType_XiyouStory && _0024ZMc() == XiyouEventType.XiyouEventType_EliteBattle)
		{
			_1.m_souShenNPCMonsterRefinerId = _0024anc();
			_1.m_cardGroupInfo = SouShenCardGroupInfo._0024cLb(_1.m_souShenNPCMonsterRefinerId);
		}
	}

	void ISouShenProviderForBattle._0024WFd(BattleType _1, PlayerTeamBattleFormationInfo _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pke
		this._0024pke(_1, _1);
	}

	private bool _0024Pke(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		_1 = 0;
		if (_1 == BattleType.BattleType_XiyouStory && _0024ZMc() == XiyouEventType.XiyouEventType_EliteBattle)
		{
			if (_1 == null)
			{
				_1 = 1087;
				return false;
			}
			int num = _0024anc();
			if (_1.m_souShenNPCMonsterRefinerId != num || num <= 0)
			{
				_1 = 14565;
				return false;
			}
			SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024cLb(num);
			if (_1.m_cardGroupInfo == null || souShenCardGroupInfo == null || !_1.m_cardGroupInfo._0024KLb(souShenCardGroupInfo))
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

	bool ISouShenProviderForBattle._0024xFd(BattleType _1, PlayerTeamBattleFormationInfo _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Pke
		return this._0024Pke(_1, _1, out _1);
	}

	public bool _0024Enc(int _1, out int _1, List<int> _1 = null)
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
			if (configDataXiyouEffectInfo.P1 < 0 && configDataXiyouEffectInfo.P2 == 1 && _0024Qke() + configDataXiyouEffectInfo.P1 < 0)
			{
				_1 = 14315;
				return false;
			}
			break;
		case XiyouEffectType.XiyouEffectType_ChangePackCoin:
			if (configDataXiyouEffectInfo.P1 < 0 && configDataXiyouEffectInfo.P2 == 1 && _0024rke() + configDataXiyouEffectInfo.P1 < 0)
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
			XiyouGameInfo xiyouGameInfo3 = _0024aob._0024mDE();
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				if (xiyouGameInfo3.CardGroupInfo._0024MLb(item2.Key) < item2.Value)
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
			XiyouGameInfo xiyouGameInfo4 = _0024aob._0024mDE();
			foreach (int item3 in _1)
			{
				if (!xiyouGameInfo4.CardGroupInfo._0024lLb(item3))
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
				XiyouGameInfo xiyouGameInfo2 = _0024aob._0024mDE();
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
				XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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

	public void _0024qke(int _1, List<int> _1 = null)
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
				num5 = (int)((double)num5 * (1.0 + (double)m_lbGame._0024INc() / 10000.0));
			}
			_0024eke(num5);
			break;
		}
		case XiyouEffectType.XiyouEffectType_ChangePackCoin:
		{
			int num4 = ((configDataXiyouEffectInfo.P1 < 0) ? Math.Max(configDataXiyouEffectInfo.P1, -_0024aob._0024tDE()) : configDataXiyouEffectInfo.P1);
			_0024QMc(num4);
			break;
		}
		case XiyouEffectType.XiyouEffectType_RecoverHp:
		{
			XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
			int mosterRefinerCurHp = xiyouGameInfo.MosterRefinerCurHp;
			int mosterRefinerHpMax2 = xiyouGameInfo.MosterRefinerHpMax;
			int num2 = 0;
			num2 = ((configDataXiyouEffectInfo.P1 != 1) ? configDataXiyouEffectInfo.P2 : ((int)((double)mosterRefinerHpMax2 * ((double)configDataXiyouEffectInfo.P2 / 10000.0))));
			int num3 = ((m_lbGame != null && num2 >= 0) ? m_lbGame._0024jNc() : 0);
			mosterRefinerCurHp += (int)((double)num2 * (1.0 + (double)num3 / 10000.0));
			mosterRefinerCurHp = Math.Min(mosterRefinerCurHp, mosterRefinerHpMax2);
			_0024aob._0024yDE(mosterRefinerCurHp);
			_0024lPB($"TriggerXiyouEffect RecoverHp curHp={mosterRefinerCurHp} addValue={num2} fixRatio={num3}");
			break;
		}
		case XiyouEffectType.XiyouEffectType_GetCardRandom:
		{
			foreach (int item in _1)
			{
				_0024RMc(item);
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_GetCard:
		{
			for (int j = 0; j < configDataXiyouEffectInfo.P2; j++)
			{
				_0024RMc(configDataXiyouEffectInfo.P1);
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_RemoveCard:
		{
			foreach (int item2 in _1)
			{
				_0024sMc(item2);
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_CopyCardFromCardGroup:
		{
			foreach (int item3 in _1)
			{
				for (int i = 0; i < configDataXiyouEffectInfo.P2; i++)
				{
					_0024RMc(item3);
				}
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_ChangeHpLimit:
		{
			int mosterRefinerHpMax = _0024aob._0024mDE().MosterRefinerHpMax;
			int num = ((configDataXiyouEffectInfo.P1 != 1) ? configDataXiyouEffectInfo.P2 : ((int)((double)mosterRefinerHpMax * ((double)configDataXiyouEffectInfo.P2 / 10000.0))));
			_0024Rke(num);
			break;
		}
		}
	}

	public int _0024Qke()
	{
		return _0024TUD()?.Gold ?? 0;
	}

	public int _0024rke()
	{
		XiyouGameInfo xiyouGameInfo = _0024TUD();
		if (xiyouGameInfo != null && xiyouGameInfo.CardShopInfo != null)
		{
			return xiyouGameInfo.CardShopInfo.PackCoinCount;
		}
		return 0;
	}

	public int _0024fnc(int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024TUD();
		if (xiyouGameInfo == null || xiyouGameInfo.CardShopInfo == null)
		{
			return 0;
		}
		xiyouGameInfo.CardShopInfo.PackId2Count.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024Rke(int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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
		_0024lPB($"ChangeHpMax curHp={mosterRefinerCurHp} maxHp={mosterRefinerHpMax}");
		_0024aob._0024YDE(mosterRefinerHpMax);
		_0024aob._0024yDE(mosterRefinerCurHp);
	}

	public bool _0024PZD(int _1, out int _1)
	{
		if (_0024aob._0024ceE().Contains(_1))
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
		if (!_0024QZD(_1, out _1))
		{
			return false;
		}
		if (!m_compBagBase._0024ucD(configDataXiyouFacultyInfo.NeedItems))
		{
			_1 = 14583;
			return false;
		}
		return true;
	}

	public void _0024qZD(int _1)
	{
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(_1);
		string text = $"facultyid:{_1}";
		m_compBagBase._0024rcD(configDataXiyouFacultyInfo.NeedItems, GameFunctionType.GameFunctionType_Xiyou, text);
		_0024Fnc(_1);
		m_operateLog.OutputXiyouBenYuan(configDataXiyouFacultyInfo);
	}

	private void _0024Fnc(int _1)
	{
		_0024aob._0024BeE(_1);
		_0024gnc(_1);
		m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.XiyouStudyFaculty, _1));
	}

	protected void _0024gnc(int _1)
	{
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(_1);
		switch (configDataXiyouFacultyInfo.FuncType)
		{
		case XiyouFacultyType.XiyouFacultyType_UnlockXiyouMonsterRefiner:
			_0024aob._0024NDE(_0024KMc(), configDataXiyouFacultyInfo.P1);
			break;
		case XiyouFacultyType.XiyouFacultyType_UnlockInitRelic:
			_0024aob._0024oDE(_0024KMc(), configDataXiyouFacultyInfo.P1);
			break;
		case XiyouFacultyType.XiyouFacultyType_UnlockStoreBuyPermissionForCardPack:
			_0024aob._0024ODE(_0024KMc(), configDataXiyouFacultyInfo.P1);
			break;
		case XiyouFacultyType.XiyouFacultyType_GetCurrency:
			break;
		}
	}

	public bool _0024QZD(int _1, out int _1)
	{
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(_1);
		if (configDataXiyouFacultyInfo == null)
		{
			_1 = 14581;
			return false;
		}
		if (_0024hnc() < configDataXiyouFacultyInfo.UnlockFacultyTotalLevel)
		{
			_1 = 14582;
			return false;
		}
		if (!m_compConditionBase._0024kkD(configDataXiyouFacultyInfo.UnlockConds, out _1))
		{
			return false;
		}
		return true;
	}

	public int _0024rZD()
	{
		int num = 0;
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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

	protected void _0024Gnc()
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		if (xiyouGameInfo == null)
		{
			return;
		}
		foreach (int facultyId in xiyouGameInfo.FacultyIds)
		{
			ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(facultyId);
			if (configDataXiyouFacultyInfo.FuncType == XiyouFacultyType.XiyouFacultyType_GetCurrency)
			{
				_0024eke(configDataXiyouFacultyInfo.P1);
			}
			else if (configDataXiyouFacultyInfo.FuncType == XiyouFacultyType.XiyouFacultyType_GetPackCoin)
			{
				_0024QMc(configDataXiyouFacultyInfo.P1);
			}
		}
	}

	protected int _0024hnc()
	{
		return _0024aob._0024ceE().Count;
	}

	public void _0024ske()
	{
		XiyouBossInfo xiyouBossInfo = _0024aob._0024geE();
		if (xiyouBossInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (XiyouBossBattleInfo value in xiyouBossInfo.BossBattleInfos.Values)
		{
			if (value._0024Lnb() > num)
			{
				num = value._0024Lnb();
			}
		}
		num++;
		DateTime dateTime = m_compBasicCtxBase._0024Jpd().AddDays(-1 * num);
		_0024aob._0024HeE(dateTime);
	}

	public bool _0024Ske(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 > 0 && _0024aob._0024DeE(_1) == null)
		{
			_1 = 14551;
			return false;
		}
		XiyouGameRecordInfo xiyouGameRecordInfo;
		if (_1 > 0)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024cLb(_1);
			if (souShenCardGroupInfo == null)
			{
				_1 = -33;
				return false;
			}
			int num = 199999999;
			if (souShenCardGroupInfo._0024GLb(num) == null)
			{
				List<int> collection = new List<int> { 69999997, 69999998, 69999999 };
				souShenCardGroupInfo._0024hLb(num).ActiveSkillIds.AddRange(collection);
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
			XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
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
			xiyouGameRecordInfo = xiyouGameInfo._0024jnb();
		}
		if (_1 > 0)
		{
			xiyouGameRecordInfo.RecordId = _1;
			_0024aob._0024EeE(xiyouGameRecordInfo);
		}
		else
		{
			_0024aob._0024eeE(xiyouGameRecordInfo);
		}
		return true;
	}

	public void _0024tke()
	{
		_0024aob._0024FeE();
		_0024aob._0024HeE(DateTime.MinValue);
	}

	public void _0024Tke()
	{
		if (_0024aob._0024mDE() != null)
		{
			int num = 199999999;
			List<int> list = new List<int> { 69999997, 69999998, 69999999 };
			_0024aob._0024ieE(num, list, null);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(num);
			if (configDataSouShenCardInfo != null)
			{
				configDataSouShenCardInfo.IsDisabled = false;
			}
		}
	}

	public void _0024uke()
	{
		if (_0024aob._0024mDE() == null)
		{
			return;
		}
		List<LBXiyouRelic> list = new List<LBXiyouRelic>();
		foreach (LBXiyouRelic item in m_lbGame._0024eNc())
		{
			if (item._0024Qnc().RelicsType == XiyouRelicsType.XiyouRelicsType_Normal)
			{
				list.Add(item);
			}
		}
		foreach (LBXiyouRelic item2 in list)
		{
			_0024xMc(item2._0024Rnc());
		}
	}

	public void _0024Uke(int _1)
	{
		_0024Fnc(_1);
	}

	public void _0024vke()
	{
		_0024aob._0024CeE();
	}

	public void _0024Vke(int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		if (xiyouGameInfo != null)
		{
			if (_1 >= xiyouGameInfo.MosterRefinerHpMax)
			{
				_1 = xiyouGameInfo.MosterRefinerHpMax;
			}
			_0024aob._0024yDE(_1);
		}
	}

	public void _0024wke(int _1)
	{
		XiyouGameInfo xiyouGameInfo = _0024aob._0024mDE();
		if (xiyouGameInfo != null && _1 > 0)
		{
			int num = _1 - xiyouGameInfo.MosterRefinerHpMax;
			_0024Rke(num);
		}
	}

	public void _0024Wke(int _1, int _1)
	{
		if (_1 == 0)
		{
			_0024QMc(_1);
		}
		else
		{
			_0024rMc(_1, _1);
		}
	}

	public void _0024xke(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1) != null)
		{
			_0024RMc(_1);
		}
	}

	public void _0024Xke(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1) != null)
		{
			_0024sMc(_1);
		}
	}

	public void _0024yke()
	{
		_0024aob._0024pDE(null);
		if (m_lbGame != null)
		{
			_0024Fke(m_lbGame);
		}
	}

	public void _0024Yke()
	{
		_0024aob._0024QDE();
	}

	public void _0024zke()
	{
		_0024aob._0024IeE();
	}

	public void _0024Zke(int _1)
	{
		_0024aob._0024jeE(_1);
	}
}
