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
		Singleton<EventManager>.Instance._0024Wob<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnFormationEnd);
		ActiveHandCardControllerId = ControllerId.ControllerId_AttackPlayer0;
	}

	protected override void UnInit()
	{
		m_cardDic = null;
		m_allTeamHandCard = null;
		Singleton<EventManager>.Instance._0024zob<BattleTeamPlayer>(EventID.Formation_OnTeamFormationEnd, OnFormationEnd);
		ActiveHandCardControllerId = ControllerId.ControllerId_AttackPlayer0;
	}

	public void AddCardToHand(ControllerId p1, int p2)
	{
		BattleSouShenCard value = BattleStaticVar.mainBattle._0024BWC(p1, p2);
		m_cardDic.set_Item(p2, value);
		if (!m_allTeamHandCard.ContainsKey(p1))
		{
			m_allTeamHandCard.Add(p1, new List<int>());
		}
		if (m_allTeamHandCard.get_Item(p1).Contains(p2))
		{
			Debug.LogError("重复添加卡牌 cardInstanceId:" + p2);
		}
		else
		{
			m_allTeamHandCard.get_Item(p1).Add(p2);
		}
	}

	public void AddCardsToHand(ControllerId p1, List<int> p2)
	{
		foreach (int item in p2)
		{
			AddCardToHand(p1, item);
		}
	}

	public void AddCardsToHand(ControllerId p1, List<BattleSouShenCard> p2)
	{
		foreach (BattleSouShenCard item in p2)
		{
			AddCardToHand(p1, item._0024imA());
		}
	}

	public void RemoveCardFromHand(ControllerId p1, int p2)
	{
		if (!m_allTeamHandCard.ContainsKey(p1))
		{
			Debug.LogError("移除不存在的卡牌 cardInstanceId:" + p2);
		}
		else if (!m_allTeamHandCard.get_Item(p1).Contains(p2))
		{
			Debug.LogError("移除不存在的卡牌 cardInstanceId:" + p2);
		}
		else
		{
			m_allTeamHandCard.get_Item(p1).Remove(p2);
		}
	}

	public void RemoveCardsFromHand(ControllerId p1, List<int> p2)
	{
		foreach (int item in p2)
		{
			RemoveCardFromHand(p1, item);
		}
	}

	public void RemoveCardsFromHand(ControllerId p1, List<BattleSouShenCard> p2)
	{
		foreach (BattleSouShenCard item in p2)
		{
			RemoveCardFromHand(p1, item._0024imA());
		}
	}

	public List<int> GetHandCardList(ControllerId p1)
	{
		if (!m_allTeamHandCard.TryGetValue(p1, out var value))
		{
			return new List<int>();
		}
		return value;
	}

	public int IndexOfHandCard(ControllerId p1, int p2)
	{
		return GetHandCardList(p1).IndexOf(p2);
	}

	private void OnFormationEnd(BattleTeamPlayer p1)
	{
	}

	public void InitHandCardData()
	{
		m_cardDic.Clear();
		m_allTeamHandCard.Clear();
		foreach (BattleSouShenCard item in BattleStaticVar.mainBattle._0024AWC(ControllerId.ControllerId_AttackPlayer0))
		{
			AddCardToHand(ControllerId.ControllerId_AttackPlayer0, item._0024imA());
		}
		foreach (BattleSouShenCard item2 in BattleStaticVar.mainBattle._0024AWC(ControllerId.ControllerId_DefendPlayer0))
		{
			AddCardToHand(ControllerId.ControllerId_DefendPlayer0, item2._0024imA());
		}
	}

	public void SetActiveHandCardController(ControllerId p1)
	{
		ActiveHandCardControllerId = p1;
	}

	public void BatchReplaceHandCard(ControllerId p1, List<BattleSouShenCard> p2, List<BattleSouShenCard> p3)
	{
		foreach (BattleSouShenCard item in p2)
		{
			RemoveCardFromHand(p1, item._0024imA());
		}
		foreach (BattleSouShenCard item2 in p3)
		{
			AddCardToHand(p1, item2._0024imA());
		}
	}
}
