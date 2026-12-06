using System.Collections.Generic;

public class CardGroupModel
{
	public int TeamId;

	public List<int> CardList = new List<int>();

	public static CardGroupModel InitCardGroup(int key, Dictionary<string, object> dicGroup)
	{
		CardGroupModel cardGroupModel = new CardGroupModel();
		cardGroupModel.TeamId = key;
		cardGroupModel.UpdateCardGroupModel(dicGroup);
		return cardGroupModel;
	}

	public static CardGroupModel CreateTempGroup(string[] cardIds)
	{
		CardGroupModel cardGroupModel = new CardGroupModel();
		for (int i = 0; i < cardIds.Length; i++)
		{
			cardGroupModel.CardList.Add(int.Parse(cardIds[i]));
		}
		return cardGroupModel;
	}

	public void UpdateCardGroupModel(Dictionary<string, object> dicGroup)
	{
		CardList.Clear();
		List<object> list = dicGroup.get_Item("cardList") as List<object>;
		for (int i = 0; i < list.Count; i++)
		{
			int result = 0;
			if (!int.TryParse(list.get_Item(i).ToString(), out result))
			{
				result = CardManager.Inst.GetCardByPcid(list.get_Item(i).ToString()).CardId;
			}
			CardList.Add(result);
		}
	}

	public void CheckFixedCardIds(List<int> fixedCardIds)
	{
		for (int i = 0; i < CardList.Count; i++)
		{
			if (!fixedCardIds.Contains(CardList.get_Item(i)) && !CardManager.Inst.GetCardByCardId(CardList.get_Item(i)).IsSelfCard())
			{
				CardList.Clear();
				CardList.AddRange(fixedCardIds);
				return;
			}
		}
		int num = 0;
		int count = fixedCardIds.Count;
		for (int j = 0; j < count; j++)
		{
			if (CardList.Contains(fixedCardIds.get_Item(j)))
			{
				num++;
			}
		}
		if (count > 0)
		{
			if (num != count)
			{
				CardList.Clear();
				CardList.AddRange(fixedCardIds);
			}
			return;
		}
		for (int num2 = CardList.Count - 1; num2 >= 0; num2--)
		{
			if (CardManager.Inst.GetCardByCardId(CardList.get_Item(num2)).Pcid == null)
			{
				CardList.RemoveAt(num2);
			}
		}
	}

	public bool CheckHadCard(int cardId)
	{
		return CardList.Contains(cardId);
	}
}
