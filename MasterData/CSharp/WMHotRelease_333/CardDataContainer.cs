using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class CardDataContainer : ContainerBase
{
	public const string KEY = "refresh_card_data";

	private const string CARD_CHILD_KEY_ADD = "add_card";

	private const string CARD_CHILD_KEY_REFRESH_ONE = "refresh_one";

	private const string CARD_CHILD_KEY_REFRESH_SEVARAL = "refresh_several_card";

	public override string Key
	{
		[CompilerGenerated]
		get
		{
			return "refresh_card_data";
		}
	}

	public event Action<List<object>> OnGetNewCard;

	public event Action<int, object> OnOneCardRefreshed;

	public event Action<List<int>> OnSeveralCardRefreshed;

	public override void RefreshModel(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		if (dictionary.ContainsKey("add_card"))
		{
			List<object> list = new List<object>();
			List<object> list2 = dictionary.get_Item("add_card") as List<object>;
			for (int i = 0; i < list2.Count; i++)
			{
				CardBaseModel cardBaseModel = new CardBaseModel();
				cardBaseModel.InitRoleModel(list2.get_Item(i) as Dictionary<string, object>);
				CardManager.Inst.AddCard(cardBaseModel);
				list.Add(cardBaseModel);
			}
			if (OnGetNewCard != null)
			{
				OnGetNewCard(list);
			}
		}
		if (dictionary.ContainsKey("refresh_one"))
		{
			Dictionary<string, object> dictionary2 = dictionary.get_Item("refresh_one") as Dictionary<string, object>;
			int num = int.Parse(dictionary2.get_Item("card_id").ToString());
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(num);
			CardManager.Inst.UpdateCardModel(cardByCardId, dictionary.get_Item("refresh_one"));
			if (OnOneCardRefreshed != null)
			{
				OnOneCardRefreshed(num, cardByCardId);
			}
		}
		if (dictionary.ContainsKey("refresh_several_card"))
		{
			List<object> list3 = dictionary.get_Item("refresh_several_card") as List<object>;
			List<int> list4 = new List<int>();
			for (int j = 0; j < list3.Count; j++)
			{
				Dictionary<string, object> dictionary3 = list3.get_Item(j) as Dictionary<string, object>;
				int num2 = int.Parse(dictionary3.get_Item("card_id").ToString());
				CardBaseModel cardByCardId2 = CardManager.Inst.GetCardByCardId(num2);
				CardManager.Inst.UpdateCardModel(cardByCardId2, dictionary3);
				list4.Add(num2);
			}
			if (OnSeveralCardRefreshed != null)
			{
				OnSeveralCardRefreshed(list4);
			}
		}
	}
}
