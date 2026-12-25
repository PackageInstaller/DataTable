using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompXiyouBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompXiyouBase, IGamePlayerComp, IGamePlayerXiyouBase, IXiyouGameEnv, ICustomizedProviderForBattle, ISouShenProviderForBattle
{
	protected EventPipe<XiyouEvent> m_eventPipe = new EventPipe<XiyouEvent>();

	protected LBXiyouGame m_lbGame;

	private IXiyouDataContainerBase _0024trb;

	protected IGamePlayerCompBagBase m_compBagBase;

	private IGamePlayerCompUnrealSeaBase _0024Trb;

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
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compBattleBase = _0024NrB()._0024aQD<GamePlayerCompBattleBase>("Battle");
		_0024Trb = _0024NrB()._0024aQD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compSouShenBase = _0024NrB()._0024aQD<IGamePlayerCompSouShenBase>("SouShen");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		_0024trb = _0024NrB()._0024KRd();
		_0024wrc();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compBattleBase._0024Kld(this);
		m_compBattleBase._0024Lld(this);
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		return true;
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_lbGame != null)
		{
			_0024ORe(m_lbGame);
		}
	}

	protected void _0024wrc()
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo != null)
		{
			m_lbGame = new LBXiyouGame(xiyouGameInfo, this);
		}
	}

	public bool _0024jbe(int p1, int p2, int p3, int p4, out int p5)
	{
		if (p1 != ConfigDataXiyouConstInfo.ConstValue.GameConfID)
		{
			p5 = 14305;
			return false;
		}
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(p1);
		if (configDataXiyouGameInfo == null)
		{
			p5 = -111;
			return false;
		}
		if (!configDataXiyouGameInfo.DifficultyEffectInfoList.Contains(p4))
		{
			p5 = 14305;
			return false;
		}
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(p4);
		if (configDataXiyouDifficultyEffectInfo == null)
		{
			p5 = -111;
			return false;
		}
		if ((_0024trb._0024UmE(p1)?.HighestPassedLevel ?? 0) < configDataXiyouDifficultyEffectInfo.PreDifficulty)
		{
			p5 = 14318;
			return false;
		}
		if (!_0024Obe(p1).Contains(p2))
		{
			p5 = 14308;
			return false;
		}
		if (!_0024pbe(p1).Contains(p3))
		{
			p5 = 14307;
			return false;
		}
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo != null && !xiyouGameInfo.IsFinish)
		{
			p5 = 14306;
			return false;
		}
		p5 = 0;
		return true;
	}

	public bool _0024Jbe(out int p1)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null)
		{
			p1 = 14301;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId) == null)
		{
			p1 = -111;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024kbe(int p1, out int p2)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			p2 = 14301;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId) == null)
		{
			p2 = -111;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint != null)
		{
			p2 = 14309;
			return false;
		}
		if (xiyouGameInfo.Level >= xiyouGameInfo.MapInfo.WayPointGroupConfIdList.Count)
		{
			p2 = 14305;
			return false;
		}
		if (p1 < 0 || p1 >= xiyouGameInfo.MapInfo.WayPointGroupConfIdList.get_Item(xiyouGameInfo.Level).Count)
		{
			p2 = 14305;
			return false;
		}
		if (xiyouGameInfo.Level > 0 && xiyouGameInfo.SelectedWayPointIdxList.Count != 0)
		{
			int p3 = xiyouGameInfo.SelectedWayPointIdxList.get_Item(xiyouGameInfo.SelectedWayPointIdxList.Count - 1);
			int item = _0024GRc(p3, p1);
			if (!xiyouGameInfo.MapInfo.LinkInfoList.get_Item(xiyouGameInfo.Level - 1).Contains(item))
			{
				p2 = 14314;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public bool _0024Kbe(int p1, List<int> p2, out int p3)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			p3 = 14301;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint == null || xiyouGameInfo.CurWayPoint.EventInfo == null || xiyouGameInfo.CurWayPoint.EventInfo.EventType != XiyouEventType.XiyouEventType_Shop)
		{
			p3 = 14312;
			return false;
		}
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId);
		if (configDataXiyouGameInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (!(xiyouGameInfo.CurWayPoint.EventInfo is XiyouShopEventInfo xiyouShopEventInfo))
		{
			p3 = 14312;
			return false;
		}
		XiyouShopEventInfo.ShopItem shopItem = xiyouShopEventInfo.ShopItems.Find((XiyouShopEventInfo.ShopItem shopItem2) => shopItem2.Id == p1);
		if (shopItem == null)
		{
			p3 = 14313;
			return false;
		}
		if (xiyouGameInfo.Gold < shopItem.Price)
		{
			p3 = 14315;
			return false;
		}
		if (shopItem.BuyTimes >= shopItem.BuyTimesMax)
		{
			p3 = 14319;
			return false;
		}
		ConfigDataXiyouShopItemInfo configDataXiyouShopItemInfo = ConfigDataLoader.Instance.GetConfigDataXiyouShopItemInfo(p1);
		switch (configDataXiyouShopItemInfo.Type)
		{
		case XiyouShopItemType.XiyouShopItemType_RemoveCard:
		{
			if (p2.Count <= 0 || p2.Count > configDataXiyouShopItemInfo.P2)
			{
				p3 = -33;
				return false;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (int item in p2)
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
				if (xiyouGameInfo.CardGroupInfo._0024wmb(item2.Key) < item2.Value)
				{
					p3 = 14316;
					return false;
				}
			}
			break;
		}
		case XiyouShopItemType.XiyouShopItemType_CustomizeCard:
			if (xiyouGameInfo.CardShopInfo.CustomizeCardTimes >= configDataXiyouGameInfo.CanCustomizeCardCount + _0024YGe())
			{
				p3 = 14319;
				return false;
			}
			if (p2.Count <= 0 || p2.Count > configDataXiyouShopItemInfo.P2)
			{
				p3 = -33;
				return false;
			}
			foreach (int item3 in p2)
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item3);
				if (configDataSouShenCardInfo == null)
				{
					p3 = -111;
					return false;
				}
				if (configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character && xiyouGameInfo.CardGroupInfo._0024Umb(item3))
				{
					p3 = 14317;
					return false;
				}
			}
			break;
		}
		p3 = 0;
		return true;
	}

	public bool _0024lbe(List<XiyouGetRewardReqParam> p1, out int p2)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			p2 = 14301;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint == null || xiyouGameInfo.CurWayPoint.EventInfo == null || xiyouGameInfo.CurWayPoint.EventInfo.EventType != XiyouEventType.XiyouEventType_Reward)
		{
			p2 = 14312;
			return false;
		}
		ConfigDataXiyouRewardEventInfo configDataXiyouRewardEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRewardEventInfo(xiyouGameInfo.CurWayPoint.EventInfo.EventId);
		if (configDataXiyouRewardEventInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (!(xiyouGameInfo.CurWayPoint.EventInfo is XiyouRewardEventInfo xiyouRewardEventInfo))
		{
			p2 = 14312;
			return false;
		}
		if (p1.Count == 0)
		{
			p2 = 14305;
			return false;
		}
		if (p1.Count > 1 && !configDataXiyouRewardEventInfo.CanGetAll)
		{
			p2 = 14305;
			return false;
		}
		List<XiyouRewardEventInfo.RewardItem> rewardItems = xiyouRewardEventInfo.RewardItems;
		if (p1.Count > rewardItems.Count)
		{
			p2 = 14305;
			return false;
		}
		if ((from xiyouGetRewardReqParam in p1
			group xiyouGetRewardReqParam by xiyouGetRewardReqParam.Index).Any((IGrouping<int, XiyouGetRewardReqParam> source) => source.Count() > 1))
		{
			p2 = 14305;
			return false;
		}
		foreach (XiyouGetRewardReqParam item in p1)
		{
			if (item.Index < 0 || item.Index >= rewardItems.Count)
			{
				p2 = 14305;
				return false;
			}
			XiyouRewardEventInfo.RewardItem rewardItem = rewardItems.get_Item(item.Index);
			if (!rewardItem.IsSelect && rewardItem.Type == XiyouRewardType.XiyouRewardType_RelicChest && (item.SubIndex < 0 || item.SubIndex >= rewardItem.Relics.Count))
			{
				p2 = 14305;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public bool _0024Lbe(int p1, List<int> p2, out int p3)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			p3 = 14301;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint == null || xiyouGameInfo.CurWayPoint.EventInfo == null)
		{
			p3 = 14305;
			return false;
		}
		switch (xiyouGameInfo.CurWayPoint.EventInfo.EventType)
		{
		case XiyouEventType.XiyouEventType_Choose:
		{
			if (!(xiyouGameInfo.CurWayPoint.EventInfo is XiyouChooseEventInfo xiyouChooseEventInfo))
			{
				p3 = 14312;
				return false;
			}
			ConfigDataXiyouChooseEventInfo configDataXiyouChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(xiyouChooseEventInfo.EventId);
			if (configDataXiyouChooseEventInfo == null)
			{
				p3 = 14312;
				return false;
			}
			if (p1 < 0 || p1 >= configDataXiyouChooseEventInfo.XiyouEffectList.Count)
			{
				p3 = 14305;
				return false;
			}
			ConfigDataXiyouChooseEffectInfo configDataXiyouChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEffectInfo(configDataXiyouChooseEventInfo.XiyouEffectList.get_Item(p1));
			if (configDataXiyouChooseEffectInfo == null)
			{
				p3 = -111;
				return false;
			}
			if (!_0024FRc(configDataXiyouChooseEffectInfo.ConditionList))
			{
				p3 = 14321;
				return false;
			}
			if (!_0024gRc(configDataXiyouChooseEffectInfo, p1, p2, out p3))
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
				p3 = 14312;
				return false;
			}
			if (xiyouBattleEventInfo.State != XiyouBattleEventInfo.EventState.BattleFinish)
			{
				p3 = 14320;
				return false;
			}
			break;
		default:
			p3 = 14305;
			return false;
		case XiyouEventType.XiyouEventType_Shop:
		case XiyouEventType.XiyouEventType_Reward:
			break;
		}
		p3 = 0;
		return true;
	}

	public bool _0024mbe(int p1, out int p2)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			p2 = 14301;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(p1) == null)
		{
			p2 = 14300;
			return false;
		}
		if (xiyouGameInfo.CardShopInfo.OpenedPackInfo != null)
		{
			p2 = 14311;
			return false;
		}
		switch (_0024cRc(p1))
		{
		case XiyouOpenPackCostType.Invalid:
			p2 = 14303;
			return false;
		case XiyouOpenPackCostType.PackCoin:
			if (!_0024obe(xiyouGameInfo.GameConfId).Contains(p1))
			{
				p2 = 14302;
				return false;
			}
			break;
		}
		p2 = 0;
		return true;
	}

	public bool _0024Mbe(List<int> p1, out int p2)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			p2 = 14301;
			return false;
		}
		XiyouCardShopInfo cardShopInfo = xiyouGameInfo.CardShopInfo;
		if (cardShopInfo.OpenedPackInfo == null)
		{
			p2 = 14304;
			return false;
		}
		if (p1.Distinct().Count() != Enumerable.Count(p1))
		{
			p2 = 14305;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(cardShopInfo.OpenedPackInfo.PackId) == null)
		{
			p2 = 3101;
			return false;
		}
		if (p1.Count > cardShopInfo.OpenedPackInfo.SelectCount)
		{
			p2 = 14305;
			return false;
		}
		foreach (int item in p1)
		{
			if (item < 0 || item > cardShopInfo.OpenedPackInfo.PackCards.Count)
			{
				p2 = 14305;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public XiyouGameInfo _0024nbe()
	{
		return _0024trb._0024umE();
	}

	public XiyouGlobalInfo _0024Nbe(int p1)
	{
		return _0024trb._0024UmE(p1);
	}

	public int _0024Wrc()
	{
		return ConfigDataXiyouConstInfo.ConstValue.GameConfID;
	}

	public IEnumerable<int> _0024obe(int p1)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null)
		{
			yield break;
		}
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId);
		foreach (int canBuyPackId in configDataXiyouGameInfo.CanBuyPackIdList)
		{
			yield return canBuyPackId;
		}
		XiyouGlobalInfo xiyouGlobalInfo = _0024trb._0024UmE(p1);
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
		foreach (int item in m_lbGame._0024Ssc())
		{
			yield return item;
		}
	}

	public IEnumerable<int> _0024Obe(int p1)
	{
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(p1);
		foreach (int initMonsterRefinerId in configDataXiyouGameInfo.InitMonsterRefinerIdList)
		{
			yield return initMonsterRefinerId;
		}
		XiyouGlobalInfo xiyouGlobalInfo = _0024trb._0024UmE(p1);
		if (xiyouGlobalInfo == null)
		{
			yield break;
		}
		foreach (int unlockedInitMonsterRefinerId in xiyouGlobalInfo.UnlockedInitMonsterRefinerIds)
		{
			yield return unlockedInitMonsterRefinerId;
		}
	}

	public IEnumerable<int> _0024pbe(int p1)
	{
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(p1);
		foreach (int initRelicId in configDataXiyouGameInfo.InitRelicIdList)
		{
			yield return initRelicId;
		}
		XiyouGlobalInfo xiyouGlobalInfo = _0024trb._0024UmE(p1);
		if (xiyouGlobalInfo == null)
		{
			yield break;
		}
		foreach (int unlockedInitRelicId in xiyouGlobalInfo.UnlockedInitRelicIds)
		{
			yield return unlockedInitRelicId;
		}
	}

	public bool _0024sGe(int p1, out int p2)
	{
		p2 = 0;
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null)
		{
			p2 = 14301;
			return false;
		}
		if (!xiyouGameInfo.IsFinish)
		{
			p2 = 14310;
			return false;
		}
		if (xiyouGameInfo.GameRecordSaved)
		{
			p2 = 14553;
			return false;
		}
		if (p1 != 0 && _0024trb._0024LME(p1) == null)
		{
			p2 = 14554;
			return false;
		}
		if (p1 == 0 && _0024trb._0024lME().Count() >= ConfigDataXiyouConstInfo.ConstValue.GameRecordMax)
		{
			p2 = 14550;
			return false;
		}
		return true;
	}

	public bool _0024SGe(int p1, out int p2)
	{
		p2 = 0;
		if (_0024trb._0024LME(p1) == null)
		{
			p2 = 14551;
			return false;
		}
		return true;
	}

	public IEnumerable<XiyouGameRecordInfo> _0024tGe()
	{
		return _0024trb._0024lME();
	}

	public XiyouGameRecordInfo _0024TGe(int p1)
	{
		return _0024trb._0024LME(p1);
	}

	public void _0024nRe(int p1)
	{
		_0024OrB("[xiyou] AddGold count={0} curCount={1}", p1, _0024ZRe());
		_0024trb._0024eME(p1);
		if (p1 >= 0)
		{
			return;
		}
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo != null)
		{
			ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
			if (configDataXiyouDifficultyEffectInfo != null)
			{
				m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.XiyouUseGold, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, -p1));
			}
		}
	}

	protected void _0024xrc(XiyouGameInfo p1)
	{
		_0024trb._0024xmE(p1);
		_0024wrc();
	}

	protected void _0024Xrc()
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		int num = 0;
		ConfigDataXiyouGameInfo configDataXiyouGameInfo = ConfigDataLoader.Instance.GetConfigDataXiyouGameInfo(xiyouGameInfo.GameConfId);
		if (configDataXiyouGameInfo.CompleteFacultyPoint.Count >= xiyouGameInfo.Level && xiyouGameInfo.Level > 0)
		{
			num = configDataXiyouGameInfo.CompleteFacultyPoint.get_Item(xiyouGameInfo.Level - 1);
			m_compBasicCtxBase._0024gJD(CurrencyType.CurrencyType_XiyouFacultyPoint, num, GameFunctionType.GameFunctionType_Xiyou);
		}
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		if (xiyouGameInfo.IsFinish)
		{
			_0024trb._0024vmE(xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level);
			_0024nRc();
		}
		int num2 = 0;
		int num3 = 0;
		if (xiyouGameInfo.CardGroupInfo != null)
		{
			num2 = xiyouGameInfo.MonsterRefinerId;
			num3 = xiyouGameInfo.CardGroupInfo._0024Omb();
		}
		int num4 = (int)((double)xiyouGameInfo.MosterRefinerCurHp * 10000.0 / (double)xiyouGameInfo.MosterRefinerHpMax);
		HashSet<int> hashSet = new HashSet<int>();
		int num5 = 0;
		foreach (XiyouRelicInfo relicInfo in xiyouGameInfo.RelicInfos)
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = relicInfo._0024XNb();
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
		objectGameEvent._0024iHb(0, xiyouGameInfo.GameConfId);
		objectGameEvent._0024iHb(1, configDataXiyouDifficultyEffectInfo.Level);
		objectGameEvent._0024iHb(2, num2);
		objectGameEvent._0024iHb(3, num4);
		objectGameEvent._0024iHb(4, hashSet);
		objectGameEvent._0024iHb(5, num3);
		objectGameEvent._0024iHb(6, num5);
		objectGameEvent._0024iHb(7, dictionary);
		objectGameEvent._0024iHb(8, xiyouGameInfo.IsFinish);
		objectGameEvent._0024iHb(9, num6);
		m_compPipeBase._0024StD(objectGameEvent);
		m_operateLog.OutputXiyouLingYang(xiyouGameInfo, 2, null, 0, num);
		_0024trb._0024xmE(null);
		if (m_lbGame != null)
		{
			_0024ORe(m_lbGame);
		}
	}

	protected void _0024yrc(XiyouWayPointInfo p1)
	{
		_0024trb._0024ymE(p1);
		_0024JRc(new XiyouEventSelectWayPoint());
	}

	protected void _0024Yrc(int p1, List<int> p2)
	{
		XiyouShopEventInfo.ShopItem shopItem = (_0024trb._0024umE().CurWayPoint.EventInfo as XiyouShopEventInfo).ShopItems.Find((XiyouShopEventInfo.ShopItem shopItem2) => shopItem2.Id == p1);
		_0024nRe(-shopItem.Price);
		ConfigDataXiyouShopItemInfo configDataXiyouShopItemInfo = ConfigDataLoader.Instance.GetConfigDataXiyouShopItemInfo(p1);
		switch (configDataXiyouShopItemInfo.Type)
		{
		case XiyouShopItemType.XiyouShopItemType_CardPack:
			_0024dRc(configDataXiyouShopItemInfo.P1, 1);
			break;
		case XiyouShopItemType.XiyouShopItemType_Relic:
			_0024IRc(shopItem.Relic);
			break;
		case XiyouShopItemType.XiyouShopItemType_CustomizeCard:
			foreach (int item in p2)
			{
				_0024DRc(item);
			}
			_0024trb._0024DME();
			break;
		case XiyouShopItemType.XiyouShopItemType_RemoveCard:
			foreach (int item2 in p2)
			{
				_0024eRc(item2);
			}
			break;
		}
		_0024trb._0024EME(p1);
	}

	protected void _0024zrc(List<XiyouGetRewardReqParam> p1)
	{
		List<XiyouRewardEventInfo.RewardItem> rewardItems = (_0024trb._0024umE().CurWayPoint.EventInfo as XiyouRewardEventInfo).RewardItems;
		foreach (XiyouGetRewardReqParam item in p1)
		{
			XiyouRewardEventInfo.RewardItem rewardItem = rewardItems.get_Item(item.Index);
			if (rewardItem.IsSelect)
			{
				continue;
			}
			switch (rewardItem.Type)
			{
			case XiyouRewardType.XiyouRewardType_Gold:
				_0024nRe(rewardItem.Count);
				break;
			case XiyouRewardType.XiyouRewardType_CardPack:
				_0024dRc(rewardItem.Id, rewardItem.Count);
				break;
			case XiyouRewardType.XiyouRewardType_Relic:
				if (rewardItem.Relics.Count != 0)
				{
					_0024IRc(rewardItem.Relics.get_Item(0));
				}
				break;
			case XiyouRewardType.XiyouRewardType_RelicChest:
				_0024IRc(rewardItem.Relics.get_Item(item.SubIndex));
				break;
			case XiyouRewardType.XiyouRewardType_PackCoin:
				_0024CRc(rewardItem.Count);
				break;
			}
		}
		_0024trb._0024fME(p1);
	}

	protected void _0024Zrc(int p1, List<int> p2, XiyouEventInfo p3)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		XiyouEventInfo eventInfo = xiyouGameInfo.CurWayPoint.EventInfo;
		if (eventInfo.EventType == XiyouEventType.XiyouEventType_Choose)
		{
			_0024bRc(p1, p2, eventInfo as XiyouChooseEventInfo);
		}
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.XiyouCompleteEvent, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, eventInfo.EventId));
		m_operateLog.OutputXiyouLingYang(xiyouGameInfo, 3, null, p1);
		if (p3 == null)
		{
			m_operateLog.OutputXiyouLingYang(xiyouGameInfo, 4);
		}
		_0024BRc(p3);
	}

	protected void _0024aRc(XiyouOpenedCardPackInfo p1)
	{
		_0024trb._0024AME(p1);
		switch (_0024cRc(p1.PackId))
		{
		case XiyouOpenPackCostType.Pack:
			_0024dRc(p1.PackId, -1);
			break;
		case XiyouOpenPackCostType.PackCoin:
		{
			ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(p1.PackId);
			_0024CRc(-configDataXiyouCardPackInfo.PackShopCoinCount);
			break;
		}
		}
		_0024JRc(new XiyouEventOpenCardPackage());
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.XiyouOpenCardPackage, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, p1.PackId));
	}

	protected void _0024ARc(List<int> p1)
	{
		List<int> list = new List<int>();
		XiyouOpenedCardPackInfo openedPackInfo = _0024trb._0024umE().CardShopInfo.OpenedPackInfo;
		foreach (int item in p1)
		{
			_0024DRc(openedPackInfo.PackCards.get_Item(item));
			list.Add(openedPackInfo.PackCards.get_Item(item));
		}
		_0024trb._0024AME(null);
		XiyouGameInfo p2 = _0024trb._0024umE();
		m_operateLog.OutputXiyouLingYang(p2, 5, list);
	}

	protected void _0024bRc(int p1, List<int> p2, XiyouChooseEventInfo p3)
	{
		ConfigDataXiyouChooseEventInfo configDataXiyouChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEventInfo(p3.EventId);
		ConfigDataXiyouChooseEffectInfo configDataXiyouChooseEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouChooseEffectInfo(configDataXiyouChooseEventInfo.XiyouEffectList.get_Item(p1));
		int i;
		for (i = 0; i < configDataXiyouChooseEffectInfo.EffectList.Count; i++)
		{
			XiyouChooseEffectItemInfo xiyouChooseEffectItemInfo = configDataXiyouChooseEffectInfo.EffectList.get_Item(i);
			switch (xiyouChooseEffectItemInfo.Type)
			{
			case XiyouChooseEffectType.XiyouChooseEffectType_TriggerEffect:
			{
				XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo2 = p3.EffectExtraInfos.Find((XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo3) => effectExtraInfo3.Index == p1 && effectExtraInfo3.EffectIndex == i);
				if (effectExtraInfo2 != null)
				{
					p2.AddRange(effectExtraInfo2.IntParams);
				}
				_0024zRe(xiyouChooseEffectItemInfo.P1, p2);
				break;
			}
			case XiyouChooseEffectType.XiyouChooseEffectType_UpgradeMonsterRefinerSkill:
			{
				int monsterRefinerId = _0024trb._0024umE().MonsterRefinerId;
				ConfigDataXiyouMonsterRefinerInfo configDataXiyouMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataXiyouMonsterRefinerInfo(monsterRefinerId);
				_0024trb._0024HME(configDataXiyouMonsterRefinerInfo.ReplaceMonsterRefinerList.get_Item(p1));
				break;
			}
			case XiyouChooseEffectType.XiyouChooseEffectType_DropRelic:
			{
				XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo = p3.EffectExtraInfos.Find((XiyouChooseEventInfo.EffectExtraInfo effectExtraInfo3) => effectExtraInfo3.Index == p1 && effectExtraInfo3.EffectIndex == i);
				if (effectExtraInfo != null)
				{
					_0024IRc(effectExtraInfo.Relic);
				}
				break;
			}
			}
		}
	}

	protected void _0024BRc(XiyouEventInfo p1)
	{
		if (p1 == null)
		{
			_0024trb._0024YmE();
		}
		else
		{
			_0024trb._0024zmE(p1);
		}
	}

	protected XiyouOpenPackCostType _0024cRc(int p1)
	{
		ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(p1);
		XiyouCardShopInfo cardShopInfo = _0024trb._0024umE().CardShopInfo;
		if (cardShopInfo.PackId2Count.TryGetValue(p1, out var value) && value > 0)
		{
			return XiyouOpenPackCostType.Pack;
		}
		if (cardShopInfo.PackCoinCount < configDataXiyouCardPackInfo.PackShopCoinCount)
		{
			return XiyouOpenPackCostType.Invalid;
		}
		return XiyouOpenPackCostType.PackCoin;
	}

	protected void _0024CRc(int p1)
	{
		_0024OrB("[xiyou] AddPackCoin count={0} curCount={1}", p1, _0024ase());
		_0024trb._0024BME(p1);
	}

	protected void _0024dRc(int p1, int p2)
	{
		_0024OrB("[xiyou] AddCardPack count={0} count={1} curCount={2}", p1, p2, _0024rRc(p1));
		_0024trb._0024cME(p1, p2);
	}

	protected void _0024DRc(int p1)
	{
		_0024OrB($"[xiyou] AddCard cardId={p1}");
		_0024trb._0024CME(p1);
	}

	protected void _0024eRc(int p1)
	{
		_0024OrB($"[xiyou] RemoveCard cardId={p1}");
		_0024trb._0024dME(p1);
	}

	protected bool _0024ERc(int p1, int p2, int p3)
	{
		return p1 switch
		{
			0 => p2 >= p3, 
			1 => p2 > p3, 
			2 => p2 <= p3, 
			3 => p2 < p3, 
			4 => p2 == p3, 
			_ => false, 
		};
	}

	protected bool _0024fRc(XiyouConditionInfo p1)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		switch (p1.Type)
		{
		case XiyouConditionType.XiyouConditionType_Gold:
		{
			int p3 = xiyouGameInfo?.Gold ?? 0;
			return _0024ERc(p1.P1, p3, p1.P2);
		}
		case XiyouConditionType.XiyouConditionType_MonsterRefinerHp:
		{
			int p2 = xiyouGameInfo?.MosterRefinerCurHp ?? 0;
			return _0024ERc(p1.P1, p2, p1.P2);
		}
		case XiyouConditionType.XiyouConditionType_OwnCard:
		{
			bool flag2 = p1.P1 == 1;
			return (xiyouGameInfo?.CardGroupInfo._0024Umb(p1.P2) ?? false) == flag2;
		}
		case XiyouConditionType.XiyouConditionType_OwnRelic:
		{
			bool flag = p1.P1 == 1;
			return (xiyouGameInfo?.RelicInfos.Exists((XiyouRelicInfo xiyouRelicInfo) => xiyouRelicInfo.m_id == p1.P2) ?? false) == flag;
		}
		default:
			return true;
		}
	}

	protected bool _0024FRc(List<XiyouConditionInfo> p1)
	{
		if (p1 == null)
		{
			return true;
		}
		foreach (XiyouConditionInfo item in p1)
		{
			if (!_0024fRc(item))
			{
				return false;
			}
		}
		return true;
	}

	protected bool _0024gRc(ConfigDataXiyouChooseEffectInfo p1, int p2, List<int> p3, out int p4)
	{
		foreach (XiyouChooseEffectItemInfo effect in p1.EffectList)
		{
			switch (effect.Type)
			{
			case XiyouChooseEffectType.XiyouChooseEffectType_UpgradeMonsterRefinerSkill:
			{
				ConfigDataXiyouMonsterRefinerInfo configDataXiyouMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataXiyouMonsterRefinerInfo(_0024trb._0024umE().MonsterRefinerId);
				if (p2 < 0 || p2 >= configDataXiyouMonsterRefinerInfo.ReplaceMonsterRefinerList.Count)
				{
					p4 = 14305;
					return false;
				}
				break;
			}
			case XiyouChooseEffectType.XiyouChooseEffectType_TriggerEffect:
				if (!_0024QRc(effect.P1, out p4, p3))
				{
					return false;
				}
				break;
			}
		}
		p4 = 0;
		return true;
	}

	protected int _0024GRc(int p1, int p2)
	{
		return (p1 << 16) + p2;
	}

	protected void _0024hRc(int p1, out int p2, out int p3)
	{
		p2 = p1 >> 16;
		p3 = p1 & 0xFFFF;
	}

	protected Dictionary<int, int> _0024HRc()
	{
		XiyouGameInfo xiyouGameInfo = _0024nbe();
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

	protected XiyouRelicInfo _0024iRc(ulong p1)
	{
		return _0024nbe()?.RelicInfos.Find((XiyouRelicInfo xiyouRelicInfo) => xiyouRelicInfo.m_insId == p1);
	}

	protected void _0024IRc(XiyouRelicInfo p1)
	{
		if (p1 == null || m_lbGame == null)
		{
			return;
		}
		if (_0024HRc().TryGetValue(p1.m_id, out var value))
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(p1.m_id);
			if (configDataXiyouRelicsInfo.StackLimit > 0 && value >= configDataXiyouRelicsInfo.StackLimit)
			{
				_0024qrB($"GamePlayerCompXiyouBase.AddNewRelic id:{p1.m_id} insId{p1.m_insId} already StackLimit");
				return;
			}
		}
		m_lbGame._0024Osc(p1);
		_0024trb._0024IME(p1);
		_0024orB($"GamePlayerCompXiyouBase.AddRelic id:{p1.m_id} insId{p1.m_insId}");
	}

	protected void _0024jRc(ulong p1)
	{
		if (m_lbGame != null)
		{
			LBXiyouRelic lBXiyouRelic = m_lbGame._0024psc(p1);
			if (lBXiyouRelic != null)
			{
				_0024trb._0024jME(p1);
				_0024orB($"GamePlayerCompXiyouBase.RemoveRelic id:{lBXiyouRelic._0024dsc()} insId:{lBXiyouRelic._0024Dsc()}");
			}
		}
	}

	public void _0024NRe(XiyouRelicInfo p1)
	{
		_0024trb._0024iME(p1);
	}

	public void _0024oRe(IEventListener<XiyouEvent> p1)
	{
		m_eventPipe._0024jHb(p1);
	}

	public void _0024ORe(IEventListener<XiyouEvent> p1)
	{
		m_eventPipe._0024JHb(p1);
	}

	protected void _0024JRc(XiyouEvent p1)
	{
		m_eventPipe._0024kHb(p1);
	}

	public bool _0024rGe(int p1, out int p2)
	{
		p2 = 0;
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			p2 = 14301;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint == null || xiyouGameInfo.CurWayPoint.EventInfo == null)
		{
			p2 = 14312;
			return false;
		}
		if (!(xiyouGameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo))
		{
			p2 = 14312;
			return false;
		}
		if (xiyouBattleEventInfo.State >= XiyouBattleEventInfo.EventState.BattleFinish)
		{
			p2 = 14322;
			return false;
		}
		if (xiyouBattleEventInfo.EventId != p1)
		{
			p2 = 14325;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024kRc(int p1)
	{
		ConfigDataXiyouEventInfo configDataXiyouEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouEventInfo(p1);
		ConfigDataXiyouBattleEventInfo configDataXiyouBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(p1);
		BattleType battleType = BattleType.BattleType_XiyouStory;
		if (configDataXiyouEventInfo.Type == XiyouEventType.XiyouEventType_BossBattle)
		{
			battleType = BattleType.BattleType_XiyouStoryBoss;
		}
		m_compBattleBase._0024LKd(battleType, configDataXiyouBattleEventInfo.BattleSceneId, p1);
		_0024OrB("[Xiyou] WayPoint Battle Start, battleType:{0} battleScene:{1} eventId:{2}", battleType, _0024KRc(), _0024lRc());
		BattleType p2 = BattleType.BattleType_SouShenBoss;
		if (configDataXiyouEventInfo.Type == XiyouEventType.XiyouEventType_NormalBattle)
		{
			p2 = BattleType.BattleType_SouShenNormal;
		}
		else if (configDataXiyouEventInfo.Type == XiyouEventType.XiyouEventType_EliteBattle)
		{
			p2 = BattleType.BattleType_SouShenMonsterRefiner;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("battlesceneid", (object)configDataXiyouBattleEventInfo.BattleSceneId);
		m_operateLog.OutputSouShenDiTuFight(1, p2, 3, 1, 0, null, null, JsonConvert.SerializeObject(dictionary));
	}

	protected int _0024KRc()
	{
		return m_compBattleBase._0024KKd(0);
	}

	protected int _0024lRc()
	{
		return m_compBattleBase._0024KKd(1);
	}

	protected XiyouEventType _0024LRc()
	{
		int p = _0024lRc();
		return ConfigDataLoader.Instance.GetConfigDataXiyouEventInfo(p)?.Type ?? XiyouEventType.XiyouEventType_None;
	}

	protected int _0024mRc()
	{
		int p = _0024lRc();
		ConfigDataXiyouBattleEventInfo configDataXiyouBattleEventInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(p);
		if (configDataXiyouBattleEventInfo == null || configDataXiyouBattleEventInfo.NPCInfoId <= 0)
		{
			return 0;
		}
		return configDataXiyouBattleEventInfo.NPCInfoId;
	}

	public bool _0024RGe(BattleRecord p1, out int p2)
	{
		p2 = 0;
		if (p1 == null)
		{
			p2 = -33;
			return false;
		}
		if (_0024oRc() != p1.m_battleSceneId)
		{
			p2 = 1042;
			return false;
		}
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null || xiyouGameInfo.IsFinish)
		{
			p2 = 14301;
			return false;
		}
		if (xiyouGameInfo.CurWayPoint == null || xiyouGameInfo.CurWayPoint.EventInfo == null)
		{
			p2 = 14312;
			return false;
		}
		if (!(xiyouGameInfo.CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo))
		{
			p2 = 14312;
			return false;
		}
		if (xiyouBattleEventInfo.State >= XiyouBattleEventInfo.EventState.BattleFinish)
		{
			p2 = 14322;
			return false;
		}
		int num = _0024lRc();
		if (xiyouBattleEventInfo.EventId != num)
		{
			p2 = 14325;
			return false;
		}
		BattleType battleType = BattleType.BattleType_XiyouStory;
		if (xiyouBattleEventInfo.EventType == XiyouEventType.XiyouEventType_BossBattle)
		{
			battleType = BattleType.BattleType_XiyouStoryBoss;
		}
		BattleType battleType2 = m_compBattleBase._0024kKd();
		if (battleType != battleType2)
		{
			p2 = 1041;
			return false;
		}
		return true;
	}

	protected void _0024MRc(XiyouWayPointBattleResultInfo p1, BattleRecord p2, BattleStatisticsInfo p3)
	{
		if (p1.IsWin)
		{
			_0024OrB($"WayPointBattleFinishBase curHp={p1.MosterRefinerCurHp}");
			_0024trb._0024FME(p1.MosterRefinerCurHp);
		}
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameInfo.DifficultyConfId);
		_0024JRc(new XiyouEventBattleWin());
		BattleType battleType = m_compBattleBase._0024kKd();
		BattleResultXiyouExtraInfo p4 = new BattleResultXiyouExtraInfo
		{
			GameConfId = xiyouGameInfo.GameConfId,
			DifficultyLevel = configDataXiyouDifficultyEffectInfo.Level
		};
		m_compBattleBase._0024Eld(battleType, p2, p3, p4);
		int num = _0024lRc();
		_0024OrB("[Xiyou] WayPoint Battle Finish, battleType:{0} battleScene:{1} eventId:{2}", battleType, _0024KRc(), num);
		int p5 = p3?.BattleTurnCount ?? int.MaxValue;
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.XiyouFinishBattle, xiyouGameInfo.GameConfId, configDataXiyouDifficultyEffectInfo.Level, p5, num));
	}

	protected void _0024nRc()
	{
		XiyouBossInfo xiyouBossInfo = _0024trb._0024oME();
		if (xiyouBossInfo != null && !xiyouBossInfo._0024VNb() && _0024sGe(0, out var _))
		{
			XiyouGameRecordInfo p2 = _0024trb._0024umE()._0024SNb();
			_0024trb._0024aME();
			_0024trb._0024mME(p2);
			_0024trb._0024OME(m_compBasicCtxBase._0024PUd());
		}
	}

	public bool _0024uGe()
	{
		XiyouBossInfo xiyouBossInfo = _0024trb._0024oME();
		if (xiyouBossInfo == null || xiyouBossInfo.UnlockTime == DateTime.MinValue)
		{
			return false;
		}
		return true;
	}

	public bool _0024UGe(int p1)
	{
		if (!_0024uGe())
		{
			return false;
		}
		XiyouBossInfo xiyouBossInfo = _0024trb._0024oME();
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024wNb(p1);
		if (xiyouBossBattleInfo == null)
		{
			return false;
		}
		int num = xiyouBossBattleInfo._0024vNb();
		if (num > 0)
		{
			DateTime dateTime = xiyouBossInfo.UnlockTime.AddDays(num);
			if (m_compBasicCtxBase._0024PUd() < dateTime)
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<XiyouBossBattleInfo> _0024vGe()
	{
		XiyouBossInfo xiyouBossInfo = _0024trb._0024oME();
		if (xiyouBossInfo == null)
		{
			yield break;
		}
		foreach (XiyouBossBattleInfo value in xiyouBossInfo.BossBattleInfos.Values)
		{
			yield return value;
		}
	}

	public bool _0024VGe(int p1, int p2, out int p3)
	{
		p3 = 0;
		XiyouBossInfo xiyouBossInfo = _0024trb._0024oME();
		if (xiyouBossInfo == null || !xiyouBossInfo._0024VNb())
		{
			p3 = 14560;
			return false;
		}
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024wNb(p2);
		if (xiyouBossBattleInfo == null)
		{
			p3 = 14561;
			return false;
		}
		int num = xiyouBossBattleInfo._0024vNb();
		if (num > 0)
		{
			DateTime dateTime = xiyouBossInfo.UnlockTime.AddDays(num);
			if (m_compBasicCtxBase._0024PUd() < dateTime)
			{
				p3 = 14561;
				return false;
			}
		}
		XiyouGameRecordInfo xiyouGameRecordInfo = _0024trb._0024LME(p1);
		if (xiyouGameRecordInfo == null || !xiyouGameRecordInfo._0024uNb())
		{
			p3 = 14552;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p3 = 8946;
			return false;
		}
		return true;
	}

	protected void _0024NRc(int p1, int p2)
	{
		XiyouBossInfo xiyouBossInfo = _0024trb._0024oME();
		if (xiyouBossInfo == null)
		{
			return;
		}
		XiyouBossBattleInfo xiyouBossBattleInfo = xiyouBossInfo._0024wNb(p2);
		if (xiyouBossBattleInfo != null)
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = _0024trb._0024LME(p1);
			if (xiyouGameRecordInfo != null)
			{
				ConfigDataXiyouBossChallengeInfo bossConf = xiyouBossBattleInfo.BossConf;
				m_compBattleBase._0024LKd(BattleType.BattleType_XiyouBoss, bossConf.BattleSceneId, p2, p1);
				_0024OrB("[Xiyou] Boss Battle Start, battleScene:{0} bossId:{1} gameRecordId:{2}", _0024oRc(), p2, _0024PRc());
				BattleType p3 = BattleType.BattleType_SouShenBoss;
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				dictionary.set_Item("bossid", p2);
				dictionary.set_Item("difficult", ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(xiyouGameRecordInfo.DifficultyConfId)?.Level ?? 0);
				dictionary.set_Item("score", 0);
				m_operateLog.OutputSouShenDiTuFight(1, p3, 4, 1, 0, null, null, JsonConvert.SerializeObject(dictionary));
			}
		}
	}

	protected int _0024oRc()
	{
		return m_compBattleBase._0024KKd(0);
	}

	protected int _0024ORc()
	{
		return m_compBattleBase._0024KKd(1);
	}

	protected int _0024pRc()
	{
		return m_compBattleBase._0024KKd(2);
	}

	protected XiyouGameRecordInfo _0024PRc()
	{
		int p = _0024pRc();
		return _0024trb._0024LME(p);
	}

	public bool _0024wGe(BattleRecord p1, out int p2)
	{
		p2 = 0;
		if (p1 == null)
		{
			p2 = -33;
			return false;
		}
		if (_0024oRc() != p1.m_battleSceneId)
		{
			p2 = 1042;
			return false;
		}
		if (m_compBattleBase._0024kKd() != BattleType.BattleType_XiyouBoss)
		{
			p2 = 1041;
			return false;
		}
		XiyouBossInfo xiyouBossInfo = _0024trb._0024oME();
		if (xiyouBossInfo == null)
		{
			p2 = 14563;
			return false;
		}
		if (xiyouBossInfo._0024wNb(_0024ORc()) == null)
		{
			p2 = 14563;
			return false;
		}
		return true;
	}

	protected void _0024qRc(XiyouBossBattleResultInfo p1, BattleRecord p2, BattleStatisticsInfo p3)
	{
		int num = _0024ORc();
		_0024trb._0024pME(num, p1.BattleDamage);
		if (p1.AchievementIds != null)
		{
			foreach (int achievementId in p1.AchievementIds)
			{
				m_compBattleBase._0024YKd(achievementId);
			}
		}
		BattleType p4 = m_compBattleBase._0024kKd();
		m_compBattleBase._0024Eld(p4, p2, p3);
		GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.XiyouBossBattleFinish, num, p1.BattleDamage);
		m_compPipeBase._0024StD(p5);
		_0024OrB("[Xiyou] Boss Battle Finish, battleScene:{0} bossId:{1} gameRecordId:{2}", _0024oRc(), num, _0024PRc());
	}

	public int _0024WGe(int p1)
	{
		XiyouBossInfo xiyouBossInfo = _0024trb._0024oME();
		if (xiyouBossInfo == null)
		{
			return 0;
		}
		return xiyouBossInfo._0024wNb(p1)?.DamageMax ?? 0;
	}

	public IEnumerable<BattleType> _0024Rld()
	{
		yield return BattleType.BattleType_XiyouStory;
		yield return BattleType.BattleType_XiyouStoryBoss;
		yield return BattleType.BattleType_XiyouBoss;
	}

	private bool _0024pRe(BattleType p1, out int p2)
	{
		p2 = 4181;
		return false;
	}

	bool ICustomizedProviderForBattle._0024sld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pRe
		return this._0024pRe(p1, out p2);
	}

	private IEnumerable<int> _0024PRe(BattleType p1)
	{
		return null;
	}

	IEnumerable<int> ICustomizedProviderForBattle._0024Sld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PRe
		return this._0024PRe(p1);
	}

	private BattleBase _0024qRe(BattleType p1, IPropertiesCalculaterPool p2)
	{
		return new Battle4SouShenCard(p1);
	}

	BattleBase ICustomizedProviderForBattle._0024tld(BattleType p1, IPropertiesCalculaterPool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qRe
		return this._0024qRe(p1, p2);
	}

	private void _0024QRe(BattleType p1)
	{
	}

	void ICustomizedProviderForBattle._0024Tld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QRe
		this._0024QRe(p1);
	}

	private void _0024rRe(BattleType p1, out int p2)
	{
		p2 = 0;
	}

	void ICustomizedProviderForBattle._0024uld(BattleType p1, out int p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rRe
		this._0024rRe(p1, out p2);
	}

	private BattleCamp _0024RRe(BattleType p1)
	{
		return BattleCamp.Attack;
	}

	BattleCamp ICustomizedProviderForBattle._0024Uld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RRe
		return this._0024RRe(p1);
	}

	private bool _0024sRe(BattleType p1)
	{
		return true;
	}

	bool ICustomizedProviderForBattle._0024vld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sRe
		return this._0024sRe(p1);
	}

	private bool _0024SRe(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		p3 = 0;
		switch (p1)
		{
		case BattleType.BattleType_XiyouStory:
		case BattleType.BattleType_XiyouStoryBoss:
			if (p2 != null && p2.Count > 0)
			{
				p3 = 13844;
				return false;
			}
			break;
		case BattleType.BattleType_XiyouBoss:
			if (p2 != null && p2.Count > 0)
			{
				p3 = 13844;
				return false;
			}
			break;
		}
		return true;
	}

	bool ICustomizedProviderForBattle._0024Vld(BattleType p1, List<PlayerTeamBattleFormationInfo.Item> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SRe
		return this._0024SRe(p1, p2, out p3);
	}

	public bool _0024ykd(BattleType p1)
	{
		return false;
	}

	public bool _0024Ykd(BattleType p1, int p2, out int p3)
	{
		throw new NotImplementedException();
	}

	private void _0024tRe(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		if (p1 == BattleType.BattleType_XiyouStory || p1 == BattleType.BattleType_XiyouStoryBoss)
		{
			XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
			if (xiyouGameInfo != null)
			{
				p4.Add(ConfigDataSouShenCardGameRuleInfo.Instance.AtkMonsterRefinerActorId, xiyouGameInfo.MosterRefinerCurHp);
			}
		}
	}

	void ICustomizedProviderForBattle._0024wld(BattleType p1, ref Dictionary<int, int> p2, ref Dictionary<int, int> p3, ref Dictionary<int, int> p4, ref Dictionary<int, int> p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tRe
		this._0024tRe(p1, ref p2, ref p3, ref p4, ref p5);
	}

	private void _0024TRe(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
	}

	void ICustomizedProviderForBattle._0024Wld(BattleType p1, ref PlayerEnvironmentInfo p2, ref int p3, params int[] p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TRe
		this._0024TRe(p1, ref p2, ref p3, p4);
	}

	private void _0024uRe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
	}

	void ICustomizedProviderForBattle._0024xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<ParticularBufInfo> p3, ref List<ParticularBufInfo> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uRe
		this._0024uRe(p1, p2, ref p3, ref p4);
	}

	private void _0024URe(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		if (p1 != BattleType.BattleType_XiyouStory && p1 != BattleType.BattleType_XiyouStoryBoss)
		{
			return;
		}
		int p5 = _0024lRc();
		if (ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(p5) == null || !(_0024nbe().CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo))
		{
			return;
		}
		ConfigDataXiyouBattleEventLevelExtraInfo configDataXiyouBattleEventLevelExtraInfo = ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventLevelExtraInfo(xiyouBattleEventInfo.ExtraInfoId);
		if (configDataXiyouBattleEventLevelExtraInfo != null)
		{
			if (configDataXiyouBattleEventLevelExtraInfo.AttackBattleAssistIdList.Count != 0)
			{
				p3.AddRange(configDataXiyouBattleEventLevelExtraInfo.AttackBattleAssistIdList);
			}
			if (configDataXiyouBattleEventLevelExtraInfo.DefendBattleAssistIdList.Count != 0)
			{
				p4.AddRange(configDataXiyouBattleEventLevelExtraInfo.DefendBattleAssistIdList);
			}
		}
		m_lbGame._0024Vsc(ref p3, ref p4);
	}

	void ICustomizedProviderForBattle._0024Xld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, ref List<int> p3, ref List<int> p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $URe
		this._0024URe(p1, p2, ref p3, ref p4);
	}

	private IEnumerable<int> _0024vRe(BattleType p1)
	{
		List<int> list = new List<int>();
		int p2 = _0024lRc();
		if (ConfigDataLoader.Instance.GetConfigDataXiyouBattleEventInfo(p2) == null)
		{
			return list;
		}
		if (!(_0024nbe().CurWayPoint.EventInfo is XiyouBattleEventInfo xiyouBattleEventInfo))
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

	IEnumerable<int> ICustomizedProviderForBattle._0024yld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vRe
		return this._0024vRe(p1);
	}

	private IEnumerable<BattleType> _0024VRe()
	{
		yield return BattleType.BattleType_XiyouStory;
		yield return BattleType.BattleType_XiyouStoryBoss;
		yield return BattleType.BattleType_XiyouBoss;
	}

	IEnumerable<BattleType> ISouShenProviderForBattle._0024Yld()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VRe
		return this._0024VRe();
	}

	private bool _0024wRe(BattleType p1)
	{
		return true;
	}

	bool ISouShenProviderForBattle._0024zld(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wRe
		return this._0024wRe(p1);
	}

	private void _0024WRe(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		switch (p1)
		{
		case BattleType.BattleType_XiyouBoss:
		{
			XiyouGameRecordInfo xiyouGameRecordInfo = _0024PRc();
			if (xiyouGameRecordInfo == null || xiyouGameRecordInfo.CardGroupInfo == null)
			{
				_0024qrB("[xiyou] SouShenPrepareAttackFormation - GetGameRecordOfBossBattle == null");
				break;
			}
			SouShenCardGroupInfo souShenCardGroupInfo2 = xiyouGameRecordInfo.CardGroupInfo._0024nmb();
			m_compSouShenBase._0024uFe(souShenCardGroupInfo2);
			p2.m_cardGroupInfo = souShenCardGroupInfo2;
			p2.m_souShenNPCMonsterRefinerId = 0;
			p2.m_xiyouRelicInfos.AddRange(xiyouGameRecordInfo._0024UNb());
			break;
		}
		case BattleType.BattleType_XiyouStory:
		case BattleType.BattleType_XiyouStoryBoss:
		{
			XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
			if (xiyouGameInfo == null || xiyouGameInfo.CardGroupInfo == null)
			{
				_0024qrB("[xiyou] SouShenPrepareAttackFormation - GetCurGameInfo == null || gameInfo.CardGroupInfo == null");
				break;
			}
			SouShenCardGroupInfo souShenCardGroupInfo = xiyouGameInfo.CardGroupInfo._0024nmb();
			m_compSouShenBase._0024uFe(souShenCardGroupInfo);
			p2.m_cardGroupInfo = souShenCardGroupInfo;
			p2.m_souShenNPCMonsterRefinerId = 0;
			p2.m_xiyouRelicInfos.AddRange(xiyouGameInfo._0024TNb());
			break;
		}
		}
	}

	void ISouShenProviderForBattle._0024Zld(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WRe
		this._0024WRe(p1, p2);
	}

	private bool _0024xRe(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		p3 = 0;
		if (p2 == null)
		{
			p3 = 1087;
			return false;
		}
		switch (p1)
		{
		case BattleType.BattleType_XiyouBoss:
		{
			SouShenCardGroupInfo cardGroupInfo2 = p2.m_cardGroupInfo;
			if (cardGroupInfo2 == null)
			{
				p3 = 14562;
				return false;
			}
			XiyouGameRecordInfo xiyouGameRecordInfo = _0024PRc();
			if (xiyouGameRecordInfo == null || xiyouGameRecordInfo.CardGroupInfo == null)
			{
				p3 = 14562;
				return false;
			}
			SouShenCardGroupInfo p5 = xiyouGameRecordInfo.CardGroupInfo._0024nmb();
			m_compSouShenBase._0024uFe(p5);
			if (!cardGroupInfo2._0024umb(p5))
			{
				p3 = 14562;
				return false;
			}
			if (!BattleHepler._0024VEb(p2.m_xiyouRelicInfos, xiyouGameRecordInfo._0024UNb()))
			{
				p3 = 14562;
				return false;
			}
			return true;
		}
		case BattleType.BattleType_XiyouStory:
		case BattleType.BattleType_XiyouStoryBoss:
		{
			SouShenCardGroupInfo cardGroupInfo = p2.m_cardGroupInfo;
			if (cardGroupInfo == null)
			{
				p3 = 14562;
				return false;
			}
			XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
			if (xiyouGameInfo == null || xiyouGameInfo.CardGroupInfo == null)
			{
				p3 = 14562;
				return false;
			}
			SouShenCardGroupInfo p4 = xiyouGameInfo.CardGroupInfo._0024nmb();
			m_compSouShenBase._0024uFe(p4);
			if (!cardGroupInfo._0024umb(p4))
			{
				p3 = 14562;
				return false;
			}
			if (!BattleHepler._0024VEb(p2.m_xiyouRelicInfos, xiyouGameInfo._0024TNb()))
			{
				p3 = 14562;
				return false;
			}
			return true;
		}
		default:
			return true;
		}
	}

	bool ISouShenProviderForBattle._0024aLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xRe
		return this._0024xRe(p1, p2, out p3);
	}

	private bool _0024XRe(BattleType p1)
	{
		switch (p1)
		{
		case BattleType.BattleType_XiyouBoss:
			return false;
		case BattleType.BattleType_XiyouStory:
			if (_0024LRc() == XiyouEventType.XiyouEventType_EliteBattle)
			{
				return true;
			}
			return false;
		default:
			_ = 52;
			return false;
		}
	}

	bool ISouShenProviderForBattle._0024ALd(BattleType p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XRe
		return this._0024XRe(p1);
	}

	private void _0024yRe(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		if (p1 == BattleType.BattleType_XiyouStory && _0024LRc() == XiyouEventType.XiyouEventType_EliteBattle)
		{
			p2.m_souShenNPCMonsterRefinerId = _0024mRc();
			p2.m_cardGroupInfo = SouShenCardGroupInfo._0024Lmb(p2.m_souShenNPCMonsterRefinerId);
		}
	}

	void ISouShenProviderForBattle._0024bLd(BattleType p1, PlayerTeamBattleFormationInfo p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yRe
		this._0024yRe(p1, p2);
	}

	private bool _0024YRe(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		p3 = 0;
		if (p1 == BattleType.BattleType_XiyouStory && _0024LRc() == XiyouEventType.XiyouEventType_EliteBattle)
		{
			if (p2 == null)
			{
				p3 = 1087;
				return false;
			}
			int num = _0024mRc();
			if (p2.m_souShenNPCMonsterRefinerId != num || num <= 0)
			{
				p3 = 14565;
				return false;
			}
			SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024Lmb(num);
			if (p2.m_cardGroupInfo == null || souShenCardGroupInfo == null || !p2.m_cardGroupInfo._0024umb(souShenCardGroupInfo))
			{
				p3 = 13842;
				return false;
			}
			return true;
		}
		if (p2 != null)
		{
			p3 = 1087;
			return false;
		}
		return true;
	}

	bool ISouShenProviderForBattle._0024BLd(BattleType p1, PlayerTeamBattleFormationInfo p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YRe
		return this._0024YRe(p1, p2, out p3);
	}

	public bool _0024QRc(int p1, out int p2, List<int> p3 = null)
	{
		ConfigDataXiyouEffectInfo configDataXiyouEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouEffectInfo(p1);
		if (configDataXiyouEffectInfo == null)
		{
			p2 = -111;
			return false;
		}
		switch (configDataXiyouEffectInfo.FuncType)
		{
		case XiyouEffectType.XiyouEffectType_ChangeGold:
			if (configDataXiyouEffectInfo.P1 < 0 && configDataXiyouEffectInfo.P2 == 1 && _0024ZRe() + configDataXiyouEffectInfo.P1 < 0)
			{
				p2 = 14315;
				return false;
			}
			break;
		case XiyouEffectType.XiyouEffectType_ChangePackCoin:
			if (configDataXiyouEffectInfo.P1 < 0 && configDataXiyouEffectInfo.P2 == 1 && _0024ase() + configDataXiyouEffectInfo.P1 < 0)
			{
				p2 = 14324;
				return false;
			}
			break;
		case XiyouEffectType.XiyouEffectType_RemoveCard:
		{
			if (p3 == null || p3.Count != configDataXiyouEffectInfo.P1)
			{
				p2 = 14305;
				return false;
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (int item in p3)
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
			XiyouGameInfo xiyouGameInfo3 = _0024trb._0024umE();
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				if (xiyouGameInfo3.CardGroupInfo._0024wmb(item2.Key) < item2.Value)
				{
					p2 = 14316;
					return false;
				}
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_CopyCardFromCardGroup:
		{
			if (p3 == null || p3.Count != configDataXiyouEffectInfo.P1)
			{
				p2 = 14305;
				return false;
			}
			if (p3.Distinct().Count() != Enumerable.Count(p3))
			{
				p2 = 14305;
				return false;
			}
			XiyouGameInfo xiyouGameInfo4 = _0024trb._0024umE();
			foreach (int item3 in p3)
			{
				if (!xiyouGameInfo4.CardGroupInfo._0024Umb(item3))
				{
					p2 = 14316;
					return false;
				}
				if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(item3).CardType == SouShenCardType.SouShenCardType_Character)
				{
					p2 = 14305;
					return false;
				}
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_RecoverHp:
			if (configDataXiyouEffectInfo.P2 < 0 && configDataXiyouEffectInfo.P3 == 1)
			{
				XiyouGameInfo xiyouGameInfo2 = _0024trb._0024umE();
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
					p2 = 14326;
					return false;
				}
			}
			break;
		case XiyouEffectType.XiyouEffectType_ChangeHpLimit:
			if (configDataXiyouEffectInfo.P2 < 0 && configDataXiyouEffectInfo.P3 == 1)
			{
				XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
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
					p2 = 14327;
					return false;
				}
			}
			break;
		default:
			p2 = 0;
			return true;
		}
		p2 = 0;
		return true;
	}

	public void _0024zRe(int p1, List<int> p2 = null)
	{
		ConfigDataXiyouEffectInfo configDataXiyouEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouEffectInfo(p1);
		if (configDataXiyouEffectInfo == null)
		{
			return;
		}
		switch (configDataXiyouEffectInfo.FuncType)
		{
		case XiyouEffectType.XiyouEffectType_ChangeGold:
		{
			int num3 = configDataXiyouEffectInfo.P1;
			if (m_lbGame != null && num3 > 0)
			{
				num3 = (int)((double)num3 * (1.0 + (double)m_lbGame._0024Usc() / 10000.0));
			}
			_0024nRe(num3);
			break;
		}
		case XiyouEffectType.XiyouEffectType_ChangePackCoin:
		{
			int p4 = ((configDataXiyouEffectInfo.P1 < 0) ? Math.Max(configDataXiyouEffectInfo.P1, -_0024trb._0024bME()) : configDataXiyouEffectInfo.P1);
			_0024CRc(p4);
			break;
		}
		case XiyouEffectType.XiyouEffectType_RecoverHp:
		{
			XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
			int mosterRefinerCurHp = xiyouGameInfo.MosterRefinerCurHp;
			int mosterRefinerHpMax2 = xiyouGameInfo.MosterRefinerHpMax;
			int num = 0;
			num = ((configDataXiyouEffectInfo.P1 != 1) ? configDataXiyouEffectInfo.P2 : ((int)((double)mosterRefinerHpMax2 * ((double)configDataXiyouEffectInfo.P2 / 10000.0))));
			int num2 = ((m_lbGame != null && num >= 0) ? m_lbGame._0024vsc() : 0);
			mosterRefinerCurHp += (int)((double)num * (1.0 + (double)num2 / 10000.0));
			mosterRefinerCurHp = Math.Min(mosterRefinerCurHp, mosterRefinerHpMax2);
			_0024trb._0024gME(mosterRefinerCurHp);
			_0024OrB($"TriggerXiyouEffect RecoverHp curHp={mosterRefinerCurHp} addValue={num} fixRatio={num2}");
			break;
		}
		case XiyouEffectType.XiyouEffectType_GetCardRandom:
		{
			foreach (int item in p2)
			{
				_0024DRc(item);
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_GetCard:
		{
			for (int j = 0; j < configDataXiyouEffectInfo.P2; j++)
			{
				_0024DRc(configDataXiyouEffectInfo.P1);
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_RemoveCard:
		{
			foreach (int item2 in p2)
			{
				_0024eRc(item2);
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_CopyCardFromCardGroup:
		{
			foreach (int item3 in p2)
			{
				for (int i = 0; i < configDataXiyouEffectInfo.P2; i++)
				{
					_0024DRc(item3);
				}
			}
			break;
		}
		case XiyouEffectType.XiyouEffectType_ChangeHpLimit:
		{
			int mosterRefinerHpMax = _0024trb._0024umE().MosterRefinerHpMax;
			int p3 = ((configDataXiyouEffectInfo.P1 != 1) ? configDataXiyouEffectInfo.P2 : ((int)((double)mosterRefinerHpMax * ((double)configDataXiyouEffectInfo.P2 / 10000.0))));
			_0024Ase(p3);
			break;
		}
		}
	}

	public int _0024ZRe()
	{
		return _0024nbe()?.Gold ?? 0;
	}

	public int _0024ase()
	{
		XiyouGameInfo xiyouGameInfo = _0024nbe();
		if (xiyouGameInfo != null && xiyouGameInfo.CardShopInfo != null)
		{
			return xiyouGameInfo.CardShopInfo.PackCoinCount;
		}
		return 0;
	}

	public int _0024rRc(int p1)
	{
		XiyouGameInfo xiyouGameInfo = _0024nbe();
		if (xiyouGameInfo == null || xiyouGameInfo.CardShopInfo == null)
		{
			return 0;
		}
		xiyouGameInfo.CardShopInfo.PackId2Count.TryGetValue(p1, out var value);
		return value;
	}

	public void _0024Ase(int p1)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		int mosterRefinerCurHp = xiyouGameInfo.MosterRefinerCurHp;
		int mosterRefinerHpMax = xiyouGameInfo.MosterRefinerHpMax;
		mosterRefinerHpMax += p1;
		if (p1 >= 0)
		{
			mosterRefinerCurHp += p1;
		}
		else
		{
			mosterRefinerHpMax = Math.Max(1, mosterRefinerHpMax);
			mosterRefinerCurHp = Math.Min(mosterRefinerHpMax, mosterRefinerCurHp);
		}
		_0024OrB($"ChangeHpMax curHp={mosterRefinerCurHp} maxHp={mosterRefinerHpMax}");
		_0024trb._0024GME(mosterRefinerHpMax);
		_0024trb._0024gME(mosterRefinerCurHp);
	}

	public bool _0024xGe(int p1, out int p2)
	{
		if (_0024trb._0024kME().Contains(p1))
		{
			p2 = 14580;
			return false;
		}
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(p1);
		if (configDataXiyouFacultyInfo == null)
		{
			p2 = 14581;
			return false;
		}
		if (!_0024yGe(p1, out p2))
		{
			return false;
		}
		if (!m_compBagBase._0024UiD(configDataXiyouFacultyInfo.NeedItems))
		{
			p2 = 14583;
			return false;
		}
		return true;
	}

	public void _0024XGe(int p1)
	{
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(p1);
		string p2 = $"facultyid:{p1}";
		m_compBagBase._0024RiD(configDataXiyouFacultyInfo.NeedItems, GameFunctionType.GameFunctionType_Xiyou, p2);
		_0024RRc(p1);
		m_operateLog.OutputXiyouBenYuan(configDataXiyouFacultyInfo);
	}

	private void _0024RRc(int p1)
	{
		_0024trb._0024JME(p1);
		_0024sRc(p1);
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.XiyouStudyFaculty, p1));
	}

	protected void _0024sRc(int p1)
	{
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(p1);
		switch (configDataXiyouFacultyInfo.FuncType)
		{
		case XiyouFacultyType.XiyouFacultyType_UnlockXiyouMonsterRefiner:
			_0024trb._0024VmE(_0024Wrc(), configDataXiyouFacultyInfo.P1);
			break;
		case XiyouFacultyType.XiyouFacultyType_UnlockInitRelic:
			_0024trb._0024wmE(_0024Wrc(), configDataXiyouFacultyInfo.P1);
			break;
		case XiyouFacultyType.XiyouFacultyType_UnlockStoreBuyPermissionForCardPack:
			_0024trb._0024WmE(_0024Wrc(), configDataXiyouFacultyInfo.P1);
			break;
		case XiyouFacultyType.XiyouFacultyType_GetCurrency:
			break;
		}
	}

	public bool _0024yGe(int p1, out int p2)
	{
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(p1);
		if (configDataXiyouFacultyInfo == null)
		{
			p2 = 14581;
			return false;
		}
		if (_0024tRc() < configDataXiyouFacultyInfo.UnlockFacultyTotalLevel)
		{
			p2 = 14582;
			return false;
		}
		if (!m_compConditionBase._0024cQD(configDataXiyouFacultyInfo.UnlockConds, out p2))
		{
			return false;
		}
		return true;
	}

	public int _0024YGe()
	{
		int num = 0;
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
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

	protected void _0024SRc()
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo == null)
		{
			return;
		}
		foreach (int facultyId in xiyouGameInfo.FacultyIds)
		{
			ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(facultyId);
			if (configDataXiyouFacultyInfo.FuncType == XiyouFacultyType.XiyouFacultyType_GetCurrency)
			{
				_0024nRe(configDataXiyouFacultyInfo.P1);
			}
			else if (configDataXiyouFacultyInfo.FuncType == XiyouFacultyType.XiyouFacultyType_GetPackCoin)
			{
				_0024CRc(configDataXiyouFacultyInfo.P1);
			}
		}
	}

	protected int _0024tRc()
	{
		return _0024trb._0024kME().Count;
	}

	public void _0024bse()
	{
		XiyouBossInfo xiyouBossInfo = _0024trb._0024oME();
		if (xiyouBossInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (XiyouBossBattleInfo value in xiyouBossInfo.BossBattleInfos.Values)
		{
			if (value._0024vNb() > num)
			{
				num = value._0024vNb();
			}
		}
		num++;
		DateTime p = m_compBasicCtxBase._0024PUd().AddDays(-1 * num);
		_0024trb._0024PME(p);
	}

	public bool _0024Bse(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (p1 > 0 && _0024trb._0024LME(p1) == null)
		{
			p3 = 14551;
			return false;
		}
		XiyouGameRecordInfo xiyouGameRecordInfo;
		if (p2 > 0)
		{
			SouShenCardGroupInfo souShenCardGroupInfo = SouShenCardGroupInfo._0024Lmb(p2);
			if (souShenCardGroupInfo == null)
			{
				p3 = -33;
				return false;
			}
			int p4 = 199999999;
			if (souShenCardGroupInfo._0024qmb(p4) == null)
			{
				List<int> collection = new List<int> { 69999997, 69999998, 69999999 };
				souShenCardGroupInfo._0024Qmb(p4).ActiveSkillIds.AddRange(collection);
			}
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p4);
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
			XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
			if (xiyouGameInfo == null)
			{
				p3 = 14301;
				return false;
			}
			if (xiyouGameInfo.CardGroupInfo == null)
			{
				p3 = 14552;
				return false;
			}
			xiyouGameRecordInfo = xiyouGameInfo._0024SNb();
		}
		if (p1 > 0)
		{
			xiyouGameRecordInfo.RecordId = p1;
			_0024trb._0024MME(xiyouGameRecordInfo);
		}
		else
		{
			_0024trb._0024mME(xiyouGameRecordInfo);
		}
		return true;
	}

	public void _0024cse()
	{
		_0024trb._0024NME();
		_0024trb._0024PME(DateTime.MinValue);
	}

	public void _0024Cse()
	{
		if (_0024trb._0024umE() != null)
		{
			int p = 199999999;
			List<int> p2 = new List<int> { 69999997, 69999998, 69999999 };
			_0024trb._0024qME(p, p2, null);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p);
			if (configDataSouShenCardInfo != null)
			{
				configDataSouShenCardInfo.IsDisabled = false;
			}
		}
	}

	public void _0024dse()
	{
		if (_0024trb._0024umE() == null)
		{
			return;
		}
		List<LBXiyouRelic> list = new List<LBXiyouRelic>();
		foreach (LBXiyouRelic item in m_lbGame._0024qsc())
		{
			if (item._0024Csc().RelicsType == XiyouRelicsType.XiyouRelicsType_Normal)
			{
				list.Add(item);
			}
		}
		foreach (LBXiyouRelic item2 in list)
		{
			_0024jRc(item2._0024Dsc());
		}
	}

	public void _0024Dse(int p1)
	{
		_0024RRc(p1);
	}

	public void _0024ese()
	{
		_0024trb._0024KME();
	}

	public void _0024Ese(int p1)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo != null)
		{
			if (p1 >= xiyouGameInfo.MosterRefinerHpMax)
			{
				p1 = xiyouGameInfo.MosterRefinerHpMax;
			}
			_0024trb._0024gME(p1);
		}
	}

	public void _0024fse(int p1)
	{
		XiyouGameInfo xiyouGameInfo = _0024trb._0024umE();
		if (xiyouGameInfo != null && p1 > 0)
		{
			int p2 = p1 - xiyouGameInfo.MosterRefinerHpMax;
			_0024Ase(p2);
		}
	}

	public void _0024Fse(int p1, int p2)
	{
		if (p1 == 0)
		{
			_0024CRc(p2);
		}
		else
		{
			_0024dRc(p1, p2);
		}
	}

	public void _0024gse(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1) != null)
		{
			_0024DRc(p1);
		}
	}

	public void _0024Gse(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1) != null)
		{
			_0024eRc(p1);
		}
	}

	public void _0024hse()
	{
		_0024trb._0024xmE(null);
		if (m_lbGame != null)
		{
			_0024ORe(m_lbGame);
		}
	}

	public void _0024Hse()
	{
		_0024trb._0024YmE();
	}

	public void _0024ise()
	{
		_0024trb._0024QME();
	}

	public void _0024Ise(int p1)
	{
		_0024trb._0024rME(p1);
	}
}
