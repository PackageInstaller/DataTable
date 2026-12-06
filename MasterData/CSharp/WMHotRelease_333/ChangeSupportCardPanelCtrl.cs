using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeSupportCardPanelCtrl : HotBehaviour
{
	public Transform CardAnchor;

	public LayoutElement ItemLayoutElement;

	public ChangeOrderingMethodBtnCtrl LevelBtn;

	public ChangeOrderingMethodBtnCtrl StarBtn;

	public ChangeOrderingMethodBtnCtrl GetTimeBtn;

	public ChangeOrderingMethodBtnCtrl ArmySoldierBtn;

	public ScrollRect Scroll;

	private List<CardBaseModel> _allCardList = new List<CardBaseModel>();

	private List<CardBaseModel> _tempSelectedCardList = new List<CardBaseModel>();

	private Dictionary<CardBaseModel, SupportCardItemCtrl> _cardItemsDic;

	private bool _defaultInertia;

	private CallBackobject _onClickConfirmCb;

	public const int MaxSupportCardNum = 3;

	private static int param1;

	private static int param2;

	private Coroutine _resetCoroutine;

	private void Awake()
	{
		_defaultInertia = Scroll.inertia;
	}

	public static ChangeSupportCardPanelCtrl Show(Transform parent, List<CardBaseModel> supportCardList, CallBackobject onClickConfirmCb)
	{
		ChangeSupportCardPanelCtrl changeSupportCardPanelCtrl = LogicUtils.AddChild<ChangeSupportCardPanelCtrl>(parent, "ScenePrefabs/PersonalInfo/ChangeSupportCardPanel.prefab", -1, string.Empty);
		changeSupportCardPanelCtrl.Init(supportCardList, onClickConfirmCb);
		return changeSupportCardPanelCtrl;
	}

	private void Init(List<CardBaseModel> supportCardList, CallBackobject onClickConfirmCb)
	{
		_onClickConfirmCb = onClickConfirmCb;
		_allCardList.Clear();
		_tempSelectedCardList.Clear();
		_cardItemsDic = new Dictionary<CardBaseModel, SupportCardItemCtrl>();
		_tempSelectedCardList.AddRange(supportCardList);
		ItemLayoutElement.minHeight = Scroll.GetComponent<RectTransform>().rect.size.y;
		LevelBtn.Init(OnClickSortByLevel, OnClickSortByLevelDual);
		StarBtn.Init(OnClickSortByStar, OnClickSortByStarDual);
		GetTimeBtn.Init(OnClickSortByGetTime, OnClickSortByGetTimeDual);
		ArmySoldierBtn.Init(OnClickSortByArmySoldier, OnClickSortByArmySoldierDual);
		LevelBtn.BtnToggle.isOn = true;
	}

	private void OnClickSortByLevel(bool isOn)
	{
		if (isOn)
		{
			CheckAndCreateItems();
			SetDescendingParam();
			_allCardList.Sort(SortByLevel);
			RefreshItemsIndex();
		}
	}

	private void OnClickSortByLevelDual()
	{
		SetAscendingParam();
		_allCardList.Sort(SortByLevel);
		RefreshItemsIndex();
	}

	private void OnClickSortByStar(bool isOn)
	{
		if (isOn)
		{
			CheckAndCreateItems();
			SetDescendingParam();
			_allCardList.Sort(SortByStar);
			RefreshItemsIndex();
		}
	}

	private void OnClickSortByStarDual()
	{
		SetAscendingParam();
		_allCardList.Sort(SortByStar);
		RefreshItemsIndex();
	}

	private void OnClickSortByGetTime(bool isOn)
	{
		if (isOn)
		{
			CheckAndCreateItems();
			SetDescendingParam();
			_allCardList.Sort(SortByGetTime);
			RefreshItemsIndex();
		}
	}

	private void OnClickSortByGetTimeDual()
	{
		SetAscendingParam();
		_allCardList.Sort(SortByGetTime);
		RefreshItemsIndex();
	}

	private void OnClickSortByArmySoldier(bool isOn)
	{
		if (isOn)
		{
			CheckAndCreateItems();
			SetDescendingParam();
			_allCardList.Sort(SortByArmySoldier);
			RefreshItemsIndex();
		}
	}

	private void OnClickSortByArmySoldierDual()
	{
		SetAscendingParam();
		_allCardList.Sort(SortByArmySoldier);
		RefreshItemsIndex();
	}

	private void SetAscendingParam()
	{
		param1 = -1;
		param2 = 1;
	}

	public static void SetDescendingParam()
	{
		param1 = 1;
		param2 = -1;
	}

	private int SortByLevel(CardBaseModel a, CardBaseModel b)
	{
		if (a.Elite < b.Elite)
		{
			return param1;
		}
		if (a.Elite > b.Elite)
		{
			return param2;
		}
		if (a.Level < b.Level)
		{
			return param1;
		}
		if (a.Level > b.Level)
		{
			return param2;
		}
		if (a.Stars < b.Stars)
		{
			return param1;
		}
		if (a.Stars > b.Stars)
		{
			return param2;
		}
		if (a.CardId < b.CardId)
		{
			return param1;
		}
		return param2;
	}

	public static int SortByStar(CardBaseModel a, CardBaseModel b)
	{
		if (a.Stars < b.Stars)
		{
			return param1;
		}
		if (a.Stars > b.Stars)
		{
			return param2;
		}
		if (a.Elite < b.Elite)
		{
			return param1;
		}
		if (a.Elite > b.Elite)
		{
			return param2;
		}
		if (a.Level < b.Level)
		{
			return param1;
		}
		if (a.Level > b.Level)
		{
			return param2;
		}
		if (a.CardId < b.CardId)
		{
			return param1;
		}
		return param2;
	}

	private int SortByGetTime(CardBaseModel a, CardBaseModel b)
	{
		if (a.GetTime < b.GetTime)
		{
			return param1;
		}
		if (a.GetTime > b.GetTime)
		{
			return param2;
		}
		if (a.Stars < b.Stars)
		{
			return param1;
		}
		if (a.Stars > b.Stars)
		{
			return param2;
		}
		if (a.Elite < b.Elite)
		{
			return param1;
		}
		if (a.Elite > b.Elite)
		{
			return param2;
		}
		if (a.Level < b.Level)
		{
			return param1;
		}
		if (a.Level > b.Level)
		{
			return param2;
		}
		if (a.CardId < b.CardId)
		{
			return param1;
		}
		return param2;
	}

	private int SortByArmySoldier(CardBaseModel a, CardBaseModel b)
	{
		if (a.ArmySoldier < b.ArmySoldier)
		{
			return param1;
		}
		if (a.ArmySoldier > b.ArmySoldier)
		{
			return param2;
		}
		if (a.Stars < b.Stars)
		{
			return param1;
		}
		if (a.Stars > b.Stars)
		{
			return param2;
		}
		if (a.Elite < b.Elite)
		{
			return param1;
		}
		if (a.Elite > b.Elite)
		{
			return param2;
		}
		if (a.Level < b.Level)
		{
			return param1;
		}
		if (a.Level > b.Level)
		{
			return param2;
		}
		if (a.CardId < b.CardId)
		{
			return param1;
		}
		return param2;
	}

	private void RefreshItemsIndex()
	{
		for (int i = 0; i < _allCardList.Count; i++)
		{
			_cardItemsDic.get_Item(_allCardList.get_Item(i)).transform.SetSiblingIndex(i);
		}
	}

	private IEnumerator ResetContenPos()
	{
		Scroll.inertia = false;
		((RectTransform)CardAnchor).localPosition = Vector2.zero;
		yield return 0;
		Scroll.inertia = _defaultInertia;
	}

	private void CheckAndCreateItems()
	{
		if (_allCardList.Count > 0)
		{
			return;
		}
		foreach (KeyValuePair<int, CardBaseModel> dicCardIdCard in CardManager.Inst.DicCardIdCards)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(dicCardIdCard.Key);
			if (!(readOnlyDictionary.get_Item("is_open") == "0"))
			{
				SupportCardItemCtrl item = SupportCardItemCtrl.GetItem(CardAnchor);
				item.Show(dicCardIdCard.Key, dicCardIdCard.Value.SkinId, dicCardIdCard.Value.Level, dicCardIdCard.Value.Elite, dicCardIdCard.Value.Stars, dicCardIdCard.Value.ArmySoldier, OnClickSelect);
				if (_tempSelectedCardList.Contains(dicCardIdCard.Value))
				{
					item.ChangeSelect(isShow: true);
				}
				_allCardList.Add(dicCardIdCard.Value);
				_cardItemsDic.Add(dicCardIdCard.Value, item);
			}
		}
	}

	private void OnClickSelect(int cardId)
	{
		CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardId);
		if (_tempSelectedCardList.Contains(cardByCardId))
		{
			_cardItemsDic.get_Item(cardByCardId).ChangeSelect(isShow: false);
			_tempSelectedCardList.Remove(cardByCardId);
		}
		else if (_tempSelectedCardList.Count < 3)
		{
			_cardItemsDic.get_Item(cardByCardId).ChangeSelect(isShow: true);
			_tempSelectedCardList.Add(cardByCardId);
		}
	}

	private void OnClickConfirm()
	{
		if (_onClickConfirmCb != null)
		{
			_onClickConfirmCb(_tempSelectedCardList);
		}
		OnClickClose();
	}

	private void OnClickClose()
	{
		HotBehaviour.DestroyImmediate(gameObject);
	}
}
