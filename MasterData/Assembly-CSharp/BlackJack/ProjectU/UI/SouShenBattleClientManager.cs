using System.Collections.Generic;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SouShenBattleClientManager : Singleton<SouShenBattleClientManager>
{
	private Dictionary<ControllerId, List<int>> m_allTeamHandCard;

	private Dictionary<int, BattleSouShenCard> m_cardDic;

	public ControllerId ActiveHandCardControllerId { get; private set; }

	protected override void Init()
	{
		m_cardDic = new Dictionary<int, BattleSouShenCard>();
		m_allTeamHandCard = new Dictionary<ControllerId, List<int>>();
		Singleton<EventManager>.Instance._0024nNb<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnFormationEnd);
		ActiveHandCardControllerId = ControllerId.ControllerId_AttackPlayer0;
	}

	protected override void UnInit()
	{
		m_cardDic = null;
		m_allTeamHandCard = null;
		Singleton<EventManager>.Instance._0024PNb<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnFormationEnd);
		ActiveHandCardControllerId = ControllerId.ControllerId_AttackPlayer0;
	}

	public void AddCardToHand(ControllerId _1, int _1)
	{
		BattleSouShenCard value = BattleStaticVar.mainBattle._0024YQC(_1, _1);
		m_cardDic.set_Item(_1, value);
		if (!m_allTeamHandCard.ContainsKey(_1))
		{
			m_allTeamHandCard.Add(_1, new List<int>());
		}
		if (m_allTeamHandCard.get_Item(_1).Contains(_1))
		{
			Debug.LogError("重复添加卡牌 cardInstanceId:" + _1);
		}
		else
		{
			m_allTeamHandCard.get_Item(_1).Add(_1);
		}
	}

	public void AddCardsToHand(ControllerId _1, List<int> _1)
	{
		foreach (int item in _1)
		{
			AddCardToHand(_1, item);
		}
	}

	public void AddCardsToHand(ControllerId _1, List<BattleSouShenCard> _1)
	{
		foreach (BattleSouShenCard item in _1)
		{
			AddCardToHand(_1, item._0024NLA());
		}
	}

	public void RemoveCardFromHand(ControllerId _1, int _1)
	{
		if (!m_allTeamHandCard.ContainsKey(_1))
		{
			Debug.LogError("移除不存在的卡牌 cardInstanceId:" + _1);
		}
		else if (!m_allTeamHandCard.get_Item(_1).Contains(_1))
		{
			Debug.LogError("移除不存在的卡牌 cardInstanceId:" + _1);
		}
		else
		{
			m_allTeamHandCard.get_Item(_1).Remove(_1);
		}
	}

	public void RemoveCardsFromHand(ControllerId _1, List<int> _1)
	{
		foreach (int item in _1)
		{
			RemoveCardFromHand(_1, item);
		}
	}

	public void RemoveCardsFromHand(ControllerId _1, List<BattleSouShenCard> _1)
	{
		foreach (BattleSouShenCard item in _1)
		{
			RemoveCardFromHand(_1, item._0024NLA());
		}
	}

	public List<int> GetHandCardList(ControllerId _1)
	{
		if (!m_allTeamHandCard.TryGetValue(_1, out var value))
		{
			return new List<int>();
		}
		return value;
	}

	public int IndexOfHandCard(ControllerId _1, int _1)
	{
		return GetHandCardList(_1).IndexOf(_1);
	}

	private void OnFormationEnd(BattleTeamPlayer _1)
	{
	}

	public void InitHandCardData()
	{
		m_cardDic.Clear();
		m_allTeamHandCard.Clear();
		foreach (BattleSouShenCard item in BattleStaticVar.mainBattle._0024XQC(ControllerId.ControllerId_AttackPlayer0))
		{
			AddCardToHand(ControllerId.ControllerId_AttackPlayer0, item._0024NLA());
		}
		foreach (BattleSouShenCard item2 in BattleStaticVar.mainBattle._0024XQC(ControllerId.ControllerId_DefendPlayer0))
		{
			AddCardToHand(ControllerId.ControllerId_DefendPlayer0, item2._0024NLA());
		}
	}

	public void SetActiveHandCardController(ControllerId _1)
	{
		ActiveHandCardControllerId = _1;
	}

	public void BatchReplaceHandCard(ControllerId _1, List<BattleSouShenCard> _1, List<BattleSouShenCard> _1)
	{
		foreach (BattleSouShenCard item in _1)
		{
			RemoveCardFromHand(_1, item._0024NLA());
		}
		foreach (BattleSouShenCard item2 in _1)
		{
			AddCardToHand(_1, item2._0024NLA());
		}
	}
}
