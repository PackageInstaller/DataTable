using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class BattlePlayerCardGroup : ISouShenBufEnv, IBattleEventProcessor, INumericalFixAgent<SouShenBufBase>
{
	private readonly SouShenCardGroupInfo _0024Lr;

	private List<BattleSouShenCard> _0024mr = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024Mr = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024nr = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024Nr = new List<BattleSouShenCard>();

	private List<BattleSouShenCard> _0024or = new List<BattleSouShenCard>();

	private List<SouShenBufBase> _0024Or = new List<SouShenBufBase>();

	private List<SouShenBufBase> _0024pr = new List<SouShenBufBase>();

	private List<SouShenBufBase> _0024Pr = new List<SouShenBufBase>();

	private NumericalCalculator _0024qr = new NumericalCalculator();

	private NumericalFixAgentCalculator<SouShenBufBase> _0024Qr = new NumericalFixAgentCalculator<SouShenBufBase>();

	private readonly IBattlePlayerCardGroupEnv _0024rr;

	private ControllerId _0024Rr;

	private IBattleCompProcessQueue _0024sr;

	private int _0024Sr;

	private List<XiyouRelicInfo> _0024tr = new List<XiyouRelicInfo>();

	public int HandCardCount => _0024Mr.Count;

	public int LibCardCount => _0024mr.Count;

	public BattlePlayerCardGroup(ControllerId p1, SouShenCardGroupInfo p2, IBattlePlayerCardGroupEnv p3)
	{
		_0024Rr = p1;
		_0024Lr = p2;
		_0024rr = p3;
		_0024sr = p3._0024hxC();
	}

	public void _0024GlA()
	{
		_0024hlA();
		_0024fLA();
	}

	private void _0024hlA()
	{
		if (_0024Lr == null)
		{
			return;
		}
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		foreach (KeyValuePair<int, SouShenCardGroupCharacterInfo> characterCard in _0024Lr.CharacterCards)
		{
			SouShenCardGroupCharacterInfo value = characterCard.Value;
			BattleSouShenCard battleSouShenCard = _0024rr._0024DxC(value.Id);
			if (battleSouShenCard._0024KmA() is SouShenCharacterSimpleCardInfo souShenCharacterSimpleCardInfo)
			{
				souShenCharacterSimpleCardInfo._0024NMb(value.ActiveSkillIds, value.PassiveSkillIds);
				souShenCharacterSimpleCardInfo.SkinId = value.SkinId;
				battleSouShenCard._0024qmA();
			}
			list.Add(battleSouShenCard);
		}
		foreach (KeyValuePair<int, int> monsterCardId in _0024Lr.MonsterCardIds)
		{
			for (int i = 0; i < monsterCardId.Value; i++)
			{
				BattleSouShenCard item = _0024rr._0024DxC(monsterCardId.Key);
				list.Add(item);
			}
		}
		foreach (KeyValuePair<int, int> spellCardId in _0024Lr.SpellCardIds)
		{
			for (int j = 0; j < spellCardId.Value; j++)
			{
				BattleSouShenCard item2 = _0024rr._0024DxC(spellCardId.Key);
				list.Add(item2);
			}
		}
		if (_0024Lr.IsFixedCardSequence)
		{
			_0024HlA(list);
		}
		else
		{
			_0024QlA(list);
		}
		foreach (BattleSouShenCard item3 in _0024mr)
		{
			DebugUtility._0024VDb("InitCardLib, cardId:{0}, instanceId:{1} controllerId={2}", item3._0024hmA(), item3._0024imA(), _0024Rr);
		}
	}

	private void _0024HlA(List<BattleSouShenCard> p1)
	{
		int num = _0024Lr._0024Wmb();
		ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(num);
		if (configDataSouShenMonsterRefinerNPCInfo == null)
		{
			DebugUtility._0024WDb("InitFixedCardSequence failed, no SouShenMonsterRefinerNPCInfo config for: {0}", num);
			return;
		}
		ConfigDataSouShenNPCCardGroupInfo configDataSouShenNPCCardGroupInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupInfo(configDataSouShenMonsterRefinerNPCInfo.NPCCardGroupId);
		if (configDataSouShenNPCCardGroupInfo == null)
		{
			DebugUtility._0024WDb("InitFixedCardSequence failed, no SouShenNPCCardGroupInfo config for: {0}", configDataSouShenMonsterRefinerNPCInfo.NPCCardGroupId);
			return;
		}
		_0024mr.Clear();
		foreach (int cardId in configDataSouShenNPCCardGroupInfo.FixedCardSequence)
		{
			int num2 = p1.FindIndex((BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024hmA() == cardId);
			if (num2 >= 0)
			{
				_0024mr.Add(p1.get_Item(num2));
				p1.RemoveAt(num2);
			}
			else
			{
				DebugUtility._0024WDb("InitFixedCardSequence, no card:{0} in group", cardId);
			}
		}
		_0024mr.AddRange(p1);
	}

	public void _0024ilA()
	{
		if (_0024GLA() < _0024LLA())
		{
			_0024EXC(1);
		}
		_0024qr._0024tmA(NumericalId.NumericalId_CurrManaPoint, new Fix64(_0024IlA()));
	}

	private int _0024IlA()
	{
		return _0024GLA() + _0024dmA();
	}

	public void _0024jlA(int p1, out int p2)
	{
		p2 = 0;
		BattleSouShenCard battleSouShenCard = _0024YlA(p1);
		if (battleSouShenCard != null)
		{
			p2 = _0024gLA(battleSouShenCard);
			battleSouShenCard = _0024plA(p1);
			_0024iLA(-p2);
			if (battleSouShenCard._0024ImA() == SouShenCardType.SouShenCardType_Spell)
			{
				_0024nr.Add(battleSouShenCard);
				DebugUtility._0024VDb("OnPlayHandCard PutCardIntoCemetery, cardId:{0}, instanceId:{1} m_controllerId={2}", battleSouShenCard._0024hmA(), battleSouShenCard._0024imA(), _0024Rr);
			}
			else if (battleSouShenCard._0024ImA() == SouShenCardType.SouShenCardType_Character || battleSouShenCard._0024ImA() == SouShenCardType.SouShenCardType_Monster)
			{
				_0024or.Add(battleSouShenCard);
				DebugUtility._0024VDb("OnPlayHandCard PutCardIntoBattlefield, cardId:{0}, instanceId:{1} m_controllerId={2}", battleSouShenCard._0024hmA(), battleSouShenCard._0024imA(), _0024Rr);
			}
		}
	}

	public IEnumerable<BattleSouShenCard> _0024JlA(int p1, Predicate<BattleSouShenCard> p2 = null)
	{
		return _0024xLA(_0024Mr, p1, _0024rr._0024lxC, p2);
	}

	public IEnumerable<BattleSouShenCard> _0024klA(int p1, Predicate<BattleSouShenCard> p2 = null)
	{
		return _0024xLA(_0024mr, p1, _0024rr._0024lxC, p2);
	}

	public void _0024KlA(BattleSouShenCard p1, int p2, SouShenCardSrcType p3 = SouShenCardSrcType.None)
	{
		if (p1 != null)
		{
			if (p2 < 0)
			{
				_0024Mr.Add(p1);
			}
			else
			{
				_0024Mr.Insert(p2, p1);
			}
			DebugUtility._0024VDb("AddCardIntoHand, cardId:{0}, instanceId:{1} controllerId={2} src={3}", p1._0024hmA(), p1._0024imA(), _0024Rr, p3);
		}
	}

	public void _0024llA(BattleSouShenCard p1)
	{
		if (p1 != null)
		{
			p1._0024GmA();
			_0024nr.Add(p1);
			DebugUtility._0024VDb("PutCardIntoCemetery, cardId:{0}, instanceId:{1} controllerId={2}", p1._0024hmA(), p1._0024imA(), _0024Rr);
		}
	}

	public void _0024LlA(BattleSouShenCard p1)
	{
		if (p1 != null)
		{
			p1._0024GmA();
			_0024mr.Add(p1);
			DebugUtility._0024VDb("PutCardIntoLib, cardId:{0}, instanceId:{1} controllerId={2}", p1._0024hmA(), p1._0024imA(), _0024Rr);
		}
	}

	public void _0024mlA(BattleSouShenCard p1)
	{
		if (p1 != null)
		{
			_0024Nr.Add(p1);
			DebugUtility._0024VDb("PutCardIntoDiscard, cardId:{0}, instanceId:{1} m_controllerId={2}", p1._0024hmA(), p1._0024imA(), _0024Rr);
		}
	}

	public void _0024MlA(List<int> p1)
	{
		_0024NlA(p1);
	}

	public void _0024nlA(IEnumerable<int> p1, bool p2)
	{
		if (_0024Lr == null)
		{
			return;
		}
		_0024NlA(p1);
		if (p2)
		{
			_0024sr._0024ebb(_0024IXC(), p1);
			return;
		}
		List<int> list = new List<int>();
		foreach (int item in p1)
		{
			list.Clear();
			list.Add(item);
			_0024sr._0024hAb();
			_0024sr._0024ebb(_0024IXC(), list);
		}
		_0024sr._0024hAb();
	}

	private void _0024NlA(IEnumerable<int> p1)
	{
		foreach (int item in p1)
		{
			BattleSouShenCard p2 = _0024plA(item);
			_0024LlA(p2);
		}
		_0024QlA();
	}

	public void _0024olA(BattleSouShenCard p1)
	{
		if (_0024Lr != null)
		{
			_0024plA(p1._0024imA());
			_0024LlA(p1);
			_0024QlA();
			_0024sr._0024ebb(_0024IXC(), new int[1] { p1._0024imA() });
		}
	}

	public void _0024OlA(IEnumerable<BattleSouShenCard> p1)
	{
		if (_0024Lr == null)
		{
			return;
		}
		foreach (BattleSouShenCard item in p1)
		{
			_0024LlA(item);
		}
		_0024QlA();
		_0024sr._0024Dbb(_0024IXC(), p1);
	}

	private BattleSouShenCard _0024plA(int p1)
	{
		BattleSouShenCard battleSouShenCard = _0024YlA(p1);
		if (battleSouShenCard == null)
		{
			return null;
		}
		_0024PlA(battleSouShenCard);
		return battleSouShenCard;
	}

	private void _0024PlA(BattleSouShenCard p1)
	{
		_0024Mr.Remove(p1);
		DebugUtility._0024VDb("RemoveHandCard, cardId:{0}, instanceId:{1} controllerId={2}", p1._0024hmA(), p1._0024imA(), _0024Rr);
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p1._0024hmA());
		if (configDataSouShenSpellCardInfo == null || configDataSouShenSpellCardInfo.HandBufs.Count <= 0)
		{
			return;
		}
		foreach (int handBuf in configDataSouShenSpellCardInfo.HandBufs)
		{
			_0024MLA(p1, handBuf);
		}
	}

	public BattleSouShenCard _0024qlA(int p1)
	{
		foreach (BattleSouShenCard item in _0024eXC())
		{
			if (item._0024hmA() == p1)
			{
				_0024PlA(item);
				return item;
			}
		}
		return null;
	}

	private void _0024QlA(List<BattleSouShenCard> p1 = null)
	{
		if (_0024Lr == null || _0024Lr.IsFixedCardSequence)
		{
			return;
		}
		if (p1 == null)
		{
			p1 = _0024mr;
		}
		ShuffleTools._0024wf(_0024rr._0024exC(), p1, out var p2);
		_0024mr.Clear();
		foreach (BattleSouShenCard item in p2)
		{
			_0024mr.Add(item);
		}
	}

	public IEnumerable<BattleSouShenCard> _0024rlA(int p1, DrawCardLocation p2, Predicate<BattleSouShenCard> p3 = null)
	{
		if (p1 == 0)
		{
			return EnumerableEmptyRefs.EmptySouShenCardList;
		}
		return p2 switch
		{
			DrawCardLocation.Top => _0024RlA(p1, p3), 
			DrawCardLocation.Bottom => _0024slA(p1, p3), 
			DrawCardLocation.Random => _0024SlA(p1, p3), 
			_ => EnumerableEmptyRefs.EmptySouShenCardList, 
		};
	}

	private IEnumerable<BattleSouShenCard> _0024RlA(int p1, Predicate<BattleSouShenCard> p2 = null)
	{
		if (_0024Lr.CharacterCards.ContainsKey(199999999) && p1 > 0)
		{
			int num = -1;
			for (int i = 0; i < _0024mr.Count; i++)
			{
				BattleSouShenCard battleSouShenCard = _0024mr.get_Item(i);
				if (battleSouShenCard._0024ImA() == SouShenCardType.SouShenCardType_Character && battleSouShenCard._0024KmA()._0024Ajd() == 199999999)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				BattleSouShenCard battleSouShenCard2 = _0024mr.get_Item(num);
				_0024mr.RemoveAt(num);
				DebugUtility._0024VDb("Debug DrawCardTop, cardId:{0}, instanceId:{1}", battleSouShenCard2._0024hmA(), battleSouShenCard2._0024imA());
				yield return battleSouShenCard2;
				p1--;
			}
		}
		for (int j = 0; j < _0024mr.Count; j++)
		{
			if (p1 <= 0)
			{
				break;
			}
			BattleSouShenCard battleSouShenCard3 = _0024mr.get_Item(j);
			if (p2 == null || p2(battleSouShenCard3))
			{
				_0024mr.RemoveAt(j);
				DebugUtility._0024VDb("DrawCardTop, cardId:{0}, instanceId:{1} controllerId={2}", battleSouShenCard3._0024hmA(), battleSouShenCard3._0024imA(), _0024Rr);
				j--;
				yield return battleSouShenCard3;
				p1--;
			}
		}
	}

	private IEnumerable<BattleSouShenCard> _0024slA(int p1, Predicate<BattleSouShenCard> p2 = null)
	{
		int num = _0024mr.Count - 1;
		while (num >= 0 && p1 > 0)
		{
			BattleSouShenCard battleSouShenCard = _0024mr.get_Item(num);
			if (p2 == null || p2(battleSouShenCard))
			{
				_0024mr.RemoveAt(num);
				DebugUtility._0024VDb("DrawCardBottom, cardId:{0}, instanceId:{1} controllerId={2}", battleSouShenCard._0024hmA(), battleSouShenCard._0024imA(), _0024Rr);
				yield return battleSouShenCard;
				p1--;
			}
			num--;
		}
	}

	private IEnumerable<BattleSouShenCard> _0024SlA(int p1, Predicate<BattleSouShenCard> p2 = null)
	{
		foreach (BattleSouShenCard item in _0024xLA(_0024mr, p1, _0024rr._0024lxC, p2))
		{
			_0024mr.Remove(item);
			DebugUtility._0024VDb("DrawCardRandom, cardId:{0}, instanceId:{1} controllerId={2}", item._0024hmA(), item._0024imA(), _0024Rr);
			yield return item;
		}
	}

	public IEnumerable<BattleSouShenCard> _0024tlA()
	{
		return _0024mr;
	}

	public List<int> _0024TlA(Predicate<BattleSouShenCard> p1 = null)
	{
		if (_0024mr.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		List<int> list = new List<int>();
		foreach (BattleSouShenCard item in _0024mr)
		{
			if (!list.Contains(item._0024hmA()) && (p1 == null || p1(item)))
			{
				list.Add(item._0024hmA());
			}
		}
		return list;
	}

	public IBattlePlayerCardGroupEnv _0024ulA()
	{
		return _0024rr;
	}

	private void _0024UlA(SouShenTag p1)
	{
		List<BattleSouShenCard> list = new List<BattleSouShenCard>(_0024Mr);
		List<BattleSouShenCard> list2 = null;
		for (int num = list.Count - 1; num >= 0; num--)
		{
			BattleSouShenCard battleSouShenCard = list.get_Item(num);
			if (battleSouShenCard._0024jmA(p1))
			{
				_0024PlA(battleSouShenCard);
				_0024mlA(battleSouShenCard);
				if (list2 == null)
				{
					list2 = new List<BattleSouShenCard>();
				}
				list2.Add(battleSouShenCard);
			}
		}
		if (list2 != null)
		{
			_0024sr._0024bbb(_0024IXC(), SouShenCardRemoveSrcType.Tag, list2);
			_0024sr._0024hAb();
		}
	}

	public List<int> _0024vlA(List<int> p1)
	{
		List<int> list = new List<int>();
		foreach (int instanceId in p1)
		{
			int item = _0024Mr.FindIndex((BattleSouShenCard battleSouShenCard) => battleSouShenCard._0024imA() == instanceId);
			list.Add(item);
		}
		return list;
	}

	public void _0024VlA()
	{
		_0024Sr++;
	}

	public int _0024wlA()
	{
		return _0024Sr;
	}

	public void _0024WlA()
	{
		_0024Sr = 0;
	}

	public void _0024xlA()
	{
		foreach (XiyouRelicInfo item in _0024tr)
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = item._0024XNb();
			switch (configDataXiyouRelicsInfo.FuncType)
			{
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GetCardAfterBattleStart:
			{
				for (int num = configDataXiyouRelicsInfo.P2; num > 0; num--)
				{
					_0024rr._0024CxC(_0024IXC(), configDataXiyouRelicsInfo.P1, SouShenCardSrcType.Relic);
				}
				break;
			}
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GoodLuckCharmByHp:
				_0024rr._0024mxC(new List<int> { configDataXiyouRelicsInfo.P2 }, _0024Rr, null, null);
				break;
			}
		}
	}

	public void _0024XlA()
	{
		_0024DmA();
	}

	public BattleSouShenCard _0024ylA(int p1)
	{
		foreach (BattleSouShenCard item in _0024mr)
		{
			if (item._0024imA() == p1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024YlA(int p1)
	{
		foreach (BattleSouShenCard item in _0024Mr)
		{
			if (item._0024imA() == p1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024zlA(int p1)
	{
		BattleSouShenCard battleSouShenCard = _0024ZlA(p1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		battleSouShenCard = _0024aLA(p1);
		if (battleSouShenCard != null)
		{
			if (_0024Mr.Count > 0)
			{
				int index = _0024Mr.Count - 1;
				BattleSouShenCard item = _0024Mr.get_Item(index);
				_0024Mr.RemoveAt(index);
				_0024mr.Add(item);
			}
			_0024mr.Remove(battleSouShenCard);
			_0024Mr.Add(battleSouShenCard);
			DebugUtility._0024VDb("EnsureCardInHandByCardId, cardId:{0}, instanceId:{1} controllerId={2}", battleSouShenCard._0024hmA(), battleSouShenCard._0024imA(), _0024Rr);
			return battleSouShenCard;
		}
		return null;
	}

	private BattleSouShenCard _0024ZlA(int p1)
	{
		foreach (BattleSouShenCard item in _0024Mr)
		{
			if (item._0024hmA() == p1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024aLA(int p1)
	{
		foreach (BattleSouShenCard item in _0024mr)
		{
			if (item._0024hmA() == p1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024ALA(int p1)
	{
		foreach (BattleSouShenCard item in _0024nr)
		{
			if (item._0024imA() == p1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024bLA(int p1)
	{
		foreach (BattleSouShenCard item in _0024Nr)
		{
			if (item._0024imA() == p1)
			{
				return item;
			}
		}
		return null;
	}

	public BattleSouShenCard _0024BLA(int p1)
	{
		foreach (BattleSouShenCard item in _0024or)
		{
			if (item._0024imA() == p1)
			{
				return item;
			}
		}
		return null;
	}

	public void _0024cLA(BattleSouShenCard p1)
	{
		if (p1 != null)
		{
			_0024or.Remove(p1);
			DebugUtility._0024VDb("RemoveCardFromBattlefield cardId:{0}, instanceId:{1} control={2}", p1._0024hmA(), p1._0024imA(), _0024Rr);
		}
	}

	public List<BattleSouShenCard> _0024eXC()
	{
		return _0024Mr;
	}

	public List<BattleSouShenCard> _0024CLA()
	{
		List<BattleSouShenCard> list = new List<BattleSouShenCard>(_0024Mr);
		foreach (BattleSouShenCard item in list)
		{
			_0024PlA(item);
		}
		return list;
	}

	public BattleSouShenCard _0024dLA(int p1)
	{
		if (_0024Mr.Count == 0)
		{
			return null;
		}
		BattleSouShenCard battleSouShenCard = _0024ZlA(p1);
		if (battleSouShenCard != null)
		{
			return battleSouShenCard;
		}
		ConfigDataSouShenCardInfo cardConf = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		if (cardConf == null)
		{
			return null;
		}
		List<BattleSouShenCard> list = new List<BattleSouShenCard>(_0024Mr);
		list.Sort((BattleSouShenCard p2, BattleSouShenCard p3) =>
		{
			int num = _0024DLA(cardConf, p2);
			return _0024DLA(cardConf, p3) - num;
		});
		return list.get_Item(0);
	}

	private int _0024DLA(ConfigDataSouShenCardInfo p1, BattleSouShenCard p2)
	{
		int num = 0;
		if (p1.CardType == p2._0024ImA())
		{
			num++;
		}
		if (p1.InitCost == p2._0024lmA())
		{
			num += 2;
		}
		return num;
	}

	public void _0024eLA(BattleSouShenCard p1, BattleSouShenCard p2)
	{
		if (p1 != null)
		{
			_0024Mr.Remove(p1);
			_0024mr.Add(p1);
		}
		if (p2 != null)
		{
			_0024Mr.Add(p2);
			_0024mr.Remove(p2);
		}
	}

	public BattleSouShenCard _0024ELA()
	{
		if (_0024Mr.Count == 0)
		{
			return null;
		}
		int num = 0;
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		foreach (BattleSouShenCard item in _0024Mr)
		{
			int num2 = _0024gLA(item);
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
		int index = _0024rr._0024lxC(list.Count);
		BattleSouShenCard battleSouShenCard = list.get_Item(index);
		_0024plA(battleSouShenCard._0024imA());
		return battleSouShenCard;
	}

	private void _0024fLA()
	{
		Fix64 p = new Fix64(_0024rr._0024IxC(_0024IXC()));
		_0024qr._0024tmA(NumericalId.NumericalId_ManaPointMax, p);
		_0024qr._0024tmA(NumericalId.NumericalId_CurrManaPoint, p);
		Fix64 p2 = new Fix64(_0024rr._0024jxC(_0024IXC()));
		_0024qr._0024tmA(NumericalId.NumericalId_DrawCardNum, p2);
		Fix64 p3 = new Fix64(ConfigDataSouShenCardGameRuleInfo.Instance.HandCardMaxCount);
		_0024qr._0024tmA(NumericalId.NumericalId_HandCardMax, p3);
		_0024FLA(this);
	}

	public void _0024FLA(INumericalFixAgent<SouShenBufBase> p1)
	{
		_0024Qr._0024YmA(p1);
	}

	public int _0024gLA(BattleSouShenCard p1)
	{
		Fix64 p2 = p1._0024LmA();
		NumericalCalcParam numericalCalcParam = new NumericalCalcParam(1, 1);
		numericalCalcParam._0024bMA(0, (int)_0024IXC());
		numericalCalcParam._0024aMA(0, p1);
		_0024Qr._0024ByC(NumericalId.NumericalId_CardCost, p2, out p2, numericalCalcParam);
		return (int)(long)p2;
	}

	public int _0024GLA()
	{
		return (int)(long)_0024qr._0024umA(NumericalId.NumericalId_ManaPointMax);
	}

	public void _0024EXC(int p1)
	{
		int num = _0024GLA();
		int num2 = _0024LLA();
		if (num < num2)
		{
			if (num + p1 > num2)
			{
				p1 = num2 - num;
			}
			_0024qr._0024UmA(NumericalId.NumericalId_ManaPointMax, NumericalALG.NumericalALG_Add, new Fix64(p1));
			_0024kLA();
		}
	}

	public void _0024hLA(int p1)
	{
		_0024qr._0024UmA(NumericalId.NumericalId_ManaPointMax, NumericalALG.NumericalALG_Set, new Fix64(p1));
		_0024kLA();
	}

	public int _0024HLA()
	{
		return (int)(long)_0024qr._0024umA(NumericalId.NumericalId_CurrManaPoint);
	}

	public void _0024iLA(int p1)
	{
		_0024qr._0024UmA(NumericalId.NumericalId_CurrManaPoint, NumericalALG.NumericalALG_Add, new Fix64(p1));
		_0024kLA();
	}

	public void _0024ILA(int p1)
	{
		_0024qr._0024UmA(NumericalId.NumericalId_CurrManaPoint, NumericalALG.NumericalALG_Set, new Fix64(p1));
		_0024kLA();
	}

	public void _0024jLA(int p1)
	{
		_0024qr._0024UmA(NumericalId.NumericalId_HandCardMax, NumericalALG.NumericalALG_Set, new Fix64(p1));
	}

	public void _0024JLA(int p1)
	{
		_0024qr._0024UmA(NumericalId.NumericalId_DrawCardNum, NumericalALG.NumericalALG_Add, new Fix64(p1));
	}

	private void _0024kLA()
	{
		_0024sr._0024cbb(_0024IXC(), _0024HLA(), _0024GLA());
		_0024sr._0024hAb();
	}

	public int _0024KLA()
	{
		return (int)(long)_0024qr._0024umA(NumericalId.NumericalId_HandCardMax);
	}

	public int _0024lLA()
	{
		return (int)(long)_0024qr._0024umA(NumericalId.NumericalId_DrawCardNum);
	}

	private int _0024LLA()
	{
		return ConfigDataSouShenCardGameRuleInfo.Instance.MaxCost;
	}

	public List<SouShenBufBase> _0024fXC()
	{
		if (_0024Pr.Count > 0 || _0024pr.Count > 0)
		{
			List<SouShenBufBase> list = new List<SouShenBufBase>(_0024Or);
			foreach (SouShenBufBase item in _0024Pr)
			{
				list.Remove(item);
			}
			_0024Pr.Clear();
			foreach (SouShenBufBase item2 in _0024pr)
			{
				list.Add(item2);
			}
			_0024pr.Clear();
			_0024Or = list;
		}
		return _0024Or;
	}

	public IBattleCompProcessQueue _0024FXC()
	{
		return _0024sr;
	}

	private bool _0024gXC()
	{
		return _0024rr._0024DXC();
	}

	bool ISouShenBufEnv._0024byC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gXC
		return this._0024gXC();
	}

	public SouShenBufBase _0024GXC(int p1, ISouShenBufOwner p2 = null)
	{
		if (ConfigDataLoader.Instance.GetConfigDataSouShenBufInfo(p1).IsUnique > 0 && _0024oLA(p1) != null)
		{
			return null;
		}
		SouShenBufBase souShenBufBase = SouShenBufFactory._0024KkA(p1, this, p2);
		_0024nLA(souShenBufBase);
		souShenBufBase._0024WwC();
		DebugUtility._0024VDb("BattlePlayerCardGroup attach buf. controllerId:{0} bufId:{1}", _0024IXC(), p1);
		return souShenBufBase;
	}

	public void _0024mLA(SouShenBufBase p1)
	{
		_0024NLA(p1);
		p1._0024xwC();
		DebugUtility._0024VDb("BattlePlayerCardGroup detach buf. controllerId:{0} bufId:{1}", _0024IXC(), p1._0024bkA());
	}

	public void _0024MLA(ISouShenBufOwner p1, int p2)
	{
		foreach (SouShenBufBase item in _0024fXC())
		{
			if (item._0024ckA() == p1 && item._0024bkA() == p2)
			{
				_0024mLA(item);
			}
		}
	}

	private void _0024nLA(SouShenBufBase p1)
	{
		_0024pr.Add(p1);
	}

	private void _0024NLA(SouShenBufBase p1)
	{
		_0024Pr.Add(p1);
	}

	public SouShenBufBase _0024oLA(int p1)
	{
		foreach (SouShenBufBase item in _0024Or)
		{
			if (item._0024bkA() == p1)
			{
				return item;
			}
		}
		foreach (SouShenBufBase item2 in _0024pr)
		{
			if (item2._0024bkA() == p1)
			{
				return item2;
			}
		}
		return null;
	}

	public void _0024lVC(BattleEvent p1)
	{
		switch (p1._0024bzA())
		{
		case BattleEventType.BattleEventType_OnActorOnLeaveBattle:
			_0024YLA(((BattleEventOnActorLeaveBattle)p1).Actor);
			break;
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = (BattleEventOnActorDie)p1;
			_0024ZLA(battleEventOnActorDie.DeadActor, battleEventOnActorDie.DamageSourceInfo);
			_0024YLA(battleEventOnActorDie.DeadActor);
			break;
		}
		case BattleEventType.BattleEventType_SouShen_OnControllerEnd:
			if (((BattleEventOnSouShenControllerEnd)p1).ControllerId == _0024Rr)
			{
				_0024UlA(SouShenTag.SouShenTag_Temp);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
			_0024amA(p1);
			break;
		}
		_0024OLA(p1);
		_0024sr._0024REC();
	}

	public void _0024OLA(BattleEvent p1)
	{
		try
		{
			List<SouShenBufBase> list = _0024fXC();
			if (list.Count == 0)
			{
				return;
			}
			foreach (SouShenBufBase item in new List<SouShenBufBase>(list))
			{
				if (item._0024ekA() && item._0024BkA().TriggerConds.Count > 0)
				{
					foreach (int triggerCond in item._0024BkA().TriggerConds)
					{
						if (_0024pLA(p1, triggerCond, item))
						{
							item._0024EkA(p1);
							break;
						}
					}
				}
				if (item._0024dkA())
				{
					continue;
				}
				if (item._0024fkA())
				{
					_0024mLA(item);
					continue;
				}
				foreach (int detachCond in item._0024BkA().DetachConds)
				{
					if (_0024pLA(p1, detachCond, item))
					{
						_0024mLA(item);
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024VDb("TryTriggerBuf error, exception={0}", ex);
			throw;
		}
	}

	private bool _0024pLA(BattleEvent p1, int p2, SouShenBufBase p3)
	{
		if (p2 == 0)
		{
			return true;
		}
		ConfigDataSouShenTriggerCondInfo configDataSouShenTriggerCondInfo = ConfigDataLoader.Instance.GetConfigDataSouShenTriggerCondInfo(p2);
		return configDataSouShenTriggerCondInfo.TriggerStage switch
		{
			SouShenTriggerStage.SouShenTriggerStage_TurnStart => _0024PLA(p1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_TurnEnd => _0024qLA(p1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_AfterPlayCard => _0024QLA(p1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_TurnCycleStart => p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnStart, 
			SouShenTriggerStage.SouShenTriggerStage_TurnCycleEnd => p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnEnd, 
			SouShenTriggerStage.SouShenTriggerStage_AfterHeal => _0024rLA(p1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_AfterCastSkill => _0024RLA(p1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_OnActorDie => _0024sLA(p1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_All => true, 
			SouShenTriggerStage.SouShenTriggerStage_PlayLastHandCard => _0024SLA(p1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_DrawCardFromLibs => _0024tLA(p1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_SaveTheBestForLast => _0024TLA(p1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_GetHandCard => _0024uLA(p1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_Milling => _0024ULA(p1, configDataSouShenTriggerCondInfo), 
			SouShenTriggerStage.SouShenTriggerStage_AfterPlaySelfCard => _0024vLA(p1, configDataSouShenTriggerCondInfo, p3), 
			SouShenTriggerStage.SouShenTriggerStage_BeAttacked => _0024VLA(p1, configDataSouShenTriggerCondInfo, p3), 
			SouShenTriggerStage.SouShenTriggerStage_MonsterRefinerBeAttacked => _0024wLA(p1, configDataSouShenTriggerCondInfo, p3), 
			SouShenTriggerStage.SouShenTriggerStage_BufOwnerDead => _0024WLA(p1, configDataSouShenTriggerCondInfo, p3), 
			_ => false, 
		};
	}

	private bool _0024PLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2)
	{
		if (!(p1 is BattleEventOnBattleCampStart battleEventOnBattleCampStart))
		{
			return false;
		}
		if (!_0024yLA(battleEventOnBattleCampStart.Camp, p2.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024qLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2)
	{
		if (!(p1 is BattleEventOnSouShenControllerEnd battleEventOnSouShenControllerEnd))
		{
			return false;
		}
		if (!_0024XLA(battleEventOnSouShenControllerEnd.ControllerId, p2.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024QLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2)
	{
		if (!(p1 is BattleEventAfterPlayCard battleEventAfterPlayCard))
		{
			return false;
		}
		if (!_0024XLA(battleEventAfterPlayCard.ControllerId, p2.P1))
		{
			return false;
		}
		BattleSouShenCard card = battleEventAfterPlayCard.Card;
		int cost = battleEventAfterPlayCard.Cost;
		if (p2.P2 != 0 && card._0024HmA().CardType != (SouShenCardType)p2.P2)
		{
			return false;
		}
		if (p2.P3 != 0)
		{
			int p3 = p2.P3;
			int p4 = p2.P4;
			if (p3 == 1 && cost < p4)
			{
				return false;
			}
			if (p3 == 2 && cost <= p4)
			{
				return false;
			}
			if (p3 == 3 && cost > p4)
			{
				return false;
			}
			if (p3 == 4 && cost >= p4)
			{
				return false;
			}
			if (p3 == 5 && cost != p4)
			{
				return false;
			}
		}
		if (p2.P5 != 0 && !card._0024jmA((SouShenTag)p2.P5))
		{
			return false;
		}
		return true;
	}

	private bool _0024rLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2)
	{
		if (!(p1 is BattleEventOnActorOnHeal { Actor: var actor }))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024XLA(actor._0024sKC(), p2.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024RLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2)
	{
		if (!(p1 is BattleEventOnActorUseSkill { Actor: var actor } battleEventOnActorUseSkill))
		{
			return false;
		}
		if (actor == null)
		{
			return false;
		}
		if (!_0024XLA(actor._0024sKC(), p2.P1))
		{
			return false;
		}
		if (p2.P2 != 0)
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
			if (!configDataSkillGroupSet.SkillGroupList.ContainsForSkillGroup((SkillGroup)p2.P2))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024sLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2)
	{
		if (p1._0024bzA() != BattleEventType.BattleEventType_OnActorDie)
		{
			return false;
		}
		if (!(p1 is BattleEventOnActorDie battleEventOnActorDie))
		{
			return false;
		}
		return _0024XLA(battleEventOnActorDie.DeadActor._0024sKC(), p2.P1);
	}

	private bool _0024SLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2)
	{
		if (!(p1 is BattleEventOnPlayLastHandCard { Card: not null }))
		{
			return false;
		}
		return true;
	}

	private bool _0024tLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2)
	{
		if (!(p1 is BattleEventOnDrawCardFromLibs battleEventOnDrawCardFromLibs))
		{
			return false;
		}
		if (p2.P1 == battleEventOnDrawCardFromLibs.LibCardNum)
		{
			return true;
		}
		return false;
	}

	private bool _0024TLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2)
	{
		if (!(p1 is BattleEventOnSaveTheBestForLast))
		{
			return false;
		}
		return true;
	}

	private bool _0024uLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2)
	{
		if (p1._0024bzA() != BattleEventType.BattleEventType_SouShen_GetHandCard)
		{
			return false;
		}
		if (!(p1 is BattleEventGetHandCard battleEventGetHandCard))
		{
			return false;
		}
		if (p2.P1 != 0)
		{
			if (battleEventGetHandCard.Card != null)
			{
				return battleEventGetHandCard.Card._0024hmA() == p2.P1;
			}
			return false;
		}
		return true;
	}

	private bool _0024ULA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2)
	{
		if (!(p1 is BattleEventOnSouShenMilling battleEventOnSouShenMilling))
		{
			return false;
		}
		if (!_0024XLA(battleEventOnSouShenMilling.ControllerId, p2.P1))
		{
			return false;
		}
		return true;
	}

	private bool _0024vLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2, SouShenBufBase p3)
	{
		if (!(p1 is BattleEventAfterPlayCard { Card: var card }))
		{
			return false;
		}
		return p3._0024ckA() == card;
	}

	private bool _0024VLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2, SouShenBufBase p3)
	{
		if (!(p1 is BattleEventOnActorOnHit battleEventOnActorOnHit))
		{
			return false;
		}
		if (!(p3._0024ckA() is BattleSouShenCard battleSouShenCard))
		{
			return false;
		}
		BattleActorBase battleActorBase = battleSouShenCard._0024nmA();
		if (battleActorBase == null)
		{
			return false;
		}
		return battleEventOnActorOnHit.Actor == battleActorBase;
	}

	private bool _0024wLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2, SouShenBufBase p3)
	{
		if (!(p1 is BattleEventOnActorOnHit battleEventOnActorOnHit))
		{
			return false;
		}
		ISouShenBufEnv souShenBufEnv = p3._0024CkA();
		if (souShenBufEnv == null)
		{
			return false;
		}
		ControllerId controllerId = souShenBufEnv._0024IXC();
		if (!(battleEventOnActorOnHit.Actor is BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner))
		{
			return false;
		}
		ControllerId controllerId2 = battleActorSouShenMonsterRefiner._0024sKC();
		if (p2.P1 == 1)
		{
			return controllerId2 == controllerId;
		}
		if (p2.P1 == 2)
		{
			return controllerId2 != controllerId;
		}
		return true;
	}

	private bool _0024WLA(BattleEvent p1, ConfigDataSouShenTriggerCondInfo p2, SouShenBufBase p3)
	{
		if (!(p1 is BattleEventOnActorDie { DeadActor: var deadActor }))
		{
			return false;
		}
		if (!(p3._0024ckA() is BattleSouShenCard battleSouShenCard))
		{
			return false;
		}
		BattleActorBase battleActorBase = battleSouShenCard._0024nmA();
		if (battleActorBase == null)
		{
			return false;
		}
		return deadActor == battleActorBase;
	}

	public static IEnumerable<BattleSouShenCard> _0024xLA(IEnumerable<BattleSouShenCard> p1, int p2, Func<int, int> p3, Predicate<BattleSouShenCard> p4 = null)
	{
		List<BattleSouShenCard> list = new List<BattleSouShenCard>();
		foreach (BattleSouShenCard item in p1)
		{
			if (p4 == null || p4(item))
			{
				list.Add(item);
			}
		}
		if (p2 == 0)
		{
			foreach (BattleSouShenCard item2 in list)
			{
				yield return item2;
			}
			yield break;
		}
		while (list.Count > 0 && p2 > 0)
		{
			int index = p3(list.Count);
			yield return list.get_Item(index);
			p2--;
		}
	}

	private bool _0024XLA(ControllerId p1, int p2)
	{
		return p2 switch
		{
			1 => p1 == _0024Rr, 
			2 => p1 != _0024Rr, 
			_ => true, 
		};
	}

	private bool _0024yLA(BattleCamp p1, int p2)
	{
		BattleCamp battleCamp = ControllerIdHelper._0024IEb(_0024Rr);
		return p2 switch
		{
			1 => battleCamp == p1, 
			2 => battleCamp != p1, 
			_ => true, 
		};
	}

	private void _0024YLA(BattleActorBase p1)
	{
		if (!(p1 is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024hHA();
		if (battleSouShenCard == null)
		{
			return;
		}
		foreach (SouShenBufBase item in _0024fXC())
		{
			if (item._0024ckA() == battleSouShenCard)
			{
				_0024NLA(item);
			}
		}
	}

	public void _0024zLA(BattleActorBase p1)
	{
		if (!(p1 is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024hHA();
		if (battleSouShenCard == null)
		{
			return;
		}
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(battleSouShenCard._0024hmA());
		if (configDataSouShenMonsterCardInfo.TalentId.Count <= 0)
		{
			return;
		}
		foreach (int item in configDataSouShenMonsterCardInfo.TalentId)
		{
			_0024GXC(item, battleSouShenCard);
		}
	}

	private void _0024ZLA(BattleActorChar p1, DamageSourceInfo p2)
	{
		if (!(p1 is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
		{
			return;
		}
		BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024hHA();
		if (battleSouShenCard == null)
		{
			return;
		}
		SouShenCardStat souShenCardStat = _0024rr._0024NxC(battleSouShenCard._0024imA());
		if (souShenCardStat == null)
		{
			return;
		}
		souShenCardStat.KilledTurn = _0024rr._0024fxC();
		souShenCardStat.KillSourceInfo = p2;
		foreach (SouShenBufBase item in _0024fXC())
		{
			if (item._0024ckA() == battleSouShenCard && item._0024gkA())
			{
				item._0024EkA(null);
			}
		}
	}

	private void _0024amA(BattleEvent p1)
	{
		if (!(p1 is BattleEventOnActorOnHit { DamageInfo: { } damageInfo }))
		{
			return;
		}
		BattleActorChar battleActorChar = damageInfo.m_destActor as BattleActorChar;
		if (battleActorChar._0024sKC() == _0024Rr && battleActorChar is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase)
		{
			BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024hHA();
			if (battleSouShenCard != null)
			{
				_0024rr._0024NxC(battleSouShenCard._0024imA())?.BeHitDamageInfoList.Add(new SouShenCardDamageInfo
				{
					Turn = _0024rr._0024fxC(),
					Damage = damageInfo.m_damage
				});
			}
		}
	}

	public bool _0024hXC(int p1)
	{
		foreach (BattleSouShenCard item in _0024eXC())
		{
			if (item._0024hmA() == p1)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024HXC(int p1)
	{
		int num = 0;
		foreach (BattleSouShenCard item in _0024eXC())
		{
			if (item._0024hmA() == p1)
			{
				num++;
			}
		}
		return num;
	}

	public Dictionary<int, int> _0024AmA()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (BattleSouShenCard item in _0024eXC())
		{
			if (dictionary.ContainsKey(item._0024hmA()))
			{
				dictionary.get_Item(item._0024hmA())++;
			}
			else
			{
				dictionary.set_Item(item._0024hmA(), 1);
			}
		}
		return dictionary;
	}

	public BattleType _0024iXC()
	{
		return _0024rr._0024FxC();
	}

	public ControllerId _0024IXC()
	{
		return _0024Rr;
	}

	public void _0024jXC(Func<ControllerId, BattleSouShenCard, bool> p1)
	{
		_0024rr._0024gxC(p1);
	}

	public void _0024JXC(Func<ControllerId, BattleSouShenCard, bool> p1)
	{
		_0024rr._0024GxC(p1);
	}

	public void _0024kXC(int p1, BattleSouShenCard p2)
	{
		_0024rr._0024nxC(_0024IXC(), p1, null, p2);
	}

	public void _0024KXC(IEnumerable<int> p1, BattleSouShenCard p2)
	{
		_0024rr._0024mxC(p1, _0024IXC(), null, p2);
	}

	public PlayCardLock _0024lXC()
	{
		return _0024rr._0024HxC();
	}

	public IEnumerable<BattleSouShenCard> _0024LXC(DrawCardLocation p1, int p2, bool p3 = true, Predicate<BattleSouShenCard> p4 = null, bool p5 = true)
	{
		return _0024rr._0024cxC(_0024IXC(), p1, p2, p3, p4, p5);
	}

	public List<BattleSouShenCard> _0024mXC(int p1, Predicate<ConfigDataSouShenCardInfo> p2)
	{
		return _0024rr._0024KxC(p1, p2);
	}

	public void _0024MXC(BattleSouShenCard p1, SouShenCardSrcType p2, bool p3 = true)
	{
		_0024rr._0024dxC(_0024IXC(), p1, p2, -1, p3);
	}

	public IEnumerable<SouShenBufBase> _0024nXC()
	{
		return _0024fXC();
	}

	public List<BattleSouShenCard> _0024bmA()
	{
		List<BattleSouShenCard> list = _0024eXC();
		if (list.Count == 0)
		{
			return list;
		}
		list = new List<BattleSouShenCard>(list);
		list.Sort((BattleSouShenCard p1, BattleSouShenCard p2) =>
		{
			int num = _0024gLA(p1);
			int num2 = _0024gLA(p2);
			if (num != num2)
			{
				return num - num2;
			}
			int num3 = (int)p1._0024ImA();
			int num4 = (int)p2._0024ImA();
			return (num3 != num4) ? (num3 - num4) : 0;
		});
		return list;
	}

	private int _0024BmA(BattleSouShenCard p1, BattleSouShenCard p2)
	{
		int num = _0024gLA(p1);
		int num2 = _0024gLA(p2);
		if (num != num2)
		{
			return num - num2;
		}
		int num3 = (int)p1._0024ImA();
		int num4 = (int)p2._0024ImA();
		if (num3 != num4)
		{
			return num3 - num4;
		}
		return 0;
	}

	public void _0024cmA(List<XiyouRelicInfo> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return;
		}
		_0024tr = p1;
		foreach (XiyouRelicInfo item in _0024tr)
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = item._0024XNb();
			switch (configDataXiyouRelicsInfo.FuncType)
			{
			case XiyouRelicsFuncType.XiyouRelicsFuncType_SouShenBuf:
				_0024GXC(configDataXiyouRelicsInfo.P1);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_AttachBufToMonsterRefiner:
				_0024rr._0024ixC(_0024IXC())?._0024AHC(configDataXiyouRelicsInfo.P1, 1, -1, BufSrcType.XiyouRelic, null, null, null, null);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_BufToMonsterRefinerByCoin:
				_0024rr._0024ixC(_0024IXC())?._0024AHC(configDataXiyouRelicsInfo.P2, 1, -1, BufSrcType.XiyouRelic, null, null, null, null);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GrowWithBattleWinAndAttachBufToMonsterRefiner:
			{
				int num = item._0024YNb(0);
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = _0024rr._0024ixC(_0024IXC());
				if (num > 0)
				{
					battleActorSouShenMonsterRefiner?._0024AHC(configDataXiyouRelicsInfo.P1, num, -1, BufSrcType.XiyouRelic, null, null, null, null);
				}
				break;
			}
			case XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectOnBattleStart:
				_0024rr._0024MxC(_0024Rr, configDataXiyouRelicsInfo.P1);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_FixHpMax:
				_0024rr._0024ixC(_0024IXC())?._0024AHC(configDataXiyouRelicsInfo.P2, 1, -1, BufSrcType.XiyouRelic, null, null, null, null);
				break;
			case XiyouRelicsFuncType.XiyouRelicsFuncType_GrowAndFixHpMax:
			{
				int num = item._0024YNb(0);
				BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = _0024rr._0024ixC(_0024IXC());
				if (num > 0)
				{
					battleActorSouShenMonsterRefiner?._0024AHC(configDataXiyouRelicsInfo.P2, num, -1, BufSrcType.XiyouRelic, null, null, null, null);
				}
				break;
			}
			}
		}
	}

	public List<XiyouRelicInfo> _0024CmA()
	{
		return _0024tr;
	}

	private int _0024dmA()
	{
		int num = 0;
		foreach (XiyouRelicInfo item in _0024tr)
		{
			if (item._0024yNb() == XiyouRelicsFuncType.XiyouRelicsFuncType_StashManaPoint)
			{
				num += item._0024YNb(0);
				break;
			}
		}
		return num;
	}

	private void _0024DmA()
	{
		foreach (XiyouRelicInfo item in _0024tr)
		{
			if (item._0024yNb() == XiyouRelicsFuncType.XiyouRelicsFuncType_StashManaPoint)
			{
				item._0024zNb(0, _0024HLA());
				break;
			}
		}
	}
}
