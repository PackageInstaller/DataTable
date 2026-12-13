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
	private readonly Dictionary<ControllerId, BattlePlayerCardGroup> _0024AQ = new Dictionary<ControllerId, BattlePlayerCardGroup>();

	private int _0024bQ = 1;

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

	private BattleRecordSouShenCardExtraInfo _0024BQ;

	private readonly Dictionary<int, BattleActorBase> _0024cQ = new Dictionary<int, BattleActorBase>();

	[CompilerGenerated]
	private Action<ControllerId, BattleSouShenCard> _0024CQ;

	[CompilerGenerated]
	private Action<ControllerId, BattleSouShenCard> _0024dQ;

	public PlayCardLock m_lock = new PlayCardLock();

	protected Dictionary<int, List<BattleSouShenNpcCardActionInfo>> m_battleTurnNpcCardActionDic = new Dictionary<int, List<BattleSouShenNpcCardActionInfo>>();

	protected Dictionary<ControllerId, List<BattleSouShenNpcCardActionInfo>> m_controllerNpcCardActionDic = new Dictionary<ControllerId, List<BattleSouShenNpcCardActionInfo>>();

	protected readonly List<CardRecord> m_cardRecords = new List<CardRecord>();

	private Dictionary<int, SouShenCardStat> _0024DQ = new Dictionary<int, SouShenCardStat>();

	private List<SouShenTurnStat> _0024eQ = new List<SouShenTurnStat>();

	public event Action<ControllerId, BattleSouShenCard> EventOnPutCardIntoHand
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, BattleSouShenCard> action = _0024CQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024CQ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, BattleSouShenCard> action = _0024CQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024CQ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, BattleSouShenCard> EventOnPutCardIntoCemetery
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, BattleSouShenCard> action = _0024dQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024dQ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, BattleSouShenCard> action = _0024dQ;
			Action<ControllerId, BattleSouShenCard> action2;
			do
			{
				action2 = action;
				Action<ControllerId, BattleSouShenCard> value2 = (Action<ControllerId, BattleSouShenCard>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024dQ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compRule = m_owner._0024syC();
		m_compFormationSetup = m_owner._0024PyC() as IBattleCompFormationSetupSouShenCard;
		m_compRecord = m_owner._0024tyC();
		m_compBasic = m_owner._0024nyC();
		m_compActor = m_owner._0024pyC();
		m_compFight = m_owner._0024RyC();
		m_compStat = m_owner._0024XyC();
		m_compPlayerEnv4SouShenCard = m_owner._0024BYC() as BattleCompPlayerEnv4SouShenCard;
		m_compProcessQueue = m_owner._0024oyC();
		_0024xJA();
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024AQ)
		{
			item.Value._0024mKA();
		}
		BattlePlayerCardGroup battlePlayerCardGroup = _0024bkA(ControllerId.ControllerId_AttackPlayer0);
		BattlePlayerCardGroup battlePlayerCardGroup2 = _0024bkA(ControllerId.ControllerId_DefendPlayer0);
		battlePlayerCardGroup._0024llA(battlePlayerCardGroup2);
		battlePlayerCardGroup2._0024llA(battlePlayerCardGroup);
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item2 in _0024AQ)
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = m_compFormationSetup._0024StC(item2.Key);
			if (playerTeamBattleFormationInfo == null || playerTeamBattleFormationInfo.m_xiyouRelicInfos.Count == 0)
			{
				continue;
			}
			List<XiyouRelicInfo> list = new List<XiyouRelicInfo>();
			foreach (XiyouRelicInfo xiyouRelicInfo in playerTeamBattleFormationInfo.m_xiyouRelicInfos)
			{
				list.Add(xiyouRelicInfo._0024Nnb());
			}
			item2.Value._0024HLA(list);
		}
		foreach (KeyValuePair<int, int> item3 in m_owner._0024AYC()._0024Mbd())
		{
			m_compActor._0024LqC(item3.Key)?._0024eBC(item3.Value);
		}
		return true;
	}

	public void _0024YrC(BattleEvent _1)
	{
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnActorChangeCamp:
		{
			BattleEventOnActorChangeCamp battleEventOnActorChangeCamp = _1 as BattleEventOnActorChangeCamp;
			if (battleEventOnActorChangeCamp.Actor is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase)
			{
				ControllerId controllerId = BattleTeamControllerHelper._0024aeb(battleEventOnActorChangeCamp.OldCamp, 0);
				ControllerId controllerId2 = BattleTeamControllerHelper._0024aeb(battleEventOnActorChangeCamp.NewCamp, 0);
				BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(controllerId);
				BattlePlayerCardGroup battlePlayerCardGroup2 = _0024AkA(controllerId2);
				_0024SJA(battleActorSouShenCharacterBase, battlePlayerCardGroup, battlePlayerCardGroup2);
			}
			break;
		}
		case BattleEventType.BattleEventType_SouShen_OnControllerEnd:
		{
			BattleEventOnSouShenControllerEnd battleEventOnSouShenControllerEnd = _1 as BattleEventOnSouShenControllerEnd;
			_0024ZJA(battleEventOnSouShenControllerEnd.ControllerId);
			break;
		}
		}
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024AQ)
		{
			item.Value._0024iqC(_1);
		}
	}

	private void _0024SJA(BattleActorSouShenCharacterBase _1, BattlePlayerCardGroup _1, BattlePlayerCardGroup _1)
	{
		BattleSouShenCard battleSouShenCard = _1._0024VhA();
		if (battleSouShenCard == null)
		{
			return;
		}
		List<SouShenBufBase> list = null;
		foreach (SouShenBufBase item in _1._0024csC())
		{
			if (item._0024HJA() == battleSouShenCard)
			{
				if (list == null)
				{
					list = new List<SouShenBufBase>();
				}
				list.Add(item);
				_1._0024RlA(item);
			}
		}
		List<SouShenBufBase> list2 = null;
		foreach (SouShenBufBase item2 in _1._0024csC())
		{
			if (item2._0024HJA() == battleSouShenCard)
			{
				if (list2 == null)
				{
					list2 = new List<SouShenBufBase>();
				}
				list2.Add(item2);
				_1._0024RlA(item2);
			}
		}
		if (list != null)
		{
			foreach (SouShenBufBase item3 in list)
			{
				_1._0024DsC(item3._0024GJA(), battleSouShenCard);
			}
		}
		if (list2 == null)
		{
			return;
		}
		foreach (SouShenBufBase item4 in list2)
		{
			_1._0024DsC(item4._0024GJA(), battleSouShenCard);
		}
	}

	public void _0024irC(ControllerId _1, SouShenCardGroupInfo _1)
	{
		if (_0024AQ.ContainsKey(_1))
		{
			DebugUtility._0024pdb("InitCardGroup, already has controller:{0}", _1);
		}
		else
		{
			BattlePlayerCardGroup value = new BattlePlayerCardGroup(_1, _1, this);
			_0024AQ.Add(_1, value);
			_0024ekA(_1, _1);
		}
	}

	public void _0024IrC()
	{
		_0024tJA();
	}

	private void _0024tJA()
	{
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024AQ)
		{
			foreach (int item2 in m_compPlayerEnv4SouShenCard._0024XzA(item.Key))
			{
				item.Value._0024DsC(item2);
			}
		}
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(m_compRule._0024RVC(), 0);
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item3 in _0024AQ)
		{
			ControllerId key = item3.Key;
			if (key == controllerId)
			{
				int firstHardCardCount = ConfigDataSouShenCardGameRuleInfo.Instance.FirstHardCardCount;
				_0024zrC(key, DrawCardLocation.Top, firstHardCardCount);
				continue;
			}
			int secondHardCardCount = ConfigDataSouShenCardGameRuleInfo.Instance.SecondHardCardCount;
			_0024zrC(key, DrawCardLocation.Top, secondHardCardCount);
			int secondHardExtraCard = ConfigDataSouShenCardGameRuleInfo.Instance.SecondHardExtraCard;
			BattleSouShenCard battleSouShenCard = _0024ARC(secondHardExtraCard);
			_0024aRC(key, battleSouShenCard, SouShenCardSrcType.SecondHardExtraCard);
		}
	}

	public IEnumerable<BattleSouShenCard> _0024zrC(ControllerId _1, DrawCardLocation _1, int _1, bool _1 = true, Predicate<BattleSouShenCard> _1 = null, bool _1 = true)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("DrawCardFromLib no controller:{0}", _1);
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		List<BattleSouShenCard> list = null;
		for (int i = 0; i < _1; i++)
		{
			if (_1 && battlePlayerCardGroup.LibCardCount <= 0)
			{
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024BqC(_1);
				if (battleActorSouShenMonsterRefiner != null)
				{
					int fatigueBufId = ConfigDataSouShenCardGameRuleInfo.Instance.FatigueBufId;
					if (battleActorSouShenMonsterRefiner._0024QBC(fatigueBufId) is ActorBufDamage4SelfOnFatigue actorBufDamage4SelfOnFatigue)
					{
						int num = actorBufDamage4SelfOnFatigue._0024rM();
						_0024zkA(_1, null, 0, RecordType.RecordType_FatigueDamage).P1 = num;
						IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024oyC();
						battleCompProcessQueue._0024bab();
						battleCompProcessQueue._0024AAb(_1, num);
						battleCompProcessQueue._0024bab();
						actorBufDamage4SelfOnFatigue._0024WFC();
					}
				}
				DebugUtility._0024Odb("DrawCardFromLib controller:{0} lib empty", _1);
			}
			else
			{
				BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024WKA(1, _1, _1).FirstOrDefault();
				if (battleSouShenCard == null)
				{
					DebugUtility._0024Odb("DrawCardFromLib failed controller:{0} location:{1}, count:{2}", _1, _1, _1);
					break;
				}
				if (_1)
				{
					_0024aRC(_1, battleSouShenCard, SouShenCardSrcType.DrawCard);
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
			m_compFight._0024cUC(battleEventOnDrawCardFromLibs);
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		return list;
	}

	public void _0024jrC(ControllerId _1, List<BattleSouShenCard> _1, SouShenCardSrcType _1)
	{
		foreach (BattleSouShenCard item in _1)
		{
			_0024aRC(_1, item, _1);
		}
	}

	public void _0024ZrC(ControllerId _1, int _1, SouShenCardSrcType _1)
	{
		BattleSouShenCard battleSouShenCard = _0024ARC(_1);
		_0024aRC(_1, battleSouShenCard, _1);
	}

	public void _0024aRC(ControllerId _1, BattleSouShenCard _1, SouShenCardSrcType _1, int _1 = -1, bool _1 = true)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("PutCardIntoHand no controller:{0}", _1);
			return;
		}
		int num = battlePlayerCardGroup._0024qlA();
		if (battlePlayerCardGroup.HandCardCount >= num)
		{
			_0024VJA(_1, _1, _1);
			return;
		}
		_0024YJA(_1, _1._0024MLA());
		_0024TJA(battlePlayerCardGroup, _1, _1, _1);
	}

	private void _0024TJA(BattlePlayerCardGroup _1, BattleSouShenCard _1, SouShenCardSrcType _1, int _1 = -1)
	{
		ControllerId controllerId = _1._0024FsC();
		_1._0024qKA(_1, _1, _1);
		if (_0024CQ != null)
		{
			_0024CQ(controllerId, _1);
		}
		if (m_compFormationSetup._0024CtC())
		{
			IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024oyC();
			battleCompProcessQueue._0024bab();
			battleCompProcessQueue._0024Sab(controllerId, _1, _1);
			battleCompProcessQueue._0024bab();
			battleCompProcessQueue._0024bab();
		}
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1._0024MLA());
		if (configDataSouShenSpellCardInfo != null && configDataSouShenSpellCardInfo.HandBufs.Count > 0)
		{
			foreach (int handBuf in configDataSouShenSpellCardInfo.HandBufs)
			{
				_1._0024DsC(handBuf, _1);
			}
		}
		BattleEventGetHandCard battleEventGetHandCard = new BattleEventGetHandCard(controllerId, _1);
		m_compFight._0024cUC(battleEventGetHandCard);
		_0024WJA(controllerId, _1);
	}

	private void _0024uJA(BattlePlayerCardGroup _1, IEnumerable<BattleSouShenCard> _1)
	{
		foreach (BattleSouShenCard item in _1)
		{
			_1._0024qKA(item, -1, SouShenCardSrcType.ExchangeBothSidesHandCard);
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(item._0024MLA());
			if (configDataSouShenSpellCardInfo != null && configDataSouShenSpellCardInfo.HandBufs.Count > 0)
			{
				foreach (int handBuf in configDataSouShenSpellCardInfo.HandBufs)
				{
					_1._0024DsC(handBuf, item);
				}
			}
			BattleEventGetHandCard battleEventGetHandCard = new BattleEventGetHandCard(_1._0024FsC(), item);
			m_compFight._0024cUC(battleEventGetHandCard);
		}
	}

	public void _0024JrC(ControllerId _1, List<BattleSouShenCard> _1)
	{
		foreach (BattleSouShenCard item in _1)
		{
			_0024krC(_1, item);
		}
	}

	public void _0024krC(ControllerId _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("PutCardIntoCemetery no controller:{0}", _1);
			return;
		}
		battlePlayerCardGroup._0024QKA(_1);
		if (_0024dQ != null)
		{
			_0024dQ(_1, _1);
		}
	}

	public void _0024KrC(ControllerId _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("RemoveCardFromBattlefield no controller:{0}", _1);
		}
		else
		{
			battlePlayerCardGroup._0024HlA(_1);
		}
	}

	private void _0024UJA(ControllerId _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("PutCardIntoDiscard no controller:{0}", _1);
		}
		else
		{
			battlePlayerCardGroup._0024RKA(_1);
		}
	}

	public void _0024lrC(ControllerId _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("PutHandCardIntoLibAndShuffle no controller:{0}", _1);
		}
		else
		{
			battlePlayerCardGroup._0024TKA(_1);
		}
	}

	public void _0024vJA(ControllerId _1, List<BattleSouShenCard> _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("PutCardIntoLibAndShuffle no controller:{0}", _1);
		}
		else
		{
			battlePlayerCardGroup._0024uKA(_1);
		}
	}

	public void _0024LrC(ControllerId _1, List<int> _1)
	{
		List<int> list = new List<int>();
		foreach (BattleSouShenCard item in _0024XQC(_1))
		{
			list.Add(item._0024MLA());
		}
		int count = _1.Count;
		if (count > 0)
		{
			IEnumerable<BattleSouShenCard> enumerable = _0024zrC(_1, DrawCardLocation.Top, count, _1: true, null, _1: false);
			BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
			List<int> list2 = battlePlayerCardGroup._0024AlA(_1);
			list2.Sort();
			battlePlayerCardGroup._0024sKA(_1);
			if (enumerable.Count() != list2.Count)
			{
				DebugUtility._0024Pdb("DoExchangeHandCard, controllerId:{0}, drawCardList count:{1}, index count:{2}", _1, enumerable.Count(), list2.Count);
			}
			int num = 0;
			foreach (BattleSouShenCard item2 in enumerable)
			{
				int num2 = -1;
				if (num < list2.Count)
				{
					num2 = list2.get_Item(num++);
				}
				_0024aRC(_1, item2, SouShenCardSrcType.ExchangeHandCard, num2);
			}
		}
		List<int> list3 = new List<int>();
		foreach (BattleSouShenCard item3 in _0024XQC(_1))
		{
			list3.Add(item3._0024MLA());
		}
		_0024XJA(_1, _1, list, list3);
	}

	public bool _0024mrC(ControllerId _1, List<int> _1, out int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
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
			if (battlePlayerCardGroup._0024elA(item) == null)
			{
				_1 = 13852;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024MrC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("OnBattleCampStart, no controller:{0}", _1);
			return;
		}
		if (_1 != 0)
		{
			battlePlayerCardGroup._0024NKA();
		}
		else
		{
			battlePlayerCardGroup._0024ClA();
		}
		int num = battlePlayerCardGroup._0024QlA();
		_0024zrC(_1, DrawCardLocation.Top, num);
	}

	public void _0024nrC(ControllerId _1)
	{
		_0024AkA(_1)?._0024dlA();
		_0024dkA(_1);
	}

	public void _0024ErC(ControllerId _1, int _1)
	{
		_0024AkA(_1)?._0024DsC(_1);
	}

	public int _0024frC(ControllerId _1, BattleSouShenCard _1)
	{
		return _0024AkA(_1)?._0024LlA(_1) ?? ((int)(long)_1._0024rLA());
	}

	public IEnumerable<SouShenCardDebugInfo> _0024FrC(ControllerId _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			yield break;
		}
		foreach (BattleSouShenCard item in battlePlayerCardGroup._0024bsC())
		{
			yield return new SouShenCardDebugInfo
			{
				Card = item,
				Cost = battlePlayerCardGroup._0024LlA(item)
			};
		}
	}

	public IEnumerable<SouShenCardDebugInfo> _0024grC(ControllerId _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			yield break;
		}
		foreach (BattleSouShenCard item in battlePlayerCardGroup._0024YKA())
		{
			yield return new SouShenCardDebugInfo
			{
				Card = item,
				Cost = (int)(long)item._0024rLA()
			};
		}
	}

	public IEnumerable<int> _0024GrC(ControllerId _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			yield break;
		}
		foreach (SouShenBufBase item in battlePlayerCardGroup._0024csC())
		{
			yield return item._0024GJA();
		}
	}

	public int _0024arC(ControllerId _1)
	{
		return _0024AkA(_1)?._0024mlA() ?? 0;
	}

	public int _0024ArC(ControllerId _1)
	{
		return _0024AkA(_1)?._0024nlA() ?? 0;
	}

	public void _0024brC(ControllerId _1, int _1)
	{
		_0024AkA(_1)?._0024NlA(_1);
	}

	public bool _0024drC(ControllerId _1, int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1) == null)
		{
			_1 = -111;
			return false;
		}
		BattleSouShenCard battleSouShenCard = _0024ARC(_1);
		_0024aRC(_1, battleSouShenCard, SouShenCardSrcType.GM);
		m_owner._0024oyC()._0024AZc();
		_1 = 0;
		return true;
	}

	public void _0024DrC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup != null)
		{
			_1 = MathUtility.Clamp(_1, 0, ConfigDataSouShenCardGameRuleInfo.Instance.MaxCost);
			int num = battlePlayerCardGroup._0024mlA();
			int num2 = _1 - num;
			battlePlayerCardGroup._0024BsC(num2);
		}
	}

	public void _0024erC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup != null)
		{
			int num = battlePlayerCardGroup._0024nlA();
			int num2 = _1 - num;
			battlePlayerCardGroup._0024NlA(num2);
		}
	}

	public void _0024prC(ControllerId _1, int _1, out int _1)
	{
		_1 = 0;
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup != null)
		{
			m_lock._0024jKA();
			BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024elA(_1);
			battlePlayerCardGroup._0024OKA(_1, out _1);
			if (battleSouShenCard != null)
			{
				CardRecord cardRecord = _0024zkA(_1, battleSouShenCard, _1);
				IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024oyC();
				battleCompProcessQueue._0024bab();
				battleCompProcessQueue._0024Tab(_1, cardRecord);
				battleCompProcessQueue._0024bab();
			}
			SouShenCardStat souShenCardStat = new SouShenCardStat
			{
				ControllerId = _1,
				CardInstanceId = _1,
				PlayedTurn = _0024cRC(),
				CardId = battleSouShenCard._0024MLA(),
				CardType = battleSouShenCard._0024oLA(),
				CharId = battleSouShenCard._0024qLA()._0024Wdd(),
				ManaCost = _1
			};
			_0024lRC(souShenCardStat);
			battlePlayerCardGroup._0024blA();
			_0024zJA(_1, battleSouShenCard._0024MLA());
		}
	}

	public void _0024PrC(ControllerId _1, BattleSouShenCard _1)
	{
		m_lock._0024JKA();
		IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024oyC();
		battleCompProcessQueue._0024bab();
		battleCompProcessQueue._0024uab(_1, _1);
		battleCompProcessQueue._0024bab();
	}

	public ControllerId _0024NrC(ControllerId _1)
	{
		foreach (ControllerId key in _0024AQ.Keys)
		{
			if (key != _1)
			{
				return key;
			}
		}
		return ControllerId.ControllerId_None;
	}

	public void _0024orC(ControllerId _1, IEnumerable<int> _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("AddSouShenBuf no controller:{0}", _1);
			return;
		}
		foreach (int item in _1)
		{
			battlePlayerCardGroup._0024DsC(item);
		}
	}

	public List<int> _0024OrC(ControllerId _1, int _1, ConfigDataSouShenEffectInfo _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("GetDiscoverInfoByController no controller:{0}", _1);
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (_1 == null)
		{
			DebugUtility._0024pdb("GetDiscoverInfoByController effectConf==null");
			return EnumerableEmptyRefs.EmptyListInts;
		}
		RandomFix64 randomFix = new RandomFix64();
		randomFix.SetSeed(new Fix64(_1));
		List<int> list = new List<int>();
		int p = _1.P3;
		Predicate<BattleSouShenCard> predicate = (BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024uLA((SouShenCardType)_1.P4, SouShenTag.SouShenTag_None);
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
			list2 = battlePlayerCardGroup._0024zKA(predicate);
			goto IL_0153;
		case DiscoverTargetType.DiscoverTargetType_EnemyCardLib:
		{
			ControllerId controllerId = _0024NrC(_1);
			if (controllerId == ControllerId.ControllerId_None)
			{
				break;
			}
			BattlePlayerCardGroup battlePlayerCardGroup2 = _0024AkA(controllerId);
			if (battlePlayerCardGroup2 == null)
			{
				break;
			}
			list2 = battlePlayerCardGroup2._0024zKA(predicate);
			goto IL_0153;
		}
		case DiscoverTargetType.DiscoverTargetType_CareerCard:
			{
				int num = _0024fRC(_1)._0024AHA();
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
		DebugUtility._0024Odb("GetDiscoverInfoByController randomSeed={0} result=={1}", _1, list.ToString('|'));
		return list;
	}

	public List<int> _0024hrC(ControllerId _1, BattleSouShenCard _1)
	{
		if (_0024AkA(_1) == null)
		{
			DebugUtility._0024pdb("SouShenCardDiscoverInfoGet no controller:{0}", _1);
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (_1 == null)
		{
			DebugUtility._0024pdb("SouShenCardDiscoverInfoGet no card");
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!_1._0024tLA())
		{
			DebugUtility._0024pdb("SouShenCardDiscoverInfoGet not HasDiscoverEffect cardId:{0}", _1._0024MLA());
			return EnumerableEmptyRefs.EmptyListInts;
		}
		if (!(_1._0024qLA() is SouShenSpellSimpleCardInfo souShenSpellSimpleCardInfo))
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		int num = _1._0024TLA();
		ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = souShenSpellSimpleCardInfo._0024Emb();
		return _0024OrC(_1, num, configDataSouShenEffectInfo);
	}

	public IEnumerable<XiyouRelicInfo> _0024HrC()
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(ControllerId.ControllerId_AttackPlayer0);
		if (battlePlayerCardGroup != null)
		{
			return battlePlayerCardGroup._0024iLA();
		}
		return Enumerable.Empty<XiyouRelicInfo>();
	}

	protected void _0024VJA(ControllerId _1, BattleSouShenCard _1, bool _1)
	{
		if (_1)
		{
			IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024oyC();
			battleCompProcessQueue._0024bab();
			battleCompProcessQueue._0024tab(_1, _1._0024NLA(), _1._0024MLA());
			battleCompProcessQueue._0024bab();
		}
		_0024UJA(_1, _1);
		_0024CkA(_1);
	}

	public void _0024XrC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			return;
		}
		List<BattleSouShenCard> list = battlePlayerCardGroup._0024bsC();
		if (_1 < list.Count)
		{
			List<int> list2 = new List<int>();
			for (int num = list.Count - 1; num >= _1; num--)
			{
				list2.Add(list.get_Item(num)._0024NLA());
			}
			battlePlayerCardGroup._0024SKA(list2, _1: false);
		}
	}

	public BattleSouShenCard _0024ARC(int _1)
	{
		return new BattleSouShenCard(_1, _0024akA(), this);
	}

	public IBattleActorEnv _0024bRC()
	{
		return m_owner as IBattleActorEnv;
	}

	public void _0024BRC(int _1)
	{
		_0024cQ.Remove(_1);
	}

	public int _0024cRC()
	{
		return m_compFight._0024gUC();
	}

	public BattleType _0024CRC()
	{
		return m_owner._0024Qzc();
	}

	public void _0024dRC(Func<ControllerId, BattleSouShenCard, bool> _1)
	{
		m_compEventDispatcher._0024BxC(_1);
	}

	public void _0024DRC(Func<ControllerId, BattleSouShenCard, bool> _1)
	{
		m_compEventDispatcher._0024cxC(_1);
	}

	public IBattleCompProcessQueue _0024eRC()
	{
		return m_compProcessQueue;
	}

	public PlayCardLock _0024ERC()
	{
		return m_lock;
	}

	public BattleActorSouShenMonsterRefiner _0024fRC(ControllerId _1)
	{
		return m_compActor._0024BqC(_1);
	}

	public int _0024FRC(ControllerId _1)
	{
		int num = m_compPlayerEnv4SouShenCard._0024yzA(_1, SouShenCardCustomConfigDataType.SouShenCardCustomConfigDataType_InitCost);
		if (num > 0)
		{
			return num;
		}
		return ConfigDataSouShenCardGameRuleInfo.Instance.InitCost;
	}

	public int _0024gRC(ControllerId _1)
	{
		int num = m_compPlayerEnv4SouShenCard._0024yzA(_1, SouShenCardCustomConfigDataType.SouShenCardCustomConfigDataType_DrawCardCount);
		if (num > 0)
		{
			return num;
		}
		return ConfigDataSouShenCardGameRuleInfo.Instance.DrawCardCount;
	}

	private bool _0024GRC()
	{
		return m_compFight._0024fUC();
	}

	bool IBattlePlayerCardGroupEnv._0024AsC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GRC
		return this._0024GRC();
	}

	public int _0024hRC()
	{
		return _0024iRC(int.MaxValue);
	}

	public void _0024qrC(ControllerId _1, FightCmd _1, BattleSouShenCard _1)
	{
		int num = _1._0024MLA();
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(num);
		if (configDataSouShenMonsterCardInfo == null)
		{
			DebugUtility._0024Pdb("ProcessMonsterCard:Spell card Id={1} not find", num);
		}
		else
		{
			_0024rrC(configDataSouShenMonsterCardInfo.CardEffects, _1, _1, _1);
		}
	}

	public void _0024QrC(ControllerId _1, FightCmd _1, BattleSouShenCard _1)
	{
		int num = _1._0024MLA();
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(num);
		if (configDataSouShenSpellCardInfo == null)
		{
			DebugUtility._0024Pdb("ProcessSpellCard:Spell card Id={1} not find", num);
		}
		else
		{
			_0024rrC(configDataSouShenSpellCardInfo.CardEffects, _1, _1, _1);
		}
	}

	public void _0024RrC(ControllerId _1, BattleSouShenCard _1)
	{
		if (_0024AkA(_1) != null && _1._0024OLA(SouShenTag.SouShenTag_Echo))
		{
			BattleSouShenCard battleSouShenCard = _0024ARC(_1._0024MLA());
			battleSouShenCard._0024pLA(SouShenTag.SouShenTag_Temp);
			_0024aRC(_1, battleSouShenCard, SouShenCardSrcType.Get);
		}
	}

	public void _0024srC(ControllerId _1, int _1, ISouShenBufOwner _1 = null)
	{
		_0024AkA(_1)._0024DsC(_1, _1);
	}

	public void _0024SrC(ControllerId _1, IEnumerable<int> _1, ISouShenBufOwner _1 = null)
	{
		foreach (int item in _1)
		{
			_0024srC(_1, item, _1);
		}
	}

	public void _0024trC(ControllerId _1, IEnumerable<int> _1, bool _1)
	{
		foreach (int item in _1)
		{
			_0024wJA(_1, item, _1);
		}
	}

	private void _0024wJA(ControllerId _1, int _1, bool _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		SouShenBufBase souShenBufBase = battlePlayerCardGroup._0024TlA(_1);
		if (souShenBufBase == null)
		{
			if (!_1)
			{
				DebugUtility._0024pdb("TriggerBuf failed, not buf:{0}", _1);
				return;
			}
			souShenBufBase = battlePlayerCardGroup._0024DsC(_1);
		}
		souShenBufBase._0024kJA(null);
	}

	public void _0024TrC(ControllerId _1, BattleActorBase _1)
	{
		_0024AkA(_1)._0024ELA(_1);
	}

	public void _0024urC(ControllerId _1, int _1)
	{
		CardRecord cardRecord = _0024zkA(_1, null, _1, RecordType.RecordType_MonsterRefinerSpell);
		IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024oyC();
		battleCompProcessQueue._0024bab();
		battleCompProcessQueue._0024Wab(_1, cardRecord);
		battleCompProcessQueue._0024bab();
	}

	public int _0024UrC(ControllerId _1)
	{
		return _0024AkA(_1)._0024BlA();
	}

	public void _0024vrC(ControllerId _1)
	{
		_0024AkA(_1)._0024clA();
	}

	public void _0024VrC()
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(ControllerId.ControllerId_AttackPlayer0);
		if (battlePlayerCardGroup != null)
		{
			BattlePlayerCardGroup battlePlayerCardGroup2 = _0024AkA(ControllerId.ControllerId_DefendPlayer0);
			if (battlePlayerCardGroup2 != null)
			{
				List<BattleSouShenCard> list = battlePlayerCardGroup._0024ilA();
				List<BattleSouShenCard> list2 = battlePlayerCardGroup2._0024ilA();
				_0024uJA(battlePlayerCardGroup, list2);
				_0024uJA(battlePlayerCardGroup2, list);
				m_compProcessQueue._0024Yab(ControllerId.ControllerId_AttackPlayer0, list, list2);
				m_compProcessQueue._0024Yab(ControllerId.ControllerId_DefendPlayer0, list2, list);
				m_compProcessQueue._0024AZc();
			}
		}
	}

	public BattleSouShenCard _0024wrC(ControllerId _1, int _1)
	{
		return _0024AkA(_1)?._0024FlA(_1);
	}

	public BattleSouShenCard _0024WrC(ControllerId _1, int _1)
	{
		return _0024AkA(_1)?._0024IlA(_1);
	}

	public void _0024xrC(ControllerId _1, BattleSouShenCard _1, BattleSouShenCard _1)
	{
		_0024AkA(_1)?._0024JlA(_1, _1);
	}

	private void _0024WJA(ControllerId _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null || !_1._0024OLA(SouShenTag.SouShenTag_Mix))
		{
			return;
		}
		List<int> souShenCardMixIds = ConfigDataLoader.Instance.GetSouShenCardMixIds(_1._0024MLA());
		Dictionary<int, int> dictionary = battlePlayerCardGroup._0024gLA();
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
				BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024VKA(cardId);
				if (battleSouShenCard != null)
				{
					list.Add(battleSouShenCard);
				}
			}
			m_compProcessQueue._0024vab(_1, SouShenCardRemoveSrcType.Mix, list);
			_0024ZrC(_1, configDataSouShenCardMixInfo.MixedCardId, SouShenCardSrcType.BattleSceneAction);
			break;
		}
	}

	private void _0024xJA()
	{
		_0024BQ = new BattleRecordSouShenCardExtraInfo();
		m_compRecord._0024VwC().m_extraInfo = _0024BQ;
	}

	private void _0024XJA(ControllerId _1, List<int> _1, List<int> _1, List<int> _1)
	{
		if (_0024BQ != null && _0024BQ._0024HEb(_1) == null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = new BattleRecordSouShenCardExtraInfo.SouShenCardRecord();
			souShenCardRecord.ControllerId = _1;
			souShenCardRecord.ExchangeCardList.AddRange(_1);
			souShenCardRecord.InitHandCardList.AddRange(_1);
			souShenCardRecord.AfterExchangeHandCardList.AddRange(_1);
			_0024BQ.m_playerCardRecords.Add(souShenCardRecord);
		}
	}

	private BattleRecordSouShenCardExtraInfo.SouShenCardTurnRecord _0024yJA(BattleRecordSouShenCardExtraInfo.SouShenCardRecord _1)
	{
		int turn = _0024cRC();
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

	private void _0024YJA(ControllerId _1, int _1)
	{
		if (_0024BQ != null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = _0024BQ._0024HEb(_1);
			if (souShenCardRecord != null)
			{
				_0024yJA(souShenCardRecord).GetCards.Add(_1);
			}
		}
	}

	private void _0024zJA(ControllerId _1, int _1)
	{
		if (_0024BQ != null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = _0024BQ._0024HEb(_1);
			if (souShenCardRecord != null)
			{
				_0024yJA(souShenCardRecord).PlayCards.Add(_1);
			}
		}
	}

	private void _0024ZJA(ControllerId _1)
	{
		if (_0024BQ != null)
		{
			BattleRecordSouShenCardExtraInfo.SouShenCardRecord souShenCardRecord = _0024BQ._0024HEb(_1);
			if (souShenCardRecord != null)
			{
				_0024yJA(souShenCardRecord).RemainMana = _0024ArC(_1);
			}
		}
	}

	public List<BattleSouShenCard> _0024XQC(ControllerId _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		return battlePlayerCardGroup._0024bsC();
	}

	public BattleSouShenCard _0024yQC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("GetHandCardInfo, no controller:{0}", _1);
			return null;
		}
		return battlePlayerCardGroup._0024elA(_1);
	}

	public BattleSouShenCard _0024YQC(ControllerId _1, int _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("GetCardInstanceInfo, no controller:{0}", _1);
			return null;
		}
		BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024elA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024GlA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024DlA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024glA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = battlePlayerCardGroup._0024hlA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		return null;
	}

	public BattleActorBase _0024zQC(ControllerId _1, int _1)
	{
		BattleActorBase value = null;
		if (_0024cQ.TryGetValue(_1, out value))
		{
			return value;
		}
		m_compBasic._0024Mzc(_1: true);
		try
		{
			BattleSouShenCard battleSouShenCard = _0024YQC(_1, _1);
			if (battleSouShenCard == null)
			{
				return null;
			}
			if (battleSouShenCard._0024oLA() == SouShenCardType.SouShenCardType_Monster)
			{
				value = m_compActor._0024DqC(battleSouShenCard);
			}
			else if (battleSouShenCard._0024oLA() == SouShenCardType.SouShenCardType_Character)
			{
				value = m_compActor._0024CqC(battleSouShenCard);
			}
			if (value != null)
			{
				_0024cQ.Add(_1, value);
			}
		}
		finally
		{
			m_compBasic._0024Mzc(_1: false);
		}
		return value;
	}

	public int _0024ZQC(ControllerId _1)
	{
		return _0024AkA(_1)?.LibCardCount ?? 0;
	}

	public List<BattleSouShenCard> _0024HRC(int _1, Predicate<ConfigDataSouShenCardInfo> _1)
	{
		List<ConfigDataSouShenCardInfo> list = SouShenHelper._0024WLb(_1);
		List<BattleSouShenCard> list2 = new List<BattleSouShenCard>();
		if (list.Count > 0)
		{
			for (int num = _1; num > 0; num--)
			{
				ConfigDataSouShenCardInfo configDataSouShenCardInfo = list.get_Item(_0024iRC(list.Count));
				BattleSouShenCard item = _0024ARC(configDataSouShenCardInfo.ID);
				list2.Add(item);
			}
		}
		return list2;
	}

	private int _0024akA()
	{
		return _0024bQ++;
	}

	private BattlePlayerCardGroup _0024AkA(ControllerId _1)
	{
		if (_0024AQ.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	private BattlePlayerCardGroup _0024bkA(ControllerId _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			battlePlayerCardGroup = new BattlePlayerCardGroup(_1, null, this);
			_0024AQ.Add(_1, battlePlayerCardGroup);
		}
		return battlePlayerCardGroup;
	}

	private BattlePlayerCardGroup _0024BkA(ControllerId _1)
	{
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024AQ)
		{
			if (item.Key != _1)
			{
				return item.Value;
			}
		}
		return null;
	}

	private ControllerId _0024ckA(ControllerId _1)
	{
		foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item in _0024AQ)
		{
			if (item.Key != _1)
			{
				return item.Key;
			}
		}
		return ControllerId.ControllerId_None;
	}

	public int _0024iRC(int _1)
	{
		return m_compBasic._0024jzc(_1);
	}

	private void _0024CkA(ControllerId _1)
	{
		BattleEventOnSouShenMilling battleEventOnSouShenMilling = new BattleEventOnSouShenMilling(_1);
		m_compFight._0024cUC(battleEventOnSouShenMilling);
		m_compFight._0024tvC(battleEventOnSouShenMilling);
	}

	private void _0024dkA(ControllerId _1)
	{
		BattleEventOnSouShenEndTurn battleEventOnSouShenEndTurn = new BattleEventOnSouShenEndTurn(_1);
		m_compFight._0024tvC(battleEventOnSouShenEndTurn);
	}

	public FightCmd _0024yrC(ControllerId _1, BattleActorChar _1)
	{
		bool _2 = false;
		if (_0024DkA(_1))
		{
			FightCmd fightCmd = _0024fkA(_1, out _2);
			if (fightCmd != null)
			{
				DebugUtility._0024Odb("GenPlayCardCmd4NpcTeam controllerId:{0} cmd={1}", _1, fightCmd.ToString());
				return fightCmd;
			}
		}
		return _0024jkA(_1, _1, _2);
	}

	protected bool _0024DkA(ControllerId _1)
	{
		if (_1 != ControllerId.ControllerId_DefendPlayer0 || m_battleTurnNpcCardActionDic.Count <= 0)
		{
			return m_controllerNpcCardActionDic.ContainsKey(_1);
		}
		return true;
	}

	protected void _0024ekA(ControllerId _1, SouShenCardGroupInfo _1)
	{
		if (_1 != ControllerId.ControllerId_DefendPlayer0)
		{
			return;
		}
		int num = _1._0024nLb();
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
			SouShenBattlePlayerCardActionType souShenBattlePlayerCardActionType = battleSouShenNpcCardActionInfo._0024LKA();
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

	private List<BattleSouShenNpcCardActionInfo> _0024EkA(ControllerId _1)
	{
		int key = m_compFight._0024gUC();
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

	private FightCmd _0024fkA(ControllerId _1, out bool _1)
	{
		int num = m_compFight._0024gUC();
		_1 = false;
		List<BattleSouShenNpcCardActionInfo> list = _0024EkA(_1);
		if (list == null)
		{
			return null;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024BqC(_1);
		BattleTeamBase battleTeamBase = m_compActor._0024IqC(_1);
		foreach (BattleSouShenNpcCardActionInfo item in list)
		{
			if (item.Triggered)
			{
				continue;
			}
			item.Triggered = true;
			ConfigDataSouShenBattlePlayerCardActionInfo conf = item.Conf;
			List<GridPosition> list2 = _0024FkA(_1, conf);
			Grid2D grid2D = Grid2D.Null;
			Grid2D grid2D2 = Grid2D.Null;
			if (list2.Count >= 1)
			{
				grid2D = list2.get_Item(0)._0024yH();
			}
			if (list2.Count >= 2)
			{
				grid2D2 = list2.get_Item(1)._0024yH();
			}
			switch (item._0024LKA())
			{
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCard:
			{
				if (conf.Param1.Count == 0)
				{
					DebugUtility._0024Pdb("GenPlayCardCmd4NpcTeam actionId:{0} param1 is empty.", item.Id);
					break;
				}
				int num2 = conf.Param1.get_Item(0);
				BattleSouShenCard battleSouShenCard = _0024AkA(_1)._0024ElA(num2);
				if (battleSouShenCard == null)
				{
					DebugUtility._0024Pdb("GenPlayCardCmd4NpcTeam actionId:{0} param1 card not find.", item.Id);
					break;
				}
				int num3 = _0024JkA(_1, battleSouShenCard);
				return FightCmdGenerator._0024HHb(battleTeamBase._0024kHA(), battleActorSouShenMonsterRefiner._0024EbC(), battleSouShenCard._0024NLA(), num3, num, grid2D, grid2D2);
			}
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_EndTurn:
				return FightCmdGenerator._0024iHb(battleTeamBase._0024JHA(), battleTeamBase._0024kHA(), num);
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_CastMonsterRefinerSpell:
				return FightCmdGenerator._0024IHb(battleTeamBase._0024kHA(), battleActorSouShenMonsterRefiner._0024EbC(), _0024kkA(battleActorSouShenMonsterRefiner), num, grid2D, grid2D2);
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCardEnd:
				_1 = true;
				return null;
			case SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_BattleWin:
			{
				if (conf.Param1.Count == 0)
				{
					DebugUtility._0024Pdb("GenPlayCardCmd4NpcTeam actionId:{0} param1 is empty.", item.Id);
					break;
				}
				BattleTeamType battleTeamType = (BattleTeamType)conf.Param1.get_Item(0);
				m_owner._0024SyC()._0024kVC(battleTeamType);
				return null;
			}
			}
		}
		_1 = true;
		return null;
	}

	private List<GridPosition> _0024FkA(ControllerId _1, ConfigDataSouShenBattlePlayerCardActionInfo _1)
	{
		if (_1.PosSelectType != SouShenCardEffectSelectType.SouShenCardEffectSelectType_None)
		{
			GridPosition gridPosition = null;
			switch (_1.PosSelectType)
			{
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxPhysicAttackEnemy:
				gridPosition = _0024gkA<Fix64>(_1, "GetAttack", _1: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxMagicAttackEnemy:
				gridPosition = _0024gkA<Fix64>(_1, "GetSpirit", _1: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxAttackEnemy:
				gridPosition = _0024HkA(_1);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MinHpEnemy:
				gridPosition = _0024gkA<int>(_1, "GetCurrHp", _1: false);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxHpEnemy:
				gridPosition = _0024gkA<int>(_1, "GetCurrHp", _1: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MinHpPercentEnemy:
				gridPosition = _0024gkA<int>(_1, "GetHpPercent", _1: false);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MaxHpPercentEnemy:
				gridPosition = _0024gkA<int>(_1, "GetHpPercent", _1: true);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_MoreTargetCount:
				gridPosition = _0024ikA(_1, _1);
				break;
			case SouShenCardEffectSelectType.SouShenCardEffectSelectType_SuitablePlayCharacterPos:
				gridPosition = _0024IkA(_1, _1);
				break;
			}
			if (gridPosition != null)
			{
				return new List<GridPosition> { gridPosition };
			}
		}
		return _1.PosParam;
	}

	private GridPosition _0024gkA<T>(ControllerId _1, string _1, bool _1) where T : IComparable<T>
	{
		MethodInfo method = typeof(BattleActorChar).GetMethod(_1);
		if (method != null)
		{
			BattleActorChar battleActorChar = _0024GkA<T>(_1, method, _1);
			if (battleActorChar != null)
			{
				return battleActorChar._0024pbC()._0024YH();
			}
		}
		return GridPosition.Zero;
	}

	private BattleActorChar _0024GkA<T>(ControllerId _1, MethodInfo _1, bool _1) where T : IComparable<T>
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
		foreach (BattleActorChar item in _0024hkA(_1))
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

	private IEnumerable<BattleActorChar> _0024hkA(ControllerId _1)
	{
		foreach (BattleActorChar item in m_compActor._0024NqC())
		{
			if (item._0024yfC() != _1)
			{
				yield return item;
			}
		}
	}

	private GridPosition _0024HkA(ControllerId _1)
	{
		Fix64 fix = Fix64.MinValue;
		GridPosition result = GridPosition.Zero;
		MethodInfo method = typeof(BattleActorChar).GetMethod("GetAttack");
		if (method != null)
		{
			BattleActorChar battleActorChar = _0024GkA<Fix64>(_1, method, _1: true);
			if (battleActorChar != null)
			{
				fix = battleActorChar.GetAttack();
				result = battleActorChar._0024pbC()._0024YH();
			}
		}
		MethodInfo method2 = typeof(BattleActorChar).GetMethod("GetSpirit");
		if (method2 != null)
		{
			BattleActorChar battleActorChar2 = _0024GkA<Fix64>(_1, method2, _1: true);
			if (battleActorChar2 != null && battleActorChar2.GetSpirit() > fix)
			{
				result = battleActorChar2._0024pbC()._0024YH();
			}
		}
		return result;
	}

	private GridPosition _0024ikA(ControllerId _1, ConfigDataSouShenBattlePlayerCardActionInfo _1)
	{
		if (_1.ActionType == SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCard)
		{
			int num = _1.Param1.get_Item(0);
			BattleSouShenCard battleSouShenCard = _0024AkA(_1)._0024ElA(num);
			if (battleSouShenCard == null)
			{
				DebugUtility._0024Pdb("GetMoreTargetCountPos actionId:{0} param1 card not find.", _1.ID);
			}
			else if (SouShenHelper._0024VLb(battleSouShenCard._0024MLA()))
			{
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024BqC(_1);
				if (battleActorSouShenMonsterRefiner != null && m_compFight._0024RuC(_1, battleSouShenCard._0024NLA(), out var _, out var _3) && _3 != null && _3.Any())
				{
					return m_compFight._0024QuC(battleActorSouShenMonsterRefiner, battleSouShenCard, _3)._0024YH();
				}
			}
		}
		return GridPosition.Zero;
	}

	private GridPosition _0024IkA(ControllerId _1, ConfigDataSouShenBattlePlayerCardActionInfo _1)
	{
		if (_1.ActionType == SouShenBattlePlayerCardActionType.SouShenBattlePlayerCardActionType_PlayCard)
		{
			int num = _1.Param1.get_Item(0);
			BattleSouShenCard battleSouShenCard = _0024AkA(_1)._0024ElA(num);
			if (battleSouShenCard == null)
			{
				DebugUtility._0024Pdb("GetSuitablePlayCharacterPos actionId:{0} param1 card:{1} not find.", _1.ID, num);
			}
			else if (battleSouShenCard._0024oLA() != SouShenCardType.SouShenCardType_Character && battleSouShenCard._0024oLA() != SouShenCardType.SouShenCardType_Monster)
			{
				DebugUtility._0024Pdb("GetSuitablePlayCharacterPos actionId:{0} param1 card:{1} error type", _1.ID, num);
			}
			else
			{
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024BqC(_1);
				if (battleActorSouShenMonsterRefiner != null && m_compFight._0024RuC(_1, battleSouShenCard._0024NLA(), out var _, out var _3) && _3 != null && _3.Any())
				{
					return _0024LkA(_1, battleSouShenCard, _3, battleActorSouShenMonsterRefiner)._0024YH();
				}
			}
		}
		return GridPosition.Zero;
	}

	private FightCmd _0024jkA(ControllerId _1, BattleActorChar _1, bool _1)
	{
		if (_1 == ControllerId.ControllerId_None)
		{
			return null;
		}
		BattleTeamBase battleTeamBase = m_compActor._0024IqC(_1);
		if (_1 == null)
		{
			return FightCmdGenerator._0024iHb(battleTeamBase._0024JHA(), battleTeamBase._0024kHA(), _0024cRC());
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return null;
		}
		Grid2D grid2D = Grid2D.Null;
		Grid2D grid2D2 = Grid2D.Null;
		if (!_1 && battleActorSouShenMonsterRefiner._0024zhA(out var _2))
		{
			if (m_compFight._0024tuC(_1, out _2, out var _3) && _3 != null && _3.Any())
			{
				grid2D = _0024mkA(_1, _3, battleActorSouShenMonsterRefiner);
			}
			if (m_compFight._0024ZuC(_1, grid2D, grid2D2, out _2))
			{
				return FightCmdGenerator._0024IHb(battleTeamBase._0024kHA(), battleActorSouShenMonsterRefiner._0024EbC(), _0024kkA(battleActorSouShenMonsterRefiner), _0024cRC(), grid2D, grid2D2);
			}
		}
		if (!_1)
		{
			foreach (BattleSouShenCard item in _0024AkA(_1)._0024GLA())
			{
				int num = item._0024NLA();
				if (m_compFight._0024xuC(_1, num, out _2))
				{
					grid2D = Grid2D.Null;
					grid2D2 = Grid2D.Null;
					bool flag = item._0024oLA() == SouShenCardType.SouShenCardType_Character || item._0024oLA() == SouShenCardType.SouShenCardType_Monster;
					if (m_compFight._0024RuC(_1, num, out _2, out var _4) && _4 != null && _4.Any())
					{
						grid2D = _0024LkA(_1, item, _4, battleActorSouShenMonsterRefiner);
					}
					if (Grid2D._0024afb(grid2D, Grid2D.Null) && !flag && m_compFight._0024vuC(_1, num) > 1 && m_compFight._0024suC(_1, num, grid2D, out _2, out _4))
					{
						grid2D2 = _0024KkA(_4, battleActorSouShenMonsterRefiner);
					}
					if (m_compFight._0024XuC(_1, num, grid2D, grid2D2, out _2))
					{
						int num2 = _0024JkA(_1, item);
						return FightCmdGenerator._0024HHb(battleTeamBase._0024kHA(), battleActorSouShenMonsterRefiner._0024EbC(), num, num2, _0024cRC(), grid2D, grid2D2);
					}
				}
			}
		}
		if (_1._0024qeC())
		{
			return FightCmdGenerator._0024iHb(battleTeamBase._0024JHA(), battleTeamBase._0024kHA(), _0024cRC());
		}
		return null;
	}

	private int _0024JkA(ControllerId _1, BattleSouShenCard _1)
	{
		int result = 0;
		if (_1._0024tLA())
		{
			List<int> list = _0024hrC(_1, _1);
			if (list != null && list.Count != 0)
			{
				result = list.get_Item(0);
			}
		}
		return result;
	}

	private int _0024kkA(BattleActorSouShenMonsterRefiner _1)
	{
		int result = 0;
		if (_1 != null && _1._0024GHA())
		{
			List<int> list = _1._0024HHA();
			if (list != null && list.Count != 0)
			{
				result = list.get_Item(0);
			}
		}
		return result;
	}

	private Grid2D _0024KkA(List<Grid2D> _1, BattleActorBase _1)
	{
		Grid2D result = Grid2D.Null;
		int num = int.MinValue;
		foreach (Grid2D item in _1)
		{
			int num2 = Grid2D._0024YEb(item, _1._0024pbC());
			if (num2 > num)
			{
				result = item;
				num = num2;
			}
		}
		return result;
	}

	private Grid2D _0024lkA(ControllerId _1, CharacterPlaceType _1, List<Grid2D> _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024BqC(_1);
		BattleActorBase battleActorBase = m_compActor._0024EqC(_1);
		Grid2D grid2D = battleActorSouShenMonsterRefiner._0024pbC();
		Grid2D enemyBaseGrid = battleActorBase._0024pbC();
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
			List<BattleActorBase> list2 = battleActorBase._0024KbC()._0024MHA();
			BattleActorBase battleActorBase2 = null;
			foreach (BattleActorBase item in list2)
			{
				if (item != battleActorBase)
				{
					if (battleActorBase2 == null)
					{
						battleActorBase2 = item;
					}
					else if ((findXMin && battleActorBase2._0024pbC().X < item._0024pbC().X) || (findXMax && battleActorBase2._0024pbC().X > item._0024pbC().X) || (findYMin && battleActorBase2._0024pbC().Y < item._0024pbC().Y) || (flag2 && battleActorBase2._0024pbC().Y > item._0024pbC().Y))
					{
						battleActorBase2 = item;
					}
				}
			}
			if (battleActorBase2 != null)
			{
				Grid2D testGrid = battleActorBase2._0024pbC();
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

	private Grid2D _0024LkA(ControllerId _1, BattleSouShenCard _1, List<Grid2D> _1, BattleActorSouShenMonsterRefiner _1)
	{
		if (_1._0024oLA() == SouShenCardType.SouShenCardType_Character || _1._0024oLA() == SouShenCardType.SouShenCardType_Monster)
		{
			CharacterPlaceType characterPlaceType = _1._0024bHA().CharacterPlaceType;
			return _0024lkA(_1, characterPlaceType, _1);
		}
		if (SouShenHelper._0024VLb(_1._0024MLA()))
		{
			return m_compFight._0024QuC(_1, _1, _1);
		}
		return _0024KkA(_1, _1);
	}

	private Grid2D _0024mkA(ControllerId _1, List<Grid2D> _1, BattleActorSouShenMonsterRefiner _1)
	{
		if (SouShenHelper._0024wLb(_1._0024aHA()))
		{
			return m_compFight._0024ruC(_1, _1._0024aHA(), _1);
		}
		return _0024KkA(_1, _1);
	}

	public void _0024IRC(ControllerId _1, int _1)
	{
		if (!m_controllerNpcCardActionDic.TryGetValue(_1, out var value))
		{
			value = new List<BattleSouShenNpcCardActionInfo>();
			m_controllerNpcCardActionDic.Add(_1, value);
		}
		BattleSouShenNpcCardActionInfo item = new BattleSouShenNpcCardActionInfo(_1);
		value.Add(item);
	}

	public void _0024jRC(IEnumerable<int> _1, ControllerId _1, FightCmd _1, BattleSouShenCard _1)
	{
		_0024rrC(_1, _1, _1, _1);
	}

	public void _0024JRC(ControllerId _1, int _1)
	{
		_0024kRC(_1, _1, null, null);
	}

	public void _0024rrC(IEnumerable<int> _1, ControllerId _1, FightCmd _1, BattleSouShenCard _1, BattleActorSouShenMonsterRefiner _1 = null)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			_0024kRC(_1, item, _1, _1, _1);
		}
	}

	public void _0024kRC(ControllerId _1, int _1, FightCmd _1, BattleSouShenCard _1, BattleActorSouShenMonsterRefiner _1 = null)
	{
		ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(_1);
		if (configDataSouShenEffectInfo != null)
		{
			int num = _1?.m_param1 ?? 0;
			int num2 = _1?.m_param2 ?? 0;
			switch (configDataSouShenEffectInfo.EffectType)
			{
			case SouShenEffectType.SouShenEffectType_RandomCardCostFix:
				_0024MkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_CastSkill:
				_0024nkA(_1, configDataSouShenEffectInfo, num, num2);
				return;
			case SouShenEffectType.SouShenEffectType_AttachActorBuf:
				_0024NkA(_1, configDataSouShenEffectInfo, num);
				return;
			case SouShenEffectType.SouShenEffectType_AttachCardBuf:
				_0024okA(_1, configDataSouShenEffectInfo, _1);
				return;
			case SouShenEffectType.SouShenEffectType_DrawCard:
				_0024OkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_SpecifyDrawCard:
				_0024pkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_AddManaPoint:
				_0024PkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_PutCardIntoHand:
				_0024qkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_CopyActorWithCost:
				_0024QkA(_1, configDataSouShenEffectInfo, num);
				return;
			case SouShenEffectType.SouShenEffectType_RandomCopyCardFromDeck:
				_0024rkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_RandomCopyCardFromAll:
				_0024RkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_RedrawAllHandCard:
				_0024skA(_1, configDataSouShenEffectInfo, _1);
				return;
			case SouShenEffectType.SouShenEffectType_GainCardBySkillKillNum:
				_0024SkA(_1, configDataSouShenEffectInfo, _1);
				return;
			case SouShenEffectType.SouShenEffectType_MonsterPouch:
				_0024tkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_MinionDissuade:
				_0024TkA(_1, configDataSouShenEffectInfo, num);
				return;
			case SouShenEffectType.SouShenEffectType_TakeOpponentHandCardByMaxCostAndPutIntoLib:
				_0024ukA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_PutCardIntoLib:
				_0024UkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_GetCardFromPool:
				_0024vkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_DisperseMonsterTalentBuf:
				_0024VkA(_1, configDataSouShenEffectInfo, num);
				return;
			case SouShenEffectType.SouShenEffectType_Discover:
				_0024wkA(_1, _1, _1, _1);
				return;
			case SouShenEffectType.SouShenEffectType_AddDrawCardNum:
				_0024WkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_SetHandCardMax:
				_0024xkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_SetManaPointMax:
				_0024XkA(_1, configDataSouShenEffectInfo);
				return;
			case SouShenEffectType.SouShenEffectType_AttachCardBufToCharacter:
				_0024ykA(_1, configDataSouShenEffectInfo, num);
				return;
			}
			DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectPipeline EffectType not implementation. id:{0} type:{1}", _1, configDataSouShenEffectInfo.EffectType);
		}
	}

	private void _0024MkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		NumericalALG p = (NumericalALG)_1.P1;
		int p2 = _1.P2;
		int p3 = _1.P3;
		SouShenCardType cardType = (SouShenCardType)_1.P4;
		SouShenTag tag = (SouShenTag)_1.P5;
		int p4 = _1.P6;
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			return;
		}
		bool needFilterZeroCost = p == NumericalALG.NumericalALG_Add && p2 < 0;
		Predicate<BattleSouShenCard> predicate = (BattleSouShenCard battleSouShenCard) => (!needFilterZeroCost || !(battleSouShenCard._0024rLA() == Fix64.Zero)) && battleSouShenCard._0024uLA(cardType, tag);
		IEnumerable<BattleSouShenCard> enumerable = EnumerableEmptyRefs.EmptySouShenCardList;
		switch (p4)
		{
		case 1:
			enumerable = battlePlayerCardGroup._0024pKA(p3, predicate);
			break;
		case 2:
			enumerable = battlePlayerCardGroup._0024PKA(p3, predicate);
			break;
		default:
			DebugUtility._0024Pdb("EffectForCardCostFix not support cardSource:{0}", p4);
			break;
		}
		IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024oyC();
		battleCompProcessQueue._0024bab();
		foreach (BattleSouShenCard item in enumerable)
		{
			item._0024WLA(NumericalId.NumericalId_CardCost, p, new Fix64(p2));
			if (p4 == 1)
			{
				battleCompProcessQueue._0024Vab(_1, item, p2);
			}
		}
		battleCompProcessQueue._0024bab();
	}

	private void _0024nkA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1, int _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActor._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			DebugUtility._0024Pdb("EffectForCastSkill, no monster refiner :{0}", _1);
			return;
		}
		int p = _1.P1;
		ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024gdC(p);
		Grid2D grid2D = ((actorSkillBase == null || !actorSkillBase._0024QCA()) ? new Grid2D(_1) : battleActorSouShenMonsterRefiner._0024pbC());
		if (!battleActorSouShenMonsterRefiner._0024NEC(p, grid2D, new Grid2D(_1), out var _2))
		{
			DebugUtility._0024Pdb($"EffectForCastSkill Error controllerId:{_1}, skillId:{p}, param1:{_1}, errCode:{_2}");
		}
		battleActorSouShenMonsterRefiner._0024GdC(p);
	}

	private void _0024NkA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1)
	{
		Grid2D grid2D = new Grid2D(_1);
		BattleActorChar battleActorChar = m_compActor._0024RqC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForAttachActorBuf target is null. grid:{0}", grid2D);
		}
		else
		{
			battleActorChar._0024jcC(_1.P1, 1, -1, BufSrcType.SouShenCard, null, null, null, null);
		}
	}

	private void _0024okA(ControllerId _1, ConfigDataSouShenEffectInfo _1, BattleSouShenCard _1)
	{
		int p = _1.P1;
		((_1.P2 == 0) ? _0024AkA(_1) : _0024BkA(_1))?._0024DsC(p, _1);
	}

	private void _0024OkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		int p = _1.P1;
		ControllerId controllerId = ((_1.P2 == 0) ? _1 : _0024ckA(_1));
		_0024zrC(controllerId, DrawCardLocation.Top, p);
	}

	private void _0024pkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		int p = _1.P1;
		SouShenCardType type = (SouShenCardType)_1.P2;
		SouShenTag tag = (SouShenTag)_1.P3;
		DrawCardLocation p2 = (DrawCardLocation)_1.P4;
		_0024zrC(_1, p2, p, _1: false, (BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024uLA(type, tag));
	}

	private void _0024PkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		_0024AkA(_1)?._0024NlA(_1.P1);
	}

	private void _0024qkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		for (int i = 0; i < _1.P2; i++)
		{
			BattleSouShenCard battleSouShenCard = _0024ARC(_1.P1);
			_0024aRC(_1, battleSouShenCard, SouShenCardSrcType.Get);
		}
	}

	private void _0024QkA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1)
	{
		int p = _1.P1;
		Grid2D grid2D = new Grid2D(_1);
		BattleActorChar battleActorChar = m_compActor._0024RqC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForCopyActorAndSetCost target is null. grid:{0}", grid2D);
			return;
		}
		if (!(battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForCopyActorAndSetCost target is not soushen actor. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024VhA();
		if (battleSouShenCard == null)
		{
			DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForCopyActorAndSetCost target card null. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard2 = _0024ARC(battleSouShenCard._0024MLA());
		if (battleSouShenCard2._0024qLA() is SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo)
		{
			souShenCharacterSimpleCardInfo._0024emb(battleActorSouShenCharacterBase._0024OCC(), battleActorSouShenCharacterBase._0024sCC());
			souShenCharacterSimpleCardInfo.SkinId = battleActorSouShenCharacterBase._0024ReC();
		}
		DebugUtility._0024Odb("EffectForCopyActorAndSetCost add card {0} instanceId {1}", battleSouShenCard._0024MLA(), battleSouShenCard2._0024NLA());
		_0024aRC(_1, battleSouShenCard2, SouShenCardSrcType.Get);
		if (p >= 0)
		{
			battleSouShenCard2._0024WLA(NumericalId.NumericalId_CardCost, NumericalALG.NumericalALG_Set, new Fix64(p));
			IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024oyC();
			battleCompProcessQueue._0024bab();
			battleCompProcessQueue._0024Vab(_1, battleSouShenCard2, p);
			battleCompProcessQueue._0024bab();
		}
	}

	private void _0024rkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		int p = _1.P1;
		int p2 = _1.P2;
		SouShenCardType type = (SouShenCardType)_1.P3;
		SouShenTag tag = (SouShenTag)_1.P4;
		BattlePlayerCardGroup battlePlayerCardGroup = ((p2 != 0) ? _0024BkA(_1) : _0024AkA(_1));
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("EffectForRandomCopyCardFromDeck no card deck found :{0}", _1);
			return;
		}
		foreach (BattleSouShenCard item in BattlePlayerCardGroup._0024CLA(battlePlayerCardGroup._0024YKA(), p, (int num) => m_compBasic._0024jzc(num), (BattleSouShenCard battleSouShenCard2) => battleSouShenCard2._0024uLA(type, tag)))
		{
			BattleSouShenCard battleSouShenCard = _0024ARC(item._0024MLA());
			_0024aRC(_1, battleSouShenCard, SouShenCardSrcType.Get);
		}
	}

	private void _0024RkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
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
			BattleType battleType = m_owner._0024Qzc();
			if (battleType._0024jeb())
			{
				if (!item.Value.IsSupportSouShen)
				{
					continue;
				}
			}
			else if (battleType._0024Jeb() && !item.Value.IsSupportXiyou)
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
			DebugUtility._0024pdb("EffectForRandomCopyCardFromAll no card pool");
			return;
		}
		list.Sort((int num3, int value) => num3.CompareTo(value));
		for (int num = 0; num < p; num++)
		{
			int index = _0024iRC(list.Count);
			int num2 = list.get_Item(index);
			BattleSouShenCard battleSouShenCard = _0024ARC(num2);
			_0024aRC(_1, battleSouShenCard, SouShenCardSrcType.Get);
		}
	}

	private void _0024skA(ControllerId _1, ConfigDataSouShenEffectInfo _1, BattleSouShenCard _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = ((_1.P1 != 0) ? _0024BkA(_1) : _0024AkA(_1));
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("EffectForRandomCopyCardFromDeck no card deck found :{0}", _1);
			return;
		}
		List<int> list = new List<int>();
		foreach (BattleSouShenCard item in battlePlayerCardGroup._0024bsC())
		{
			if (item._0024NLA() != _1._0024NLA())
			{
				list.Add(item._0024NLA());
			}
		}
		DebugUtility._0024Odb("EffectForRaffleAllHandCard redraw count {0}", list.Count);
		battlePlayerCardGroup._0024SKA(list, _1: true);
		_0024zrC(_1, DrawCardLocation.Top, list.Count, _1: false);
	}

	private void _0024SkA(ControllerId _1, ConfigDataSouShenEffectInfo _1, BattleSouShenCard _1)
	{
		int p = _1.P1;
		PropertyCompare.CompareOperator p2 = (PropertyCompare.CompareOperator)_1.P2;
		int p3 = _1.P3;
		int p4 = _1.P4;
		int p5 = _1.P5;
		FightCtx fightCtx = m_compFight._0024oUC();
		int num = 0;
		int num2 = 0;
		foreach (AttackInfo activeSkillAttackInfo in fightCtx.ActiveSkillAttackInfoList)
		{
			if (activeSkillAttackInfo.m_srcSkill == null || activeSkillAttackInfo.m_srcSkill._0024AoC() != p)
			{
				continue;
			}
			foreach (AttackEffectInfo item in activeSkillAttackInfo._0024UyA())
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
		DebugUtility._0024Odb("EffectForTriggerEffectByKillNum skill {0} skill num {1}", p, num);
		if (PropertyCompare._0024mf(p2, num, p3))
		{
			for (int i = 0; i < p5; i++)
			{
				BattleSouShenCard battleSouShenCard = _0024ARC(p4);
				_0024aRC(_1, battleSouShenCard, SouShenCardSrcType.Get);
			}
		}
	}

	private void _0024tkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		DrawCardLocation p = (DrawCardLocation)_1.P1;
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024pdb("EffectForMonsterPouch no controller:{0}", _1);
			return;
		}
		SouShenCardSrcType souShenCardSrcType = SouShenCardSrcType.DrawCard;
		BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024WKA(1, p, (BattleSouShenCard battleSouShenCard2) => battleSouShenCard2._0024uLA(SouShenCardType.SouShenCardType_Monster, SouShenTag.SouShenTag_None)).FirstOrDefault();
		if (battleSouShenCard == null)
		{
			battleSouShenCard = _0024YkA(_1, SouShenCardType.SouShenCardType_Monster);
			souShenCardSrcType = SouShenCardSrcType.Get;
		}
		if (battleSouShenCard == null)
		{
			DebugUtility._0024Odb("EffectForMonsterPouch failed controller:{0} location:{1}, count:{2}", _1, p, 1);
		}
		else
		{
			_0024aRC(_1, battleSouShenCard, souShenCardSrcType);
			BattleEventOnDrawCardFromLibs battleEventOnDrawCardFromLibs = new BattleEventOnDrawCardFromLibs(battlePlayerCardGroup.LibCardCount);
			m_compFight._0024cUC(battleEventOnDrawCardFromLibs);
		}
	}

	private void _0024TkA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1)
	{
		Grid2D grid2D = new Grid2D(_1);
		BattleActorChar battleActorChar = m_compActor._0024RqC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForMinionDissuade target is null. grid:{0}", grid2D);
			return;
		}
		ControllerId controllerId = _0024NrC(_1);
		if (controllerId == ControllerId.ControllerId_None)
		{
			DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForMinionDissuade enemy not exist");
			return;
		}
		if (!(battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase) || battleActorSouShenCharacterBase._0024yfC() != controllerId)
		{
			DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForMinionDissuade target is not soushen actor or not enemy actor. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024VhA();
		if (battleSouShenCard == null)
		{
			DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForMinionDissuade target card null. grid:{0}", grid2D);
			return;
		}
		battleActorChar._0024SEC();
		battleActorChar._0024oab(battleActorChar, false);
		DebugUtility._0024Odb("EffectForMinionDissuade add card {0} instanceId {1}", battleSouShenCard._0024MLA(), battleSouShenCard._0024NLA());
		battleSouShenCard._0024mLA();
		_0024aRC(controllerId, battleSouShenCard, SouShenCardSrcType.ReturnHand);
	}

	private void _0024ukA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		BattlePlayerCardGroup battlePlayerCardGroup = _0024BkA(_1);
		BattleSouShenCard battleSouShenCard = battlePlayerCardGroup._0024klA();
		if (battleSouShenCard != null)
		{
			_0024lrC(battlePlayerCardGroup._0024FsC(), battleSouShenCard);
		}
	}

	private void _0024UkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		int p = _1.P1;
		int p2 = _1.P2;
		ControllerId controllerId = ((_1.P3 == 0) ? _1 : _0024ckA(_1));
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		for (int i = 0; i < p2; i++)
		{
			BattleSouShenCard item = _0024ARC(p);
			list.Add(item);
		}
		_0024vJA(controllerId, list);
	}

	private void _0024vkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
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
			int num2 = configDataSouShenCardPoolInfo.CardIds.get_Item(_0024iRC(configDataSouShenCardPoolInfo.CardIds.Count));
			BattleSouShenCard item = _0024ARC(num2);
			list.Add(item);
			num--;
		}
		switch (p2)
		{
		case 1:
		{
			foreach (BattleSouShenCard item2 in list)
			{
				_0024aRC(_1, item2, SouShenCardSrcType.Get);
			}
			break;
		}
		case 2:
			_0024vJA(_1, list);
			break;
		}
	}

	private void _0024VkA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1)
	{
		Grid2D grid2D = new Grid2D(_1);
		if (!(m_compActor._0024RqC(grid2D) is BattleActorSouShenMonster battleActorSouShenMonster))
		{
			DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForDisperseMonsterTalentBuf target is not SouShenMonster. grid:{0}", grid2D);
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenMonster._0024VhA();
		if (battleSouShenCard == null)
		{
			DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForDisperseMonsterTalentBuf target have not card. grid:{0}", grid2D);
			return;
		}
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(battleSouShenCard._0024MLA());
		if (configDataSouShenMonsterCardInfo.TalentId.Count <= 0)
		{
			return;
		}
		foreach (int item in configDataSouShenMonsterCardInfo.TalentId)
		{
			foreach (KeyValuePair<ControllerId, BattlePlayerCardGroup> item2 in _0024AQ)
			{
				item2.Value._0024slA(battleSouShenCard, item);
			}
		}
	}

	private void _0024wkA(ControllerId _1, BattleSouShenCard _1, FightCmd _1, BattleActorSouShenMonsterRefiner _1)
	{
		List<int> list = null;
		DiscoverTargetType discoverTargetType = DiscoverTargetType.DiscoverTargetType_Default;
		int num = 0;
		if (_1 != null && _1 != null)
		{
			num = _1.m_param4;
			list = _0024hrC(_1, _1);
			if (!list.Contains(num))
			{
				DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForDiscover for Card selectCardId is invalid. selectCardId:{0}", num);
				return;
			}
			discoverTargetType = (DiscoverTargetType)((SouShenSpellSimpleCardInfo)_1._0024qLA())._0024Emb().P1;
		}
		else if (_1 != null && _1 != null)
		{
			num = _1.m_param4;
			list = _1._0024HHA();
			if (!list.Contains(num))
			{
				DebugUtility._0024Pdb("BattleCompSouShenCardGroup.EffectForDiscover for monsterRefiner selectCardId is invalid. selectCardId:{0}", num);
				return;
			}
			int num2 = _1._0024hHA();
			discoverTargetType = (DiscoverTargetType)ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(num2).P1;
			_1._0024iHA();
		}
		IBattleCompProcessQueue battleCompProcessQueue = m_owner._0024oyC();
		battleCompProcessQueue._0024bab();
		battleCompProcessQueue._0024zab(_1, discoverTargetType, list, num);
		battleCompProcessQueue._0024bab();
		battleCompProcessQueue._0024bab();
		_0024ZrC(_1, num, SouShenCardSrcType.Discover);
	}

	private void _0024WkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		ControllerId controllerId = ((_1.P2 == 0) ? _1 : _0024ckA(_1));
		_0024AkA(controllerId)?._0024plA(_1.P1);
	}

	private void _0024xkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		ControllerId controllerId = ((_1.P2 == 0) ? _1 : _0024ckA(_1));
		_0024AkA(controllerId)?._0024OlA(_1.P1);
	}

	private void _0024XkA(ControllerId _1, ConfigDataSouShenEffectInfo _1)
	{
		ControllerId controllerId = ((_1.P2 == 0) ? _1 : _0024ckA(_1));
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(controllerId);
		if (battlePlayerCardGroup != null)
		{
			battlePlayerCardGroup._0024MlA(_1.P1);
			bool flag = _1.P3 != 0;
			int num = battlePlayerCardGroup._0024mlA();
			if (flag && battlePlayerCardGroup._0024nlA() != num)
			{
				battlePlayerCardGroup._0024olA(num);
			}
		}
	}

	private void _0024ykA(ControllerId _1, ConfigDataSouShenEffectInfo _1, int _1)
	{
		Grid2D grid2D = new Grid2D(_1);
		BattleActorChar battleActorChar = m_compActor._0024RqC(grid2D);
		if (battleActorChar == null)
		{
			DebugUtility._0024Pdb("EffectForAttachCardBufToCharacter target is null. grid:{0}, effect:{1}", grid2D, _1.ID);
			return;
		}
		if (!(battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			DebugUtility._0024Pdb("EffectForAttachCardBufToCharacter target is not BattleActorSouShenCharacterBase. grid:{0}, char:{1}, effect:{2}", grid2D, battleActorChar._0024QeC(), _1.ID);
			return;
		}
		BattlePlayerCardGroup battlePlayerCardGroup = _0024AkA(_1);
		if (battlePlayerCardGroup == null)
		{
			DebugUtility._0024Pdb("EffectForAttachCardBufToCharacter group is null controllerId:{0}, effect:{1}", _1, _1.ID);
		}
		else
		{
			BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024VhA();
			int p = _1.P1;
			battlePlayerCardGroup._0024DsC(p, battleSouShenCard);
		}
	}

	private BattleSouShenCard _0024YkA(ControllerId _1, SouShenCardType _1)
	{
		List<BattleActorSouShenCharacterBase> list = new List<BattleActorSouShenCharacterBase>();
		list.AddRange(m_compActor._0024eqC(_1, _1));
		if (list.Count == 0)
		{
			return null;
		}
		int index = _0024iRC(list.Count);
		BattleSouShenCard battleSouShenCard = list.get_Item(index)._0024VhA();
		if (battleSouShenCard == null)
		{
			return null;
		}
		BattleSouShenCard battleSouShenCard2 = _0024ARC(battleSouShenCard._0024MLA());
		DebugUtility._0024Odb("RandmonCardFromBattleActors controllerId:{0} cardId:{1} cardType:{2} cardInstanceId:{3}", _1, battleSouShenCard2._0024MLA(), battleSouShenCard2._0024oLA(), battleSouShenCard2._0024NLA());
		return battleSouShenCard2;
	}

	private CardRecord _0024zkA(ControllerId _1, BattleSouShenCard _1, int _1, RecordType _1 = RecordType.RecordType_PlayCard)
	{
		CardRecord cardRecord = new CardRecord
		{
			ControllerId = _1,
			Card = _1,
			Type = _1,
			PlayedTurn = _0024cRC(),
			Index = m_cardRecords.Count,
			Cost = _1
		};
		m_cardRecords.Add(cardRecord);
		return cardRecord;
	}

	public IEnumerable<CardRecord> _0024BrC()
	{
		return m_cardRecords;
	}

	public IEnumerable<CardRecord> _0024crC(int _1)
	{
		foreach (CardRecord cardRecord in m_cardRecords)
		{
			if (cardRecord.Card != null && cardRecord.Card._0024NLA() == _1)
			{
				yield return cardRecord;
			}
		}
	}

	public IEnumerable<SouShenCardStat> _0024CrC()
	{
		return _0024DQ.Values;
	}

	public SouShenCardStat _0024KRC(int _1)
	{
		if (!_0024DQ.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024lRC(SouShenCardStat _1)
	{
		if (_0024DQ.ContainsKey(_1.CardInstanceId))
		{
			_0024DQ.set_Item(_1.CardInstanceId, _1);
		}
		else
		{
			_0024DQ.Add(_1.CardInstanceId, _1);
		}
	}

	public void _0024ZkA(FightCmd _1, int _1)
	{
		SouShenTurnStat souShenTurnStat = _0024aKA(_1);
		if (souShenTurnStat == null)
		{
			DebugUtility._0024Pdb("AddFightCmdToTurnStat Invalid turn");
		}
		else
		{
			souShenTurnStat.FightCmdList.Add(_1);
		}
	}

	private SouShenTurnStat _0024aKA(int _1)
	{
		if (_1 == 0)
		{
			DebugUtility._0024Pdb("GetTurnStat Invalid turn");
			return null;
		}
		if (_1 > _0024eQ.Count)
		{
			for (int i = _0024eQ.Count + 1; i <= _1; i++)
			{
				_0024eQ.Add(new SouShenTurnStat
				{
					Turn = i
				});
			}
		}
		return _0024eQ.get_Item(_1 - 1);
	}
}
