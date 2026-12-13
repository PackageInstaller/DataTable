using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattlePlayerCardGroup : ISouShenBufEnv, IBattleEventProcessor, INumericalFixAgent<SouShenBufBase>
{
	private readonly SouShenCardGroupInfo _0024Br;

	private List<BattleSouShenCard> _0024cr = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024Cr = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024dr = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024Dr = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024er = new List<BattleSouShenCard>();

	private List<SouShenBufBase> _0024Er = new List<SouShenBufBase>();

	private List<SouShenBufBase> _0024fr = new List<SouShenBufBase>();

	private List<SouShenBufBase> _0024Fr = new List<SouShenBufBase>();

	private NumericalCalculator _0024gr = new NumericalCalculator();

	private NumericalFixAgentCalculator<SouShenBufBase> _0024Gr = new NumericalFixAgentCalculator<SouShenBufBase>();

	private readonly IBattlePlayerCardGroupEnv _0024hr;

	private ControllerId _0024Hr;

	private IBattleCompProcessQueue _0024ir;

	private int _0024Ir;

	private List<XiyouRelicInfo> _0024jr = new List<XiyouRelicInfo>();

	public int HandCardCount => _0024Cr.Count;

	public int LibCardCount => _0024cr.Count;

	public BattlePlayerCardGroup(ControllerId _1, SouShenCardGroupInfo _1, IBattlePlayerCardGroupEnv _1)
	{
		_0024Hr = _1;
		_0024Br = _1;
		_0024hr = _1;
		_0024ir = _1._0024GwC();
	}

	public void _0024QKA()
	{
		_0024rKA();
		_0024plA();
	}

	private void _0024rKA()
	{
		if (_0024Br == null)
		{
			return;
		}
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in _0024Br.CharacterCards)
		{
			SouShenCardGroupCharacterInfo value = characterCard.Value;
			BattleSouShenCard battleSouShenCard = _0024hr._0024dwC(value.Id);
			if (battleSouShenCard._0024ULA() is SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo)
			{
				souShenCharacterSimpleCardInfo._0024Hmb(value.ActiveSkillIds, value.PassiveSkillIds);
				souShenCharacterSimpleCardInfo.SkinId = value.SkinId;
				battleSouShenCard._0024amA();
			}
			list.Add(battleSouShenCard);
		}
		foreach (KeyValuePair<int, int> monsterCardId in _0024Br.MonsterCardIds)
		{
			for (int i = 0; i < monsterCardId.Value; i++)
			{
				BattleSouShenCard item = _0024hr._0024dwC(monsterCardId.Key);
				list.Add(item);
			}
		}
		foreach (KeyValuePair<int, int> spellCardId in _0024Br.SpellCardIds)
		{
			for (int j = 0; j < spellCardId.Value; j++)
			{
				BattleSouShenCard item2 = _0024hr._0024dwC(spellCardId.Key);
				list.Add(item2);
			}
		}
		if (_0024Br.IsFixedCardSequence)
		{
			_0024RKA(list);
		}
		else
		{
			_0024AlA(list);
		}
		foreach (BattleSouShenCard item3 in _0024cr)
		{
			DebugUtility._0024qdb("InitCardLib, cardId:{0}, instanceId:{1} controllerId={2}", item3._0024rLA(), item3._0024sLA(), _0024Hr);
		}
	}

	private void _0024RKA(List<BattleSouShenCard> _1)
	{
		int num = _0024Br._0024QLb();
		ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(num);
		if (configDataSouShenMonsterRefinerNPCInfo == null)
		{
			DebugUtility._0024rdb("InitFixedCardSequence failed, no SouShenMonsterRefinerNPCInfo config for: {0}", num);
			return;
		}
		ConfigDataSouShenNPCCardGroupInfo configDataSouShenNPCCardGroupInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupInfo(configDataSouShenMonsterRefinerNPCInfo.NPCCardGroupId);
		if (configDataSouShenNPCCardGroupInfo == null)
		{
			DebugUtility._0024rdb("InitFixedCardSequence failed, no SouShenNPCCardGroupInfo config for: {0}", configDataSouShenMonsterRefinerNPCInfo.NPCCardGroupId);
			return;
		}
		_0024cr.Clear();
		foreach (int cardId in configDataSouShenNPCCardGroupInfo.FixedCardSequence)
		{
			int num2 = _1.FindIndex((BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024rLA() == cardId);
			if (num2 >= 0)
			{
				_0024cr.Add(_1.get_Item(num2));
				_1.RemoveAt(num2);
			}
			else
			{
				DebugUtility._0024rdb("InitFixedCardSequence, no card:{0} in group", cardId);
			}
		}
		_0024cr.AddRange(_1);
	}

	public void _0024sKA()
	{
		if (_0024QlA() < _0024VlA())
		{
			_0024eWC(1);
		}
		_0024gr._0024dmA(NumericalId.NumericalId_CurrManaPoint, new Fix64(_0024SKA()));
	}

	private int _0024SKA()
	{
		return _0024QlA() + _0024nLA();
	}

	public void _0024tKA(int _1, out int _1)
	{
		_1 = 0;
		BattleSouShenCard battleSouShenCard = _0024IlA(_1);
		if (battleSouShenCard != null)
		{
			_1 = _0024qlA(battleSouShenCard);
			battleSouShenCard = _0024zKA(_1);
			_0024slA(-_1);
			if (battleSouShenCard._0024SLA() == SouShenCardType.SouShenCardType_Spell)
			{
				_0024dr.Add(battleSouShenCard);
				DebugUtility._0024qdb("OnPlayHandCard PutCardIntoCemetery, cardId:{0}, instanceId:{1} m_controllerId={2}", battleSouShenCard._0024rLA(), battleSouShenCard._0024sLA(), _0024Hr);
			}
			else if (battleSouShenCard._0024SLA() == SouShenCardType.SouShenCardType_Character || battleSouShenCard._0024SLA() == SouShenCardType.SouShenCardType_Monster)
			{
				_0024er.Add(battleSouShenCard);
				DebugUtility._0024qdb("OnPlayHandCard PutCardIntoBattlefield, cardId:{0}, instanceId:{1} m_controllerId={2}", battleSouShenCard._0024rLA(), battleSouShenCard._0024sLA(), _0024Hr);
			}
		}
	}

	public IEnumerable<BattleSouShenCard> _0024TKA(int _1, Predicate<BattleSouShenCard> _1 = null)
	{
		return _0024hLA(_0024Cr, _1, _0024hr._0024KwC, _1);
	}

	public IEnumerable<BattleSouShenCard> _0024uKA(int _1, Predicate<BattleSouShenCard> _1 = null)
	{
		return _0024hLA(_0024cr, _1, _0024hr._0024KwC, _1);
	}

	public void _0024UKA(BattleSouShenCard _1, int _1, SouShenCardSrcType _1 = SouShenCardSrcType.None)
	{
		if (_1 != null)
		{
			if (_1 < 0)
			{
				_0024Cr.Add(_1);
			}
			else
			{
				_0024Cr.Insert(_1, _1);
			}
			DebugUtility._0024qdb("AddCardIntoHand, cardId:{0}, instanceId:{1} controllerId={2} src={3}", _1._0024rLA(), _1._0024sLA(), _0024Hr, _1);
		}
	}

	public void _0024vKA(BattleSouShenCard _1)
	{
		if (_1 != null)
		{
			_1._0024QLA();
			_0024dr.Add(_1);
			DebugUtility._0024qdb("PutCardIntoCemetery, cardId:{0}, instanceId:{1} controllerId={2}", _1._0024rLA(), _1._0024sLA(), _0024Hr);
		}
	}

	public void _0024VKA(BattleSouShenCard _1)
	{
		if (_1 != null)
		{
			_1._0024QLA();
			_0024cr.Add(_1);
			DebugUtility._0024qdb("PutCardIntoLib, cardId:{0}, instanceId:{1} controllerId={2}", _1._0024rLA(), _1._0024sLA(), _0024Hr);
		}
	}

	public void _0024wKA(BattleSouShenCard _1)
	{
		if (_1 != null)
		{
			_0024Dr.Add(_1);
			DebugUtility._0024qdb("PutCardIntoDiscard, cardId:{0}, instanceId:{1} m_controllerId={2}", _1._0024rLA(), _1._0024sLA(), _0024Hr);
		}
	}

	public void _0024WKA(List<int> _1)
	{
		_0024XKA(_1);
	}

	public void _0024xKA(IEnumerable<int> _1, bool _1)
	{
		if (_0024Br == null)
		{
			return;
		}
		_0024XKA(_1);
		if (_1)
		{
			_0024ir._0024Zab(_0024iWC(), _1);
			return;
		}
		List<int> list = new List<int>();
		foreach (int item in _1)
		{
			list.Clear();
			list.Add(item);
			_0024ir._0024Cab();
			_0024ir._0024Zab(_0024iWC(), list);
		}
		_0024ir._0024Cab();
	}

	private void _0024XKA(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			BattleSouShenCard battleSouShenCard = _0024zKA(item);
			_0024VKA(battleSouShenCard);
		}
		_0024AlA();
	}

	public void _0024yKA(BattleSouShenCard _1)
	{
		if (_0024Br != null)
		{
			_0024zKA(_1._0024sLA());
			_0024VKA(_1);
			_0024AlA();
			_0024ir._0024Zab(_0024iWC(), new int[1] { _1._0024sLA() });
		}
	}

	public void _0024YKA(IEnumerable<BattleSouShenCard> _1)
	{
		if (_0024Br == null)
		{
			return;
		}
		foreach (BattleSouShenCard item in _1)
		{
			_0024VKA(item);
		}
		_0024AlA();
		_0024ir._0024zab(_0024iWC(), _1);
	}

	private BattleSouShenCard _0024zKA(int _1)
	{
		BattleSouShenCard battleSouShenCard = _0024IlA(_1);
		if (battleSouShenCard == null)
		{
			return null;
		}
		_0024ZKA(battleSouShenCard);
		return battleSouShenCard;
	}

	private void _0024ZKA(BattleSouShenCard _1)
	{
		_0024Cr.Remove(_1);
		DebugUtility._0024qdb("RemoveHandCard, cardId:{0}, instanceId:{1} controllerId={2}", _1._0024rLA(), _1._0024sLA(), _0024Hr);
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1._0024rLA());
		if (configDataSouShenSpellCardInfo == null || configDataSouShenSpellCardInfo.HandBufs.Count <= 0)
		{
			return;
		}
		foreach (int handBuf in configDataSouShenSpellCardInfo.HandBufs)
		{
			_0024WlA(_1, handBuf);
		}
	}

	public BattleSouShenCard _0024alA(int _1)
	{
		foreach (BattleSouShenCard item in _0024DWC())
		{
			if (item._0024rLA() == _1)
			{
				_0024ZKA(item);
				return item;
			}
		}
		return null;
	}

	private void _0024AlA(List<BattleSouShenCard> _1 = null)
	{
		if (_0024Br == null || _0024Br.IsFixedCardSequence)
		{
			return;
		}
		if (_1 == null)
		{
			_1 = _0024cr;
		}
		ShuffleTools._0024wf(_0024hr._0024DwC(), _1, out var _2);
		_0024cr.Clear();
		foreach (BattleSouShenCard item in _2)
		{
			_0024cr.Add(item);
		}
	}

	public IEnumerable<BattleSouShenCard> _0024blA(int _1, DrawCardLocation _1, Predicate<BattleSouShenCard> _1 = null)
	{
		if (_1 == 0)
		{
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		return _1 switch
		{
			DrawCardLocation.Top => _0024BlA(_1, _1), 
			DrawCardLocation.Bottom => _0024clA(_1, _1), 
			DrawCardLocation.Random => _0024ClA(_1, _1), 
			_ => EnumerableEmptyRefs.EmptySouShenCardList, 
		};
	}

	private IEnumerable<BattleSouShenCard> _0024BlA(int _1, Predicate<BattleSouShenCard> _1 = null)
	{
		if (_0024Br.CharacterCards.ContainsKey(199999999) && _1 > 0)
		{
			int num = -1;
			for (int i = 0; i < _0024cr.Count; i++)
			{
				BattleSouShenCard battleSouShenCard = _0024cr.get_Item(i);
				if (battleSouShenCard._0024SLA() == SouShenCardType.SouShenCardType_Character && battleSouShenCard._0024ULA()._0024YHd() == 199999999)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				BattleSouShenCard battleSouShenCard2 = _0024cr.get_Item(num);
				_0024cr.RemoveAt(num);
				DebugUtility._0024qdb("Debug DrawCardTop, cardId:{0}, instanceId:{1}", battleSouShenCard2._0024rLA(), battleSouShenCard2._0024sLA());
				yield return battleSouShenCard2;
				_1--;
			}
		}
		for (int j = 0; j < _0024cr.Count; j++)
		{
			if (_1 <= 0)
			{
				break;
			}
			BattleSouShenCard battleSouShenCard3 = _0024cr.get_Item(j);
			if (_1 == null || _1(battleSouShenCard3))
			{
				_0024cr.RemoveAt(j);
				DebugUtility._0024qdb("DrawCardTop, cardId:{0}, instanceId:{1} controllerId={2}", battleSouShenCard3._0024rLA(), battleSouShenCard3._0024sLA(), _0024Hr);
				j--;
				yield return battleSouShenCard3;
				_1--;
			}
		}
	}

	private IEnumerable<BattleSouShenCard> _0024clA(int _1, Predicate<BattleSouShenCard> _1 = null)
	{
		int num = _0024cr.Count - 1;
		while (num >= 0 && _1 > 0)
		{
			BattleSouShenCard battleSouShenCard = _0024cr.get_Item(num);
			if (_1 == null || _1(battleSouShenCard))
			{
				_0024cr.RemoveAt(num);
				DebugUtility._0024qdb("DrawCardBottom, cardId:{0}, instanceId:{1} controllerId={2}", battleSouShenCard._0024rLA(), battleSouShenCard._0024sLA(), _0024Hr);
				yield return battleSouShenCard;
				_1--;
			}
			num--;
		}
	}

	private IEnumerable<BattleSouShenCard> _0024ClA(int _1, Predicate<BattleSouShenCard> _1 = null)
	{
		foreach (BattleSouShenCard item in _0024hLA(_0024cr, _1, _0024hr._0024KwC, _1))
		{
			_0024cr.Remove(item);
			DebugUtility._0024qdb("DrawCardRandom, cardId:{0}, instanceId:{1} controllerId={2}", item._0024rLA(), item._0024sLA(), _0024Hr);
			yield return item;
		}
	}

	public IEnumerable<BattleSouShenCard> _0024dlA()
	{
		return _0024cr;
	}

	public List<int> _0024DlA(Predicate<BattleSouShenCard> _1 = null)
	{
		if (_0024cr.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		foreach (BattleSouShenCard item in _0024cr)
		{
			if (!list.Contains(item._0024rLA()) && (_1 == null || _1(item)))
			{
				list.Add(item._0024rLA());
			}
		}
		return list;
	}

	public IBattlePlayerCardGroupEnv _0024elA()
	{
		return _0024hr;
	}

	private void _0024ElA(SouShenTag _1)
	{
		List<BattleSouShenCard> list = new List<BattleSouShenCard>(_0024Cr);
		List<BattleSouShenCard> list2 = null;
		for (int num = list.Count - 1; num >= 0; num--)
		{
			BattleSouShenCard battleSouShenCard = list.get_Item(num);
			if (battleSouShenCard._0024tLA(_1))
			{
				_0024ZKA(battleSouShenCard);
				_0024wKA(battleSouShenCard);
				if (list2 == null)
				{
					list2 = new List<BattleSouShenCard>();
				}
				list2.Add(battleSouShenCard);
			}
		}
		if (list2 != null)
		{
			_0024ir._0024Wab(_0024iWC(), SouShenCardRemoveSrcType.Tag, list2);
			_0024ir._0024Cab();
		}
	}

	public List<int> _0024flA(List<int> _1)
	{
		List<int> list = new List<int>();
		foreach (int instanceId in _1)
		{
			int item = _0024Cr.FindIndex((BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024sLA() == instanceId);
			list.Add(item);
		}
		return list;
	}

	public void _0024FlA()
	{
		_0024Ir++;
	}

	public int _0024glA()
	{
		return _0024Ir;
	}

	public void _0024GlA()
	{
		_0024Ir = 0;
	}

	public void _0024hlA()
	{
		foreach (XiyouRelicInfo item in _0024jr)
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = item._0024Rnb();
			switch (configDataXiyouRelicsInfo.FuncType)
			{
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GetCardAfterBattleStart:
			{
				for (int num = configDataXiyouRelicsInfo.P2; num > 0; num--)
				{
					_0024hr._0024cwC(_0024iWC(), configDataXiyouRelicsInfo.P1, SouShenCardSrcType.Relic);
				}
				break;
			}
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GoodLuckCharmByHp:
				_0024hr._0024LwC(new List<int> { configDataXiyouRelicsInfo.P2 }, _0024Hr, null, null);
				break;
			}
		}
	}

	public void _0024HlA()
	{
		_0024NLA();
	}

	public BattleSouShenCard _0024ilA(int _1)
	{
		foreach (BattleSouShenCard item in _0024cr)
		{
			if (item._0024sLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024IlA(int _1)
	{
		foreach (BattleSouShenCard item in _0024Cr)
		{
			if (item._0024sLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024jlA(int _1)
	{
		BattleSouShenCard battleSouShenCard = _0024JlA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = _0024klA(_1);
		if (battleSouShenCard != null)
		{
			if (_0024Cr.Count > 0)
			{
				int index = _0024Cr.Count - 1;
				BattleSouShenCard item = _0024Cr.get_Item(index);
				_0024Cr.RemoveAt(index);
				_0024cr.Add(item);
			}
			_0024cr.Remove(battleSouShenCard);
			_0024Cr.Add(battleSouShenCard);
			DebugUtility._0024qdb("EnsureCardInHandByCardId, cardId:{0}, instanceId:{1} controllerId={2}", battleSouShenCard._0024rLA(), battleSouShenCard._0024sLA(), _0024Hr);
			return battleSouShenCard;
		}
		return null;
	}

	private BattleSouShenCard _0024JlA(int _1)
	{
		foreach (BattleSouShenCard item in _0024Cr)
		{
			if (item._0024rLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024klA(int _1)
	{
		foreach (BattleSouShenCard item in _0024cr)
		{
			if (item._0024rLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024KlA(int _1)
	{
		foreach (BattleSouShenCard item in _0024dr)
		{
			if (item._0024sLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024llA(int _1)
	{
		foreach (BattleSouShenCard item in _0024Dr)
		{
			if (item._0024sLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024LlA(int _1)
	{
		foreach (BattleSouShenCard item in _0024er)
		{
			if (item._0024sLA() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public void _0024mlA(BattleSouShenCard _1)
	{
		if (_1 != null)
		{
			_0024er.Remove(_1);
			DebugUtility._0024qdb("RemoveCardFromBattlefield cardId:{0}, instanceId:{1} control={2}", _1._0024rLA(), _1._0024sLA(), _0024Hr);
		}
	}

	public List<BattleSouShenCard> _0024DWC()
	{
		return _0024Cr;
	}

	public List<BattleSouShenCard> _0024MlA()
	{
		List<BattleSouShenCard> list = new List<BattleSouShenCard>(_0024Cr);
		foreach (BattleSouShenCard item in list)
		{
			_0024ZKA(item);
		}
		return list;
	}

	public BattleSouShenCard _0024nlA(int _1)
	{
		if (_0024Cr.Count == 0)
		{
			return null;
		}
		BattleSouShenCard battleSouShenCard = _0024JlA(_1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		ConfigDataSouShenCardInfo cardConf = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		if (cardConf == null)
		{
			return null;
		}
		List<BattleSouShenCard> list = new List<BattleSouShenCard>(_0024Cr);
		list.Sort((BattleSouShenCard battleSouShenCard2, BattleSouShenCard battleSouShenCard3) =>
		{
			int num = _0024NlA(cardConf, battleSouShenCard2);
			return _0024NlA(cardConf, battleSouShenCard3) - num;
		});
		return list.get_Item(0);
	}

	private int _0024NlA(ConfigDataSouShenCardInfo _1, BattleSouShenCard _1)
	{
		int num = 0;
		if (_1.CardType == _1._0024SLA())
		{
			num++;
		}
		if (_1.InitCost == _1._0024vLA())
		{
			num += 2;
		}
		return num;
	}

	public void _0024olA(BattleSouShenCard _1, BattleSouShenCard _1)
	{
		if (_1 != null)
		{
			_0024Cr.Remove(_1);
			_0024cr.Add(_1);
		}
		if (_1 != null)
		{
			_0024Cr.Add(_1);
			_0024cr.Remove(_1);
		}
	}

	public BattleSouShenCard _0024OlA()
	{
		if (_0024Cr.Count == 0)
		{
			return null;
		}
		int num = 0;
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		foreach (BattleSouShenCard item in _0024Cr)
		{
			int num2 = _0024qlA(item);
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
		int index = _0024hr._0024KwC(list.Count);
		BattleSouShenCard battleSouShenCard = list.get_Item(index);
		_0024zKA(battleSouShenCard._0024sLA());
		return battleSouShenCard;
	}

	private void _0024plA()
	{
		Fix64 fix = new Fix64(_0024hr._0024iwC(_0024iWC()));
		_0024gr._0024dmA(NumericalId.NumericalId_ManaPointMax, fix);
		_0024gr._0024dmA(NumericalId.NumericalId_CurrManaPoint, fix);
		Fix64 fix2 = new Fix64(_0024hr._0024IwC(_0024iWC()));
		_0024gr._0024dmA(NumericalId.NumericalId_DrawCardNum, fix2);
		Fix64 fix3 = new Fix64(ConfigDataSouShenCardGameRuleInfo.Instance.HandCardMaxCount);
		_0024gr._0024dmA(NumericalId.NumericalId_HandCardMax, fix3);
		_0024PlA(this);
	}

	public void _0024PlA(INumericalFixAgent<SouShenBufBase> _1)
	{
		_0024Gr._0024ImA(_1);
	}

	public int _0024qlA(BattleSouShenCard _1)
	{
		Fix64 _2 = _1._0024VLA();
		NumericalCalcParam numericalCalcParam = new NumericalCalcParam(1, 1);
		numericalCalcParam._0024lmA(0, (int)_0024iWC());
		numericalCalcParam._0024kmA(0, _1);
		_0024Gr._0024bxC(NumericalId.NumericalId_CardCost, _2, out _2, numericalCalcParam);
		return (int)(long)_2;
	}

	public int _0024QlA()
	{
		return (int)(long)_0024gr._0024emA(NumericalId.NumericalId_ManaPointMax);
	}

	public void _0024eWC(int _1)
	{
		int num = _0024QlA();
		int num2 = _0024VlA();
		if (num < num2)
		{
			if (num + _1 > num2)
			{
				_1 = num2 - num;
			}
			_0024gr._0024EmA(NumericalId.NumericalId_ManaPointMax, NumericalALG.NumericalALG_Add, new Fix64(_1));
			_0024ulA();
		}
	}

	public void _0024rlA(int _1)
	{
		_0024gr._0024EmA(NumericalId.NumericalId_ManaPointMax, NumericalALG.NumericalALG_Set, new Fix64(_1));
		_0024ulA();
	}

	public int _0024RlA()
	{
		return (int)(long)_0024gr._0024emA(NumericalId.NumericalId_CurrManaPoint);
	}

	public void _0024slA(int _1)
	{
		_0024gr._0024EmA(NumericalId.NumericalId_CurrManaPoint, NumericalALG.NumericalALG_Add, new Fix64(_1));
		_0024ulA();
	}

	public void _0024SlA(int _1)
	{
		_0024gr._0024EmA(NumericalId.NumericalId_CurrManaPoint, NumericalALG.NumericalALG_Set, new Fix64(_1));
		_0024ulA();
	}

	public void _0024tlA(int _1)
	{
		_0024gr._0024EmA(NumericalId.NumericalId_HandCardMax, NumericalALG.NumericalALG_Set, new Fix64(_1));
	}

	public void _0024TlA(int _1)
	{
		_0024gr._0024EmA(NumericalId.NumericalId_DrawCardNum, NumericalALG.NumericalALG_Add, new Fix64(_1));
	}

	private void _0024ulA()
	{
		_0024ir._0024Xab(_0024iWC(), _0024RlA(), _0024QlA());
		_0024ir._0024Cab();
	}

	public int _0024UlA()
	{
		return (int)(long)_0024gr._0024emA(NumericalId.NumericalId_HandCardMax);
	}

	public int _0024vlA()
	{
		return (int)(long)_0024gr._0024emA(NumericalId.NumericalId_DrawCardNum);
	}

	private int _0024VlA()
	{
		return ConfigDataSouShenCardGameRuleInfo.Instance.MaxCost;
	}

	public List<SouShenBufBase> _0024EWC()
	{
		if (_0024Fr.Count > 0 || _0024fr.Count > 0)
		{
			List<SouShenBufBase> list = new List<SouShenBufBase>(_0024Er);
			foreach (SouShenBufBase item in _0024Fr)
			{
				list.Remove(item);
			}
			_0024Fr.Clear();
			foreach (SouShenBufBase item2 in _0024fr)
			{
				list.Add(item2);
			}
			_0024fr.Clear();
			_0024Er = list;
		}
		return _0024Er;
	}

	public IBattleCompProcessQueue _0024fWC()
	{
		return _0024ir;
	}

	private bool _0024FWC()
	{
		return _0024hr._0024dWC();
	}

	bool ISouShenBufEnv._0024AxC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FWC
		return this._0024FWC();
	}

	public SouShenBufBase _0024gWC(int _1, ISouShenBufOwner _1 = null)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenBufInfo(_1).IsUnique > 0 && _0024ylA(_1) != null)
		{
			return null;
		}
		SouShenBufBase souShenBufBase = SouShenBufFactory._0024UJA(_1, this, _1);
		_0024xlA(souShenBufBase);
		souShenBufBase._0024wvC();
		DebugUtility._0024qdb("BattlePlayerCardGroup attach buf. controllerId:{0} bufId:{1}", _0024iWC(), _1);
		return souShenBufBase;
	}

	public void _0024wlA(SouShenBufBase _1)
	{
		_0024XlA(_1);
		_1._0024WvC();
		DebugUtility._0024qdb("BattlePlayerCardGroup detach buf. controllerId:{0} bufId:{1}", _0024iWC(), _1._0024lJA());
	}

	public void _0024WlA(ISouShenBufOwner _1, int _1)
	{
		foreach (SouShenBufBase item in _0024EWC())
		{
			if (item._0024mJA() == _1 && item._0024lJA() == _1)
			{
				_0024wlA(item);
			}
		}
	}

	private void _0024xlA(SouShenBufBase _1)
	{
		_0024fr.Add(_1);
	}

	private void _0024XlA(SouShenBufBase _1)
	{
		_0024Fr.Add(_1);
	}

	public SouShenBufBase _0024ylA(int _1)
	{
		foreach (SouShenBufBase item in _0024Er)
		{
			if (item._0024lJA() == _1)
			{
				return item;
			}
		}
		foreach (SouShenBufBase item2 in _0024fr)
		{
			if (item2._0024lJA() == _1)
			{
				return item2;
			}
		}
		return null;
	}

	public void _0024KUC(BattleEvent _1)
	{
		switch (_1._0024GYA())
		{
		case BattleEventType.BattleEventType_OnActorOnLeaveBattle:
			_0024ILA(((BattleEventOnActorLeaveBattle)_1).Actor);
			break;
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = (BattleEventOnActorDie)_1;
			_0024JLA(battleEventOnActorDie.DeadActor, battleEventOnActorDie.DamageSourceInfo);
			_0024ILA(battleEventOnActorDie.DeadActor);
			break;
		}
		case BattleEventType.BattleEventType_SouShen_OnControllerEnd:
			if (((BattleEventOnSouShenControllerEnd)_1).ControllerId == _0024Hr)
			{
				_0024ElA(SouShenTag.SouShenTag_Temp);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
			_0024kLA(_1);
			break;
		}
		_0024YlA(_1);
		_0024ir._0024WDC();
	}

	public void _0024YlA(BattleEvent _1)
	{
		try
		{
			List<SouShenBufBase> list = _0024EWC();
			if (list.Count == 0)
			{
				return;
			}
			foreach (SouShenBufBase item in new List<SouShenBufBase>(list))
			{
				if (item._0024oJA() && item._0024LJA().TriggerConds.Count > 0)
				{
					foreach (int triggerCond in item._0024LJA().TriggerConds)
					{
						if (_0024zlA(_1, triggerCond, item))
						{
							item._0024OJA(_1);
							break;
						}
					}
				}
				if (item._0024nJA())
				{
					continue;
				}
				if (item._0024pJA())
				{
					_0024wlA(item);
					continue;
				}
				foreach (int detachCond in item._0024LJA().DetachConds)
				{
					if (_0024zlA(_1, detachCond, item))
					{
						_0024wlA(item);
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024qdb("TryTriggerBuf error, exception={0}", ex);
			throw;
		}
	}

	private bool _0024zlA(BattleEvent _1, int _1, SouShenBufBase _1)
	{
		if (_1 == 0)
		{
			return true;
		}
		ConfigDataSouShenTriggerCondInfo configDataSouShenTriggerCondInfo = ConfigDataLoader.Instance.GetConfigDataSouShenTriggerCondInfo(_1);
		return configDataSouShenTriggerCondInfo.TriggerStage switch
		{
			SouShenTriggerStage.SouShenTriggerStage_TurnStart => _0024ZlA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_TurnEnd => _0024aLA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_AfterPlayCard => _0024ALA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_TurnCycleStart => _1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnStart, 
			SouShenTriggerStage.SouShenTriggerStage_TurnCycleEnd => _1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnEnd, 
			SouShenTriggerStage.SouShenTriggerStage_AfterHeal => _0024bLA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_AfterCastSkill => _0024BLA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_OnActorDie => _0024cLA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_All => true, 
			SouShenTriggerStage.SouShenTriggerStage_PlayLastHandCard => _0024CLA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_DrawCardFromLibs => _0024dLA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_SaveTheBestForLast => _0024DLA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_GetHandCard => _0024eLA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_Milling => _0024ELA(_1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_AfterPlaySelfCard => _0024fLA(_1, configDataSouShenTriggerCondInfo, _1), 
			SouShenTriggerStage.SouShenTriggerStage_BeAttacked => _0024FLA(_1, configDataSouShenTriggerCondInfo, _1), 
			SouShenTriggerStage.SouShenTriggerStage_MonsterRefinerBeAttacked => _0024gLA(_1, configDataSouShenTriggerCondInfo, _1), 
			SouShenTriggerStage.SouShenTriggerStage_BufOwnerDead => _0024GLA(_1, configDataSouShenTriggerCondInfo, _1), 
			_ => false, 
		};
	}

	private bool _0024ZlA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnBattleCampStart battleEventOnBattleCampStart))
		{
			return false;
		}
		if (!_0024iLA(battleEventOnBattleCampStart.Camp, _1.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024aLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnSouShenControllerEnd battleEventOnSouShenControllerEnd))
		{
			return false;
		}
		if (!_0024HLA(battleEventOnSouShenControllerEnd.ControllerId, _1.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024ALA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventAfterPlayCard battleEventAfterPlayCard))
		{
			return false;
		}
		if (!_0024HLA(battleEventAfterPlayCard.ControllerId, _1.P1))
		{
			return false;
		}
		BattleSouShenCard card = battleEventAfterPlayCard.Card;
		int cost = battleEventAfterPlayCard.Cost;
		if (_1.P2 != 0 && card._0024RLA().CardType != (SouShenCardType)_1.P2)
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
		if (_1.P5 != 0 && !card._0024tLA((SouShenTag)_1.P5))
		{
			return false;
		}
		return true;
	}

	private bool _0024bLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnActorOnHeal { Actor: var actor }))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024HLA(actor._0024UJC(), _1.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024BLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnActorUseSkill { Actor: var actor } battleEventOnActorUseSkill))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024HLA(actor._0024UJC(), _1.P1))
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

	private bool _0024cLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (_1._0024GYA() != BattleEventType.BattleEventType_OnActorDie)
		{
			return false;
		}
		if (!(_1 is BattleEventOnActorDie battleEventOnActorDie))
		{
			return false;
		}
		return _0024HLA(battleEventOnActorDie.DeadActor._0024UJC(), _1.P1);
	}

	private bool _0024CLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnPlayLastHandCard { Card: not null }))
		{
			return false;
		}
		return true;
	}

	private bool _0024dLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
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

	private bool _0024DLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnSaveTheBestForLast))
		{
			return false;
		}
		return true;
	}

	private bool _0024eLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (_1._0024GYA() != BattleEventType.BattleEventType_SouShen_GetHandCard)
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
				return battleEventGetHandCard.Card._0024rLA() == _1.P1;
			}
			return false;
		}
		return true;
	}

	private bool _0024ELA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1)
	{
		if (!(_1 is BattleEventOnSouShenMilling battleEventOnSouShenMilling))
		{
			return false;
		}
		if (!_0024HLA(battleEventOnSouShenMilling.ControllerId, _1.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024fLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1, SouShenBufBase _1)
	{
		if (!(_1 is BattleEventAfterPlayCard { Card: var card }))
		{
			return false;
		}
		return _1._0024mJA() == card;
	}

	private bool _0024FLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1, SouShenBufBase _1)
	{
		if (!(_1 is BattleEventOnActorOnHit battleEventOnActorOnHit))
		{
			return false;
		}
		if (!(_1._0024mJA() is BattleSouShenCard battleSouShenCard))
		{
			return false;
		}
		BattleActorBase battleActorBase = battleSouShenCard._0024xLA();
		if (battleActorBase == null)
		{
			return false;
		}
		return battleEventOnActorOnHit.Actor == battleActorBase;
	}

	private bool _0024gLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1, SouShenBufBase _1)
	{
		if (!(_1 is BattleEventOnActorOnHit battleEventOnActorOnHit))
		{
			return false;
		}
		ISouShenBufEnv souShenBufEnv = _1._0024MJA();
		if (souShenBufEnv == null)
		{
			return false;
		}
		ControllerId controllerId = souShenBufEnv._0024iWC();
		if (!(battleEventOnActorOnHit.Actor is BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner))
		{
			return false;
		}
		ControllerId controllerId2 = battleActorSouShenMonsterRefiner._0024UJC();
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

	private bool _0024GLA(BattleEvent _1, ConfigDataSouShenTriggerCondInfo _1, SouShenBufBase _1)
	{
		if (!(_1 is BattleEventOnActorDie { DeadActor: var deadActor }))
		{
			return false;
		}
		if (!(_1._0024mJA() is BattleSouShenCard battleSouShenCard))
		{
			return false;
		}
		BattleActorBase battleActorBase = battleSouShenCard._0024xLA();
		if (battleActorBase == null)
		{
			return false;
		}
		return deadActor == battleActorBase;
	}

	public static IEnumerable<BattleSouShenCard> _0024hLA(IEnumerable<BattleSouShenCard> _1, int _1, Func<int, int> _1, Predicate<BattleSouShenCard> _1 = null)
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

	private bool _0024HLA(ControllerId _1, int _1)
	{
		return _1 switch
		{
			1 => _1 == _0024Hr, 
			2 => _1 != _0024Hr, 
			_ => true, 
		};
	}

	private bool _0024iLA(BattleCamp _1, int _1)
	{
		BattleCamp battleCamp = ControllerIdHelper._0024deb(_0024Hr);
		return _1 switch
		{
			1 => battleCamp == _1, 
			2 => battleCamp != _1, 
			_ => true, 
		};
	}

	private void _0024ILA(BattleActorBase _1)
	{
		if (!(_1 is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024ShA();
		if (battleSouShenCard == null)
		{
			return;
		}
		foreach (SouShenBufBase item in _0024EWC())
		{
			if (item._0024mJA() == battleSouShenCard)
			{
				_0024XlA(item);
			}
		}
	}

	public void _0024jLA(BattleActorBase _1)
	{
		if (!(_1 is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024ShA();
		if (battleSouShenCard == null)
		{
			return;
		}
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(battleSouShenCard._0024rLA());
		if (configDataSouShenMonsterCardInfo.TalentId.Count <= 0)
		{
			return;
		}
		foreach (int item in configDataSouShenMonsterCardInfo.TalentId)
		{
			_0024gWC(item, battleSouShenCard);
		}
	}

	private void _0024JLA(BattleActorChar _1, DamageSourceInfo _1)
	{
		if (!(_1 is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024ShA();
		if (battleSouShenCard == null)
		{
			return;
		}
		SouShenCardStat souShenCardStat = _0024hr._0024nwC(battleSouShenCard._0024sLA());
		if (souShenCardStat == null)
		{
			return;
		}
		souShenCardStat.KilledTurn = _0024hr._0024EwC();
		souShenCardStat.KillSourceInfo = _1;
		foreach (SouShenBufBase item in _0024EWC())
		{
			if (item._0024mJA() == battleSouShenCard && item._0024qJA())
			{
				item._0024OJA(null);
			}
		}
	}

	private void _0024kLA(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnActorOnHit { DamageInfo: { } damageInfo }))
		{
			return;
		}
		BattleActorChar battleActorChar = damageInfo.m_destActor as BattleActorChar;
		if (battleActorChar._0024UJC() == _0024Hr && battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase)
		{
			BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024ShA();
			if (battleSouShenCard != null)
			{
				_0024hr._0024nwC(battleSouShenCard._0024sLA())?.BeHitDamageInfoList.Add(new SouShenCardDamageInfo
				{
					Turn = _0024hr._0024EwC(),
					Damage = damageInfo.m_damage
				});
			}
		}
	}

	public bool _0024GWC(int _1)
	{
		foreach (BattleSouShenCard item in _0024DWC())
		{
			if (item._0024rLA() == _1)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024hWC(int _1)
	{
		int num = 0;
		foreach (BattleSouShenCard item in _0024DWC())
		{
			if (item._0024rLA() == _1)
			{
				num++;
			}
		}
		return num;
	}

	public Dictionary<int, int> _0024KLA()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (BattleSouShenCard item in _0024DWC())
		{
			if (dictionary.ContainsKey(item._0024rLA()))
			{
				dictionary.get_Item(item._0024rLA())++;
			}
			else
			{
				dictionary.set_Item(item._0024rLA(), 1);
			}
		}
		return dictionary;
	}

	public BattleType _0024HWC()
	{
		return _0024hr._0024fwC();
	}

	public ControllerId _0024iWC()
	{
		return _0024Hr;
	}

	public void _0024IWC(Func<ControllerId, BattleSouShenCard, bool> _1)
	{
		_0024hr._0024FwC(_1);
	}

	public void _0024jWC(Func<ControllerId, BattleSouShenCard, bool> _1)
	{
		_0024hr._0024gwC(_1);
	}

	public void _0024JWC(int _1, BattleSouShenCard _1)
	{
		_0024hr._0024MwC(_0024iWC(), _1, null, _1);
	}

	public void _0024kWC(IEnumerable<int> _1, BattleSouShenCard _1)
	{
		_0024hr._0024LwC(_1, _0024iWC(), null, _1);
	}

	public PlayCardLock _0024KWC()
	{
		return _0024hr._0024hwC();
	}

	public IEnumerable<BattleSouShenCard> _0024lWC(DrawCardLocation _1, int _1, bool _1 = true, Predicate<BattleSouShenCard> _1 = null, bool _1 = true)
	{
		return _0024hr._0024BwC(_0024iWC(), _1, _1, _1, _1, _1);
	}

	public List<BattleSouShenCard> _0024LWC(int _1, Predicate<ConfigDataSouShenCardInfo> _1)
	{
		return _0024hr._0024kwC(_1, _1);
	}

	public void _0024mWC(BattleSouShenCard _1, SouShenCardSrcType _1, bool _1 = true)
	{
		_0024hr._0024CwC(_0024iWC(), _1, _1, -1, _1);
	}

	public IEnumerable<SouShenBufBase> _0024MWC()
	{
		return _0024EWC();
	}

	public List<BattleSouShenCard> _0024lLA()
	{
		List<BattleSouShenCard> list = _0024DWC();
		if (list.Count == 0)
		{
			return list;
		}
		list = new List<BattleSouShenCard>(list);
		list.Sort((BattleSouShenCard battleSouShenCard, BattleSouShenCard battleSouShenCard2) =>
		{
			int num = _0024qlA(battleSouShenCard);
			int num2 = _0024qlA(battleSouShenCard2);
			if (num != num2)
			{
				return num - num2;
			}
			int num3 = (int)battleSouShenCard._0024SLA();
			int num4 = (int)battleSouShenCard2._0024SLA();
			return (num3 != num4) ? (num3 - num4) : 0;
		});
		return list;
	}

	private int _0024LLA(BattleSouShenCard _1, BattleSouShenCard _1)
	{
		int num = _0024qlA(_1);
		int num2 = _0024qlA(_1);
		if (num != num2)
		{
			return num - num2;
		}
		int num3 = (int)_1._0024SLA();
		int num4 = (int)_1._0024SLA();
		if (num3 != num4)
		{
			return num3 - num4;
		}
		return 0;
	}

	public void _0024mLA(List<XiyouRelicInfo> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		_0024jr = _1;
		foreach (XiyouRelicInfo item in _0024jr)
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = item._0024Rnb();
			switch (configDataXiyouRelicsInfo.FuncType)
			{
			case XiyouRelicsFuncType.XiyouRelicsFuncType_SouShenBuf:
				_0024gWC(configDataXiyouRelicsInfo.P1);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_AttachBufToMonsterRefiner:
				_0024hr._0024HwC(_0024iWC())?._0024EGC(configDataXiyouRelicsInfo.P1, 1, -1, BufSrcType.XiyouRelic, null, null, null, null);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_BufToMonsterRefinerByCoin:
				_0024hr._0024HwC(_0024iWC())?._0024EGC(configDataXiyouRelicsInfo.P2, 1, -1, BufSrcType.XiyouRelic, null, null, null, null);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GrowWithBattleWinAndAttachBufToMonsterRefiner:
			{
				int num = item._0024Snb(0);
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = _0024hr._0024HwC(_0024iWC());
				if (num > 0)
				{
					battleActorSouShenMonsterRefiner?._0024EGC(configDataXiyouRelicsInfo.P1, num, -1, BufSrcType.XiyouRelic, null, null, null, null);
				}
				break;
			}
			case XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnBattleStart:
				_0024hr._0024mwC(_0024Hr, configDataXiyouRelicsInfo.P1);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_FixHpMax:
				_0024hr._0024HwC(_0024iWC())?._0024EGC(configDataXiyouRelicsInfo.P2, 1, -1, BufSrcType.XiyouRelic, null, null, null, null);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GrowAndFixHpMax:
			{
				int num = item._0024Snb(0);
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = _0024hr._0024HwC(_0024iWC());
				if (num > 0)
				{
					battleActorSouShenMonsterRefiner?._0024EGC(configDataXiyouRelicsInfo.P2, num, -1, BufSrcType.XiyouRelic, null, null, null, null);
				}
				break;
			}
			}
		}
	}

	public List<XiyouRelicInfo> _0024MLA()
	{
		return _0024jr;
	}

	private int _0024nLA()
	{
		int num = 0;
		foreach (XiyouRelicInfo item in _0024jr)
		{
			if (item._0024snb() == XiyouRelicsFuncType.XiyouRelicsFuncType_StashManaPoint)
			{
				num += item._0024Snb(0);
				break;
			}
		}
		return num;
	}

	private void _0024NLA()
	{
		foreach (XiyouRelicInfo item in _0024jr)
		{
			if (item._0024snb() == XiyouRelicsFuncType.XiyouRelicsFuncType_StashManaPoint)
			{
				item._0024tnb(0, _0024RlA());
				break;
			}
		}
	}
}
