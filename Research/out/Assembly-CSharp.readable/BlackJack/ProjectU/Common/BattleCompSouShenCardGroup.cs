using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using FixMath.NET;
using ProjectU.LogicBase.Utility;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleCompSouShenCardGroup(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompSouShenCardGroup, IBattleCompBase, ISouShenBattleEventListener, IBattlePlayerCardGroupEnv, IBattleSouShenCardEnv, IBattleSouShenCardGroup
{
	private readonly Dictionary<ControllerId, BattlePlayerCardGroup> _0024OQ = new Dictionary<ControllerId, BattlePlayerCardGroup>();

	private int _0024pQ = 1;

	protected IBattleCompRule m_compRule;

	protected IBattleCompFormationSetupSouShenCard m_compFormationSetup;

	protected IBattleCompRecord m_compRecord;

	protected IBattleCompBasicCtx m_compBasic;

	protected IBattleCompActorContainer m_compActor;

	protected IBattleCompFightBase m_compFight;

	protected IBattleCompStat m_compStat;

	protected IBattleCompEventDispatcher m_compEventDispatcher;

	protected BattleCompPlayerEnv4SouShenCard m_compPlayerEnv4SouShenCard;

	protected IBattleCompProcessQueue m_compProcessQueue;

	private BattleRecordSouShenCardExtraInfo _0024PQ;

	private readonly Dictionary<int, BattleActorBase> _0024qQ = new Dictionary<int, BattleActorBase>();

	[CompilerGenerated]
	private Action<ControllerId, BattleSouShenCard> _0024QQ;

	[CompilerGenerated]
	private Action<ControllerId, BattleSouShenCard> _0024rQ;

	public PlayCardLock m_lock = new PlayCardLock();

	protected Dictionary<int, List<BattleSouShenNpcCardActionInfo>> m_battleTurnNpcCardActionDic = new Dictionary<int, List<BattleSouShenNpcCardActionInfo>>();

	protected Dictionary<ControllerId, List<BattleSouShenNpcCardActionInfo>> m_controllerNpcCardActionDic = new Dictionary<ControllerId, List<BattleSouShenNpcCardActionInfo>>();

	protected readonly List<CardRecord> m_cardRecords = new List<CardRecord>();

	private Dictionary<int, SouShenCardStat> _0024RQ = new Dictionary<int, SouShenCardStat>();

	private List<SouShenTurnStat> _0024sQ = new List<SouShenTurnStat>();

	public event Action<ControllerId, BattleSouShenCard> EventOnPutCardIntoHand
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, BattleSouShenCard> action = _0024QQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024QQ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, BattleSouShenCard> action = _0024QQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024QQ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, BattleSouShenCard> EventOnPutCardIntoCemetery
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, BattleSouShenCard> action = _0024rQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024rQ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, BattleSouShenCard> action = _0024rQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024rQ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compRule = m_owner._0024wDd();
		m_compFormationSetup = m_owner._0024TDd() as IBattleCompFormationSetupSouShenCard;
		m_compRecord = m_owner._0024xDd();
		m_compBasic = m_owner._0024rDd();
		m_compActor = m_owner._0024tDd();
		m_compFight = m_owner._0024VDd();
		m_compStat = m_owner._0024Bed();
		m_compPlayerEnv4SouShenCard = m_owner._0024Fed() as BattleCompPlayerEnv4SouShenCard;
		m_compProcessQueue = m_owner._0024sDd();
		_0024RkA();
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024OQ)
		{
			item.Value._0024GlA();
		}
		BattlePlayerCardGroup battlePlayerCardGroup = _0024VkA(ControllerId.ControllerId_AttackPlayer0);
		BattlePlayerCardGroup battlePlayerCardGroup2 = _0024VkA(ControllerId.ControllerId_DefendPlayer0);
		battlePlayerCardGroup._0024FLA(battlePlayerCardGroup2);
		battlePlayerCardGroup2._0024FLA(battlePlayerCardGroup);
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item2 in _0024OQ)
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = m_compFormationSetup._0024VYC(item2.Key);
			if (playerTeamBattleFormationInfo == null || playerTeamBattleFormationInfo.m_xiyouRelicInfos.Count == 0)
			{
				continue;
			}
			List<XiyouRelicInfo> list = new List<XiyouRelicInfo>();
			foreach (XiyouRelicInfo xiyouRelicInfo in playerTeamBattleFormationInfo.m_xiyouRelicInfos)
			{
				list.Add(xiyouRelicInfo._0024xNb());
			}
			item2.Value._0024cmA(list);
		}
		foreach (KeyValuePair<int, int> item3 in m_owner._0024Eed()._0024QGd())
		{
			m_compActor._0024OVC(item3.Key)?._0024VGC(item3.Value);
		}
		return true;
	}

	public void _0024BxC(BattleEvent p1)
	{
		switch (p1._0024bzA())
		{
		case BattleEventType.BattleEventType_OnActorChangeCamp:
		{
			BattleEventOnActorChangeCamp battleEventOnActorChangeCamp = p1 as BattleEventOnActorChangeCamp;
			if (battleEventOnActorChangeCamp.Actor is BattleActorSouShenCharacterBase p2)
			{
				ControllerId p3 = BattleTeamControllerHelper._0024hEb(battleEventOnActorChangeCamp.OldCamp, 0);
				ControllerId p4 = BattleTeamControllerHelper._0024hEb(battleEventOnActorChangeCamp.NewCamp, 0);
				BattlePlayerCardGroup p5 = _0024vkA(p3);
				BattlePlayerCardGroup p6 = _0024vkA(p4);
				_0024nkA(p2, p5, p6);
			}
			break;
		}
		case BattleEventType.BattleEventType_SouShen_OnControllerEnd:
		{
			BattleEventOnSouShenControllerEnd battleEventOnSouShenControllerEnd = p1 as BattleEventOnSouShenControllerEnd;
			_0024ukA(battleEventOnSouShenControllerEnd.ControllerId);
			break;
		}
		}
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024OQ)
		{
			item.Value._0024lVC(p1);
		}
	}

	private void _0024nkA(BattleActorSouShenCharacterBase p1, BattlePlayerCardGroup p2, BattlePlayerCardGroup p3)
	{
		BattleSouShenCard battleSouShenCard = p1._0024hHA();
		if (battleSouShenCard == null)
		{
			return;
		}
		List<SouShenBufBase> list = null;
		foreach (SouShenBufBase item in p2._0024fXC())
		{
			if (item._0024ckA() == battleSouShenCard)
			{
				if (list == null)
				{
					list = new List<SouShenBufBase>();
				}
				list.Add(item);
				p2._0024mLA(item);
			}
		}
		List<SouShenBufBase> list2 = null;
		foreach (SouShenBufBase item2 in p3._0024fXC())
		{
			if (item2._0024ckA() == battleSouShenCard)
			{
				if (list2 == null)
				{
					list2 = new List<SouShenBufBase>();
				}
				list2.Add(item2);
				p3._0024mLA(item2);
			}
		}
		if (list != null)
		{
			foreach (SouShenBufBase item3 in list)
			{
				p3._0024GXC(item3._0024bkA(), battleSouShenCard);
			}
		}
		if (list2 == null)
		{
			return;
		}
		foreach (SouShenBufBase item4 in list2)
		{
			p2._0024GXC(item4._0024bkA(), battleSouShenCard);
		}
	}

	public void _0024lWC(ControllerId p1, SouShenCardGroupInfo p2)
	{
		if (_0024OQ.ContainsKey(p1))
		{
			DebugUtility._0024wDb("InitCardGroup, already has controller:{0}", p1);
		}
		else
		{
			BattlePlayerCardGroup value = new BattlePlayerCardGroup(p1, p2, this);
			_0024OQ.Add(p1, value);
			_0024YkA(p1, p2);
		}
	}

	public void _0024LWC()
	{
		_0024NkA();
	}

	private void _0024NkA()
	{
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024OQ)
		{
			foreach (int item2 in m_compPlayerEnv4SouShenCard._0024Dab(item.Key))
			{
				item.Value._0024GXC(item2);
			}
		}
		ControllerId controllerId = BattleTeamControllerHelper._0024hEb(m_compRule._0024Ubd(), 0);
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item3 in _0024OQ)
		{
			ControllerId key = item3.Key;
			if (key == controllerId)
			{
				int firstHardCardCount = ConfigDataSouShenCardGameRuleInfo.Instance.FirstHardCardCount;
				_0024cxC(key, DrawCardLocation.Top, firstHardCardCount);
				continue;
			}
			int secondHardCardCount = ConfigDataSouShenCardGameRuleInfo.Instance.SecondHardCardCount;
			_0024cxC(key, DrawCardLocation.Top, secondHardCardCount);
			int secondHardExtraCard = ConfigDataSouShenCardGameRuleInfo.Instance.SecondHardExtraCard;
			BattleSouShenCard p = _0024DxC(secondHardExtraCard);
			_0024dxC(key, p, SouShenCardSrcType.SecondHardExtraCard);
		}
	}

	public IEnumerable<BattleSouShenCard> _0024cxC(ControllerId p1, DrawCardLocation p2, int p3, bool p4 = true, Predicate<BattleSouShenCard> p5 = null, bool p6 = true)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("DrawCardFromLib no controller:{0}", p1);
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		List<BattleSouShenCard> list = null;
		for (int i = 0; i < p3; i++)
		{
			if (p4 && battlePlayerCardGroup.LibCardCount <= 0)
			{
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024EVC(p1);
				if (battleActorSouShenMonsterRefiner != null)
				{
					int fatigueBufId = ConfigDataSouShenCardGameRuleInfo.Instance.FatigueBufId;
					if (battleActorSouShenMonsterRefiner._0024ihC(fatigueBufId) is ActorBufDamage4SelfOnFatigue actorBufDamage4SelfOnFatigue)
					{
						int num = actorBufDamage4SelfOnFatigue._0024rM();
						_0024TKA(p1, null, 0, RecordType.RecordType_FatigueDamage).P1 = num;
						IBattleCompProcessQueue p7 = m_owner._0024sDd();
						p7._0024hAb();
						p7._0024Gbb(p1, num);
						p7._0024hAb();
						actorBufDamage4SelfOnFatigue._0024QlC();
					}
				}
				DebugUtility._0024VDb("DrawCardFromLib controller:{0} lib empty", p1);
			}
			else
			{
				BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024rlA(1, p2, p5).FirstOrDefault();
				if (battleSouShenCard == null)
				{
					DebugUtility._0024VDb("DrawCardFromLib failed controller:{0} location:{1}, count:{2}", p1, p2, p3);
					break;
				}
				if (p6)
				{
					_0024dxC(p1, battleSouShenCard, SouShenCardSrcType.DrawCard);
				}
				if (list == null)
				{
					list = new List<BattleSouShenCard>();
				}
				list.Add(battleSouShenCard);
			}
		}
		if ((p3 > 0) & p6)
		{
			BattleEventOnDrawCardFromLibs p8 = new BattleEventOnDrawCardFromLibs(battlePlayerCardGroup.LibCardCount);
			m_compFight._0024fad(p8);
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		return list;
	}

	public void _0024mWC(ControllerId p1, List<BattleSouShenCard> p2, SouShenCardSrcType p3)
	{
		foreach (BattleSouShenCard item in p2)
		{
			_0024dxC(p1, item, p3);
		}
	}

	public void _0024CxC(ControllerId p1, int p2, SouShenCardSrcType p3)
	{
		BattleSouShenCard p4 = _0024DxC(p2);
		_0024dxC(p1, p4, p3);
	}

	public void _0024dxC(ControllerId p1, BattleSouShenCard p2, SouShenCardSrcType p3, int p4 = -1, bool p5 = true)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("PutCardIntoHand no controller:{0}", p1);
			return;
		}
		int num = battlePlayerCardGroup._0024KLA();
		if (battlePlayerCardGroup.HandCardCount >= num)
		{
			_0024qkA(p1, p2, p5);
			return;
		}
		_0024tkA(p1, p2._0024hmA());
		_0024okA(battlePlayerCardGroup, p2, p3, p4);
	}

	private void _0024okA(BattlePlayerCardGroup p1, BattleSouShenCard p2, SouShenCardSrcType p3, int p4 = -1)
	{
		ControllerId controllerId = p1._0024IXC();
		p1._0024KlA(p2, p4, p3);
		if (_0024QQ != null)
		{
			_0024QQ(controllerId, p2);
		}
		if (m_compFormationSetup._0024FYC())
		{
			IBattleCompProcessQueue p5 = m_owner._0024sDd();
			p5._0024hAb();
			p5._0024YAb(controllerId, p2, p3);
			p5._0024hAb();
			p5._0024hAb();
		}
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p2._0024hmA());
		if (configDataSouShenSpellCardInfo != null && configDataSouShenSpellCardInfo.HandBufs.Count > 0)
		{
			foreach (int handBuf in configDataSouShenSpellCardInfo.HandBufs)
			{
				p1._0024GXC(handBuf, p2);
			}
		}
		BattleEventGetHandCard p6 = new BattleEventGetHandCard(controllerId, p2);
		m_compFight._0024fad(p6);
		_0024rkA(controllerId, p2);
	}

	private void _0024OkA(BattlePlayerCardGroup p1, IEnumerable<BattleSouShenCard> p2)
	{
		foreach (BattleSouShenCard item in p2)
		{
			p1._0024KlA(item, -1, SouShenCardSrcType.ExchangeBothSidesHandCard);
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(item._0024hmA());
			if (configDataSouShenSpellCardInfo != null && configDataSouShenSpellCardInfo.HandBufs.Count > 0)
			{
				foreach (int handBuf in configDataSouShenSpellCardInfo.HandBufs)
				{
					p1._0024GXC(handBuf, item);
				}
			}
			BattleEventGetHandCard p3 = new BattleEventGetHandCard(p1._0024IXC(), item);
			m_compFight._0024fad(p3);
		}
	}

	public void _0024MWC(ControllerId p1, List<BattleSouShenCard> p2)
	{
		foreach (BattleSouShenCard item in p2)
		{
			_0024nWC(p1, item);
		}
	}

	public void _0024nWC(ControllerId p1, BattleSouShenCard p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("PutCardIntoCemetery no controller:{0}", p1);
			return;
		}
		battlePlayerCardGroup._0024llA(p2);
		if (_0024rQ != null)
		{
			_0024rQ(p1, p2);
		}
	}

	public void _0024NWC(ControllerId p1, BattleSouShenCard p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("RemoveCardFromBattlefield no controller:{0}", p1);
		}
		else
		{
			battlePlayerCardGroup._0024cLA(p2);
		}
	}

	private void _0024pkA(ControllerId p1, BattleSouShenCard p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("PutCardIntoDiscard no controller:{0}", p1);
		}
		else
		{
			battlePlayerCardGroup._0024mlA(p2);
		}
	}

	public void _0024oWC(ControllerId p1, BattleSouShenCard p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("PutHandCardIntoLibAndShuffle no controller:{0}", p1);
		}
		else
		{
			battlePlayerCardGroup._0024olA(p2);
		}
	}

	public void _0024PkA(ControllerId p1, List<BattleSouShenCard> p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("PutCardIntoLibAndShuffle no controller:{0}", p1);
		}
		else
		{
			battlePlayerCardGroup._0024OlA(p2);
		}
	}

	public void _0024OWC(ControllerId p1, List<int> p2)
	{
		List<int> list = new List<int>();
		foreach (BattleSouShenCard item in _0024AWC(p1))
		{
			list.Add(item._0024hmA());
		}
		int count = p2.Count;
		if (count > 0)
		{
			IEnumerable<BattleSouShenCard> enumerable = _0024cxC(p1, DrawCardLocation.Top, count, p4: true, null, p6: false);
			BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
			List<int> list2 = battlePlayerCardGroup._0024vlA(p2);
			list2.Sort();
			battlePlayerCardGroup._0024MlA(p2);
			if (enumerable.Count() != list2.Count)
			{
				DebugUtility._0024WDb("DoExchangeHandCard, controllerId:{0}, drawCardList count:{1}, index count:{2}", p1, enumerable.Count(), list2.Count);
			}
			int num = 0;
			foreach (BattleSouShenCard item2 in enumerable)
			{
				int p3 = -1;
				if (num < list2.Count)
				{
					p3 = list2.get_Item(num++);
				}
				_0024dxC(p1, item2, SouShenCardSrcType.ExchangeHandCard, p3);
			}
		}
		List<int> list3 = new List<int>();
		foreach (BattleSouShenCard item3 in _0024AWC(p1))
		{
			list3.Add(item3._0024hmA());
		}
		_0024skA(p1, p2, list, list3);
	}

	public bool _0024pWC(ControllerId p1, List<int> p2, out int p3)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			p3 = 1044;
			return false;
		}
		if (p2.Distinct().Count() != p2.Count)
		{
			p3 = 13858;
			return false;
		}
		foreach (int item in p2)
		{
			if (battlePlayerCardGroup._0024YlA(item) == null)
			{
				p3 = 13852;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public void _0024PWC(ControllerId p1, int p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("OnBattleCampStart, no controller:{0}", p1);
			return;
		}
		if (p2 != 0)
		{
			battlePlayerCardGroup._0024ilA();
		}
		else
		{
			battlePlayerCardGroup._0024xlA();
		}
		int p3 = battlePlayerCardGroup._0024lLA();
		_0024cxC(p1, DrawCardLocation.Top, p3);
	}

	public void _0024qWC(ControllerId p1)
	{
		_0024vkA(p1)?._0024XlA();
		_0024XkA(p1);
	}

	public void _0024HWC(ControllerId p1, int p2)
	{
		_0024vkA(p1)?._0024GXC(p2);
	}

	public int _0024iWC(ControllerId p1, BattleSouShenCard p2)
	{
		return _0024vkA(p1)?._0024gLA(p2) ?? ((int)(long)p2._0024LmA());
	}

	public IEnumerable<SouShenCardDebugInfo> _0024IWC(ControllerId p1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			yield break;
		}
		foreach (BattleSouShenCard item in battlePlayerCardGroup._0024eXC())
		{
			yield return new SouShenCardDebugInfo
			{
				Card = item,
				Cost = battlePlayerCardGroup._0024gLA(item)
			};
		}
	}

	public IEnumerable<SouShenCardDebugInfo> _0024jWC(ControllerId p1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			yield break;
		}
		foreach (BattleSouShenCard item in battlePlayerCardGroup._0024tlA())
		{
			yield return new SouShenCardDebugInfo
			{
				Card = item,
				Cost = (int)(long)item._0024LmA()
			};
		}
	}

	public IEnumerable<int> _0024JWC(ControllerId p1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			yield break;
		}
		foreach (SouShenBufBase item in battlePlayerCardGroup._0024fXC())
		{
			yield return item._0024bkA();
		}
	}

	public int _0024dWC(ControllerId p1)
	{
		return _0024vkA(p1)?._0024GLA() ?? 0;
	}

	public int _0024DWC(ControllerId p1)
	{
		return _0024vkA(p1)?._0024HLA() ?? 0;
	}

	public void _0024eWC(ControllerId p1, int p2)
	{
		_0024vkA(p1)?._0024iLA(p2);
	}

	public bool _0024gWC(ControllerId p1, int p2, out int p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p2) == null)
		{
			p3 = -111;
			return false;
		}
		BattleSouShenCard p4 = _0024DxC(p2);
		_0024dxC(p1, p4, SouShenCardSrcType.GM);
		m_owner._0024sDd()._0024REC();
		p3 = 0;
		return true;
	}

	public void _0024GWC(ControllerId p1, int p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup != null)
		{
			p2 = MathUtility.Clamp(p2, 0, ConfigDataSouShenCardGameRuleInfo.Instance.MaxCost);
			int num = battlePlayerCardGroup._0024GLA();
			int p3 = p2 - num;
			battlePlayerCardGroup._0024EXC(p3);
		}
	}

	public void _0024hWC(ControllerId p1, int p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup != null)
		{
			int num = battlePlayerCardGroup._0024HLA();
			int p3 = p2 - num;
			battlePlayerCardGroup._0024iLA(p3);
		}
	}

	public void _0024sWC(ControllerId p1, int p2, out int p3)
	{
		p3 = 0;
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup != null)
		{
			m_lock._0024DlA();
			BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024YlA(p2);
			battlePlayerCardGroup._0024jlA(p2, out p3);
			if (battleSouShenCard != null)
			{
				CardRecord p4 = _0024TKA(p1, battleSouShenCard, p3);
				IBattleCompProcessQueue p5 = m_owner._0024sDd();
				p5._0024hAb();
				p5._0024ZAb(p1, p4);
				p5._0024hAb();
			}
			SouShenCardStat p6 = new SouShenCardStat
			{
				ControllerId = p1,
				CardInstanceId = p2,
				PlayedTurn = _0024fxC(),
				CardId = battleSouShenCard._0024hmA(),
				CardType = battleSouShenCard._0024ImA(),
				CharId = battleSouShenCard._0024KmA()._0024Ajd(),
				ManaCost = p3
			};
			_0024oxC(p6);
			battlePlayerCardGroup._0024VlA();
			_0024TkA(p1, battleSouShenCard._0024hmA());
		}
	}

	public void _0024SWC(ControllerId p1, BattleSouShenCard p2)
	{
		m_lock._0024elA();
		IBattleCompProcessQueue p3 = m_owner._0024sDd();
		p3._0024hAb();
		p3._0024abb(p1, p2);
		p3._0024hAb();
	}

	public ControllerId _0024QWC(ControllerId p1)
	{
		foreach (ControllerId key in _0024OQ.Keys)
		{
			if (key != p1)
			{
				return key;
			}
		}
		return ControllerId.ControllerId_None;
	}

	public void _0024rWC(ControllerId p1, IEnumerable<int> p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("AddSouShenBuf no controller:{0}", p1);
			return;
		}
		foreach (int item in p2)
		{
			battlePlayerCardGroup._0024GXC(item);
		}
	}

	public List<int> _0024RWC(ControllerId p1, int p2, ConfigDataSouShenEffectInfo p3)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("GetDiscoverInfoByController no controller:{0}", p1);
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (p3 == null)
		{
			DebugUtility._0024wDb("GetDiscoverInfoByController effectConf==null");
			return EnumerableEmptyRefs.EmptyListInts;
		}
		RandomFix64 randomFix = new RandomFix64();
		randomFix.SetSeed(new Fix64(p2));
		List<int> list = new List<int>();
		int p4 = p3.P3;
		Predicate<BattleSouShenCard> p5 = (BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024OmA((SouShenCardType)p3.P4, SouShenTag.SouShenTag_None);
		List<int> list2;
		int count;
		List<int> list3;
		switch ((DiscoverTargetType)p3.P1)
		{
		case DiscoverTargetType.DiscoverTargetType_Default:
		{
			ConfigDataSouShenCardPoolInfo configDataSouShenCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardPoolInfo(p3.P2);
			if (configDataSouShenCardPoolInfo == null)
			{
				break;
			}
			list2 = configDataSouShenCardPoolInfo.CardIds;
			goto IL_0153;
		}
		case DiscoverTargetType.DiscoverTargetType_SelfCardLib:
			list2 = battlePlayerCardGroup._0024TlA(p5);
			goto IL_0153;
		case DiscoverTargetType.DiscoverTargetType_EnemyCardLib:
		{
			ControllerId controllerId = _0024QWC(p1);
			if (controllerId == ControllerId.ControllerId_None)
			{
				break;
			}
			BattlePlayerCardGroup battlePlayerCardGroup2 = _0024vkA(controllerId);
			if (battlePlayerCardGroup2 == null)
			{
				break;
			}
			list2 = battlePlayerCardGroup2._0024TlA(p5);
			goto IL_0153;
		}
		case DiscoverTargetType.DiscoverTargetType_CareerCard:
			{
				int p6 = _0024ixC(p1)._0024mHA();
				ConfigDataSouShenCareerCardPoolInfo configDataSouShenCareerCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCareerCardPoolInfo(p6);
				if (configDataSouShenCareerCardPoolInfo == null)
				{
					break;
				}
				ConfigDataSouShenCardPoolInfo configDataSouShenCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardPoolInfo(configDataSouShenCareerCardPoolInfo.CardPoolId);
				list2 = configDataSouShenCardPoolInfo.CardIds;
				goto IL_0153;
			}
			IL_0153:
			count = list2.Count;
			if (p4 >= count)
			{
				list3 = new List<int>();
				for (int num = 0; num < count; num++)
				{
					list3.Add(num);
				}
			}
			else
			{
				list3 = randomFix.GetRandomNumsLessMemory(0, count, p4);
			}
			foreach (int item in list3)
			{
				list.Add(list2.get_Item(item));
			}
			break;
		}
		DebugUtility._0024VDb("GetDiscoverInfoByController randomSeed={0} result=={1}", p2, list.ToString('|'));
		return list;
	}

	public List<int> _0024kWC(ControllerId p1, BattleSouShenCard p2)
	{
		if (_0024vkA(p1) == null)
		{
			DebugUtility._0024wDb("SouShenCardDiscoverInfoGet no controller:{0}", p1);
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (p2 == null)
		{
			DebugUtility._0024wDb("SouShenCardDiscoverInfoGet no card");
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!p2._0024NmA())
		{
			DebugUtility._0024wDb("SouShenCardDiscoverInfoGet not HasDiscoverEffect cardId:{0}", p2._0024hmA());
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!(p2._0024KmA() is SouShenSpellSimpleCardInfo souShenSpellSimpleCardInfo))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		int p3 = p2._0024omA();
		ConfigDataSouShenEffectInfo p4 = souShenSpellSimpleCardInfo._0024oMb();
		return _0024RWC(p1, p3, p4);
	}

	public IEnumerable<XiyouRelicInfo> _0024KWC()
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(ControllerId.ControllerId_AttackPlayer0);
		if (battlePlayerCardGroup != null)
		{
			return battlePlayerCardGroup._0024CmA();
		}
		return Enumerable.Empty<XiyouRelicInfo>();
	}

	protected void _0024qkA(ControllerId p1, BattleSouShenCard p2, bool p3)
	{
		if (p3)
		{
			IBattleCompProcessQueue p4 = m_owner._0024sDd();
			p4._0024hAb();
			p4._0024zAb(p1, p2._0024imA(), p2._0024hmA());
			p4._0024hAb();
		}
		_0024pkA(p1, p2);
		_0024xkA(p1);
	}

	public void _0024AxC(ControllerId p1, int p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			return;
		}
		List<BattleSouShenCard> list = battlePlayerCardGroup._0024eXC();
		if (p2 < list.Count)
		{
			List<int> list2 = new List<int>();
			for (int num = list.Count - 1; num >= p2; num--)
			{
				list2.Add(list.get_Item(num)._0024imA());
			}
			battlePlayerCardGroup._0024nlA(list2, p2: false);
		}
	}

	public BattleSouShenCard _0024DxC(int p1)
	{
		return new BattleSouShenCard(p1, _0024UkA(), this);
	}

	public IBattleActorEnv _0024exC()
	{
		return m_owner as IBattleActorEnv;
	}

	public void _0024ExC(int p1)
	{
		_0024qQ.Remove(p1);
	}

	public int _0024fxC()
	{
		return m_compFight._0024jad();
	}

	public BattleType _0024FxC()
	{
		return m_owner._0024HEC();
	}

	public void _0024gxC(Func<ControllerId, BattleSouShenCard, bool> p1)
	{
		m_compEventDispatcher._0024ECd(p1);
	}

	public void _0024GxC(Func<ControllerId, BattleSouShenCard, bool> p1)
	{
		m_compEventDispatcher._0024fCd(p1);
	}

	public IBattleCompProcessQueue _0024hxC()
	{
		return m_compProcessQueue;
	}

	public PlayCardLock _0024HxC()
	{
		return m_lock;
	}

	public BattleActorSouShenMonsterRefiner _0024ixC(ControllerId p1)
	{
		return m_compActor._0024EVC(p1);
	}

	public int _0024IxC(ControllerId p1)
	{
		int num = m_compPlayerEnv4SouShenCard._0024eab(p1, SouShenCardCustomConfigDataType.SouShenCardCustomConfigDataType_InitCost);
		if (num > 0)
		{
			return num;
		}
		return ConfigDataSouShenCardGameRuleInfo.Instance.InitCost;
	}

	public int _0024jxC(ControllerId p1)
	{
		int num = m_compPlayerEnv4SouShenCard._0024eab(p1, SouShenCardCustomConfigDataType.SouShenCardCustomConfigDataType_DrawCardCount);
		if (num > 0)
		{
			return num;
		}
		return ConfigDataSouShenCardGameRuleInfo.Instance.DrawCardCount;
	}

	private bool _0024JxC()
	{
		return m_compFight._0024iad();
	}

	bool IBattlePlayerCardGroupEnv._0024DXC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JxC
		return this._0024JxC();
	}

	public int _0024kxC()
	{
		return _0024lxC(int.MaxValue);
	}

	public void _0024tWC(ControllerId p1, FightCmd p2, BattleSouShenCard p3)
	{
		int num = p3._0024hmA();
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(num);
		if (configDataSouShenMonsterCardInfo == null)
		{
			DebugUtility._0024WDb("ProcessMonsterCard:Spell card Id={1} not find", num);
		}
		else
		{
			_0024uWC(configDataSouShenMonsterCardInfo.CardEffects, p1, p2, p3);
		}
	}

	public void _0024TWC(ControllerId p1, FightCmd p2, BattleSouShenCard p3)
	{
		int num = p3._0024hmA();
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(num);
		if (configDataSouShenSpellCardInfo == null)
		{
			DebugUtility._0024WDb("ProcessSpellCard:Spell card Id={1} not find", num);
		}
		else
		{
			_0024uWC(configDataSouShenSpellCardInfo.CardEffects, p1, p2, p3);
		}
	}

	public void _0024UWC(ControllerId p1, BattleSouShenCard p2)
	{
		if (_0024vkA(p1) != null && p2._0024jmA(SouShenTag.SouShenTag_Echo))
		{
			BattleSouShenCard battleSouShenCard = _0024DxC(p2._0024hmA());
			battleSouShenCard._0024JmA(SouShenTag.SouShenTag_Temp);
			_0024dxC(p1, battleSouShenCard, SouShenCardSrcType.Get);
		}
	}

	public void _0024vWC(ControllerId p1, int p2, ISouShenBufOwner p3 = null)
	{
		_0024vkA(p1)._0024GXC(p2, p3);
	}

	public void _0024VWC(ControllerId p1, IEnumerable<int> p2, ISouShenBufOwner p3 = null)
	{
		foreach (int item in p2)
		{
			_0024vWC(p1, item, p3);
		}
	}

	public void _0024wWC(ControllerId p1, IEnumerable<int> p2, bool p3)
	{
		foreach (int item in p2)
		{
			_0024QkA(p1, item, p3);
		}
	}

	private void _0024QkA(ControllerId p1, int p2, bool p3)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		SouShenBufBase souShenBufBase = battlePlayerCardGroup._0024oLA(p2);
		if (souShenBufBase == null)
		{
			if (!p3)
			{
				DebugUtility._0024wDb("TriggerBuf failed, not buf:{0}", p2);
				return;
			}
			souShenBufBase = battlePlayerCardGroup._0024GXC(p2);
		}
		souShenBufBase._0024EkA(null);
	}

	public void _0024WWC(ControllerId p1, BattleActorBase p2)
	{
		_0024vkA(p1)._0024zLA(p2);
	}

	public void _0024xWC(ControllerId p1, int p2)
	{
		CardRecord p3 = _0024TKA(p1, null, p2, RecordType.RecordType_MonsterRefinerSpell);
		IBattleCompProcessQueue p4 = m_owner._0024sDd();
		p4._0024hAb();
		p4._0024Cbb(p1, p3);
		p4._0024hAb();
	}

	public int _0024XWC(ControllerId p1)
	{
		return _0024vkA(p1)._0024wlA();
	}

	public void _0024yWC(ControllerId p1)
	{
		_0024vkA(p1)._0024WlA();
	}

	public void _0024YWC()
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(ControllerId.ControllerId_AttackPlayer0);
		if (battlePlayerCardGroup != null)
		{
			BattlePlayerCardGroup battlePlayerCardGroup2 = _0024vkA(ControllerId.ControllerId_DefendPlayer0);
			if (battlePlayerCardGroup2 != null)
			{
				List<BattleSouShenCard> list = battlePlayerCardGroup._0024CLA();
				List<BattleSouShenCard> list2 = battlePlayerCardGroup2._0024CLA();
				_0024OkA(battlePlayerCardGroup, list2);
				_0024OkA(battlePlayerCardGroup2, list);
				m_compProcessQueue._0024Ebb(ControllerId.ControllerId_AttackPlayer0, list, list2);
				m_compProcessQueue._0024Ebb(ControllerId.ControllerId_DefendPlayer0, list2, list);
				m_compProcessQueue._0024REC();
			}
		}
	}

	public BattleSouShenCard _0024zWC(ControllerId p1, int p2)
	{
		return _0024vkA(p1)?._0024aLA(p2);
	}

	public BattleSouShenCard _0024ZWC(ControllerId p1, int p2)
	{
		return _0024vkA(p1)?._0024dLA(p2);
	}

	public void _0024axC(ControllerId p1, BattleSouShenCard p2, BattleSouShenCard p3)
	{
		_0024vkA(p1)?._0024eLA(p2, p3);
	}

	private void _0024rkA(ControllerId p1, BattleSouShenCard p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null || !p2._0024jmA(SouShenTag.SouShenTag_Mix))
		{
			return;
		}
		List<int> souShenCardMixIds = ConfigDataLoader.Instance.GetSouShenCardMixIds(p2._0024hmA());
		Dictionary<int, int> dictionary = battlePlayerCardGroup._0024AmA();
		foreach (int item in souShenCardMixIds)
		{
			bool flag = true;
			ConfigDataSouShenCardMixInfo configDataSouShenCardMixInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardMixInfo(item);
			foreach (KeyValuePair<int, int> item2 in configDataSouShenCardMixInfo.GetMixCardCountDict())
			{
				if (!dictionary.ContainsKey(item2.Key) || dictionary.get_Item(item2.Key) < item2.Value)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			List<BattleSouShenCard> list = new List<BattleSouShenCard>();
			foreach (int cardId in configDataSouShenCardMixInfo.CardIds)
			{
				BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024qlA(cardId);
				if (battleSouShenCard != null)
				{
					list.Add(battleSouShenCard);
				}
			}
			m_compProcessQueue._0024bbb(p1, SouShenCardRemoveSrcType.Mix, list);
			_0024CxC(p1, configDataSouShenCardMixInfo.MixedCardId, SouShenCardSrcType.BattleSceneAction);
			break;
		}
	}

	private void _0024RkA()
	{
		_0024PQ = new BattleRecordSouShenCardExtraInfo();
		m_compRecord._0024YBd().m_extraInfo = _0024PQ;
	}

	private void _0024skA(ControllerId p1, List<int> p2, List<int> p3, List<int> p4)
	{
		if (_0024PQ != null && _0024PQ._0024pfb(p1) == null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = new BattleRecordSouShenCardExtraInfo.SouShenCardRecord();
			souShenCardRecord.ControllerId = p1;
			souShenCardRecord.ExchangeCardList.AddRange(p2);
			souShenCardRecord.InitHandCardList.AddRange(p3);
			souShenCardRecord.AfterExchangeHandCardList.AddRange(p4);
			_0024PQ.m_playerCardRecords.Add(souShenCardRecord);
		}
	}

	private BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord _0024SkA(BattleRecordSouShenCardExtraInfo.SouShenCardRecord p1)
	{
		int turn = _0024fxC();
		BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord souShenCardTurnRecord = p1.EachTurnCardRecordList.FirstOrDefault((BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord souShenCardTurnRecord2) => souShenCardTurnRecord2.Turn == turn);
		if (souShenCardTurnRecord == null)
		{
			souShenCardTurnRecord = new BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord
			{
				Turn = turn
			};
			p1.EachTurnCardRecordList.Add(souShenCardTurnRecord);
		}
		return souShenCardTurnRecord;
	}

	private void _0024tkA(ControllerId p1, int p2)
	{
		if (_0024PQ != null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = _0024PQ._0024pfb(p1);
			if (souShenCardRecord != null)
			{
				_0024SkA(souShenCardRecord).GetCards.Add(p2);
			}
		}
	}

	private void _0024TkA(ControllerId p1, int p2)
	{
		if (_0024PQ != null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = _0024PQ._0024pfb(p1);
			if (souShenCardRecord != null)
			{
				_0024SkA(souShenCardRecord).PlayCards.Add(p2);
			}
		}
	}

	private void _0024ukA(ControllerId p1)
	{
		if (_0024PQ != null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = _0024PQ._0024pfb(p1);
			if (souShenCardRecord != null)
			{
				_0024SkA(souShenCardRecord).RemainMana = _0024DWC(p1);
			}
		}
	}

	public List<BattleSouShenCard> _0024AWC(ControllerId p1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		return battlePlayerCardGroup._0024eXC();
	}

	public BattleSouShenCard _0024bWC(ControllerId p1, int p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("GetHandCardInfo, no controller:{0}", p1);
			return null;
		}
		return battlePlayerCardGroup._0024YlA(p2);
	}

	public BattleSouShenCard _0024BWC(ControllerId p1, int p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("GetCardInstanceInfo, no controller:{0}", p1);
			return null;
		}
		BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024YlA(p2);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024bLA(p2);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024ylA(p2);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024ALA(p2);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024BLA(p2);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		return null;
	}

	public BattleActorBase _0024cWC(ControllerId p1, int p2)
	{
		BattleActorBase value = null;
		if (_0024qQ.TryGetValue(p2, out value))
		{
			return value;
		}
		m_compBasic._0024DEC(p1: true);
		try
		{
			BattleSouShenCard battleSouShenCard = _0024BWC(p1, p2);
			if (battleSouShenCard == null)
			{
				return null;
			}
			if (battleSouShenCard._0024ImA() == SouShenCardType.SouShenCardType_Monster)
			{
				value = m_compActor._0024GVC(battleSouShenCard);
			}
			else if (battleSouShenCard._0024ImA() == SouShenCardType.SouShenCardType_Character)
			{
				value = m_compActor._0024FVC(battleSouShenCard);
			}
			if (value != null)
			{
				_0024qQ.Add(p2, value);
			}
		}
		finally
		{
			m_compBasic._0024DEC(p1: false);
		}
		return value;
	}

	public int _0024CWC(ControllerId p1)
	{
		return _0024vkA(p1)?.LibCardCount ?? 0;
	}

	public List<BattleSouShenCard> _0024KxC(int p1, Predicate<ConfigDataSouShenCardInfo> p2)
	{
		List<ConfigDataSouShenCardInfo> list = SouShenHelper._0024gMb(p2);
		List<BattleSouShenCard> list2 = new List<BattleSouShenCard>();
		if (list.Count > 0)
		{
			for (int num = p1; num > 0; num--)
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = list.get_Item(_0024lxC(list.Count));
				BattleSouShenCard item = _0024DxC(configDataSouShenCardInfo.ID);
				list2.Add(item);
			}
		}
		return list2;
	}

	private int _0024UkA()
	{
		return _0024pQ++;
	}

	private BattlePlayerCardGroup _0024vkA(ControllerId p1)
	{
		if (_0024OQ.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	private BattlePlayerCardGroup _0024VkA(ControllerId p1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			battlePlayerCardGroup = new BattlePlayerCardGroup(p1, null, this);
			_0024OQ.Add(p1, battlePlayerCardGroup);
		}
		return battlePlayerCardGroup;
	}

	private BattlePlayerCardGroup _0024wkA(ControllerId p1)
	{
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024OQ)
		{
			if (item.Key != p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	private ControllerId _0024WkA(ControllerId p1)
	{
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024OQ)
		{
			if (item.Key != p1)
			{
				return item.Key;
			}
		}
		return ControllerId.ControllerId_None;
	}

	public int _0024lxC(int p1)
	{
		return m_compBasic._0024aEC(p1);
	}

	private void _0024xkA(ControllerId p1)
	{
		BattleEventOnSouShenMilling p2 = new BattleEventOnSouShenMilling(p1);
		m_compFight._0024fad(p2);
		m_compFight._0024wAd(p2);
	}

	private void _0024XkA(ControllerId p1)
	{
		BattleEventOnSouShenEndTurn p2 = new BattleEventOnSouShenEndTurn(p1);
		m_compFight._0024wAd(p2);
	}

	public FightCmd _0024bxC(ControllerId p1, BattleActorChar p2)
	{
		bool p3 = false;
		if (_0024ykA(p1))
		{
			FightCmd fightCmd = _0024ZkA(p1, out p3);
			if (fightCmd != null)
			{
				DebugUtility._0024VDb("GenPlayCardCmd4NpcTeam controllerId:{0} cmd={1}", p1, fightCmd.ToString());
				return fightCmd;
			}
		}
		return _0024DKA(p1, p2, p3);
	}

	protected bool _0024ykA(ControllerId p1)
	{
		if (p1 != ControllerId.ControllerId_DefendPlayer0 || m_battleTurnNpcCardActionDic.Count <= 0)
		{
			return m_controllerNpcCardActionDic.ContainsKey(p1);
		}
		return true;
	}

	protected void _0024YkA(ControllerId p1, SouShenCardGroupInfo p2)
	{
		if (p1 != ControllerId.ControllerId_DefendPlayer0)
		{
			return;
		}
		int p3 = p2._0024Wmb();
		ConfigDataSouShenMonsterRefinerNPCInfo souShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetSouShenMonsterRefinerNPCInfo(p3);
		if (souShenMonsterRefinerNPCInfo == null)
		{
			return;
		}
		List<BattleSouShenNpcCardActionInfo> list = new List<BattleSouShenNpcCardActionInfo>();
		int num = 0;
		foreach (int npcCardActionId in souShenMonsterRefinerNPCInfo.NpcCardActionIdList)
		{
			BattleSouShenNpcCardActionInfo battleSouShenNpcCardActionInfo = new BattleSouShenNpcCardActionInfo(npcCardActionId);
			SouShenBattlePlayerCardActionType souShenBattlePlayerCardActionType = battleSouShenNpcCardActionInfo._0024glA();
			if (souShenBattlePlayerCardActionType != SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_None)
			{
				list.Add(battleSouShenNpcCardActionInfo);
				if (souShenBattlePlayerCardActionType == SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCardEnd || souShenBattlePlayerCardActionType == SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_EndTurn)
				{
					m_battleTurnNpcCardActionDic.set_Item(num, list);
					list = new List<BattleSouShenNpcCardActionInfo>();
					num++;
				}
			}
		}
		if (list.Count != 0)
		{
			m_battleTurnNpcCardActionDic.set_Item(num, list);
		}
	}

	private List<BattleSouShenNpcCardActionInfo> _0024zkA(ControllerId p1)
	{
		int key = m_compFight._0024jad();
		List<BattleSouShenNpcCardActionInfo> value = null;
		if (m_battleTurnNpcCardActionDic.TryGetValue(key, out value))
		{
			return value;
		}
		if (m_controllerNpcCardActionDic.TryGetValue(p1, out value))
		{
			return value;
		}
		return null;
	}

	private FightCmd _0024ZkA(ControllerId p1, out bool p2)
	{
		int num = m_compFight._0024jad();
		p2 = false;
		List<BattleSouShenNpcCardActionInfo> list = _0024zkA(p1);
		if (list == null)
		{
			return null;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024EVC(p1);
		BattleTeamBase battleTeamBase = m_compActor._0024LVC(p1);
		foreach (BattleSouShenNpcCardActionInfo item in list)
		{
			if (item.Triggered)
			{
				continue;
			}
			item.Triggered = true;
			ConfigDataSouShenBattlePlayerCardActionInfo conf = item.Conf;
			List<GridPosition> list2 = _0024aKA(p1, conf);
			Grid2D grid2D = Grid2D.Null;
			Grid2D grid2D2 = Grid2D.Null;
			if (list2.Count >= 1)
			{
				grid2D = list2.get_Item(0)._0024YH();
			}
			if (list2.Count >= 2)
			{
				grid2D2 = list2.get_Item(1)._0024YH();
			}
			switch (item._0024glA())
			{
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCard:
			{
				if (conf.Param1.Count == 0)
				{
					DebugUtility._0024WDb("GenPlayCardCmd4NpcTeam actionId:{0} param1 is empty.", item.Id);
					break;
				}
				int p4 = conf.Param1.get_Item(0);
				BattleSouShenCard battleSouShenCard = _0024vkA(p1)._0024zlA(p4);
				if (battleSouShenCard == null)
				{
					DebugUtility._0024WDb("GenPlayCardCmd4NpcTeam actionId:{0} param1 card not find.", item.Id);
					break;
				}
				int p5 = _0024eKA(p1, battleSouShenCard);
				return FightCmdGenerator._0024qib(battleTeamBase._0024VHA(), battleActorSouShenMonsterRefiner._0024wgC(), battleSouShenCard._0024imA(), p5, num, grid2D, grid2D2);
			}
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_EndTurn:
				return FightCmdGenerator._0024Qib(battleTeamBase._0024vHA(), battleTeamBase._0024VHA(), num);
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_CastMonsterRefinerSpell:
				return FightCmdGenerator._0024rib(battleTeamBase._0024VHA(), battleActorSouShenMonsterRefiner._0024wgC(), _0024EKA(battleActorSouShenMonsterRefiner), num, grid2D, grid2D2);
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCardEnd:
				p2 = true;
				return null;
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_BattleWin:
			{
				if (conf.Param1.Count == 0)
				{
					DebugUtility._0024WDb("GenPlayCardCmd4NpcTeam actionId:{0} param1 is empty.", item.Id);
					break;
				}
				BattleTeamType p3 = (BattleTeamType)conf.Param1.get_Item(0);
				m_owner._0024WDd()._0024nbd(p3);
				return null;
			}
			}
		}
		p2 = true;
		return null;
	}

	private List<GridPosition> _0024aKA(ControllerId p1, ConfigDataSouShenBattlePlayerCardActionInfo p2)
	{
		if (p2.PosSelectType != SouShenCardEffectSelectType.SouShenCardEffectSelectType_None)
		{
			GridPosition gridPosition = null;
			switch (p2.PosSelectType)
			{
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxPhysicAttackEnemy:
				gridPosition = _0024AKA<Fix64>(p1, "GetAttack", p3: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxMagicAttackEnemy:
				gridPosition = _0024AKA<Fix64>(p1, "GetSpirit", p3: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxAttackEnemy:
				gridPosition = _0024cKA(p1);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MinHpEnemy:
				gridPosition = _0024AKA<int>(p1, "GetCurrHp", p3: false);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxHpEnemy:
				gridPosition = _0024AKA<int>(p1, "GetCurrHp", p3: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MinHpPercentEnemy:
				gridPosition = _0024AKA<int>(p1, "GetHpPercent", p3: false);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxHpPercentEnemy:
				gridPosition = _0024AKA<int>(p1, "GetHpPercent", p3: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MoreTargetCount:
				gridPosition = _0024CKA(p1, p2);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_SuitablePlayCharacterPos:
				gridPosition = _0024dKA(p1, p2);
				break;
			}
			if (gridPosition != null)
			{
				return new List<GridPosition> { gridPosition };
			}
		}
		return p2.PosParam;
	}

	private GridPosition _0024AKA<T>(ControllerId p1, string p2, bool p3) where T : IComparable<T>
	{
		MethodInfo method = typeof(BattleActorChar).GetMethod(p2);
		if (method != null)
		{
			BattleActorChar battleActorChar = _0024bKA<T>(p1, method, p3);
			if (battleActorChar != null)
			{
				return battleActorChar._0024GGC()._0024zH();
			}
		}
		return GridPosition.Zero;
	}

	private BattleActorChar _0024bKA<T>(ControllerId p1, MethodInfo p2, bool p3) where T : IComparable<T>
	{
		FieldInfo field = typeof(T).GetField("MinValue");
		if (field == null)
		{
			return null;
		}
		FieldInfo field2 = typeof(T).GetField("MaxValue");
		if (field2 == null)
		{
			return null;
		}
		object obj = null;
		T val = (T)field.GetValue(obj);
		T val2 = (T)field2.GetValue(obj);
		T other = (p3 ? val : val2);
		BattleActorChar result = null;
		foreach (BattleActorChar item in _0024BKA(p1))
		{
			T val3 = (T)p2.Invoke(item, null);
			if (p3)
			{
				if (val3.CompareTo(other) > 0)
				{
					other = val3;
					result = item;
				}
			}
			else if (val3.CompareTo(other) < 0)
			{
				other = val3;
				result = item;
			}
		}
		return result;
	}

	private IEnumerable<BattleActorChar> _0024BKA(ControllerId p1)
	{
		foreach (BattleActorChar item in m_compActor._0024QVC())
		{
			if (item._0024sKC() != p1)
			{
				yield return item;
			}
		}
	}

	private GridPosition _0024cKA(ControllerId p1)
	{
		Fix64 fix = Fix64.MinValue;
		GridPosition result = GridPosition.Zero;
		MethodInfo method = typeof(BattleActorChar).GetMethod("GetAttack");
		if (method != null)
		{
			BattleActorChar battleActorChar = _0024bKA<Fix64>(p1, method, p3: true);
			if (battleActorChar != null)
			{
				fix = battleActorChar.GetAttack();
				result = battleActorChar._0024GGC()._0024zH();
			}
		}
		MethodInfo method2 = typeof(BattleActorChar).GetMethod("GetSpirit");
		if (method2 != null)
		{
			BattleActorChar battleActorChar2 = _0024bKA<Fix64>(p1, method2, p3: true);
			if (battleActorChar2 != null && battleActorChar2.GetSpirit() > fix)
			{
				result = battleActorChar2._0024GGC()._0024zH();
			}
		}
		return result;
	}

	private GridPosition _0024CKA(ControllerId p1, ConfigDataSouShenBattlePlayerCardActionInfo p2)
	{
		if (p2.ActionType == SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCard)
		{
			int p3 = p2.Param1.get_Item(0);
			BattleSouShenCard battleSouShenCard = _0024vkA(p1)._0024zlA(p3);
			if (battleSouShenCard == null)
			{
				DebugUtility._0024WDb("GetMoreTargetCountPos actionId:{0} param1 card not find.", p2.ID);
			}
			else if (SouShenHelper._0024fMb(battleSouShenCard._0024hmA()))
			{
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024EVC(p1);
				if (battleActorSouShenMonsterRefiner != null && m_compFight._0024UZC(p1, battleSouShenCard._0024imA(), out var _, out var p5) && p5 != null && p5.Any())
				{
					return m_compFight._0024TZC(battleActorSouShenMonsterRefiner, battleSouShenCard, p5)._0024zH();
				}
			}
		}
		return GridPosition.Zero;
	}

	private GridPosition _0024dKA(ControllerId p1, ConfigDataSouShenBattlePlayerCardActionInfo p2)
	{
		if (p2.ActionType == SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCard)
		{
			int num = p2.Param1.get_Item(0);
			BattleSouShenCard battleSouShenCard = _0024vkA(p1)._0024zlA(num);
			if (battleSouShenCard == null)
			{
				DebugUtility._0024WDb("GetSuitablePlayCharacterPos actionId:{0} param1 card:{1} not find.", p2.ID, num);
			}
			else if (battleSouShenCard._0024ImA() != SouShenCardType.SouShenCardType_Character && battleSouShenCard._0024ImA() != SouShenCardType.SouShenCardType_Monster)
			{
				DebugUtility._0024WDb("GetSuitablePlayCharacterPos actionId:{0} param1 card:{1} error type", p2.ID, num);
			}
			else
			{
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024EVC(p1);
				if (battleActorSouShenMonsterRefiner != null && m_compFight._0024UZC(p1, battleSouShenCard._0024imA(), out var _, out var p4) && p4 != null && p4.Any())
				{
					return _0024gKA(p1, battleSouShenCard, p4, battleActorSouShenMonsterRefiner)._0024zH();
				}
			}
		}
		return GridPosition.Zero;
	}

	private FightCmd _0024DKA(ControllerId p1, BattleActorChar p2, bool p3)
	{
		if (p1 == ControllerId.ControllerId_None)
		{
			return null;
		}
		BattleTeamBase battleTeamBase = m_compActor._0024LVC(p1);
		if (p2 == null)
		{
			return FightCmdGenerator._0024Qib(battleTeamBase._0024vHA(), battleTeamBase._0024VHA(), _0024fxC());
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return null;
		}
		Grid2D grid2D = Grid2D.Null;
		Grid2D grid2D2 = Grid2D.Null;
		if (!p3 && battleActorSouShenMonsterRefiner._0024KHA(out var p4))
		{
			if (m_compFight._0024wZC(p1, out p4, out var p5) && p5 != null && p5.Any())
			{
				grid2D = _0024GKA(p1, p5, battleActorSouShenMonsterRefiner);
			}
			if (m_compFight._0024Cad(p1, grid2D, grid2D2, out p4))
			{
				return FightCmdGenerator._0024rib(battleTeamBase._0024VHA(), battleActorSouShenMonsterRefiner._0024wgC(), _0024EKA(battleActorSouShenMonsterRefiner), _0024fxC(), grid2D, grid2D2);
			}
		}
		if (!p3)
		{
			foreach (BattleSouShenCard item in _0024vkA(p1)._0024bmA())
			{
				int num = item._0024imA();
				if (m_compFight._0024aad(p1, num, out p4))
				{
					grid2D = Grid2D.Null;
					grid2D2 = Grid2D.Null;
					bool flag = item._0024ImA() == SouShenCardType.SouShenCardType_Character || item._0024ImA() == SouShenCardType.SouShenCardType_Monster;
					if (m_compFight._0024UZC(p1, num, out p4, out var p6) && p6 != null && p6.Any())
					{
						grid2D = _0024gKA(p1, item, p6, battleActorSouShenMonsterRefiner);
					}
					if (Grid2D._0024HFb(grid2D, Grid2D.Null) && !flag && m_compFight._0024yZC(p1, num) > 1 && m_compFight._0024vZC(p1, num, grid2D, out p4, out p6))
					{
						grid2D2 = _0024fKA(p6, battleActorSouShenMonsterRefiner);
					}
					if (m_compFight._0024Aad(p1, num, grid2D, grid2D2, out p4))
					{
						int p7 = _0024eKA(p1, item);
						return FightCmdGenerator._0024qib(battleTeamBase._0024VHA(), battleActorSouShenMonsterRefiner._0024wgC(), num, p7, _0024fxC(), grid2D, grid2D2);
					}
				}
			}
		}
		if (p2._0024HJC())
		{
			return FightCmdGenerator._0024Qib(battleTeamBase._0024vHA(), battleTeamBase._0024VHA(), _0024fxC());
		}
		return null;
	}

	private int _0024eKA(ControllerId p1, BattleSouShenCard p2)
	{
		int result = 0;
		if (p2._0024NmA())
		{
			List<int> list = _0024kWC(p1, p2);
			if (list != null && list.Count != 0)
			{
				result = list.get_Item(0);
			}
		}
		return result;
	}

	private int _0024EKA(BattleActorSouShenMonsterRefiner p1)
	{
		int result = 0;
		if (p1 != null && p1._0024sHA())
		{
			List<int> list = p1._0024tHA();
			if (list != null && list.Count != 0)
			{
				result = list.get_Item(0);
			}
		}
		return result;
	}

	private Grid2D _0024fKA(List<Grid2D> p1, BattleActorBase p2)
	{
		Grid2D result = Grid2D.Null;
		int num = int.MinValue;
		foreach (Grid2D item in p1)
		{
			int num2 = Grid2D._0024gFb(item, p2._0024GGC());
			if (num2 > num)
			{
				result = item;
				num = num2;
			}
		}
		return result;
	}

	private Grid2D _0024FKA(ControllerId p1, CharacterPlaceType p2, List<Grid2D> p3)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024EVC(p1);
		BattleActorBase battleActorBase = m_compActor._0024HVC(p1);
		Grid2D grid2D = battleActorSouShenMonsterRefiner._0024GGC();
		Grid2D enemyBaseGrid = battleActorBase._0024GGC();
		int num = Math.Abs(grid2D.X - enemyBaseGrid.X);
		int num2 = Math.Abs(grid2D.Y - enemyBaseGrid.Y);
		bool flag = num >= num2;
		bool findXMin = false;
		bool findYMin = false;
		bool findXMax = false;
		bool flag2 = false;
		if (flag)
		{
			findXMin = grid2D.X >= enemyBaseGrid.X;
			findXMax = !findXMin;
		}
		else
		{
			findYMin = grid2D.Y >= enemyBaseGrid.Y;
			flag2 = !findYMin;
		}
		List<Grid2D> list = new List<Grid2D>();
		switch (p2)
		{
		case CharacterPlaceType.CharacterPlaceType_Attack:
			list.AddRange(p3);
			break;
		case CharacterPlaceType.CharacterPlaceType_Defence:
		{
			List<BattleActorBase> list2 = battleActorBase._0024cGC()._0024yHA();
			BattleActorBase battleActorBase2 = null;
			foreach (BattleActorBase item in list2)
			{
				if (item != battleActorBase)
				{
					if (battleActorBase2 == null)
					{
						battleActorBase2 = item;
					}
					else if ((findXMin && battleActorBase2._0024GGC().X < item._0024GGC().X) || (findXMax && battleActorBase2._0024GGC().X > item._0024GGC().X) || (findYMin && battleActorBase2._0024GGC().Y < item._0024GGC().Y) || (flag2 && battleActorBase2._0024GGC().Y > item._0024GGC().Y))
					{
						battleActorBase2 = item;
					}
				}
			}
			if (battleActorBase2 != null)
			{
				Grid2D testGrid = battleActorBase2._0024GGC();
				if ((findXMin && p3.FindIndex((Grid2D grid2D2) => grid2D2.X <= testGrid.X) >= 0) || (findXMax && p3.FindIndex((Grid2D grid2D2) => grid2D2.X >= testGrid.X) >= 0) || (findYMin && p3.FindIndex((Grid2D grid2D2) => grid2D2.Y <= testGrid.Y) >= 0) || (flag2 && p3.FindIndex((Grid2D grid2D2) => grid2D2.Y >= testGrid.Y) >= 0))
				{
					enemyBaseGrid = testGrid;
				}
				foreach (Grid2D item2 in p3)
				{
					if (findXMin)
					{
						if (item2.X > enemyBaseGrid.X)
						{
							list.Add(item2);
						}
					}
					else if (findXMax)
					{
						if (item2.X < enemyBaseGrid.X)
						{
							list.Add(item2);
						}
					}
					else if (findYMin)
					{
						if (item2.Y > enemyBaseGrid.Y)
						{
							list.Add(item2);
						}
					}
					else if (item2.Y < enemyBaseGrid.Y)
					{
						list.Add(item2);
					}
				}
			}
			else
			{
				list.AddRange(p3);
			}
			if (list.Count == 0)
			{
				list.AddRange(p3);
			}
			break;
		}
		}
		list.Sort((Grid2D grid2D2, Grid2D grid2D3) =>
		{
			if (findXMin)
			{
				if (grid2D2.X < grid2D3.X)
				{
					return -1;
				}
				if (grid2D2.X > grid2D3.X)
				{
					return 1;
				}
				int num3 = Math.Abs(grid2D2.Y - enemyBaseGrid.Y) - Math.Abs(grid2D3.Y - enemyBaseGrid.Y);
				if (num3 != 0)
				{
					return num3;
				}
				return grid2D2.Y - grid2D3.Y;
			}
			if (findXMax)
			{
				if (grid2D2.X < grid2D3.X)
				{
					return 1;
				}
				if (grid2D2.X > grid2D3.X)
				{
					return -1;
				}
				int num4 = Math.Abs(grid2D3.Y - enemyBaseGrid.Y) - Math.Abs(grid2D2.Y - enemyBaseGrid.Y);
				if (num4 != 0)
				{
					return num4;
				}
				return grid2D2.Y - grid2D3.Y;
			}
			if (findYMin)
			{
				if (grid2D2.Y < grid2D3.Y)
				{
					return -1;
				}
				if (grid2D2.Y > grid2D3.Y)
				{
					return 1;
				}
				int num5 = Math.Abs(grid2D2.X - enemyBaseGrid.X) - Math.Abs(grid2D3.X - enemyBaseGrid.X);
				if (num5 != 0)
				{
					return num5;
				}
				return grid2D2.X - grid2D3.X;
			}
			if (grid2D2.Y < grid2D3.Y)
			{
				return 1;
			}
			if (grid2D2.Y > grid2D3.Y)
			{
				return -1;
			}
			int num6 = Math.Abs(grid2D3.X - enemyBaseGrid.X) - Math.Abs(grid2D2.X - enemyBaseGrid.X);
			return (num6 != 0) ? num6 : (grid2D2.X - grid2D3.X);
		});
		return list.First();
	}

	private Grid2D _0024gKA(ControllerId p1, BattleSouShenCard p2, List<Grid2D> p3, BattleActorSouShenMonsterRefiner p4)
	{
		if (p2._0024ImA() == SouShenCardType.SouShenCardType_Character || p2._0024ImA() == SouShenCardType.SouShenCardType_Monster)
		{
			CharacterPlaceType characterPlaceType = p4._0024MHA().CharacterPlaceType;
			return _0024FKA(p1, characterPlaceType, p3);
		}
		if (SouShenHelper._0024fMb(p2._0024hmA()))
		{
			return m_compFight._0024TZC(p4, p2, p3);
		}
		return _0024fKA(p3, p4);
	}

	private Grid2D _0024GKA(ControllerId p1, List<Grid2D> p2, BattleActorSouShenMonsterRefiner p3)
	{
		if (SouShenHelper._0024FMb(p3._0024LHA()))
		{
			return m_compFight._0024uZC(p3, p3._0024LHA(), p2);
		}
		return _0024fKA(p2, p3);
	}

	public void _0024LxC(ControllerId p1, int p2)
	{
		if (!m_controllerNpcCardActionDic.TryGetValue(p1, out var value))
		{
			value = new List<BattleSouShenNpcCardActionInfo>();
			m_controllerNpcCardActionDic.Add(p1, value);
		}
		BattleSouShenNpcCardActionInfo item = new BattleSouShenNpcCardActionInfo(p2);
		value.Add(item);
	}

	public void _0024mxC(IEnumerable<int> p1, ControllerId p2, FightCmd p3, BattleSouShenCard p4)
	{
		_0024uWC(p1, p2, p3, p4);
	}

	public void _0024MxC(ControllerId p1, int p2)
	{
		_0024nxC(p1, p2, null, null);
	}

	public void _0024uWC(IEnumerable<int> p1, ControllerId p2, FightCmd p3, BattleSouShenCard p4, BattleActorSouShenMonsterRefiner p5 = null)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (int item in p1)
		{
			_0024nxC(p2, item, p3, p4, p5);
		}
	}

	public void _0024nxC(ControllerId p1, int p2, FightCmd p3, BattleSouShenCard p4, BattleActorSouShenMonsterRefiner p5 = null)
	{
		ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(p2);
		if (configDataSouShenEffectInfo != null)
		{
			int p6 = p3?.m_param1 ?? 0;
			int p7 = p3?.m_param2 ?? 0;
			switch (configDataSouShenEffectInfo.EffectType)
			{
			case SouShenEffectType.SouShenEffectType_RandomCardCostFix:
				_0024hKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_CastSkill:
				_0024HKA(p1, configDataSouShenEffectInfo, p6, p7);
				return;
			case SouShenEffectType.SouShenEffectType_AttachActorBuf:
				_0024iKA(p1, configDataSouShenEffectInfo, p6);
				return;
			case SouShenEffectType.SouShenEffectType_AttachCardBuf:
				_0024IKA(p1, configDataSouShenEffectInfo, p4);
				return;
			case SouShenEffectType.SouShenEffectType_DrawCard:
				_0024jKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_SpecifyDrawCard:
				_0024JKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_AddManaPoint:
				_0024kKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_PutCardIntoHand:
				_0024KKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_CopyActorWithCost:
				_0024lKA(p1, configDataSouShenEffectInfo, p6);
				return;
			case SouShenEffectType.SouShenEffectType_RandomCopyCardFromDeck:
				_0024LKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_RandomCopyCardFromAll:
				_0024mKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_RedrawAllHandCard:
				_0024MKA(p1, configDataSouShenEffectInfo, p4);
				return;
			case SouShenEffectType.SouShenEffectType_GainCardBySkillKillNum:
				_0024nKA(p1, configDataSouShenEffectInfo, p4);
				return;
			case SouShenEffectType.SouShenEffectType_MonsterPouch:
				_0024NKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_MinionDissuade:
				_0024oKA(p1, configDataSouShenEffectInfo, p6);
				return;
			case SouShenEffectType.SouShenEffectType_TakeOpponentHandCardByMaxCostAndPutIntoLib:
				_0024OKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_PutCardIntoLib:
				_0024pKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_GetCardFromPool:
				_0024PKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_DisperseMonsterTalentBuf:
				_0024qKA(p1, configDataSouShenEffectInfo, p6);
				return;
			case SouShenEffectType.SouShenEffectType_Discover:
				_0024QKA(p1, p4, p3, p5);
				return;
			case SouShenEffectType.SouShenEffectType_AddDrawCardNum:
				_0024rKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_SetHandCardMax:
				_0024RKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_SetManaPointMax:
				_0024sKA(p1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_AttachCardBufToCharacter:
				_0024SKA(p1, configDataSouShenEffectInfo, p6);
				return;
			}
			DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectPipeline EffectType not implementation. id:{0} type:{1}", p2, configDataSouShenEffectInfo.EffectType);
		}
	}

	private void _0024hKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		NumericalALG p3 = (NumericalALG)p2.P1;
		int p4 = p2.P2;
		int p5 = p2.P3;
		SouShenCardType cardType = (SouShenCardType)p2.P4;
		SouShenTag tag = (SouShenTag)p2.P5;
		int p6 = p2.P6;
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			return;
		}
		bool needFilterZeroCost = p3 == NumericalALG.NumericalALG_Add && p4 < 0;
		Predicate<BattleSouShenCard> p7 = (BattleSouShenCard battleSouShenCard) => (!needFilterZeroCost || !(battleSouShenCard._0024LmA() == Fix64.Zero)) && battleSouShenCard._0024OmA(cardType, tag);
		IEnumerable<BattleSouShenCard> enumerable = EnumerableEmptyRefs.EmptySouShenCardList;
		switch (p6)
		{
		case 1:
			enumerable = battlePlayerCardGroup._0024JlA(p5, p7);
			break;
		case 2:
			enumerable = battlePlayerCardGroup._0024klA(p5, p7);
			break;
		default:
			DebugUtility._0024WDb("EffectForCardCostFix not support cardSource:{0}", p6);
			break;
		}
		IBattleCompProcessQueue p8 = m_owner._0024sDd();
		p8._0024hAb();
		foreach (BattleSouShenCard item in enumerable)
		{
			item._0024rmA(NumericalId.NumericalId_CardCost, p3, new Fix64(p4));
			if (p6 == 1)
			{
				p8._0024Bbb(p1, item, p4);
			}
		}
		p8._0024hAb();
	}

	private void _0024HKA(ControllerId p1, ConfigDataSouShenEffectInfo p2, int p3, int p4)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			DebugUtility._0024WDb("EffectForCastSkill, no monster refiner :{0}", p1);
			return;
		}
		int p5 = p2.P1;
		ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024XiC(p5);
		Grid2D p6 = ((actorSkillBase == null || !actorSkillBase._0024tCA()) ? new Grid2D(p3) : battleActorSouShenMonsterRefiner._0024GGC());
		if (!battleActorSouShenMonsterRefiner._0024FkC(p5, p6, new Grid2D(p4), out var p7))
		{
			DebugUtility._0024WDb($"EffectForCastSkill Error controllerId:{p1}, skillId:{p5}, param1:{p3}, errCode:{p7}");
		}
		battleActorSouShenMonsterRefiner._0024yiC(p5);
	}

	private void _0024iKA(ControllerId p1, ConfigDataSouShenEffectInfo p2, int p3)
	{
		Grid2D grid2D = new Grid2D(p3);
		BattleActorChar battleActorChar = m_compActor._0024UVC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForAttachActorBuf target is null. grid:{0}", grid2D);
		}
		else
		{
			battleActorChar._0024AHC(p2.P1, 1, -1, BufSrcType.SouShenCard, null, null, null, null);
		}
	}

	private void _0024IKA(ControllerId p1, ConfigDataSouShenEffectInfo p2, BattleSouShenCard p3)
	{
		int p4 = p2.P1;
		((p2.P2 == 0) ? _0024vkA(p1) : _0024wkA(p1))?._0024GXC(p4, p3);
	}

	private void _0024jKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		int p3 = p2.P1;
		ControllerId p4 = ((p2.P2 == 0) ? p1 : _0024WkA(p1));
		_0024cxC(p4, DrawCardLocation.Top, p3);
	}

	private void _0024JKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		int p3 = p2.P1;
		SouShenCardType type = (SouShenCardType)p2.P2;
		SouShenTag tag = (SouShenTag)p2.P3;
		DrawCardLocation p4 = (DrawCardLocation)p2.P4;
		_0024cxC(p1, p4, p3, p4: false, (BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024OmA(type, tag));
	}

	private void _0024kKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		_0024vkA(p1)?._0024iLA(p2.P1);
	}

	private void _0024KKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		for (int i = 0; i < p2.P2; i++)
		{
			BattleSouShenCard p3 = _0024DxC(p2.P1);
			_0024dxC(p1, p3, SouShenCardSrcType.Get);
		}
	}

	private void _0024lKA(ControllerId p1, ConfigDataSouShenEffectInfo p2, int p3)
	{
		int p4 = p2.P1;
		Grid2D grid2D = new Grid2D(p3);
		BattleActorChar battleActorChar = m_compActor._0024UVC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForCopyActorAndSetCost target is null. grid:{0}", grid2D);
			return;
		}
		if (!(battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForCopyActorAndSetCost target is not soushen actor. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024hHA();
		if (battleSouShenCard == null)
		{
			DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForCopyActorAndSetCost target card null. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard2 = _0024DxC(battleSouShenCard._0024hmA());
		if (battleSouShenCard2._0024KmA() is SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo)
		{
			souShenCharacterSimpleCardInfo._0024NMb(battleActorSouShenCharacterBase._0024giC(), battleActorSouShenCharacterBase._0024JiC());
			souShenCharacterSimpleCardInfo.SkinId = battleActorSouShenCharacterBase._0024JJC();
		}
		DebugUtility._0024VDb("EffectForCopyActorAndSetCost add card {0} instanceId {1}", battleSouShenCard._0024hmA(), battleSouShenCard2._0024imA());
		_0024dxC(p1, battleSouShenCard2, SouShenCardSrcType.Get);
		if (p4 >= 0)
		{
			battleSouShenCard2._0024rmA(NumericalId.NumericalId_CardCost, NumericalALG.NumericalALG_Set, new Fix64(p4));
			IBattleCompProcessQueue p5 = m_owner._0024sDd();
			p5._0024hAb();
			p5._0024Bbb(p1, battleSouShenCard2, p4);
			p5._0024hAb();
		}
	}

	private void _0024LKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		int p3 = p2.P1;
		int p4 = p2.P2;
		SouShenCardType type = (SouShenCardType)p2.P3;
		SouShenTag tag = (SouShenTag)p2.P4;
		BattlePlayerCardGroup battlePlayerCardGroup = ((p4 != 0) ? _0024wkA(p1) : _0024vkA(p1));
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("EffectForRandomCopyCardFromDeck no card deck found :{0}", p1);
			return;
		}
		foreach (BattleSouShenCard item in BattlePlayerCardGroup._0024xLA(battlePlayerCardGroup._0024tlA(), p3, (int p6) => m_compBasic._0024aEC(p6), (BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024OmA(type, tag)))
		{
			BattleSouShenCard p5 = _0024DxC(item._0024hmA());
			_0024dxC(p1, p5, SouShenCardSrcType.Get);
		}
	}

	private void _0024mKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		int p3 = p2.P1;
		SouShenCardType p4 = (SouShenCardType)p2.P2;
		SouShenTag p5 = (SouShenTag)p2.P3;
		Dictionary<int, ConfigDataSouShenCardInfo> allConfigDataSouShenCardInfo = ConfigDataLoader.Instance.GetAllConfigDataSouShenCardInfo();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataSouShenCardInfo> item in allConfigDataSouShenCardInfo)
		{
			if (item.Value.IsNPCOnly || item.Value.IsDisabled)
			{
				continue;
			}
			BattleType p6 = m_owner._0024HEC();
			if (p6._0024qEb())
			{
				if (!item.Value.IsSupportSouShen)
				{
					continue;
				}
			}
			else if (p6._0024QEb() && !item.Value.IsSupportXiyou)
			{
				continue;
			}
			if ((p4 == SouShenCardType.SouShenCardType_None || item.Value.CardType == p4) && (p5 == SouShenTag.SouShenTag_None || item.Value.Tags.Contains(p5)))
			{
				list.Add(item.Key);
			}
		}
		if (list.Count == 0)
		{
			DebugUtility._0024wDb("EffectForRandomCopyCardFromAll no card pool");
			return;
		}
		list.Sort((int num2, int value) => num2.CompareTo(value));
		for (int num = 0; num < p3; num++)
		{
			int index = _0024lxC(list.Count);
			int p7 = list.get_Item(index);
			BattleSouShenCard p8 = _0024DxC(p7);
			_0024dxC(p1, p8, SouShenCardSrcType.Get);
		}
	}

	private void _0024MKA(ControllerId p1, ConfigDataSouShenEffectInfo p2, BattleSouShenCard p3)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = ((p2.P1 != 0) ? _0024wkA(p1) : _0024vkA(p1));
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("EffectForRandomCopyCardFromDeck no card deck found :{0}", p1);
			return;
		}
		List<int> list = new List<int>();
		foreach (BattleSouShenCard item in battlePlayerCardGroup._0024eXC())
		{
			if (item._0024imA() != p3._0024imA())
			{
				list.Add(item._0024imA());
			}
		}
		DebugUtility._0024VDb("EffectForRaffleAllHandCard redraw count {0}", list.Count);
		battlePlayerCardGroup._0024nlA(list, p2: true);
		_0024cxC(p1, DrawCardLocation.Top, list.Count, p4: false);
	}

	private void _0024nKA(ControllerId p1, ConfigDataSouShenEffectInfo p2, BattleSouShenCard p3)
	{
		int p4 = p2.P1;
		PropertyCompare.CompareOperator p5 = (PropertyCompare.CompareOperator)p2.P2;
		int p6 = p2.P3;
		int p7 = p2.P4;
		int p8 = p2.P5;
		FightCtx fightCtx = m_compFight._0024rad();
		int num = 0;
		int num2 = 0;
		foreach (AttackInfo activeSkillAttackInfo in fightCtx.ActiveSkillAttackInfoList)
		{
			if (activeSkillAttackInfo.m_srcSkill == null || activeSkillAttackInfo.m_srcSkill._0024wtC() != p4)
			{
				continue;
			}
			foreach (AttackEffectInfo item in activeSkillAttackInfo._0024qYA())
			{
				if (item.m_damageInfo != null)
				{
					num2++;
					if ((item.m_damageInfo.m_damageFlag & 0x10) != 0)
					{
						num++;
					}
				}
			}
			break;
		}
		DebugUtility._0024VDb("EffectForTriggerEffectByKillNum skill {0} skill num {1}", p4, num);
		if (PropertyCompare._0024Mf(p5, num, p6))
		{
			for (int i = 0; i < p8; i++)
			{
				BattleSouShenCard p9 = _0024DxC(p7);
				_0024dxC(p1, p9, SouShenCardSrcType.Get);
			}
		}
	}

	private void _0024NKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		DrawCardLocation p3 = (DrawCardLocation)p2.P1;
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024wDb("EffectForMonsterPouch no controller:{0}", p1);
			return;
		}
		SouShenCardSrcType p4 = SouShenCardSrcType.DrawCard;
		BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024rlA(1, p3, (BattleSouShenCard battleSouShenCard2) => battleSouShenCard2._0024OmA(SouShenCardType.SouShenCardType_Monster, SouShenTag.SouShenTag_None)).FirstOrDefault();
		if (battleSouShenCard == null)
		{
			battleSouShenCard = _0024tKA(p1, SouShenCardType.SouShenCardType_Monster);
			p4 = SouShenCardSrcType.Get;
		}
		if (battleSouShenCard == null)
		{
			DebugUtility._0024VDb("EffectForMonsterPouch failed controller:{0} location:{1}, count:{2}", p1, p3, 1);
		}
		else
		{
			_0024dxC(p1, battleSouShenCard, p4);
			BattleEventOnDrawCardFromLibs p5 = new BattleEventOnDrawCardFromLibs(battlePlayerCardGroup.LibCardCount);
			m_compFight._0024fad(p5);
		}
	}

	private void _0024oKA(ControllerId p1, ConfigDataSouShenEffectInfo p2, int p3)
	{
		Grid2D grid2D = new Grid2D(p3);
		BattleActorChar battleActorChar = m_compActor._0024UVC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForMinionDissuade target is null. grid:{0}", grid2D);
			return;
		}
		ControllerId controllerId = _0024QWC(p1);
		if (controllerId == ControllerId.ControllerId_None)
		{
			DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForMinionDissuade enemy not exist");
			return;
		}
		if (!(battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase) || battleActorSouShenCharacterBase._0024sKC() != controllerId)
		{
			DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForMinionDissuade target is not soushen actor or not enemy actor. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024hHA();
		if (battleSouShenCard == null)
		{
			DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForMinionDissuade target card null. grid:{0}", grid2D);
			return;
		}
		battleActorChar._0024KkC();
		battleActorChar._0024uAb(battleActorChar, p3: false);
		DebugUtility._0024VDb("EffectForMinionDissuade add card {0} instanceId {1}", battleSouShenCard._0024hmA(), battleSouShenCard._0024imA());
		battleSouShenCard._0024GmA();
		_0024dxC(controllerId, battleSouShenCard, SouShenCardSrcType.ReturnHand);
	}

	private void _0024OKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024wkA(p1);
		BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024ELA();
		if (battleSouShenCard != null)
		{
			_0024oWC(battlePlayerCardGroup._0024IXC(), battleSouShenCard);
		}
	}

	private void _0024pKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		int p3 = p2.P1;
		int p4 = p2.P2;
		ControllerId p5 = ((p2.P3 == 0) ? p1 : _0024WkA(p1));
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		for (int i = 0; i < p4; i++)
		{
			BattleSouShenCard item = _0024DxC(p3);
			list.Add(item);
		}
		_0024PkA(p5, list);
	}

	private void _0024PKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		int p3 = p2.P1;
		int num = p2.P2;
		int p4 = p2.P3;
		ConfigDataSouShenCardPoolInfo configDataSouShenCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardPoolInfo(p3);
		if (configDataSouShenCardPoolInfo == null)
		{
			return;
		}
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		while (num > 0)
		{
			int p5 = configDataSouShenCardPoolInfo.CardIds.get_Item(_0024lxC(configDataSouShenCardPoolInfo.CardIds.Count));
			BattleSouShenCard item = _0024DxC(p5);
			list.Add(item);
			num--;
		}
		switch (p4)
		{
		case 1:
		{
			foreach (BattleSouShenCard item2 in list)
			{
				_0024dxC(p1, item2, SouShenCardSrcType.Get);
			}
			break;
		}
		case 2:
			_0024PkA(p1, list);
			break;
		}
	}

	private void _0024qKA(ControllerId p1, ConfigDataSouShenEffectInfo p2, int p3)
	{
		Grid2D grid2D = new Grid2D(p3);
		if (!(m_compActor._0024UVC(grid2D) is BattleActorSouShenMonster battleActorSouShenMonster))
		{
			DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForDisperseMonsterTalentBuf target is not SouShenMonster. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenMonster._0024hHA();
		if (battleSouShenCard == null)
		{
			DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForDisperseMonsterTalentBuf target have not card. grid:{0}", grid2D);
			return;
		}
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(battleSouShenCard._0024hmA());
		if (configDataSouShenMonsterCardInfo.TalentId.Count <= 0)
		{
			return;
		}
		foreach (int item in configDataSouShenMonsterCardInfo.TalentId)
		{
			foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item2 in _0024OQ)
			{
				item2.Value._0024MLA(battleSouShenCard, item);
			}
		}
	}

	private void _0024QKA(ControllerId p1, BattleSouShenCard p2, FightCmd p3, BattleActorSouShenMonsterRefiner p4)
	{
		List<int> list = null;
		DiscoverTargetType p5 = DiscoverTargetType.DiscoverTargetType_Default;
		int num = 0;
		if (p2 != null && p3 != null)
		{
			num = p3.m_param4;
			list = _0024kWC(p1, p2);
			if (!list.Contains(num))
			{
				DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForDiscover for Card selectCardId is invalid. selectCardId:{0}", num);
				return;
			}
			p5 = (DiscoverTargetType)((SouShenSpellSimpleCardInfo)p2._0024KmA())._0024oMb().P1;
		}
		else if (p4 != null && p3 != null)
		{
			num = p3.m_param4;
			list = p4._0024tHA();
			if (!list.Contains(num))
			{
				DebugUtility._0024WDb("BattleCompSouShenCardGroup.EffectForDiscover for monsterRefiner selectCardId is invalid. selectCardId:{0}", num);
				return;
			}
			int p6 = p4._0024SHA();
			p5 = (DiscoverTargetType)ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(p6).P1;
			p4._0024THA();
		}
		IBattleCompProcessQueue p7 = m_owner._0024sDd();
		p7._0024hAb();
		p7._0024fbb(p1, p5, list, num);
		p7._0024hAb();
		p7._0024hAb();
		_0024CxC(p1, num, SouShenCardSrcType.Discover);
	}

	private void _0024rKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		ControllerId p3 = ((p2.P2 == 0) ? p1 : _0024WkA(p1));
		_0024vkA(p3)?._0024JLA(p2.P1);
	}

	private void _0024RKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		ControllerId p3 = ((p2.P2 == 0) ? p1 : _0024WkA(p1));
		_0024vkA(p3)?._0024jLA(p2.P1);
	}

	private void _0024sKA(ControllerId p1, ConfigDataSouShenEffectInfo p2)
	{
		ControllerId p3 = ((p2.P2 == 0) ? p1 : _0024WkA(p1));
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p3);
		if (battlePlayerCardGroup != null)
		{
			battlePlayerCardGroup._0024hLA(p2.P1);
			bool flag = p2.P3 != 0;
			int num = battlePlayerCardGroup._0024GLA();
			if (flag && battlePlayerCardGroup._0024HLA() != num)
			{
				battlePlayerCardGroup._0024ILA(num);
			}
		}
	}

	private void _0024SKA(ControllerId p1, ConfigDataSouShenEffectInfo p2, int p3)
	{
		Grid2D grid2D = new Grid2D(p3);
		BattleActorChar battleActorChar = m_compActor._0024UVC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024WDb("EffectForAttachCardBufToCharacter target is null. grid:{0}, effect:{1}", grid2D, p2.ID);
			return;
		}
		if (!(battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			DebugUtility._0024WDb("EffectForAttachCardBufToCharacter target is not BattleActorSouShenCharacterBase. grid:{0}, char:{1}, effect:{2}", grid2D, battleActorChar._0024IJC(), p2.ID);
			return;
		}
		BattlePlayerCardGroup battlePlayerCardGroup = _0024vkA(p1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024WDb("EffectForAttachCardBufToCharacter group is null controllerId:{0}, effect:{1}", p1, p2.ID);
		}
		else
		{
			BattleSouShenCard p4 = battleActorSouShenCharacterBase._0024hHA();
			int p5 = p2.P1;
			battlePlayerCardGroup._0024GXC(p5, p4);
		}
	}

	private BattleSouShenCard _0024tKA(ControllerId p1, SouShenCardType p2)
	{
		List<BattleActorSouShenCharacterBase> list = new List<BattleActorSouShenCharacterBase>();
		list.AddRange(m_compActor._0024hVC(p1, p2));
		if (list.Count == 0)
		{
			return null;
		}
		int index = _0024lxC(list.Count);
		BattleSouShenCard battleSouShenCard = list.get_Item(index)._0024hHA();
		if (battleSouShenCard == null)
		{
			return null;
		}
		BattleSouShenCard battleSouShenCard2 = _0024DxC(battleSouShenCard._0024hmA());
		DebugUtility._0024VDb("RandmonCardFromBattleActors controllerId:{0} cardId:{1} cardType:{2} cardInstanceId:{3}", p1, battleSouShenCard2._0024hmA(), battleSouShenCard2._0024ImA(), battleSouShenCard2._0024imA());
		return battleSouShenCard2;
	}

	private CardRecord _0024TKA(ControllerId p1, BattleSouShenCard p2, int p3, RecordType p4 = RecordType.RecordType_PlayCard)
	{
		CardRecord cardRecord = new CardRecord
		{
			ControllerId = p1,
			Card = p2,
			Type = p4,
			PlayedTurn = _0024fxC(),
			Index = m_cardRecords.Count,
			Cost = p3
		};
		m_cardRecords.Add(cardRecord);
		return cardRecord;
	}

	public IEnumerable<CardRecord> _0024EWC()
	{
		return m_cardRecords;
	}

	public IEnumerable<CardRecord> _0024fWC(int p1)
	{
		foreach (CardRecord cardRecord in m_cardRecords)
		{
			if (cardRecord.Card != null && cardRecord.Card._0024imA() == p1)
			{
				yield return cardRecord;
			}
		}
	}

	public IEnumerable<SouShenCardStat> _0024FWC()
	{
		return _0024RQ.Values;
	}

	public SouShenCardStat _0024NxC(int p1)
	{
		if (!_0024RQ.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024oxC(SouShenCardStat p1)
	{
		if (_0024RQ.ContainsKey(p1.CardInstanceId))
		{
			_0024RQ.set_Item(p1.CardInstanceId, p1);
		}
		else
		{
			_0024RQ.Add(p1.CardInstanceId, p1);
		}
	}

	public void _0024uKA(FightCmd p1, int p2)
	{
		SouShenTurnStat souShenTurnStat = _0024UKA(p2);
		if (souShenTurnStat == null)
		{
			DebugUtility._0024WDb("AddFightCmdToTurnStat Invalid turn");
		}
		else
		{
			souShenTurnStat.FightCmdList.Add(p1);
		}
	}

	private SouShenTurnStat _0024UKA(int p1)
	{
		if (p1 == 0)
		{
			DebugUtility._0024WDb("GetTurnStat Invalid turn");
			return null;
		}
		if (p1 > _0024sQ.Count)
		{
			for (int i = _0024sQ.Count + 1; i <= p1; i++)
			{
				_0024sQ.Add(new SouShenTurnStat
				{
					Turn = i
				});
			}
		}
		return _0024sQ.get_Item(p1 - 1);
	}
}
