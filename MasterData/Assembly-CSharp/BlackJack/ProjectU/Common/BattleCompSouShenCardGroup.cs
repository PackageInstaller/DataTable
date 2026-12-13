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

public class BattleCompSouShenCardGroup(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompSouShenCardGroup, IBattleCompBase, ISouShenBattleEventListener, IBattlePlayerCardGroupEnv, IBattleSouShenCardEnv, IBattleSouShenCardGroup
{
	private readonly Dictionary<ControllerId, BattlePlayerCardGroup> _0024EQ = new Dictionary<ControllerId, BattlePlayerCardGroup>();

	private int _0024fQ = 1;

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

	private BattleRecordSouShenCardExtraInfo _0024FQ;

	private readonly Dictionary<int, BattleActorBase> _0024gQ = new Dictionary<int, BattleActorBase>();

	[CompilerGenerated]
	private Action<ControllerId, BattleSouShenCard> _0024GQ;

	[CompilerGenerated]
	private Action<ControllerId, BattleSouShenCard> _0024hQ;

	public PlayCardLock m_lock = new PlayCardLock();

	protected Dictionary<int, List<BattleSouShenNpcCardActionInfo>> m_battleTurnNpcCardActionDic = new Dictionary<int, List<BattleSouShenNpcCardActionInfo>>();

	protected Dictionary<ControllerId, List<BattleSouShenNpcCardActionInfo>> m_controllerNpcCardActionDic = new Dictionary<ControllerId, List<BattleSouShenNpcCardActionInfo>>();

	protected readonly List<CardRecord> m_cardRecords = new List<CardRecord>();

	private Dictionary<int, SouShenCardStat> _0024HQ = new Dictionary<int, SouShenCardStat>();

	private List<SouShenTurnStat> _0024iQ = new List<SouShenTurnStat>();

	public event Action<ControllerId, BattleSouShenCard> EventOnPutCardIntoHand
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, BattleSouShenCard> action = _0024GQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024GQ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, BattleSouShenCard> action = _0024GQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024GQ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, BattleSouShenCard> EventOnPutCardIntoCemetery
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, BattleSouShenCard> action = _0024hQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024hQ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, BattleSouShenCard> action = _0024hQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024hQ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compRule = m_owner._0024uCd();
		m_compFormationSetup = m_owner._0024RCd() as IBattleCompFormationSetupSouShenCard;
		m_compRecord = m_owner._0024vCd();
		m_compBasic = m_owner._0024pCd();
		m_compActor = m_owner._0024rCd();
		m_compFight = m_owner._0024TCd();
		m_compStat = m_owner._0024ZCd();
		m_compPlayerEnv4SouShenCard = m_owner._0024Ddd() as BattleCompPlayerEnv4SouShenCard;
		m_compProcessQueue = m_owner._0024qCd();
		_0024BkA();
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024EQ)
		{
			item.Value._0024QKA();
		}
		BattlePlayerCardGroup battlePlayerCardGroup = _0024FkA(ControllerId.ControllerId_AttackPlayer0);
		BattlePlayerCardGroup battlePlayerCardGroup2 = _0024FkA(ControllerId.ControllerId_DefendPlayer0);
		battlePlayerCardGroup._0024PlA(battlePlayerCardGroup2);
		battlePlayerCardGroup2._0024PlA(battlePlayerCardGroup);
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item2 in _0024EQ)
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = m_compFormationSetup._0024vXC(item2.Key);
			if (playerTeamBattleFormationInfo == null || playerTeamBattleFormationInfo.m_xiyouRelicInfos.Count == 0)
			{
				continue;
			}
			List<XiyouRelicInfo> list = new List<XiyouRelicInfo>();
			foreach (XiyouRelicInfo xiyouRelicInfo in playerTeamBattleFormationInfo.m_xiyouRelicInfos)
			{
				list.Add(xiyouRelicInfo._0024rnb());
			}
			item2.Value._0024mLA(list);
		}
		foreach (KeyValuePair<int, int> item3 in m_owner._0024Cdd()._0024OFd())
		{
			m_compActor._0024oUC(item3.Key)?._0024agC(item3.Value);
		}
		return true;
	}

	public void _0024bwC(BattleEvent _1)
	{
		switch (_1._0024GYA())
		{
		case BattleEventType.BattleEventType_OnActorChangeCamp:
		{
			BattleEventOnActorChangeCamp battleEventOnActorChangeCamp = _1 as BattleEventOnActorChangeCamp;
			if (battleEventOnActorChangeCamp.Actor is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase)
			{
				ControllerId controllerId = BattleTeamControllerHelper._0024Beb(battleEventOnActorChangeCamp.OldCamp, 0);
				ControllerId controllerId2 = BattleTeamControllerHelper._0024Beb(battleEventOnActorChangeCamp.NewCamp, 0);
				BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(controllerId);
				BattlePlayerCardGroup battlePlayerCardGroup2 = _0024fkA(controllerId2);
				_0024xJA(battleActorSouShenCharacterBase, battlePlayerCardGroup, battlePlayerCardGroup2);
			}
			break;
		}
		case BattleEventType.BattleEventType_SouShen_OnControllerEnd:
		{
			BattleEventOnSouShenControllerEnd battleEventOnSouShenControllerEnd = _1 as BattleEventOnSouShenControllerEnd;
			_0024ekA(battleEventOnSouShenControllerEnd.ControllerId);
			break;
		}
		}
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024EQ)
		{
			item.Value._0024KUC(_1);
		}
	}

	private void _0024xJA(BattleActorSouShenCharacterBase _1, BattlePlayerCardGroup _1, BattlePlayerCardGroup _1)
	{
		BattleSouShenCard battleSouShenCard = _1._0024ShA();
		if (battleSouShenCard == null)
		{
			return;
		}
		List<SouShenBufBase> list = null;
		foreach (SouShenBufBase item in _1._0024EWC())
		{
			if (item._0024mJA() == battleSouShenCard)
			{
				if (list == null)
				{
					list = new List<SouShenBufBase>();
				}
				list.Add(item);
				_1._0024wlA(item);
			}
		}
		List<SouShenBufBase> list2 = null;
		foreach (SouShenBufBase item2 in _1._0024EWC())
		{
			if (item2._0024mJA() == battleSouShenCard)
			{
				if (list2 == null)
				{
					list2 = new List<SouShenBufBase>();
				}
				list2.Add(item2);
				_1._0024wlA(item2);
			}
		}
		if (list != null)
		{
			foreach (SouShenBufBase item3 in list)
			{
				_1._0024gWC(item3._0024lJA(), battleSouShenCard);
			}
		}
		if (list2 == null)
		{
			return;
		}
		foreach (SouShenBufBase item4 in list2)
		{
			_1._0024gWC(item4._0024lJA(), battleSouShenCard);
		}
	}

	public void _0024KVC(ControllerId _1, SouShenCardGroupInfo _1)
	{
		if (_0024EQ.ContainsKey(_1))
		{
			DebugUtility._0024Qdb("InitCardGroup, already has controller:{0}", _1);
		}
		else
		{
			BattlePlayerCardGroup value = new BattlePlayerCardGroup(_1, _1, this);
			_0024EQ.Add(_1, value);
			_0024IkA(_1, _1);
		}
	}

	public void _0024lVC()
	{
		_0024XJA();
	}

	private void _0024XJA()
	{
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024EQ)
		{
			foreach (int item2 in m_compPlayerEnv4SouShenCard._0024zzA(item.Key))
			{
				item.Value._0024gWC(item2);
			}
		}
		ControllerId controllerId = BattleTeamControllerHelper._0024Beb(m_compRule._0024Tad(), 0);
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item3 in _0024EQ)
		{
			ControllerId key = item3.Key;
			if (key == controllerId)
			{
				int firstHardCardCount = ConfigDataSouShenCardGameRuleInfo.Instance.FirstHardCardCount;
				_0024BwC(key, DrawCardLocation.Top, firstHardCardCount);
				continue;
			}
			int secondHardCardCount = ConfigDataSouShenCardGameRuleInfo.Instance.SecondHardCardCount;
			_0024BwC(key, DrawCardLocation.Top, secondHardCardCount);
			int secondHardExtraCard = ConfigDataSouShenCardGameRuleInfo.Instance.SecondHardExtraCard;
			BattleSouShenCard battleSouShenCard = _0024dwC(secondHardExtraCard);
			_0024CwC(key, battleSouShenCard, SouShenCardSrcType.SecondHardExtraCard);
		}
	}

	public IEnumerable<BattleSouShenCard> _0024BwC(ControllerId _1, DrawCardLocation _1, int _1, bool _1 = true, Predicate<BattleSouShenCard> _1 = null, bool _1 = true)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("DrawCardFromLib no controller:{0}", _1);
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		List<BattleSouShenCard> list = null;
		for (int i = 0; i < _1; i++)
		{
			if (_1 && battlePlayerCardGroup.LibCardCount <= 0)
			{
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024eUC(_1);
				if (battleActorSouShenMonsterRefiner != null)
				{
					int fatigueBufId = ConfigDataSouShenCardGameRuleInfo.Instance.FatigueBufId;
					if (battleActorSouShenMonsterRefiner._0024mgC(fatigueBufId) is ActorBufDamage4SelfOnFatigue actorBufDamage4SelfOnFatigue)
					{
						int num = actorBufDamage4SelfOnFatigue._0024rM();
						_0024DKA(_1, null, 0, RecordType.RecordType_FatigueDamage).P1 = num;
						IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024qCd();
						battleCompProcessQueue._0024Cab();
						battleCompProcessQueue._0024cAb(_1, num);
						battleCompProcessQueue._0024Cab();
						actorBufDamage4SelfOnFatigue._0024tkC();
					}
				}
				DebugUtility._0024qdb("DrawCardFromLib controller:{0} lib empty", _1);
			}
			else
			{
				BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024blA(1, _1, _1).FirstOrDefault();
				if (battleSouShenCard == null)
				{
					DebugUtility._0024qdb("DrawCardFromLib failed controller:{0} location:{1}, count:{2}", _1, _1, _1);
					break;
				}
				if (_1)
				{
					_0024CwC(_1, battleSouShenCard, SouShenCardSrcType.DrawCard);
				}
				if (list == null)
				{
					list = new List<BattleSouShenCard>();
				}
				list.Add(battleSouShenCard);
			}
		}
		if ((_1 > 0) & _1)
		{
			BattleEventOnDrawCardFromLibs battleEventOnDrawCardFromLibs = new BattleEventOnDrawCardFromLibs(battlePlayerCardGroup.LibCardCount);
			m_compFight._0024ezC(battleEventOnDrawCardFromLibs);
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		return list;
	}

	public void _0024LVC(ControllerId _1, List<BattleSouShenCard> _1, SouShenCardSrcType _1)
	{
		foreach (BattleSouShenCard item in _1)
		{
			_0024CwC(_1, item, _1);
		}
	}

	public void _0024cwC(ControllerId _1, int _1, SouShenCardSrcType _1)
	{
		BattleSouShenCard battleSouShenCard = _0024dwC(_1);
		_0024CwC(_1, battleSouShenCard, _1);
	}

	public void _0024CwC(ControllerId _1, BattleSouShenCard _1, SouShenCardSrcType _1, int _1 = -1, bool _1 = true)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("PutCardIntoHand no controller:{0}", _1);
			return;
		}
		int num = battlePlayerCardGroup._0024UlA();
		if (battlePlayerCardGroup.HandCardCount >= num)
		{
			_0024akA(_1, _1, _1);
			return;
		}
		_0024dkA(_1, _1._0024rLA());
		_0024yJA(battlePlayerCardGroup, _1, _1, _1);
	}

	private void _0024yJA(BattlePlayerCardGroup _1, BattleSouShenCard _1, SouShenCardSrcType _1, int _1 = -1)
	{
		ControllerId controllerId = _1._0024iWC();
		_1._0024UKA(_1, _1, _1);
		if (_0024GQ != null)
		{
			_0024GQ(controllerId, _1);
		}
		if (m_compFormationSetup._0024fXC())
		{
			IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024qCd();
			battleCompProcessQueue._0024Cab();
			battleCompProcessQueue._0024uab(controllerId, _1, _1);
			battleCompProcessQueue._0024Cab();
			battleCompProcessQueue._0024Cab();
		}
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1._0024rLA());
		if (configDataSouShenSpellCardInfo != null && configDataSouShenSpellCardInfo.HandBufs.Count > 0)
		{
			foreach (int handBuf in configDataSouShenSpellCardInfo.HandBufs)
			{
				_1._0024gWC(handBuf, _1);
			}
		}
		BattleEventGetHandCard battleEventGetHandCard = new BattleEventGetHandCard(controllerId, _1);
		m_compFight._0024ezC(battleEventGetHandCard);
		_0024bkA(controllerId, _1);
	}

	private void _0024YJA(BattlePlayerCardGroup _1, IEnumerable<BattleSouShenCard> _1)
	{
		foreach (BattleSouShenCard item in _1)
		{
			_1._0024UKA(item, -1, SouShenCardSrcType.ExchangeBothSidesHandCard);
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(item._0024rLA());
			if (configDataSouShenSpellCardInfo != null && configDataSouShenSpellCardInfo.HandBufs.Count > 0)
			{
				foreach (int handBuf in configDataSouShenSpellCardInfo.HandBufs)
				{
					_1._0024gWC(handBuf, item);
				}
			}
			BattleEventGetHandCard battleEventGetHandCard = new BattleEventGetHandCard(_1._0024iWC(), item);
			m_compFight._0024ezC(battleEventGetHandCard);
		}
	}

	public void _0024mVC(ControllerId _1, List<BattleSouShenCard> _1)
	{
		foreach (BattleSouShenCard item in _1)
		{
			_0024MVC(_1, item);
		}
	}

	public void _0024MVC(ControllerId _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("PutCardIntoCemetery no controller:{0}", _1);
			return;
		}
		battlePlayerCardGroup._0024vKA(_1);
		if (_0024hQ != null)
		{
			_0024hQ(_1, _1);
		}
	}

	public void _0024nVC(ControllerId _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("RemoveCardFromBattlefield no controller:{0}", _1);
		}
		else
		{
			battlePlayerCardGroup._0024mlA(_1);
		}
	}

	private void _0024zJA(ControllerId _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("PutCardIntoDiscard no controller:{0}", _1);
		}
		else
		{
			battlePlayerCardGroup._0024wKA(_1);
		}
	}

	public void _0024NVC(ControllerId _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("PutHandCardIntoLibAndShuffle no controller:{0}", _1);
		}
		else
		{
			battlePlayerCardGroup._0024yKA(_1);
		}
	}

	public void _0024ZJA(ControllerId _1, List<BattleSouShenCard> _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("PutCardIntoLibAndShuffle no controller:{0}", _1);
		}
		else
		{
			battlePlayerCardGroup._0024YKA(_1);
		}
	}

	public void _0024oVC(ControllerId _1, List<int> _1)
	{
		List<int> list = new List<int>();
		foreach (BattleSouShenCard item in _0024aVC(_1))
		{
			list.Add(item._0024rLA());
		}
		int count = _1.Count;
		if (count > 0)
		{
			IEnumerable<BattleSouShenCard> enumerable = _0024BwC(_1, DrawCardLocation.Top, count, _1: true, null, _1: false);
			BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
			List<int> list2 = battlePlayerCardGroup._0024flA(_1);
			list2.Sort();
			battlePlayerCardGroup._0024WKA(_1);
			if (enumerable.Count() != list2.Count)
			{
				DebugUtility._0024rdb("DoExchangeHandCard, controllerId:{0}, drawCardList count:{1}, index count:{2}", _1, enumerable.Count(), list2.Count);
			}
			int num = 0;
			foreach (BattleSouShenCard item2 in enumerable)
			{
				int num2 = -1;
				if (num < list2.Count)
				{
					num2 = list2.get_Item(num++);
				}
				_0024CwC(_1, item2, SouShenCardSrcType.ExchangeHandCard, num2);
			}
		}
		List<int> list3 = new List<int>();
		foreach (BattleSouShenCard item3 in _0024aVC(_1))
		{
			list3.Add(item3._0024rLA());
		}
		_0024ckA(_1, _1, list, list3);
	}

	public bool _0024OVC(ControllerId _1, List<int> _1, out int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			_1 = 1044;
			return false;
		}
		if (_1.Distinct().Count() != _1.Count)
		{
			_1 = 13858;
			return false;
		}
		foreach (int item in _1)
		{
			if (battlePlayerCardGroup._0024IlA(item) == null)
			{
				_1 = 13852;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024pVC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("OnBattleCampStart, no controller:{0}", _1);
			return;
		}
		if (_1 != 0)
		{
			battlePlayerCardGroup._0024sKA();
		}
		else
		{
			battlePlayerCardGroup._0024hlA();
		}
		int num = battlePlayerCardGroup._0024vlA();
		_0024BwC(_1, DrawCardLocation.Top, num);
	}

	public void _0024PVC(ControllerId _1)
	{
		_0024fkA(_1)?._0024HlA();
		_0024HkA(_1);
	}

	public void _0024hVC(ControllerId _1, int _1)
	{
		_0024fkA(_1)?._0024gWC(_1);
	}

	public int _0024HVC(ControllerId _1, BattleSouShenCard _1)
	{
		return _0024fkA(_1)?._0024qlA(_1) ?? ((int)(long)_1._0024VLA());
	}

	public IEnumerable<SouShenCardDebugInfo> _0024iVC(ControllerId _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			yield break;
		}
		foreach (BattleSouShenCard item in battlePlayerCardGroup._0024DWC())
		{
			yield return new SouShenCardDebugInfo
			{
				Card = item,
				Cost = battlePlayerCardGroup._0024qlA(item)
			};
		}
	}

	public IEnumerable<SouShenCardDebugInfo> _0024IVC(ControllerId _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			yield break;
		}
		foreach (BattleSouShenCard item in battlePlayerCardGroup._0024dlA())
		{
			yield return new SouShenCardDebugInfo
			{
				Card = item,
				Cost = (int)(long)item._0024VLA()
			};
		}
	}

	public IEnumerable<int> _0024jVC(ControllerId _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			yield break;
		}
		foreach (SouShenBufBase item in battlePlayerCardGroup._0024EWC())
		{
			yield return item._0024lJA();
		}
	}

	public int _0024CVC(ControllerId _1)
	{
		return _0024fkA(_1)?._0024QlA() ?? 0;
	}

	public int _0024dVC(ControllerId _1)
	{
		return _0024fkA(_1)?._0024RlA() ?? 0;
	}

	public void _0024DVC(ControllerId _1, int _1)
	{
		_0024fkA(_1)?._0024slA(_1);
	}

	public bool _0024FVC(ControllerId _1, int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1) == null)
		{
			_1 = -111;
			return false;
		}
		BattleSouShenCard battleSouShenCard = _0024dwC(_1);
		_0024CwC(_1, battleSouShenCard, SouShenCardSrcType.GM);
		m_owner._0024qCd()._0024WDC();
		_1 = 0;
		return true;
	}

	public void _0024gVC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup != null)
		{
			_1 = MathUtility.Clamp(_1, 0, ConfigDataSouShenCardGameRuleInfo.Instance.MaxCost);
			int num = battlePlayerCardGroup._0024QlA();
			int num2 = _1 - num;
			battlePlayerCardGroup._0024eWC(num2);
		}
	}

	public void _0024GVC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup != null)
		{
			int num = battlePlayerCardGroup._0024RlA();
			int num2 = _1 - num;
			battlePlayerCardGroup._0024slA(num2);
		}
	}

	public void _0024RVC(ControllerId _1, int _1, out int _1)
	{
		_1 = 0;
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup != null)
		{
			m_lock._0024NKA();
			BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024IlA(_1);
			battlePlayerCardGroup._0024tKA(_1, out _1);
			if (battleSouShenCard != null)
			{
				CardRecord cardRecord = _0024DKA(_1, battleSouShenCard, _1);
				IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024qCd();
				battleCompProcessQueue._0024Cab();
				battleCompProcessQueue._0024vab(_1, cardRecord);
				battleCompProcessQueue._0024Cab();
			}
			SouShenCardStat souShenCardStat = new SouShenCardStat
			{
				ControllerId = _1,
				CardInstanceId = _1,
				PlayedTurn = _0024EwC(),
				CardId = battleSouShenCard._0024rLA(),
				CardType = battleSouShenCard._0024SLA(),
				CharId = battleSouShenCard._0024ULA()._0024YHd(),
				ManaCost = _1
			};
			_0024NwC(souShenCardStat);
			battlePlayerCardGroup._0024FlA();
			_0024DkA(_1, battleSouShenCard._0024rLA());
		}
	}

	public void _0024sVC(ControllerId _1, BattleSouShenCard _1)
	{
		m_lock._0024oKA();
		IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024qCd();
		battleCompProcessQueue._0024Cab();
		battleCompProcessQueue._0024Vab(_1, _1);
		battleCompProcessQueue._0024Cab();
	}

	public ControllerId _0024qVC(ControllerId _1)
	{
		foreach (ControllerId key in _0024EQ.Keys)
		{
			if (key != _1)
			{
				return key;
			}
		}
		return ControllerId.ControllerId_None;
	}

	public void _0024QVC(ControllerId _1, IEnumerable<int> _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("AddSouShenBuf no controller:{0}", _1);
			return;
		}
		foreach (int item in _1)
		{
			battlePlayerCardGroup._0024gWC(item);
		}
	}

	public List<int> _0024rVC(ControllerId _1, int _1, ConfigDataSouShenEffectInfo _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("GetDiscoverInfoByController no controller:{0}", _1);
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (_1 == null)
		{
			DebugUtility._0024Qdb("GetDiscoverInfoByController effectConf==null");
			return EnumerableEmptyRefs.EmptyListInts;
		}
		RandomFix64 randomFix = new RandomFix64();
		randomFix.SetSeed(new Fix64(_1));
		List<int> list = new List<int>();
		int p = _1.P3;
		Predicate<BattleSouShenCard> predicate = (BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024YLA((SouShenCardType)_1.P4, SouShenTag.SouShenTag_None);
		List<int> list2;
		int count;
		List<int> list3;
		switch ((DiscoverTargetType)_1.P1)
		{
		case DiscoverTargetType.DiscoverTargetType_Default:
		{
			ConfigDataSouShenCardPoolInfo configDataSouShenCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardPoolInfo(_1.P2);
			if (configDataSouShenCardPoolInfo == null)
			{
				break;
			}
			list2 = configDataSouShenCardPoolInfo.CardIds;
			goto IL_0153;
		}
		case DiscoverTargetType.DiscoverTargetType_SelfCardLib:
			list2 = battlePlayerCardGroup._0024DlA(predicate);
			goto IL_0153;
		case DiscoverTargetType.DiscoverTargetType_EnemyCardLib:
		{
			ControllerId controllerId = _0024qVC(_1);
			if (controllerId == ControllerId.ControllerId_None)
			{
				break;
			}
			BattlePlayerCardGroup battlePlayerCardGroup2 = _0024fkA(controllerId);
			if (battlePlayerCardGroup2 == null)
			{
				break;
			}
			list2 = battlePlayerCardGroup2._0024DlA(predicate);
			goto IL_0153;
		}
		case DiscoverTargetType.DiscoverTargetType_CareerCard:
			{
				int num = _0024HwC(_1)._0024XhA();
				ConfigDataSouShenCareerCardPoolInfo configDataSouShenCareerCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCareerCardPoolInfo(num);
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
			if (p >= count)
			{
				list3 = new List<int>();
				for (int num2 = 0; num2 < count; num2++)
				{
					list3.Add(num2);
				}
			}
			else
			{
				list3 = randomFix.GetRandomNumsLessMemory(0, count, p);
			}
			foreach (int item in list3)
			{
				list.Add(list2.get_Item(item));
			}
			break;
		}
		DebugUtility._0024qdb("GetDiscoverInfoByController randomSeed={0} result=={1}", _1, list.ToString('|'));
		return list;
	}

	public List<int> _0024JVC(ControllerId _1, BattleSouShenCard _1)
	{
		if (_0024fkA(_1) == null)
		{
			DebugUtility._0024Qdb("SouShenCardDiscoverInfoGet no controller:{0}", _1);
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (_1 == null)
		{
			DebugUtility._0024Qdb("SouShenCardDiscoverInfoGet no card");
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!_1._0024XLA())
		{
			DebugUtility._0024Qdb("SouShenCardDiscoverInfoGet not HasDiscoverEffect cardId:{0}", _1._0024rLA());
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!(_1._0024ULA() is SouShenSpellSimpleCardInfo souShenSpellSimpleCardInfo))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		int num = _1._0024yLA();
		ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = souShenSpellSimpleCardInfo._0024imb();
		return _0024rVC(_1, num, configDataSouShenEffectInfo);
	}

	public IEnumerable<XiyouRelicInfo> _0024kVC()
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(ControllerId.ControllerId_AttackPlayer0);
		if (battlePlayerCardGroup != null)
		{
			return battlePlayerCardGroup._0024MLA();
		}
		return Enumerable.Empty<XiyouRelicInfo>();
	}

	protected void _0024akA(ControllerId _1, BattleSouShenCard _1, bool _1)
	{
		if (_1)
		{
			IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024qCd();
			battleCompProcessQueue._0024Cab();
			battleCompProcessQueue._0024Uab(_1, _1._0024sLA(), _1._0024rLA());
			battleCompProcessQueue._0024Cab();
		}
		_0024zJA(_1, _1);
		_0024hkA(_1);
	}

	public void _0024awC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			return;
		}
		List<BattleSouShenCard> list = battlePlayerCardGroup._0024DWC();
		if (_1 < list.Count)
		{
			List<int> list2 = new List<int>();
			for (int num = list.Count - 1; num >= _1; num--)
			{
				list2.Add(list.get_Item(num)._0024sLA());
			}
			battlePlayerCardGroup._0024xKA(list2, _1: false);
		}
	}

	public BattleSouShenCard _0024dwC(int _1)
	{
		return new BattleSouShenCard(_1, _0024EkA(), this);
	}

	public IBattleActorEnv _0024DwC()
	{
		return m_owner as IBattleActorEnv;
	}

	public void _0024ewC(int _1)
	{
		_0024gQ.Remove(_1);
	}

	public int _0024EwC()
	{
		return m_compFight._0024izC();
	}

	public BattleType _0024fwC()
	{
		return m_owner._0024MDC();
	}

	public void _0024FwC(Func<ControllerId, BattleSouShenCard, bool> _1)
	{
		m_compEventDispatcher._0024DBd(_1);
	}

	public void _0024gwC(Func<ControllerId, BattleSouShenCard, bool> _1)
	{
		m_compEventDispatcher._0024eBd(_1);
	}

	public IBattleCompProcessQueue _0024GwC()
	{
		return m_compProcessQueue;
	}

	public PlayCardLock _0024hwC()
	{
		return m_lock;
	}

	public BattleActorSouShenMonsterRefiner _0024HwC(ControllerId _1)
	{
		return m_compActor._0024eUC(_1);
	}

	public int _0024iwC(ControllerId _1)
	{
		int num = m_compPlayerEnv4SouShenCard._0024ZzA(_1, SouShenCardCustomConfigDataType.SouShenCardCustomConfigDataType_InitCost);
		if (num > 0)
		{
			return num;
		}
		return ConfigDataSouShenCardGameRuleInfo.Instance.InitCost;
	}

	public int _0024IwC(ControllerId _1)
	{
		int num = m_compPlayerEnv4SouShenCard._0024ZzA(_1, SouShenCardCustomConfigDataType.SouShenCardCustomConfigDataType_DrawCardCount);
		if (num > 0)
		{
			return num;
		}
		return ConfigDataSouShenCardGameRuleInfo.Instance.DrawCardCount;
	}

	private bool _0024jwC()
	{
		return m_compFight._0024hzC();
	}

	bool IBattlePlayerCardGroupEnv._0024dWC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jwC
		return this._0024jwC();
	}

	public int _0024JwC()
	{
		return _0024KwC(int.MaxValue);
	}

	public void _0024SVC(ControllerId _1, FightCmd _1, BattleSouShenCard _1)
	{
		int num = _1._0024rLA();
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(num);
		if (configDataSouShenMonsterCardInfo == null)
		{
			DebugUtility._0024rdb("ProcessMonsterCard:Spell card Id={1} not find", num);
		}
		else
		{
			_0024TVC(configDataSouShenMonsterCardInfo.CardEffects, _1, _1, _1);
		}
	}

	public void _0024tVC(ControllerId _1, FightCmd _1, BattleSouShenCard _1)
	{
		int num = _1._0024rLA();
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(num);
		if (configDataSouShenSpellCardInfo == null)
		{
			DebugUtility._0024rdb("ProcessSpellCard:Spell card Id={1} not find", num);
		}
		else
		{
			_0024TVC(configDataSouShenSpellCardInfo.CardEffects, _1, _1, _1);
		}
	}

	public void _0024uVC(ControllerId _1, BattleSouShenCard _1)
	{
		if (_0024fkA(_1) != null && _1._0024tLA(SouShenTag.SouShenTag_Echo))
		{
			BattleSouShenCard battleSouShenCard = _0024dwC(_1._0024rLA());
			battleSouShenCard._0024TLA(SouShenTag.SouShenTag_Temp);
			_0024CwC(_1, battleSouShenCard, SouShenCardSrcType.Get);
		}
	}

	public void _0024UVC(ControllerId _1, int _1, ISouShenBufOwner _1 = null)
	{
		_0024fkA(_1)._0024gWC(_1, _1);
	}

	public void _0024vVC(ControllerId _1, IEnumerable<int> _1, ISouShenBufOwner _1 = null)
	{
		foreach (int item in _1)
		{
			_0024UVC(_1, item, _1);
		}
	}

	public void _0024VVC(ControllerId _1, IEnumerable<int> _1, bool _1)
	{
		foreach (int item in _1)
		{
			_0024AkA(_1, item, _1);
		}
	}

	private void _0024AkA(ControllerId _1, int _1, bool _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		SouShenBufBase souShenBufBase = battlePlayerCardGroup._0024ylA(_1);
		if (souShenBufBase == null)
		{
			if (!_1)
			{
				DebugUtility._0024Qdb("TriggerBuf failed, not buf:{0}", _1);
				return;
			}
			souShenBufBase = battlePlayerCardGroup._0024gWC(_1);
		}
		souShenBufBase._0024OJA(null);
	}

	public void _0024wVC(ControllerId _1, BattleActorBase _1)
	{
		_0024fkA(_1)._0024jLA(_1);
	}

	public void _0024WVC(ControllerId _1, int _1)
	{
		CardRecord cardRecord = _0024DKA(_1, null, _1, RecordType.RecordType_MonsterRefinerSpell);
		IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024qCd();
		battleCompProcessQueue._0024Cab();
		battleCompProcessQueue._0024yab(_1, cardRecord);
		battleCompProcessQueue._0024Cab();
	}

	public int _0024xVC(ControllerId _1)
	{
		return _0024fkA(_1)._0024glA();
	}

	public void _0024XVC(ControllerId _1)
	{
		_0024fkA(_1)._0024GlA();
	}

	public void _0024yVC()
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(ControllerId.ControllerId_AttackPlayer0);
		if (battlePlayerCardGroup != null)
		{
			BattlePlayerCardGroup battlePlayerCardGroup2 = _0024fkA(ControllerId.ControllerId_DefendPlayer0);
			if (battlePlayerCardGroup2 != null)
			{
				List<BattleSouShenCard> list = battlePlayerCardGroup._0024MlA();
				List<BattleSouShenCard> list2 = battlePlayerCardGroup2._0024MlA();
				_0024YJA(battlePlayerCardGroup, list2);
				_0024YJA(battlePlayerCardGroup2, list);
				m_compProcessQueue._0024aAb(ControllerId.ControllerId_AttackPlayer0, list, list2);
				m_compProcessQueue._0024aAb(ControllerId.ControllerId_DefendPlayer0, list2, list);
				m_compProcessQueue._0024WDC();
			}
		}
	}

	public BattleSouShenCard _0024YVC(ControllerId _1, int _1)
	{
		return _0024fkA(_1)?._0024klA(_1);
	}

	public BattleSouShenCard _0024zVC(ControllerId _1, int _1)
	{
		return _0024fkA(_1)?._0024nlA(_1);
	}

	public void _0024ZVC(ControllerId _1, BattleSouShenCard _1, BattleSouShenCard _1)
	{
		_0024fkA(_1)?._0024olA(_1, _1);
	}

	private void _0024bkA(ControllerId _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null || !_1._0024tLA(SouShenTag.SouShenTag_Mix))
		{
			return;
		}
		List<int> souShenCardMixIds = ConfigDataLoader.Instance.GetSouShenCardMixIds(_1._0024rLA());
		Dictionary<int, int> dictionary = battlePlayerCardGroup._0024KLA();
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
				BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024alA(cardId);
				if (battleSouShenCard != null)
				{
					list.Add(battleSouShenCard);
				}
			}
			m_compProcessQueue._0024Wab(_1, SouShenCardRemoveSrcType.Mix, list);
			_0024cwC(_1, configDataSouShenCardMixInfo.MixedCardId, SouShenCardSrcType.BattleSceneAction);
			break;
		}
	}

	private void _0024BkA()
	{
		_0024FQ = new BattleRecordSouShenCardExtraInfo();
		m_compRecord._0024XAd().m_extraInfo = _0024FQ;
	}

	private void _0024ckA(ControllerId _1, List<int> _1, List<int> _1, List<int> _1)
	{
		if (_0024FQ != null && _0024FQ._0024jEb(_1) == null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = new BattleRecordSouShenCardExtraInfo.SouShenCardRecord();
			souShenCardRecord.ControllerId = _1;
			souShenCardRecord.ExchangeCardList.AddRange(_1);
			souShenCardRecord.InitHandCardList.AddRange(_1);
			souShenCardRecord.AfterExchangeHandCardList.AddRange(_1);
			_0024FQ.m_playerCardRecords.Add(souShenCardRecord);
		}
	}

	private BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord _0024CkA(BattleRecordSouShenCardExtraInfo.SouShenCardRecord _1)
	{
		int turn = _0024EwC();
		BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord souShenCardTurnRecord = _1.EachTurnCardRecordList.FirstOrDefault((BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord souShenCardTurnRecord2) => souShenCardTurnRecord2.Turn == turn);
		if (souShenCardTurnRecord == null)
		{
			souShenCardTurnRecord = new BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord
			{
				Turn = turn
			};
			_1.EachTurnCardRecordList.Add(souShenCardTurnRecord);
		}
		return souShenCardTurnRecord;
	}

	private void _0024dkA(ControllerId _1, int _1)
	{
		if (_0024FQ != null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = _0024FQ._0024jEb(_1);
			if (souShenCardRecord != null)
			{
				_0024CkA(souShenCardRecord).GetCards.Add(_1);
			}
		}
	}

	private void _0024DkA(ControllerId _1, int _1)
	{
		if (_0024FQ != null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = _0024FQ._0024jEb(_1);
			if (souShenCardRecord != null)
			{
				_0024CkA(souShenCardRecord).PlayCards.Add(_1);
			}
		}
	}

	private void _0024ekA(ControllerId _1)
	{
		if (_0024FQ != null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = _0024FQ._0024jEb(_1);
			if (souShenCardRecord != null)
			{
				_0024CkA(souShenCardRecord).RemainMana = _0024dVC(_1);
			}
		}
	}

	public List<BattleSouShenCard> _0024aVC(ControllerId _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		return battlePlayerCardGroup._0024DWC();
	}

	public BattleSouShenCard _0024AVC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("GetHandCardInfo, no controller:{0}", _1);
			return null;
		}
		return battlePlayerCardGroup._0024IlA(_1);
	}

	public BattleSouShenCard _0024bVC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("GetCardInstanceInfo, no controller:{0}", _1);
			return null;
		}
		BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024IlA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024llA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024ilA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024KlA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024LlA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		return null;
	}

	public BattleActorBase _0024BVC(ControllerId _1, int _1)
	{
		BattleActorBase value = null;
		if (_0024gQ.TryGetValue(_1, out value))
		{
			return value;
		}
		m_compBasic._0024IDC(_1: true);
		try
		{
			BattleSouShenCard battleSouShenCard = _0024bVC(_1, _1);
			if (battleSouShenCard == null)
			{
				return null;
			}
			if (battleSouShenCard._0024SLA() == SouShenCardType.SouShenCardType_Monster)
			{
				value = m_compActor._0024gUC(battleSouShenCard);
			}
			else if (battleSouShenCard._0024SLA() == SouShenCardType.SouShenCardType_Character)
			{
				value = m_compActor._0024fUC(battleSouShenCard);
			}
			if (value != null)
			{
				_0024gQ.Add(_1, value);
			}
		}
		finally
		{
			m_compBasic._0024IDC(_1: false);
		}
		return value;
	}

	public int _0024cVC(ControllerId _1)
	{
		return _0024fkA(_1)?.LibCardCount ?? 0;
	}

	public List<BattleSouShenCard> _0024kwC(int _1, Predicate<ConfigDataSouShenCardInfo> _1)
	{
		List<ConfigDataSouShenCardInfo> list = SouShenHelper._0024amb(_1);
		List<BattleSouShenCard> list2 = new List<BattleSouShenCard>();
		if (list.Count > 0)
		{
			for (int num = _1; num > 0; num--)
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = list.get_Item(_0024KwC(list.Count));
				BattleSouShenCard item = _0024dwC(configDataSouShenCardInfo.ID);
				list2.Add(item);
			}
		}
		return list2;
	}

	private int _0024EkA()
	{
		return _0024fQ++;
	}

	private BattlePlayerCardGroup _0024fkA(ControllerId _1)
	{
		if (_0024EQ.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	private BattlePlayerCardGroup _0024FkA(ControllerId _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			battlePlayerCardGroup = new BattlePlayerCardGroup(_1, null, this);
			_0024EQ.Add(_1, battlePlayerCardGroup);
		}
		return battlePlayerCardGroup;
	}

	private BattlePlayerCardGroup _0024gkA(ControllerId _1)
	{
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024EQ)
		{
			if (item.Key != _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	private ControllerId _0024GkA(ControllerId _1)
	{
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024EQ)
		{
			if (item.Key != _1)
			{
				return item.Key;
			}
		}
		return ControllerId.ControllerId_None;
	}

	public int _0024KwC(int _1)
	{
		return m_compBasic._0024fDC(_1);
	}

	private void _0024hkA(ControllerId _1)
	{
		BattleEventOnSouShenMilling battleEventOnSouShenMilling = new BattleEventOnSouShenMilling(_1);
		m_compFight._0024ezC(battleEventOnSouShenMilling);
		m_compFight._0024vZC(battleEventOnSouShenMilling);
	}

	private void _0024HkA(ControllerId _1)
	{
		BattleEventOnSouShenEndTurn battleEventOnSouShenEndTurn = new BattleEventOnSouShenEndTurn(_1);
		m_compFight._0024vZC(battleEventOnSouShenEndTurn);
	}

	public FightCmd _0024AwC(ControllerId _1, BattleActorChar _1)
	{
		bool _2 = false;
		if (_0024ikA(_1))
		{
			FightCmd fightCmd = _0024JkA(_1, out _2);
			if (fightCmd != null)
			{
				DebugUtility._0024qdb("GenPlayCardCmd4NpcTeam controllerId:{0} cmd={1}", _1, fightCmd.ToString());
				return fightCmd;
			}
		}
		return _0024NkA(_1, _1, _2);
	}

	protected bool _0024ikA(ControllerId _1)
	{
		if (_1 != ControllerId.ControllerId_DefendPlayer0 || m_battleTurnNpcCardActionDic.Count <= 0)
		{
			return m_controllerNpcCardActionDic.ContainsKey(_1);
		}
		return true;
	}

	protected void _0024IkA(ControllerId _1, SouShenCardGroupInfo _1)
	{
		if (_1 != ControllerId.ControllerId_DefendPlayer0)
		{
			return;
		}
		int num = _1._0024QLb();
		ConfigDataSouShenMonsterRefinerNPCInfo souShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetSouShenMonsterRefinerNPCInfo(num);
		if (souShenMonsterRefinerNPCInfo == null)
		{
			return;
		}
		List<BattleSouShenNpcCardActionInfo> list = new List<BattleSouShenNpcCardActionInfo>();
		int num2 = 0;
		foreach (int npcCardActionId in souShenMonsterRefinerNPCInfo.NpcCardActionIdList)
		{
			BattleSouShenNpcCardActionInfo battleSouShenNpcCardActionInfo = new BattleSouShenNpcCardActionInfo(npcCardActionId);
			SouShenBattlePlayerCardActionType souShenBattlePlayerCardActionType = battleSouShenNpcCardActionInfo._0024qKA();
			if (souShenBattlePlayerCardActionType != SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_None)
			{
				list.Add(battleSouShenNpcCardActionInfo);
				if (souShenBattlePlayerCardActionType == SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCardEnd || souShenBattlePlayerCardActionType == SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_EndTurn)
				{
					m_battleTurnNpcCardActionDic.set_Item(num2, list);
					list = new List<BattleSouShenNpcCardActionInfo>();
					num2++;
				}
			}
		}
		if (list.Count != 0)
		{
			m_battleTurnNpcCardActionDic.set_Item(num2, list);
		}
	}

	private List<BattleSouShenNpcCardActionInfo> _0024jkA(ControllerId _1)
	{
		int key = m_compFight._0024izC();
		List<BattleSouShenNpcCardActionInfo> value = null;
		if (m_battleTurnNpcCardActionDic.TryGetValue(key, out value))
		{
			return value;
		}
		if (m_controllerNpcCardActionDic.TryGetValue(_1, out value))
		{
			return value;
		}
		return null;
	}

	private FightCmd _0024JkA(ControllerId _1, out bool _1)
	{
		int num = m_compFight._0024izC();
		_1 = false;
		List<BattleSouShenNpcCardActionInfo> list = _0024jkA(_1);
		if (list == null)
		{
			return null;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024eUC(_1);
		BattleTeamBase battleTeamBase = m_compActor._0024lUC(_1);
		foreach (BattleSouShenNpcCardActionInfo item in list)
		{
			if (item.Triggered)
			{
				continue;
			}
			item.Triggered = true;
			ConfigDataSouShenBattlePlayerCardActionInfo conf = item.Conf;
			List<GridPosition> list2 = _0024kkA(_1, conf);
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
			switch (item._0024qKA())
			{
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCard:
			{
				if (conf.Param1.Count == 0)
				{
					DebugUtility._0024rdb("GenPlayCardCmd4NpcTeam actionId:{0} param1 is empty.", item.Id);
					break;
				}
				int num2 = conf.Param1.get_Item(0);
				BattleSouShenCard battleSouShenCard = _0024fkA(_1)._0024jlA(num2);
				if (battleSouShenCard == null)
				{
					DebugUtility._0024rdb("GenPlayCardCmd4NpcTeam actionId:{0} param1 card not find.", item.Id);
					break;
				}
				int num3 = _0024okA(_1, battleSouShenCard);
				return FightCmdGenerator._0024kHb(battleTeamBase._0024hHA(), battleActorSouShenMonsterRefiner._0024AFC(), battleSouShenCard._0024sLA(), num3, num, grid2D, grid2D2);
			}
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_EndTurn:
				return FightCmdGenerator._0024KHb(battleTeamBase._0024GHA(), battleTeamBase._0024hHA(), num);
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_CastMonsterRefinerSpell:
				return FightCmdGenerator._0024lHb(battleTeamBase._0024hHA(), battleActorSouShenMonsterRefiner._0024AFC(), _0024OkA(battleActorSouShenMonsterRefiner), num, grid2D, grid2D2);
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCardEnd:
				_1 = true;
				return null;
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_BattleWin:
			{
				if (conf.Param1.Count == 0)
				{
					DebugUtility._0024rdb("GenPlayCardCmd4NpcTeam actionId:{0} param1 is empty.", item.Id);
					break;
				}
				BattleTeamType battleTeamType = (BattleTeamType)conf.Param1.get_Item(0);
				m_owner._0024UCd()._0024mad(battleTeamType);
				return null;
			}
			}
		}
		_1 = true;
		return null;
	}

	private List<GridPosition> _0024kkA(ControllerId _1, ConfigDataSouShenBattlePlayerCardActionInfo _1)
	{
		if (_1.PosSelectType != SouShenCardEffectSelectType.SouShenCardEffectSelectType_None)
		{
			GridPosition gridPosition = null;
			switch (_1.PosSelectType)
			{
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxPhysicAttackEnemy:
				gridPosition = _0024KkA<Fix64>(_1, "GetAttack", _1: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxMagicAttackEnemy:
				gridPosition = _0024KkA<Fix64>(_1, "GetSpirit", _1: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxAttackEnemy:
				gridPosition = _0024mkA(_1);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MinHpEnemy:
				gridPosition = _0024KkA<int>(_1, "GetCurrHp", _1: false);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxHpEnemy:
				gridPosition = _0024KkA<int>(_1, "GetCurrHp", _1: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MinHpPercentEnemy:
				gridPosition = _0024KkA<int>(_1, "GetHpPercent", _1: false);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxHpPercentEnemy:
				gridPosition = _0024KkA<int>(_1, "GetHpPercent", _1: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MoreTargetCount:
				gridPosition = _0024MkA(_1, _1);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_SuitablePlayCharacterPos:
				gridPosition = _0024nkA(_1, _1);
				break;
			}
			if (gridPosition != null)
			{
				return new List<GridPosition> { gridPosition };
			}
		}
		return _1.PosParam;
	}

	private GridPosition _0024KkA<T>(ControllerId _1, string _1, bool _1) where T : IComparable<T>
	{
		MethodInfo method = typeof(BattleActorChar).GetMethod(_1);
		if (method != null)
		{
			BattleActorChar battleActorChar = _0024lkA<T>(_1, method, _1);
			if (battleActorChar != null)
			{
				return battleActorChar._0024lFC()._0024zH();
			}
		}
		return GridPosition.Zero;
	}

	private BattleActorChar _0024lkA<T>(ControllerId _1, MethodInfo _1, bool _1) where T : IComparable<T>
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
		T other = (_1 ? val : val2);
		BattleActorChar result = null;
		foreach (BattleActorChar item in _0024LkA(_1))
		{
			T val3 = (T)_1.Invoke(item, null);
			if (_1)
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

	private IEnumerable<BattleActorChar> _0024LkA(ControllerId _1)
	{
		foreach (BattleActorChar item in m_compActor._0024qUC())
		{
			if (item._0024UJC() != _1)
			{
				yield return item;
			}
		}
	}

	private GridPosition _0024mkA(ControllerId _1)
	{
		Fix64 fix = Fix64.MinValue;
		GridPosition result = GridPosition.Zero;
		MethodInfo method = typeof(BattleActorChar).GetMethod("GetAttack");
		if (method != null)
		{
			BattleActorChar battleActorChar = _0024lkA<Fix64>(_1, method, _1: true);
			if (battleActorChar != null)
			{
				fix = battleActorChar.GetAttack();
				result = battleActorChar._0024lFC()._0024zH();
			}
		}
		MethodInfo method2 = typeof(BattleActorChar).GetMethod("GetSpirit");
		if (method2 != null)
		{
			BattleActorChar battleActorChar2 = _0024lkA<Fix64>(_1, method2, _1: true);
			if (battleActorChar2 != null && battleActorChar2.GetSpirit() > fix)
			{
				result = battleActorChar2._0024lFC()._0024zH();
			}
		}
		return result;
	}

	private GridPosition _0024MkA(ControllerId _1, ConfigDataSouShenBattlePlayerCardActionInfo _1)
	{
		if (_1.ActionType == SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCard)
		{
			int num = _1.Param1.get_Item(0);
			BattleSouShenCard battleSouShenCard = _0024fkA(_1)._0024jlA(num);
			if (battleSouShenCard == null)
			{
				DebugUtility._0024rdb("GetMoreTargetCountPos actionId:{0} param1 card not find.", _1.ID);
			}
			else if (SouShenHelper._0024zLb(battleSouShenCard._0024rLA()))
			{
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024eUC(_1);
				if (battleActorSouShenMonsterRefiner != null && m_compFight._0024TYC(_1, battleSouShenCard._0024sLA(), out var _, out var _3) && _3 != null && _3.Any())
				{
					return m_compFight._0024SYC(battleActorSouShenMonsterRefiner, battleSouShenCard, _3)._0024zH();
				}
			}
		}
		return GridPosition.Zero;
	}

	private GridPosition _0024nkA(ControllerId _1, ConfigDataSouShenBattlePlayerCardActionInfo _1)
	{
		if (_1.ActionType == SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCard)
		{
			int num = _1.Param1.get_Item(0);
			BattleSouShenCard battleSouShenCard = _0024fkA(_1)._0024jlA(num);
			if (battleSouShenCard == null)
			{
				DebugUtility._0024rdb("GetSuitablePlayCharacterPos actionId:{0} param1 card:{1} not find.", _1.ID, num);
			}
			else if (battleSouShenCard._0024SLA() != SouShenCardType.SouShenCardType_Character && battleSouShenCard._0024SLA() != SouShenCardType.SouShenCardType_Monster)
			{
				DebugUtility._0024rdb("GetSuitablePlayCharacterPos actionId:{0} param1 card:{1} error type", _1.ID, num);
			}
			else
			{
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024eUC(_1);
				if (battleActorSouShenMonsterRefiner != null && m_compFight._0024TYC(_1, battleSouShenCard._0024sLA(), out var _, out var _3) && _3 != null && _3.Any())
				{
					return _0024qkA(_1, battleSouShenCard, _3, battleActorSouShenMonsterRefiner)._0024zH();
				}
			}
		}
		return GridPosition.Zero;
	}

	private FightCmd _0024NkA(ControllerId _1, BattleActorChar _1, bool _1)
	{
		if (_1 == ControllerId.ControllerId_None)
		{
			return null;
		}
		BattleTeamBase battleTeamBase = m_compActor._0024lUC(_1);
		if (_1 == null)
		{
			return FightCmdGenerator._0024KHb(battleTeamBase._0024GHA(), battleTeamBase._0024hHA(), _0024EwC());
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return null;
		}
		Grid2D grid2D = Grid2D.Null;
		Grid2D grid2D2 = Grid2D.Null;
		if (!_1 && battleActorSouShenMonsterRefiner._0024whA(out var _2))
		{
			if (m_compFight._0024vYC(_1, out _2, out var _3) && _3 != null && _3.Any())
			{
				grid2D = _0024QkA(_1, _3, battleActorSouShenMonsterRefiner);
			}
			if (m_compFight._0024BzC(_1, grid2D, grid2D2, out _2))
			{
				return FightCmdGenerator._0024lHb(battleTeamBase._0024hHA(), battleActorSouShenMonsterRefiner._0024AFC(), _0024OkA(battleActorSouShenMonsterRefiner), _0024EwC(), grid2D, grid2D2);
			}
		}
		if (!_1)
		{
			foreach (BattleSouShenCard item in _0024fkA(_1)._0024lLA())
			{
				int num = item._0024sLA();
				if (m_compFight._0024zYC(_1, num, out _2))
				{
					grid2D = Grid2D.Null;
					grid2D2 = Grid2D.Null;
					bool flag = item._0024SLA() == SouShenCardType.SouShenCardType_Character || item._0024SLA() == SouShenCardType.SouShenCardType_Monster;
					if (m_compFight._0024TYC(_1, num, out _2, out var _4) && _4 != null && _4.Any())
					{
						grid2D = _0024qkA(_1, item, _4, battleActorSouShenMonsterRefiner);
					}
					if (Grid2D._0024Bfb(grid2D, Grid2D.Null) && !flag && m_compFight._0024xYC(_1, num) > 1 && m_compFight._0024uYC(_1, num, grid2D, out _2, out _4))
					{
						grid2D2 = _0024pkA(_4, battleActorSouShenMonsterRefiner);
					}
					if (m_compFight._0024ZYC(_1, num, grid2D, grid2D2, out _2))
					{
						int num2 = _0024okA(_1, item);
						return FightCmdGenerator._0024kHb(battleTeamBase._0024hHA(), battleActorSouShenMonsterRefiner._0024AFC(), num, num2, _0024EwC(), grid2D, grid2D2);
					}
				}
			}
		}
		if (_1._0024LIC())
		{
			return FightCmdGenerator._0024KHb(battleTeamBase._0024GHA(), battleTeamBase._0024hHA(), _0024EwC());
		}
		return null;
	}

	private int _0024okA(ControllerId _1, BattleSouShenCard _1)
	{
		int result = 0;
		if (_1._0024XLA())
		{
			List<int> list = _0024JVC(_1, _1);
			if (list != null && list.Count != 0)
			{
				result = list.get_Item(0);
			}
		}
		return result;
	}

	private int _0024OkA(BattleActorSouShenMonsterRefiner _1)
	{
		int result = 0;
		if (_1 != null && _1._0024DHA())
		{
			List<int> list = _1._0024EHA();
			if (list != null && list.Count != 0)
			{
				result = list.get_Item(0);
			}
		}
		return result;
	}

	private Grid2D _0024pkA(List<Grid2D> _1, BattleActorBase _1)
	{
		Grid2D result = Grid2D.Null;
		int num = int.MinValue;
		foreach (Grid2D item in _1)
		{
			int num2 = Grid2D._0024afb(item, _1._0024lFC());
			if (num2 > num)
			{
				result = item;
				num = num2;
			}
		}
		return result;
	}

	private Grid2D _0024PkA(ControllerId _1, CharacterPlaceType _1, List<Grid2D> _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024eUC(_1);
		BattleActorBase battleActorBase = m_compActor._0024hUC(_1);
		Grid2D grid2D = battleActorSouShenMonsterRefiner._0024lFC();
		Grid2D enemyBaseGrid = battleActorBase._0024lFC();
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
		switch (_1)
		{
		case CharacterPlaceType.CharacterPlaceType_Attack:
			list.AddRange(_1);
			break;
		case CharacterPlaceType.CharacterPlaceType_Defence:
		{
			List<BattleActorBase> list2 = battleActorBase._0024GFC()._0024JHA();
			BattleActorBase battleActorBase2 = null;
			foreach (BattleActorBase item in list2)
			{
				if (item != battleActorBase)
				{
					if (battleActorBase2 == null)
					{
						battleActorBase2 = item;
					}
					else if ((findXMin && battleActorBase2._0024lFC().X < item._0024lFC().X) || (findXMax && battleActorBase2._0024lFC().X > item._0024lFC().X) || (findYMin && battleActorBase2._0024lFC().Y < item._0024lFC().Y) || (flag2 && battleActorBase2._0024lFC().Y > item._0024lFC().Y))
					{
						battleActorBase2 = item;
					}
				}
			}
			if (battleActorBase2 != null)
			{
				Grid2D testGrid = battleActorBase2._0024lFC();
				if ((findXMin && _1.FindIndex((Grid2D grid2D2) => grid2D2.X <= testGrid.X) >= 0) || (findXMax && _1.FindIndex((Grid2D grid2D2) => grid2D2.X >= testGrid.X) >= 0) || (findYMin && _1.FindIndex((Grid2D grid2D2) => grid2D2.Y <= testGrid.Y) >= 0) || (flag2 && _1.FindIndex((Grid2D grid2D2) => grid2D2.Y >= testGrid.Y) >= 0))
				{
					enemyBaseGrid = testGrid;
				}
				foreach (Grid2D item2 in _1)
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
				list.AddRange(_1);
			}
			if (list.Count == 0)
			{
				list.AddRange(_1);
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

	private Grid2D _0024qkA(ControllerId _1, BattleSouShenCard _1, List<Grid2D> _1, BattleActorSouShenMonsterRefiner _1)
	{
		if (_1._0024SLA() == SouShenCardType.SouShenCardType_Character || _1._0024SLA() == SouShenCardType.SouShenCardType_Monster)
		{
			CharacterPlaceType characterPlaceType = _1._0024yhA().CharacterPlaceType;
			return _0024PkA(_1, characterPlaceType, _1);
		}
		if (SouShenHelper._0024zLb(_1._0024rLA()))
		{
			return m_compFight._0024SYC(_1, _1, _1);
		}
		return _0024pkA(_1, _1);
	}

	private Grid2D _0024QkA(ControllerId _1, List<Grid2D> _1, BattleActorSouShenMonsterRefiner _1)
	{
		if (SouShenHelper._0024ZLb(_1._0024xhA()))
		{
			return m_compFight._0024tYC(_1, _1._0024xhA(), _1);
		}
		return _0024pkA(_1, _1);
	}

	public void _0024lwC(ControllerId _1, int _1)
	{
		if (!m_controllerNpcCardActionDic.TryGetValue(_1, out var value))
		{
			value = new List<BattleSouShenNpcCardActionInfo>();
			m_controllerNpcCardActionDic.Add(_1, value);
		}
		BattleSouShenNpcCardActionInfo item = new BattleSouShenNpcCardActionInfo(_1);
		value.Add(item);
	}

	public void _0024LwC(IEnumerable<int> _1, ControllerId _1, FightCmd _1, BattleSouShenCard _1)
	{
		_0024TVC(_1, _1, _1, _1);
	}

	public void _0024mwC(ControllerId _1, int _1)
	{
		_0024MwC(_1, _1, null, null);
	}

	public void _0024TVC(IEnumerable<int> _1, ControllerId _1, FightCmd _1, BattleSouShenCard _1, BattleActorSouShenMonsterRefiner _1 = null)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024MwC(_1, item, _1, _1, _1);
		}
	}

	public void _0024MwC(ControllerId _1, int _1, FightCmd _1, BattleSouShenCard _1, BattleActorSouShenMonsterRefiner _1 = null)
	{
		ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(_1);
		if (configDataSouShenEffectInfo != null)
		{
			int num = _1?.m_param1 ?? 0;
			int num2 = _1?.m_param2 ?? 0;
			switch (configDataSouShenEffectInfo.EffectType)
			{
			case SouShenEffectType.SouShenEffectType_RandomCardCostFix:
				_0024rkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_CastSkill:
				_0024RkA(_1, configDataSouShenEffectInfo, num, num2);
				return;
			case SouShenEffectType.SouShenEffectType_AttachActorBuf:
				_0024skA(_1, configDataSouShenEffectInfo, num);
				return;
			case SouShenEffectType.SouShenEffectType_AttachCardBuf:
				_0024SkA(_1, configDataSouShenEffectInfo, _1);
				return;
			case SouShenEffectType.SouShenEffectType_DrawCard:
				_0024tkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_SpecifyDrawCard:
				_0024TkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_AddManaPoint:
				_0024ukA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_PutCardIntoHand:
				_0024UkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_CopyActorWithCost:
				_0024vkA(_1, configDataSouShenEffectInfo, num);
				return;
			case SouShenEffectType.SouShenEffectType_RandomCopyCardFromDeck:
				_0024VkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_RandomCopyCardFromAll:
				_0024wkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_RedrawAllHandCard:
				_0024WkA(_1, configDataSouShenEffectInfo, _1);
				return;
			case SouShenEffectType.SouShenEffectType_GainCardBySkillKillNum:
				_0024xkA(_1, configDataSouShenEffectInfo, _1);
				return;
			case SouShenEffectType.SouShenEffectType_MonsterPouch:
				_0024XkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_MinionDissuade:
				_0024ykA(_1, configDataSouShenEffectInfo, num);
				return;
			case SouShenEffectType.SouShenEffectType_TakeOpponentHandCardByMaxCostAndPutIntoLib:
				_0024YkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_PutCardIntoLib:
				_0024zkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_GetCardFromPool:
				_0024ZkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_DisperseMonsterTalentBuf:
				_0024aKA(_1, configDataSouShenEffectInfo, num);
				return;
			case SouShenEffectType.SouShenEffectType_Discover:
				_0024AKA(_1, _1, _1, _1);
				return;
			case SouShenEffectType.SouShenEffectType_AddDrawCardNum:
				_0024bKA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_SetHandCardMax:
				_0024BKA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_SetManaPointMax:
				_0024cKA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_AttachCardBufToCharacter:
				_0024CKA(_1, configDataSouShenEffectInfo, num);
				return;
			}
			DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectPipeline EffectType not implementation. id:{0} type:{1}", _1, configDataSouShenEffectInfo.EffectType);
		}
	}

	private void _0024rkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		NumericalALG p = (NumericalALG)_1.P1;
		int p2 = _1.P2;
		int p3 = _1.P3;
		SouShenCardType cardType = (SouShenCardType)_1.P4;
		SouShenTag tag = (SouShenTag)_1.P5;
		int p4 = _1.P6;
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			return;
		}
		bool needFilterZeroCost = p == NumericalALG.NumericalALG_Add && p2 < 0;
		Predicate<BattleSouShenCard> predicate = (BattleSouShenCard battleSouShenCard) => (!needFilterZeroCost || !(battleSouShenCard._0024VLA() == Fix64.Zero)) && battleSouShenCard._0024YLA(cardType, tag);
		IEnumerable<BattleSouShenCard> enumerable = EnumerableEmptyRefs.EmptySouShenCardList;
		switch (p4)
		{
		case 1:
			enumerable = battlePlayerCardGroup._0024TKA(p3, predicate);
			break;
		case 2:
			enumerable = battlePlayerCardGroup._0024uKA(p3, predicate);
			break;
		default:
			DebugUtility._0024rdb("EffectForCardCostFix not support cardSource:{0}", p4);
			break;
		}
		IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024qCd();
		battleCompProcessQueue._0024Cab();
		foreach (BattleSouShenCard item in enumerable)
		{
			item._0024bmA(NumericalId.NumericalId_CardCost, p, new Fix64(p2));
			if (p4 == 1)
			{
				battleCompProcessQueue._0024xab(_1, item, p2);
			}
		}
		battleCompProcessQueue._0024Cab();
	}

	private void _0024RkA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1, int _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			DebugUtility._0024rdb("EffectForCastSkill, no monster refiner :{0}", _1);
			return;
		}
		int p = _1.P1;
		ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024BHC(p);
		Grid2D grid2D = ((actorSkillBase == null || !actorSkillBase._0024oCA()) ? new Grid2D(_1) : battleActorSouShenMonsterRefiner._0024lFC());
		if (!battleActorSouShenMonsterRefiner._0024JjC(p, grid2D, new Grid2D(_1), out var _2))
		{
			DebugUtility._0024rdb($"EffectForCastSkill Error controllerId:{_1}, skillId:{p}, param1:{_1}, errCode:{_2}");
		}
		battleActorSouShenMonsterRefiner._0024cHC(p);
	}

	private void _0024skA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1)
	{
		Grid2D grid2D = new Grid2D(_1);
		BattleActorChar battleActorChar = m_compActor._0024uUC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForAttachActorBuf target is null. grid:{0}", grid2D);
		}
		else
		{
			battleActorChar._0024EGC(_1.P1, 1, -1, BufSrcType.SouShenCard, null, null, null, null);
		}
	}

	private void _0024SkA(ControllerId _1, ConfigDataSouShenEffectInfo _1, BattleSouShenCard _1)
	{
		int p = _1.P1;
		((_1.P2 == 0) ? _0024fkA(_1) : _0024gkA(_1))?._0024gWC(p, _1);
	}

	private void _0024tkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		int p = _1.P1;
		ControllerId controllerId = ((_1.P2 == 0) ? _1 : _0024GkA(_1));
		_0024BwC(controllerId, DrawCardLocation.Top, p);
	}

	private void _0024TkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		int p = _1.P1;
		SouShenCardType type = (SouShenCardType)_1.P2;
		SouShenTag tag = (SouShenTag)_1.P3;
		DrawCardLocation p2 = (DrawCardLocation)_1.P4;
		_0024BwC(_1, p2, p, _1: false, (BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024YLA(type, tag));
	}

	private void _0024ukA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		_0024fkA(_1)?._0024slA(_1.P1);
	}

	private void _0024UkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		for (int i = 0; i < _1.P2; i++)
		{
			BattleSouShenCard battleSouShenCard = _0024dwC(_1.P1);
			_0024CwC(_1, battleSouShenCard, SouShenCardSrcType.Get);
		}
	}

	private void _0024vkA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1)
	{
		int p = _1.P1;
		Grid2D grid2D = new Grid2D(_1);
		BattleActorChar battleActorChar = m_compActor._0024uUC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForCopyActorAndSetCost target is null. grid:{0}", grid2D);
			return;
		}
		if (!(battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForCopyActorAndSetCost target is not soushen actor. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024ShA();
		if (battleSouShenCard == null)
		{
			DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForCopyActorAndSetCost target card null. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard2 = _0024dwC(battleSouShenCard._0024rLA());
		if (battleSouShenCard2._0024ULA() is SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo)
		{
			souShenCharacterSimpleCardInfo._0024Hmb(battleActorSouShenCharacterBase._0024khC(), battleActorSouShenCharacterBase._0024NhC());
			souShenCharacterSimpleCardInfo.SkinId = battleActorSouShenCharacterBase._0024NIC();
		}
		DebugUtility._0024qdb("EffectForCopyActorAndSetCost add card {0} instanceId {1}", battleSouShenCard._0024rLA(), battleSouShenCard2._0024sLA());
		_0024CwC(_1, battleSouShenCard2, SouShenCardSrcType.Get);
		if (p >= 0)
		{
			battleSouShenCard2._0024bmA(NumericalId.NumericalId_CardCost, NumericalALG.NumericalALG_Set, new Fix64(p));
			IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024qCd();
			battleCompProcessQueue._0024Cab();
			battleCompProcessQueue._0024xab(_1, battleSouShenCard2, p);
			battleCompProcessQueue._0024Cab();
		}
	}

	private void _0024VkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		int p = _1.P1;
		int p2 = _1.P2;
		SouShenCardType type = (SouShenCardType)_1.P3;
		SouShenTag tag = (SouShenTag)_1.P4;
		BattlePlayerCardGroup battlePlayerCardGroup = ((p2 != 0) ? _0024gkA(_1) : _0024fkA(_1));
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("EffectForRandomCopyCardFromDeck no card deck found :{0}", _1);
			return;
		}
		foreach (BattleSouShenCard item in BattlePlayerCardGroup._0024hLA(battlePlayerCardGroup._0024dlA(), p, (int num) => m_compBasic._0024fDC(num), (BattleSouShenCard battleSouShenCard2) => battleSouShenCard2._0024YLA(type, tag)))
		{
			BattleSouShenCard battleSouShenCard = _0024dwC(item._0024rLA());
			_0024CwC(_1, battleSouShenCard, SouShenCardSrcType.Get);
		}
	}

	private void _0024wkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		int p = _1.P1;
		SouShenCardType p2 = (SouShenCardType)_1.P2;
		SouShenTag p3 = (SouShenTag)_1.P3;
		Dictionary<int, ConfigDataSouShenCardInfo> allConfigDataSouShenCardInfo = ConfigDataLoader.Instance.GetAllConfigDataSouShenCardInfo();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConfigDataSouShenCardInfo> item in allConfigDataSouShenCardInfo)
		{
			if (item.Value.IsNPCOnly || item.Value.IsDisabled)
			{
				continue;
			}
			BattleType battleType = m_owner._0024MDC();
			if (battleType._0024Keb())
			{
				if (!item.Value.IsSupportSouShen)
				{
					continue;
				}
			}
			else if (battleType._0024leb() && !item.Value.IsSupportXiyou)
			{
				continue;
			}
			if ((p2 == SouShenCardType.SouShenCardType_None || item.Value.CardType == p2) && (p3 == SouShenTag.SouShenTag_None || item.Value.Tags.Contains(p3)))
			{
				list.Add(item.Key);
			}
		}
		if (list.Count == 0)
		{
			DebugUtility._0024Qdb("EffectForRandomCopyCardFromAll no card pool");
			return;
		}
		list.Sort((int num3, int value) => num3.CompareTo(value));
		for (int num = 0; num < p; num++)
		{
			int index = _0024KwC(list.Count);
			int num2 = list.get_Item(index);
			BattleSouShenCard battleSouShenCard = _0024dwC(num2);
			_0024CwC(_1, battleSouShenCard, SouShenCardSrcType.Get);
		}
	}

	private void _0024WkA(ControllerId _1, ConfigDataSouShenEffectInfo _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = ((_1.P1 != 0) ? _0024gkA(_1) : _0024fkA(_1));
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("EffectForRandomCopyCardFromDeck no card deck found :{0}", _1);
			return;
		}
		List<int> list = new List<int>();
		foreach (BattleSouShenCard item in battlePlayerCardGroup._0024DWC())
		{
			if (item._0024sLA() != _1._0024sLA())
			{
				list.Add(item._0024sLA());
			}
		}
		DebugUtility._0024qdb("EffectForRaffleAllHandCard redraw count {0}", list.Count);
		battlePlayerCardGroup._0024xKA(list, _1: true);
		_0024BwC(_1, DrawCardLocation.Top, list.Count, _1: false);
	}

	private void _0024xkA(ControllerId _1, ConfigDataSouShenEffectInfo _1, BattleSouShenCard _1)
	{
		int p = _1.P1;
		PropertyCompare.CompareOperator p2 = (PropertyCompare.CompareOperator)_1.P2;
		int p3 = _1.P3;
		int p4 = _1.P4;
		int p5 = _1.P5;
		FightCtx fightCtx = m_compFight._0024qzC();
		int num = 0;
		int num2 = 0;
		foreach (AttackInfo activeSkillAttackInfo in fightCtx.ActiveSkillAttackInfoList)
		{
			if (activeSkillAttackInfo.m_srcSkill == null || activeSkillAttackInfo.m_srcSkill._0024XsC() != p)
			{
				continue;
			}
			foreach (AttackEffectInfo item in activeSkillAttackInfo._0024wyA())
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
		DebugUtility._0024qdb("EffectForTriggerEffectByKillNum skill {0} skill num {1}", p, num);
		if (PropertyCompare._0024Mf(p2, num, p3))
		{
			for (int i = 0; i < p5; i++)
			{
				BattleSouShenCard battleSouShenCard = _0024dwC(p4);
				_0024CwC(_1, battleSouShenCard, SouShenCardSrcType.Get);
			}
		}
	}

	private void _0024XkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		DrawCardLocation p = (DrawCardLocation)_1.P1;
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Qdb("EffectForMonsterPouch no controller:{0}", _1);
			return;
		}
		SouShenCardSrcType souShenCardSrcType = SouShenCardSrcType.DrawCard;
		BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024blA(1, p, (BattleSouShenCard battleSouShenCard2) => battleSouShenCard2._0024YLA(SouShenCardType.SouShenCardType_Monster, SouShenTag.SouShenTag_None)).FirstOrDefault();
		if (battleSouShenCard == null)
		{
			battleSouShenCard = _0024dKA(_1, SouShenCardType.SouShenCardType_Monster);
			souShenCardSrcType = SouShenCardSrcType.Get;
		}
		if (battleSouShenCard == null)
		{
			DebugUtility._0024qdb("EffectForMonsterPouch failed controller:{0} location:{1}, count:{2}", _1, p, 1);
		}
		else
		{
			_0024CwC(_1, battleSouShenCard, souShenCardSrcType);
			BattleEventOnDrawCardFromLibs battleEventOnDrawCardFromLibs = new BattleEventOnDrawCardFromLibs(battlePlayerCardGroup.LibCardCount);
			m_compFight._0024ezC(battleEventOnDrawCardFromLibs);
		}
	}

	private void _0024ykA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1)
	{
		Grid2D grid2D = new Grid2D(_1);
		BattleActorChar battleActorChar = m_compActor._0024uUC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForMinionDissuade target is null. grid:{0}", grid2D);
			return;
		}
		ControllerId controllerId = _0024qVC(_1);
		if (controllerId == ControllerId.ControllerId_None)
		{
			DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForMinionDissuade enemy not exist");
			return;
		}
		if (!(battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase) || battleActorSouShenCharacterBase._0024UJC() != controllerId)
		{
			DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForMinionDissuade target is not soushen actor or not enemy actor. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024ShA();
		if (battleSouShenCard == null)
		{
			DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForMinionDissuade target card null. grid:{0}", grid2D);
			return;
		}
		battleActorChar._0024OjC();
		battleActorChar._0024Pab(battleActorChar, false);
		DebugUtility._0024qdb("EffectForMinionDissuade add card {0} instanceId {1}", battleSouShenCard._0024rLA(), battleSouShenCard._0024sLA());
		battleSouShenCard._0024QLA();
		_0024CwC(controllerId, battleSouShenCard, SouShenCardSrcType.ReturnHand);
	}

	private void _0024YkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024gkA(_1);
		BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024OlA();
		if (battleSouShenCard != null)
		{
			_0024NVC(battlePlayerCardGroup._0024iWC(), battleSouShenCard);
		}
	}

	private void _0024zkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		int p = _1.P1;
		int p2 = _1.P2;
		ControllerId controllerId = ((_1.P3 == 0) ? _1 : _0024GkA(_1));
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		for (int i = 0; i < p2; i++)
		{
			BattleSouShenCard item = _0024dwC(p);
			list.Add(item);
		}
		_0024ZJA(controllerId, list);
	}

	private void _0024ZkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		int p = _1.P1;
		int num = _1.P2;
		int p2 = _1.P3;
		ConfigDataSouShenCardPoolInfo configDataSouShenCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardPoolInfo(p);
		if (configDataSouShenCardPoolInfo == null)
		{
			return;
		}
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		while (num > 0)
		{
			int num2 = configDataSouShenCardPoolInfo.CardIds.get_Item(_0024KwC(configDataSouShenCardPoolInfo.CardIds.Count));
			BattleSouShenCard item = _0024dwC(num2);
			list.Add(item);
			num--;
		}
		switch (p2)
		{
		case 1:
		{
			foreach (BattleSouShenCard item2 in list)
			{
				_0024CwC(_1, item2, SouShenCardSrcType.Get);
			}
			break;
		}
		case 2:
			_0024ZJA(_1, list);
			break;
		}
	}

	private void _0024aKA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1)
	{
		Grid2D grid2D = new Grid2D(_1);
		if (!(m_compActor._0024uUC(grid2D) is BattleActorSouShenMonster battleActorSouShenMonster))
		{
			DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForDisperseMonsterTalentBuf target is not SouShenMonster. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenMonster._0024ShA();
		if (battleSouShenCard == null)
		{
			DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForDisperseMonsterTalentBuf target have not card. grid:{0}", grid2D);
			return;
		}
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(battleSouShenCard._0024rLA());
		if (configDataSouShenMonsterCardInfo.TalentId.Count <= 0)
		{
			return;
		}
		foreach (int item in configDataSouShenMonsterCardInfo.TalentId)
		{
			foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item2 in _0024EQ)
			{
				item2.Value._0024WlA(battleSouShenCard, item);
			}
		}
	}

	private void _0024AKA(ControllerId _1, BattleSouShenCard _1, FightCmd _1, BattleActorSouShenMonsterRefiner _1)
	{
		List<int> list = null;
		DiscoverTargetType discoverTargetType = DiscoverTargetType.DiscoverTargetType_Default;
		int num = 0;
		if (_1 != null && _1 != null)
		{
			num = _1.m_param4;
			list = _0024JVC(_1, _1);
			if (!list.Contains(num))
			{
				DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForDiscover for Card selectCardId is invalid. selectCardId:{0}", num);
				return;
			}
			discoverTargetType = (DiscoverTargetType)((SouShenSpellSimpleCardInfo)_1._0024ULA())._0024imb().P1;
		}
		else if (_1 != null && _1 != null)
		{
			num = _1.m_param4;
			list = _1._0024EHA();
			if (!list.Contains(num))
			{
				DebugUtility._0024rdb("BattleCompSouShenCardGroup.EffectForDiscover for monsterRefiner selectCardId is invalid. selectCardId:{0}", num);
				return;
			}
			int num2 = _1._0024eHA();
			discoverTargetType = (DiscoverTargetType)ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(num2).P1;
			_1._0024fHA();
		}
		IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024qCd();
		battleCompProcessQueue._0024Cab();
		battleCompProcessQueue._0024AAb(_1, discoverTargetType, list, num);
		battleCompProcessQueue._0024Cab();
		battleCompProcessQueue._0024Cab();
		_0024cwC(_1, num, SouShenCardSrcType.Discover);
	}

	private void _0024bKA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		ControllerId controllerId = ((_1.P2 == 0) ? _1 : _0024GkA(_1));
		_0024fkA(controllerId)?._0024TlA(_1.P1);
	}

	private void _0024BKA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		ControllerId controllerId = ((_1.P2 == 0) ? _1 : _0024GkA(_1));
		_0024fkA(controllerId)?._0024tlA(_1.P1);
	}

	private void _0024cKA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		ControllerId controllerId = ((_1.P2 == 0) ? _1 : _0024GkA(_1));
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(controllerId);
		if (battlePlayerCardGroup != null)
		{
			battlePlayerCardGroup._0024rlA(_1.P1);
			bool flag = _1.P3 != 0;
			int num = battlePlayerCardGroup._0024QlA();
			if (flag && battlePlayerCardGroup._0024RlA() != num)
			{
				battlePlayerCardGroup._0024SlA(num);
			}
		}
	}

	private void _0024CKA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1)
	{
		Grid2D grid2D = new Grid2D(_1);
		BattleActorChar battleActorChar = m_compActor._0024uUC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024rdb("EffectForAttachCardBufToCharacter target is null. grid:{0}, effect:{1}", grid2D, _1.ID);
			return;
		}
		if (!(battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			DebugUtility._0024rdb("EffectForAttachCardBufToCharacter target is not BattleActorSouShenCharacterBase. grid:{0}, char:{1}, effect:{2}", grid2D, battleActorChar._0024MIC(), _1.ID);
			return;
		}
		BattlePlayerCardGroup battlePlayerCardGroup = _0024fkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024rdb("EffectForAttachCardBufToCharacter group is null controllerId:{0}, effect:{1}", _1, _1.ID);
		}
		else
		{
			BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024ShA();
			int p = _1.P1;
			battlePlayerCardGroup._0024gWC(p, battleSouShenCard);
		}
	}

	private BattleSouShenCard _0024dKA(ControllerId _1, SouShenCardType _1)
	{
		List<BattleActorSouShenCharacterBase> list = new List<BattleActorSouShenCharacterBase>();
		list.AddRange(m_compActor._0024GUC(_1, _1));
		if (list.Count == 0)
		{
			return null;
		}
		int index = _0024KwC(list.Count);
		BattleSouShenCard battleSouShenCard = list.get_Item(index)._0024ShA();
		if (battleSouShenCard == null)
		{
			return null;
		}
		BattleSouShenCard battleSouShenCard2 = _0024dwC(battleSouShenCard._0024rLA());
		DebugUtility._0024qdb("RandmonCardFromBattleActors controllerId:{0} cardId:{1} cardType:{2} cardInstanceId:{3}", _1, battleSouShenCard2._0024rLA(), battleSouShenCard2._0024SLA(), battleSouShenCard2._0024sLA());
		return battleSouShenCard2;
	}

	private CardRecord _0024DKA(ControllerId _1, BattleSouShenCard _1, int _1, RecordType _1 = RecordType.RecordType_PlayCard)
	{
		CardRecord cardRecord = new CardRecord
		{
			ControllerId = _1,
			Card = _1,
			Type = _1,
			PlayedTurn = _0024EwC(),
			Index = m_cardRecords.Count,
			Cost = _1
		};
		m_cardRecords.Add(cardRecord);
		return cardRecord;
	}

	public IEnumerable<CardRecord> _0024eVC()
	{
		return m_cardRecords;
	}

	public IEnumerable<CardRecord> _0024EVC(int _1)
	{
		foreach (CardRecord cardRecord in m_cardRecords)
		{
			if (cardRecord.Card != null && cardRecord.Card._0024sLA() == _1)
			{
				yield return cardRecord;
			}
		}
	}

	public IEnumerable<SouShenCardStat> _0024fVC()
	{
		return _0024HQ.Values;
	}

	public SouShenCardStat _0024nwC(int _1)
	{
		if (!_0024HQ.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024NwC(SouShenCardStat _1)
	{
		if (_0024HQ.ContainsKey(_1.CardInstanceId))
		{
			_0024HQ.set_Item(_1.CardInstanceId, _1);
		}
		else
		{
			_0024HQ.Add(_1.CardInstanceId, _1);
		}
	}

	public void _0024eKA(FightCmd _1, int _1)
	{
		SouShenTurnStat souShenTurnStat = _0024EKA(_1);
		if (souShenTurnStat == null)
		{
			DebugUtility._0024rdb("AddFightCmdToTurnStat Invalid turn");
		}
		else
		{
			souShenTurnStat.FightCmdList.Add(_1);
		}
	}

	private SouShenTurnStat _0024EKA(int _1)
	{
		if (_1 == 0)
		{
			DebugUtility._0024rdb("GetTurnStat Invalid turn");
			return null;
		}
		if (_1 > _0024iQ.Count)
		{
			for (int i = _0024iQ.Count + 1; i <= _1; i++)
			{
				_0024iQ.Add(new SouShenTurnStat
				{
					Turn = i
				});
			}
		}
		return _0024iQ.get_Item(_1 - 1);
	}
}
