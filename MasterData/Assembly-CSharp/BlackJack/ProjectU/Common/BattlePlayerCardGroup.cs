using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattlePlayerCardGroup : ISouShenBufEnv, IBattleEventProcessor, INumericalFixAgent<SouShenBufBase>
{
	private readonly SouShenCardGroupInfo _0024XQ;

	private List<BattleSouShenCard> _0024yQ = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024YQ = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024zQ = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024ZQ = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024ar = new List<BattleSouShenCard>();

	private List<SouShenBufBase> _0024Ar = new List<SouShenBufBase>();

	private List<SouShenBufBase> _0024br = new List<SouShenBufBase>();

	private List<SouShenBufBase> _0024Br = new List<SouShenBufBase>();

	private NumericalCalculator _0024cr = new NumericalCalculator();

	private NumericalFixAgentCalculator<SouShenBufBase> _0024Cr = new NumericalFixAgentCalculator<SouShenBufBase>();

	private readonly IBattlePlayerCardGroupEnv _0024dr;

	private ControllerId _0024Dr;

	private IBattleCompProcessQueue _0024er;

	private int _0024Er;

	private List<XiyouRelicInfo> _0024fr = new List<XiyouRelicInfo>();

	public int HandCardCount => _0024YQ.Count;

	public int LibCardCount => _0024yQ.Count;

	public BattlePlayerCardGroup(ControllerId _1, SouShenCardGroupInfo _1, IBattlePlayerCardGroupEnv _1)
	{
		_0024Dr = _1;
		_0024XQ = _1;
		_0024dr = _1;
		_0024er = _1._0024eRC();
	}

	public void _0024mKA()
	{
		_0024MKA();
		_0024KlA();
	}

	private void _0024MKA()
	{
		if (_0024XQ == null)
		{
			return;
		}
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in _0024XQ.CharacterCards)
		{
			SouShenCardGroupCharacterInfo value = characterCard.Value;
			BattleSouShenCard battleSouShenCard = _0024dr._0024ARC(value.Id);
			if (battleSouShenCard._0024qLA() is SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo)
			{
				souShenCharacterSimpleCardInfo._0024emb(value.ActiveSkillIds, value.PassiveSkillIds);
				souShenCharacterSimpleCardInfo.SkinId = value.SkinId;
				battleSouShenCard._0024VLA();
			}
			list.Add(battleSouShenCard);
		}
		foreach (KeyValuePair<int, int> monsterCardId in _0024XQ.MonsterCardIds)
		{
			for (int i = 0; i < monsterCardId.Value; i++)
			{
				BattleSouShenCard item = _0024dr._0024ARC(monsterCardId.Key);
				list.Add(item);
			}
		}
		foreach (KeyValuePair<int, int> spellCardId in _0024XQ.SpellCardIds)
		{
			for (int j = 0; j < spellCardId.Value; j++)
			{
				BattleSouShenCard item2 = _0024dr._0024ARC(spellCardId.Key);
				list.Add(item2);
			}
		}
		if (_0024XQ.IsFixedCardSequence)
		{
			_0024nKA(list);
		}
		else
		{
			_0024wKA(list);
		}
		foreach (BattleSouShenCard item3 in _0024yQ)
		{
			DebugUtility._0024Odb("InitCardLib, cardId:{0}, instanceId:{1} controllerId={2}", item3._0024MLA(), item3._0024NLA(), _0024Dr);
		}
	}

	private void _0024nKA(List<BattleSouShenCard> _1)
	{
		int num = _0024XQ._0024nLb();
		ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(num);
		if (configDataSouShenMonsterRefinerNPCInfo == null)
		{
			DebugUtility._0024Pdb("InitFixedCardSequence failed, no SouShenMonsterRefinerNPCInfo config for: {0}", num);
			return;
		}
		ConfigDataSouShenNPCCardGroupInfo configDataSouShenNPCCardGroupInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupInfo(configDataSouShenMonsterRefinerNPCInfo.NPCCardGroupId);
		if (configDataSouShenNPCCardGroupInfo == null)
		{
			DebugUtility._0024Pdb("InitFixedCardSequence failed, no SouShenNPCCardGroupInfo config for: {0}", configDataSouShenMonsterRefinerNPCInfo.NPCCardGroupId);
			return;
		}
		_0024yQ.Clear();
		foreach (int cardId in configDataSouShenNPCCardGroupInfo.FixedCardSequence)
		{
			int num2 = _1.FindIndex((BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024MLA() == cardId);
			if (num2 >= 0)
			{
				_0024yQ.Add(_1.get_Item(num2));
				_1.RemoveAt(num2);
			}
			else
			{
				DebugUtility._0024Pdb("InitFixedCardSequence, no card:{0} in group", cardId);
			}
		}
		_0024yQ.AddRange(_1);
	}

	public void _0024NKA()
	{
		if (_0024mlA() < _0024rlA())
		{
			_0024BsC(1);
		}
		_0024cr._0024YLA(NumericalId.NumericalId_CurrManaPoint, new Fix64(_0024oKA()));
	}

	private int _0024oKA()
	{
		return _0024mlA() + _0024ILA();
	}

	public void _0024OKA(int _1, out int _1)
	{
		_1 = 0;
		BattleSouShenCard battleSouShenCard = _0024elA(_1);
		if (battleSouShenCard != null)
		{
			_1 = _0024LlA(battleSouShenCard);
			battleSouShenCard = _0024UKA(_1);
			_0024NlA(-_1);
			if (battleSouShenCard._0024oLA() == SouShenCardType.SouShenCardType_Spell)
			{
				_0024zQ.Add(battleSouShenCard);
				DebugUtility._0024Odb("OnPlayHandCard PutCardIntoCemetery, cardId:{0}, instanceId:{1} m_controllerId={2}", battleSouShenCard._0024MLA(), battleSouShenCard._0024NLA(), _0024Dr);
			}
			else if (battleSouShenCard._0024oLA() == SouShenCardType.SouShenCardType_Character || battleSouShenCard._0024oLA() == SouShenCardType.SouShenCardType_Monster)
			{
				_0024ar.Add(battleSouShenCard);
				DebugUtility._0024Odb("OnPlayHandCard PutCardIntoBattlefield, cardId:{0}, instanceId:{1} m_controllerId={2}", battleSouShenCard._0024MLA(), battleSouShenCard._0024NLA(), _0024Dr);
			}
		}
	}

	public IEnumerable<BattleSouShenCard> _0024pKA(int _1, Predicate<BattleSouShenCard> _1 = null)
	{
		return _0024CLA(_0024YQ, _1, _0024dr._0024iRC, _1);
	}

	public IEnumerable<BattleSouShenCard> _0024PKA(int _1, Predicate<BattleSouShenCard> _1 = null)
	{
		return _0024CLA(_0024yQ, _1, _0024dr._0024iRC, _1);
	}

	public void _0024qKA(BattleSouShenCard _1, int _1, SouShenCardSrcType _1 = SouShenCardSrcType.None)
	{
		if (_1 != null)
		{
			if (_1 < 0)
			{
				_0024YQ.Add(_1);
			}
			else
			{
				_0024YQ.Insert(_1, _1);
			}
			DebugUtility._0024Odb("AddCardIntoHand, cardId:{0}, instanceId:{1} controllerId={2} src={3}", _1._0024MLA(), _1._0024NLA(), _0024Dr, _1);
		}
	}

	public void _0024QKA(BattleSouShenCard _1)
	{
		if (_1 != null)
		{
			_1._0024mLA();
			_0024zQ.Add(_1);
			DebugUtility._0024Odb("PutCardIntoCemetery, cardId:{0}, instanceId:{1} controllerId={2}", _1._0024MLA(), _1._0024NLA(), _0024Dr);
		}
	}

	public void _0024rKA(BattleSouShenCard _1)
	{
		if (_1 != null)
		{
			_1._0024mLA();
			_0024yQ.Add(_1);
			DebugUtility._0024Odb("PutCardIntoLib, cardId:{0}, instanceId:{1} controllerId={2}", _1._0024MLA(), _1._0024NLA(), _0024Dr);
		}
	}

	public void _0024RKA(BattleSouShenCard _1)
	{
		if (_1 != null)
		{
			_0024ZQ.Add(_1);
			DebugUtility._0024Odb("PutCardIntoDiscard, cardId:{0}, instanceId:{1} m_controllerId={2}", _1._0024MLA(), _1._0024NLA(), _0024Dr);
		}
	}

	public void _0024sKA(List<int> _1)
	{
		_0024tKA(_1);
	}

	public void _0024SKA(IEnumerable<int> _1, bool _1)
	{
		if (_0024XQ == null)
		{
			return;
		}
		_0024tKA(_1);
		if (_1)
		{
			_0024er._0024yab(_0024FsC(), _1);
			return;
		}
		List<int> list = new List<int>();
		foreach (int item in _1)
		{
			list.Clear();
			list.Add(item);
			_0024er._0024bab();
			_0024er._0024yab(_0024FsC(), list);
		}
		_0024er._0024bab();
	}

	private void _0024tKA(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			BattleSouShenCard battleSouShenCard = _0024UKA(item);
			_0024rKA(battleSouShenCard);
		}
		_0024wKA();
	}

	public void _0024TKA(BattleSouShenCard _1)
	{
		if (_0024XQ != null)
		{
			_0024UKA(_1._0024NLA());
			_0024rKA(_1);
			_0024wKA();
			_0024er._0024yab(_0024FsC(), new int[1] { _1._0024NLA() });
		}
	}

	public void _0024uKA(IEnumerable<BattleSouShenCard> _1)
	{
		if (_0024XQ == null)
		{
			return;
		}
		foreach (BattleSouShenCard item in _1)
		{
			_0024rKA(item);
		}
		_0024wKA();
		_0024er._0024Xab(_0024FsC(), _1);
	}

	private BattleSouShenCard _0024UKA(int _1)
	{
		BattleSouShenCard battleSouShenCard = _0024elA(_1);
		if (battleSouShenCard == null)
		{
			return null;
		}
		_0024vKA(battleSouShenCard);
		return battleSouShenCard;
	}

	private void _0024vKA(BattleSouShenCard _1)
	{
		_0024YQ.Remove(_1);
		DebugUtility._0024Odb("RemoveHandCard, cardId:{0}, instanceId:{1} controllerId={2}", _1._0024MLA(), _1._0024NLA(), _0024Dr);
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1._0024MLA());
		if (configDataSouShenSpellCardInfo == null || configDataSouShenSpellCardInfo.HandBufs.Count <= 0)
		{
			return;
		}
		foreach (int handBuf in configDataSouShenSpellCardInfo.HandBufs)
		{
			_0024slA(_1, handBuf);
		}
	}

	public BattleSouShenCard _0024VKA(int _1)
	{
		foreach (BattleSouShenCard item in _0024bsC())
		{
			if (item._0024MLA() == _1)
			{
				_0024vKA(item);
				return item;
			}
		}
		return null;
	}

	private void _0024wKA(List<BattleSouShenCard> _1 = null)
	{
		if (_0024XQ == null || _0024XQ.IsFixedCardSequence)
		{
			return;
		}
		if (_1 == null)
		{
			_1 = _0024yQ;
		}
		ShuffleTools._0024Vf(_0024dr._0024bRC(), _1, out var _2);
		_0024yQ.Clear();
		foreach (BattleSouShenCard item in _2)
		{
			_0024yQ.Add(item);
		}
	}

	public IEnumerable<BattleSouShenCard> _0024WKA(int _1, DrawCardLocation _1, Predicate<BattleSouShenCard> _1 = null)
	{
		if (_1 == 0)
		{
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		return _1 switch
		{
			DrawCardLocation.Top => _0024xKA(_1, _1), 
			DrawCardLocation.Bottom => _0024XKA(_1, _1), 
			DrawCardLocation.Random => _0024yKA(_1, _1), 
			_ => EnumerableEmptyRefs.EmptySouShenCardList, 
		};
	}

	private IEnumerable<BattleSouShenCard> _0024xKA(int _1, Predicate<BattleSouShenCard> _1 = null)
	{
		if (_0024XQ.CharacterCards.ContainsKey(199999999) && _1 > 0)
		{
			int num = -1;
			for (int i = 0; i < _0024yQ.Count; i++)
			{
				BattleSouShenCard battleSouShenCard = _0024yQ.get_Item(i);
				if (battleSouShenCard._0024oLA() == SouShenCardType.SouShenCardType_Character && battleSouShenCard._0024qLA()._0024Wdd() == 199999999)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				BattleSouShenCard battleSouShenCard2 = _0024yQ.get_Item(num);
				_0024yQ.RemoveAt(num);
				DebugUtility._0024Odb("Debug DrawCardTop, cardId:{0}, instanceId:{1}", battleSouShenCard2._0024MLA(), battleSouShenCard2._0024NLA());
				yield return battleSouShenCard2;
				_1--;
			}
		}
		for (int j = 0; j < _0024yQ.Count; j++)
		{
			if (_1 <= 0)
			{
				break;
			}
			BattleSouShenCard battleSouShenCard3 = _0024yQ.get_Item(j);
			if (_1 == null || _1(battleSouShenCard3))
			{
				_0024yQ.RemoveAt(j);
				DebugUtility._0024Odb("DrawCardTop, cardId:{0}, instanceId:{1} controllerId={2}", battleSouShenCard3._0024MLA(), battleSouShenCard3._0024NLA(), _0024Dr);
				j--;
				yield return battleSouShenCard3;
				_1--;
			}
		}
	}

	private IEnumerable<BattleSouShenCard> _0024XKA(int _1, Predicate<BattleSouShenCard> _1 = null)
	{
		int num = _0024yQ.Count - 1;
		while (num >= 0 && _1 > 0)
		{
			BattleSouShenCard battleSouShenCard = _0024yQ.get_Item(num);
			if (_1 == null || _1(battleSouShenCard))
			{
				_0024yQ.RemoveAt(num);
				DebugUtility._0024Odb("DrawCardBottom, cardId:{0}, instanceId:{1} controllerId={2}", battleSouShenCard._0024MLA(), battleSouShenCard._0024NLA(), _0024Dr);
				yield return battleSouShenCard;
				_1--;
			}
			num--;
		}
	}

	private IEnumerable<BattleSouShenCard> _0024yKA(int _1, Predicate<BattleSouShenCard> _1 = null)
	{
		foreach (BattleSouShenCard item in _0024CLA(_0024yQ, _1, _0024dr._0024iRC, _1))
		{
			_0024yQ.Remove(item);
			DebugUtility._0024Odb("DrawCardRandom, cardId:{0}, instanceId:{1} controllerId={2}", item._0024MLA(), item._0024NLA(), _0024Dr);
			yield return item;
		}
	}

	public IEnumerable<BattleSouShenCard> _0024YKA()
	{
		return _0024yQ;
	}

	public List<int> _0024zKA(Predicate<BattleSouShenCard> _1 = null)
	{
		if (_0024yQ.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		foreach (BattleSouShenCard item in _0024yQ)
		{
			if (!list.Contains(item._0024MLA()) && (_1 == null || _1(item)))
			{
				list.Add(item._0024MLA());
			}
		}
		return list;
	}

	public IBattlePlayerCardGroupEnv _0024ZKA()
	{
		return _0024dr;
	}

	private void _0024alA(SouShenTag _1)
	{
		List<BattleSouShenCard> list = new List<BattleSouShenCard>(_0024YQ);
		List<BattleSouShenCard> list2 = null;
		for (int num = list.Count - 1; num >= 0; num--)
		{
			BattleSouShenCard battleSouShenCard = list.get_Item(num);
			if (battleSouShenCard._0024OLA(_1))
			{
				_0024vKA(battleSouShenCard);
				_0024RKA(battleSouShenCard);
				if (list2 == null)
				{
					list2 = new List<BattleSouShenCard>();
				}
				list2.Add(battleSouShenCard);
			}
		}
		if (list2 != null)
		{
			_0024er._0024vab(_0024FsC(), SouShenCardRemoveSrcType.Tag, list2);
			_0024er._0024bab();
		}
	}

	public List<int> _0024AlA(List<int> _1)
	{
		List<int> list = new List<int>();
		foreach (int instanceId in _1)
		{
			int item = _0024YQ.FindIndex((BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024NLA() == instanceId);
			list.Add(item);
		}
		return list;
	}

	public void _0024blA()
	{
		_0024Er++;
	}

	public int _0024BlA()
	{
		return _0024Er;
	}

	public void _0024clA()
	{
		_0024Er = 0;
	}

	public void _0024ClA()
	{
		foreach (XiyouRelicInfo item in _0024fr)
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = item._0024onb();
			switch (configDataXiyouRelicsInfo.FuncType)
			{
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GetCardAfterBattleStart:
			{
				for (int num = configDataXiyouRelicsInfo.P2; num > 0; num--)
				{
					_0024dr._0024ZrC(_0024FsC(), configDataXiyouRelicsInfo.P1, SouShenCardSrcType.Relic);
				}
				break;
			}
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GoodLuckCharmByHp:
				_0024dr._0024jRC(new List<int> { configDataXiyouRelicsInfo.P2 }, _0024Dr, null, null);
				break;
			}
		}
	}

	public void _0024dlA()
	{
		_0024jLA();
	}

	public BattleSouShenCard _0024DlA(int _1)
	{
		foreach (BattleSouShenCard item in _0024yQ)
		{
			if (item._0024NLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024elA(int _1)
	{
		foreach (BattleSouShenCard item in _0024YQ)
		{
			if (item._0024NLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024ElA(int _1)
	{
		BattleSouShenCard battleSouShenCard = _0024flA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = _0024FlA(_1);
		if (battleSouShenCard != null)
		{
			if (_0024YQ.Count > 0)
			{
				int index = _0024YQ.Count - 1;
				BattleSouShenCard item = _0024YQ.get_Item(index);
				_0024YQ.RemoveAt(index);
				_0024yQ.Add(item);
			}
			_0024yQ.Remove(battleSouShenCard);
			_0024YQ.Add(battleSouShenCard);
			DebugUtility._0024Odb("EnsureCardInHandByCardId, cardId:{0}, instanceId:{1} controllerId={2}", battleSouShenCard._0024MLA(), battleSouShenCard._0024NLA(), _0024Dr);
			return battleSouShenCard;
		}
		return null;
	}

	private BattleSouShenCard _0024flA(int _1)
	{
		foreach (BattleSouShenCard item in _0024YQ)
		{
			if (item._0024MLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024FlA(int _1)
	{
		foreach (BattleSouShenCard item in _0024yQ)
		{
			if (item._0024MLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024glA(int _1)
	{
		foreach (BattleSouShenCard item in _0024zQ)
		{
			if (item._0024NLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024GlA(int _1)
	{
		foreach (BattleSouShenCard item in _0024ZQ)
		{
			if (item._0024NLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024hlA(int _1)
	{
		foreach (BattleSouShenCard item in _0024ar)
		{
			if (item._0024NLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public void _0024HlA(BattleSouShenCard _1)
	{
		if (_1 != null)
		{
			_0024ar.Remove(_1);
			DebugUtility._0024Odb("RemoveCardFromBattlefield cardId:{0}, instanceId:{1} control={2}", _1._0024MLA(), _1._0024NLA(), _0024Dr);
		}
	}

	public List<BattleSouShenCard> _0024bsC()
	{
		return _0024YQ;
	}

	public List<BattleSouShenCard> _0024ilA()
	{
		List<BattleSouShenCard> list = new List<BattleSouShenCard>(_0024YQ);
		foreach (BattleSouShenCard item in list)
		{
			_0024vKA(item);
		}
		return list;
	}

	public BattleSouShenCard _0024IlA(int _1)
	{
		if (_0024YQ.Count == 0)
		{
			return null;
		}
		BattleSouShenCard battleSouShenCard = _0024flA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		ConfigDataSouShenCardInfo cardConf = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (cardConf == null)
		{
			return null;
		}
		List<BattleSouShenCard> list = new List<BattleSouShenCard>(_0024YQ);
		list.Sort((BattleSouShenCard battleSouShenCard2, BattleSouShenCard battleSouShenCard3) =>
		{
			int num = _0024jlA(cardConf, battleSouShenCard2);
			return _0024jlA(cardConf, battleSouShenCard3) - num;
		});
		return list.get_Item(0);
	}

	private int _0024jlA(ConfigDataSouShenCardInfo _1, BattleSouShenCard _1)
	{
		int num = 0;
		if (_1.CardType == _1._0024oLA())
		{
			num++;
		}
		if (_1.InitCost == _1._0024QLA())
		{
			num += 2;
		}
		return num;
	}

	public void _0024JlA(BattleSouShenCard _1, BattleSouShenCard _1)
	{
		if (_1 != null)
		{
			_0024YQ.Remove(_1);
			_0024yQ.Add(_1);
		}
		if (_1 != null)
		{
			_0024YQ.Add(_1);
			_0024yQ.Remove(_1);
		}
	}

	public BattleSouShenCard _0024klA()
	{
		if (_0024YQ.Count == 0)
		{
			return null;
		}
		int num = 0;
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		foreach (BattleSouShenCard item in _0024YQ)
		{
			int num2 = _0024LlA(item);
			if (num2 > num)
			{
				num = num2;
				list.Clear();
			}
			if (num2 == num)
			{
				list.Add(item);
			}
		}
		int index = _0024dr._0024iRC(list.Count);
		BattleSouShenCard battleSouShenCard = list.get_Item(index);
		_0024UKA(battleSouShenCard._0024NLA());
		return battleSouShenCard;
	}

	private void _0024KlA()
	{
		Fix64 fix = new Fix64(_0024dr._0024FRC(_0024FsC()));
		_0024cr._0024YLA(NumericalId.NumericalId_ManaPointMax, fix);
		_0024cr._0024YLA(NumericalId.NumericalId_CurrManaPoint, fix);
		Fix64 fix2 = new Fix64(_0024dr._0024gRC(_0024FsC()));
		_0024cr._0024YLA(NumericalId.NumericalId_DrawCardNum, fix2);
		Fix64 fix3 = new Fix64(ConfigDataSouShenCardGameRuleInfo.Instance.HandCardMaxCount);
		_0024cr._0024YLA(NumericalId.NumericalId_HandCardMax, fix3);
		_0024llA(this);
	}

	public void _0024llA(INumericalFixAgent<SouShenBufBase> _1)
	{
		_0024Cr._0024emA(_1);
	}

	public int _0024LlA(BattleSouShenCard _1)
	{
		Fix64 _2 = _1._0024rLA();
		NumericalCalcParam numericalCalcParam = new NumericalCalcParam(1, 1);
		numericalCalcParam._0024GmA(0, (int)_0024FsC());
		numericalCalcParam._0024FmA(0, _1);
		_0024Cr._0024YsC(NumericalId.NumericalId_CardCost, _2, out _2, numericalCalcParam);
		return (int)(long)_2;
	}

	public int _0024mlA()
	{
		return (int)(long)_0024cr._0024ZLA(NumericalId.NumericalId_ManaPointMax);
	}

	public void _0024BsC(int _1)
	{
		int num = _0024mlA();
		int num2 = _0024rlA();
		if (num < num2)
		{
			if (num + _1 > num2)
			{
				_1 = num2 - num;
			}
			_0024cr._0024amA(NumericalId.NumericalId_ManaPointMax, NumericalALG.NumericalALG_Add, new Fix64(_1));
			_0024PlA();
		}
	}

	public void _0024MlA(int _1)
	{
		_0024cr._0024amA(NumericalId.NumericalId_ManaPointMax, NumericalALG.NumericalALG_Set, new Fix64(_1));
		_0024PlA();
	}

	public int _0024nlA()
	{
		return (int)(long)_0024cr._0024ZLA(NumericalId.NumericalId_CurrManaPoint);
	}

	public void _0024NlA(int _1)
	{
		_0024cr._0024amA(NumericalId.NumericalId_CurrManaPoint, NumericalALG.NumericalALG_Add, new Fix64(_1));
		_0024PlA();
	}

	public void _0024olA(int _1)
	{
		_0024cr._0024amA(NumericalId.NumericalId_CurrManaPoint, NumericalALG.NumericalALG_Set, new Fix64(_1));
		_0024PlA();
	}

	public void _0024OlA(int _1)
	{
		_0024cr._0024amA(NumericalId.NumericalId_HandCardMax, NumericalALG.NumericalALG_Set, new Fix64(_1));
	}

	public void _0024plA(int _1)
	{
		_0024cr._0024amA(NumericalId.NumericalId_DrawCardNum, NumericalALG.NumericalALG_Add, new Fix64(_1));
	}

	private void _0024PlA()
	{
		_0024er._0024wab(_0024FsC(), _0024nlA(), _0024mlA());
		_0024er._0024bab();
	}

	public int _0024qlA()
	{
		return (int)(long)_0024cr._0024ZLA(NumericalId.NumericalId_HandCardMax);
	}

	public int _0024QlA()
	{
		return (int)(long)_0024cr._0024ZLA(NumericalId.NumericalId_DrawCardNum);
	}

	private int _0024rlA()
	{
		return ConfigDataSouShenCardGameRuleInfo.Instance.MaxCost;
	}

	public List<SouShenBufBase> _0024csC()
	{
		if (_0024Br.Count > 0 || _0024br.Count > 0)
		{
			List<SouShenBufBase> list = new List<SouShenBufBase>(_0024Ar);
			foreach (SouShenBufBase item in _0024Br)
			{
				list.Remove(item);
			}
			_0024Br.Clear();
			foreach (SouShenBufBase item2 in _0024br)
			{
				list.Add(item2);
			}
			_0024br.Clear();
			_0024Ar = list;
		}
		return _0024Ar;
	}

	public IBattleCompProcessQueue _0024CsC()
	{
		return _0024er;
	}

	private bool _0024dsC()
	{
		return _0024dr._0024AsC();
	}

	bool ISouShenBufEnv._0024ysC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dsC
		return this._0024dsC();
	}

	public SouShenBufBase _0024DsC(int _1, ISouShenBufOwner _1 = null)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenBufInfo(_1).IsUnique > 0 && _0024TlA(_1) != null)
		{
			return null;
		}
		SouShenBufBase souShenBufBase = SouShenBufFactory._0024qJA(_1, this, _1);
		_0024SlA(souShenBufBase);
		souShenBufBase._0024TQC();
		DebugUtility._0024Odb("BattlePlayerCardGroup attach buf. controllerId:{0} bufId:{1}", _0024FsC(), _1);
		return souShenBufBase;
	}

	public void _0024RlA(SouShenBufBase _1)
	{
		_0024tlA(_1);
		_1._0024uQC();
		DebugUtility._0024Odb("BattlePlayerCardGroup detach buf. controllerId:{0} bufId:{1}", _0024FsC(), _1._0024GJA());
	}

	public void _0024slA(ISouShenBufOwner _1, int _1)
	{
		foreach (SouShenBufBase item in _0024csC())
		{
			if (item._0024HJA() == _1 && item._0024GJA() == _1)
			{
				_0024RlA(item);
			}
		}
	}

	private void _0024SlA(SouShenBufBase _1)
	{
		_0024br.Add(_1);
	}

	private void _0024tlA(SouShenBufBase _1)
	{
		_0024Br.Add(_1);
	}

	public SouShenBufBase _0024TlA(int _1)
	{
		foreach (SouShenBufBase item in _0024Ar)
		{
			if (item._0024GJA() == _1)
			{
				return item;
			}
		}
		foreach (SouShenBufBase item2 in _0024br)
		{
			if (item2._0024GJA() == _1)
			{
				return item2;
			}
		}
		return null;
	}

	public void _0024iqC(BattleEvent _1)
	{
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnActorOnLeaveBattle:
			_0024eLA(((BattleEventOnActorLeaveBattle)_1).Actor);
			break;
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = (BattleEventOnActorDie)_1;
			_0024fLA(battleEventOnActorDie.DeadActor, battleEventOnActorDie.DamageSourceInfo);
			_0024eLA(battleEventOnActorDie.DeadActor);
			break;
		}
		case BattleEventType.BattleEventType_SouShen_OnControllerEnd:
			if (((BattleEventOnSouShenControllerEnd)_1).ControllerId == _0024Dr)
			{
				_0024alA(SouShenTag.SouShenTag_Temp);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
			_0024FLA(_1);
			break;
		}
		_0024ulA(_1);
		_0024er._0024AZc();
	}

	public void _0024ulA(BattleEvent _1)
	{
		try
		{
			List<SouShenBufBase> list = _0024csC();
			if (list.Count == 0)
			{
				return;
			}
			foreach (SouShenBufBase item in new List<SouShenBufBase>(list))
			{
				if (item._0024JJA() && item._0024hJA().TriggerConds.Count > 0)
				{
					foreach (int triggerCond in item._0024hJA().TriggerConds)
					{
						if (_0024UlA(_1, triggerCond, item))
						{
							item._0024kJA(_1);
							break;
						}
					}
				}
				if (item._0024IJA())
				{
					continue;
				}
				if (item._0024KJA())
				{
					_0024RlA(item);
					continue;
				}
				foreach (int detachCond in item._0024hJA().DetachConds)
				{
					if (_0024UlA(_1, detachCond, item))
					{
						_0024RlA(item);
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024Odb("TryTriggerBuf error, exception={0}", ex);
			throw;
		}
	}

	private bool _0024UlA(BattleEvent _1, int _1, SouShenBufBase _1)
	{
		if (_1 == 0)
		{
			return true;
		}
		ConfigDataSouShenTriggerCondInfo configDataSouShenTriggerCondInfo = ConfigDataLoader.Instance.GetConfigDataSouShenTriggerCondInfo(_1);
		return configDataSouShenTriggerCondInfo.TriggerStage switch
		{
			SouShenTriggerStage.SouShenTriggerStage_TurnStart => _0024vlA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_TurnEnd => _0024VlA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_AfterPlayCard => _0024wlA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_TurnCycleStart => _1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnStart, 
			SouShenTriggerStage.SouShenTriggerStage_TurnCycleEnd => _1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnEnd, 
			SouShenTriggerStage.SouShenTriggerStage_AfterHeal => _0024WlA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_AfterCastSkill => _0024xlA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_OnActorDie => _0024XlA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_All => true, 
			SouShenTriggerStage.SouShenTriggerStage_PlayLastHandCard => _0024ylA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_DrawCardFromLibs => _0024YlA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_SaveTheBestForLast => _0024zlA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_GetHandCard => _0024ZlA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_Milling => _0024aLA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_AfterPlaySelfCard => _0024ALA(_1, configDataSouShenTriggerCondInfo, _1), 
			SouShenTriggerStage.SouShenTriggerStage_BeAttacked => _0024bLA(_1, configDataSouShenTriggerCondInfo, _1), 
			SouShenTriggerStage.SouShenTriggerStage_MonsterRefinerBeAttacked => _0024BLA(_1, configDataSouShenTriggerCondInfo, _1), 
			SouShenTriggerStage.SouShenTriggerStage_BufOwnerDead => _0024cLA(_1, configDataSouShenTriggerCondInfo, _1), 
			_ => false, 
		};
	}

	private bool _0024vlA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnBattleCampStart battleEventOnBattleCampStart))
		{
			return false;
		}
		if (!_0024DLA(battleEventOnBattleCampStart.Camp, _1.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024VlA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnSouShenControllerEnd battleEventOnSouShenControllerEnd))
		{
			return false;
		}
		if (!_0024dLA(battleEventOnSouShenControllerEnd.ControllerId, _1.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024wlA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventAfterPlayCard battleEventAfterPlayCard))
		{
			return false;
		}
		if (!_0024dLA(battleEventAfterPlayCard.ControllerId, _1.P1))
		{
			return false;
		}
		BattleSouShenCard card = battleEventAfterPlayCard.Card;
		int cost = battleEventAfterPlayCard.Cost;
		if (_1.P2 != 0 && card._0024nLA().CardType != (SouShenCardType)_1.P2)
		{
			return false;
		}
		if (_1.P3 != 0)
		{
			int p = _1.P3;
			int p2 = _1.P4;
			if (p == 1 && cost < p2)
			{
				return false;
			}
			if (p == 2 && cost <= p2)
			{
				return false;
			}
			if (p == 3 && cost > p2)
			{
				return false;
			}
			if (p == 4 && cost >= p2)
			{
				return false;
			}
			if (p == 5 && cost != p2)
			{
				return false;
			}
		}
		if (_1.P5 != 0 && !card._0024OLA((SouShenTag)_1.P5))
		{
			return false;
		}
		return true;
	}

	private bool _0024WlA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnActorOnHeal { Actor: var actor }))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024dLA(actor._0024yfC(), _1.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024xlA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnActorUseSkill { Actor: var actor } battleEventOnActorUseSkill))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024dLA(actor._0024yfC(), _1.P1))
		{
			return false;
		}
		if (_1.P2 != 0)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(battleEventOnActorUseSkill.SkillId);
			if (configDataSkillInfo == null)
			{
				return false;
			}
			ConfigDataSkillGroupSet configDataSkillGroupSet = ConfigDataLoader.Instance.GetConfigDataSkillGroupSet(configDataSkillInfo.SkillGroupSet);
			if (configDataSkillGroupSet == null)
			{
				return false;
			}
			if (!configDataSkillGroupSet.SkillGroupList.ContainsForSkillGroup((SkillGroup)_1.P2))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024XlA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (_1._0024FYA() != BattleEventType.BattleEventType_OnActorDie)
		{
			return false;
		}
		if (!(_1 is BattleEventOnActorDie battleEventOnActorDie))
		{
			return false;
		}
		return _0024dLA(battleEventOnActorDie.DeadActor._0024yfC(), _1.P1);
	}

	private bool _0024ylA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnPlayLastHandCard { Card: not null }))
		{
			return false;
		}
		return true;
	}

	private bool _0024YlA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnDrawCardFromLibs battleEventOnDrawCardFromLibs))
		{
			return false;
		}
		if (_1.P1 == battleEventOnDrawCardFromLibs.LibCardNum)
		{
			return true;
		}
		return false;
	}

	private bool _0024zlA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnSaveTheBestForLast))
		{
			return false;
		}
		return true;
	}

	private bool _0024ZlA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (_1._0024FYA() != BattleEventType.BattleEventType_SouShen_GetHandCard)
		{
			return false;
		}
		if (!(_1 is BattleEventGetHandCard battleEventGetHandCard))
		{
			return false;
		}
		if (_1.P1 != 0)
		{
			if (battleEventGetHandCard.Card != null)
			{
				return battleEventGetHandCard.Card._0024MLA() == _1.P1;
			}
			return false;
		}
		return true;
	}

	private bool _0024aLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnSouShenMilling battleEventOnSouShenMilling))
		{
			return false;
		}
		if (!_0024dLA(battleEventOnSouShenMilling.ControllerId, _1.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024ALA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1, SouShenBufBase _1)
	{
		if (!(_1 is BattleEventAfterPlayCard { Card: var card }))
		{
			return false;
		}
		return _1._0024HJA() == card;
	}

	private bool _0024bLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1, SouShenBufBase _1)
	{
		if (!(_1 is BattleEventOnActorOnHit battleEventOnActorOnHit))
		{
			return false;
		}
		if (!(_1._0024HJA() is BattleSouShenCard battleSouShenCard))
		{
			return false;
		}
		BattleActorBase battleActorBase = battleSouShenCard._0024SLA();
		if (battleActorBase == null)
		{
			return false;
		}
		return battleEventOnActorOnHit.Actor == battleActorBase;
	}

	private bool _0024BLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1, SouShenBufBase _1)
	{
		if (!(_1 is BattleEventOnActorOnHit battleEventOnActorOnHit))
		{
			return false;
		}
		ISouShenBufEnv souShenBufEnv = _1._0024iJA();
		if (souShenBufEnv == null)
		{
			return false;
		}
		ControllerId controllerId = souShenBufEnv._0024FsC();
		if (!(battleEventOnActorOnHit.Actor is BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner))
		{
			return false;
		}
		ControllerId controllerId2 = battleActorSouShenMonsterRefiner._0024yfC();
		if (_1.P1 == 1)
		{
			return controllerId2 == controllerId;
		}
		if (_1.P1 == 2)
		{
			return controllerId2 != controllerId;
		}
		return true;
	}

	private bool _0024cLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1, SouShenBufBase _1)
	{
		if (!(_1 is BattleEventOnActorDie { DeadActor: var deadActor }))
		{
			return false;
		}
		if (!(_1._0024HJA() is BattleSouShenCard battleSouShenCard))
		{
			return false;
		}
		BattleActorBase battleActorBase = battleSouShenCard._0024SLA();
		if (battleActorBase == null)
		{
			return false;
		}
		return deadActor == battleActorBase;
	}

	public static IEnumerable<BattleSouShenCard> _0024CLA(IEnumerable<BattleSouShenCard> _1, int _1, Func<int, int> _1, Predicate<BattleSouShenCard> _1 = null)
	{
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		foreach (BattleSouShenCard item in _1)
		{
			if (_1 == null || _1(item))
			{
				list.Add(item);
			}
		}
		if (_1 == 0)
		{
			foreach (BattleSouShenCard item2 in list)
			{
				yield return item2;
			}
			yield break;
		}
		while (list.Count > 0 && _1 > 0)
		{
			int index = _1(list.Count);
			yield return list.get_Item(index);
			_1--;
		}
	}

	private bool _0024dLA(ControllerId _1, int _1)
	{
		return _1 switch
		{
			1 => _1 == _0024Dr, 
			2 => _1 != _0024Dr, 
			_ => true, 
		};
	}

	private bool _0024DLA(BattleCamp _1, int _1)
	{
		BattleCamp battleCamp = ControllerIdHelper._0024Beb(_0024Dr);
		return _1 switch
		{
			1 => battleCamp == _1, 
			2 => battleCamp != _1, 
			_ => true, 
		};
	}

	private void _0024eLA(BattleActorBase _1)
	{
		if (!(_1 is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024VhA();
		if (battleSouShenCard == null)
		{
			return;
		}
		foreach (SouShenBufBase item in _0024csC())
		{
			if (item._0024HJA() == battleSouShenCard)
			{
				_0024tlA(item);
			}
		}
	}

	public void _0024ELA(BattleActorBase _1)
	{
		if (!(_1 is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024VhA();
		if (battleSouShenCard == null)
		{
			return;
		}
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(battleSouShenCard._0024MLA());
		if (configDataSouShenMonsterCardInfo.TalentId.Count <= 0)
		{
			return;
		}
		foreach (int item in configDataSouShenMonsterCardInfo.TalentId)
		{
			_0024DsC(item, battleSouShenCard);
		}
	}

	private void _0024fLA(BattleActorChar _1, DamageSourceInfo _1)
	{
		if (!(_1 is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024VhA();
		if (battleSouShenCard == null)
		{
			return;
		}
		SouShenCardStat souShenCardStat = _0024dr._0024KRC(battleSouShenCard._0024NLA());
		if (souShenCardStat == null)
		{
			return;
		}
		souShenCardStat.KilledTurn = _0024dr._0024cRC();
		souShenCardStat.KillSourceInfo = _1;
		foreach (SouShenBufBase item in _0024csC())
		{
			if (item._0024HJA() == battleSouShenCard && item._0024LJA())
			{
				item._0024kJA(null);
			}
		}
	}

	private void _0024FLA(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnActorOnHit { DamageInfo: { } damageInfo }))
		{
			return;
		}
		BattleActorChar battleActorChar = damageInfo.m_destActor as BattleActorChar;
		if (battleActorChar._0024yfC() == _0024Dr && battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase)
		{
			BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024VhA();
			if (battleSouShenCard != null)
			{
				_0024dr._0024KRC(battleSouShenCard._0024NLA())?.BeHitDamageInfoList.Add(new SouShenCardDamageInfo
				{
					Turn = _0024dr._0024cRC(),
					Damage = damageInfo.m_damage
				});
			}
		}
	}

	public bool _0024esC(int _1)
	{
		foreach (BattleSouShenCard item in _0024bsC())
		{
			if (item._0024MLA() == _1)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024EsC(int _1)
	{
		int num = 0;
		foreach (BattleSouShenCard item in _0024bsC())
		{
			if (item._0024MLA() == _1)
			{
				num++;
			}
		}
		return num;
	}

	public Dictionary<int, int> _0024gLA()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (BattleSouShenCard item in _0024bsC())
		{
			if (dictionary.ContainsKey(item._0024MLA()))
			{
				dictionary.get_Item(item._0024MLA())++;
			}
			else
			{
				dictionary.set_Item(item._0024MLA(), 1);
			}
		}
		return dictionary;
	}

	public BattleType _0024fsC()
	{
		return _0024dr._0024CRC();
	}

	public ControllerId _0024FsC()
	{
		return _0024Dr;
	}

	public void _0024gsC(Func<ControllerId, BattleSouShenCard, bool> _1)
	{
		_0024dr._0024dRC(_1);
	}

	public void _0024GsC(Func<ControllerId, BattleSouShenCard, bool> _1)
	{
		_0024dr._0024DRC(_1);
	}

	public void _0024hsC(int _1, BattleSouShenCard _1)
	{
		_0024dr._0024kRC(_0024FsC(), _1, null, _1);
	}

	public void _0024HsC(IEnumerable<int> _1, BattleSouShenCard _1)
	{
		_0024dr._0024jRC(_1, _0024FsC(), null, _1);
	}

	public PlayCardLock _0024isC()
	{
		return _0024dr._0024ERC();
	}

	public IEnumerable<BattleSouShenCard> _0024IsC(DrawCardLocation _1, int _1, bool _1 = true, Predicate<BattleSouShenCard> _1 = null, bool _1 = true)
	{
		return _0024dr._0024zrC(_0024FsC(), _1, _1, _1, _1, _1);
	}

	public List<BattleSouShenCard> _0024jsC(int _1, Predicate<ConfigDataSouShenCardInfo> _1)
	{
		return _0024dr._0024HRC(_1, _1);
	}

	public void _0024JsC(BattleSouShenCard _1, SouShenCardSrcType _1, bool _1 = true)
	{
		_0024dr._0024aRC(_0024FsC(), _1, _1, -1, _1);
	}

	public IEnumerable<SouShenBufBase> _0024ksC()
	{
		return _0024csC();
	}

	public List<BattleSouShenCard> _0024GLA()
	{
		List<BattleSouShenCard> list = _0024bsC();
		if (list.Count == 0)
		{
			return list;
		}
		list = new List<BattleSouShenCard>(list);
		list.Sort((BattleSouShenCard battleSouShenCard, BattleSouShenCard battleSouShenCard2) =>
		{
			int num = _0024LlA(battleSouShenCard);
			int num2 = _0024LlA(battleSouShenCard2);
			if (num != num2)
			{
				return num - num2;
			}
			int num3 = (int)battleSouShenCard._0024oLA();
			int num4 = (int)battleSouShenCard2._0024oLA();
			return (num3 != num4) ? (num3 - num4) : 0;
		});
		return list;
	}

	private int _0024hLA(BattleSouShenCard _1, BattleSouShenCard _1)
	{
		int num = _0024LlA(_1);
		int num2 = _0024LlA(_1);
		if (num != num2)
		{
			return num - num2;
		}
		int num3 = (int)_1._0024oLA();
		int num4 = (int)_1._0024oLA();
		if (num3 != num4)
		{
			return num3 - num4;
		}
		return 0;
	}

	public void _0024HLA(List<XiyouRelicInfo> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		_0024fr = _1;
		foreach (XiyouRelicInfo item in _0024fr)
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = item._0024onb();
			switch (configDataXiyouRelicsInfo.FuncType)
			{
			case XiyouRelicsFuncType.XiyouRelicsFuncType_SouShenBuf:
				_0024DsC(configDataXiyouRelicsInfo.P1);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_AttachBufToMonsterRefiner:
				_0024dr._0024fRC(_0024FsC())?._0024jcC(configDataXiyouRelicsInfo.P1, 1, -1, BufSrcType.XiyouRelic, null, null, null, null);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_BufToMonsterRefinerByCoin:
				_0024dr._0024fRC(_0024FsC())?._0024jcC(configDataXiyouRelicsInfo.P2, 1, -1, BufSrcType.XiyouRelic, null, null, null, null);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GrowWithBattleWinAndAttachBufToMonsterRefiner:
			{
				int num = item._0024pnb(0);
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = _0024dr._0024fRC(_0024FsC());
				if (num > 0)
				{
					battleActorSouShenMonsterRefiner?._0024jcC(configDataXiyouRelicsInfo.P1, num, -1, BufSrcType.XiyouRelic, null, null, null, null);
				}
				break;
			}
			case XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnBattleStart:
				_0024dr._0024JRC(_0024Dr, configDataXiyouRelicsInfo.P1);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_FixHpMax:
				_0024dr._0024fRC(_0024FsC())?._0024jcC(configDataXiyouRelicsInfo.P2, 1, -1, BufSrcType.XiyouRelic, null, null, null, null);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GrowAndFixHpMax:
			{
				int num = item._0024pnb(0);
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = _0024dr._0024fRC(_0024FsC());
				if (num > 0)
				{
					battleActorSouShenMonsterRefiner?._0024jcC(configDataXiyouRelicsInfo.P2, num, -1, BufSrcType.XiyouRelic, null, null, null, null);
				}
				break;
			}
			}
		}
	}

	public List<XiyouRelicInfo> _0024iLA()
	{
		return _0024fr;
	}

	private int _0024ILA()
	{
		int num = 0;
		foreach (XiyouRelicInfo item in _0024fr)
		{
			if (item._0024Onb() == XiyouRelicsFuncType.XiyouRelicsFuncType_StashManaPoint)
			{
				num += item._0024pnb(0);
				break;
			}
		}
		return num;
	}

	private void _0024jLA()
	{
		foreach (XiyouRelicInfo item in _0024fr)
		{
			if (item._0024Onb() == XiyouRelicsFuncType.XiyouRelicsFuncType_StashManaPoint)
			{
				item._0024Pnb(0, _0024nlA());
				break;
			}
		}
	}
}
