using System.Collections.Generic;
using UnityEngine;

public class CardManager
{
	private static CardManager _inst;

	private Dictionary<string, CardBaseModel> _dicPcidCards;

	private Dictionary<int, CardBaseModel> _dicCardIdCards = new Dictionary<int, CardBaseModel>();

	private List<object> _myCardsForEditorTest;

	public static CardManager Inst => _inst ?? (_inst = new CardManager());

	public IReadOnlyDictionary<string, CardBaseModel> DicPcidCards => _dicPcidCards;

	public IReadOnlyDictionary<int, CardBaseModel> DicCardIdCards => _dicCardIdCards;

	public void Startup(List<object> myCards)
	{
		_dicPcidCards = new Dictionary<string, CardBaseModel>();
		_dicCardIdCards = new Dictionary<int, CardBaseModel>();
		CardBonusManager.Inst.GetKitAttribute();
		for (int i = 0; i < myCards.Count; i++)
		{
			CardBaseModel cardBaseModel = new CardBaseModel();
			cardBaseModel.InitRoleModel(myCards.get_Item(i) as Dictionary<string, object>);
			AddCard(cardBaseModel);
		}
		if (WMUtilPlatform.IsEditor)
		{
			_myCardsForEditorTest = myCards;
		}
	}

	public void ReStartupInEditorTest()
	{
		if (WMUtilPlatform.IsEditor)
		{
			Startup(_myCardsForEditorTest);
		}
	}

	public void AddCard(CardBaseModel card)
	{
		WMUtils.Assert(!string.IsNullOrEmpty(card.Pcid), "传入的卡牌pcid为空！");
		if (_dicPcidCards.ContainsKey(card.Pcid))
		{
			Debug.LogError("已存在此卡牌，忽略添加，请检查调用代码上下文逻辑是否有误！：" + card.Pcid);
			return;
		}
		_dicPcidCards.set_Item(card.Pcid, card);
		_dicCardIdCards.set_Item(card.CardId, card);
	}

	public CardBaseModel GetCardByPcid(string pcid)
	{
		WMUtils.Assert(!string.IsNullOrEmpty(pcid), "获得卡牌失败，PCID为空！");
		WMUtils.Assert(_dicPcidCards.ContainsKey(pcid), "获得卡牌失败，No pcid: " + pcid);
		return _dicPcidCards.get_Item(pcid);
	}

	public CardBaseModel GetCardByCardId(int cardId, int elite = 0, int lv = 1, bool initNew = false, int skin = -1, CardBaseModel cardModel = null, int activeLv = 0, int activeLv2 = 0, int appendLv = 0, int speciality = 0)
	{
		if (cardModel != null)
		{
			return new CardBaseModel().CopyStaticModel(cardId, elite, lv, skin, cardModel);
		}
		if (initNew)
		{
			return new CardBaseModel().InitStaticModel(cardId, elite, lv, skin, activeLv, activeLv2, appendLv, speciality);
		}
		if (_dicCardIdCards != null && _dicCardIdCards.ContainsKey(cardId))
		{
			return _dicCardIdCards.get_Item(cardId);
		}
		return new CardBaseModel().InitStaticModel(cardId, elite, lv, skin, activeLv, activeLv2, appendLv, speciality);
	}

	public void UpdateCardListModel(object netCardList)
	{
		List<object> list = netCardList as List<object>;
		for (int i = 0; i < list.Count; i++)
		{
			Dictionary<string, object> dictionary = list.get_Item(i) as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				CardBaseModel cardByCardId = GetCardByCardId(int.Parse(item.Key));
				UpdateCardModel(cardByCardId, item.Value);
			}
		}
	}

	public void UpdateCardModel(CardBaseModel card, object netCard)
	{
		card.InitRoleModel(netCard as Dictionary<string, object>);
	}

	public void UpdateCardFitInfo(CardBaseModel card, object netCardFitData)
	{
		card.InitFitInfo(netCardFitData, needRecalcBonus: true);
	}

	public void UpdateCardActiveSkillLevel(CardBaseModel card, object netCard)
	{
		Dictionary<string, object> dictionary = netCard as Dictionary<string, object>;
		Dictionary<string, object> activeSkillLevel = dictionary.get_Item("skill_active_lv") as Dictionary<string, object>;
		card.SetActiveSkillLevel(activeSkillLevel);
	}

	public void UpdateCardAppendSkill(CardBaseModel card, object netCard)
	{
		Dictionary<string, object> dictionary = netCard as Dictionary<string, object>;
	}

	public void UpdateCardSkin(CardBaseModel card, object netCard)
	{
		card.InitRoleModel(netCard as Dictionary<string, object>);
	}

	public void UpdateCardExtraCount(int cardId, int count)
	{
		if (_dicCardIdCards.ContainsKey(cardId))
		{
			_dicCardIdCards.get_Item(cardId).SetExtraGetCouunt(count);
		}
	}

	public void UpdateSpecialitySkillLv(int cardId, object lvInfo)
	{
		if (_dicCardIdCards.ContainsKey(cardId))
		{
			_dicCardIdCards.get_Item(cardId).GetSpecialitySkillLv(lvInfo);
		}
	}

	public void Clear()
	{
		if (_dicPcidCards != null)
		{
			_dicPcidCards.Clear();
		}
		if (_dicCardIdCards != null)
		{
			_dicCardIdCards.Clear();
		}
	}
}
