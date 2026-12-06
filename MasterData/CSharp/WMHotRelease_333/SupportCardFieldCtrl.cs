using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SupportCardFieldCtrl : HotBehaviour
{
	public ScrollRect ScrollCtrl;

	public GameObject CardParent;

	public GameObject NoSupportCardTips;

	public Toggle LvToggle;

	public GameObject LvLight;

	public Toggle StartsToggle;

	public GameObject StarsLight;

	public SupportCardFilter SupportFilterPanel;

	public Transform Reversal;

	private List<ArmyType> _needArmyType;

	private List<ArmySoldier> _needArmySolider;

	private Dictionary<SupportCardData, CardGroupSelectedCardItemCtrl> _curShowCardItemDic = new Dictionary<SupportCardData, CardGroupSelectedCardItemCtrl>();

	private List<SupportCardData> _curArmyTypeCardList = new List<SupportCardData>();

	private List<SupportCardData> _curShowCardList = new List<SupportCardData>();

	private ArmyType _curSelectType = ArmyType.Undefined;

	private CardGroupV2Ctrl _cardGroupCtrl;

	private int _curSelectSortNode;

	private SupportCardSort _supportCardSort;

	private SupportCardData _curSupportCardData;

	private int _curTeamCardMaxElite;

	private int _curTeamCardMaxLevel = 1;

	private Dictionary<int, CardBaseModel> _curTeamCardInfoDic;

	private List<int> _fixedCardIds;

	private Dictionary<int, CardBaseModel> _tryCards;

	private ArmyType _lastReqArmyType = ArmyType.Undefined;

	private List<List<string>> _last2GetUidsList = new List<List<string>>();

	private SupportCardData _lastShowCardData;

	private bool _isReversal;

	private List<int> _levelSortCondition = new List<int> { 0, 1, 15, 14 };

	private List<int> _starSortCondition = new List<int> { 1, 0, 15, 14 };

	private void Awake()
	{
		NoSupportCardTips.GetComponent<Text>().text = HotBehaviour.LANG("1567").Replace("\\n", "\n");
	}

	private void OnDisable()
	{
		_curSelectType = ArmyType.Undefined;
	}

	public void Show(Dictionary<int, CardBaseModel> curTeamCardInfoDic, List<int> fixedCardIds, Dictionary<int, CardBaseModel> tryCards, SupportCardData curSupportCardData, List<ArmyType> needArmyType, List<ArmySoldier> needArmySolider, CardGroupV2Ctrl cardGroupCtrl)
	{
		_curTeamCardInfoDic = curTeamCardInfoDic;
		_fixedCardIds = fixedCardIds;
		_tryCards = tryCards;
		_curSupportCardData = curSupportCardData;
		_supportCardSort = new SupportCardSort();
		_cardGroupCtrl = cardGroupCtrl;
		_needArmyType = needArmyType;
		if (needArmyType.Count == 1 && needArmySolider.Count != 1)
		{
			_curSelectType = needArmyType.get_Item(0);
		}
		_needArmySolider = needArmySolider;
		if (_needArmySolider.Count == 0)
		{
			for (int i = 0; i < _needArmyType.Count; i++)
			{
				_needArmySolider.AddRange(CardFieldCtrl.TypeSoldiersDic.get_Item(_needArmyType.get_Item(i)));
			}
		}
		_curTeamCardMaxElite = 0;
		_curTeamCardMaxLevel = 1;
		_last2GetUidsList.Clear();
		GetCurTeamMaxEliteAndLv(curTeamCardInfoDic, tryCards);
		LvToggle.onValueChanged.AddListener(ToggleLvChanged);
		StartsToggle.onValueChanged.AddListener(ToggleStarsChanged);
		ReqSupportCardData(() =>
		{
			_curShowCardList.Clear();
			_curShowCardList.AddRange(_curArmyTypeCardList);
			LvToggle.isOn = true;
			SupportFilterPanel.InitFilterNode(OnFilterCb);
			ShowCard();
		});
	}

	private void GetCurTeamMaxEliteAndLv(Dictionary<int, CardBaseModel> cardInfoDic, Dictionary<int, CardBaseModel> tryCards)
	{
		if (cardInfoDic.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, CardBaseModel> item in cardInfoDic)
		{
			CardBaseModel value = item.Value;
			if (!tryCards.ContainsValue(value) && CheckCardCanEnterBattle(value.ArmyTypes) && CheckCardCanEnterBattleBySolider(value.ArmySoldier) && value.Elite > _curTeamCardMaxElite)
			{
				_curTeamCardMaxElite = value.Elite;
			}
		}
		foreach (KeyValuePair<int, CardBaseModel> item2 in cardInfoDic)
		{
			CardBaseModel value2 = item2.Value;
			if (!tryCards.ContainsValue(value2) && CheckCardCanEnterBattle(value2.ArmyTypes) && CheckCardCanEnterBattleBySolider(value2.ArmySoldier) && value2.Elite >= _curTeamCardMaxElite && value2.Level > _curTeamCardMaxLevel)
			{
				_curTeamCardMaxLevel = value2.Level;
			}
		}
	}

	private bool CheckCardCanEnterBattle(List<ArmyType> types)
	{
		for (int i = 0; i < types.Count; i++)
		{
			if (_needArmyType.Contains(types.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckCardCanEnterBattleBySolider(ArmySoldier type)
	{
		if (_needArmySolider.Count == 0)
		{
			return true;
		}
		if (_needArmySolider.Contains(type))
		{
			return true;
		}
		return false;
	}

	private void ReqSupportCardData(CallBackVoid callBack)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<string> list = new List<string>();
		dictionary.set_Item("exclude_player", (object)list);
		if (_curSelectType != ArmyType.Undefined)
		{
			dictionary.set_Item("army_type", (object)(int)_curSelectType);
		}
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<int, CardBaseModel> item in _curTeamCardInfoDic)
		{
			if (!list2.Contains(item.Key))
			{
				list2.Add(item.Key);
			}
		}
		foreach (int fixedCardId in _fixedCardIds)
		{
			if (!list2.Contains(fixedCardId))
			{
				list2.Add(fixedCardId);
			}
		}
		dictionary.set_Item("exclude_cardId", (object)list2);
		if (_curSupportCardData != null)
		{
			dictionary.set_Item("card_info", (object)1);
			list.Add(_curSupportCardData.Uid);
		}
		if (_lastReqArmyType != _curSelectType)
		{
			_last2GetUidsList.Clear();
			_lastReqArmyType = _curSelectType;
		}
		if (_last2GetUidsList.Count > 2)
		{
			_last2GetUidsList.RemoveAt(0);
		}
		foreach (List<string> last2GetUids in _last2GetUidsList)
		{
			foreach (string item2 in last2GetUids)
			{
				if (!list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		if (_needArmySolider.Count == 1)
		{
			dictionary.set_Item("card_kind", (object)(int)_needArmySolider.get_Item(0));
		}
		RpcClient.inst.RpcWait("main.logic_support_card.select_support_card", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			_curArmyTypeCardList.Clear();
			List<object> list3 = dictionary2.get_Item("result") as List<object>;
			List<string> list4 = new List<string>();
			foreach (object item3 in list3)
			{
				if (item3 != null)
				{
					SupportCardData supportCardData = new SupportCardData();
					if ((_needArmyType.Count <= 1 || CheckCardCanEnterBattle(supportCardData.CardModel.ArmyTypes)) && (_needArmySolider.Count <= 1 || _needArmySolider.Contains(supportCardData.CardModel.ArmySoldier)))
					{
						_curArmyTypeCardList.Add(supportCardData);
						if (!list4.Contains(supportCardData.Uid))
						{
							list4.Add(supportCardData.Uid);
						}
					}
				}
			}
			_last2GetUidsList.Add(list4);
			SortCard();
			if (_curSupportCardData != null && (_curSelectType == ArmyType.Undefined || _curSupportCardData.CardModel.ArmyTypes.Contains(_curSelectType)))
			{
				_curArmyTypeCardList.Insert(0, _curSupportCardData);
			}
			callBack?.Invoke();
		}, (string ex) =>
		{
			Debug.LogError("SupportCardFieldCtrl.ReqSupportCardData error: " + ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void OnFilterSoldier()
	{
		_curShowCardList.Clear();
		for (int i = 0; i < _curArmyTypeCardList.Count; i++)
		{
			CardBaseModel cardModel = _curArmyTypeCardList.get_Item(i).CardModel;
			if (_needArmySolider.Contains(cardModel.ArmySoldier))
			{
				_curShowCardList.Add(_curArmyTypeCardList.get_Item(i));
			}
		}
	}

	private void OnFilterSoldierAndArea(List<DefenceArea> areaList, List<ArmySpecify> specialList, List<ArmySoldier> soldierList)
	{
		_curShowCardList.Clear();
		for (int i = 0; i < _curArmyTypeCardList.Count; i++)
		{
			CardBaseModel cardModel = _curArmyTypeCardList.get_Item(i).CardModel;
			if ((soldierList.Count == 0 || soldierList.Contains(cardModel.ArmySoldier)) && (areaList.Count == 0 || areaList.Contains(cardModel.DefenceArea)) && (specialList.Count == 0 || specialList.Contains(cardModel.ArmySpecify)))
			{
				_curShowCardList.Add(_curArmyTypeCardList.get_Item(i));
			}
		}
	}

	private void ShowCard(bool needShow = true)
	{
		ClearCurShowCard();
		for (int i = 0; i < _curShowCardList.Count; i++)
		{
			ShowCardItem(_curShowCardList.get_Item(i));
		}
		if (_curSupportCardData != null && _curShowCardItemDic.ContainsKey(_curSupportCardData))
		{
			_curShowCardItemDic.get_Item(_curSupportCardData).ShowMask(isShow: true);
			_lastShowCardData = _curSupportCardData;
			if (needShow)
			{
				_cardGroupCtrl.ShowSupportCardInfo(_curSupportCardData, canRemove: true);
			}
		}
		else
		{
			_lastShowCardData = null;
			_cardGroupCtrl.HideSupportCardInfo();
		}
		NoSupportCardTips.SetActive(_curShowCardList.Count == 0);
	}

	private void ShowCardItem(SupportCardData cardData)
	{
		CardGroupSelectedCardItemCtrl selectCardItem = _cardGroupCtrl.GetSelectCardItem();
		selectCardItem.transform.SetParent(CardParent.transform);
		selectCardItem.ShowCardField(cardData, OnClickCard, OnCardLongPress, ScrollCtrl);
		_curShowCardItemDic.Add(cardData, selectCardItem);
	}

	private void OnClickCard(bool isTry, object showCardDataObj)
	{
		SupportCardData showData = (SupportCardData)showCardDataObj;
		if (_lastShowCardData == showData)
		{
			return;
		}
		if (_curSupportCardData == showData)
		{
			foreach (KeyValuePair<SupportCardData, CardGroupSelectedCardItemCtrl> item in _curShowCardItemDic)
			{
				item.Value.ShowMask(item.Key == showData);
			}
			_lastShowCardData = showData;
			_cardGroupCtrl.ShowSupportCardInfo(showData, canRemove: true);
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("otherUid", (object)showData.Uid);
		dictionary.set_Item("areaId", (object)showData.AreaId);
		dictionary.set_Item("cardId", (object)showData.CardModel.CardId);
		dictionary.set_Item("needPlayerData", (object)true);
		RpcClient.inst.RpcWait("main.logic_support_card.get_one_support_card_info", dictionary, (object rst) =>
		{
			foreach (KeyValuePair<SupportCardData, CardGroupSelectedCardItemCtrl> item2 in _curShowCardItemDic)
			{
				item2.Value.ShowMask(item2.Key == showData);
			}
			_lastShowCardData = showData;
		}, (string ex) =>
		{
			Debug.LogError("SupportCardFieldCtrl.OnClickCard error: " + ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void RemoveSupportCard()
	{
		_curShowCardItemDic.get_Item(_lastShowCardData).ShowMask(isShow: false);
		_lastShowCardData = null;
		_curSupportCardData = null;
	}

	private void OnCardLongPress(bool isTry, object cardObj)
	{
		SupportCardData supportCardData = (SupportCardData)cardObj;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("otherUid", (object)supportCardData.Uid);
		dictionary.set_Item("areaId", (object)supportCardData.AreaId);
		dictionary.set_Item("cardId", (object)supportCardData.CardModel.CardId);
		dictionary.set_Item("needPlayerData", (object)false);
		RpcClient.inst.RpcWait("main.logic_support_card.get_one_support_card_info", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			CardBaseModel cardBaseModel = new CardBaseModel();
			cardBaseModel.InitRoleModel(dictionary2.get_Item("cardData") as Dictionary<string, object>);
			_cardGroupCtrl.OnLongPressSupportCard(cardBaseModel);
		}, (string ex) =>
		{
			Debug.LogError("SupportCardFieldCtrl.OnCardLongPress error: " + ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void ClearCurShowCard()
	{
		foreach (KeyValuePair<SupportCardData, CardGroupSelectedCardItemCtrl> item in _curShowCardItemDic)
		{
			item.Value.ShowMask(isShow: false);
			_cardGroupCtrl.HideSelectCardItem(item.Value);
		}
		_curShowCardItemDic.Clear();
	}

	private void OnFilterCb(Dictionary<string, object> dicBack)
	{
		List<DefenceArea> list = dicBack.get_Item("areaList") as List<DefenceArea>;
		List<ArmySpecify> list2 = dicBack.get_Item("specialList") as List<ArmySpecify>;
		List<ArmySoldier> list3 = dicBack.get_Item("soldierList") as List<ArmySoldier>;
		if (list.Count == 0 && list2.Count == 0 && list3.Count == 0)
		{
			SortCard();
			OnFilterSoldier();
			ShowCard(needShow: false);
		}
		else
		{
			SortCard();
			OnFilterSoldierAndArea(list, list2, list3);
			ShowCard(needShow: false);
		}
	}

	private void SortCard()
	{
		List<int> list = new List<int>();
		list.Add(0);
		list.Add(1);
		list.Add(15);
		list.Add(14);
		List<int> list2 = list;
		if (list2.Contains(_curSelectSortNode))
		{
			list2.Remove(_curSelectSortNode);
		}
		list2.Insert(0, _curSelectSortNode);
		_supportCardSort.SortCard(_curArmyTypeCardList, list2);
	}

	public void Refresh(bool needReCalcuTeamMaxEliteAndLv = false)
	{
		if (needReCalcuTeamMaxEliteAndLv)
		{
			_curTeamCardMaxElite = 0;
			_curTeamCardMaxLevel = 1;
			GetCurTeamMaxEliteAndLv(_curTeamCardInfoDic, _tryCards);
		}
		ReqSupportCardData(() =>
		{
			OnFilterSoldier();
			ShowCard();
		});
	}

	public void OnClickReversal()
	{
		_isReversal = !_isReversal;
		if (_isReversal)
		{
			Reversal.localRotation = Quaternion.Euler(new Vector3(0f, 180f, 0f));
		}
		else
		{
			Reversal.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
		}
		if (LvLight.activeSelf)
		{
			ToggleLvChanged(isActive: true);
		}
		else
		{
			ToggleStarsChanged(isActive: true);
		}
	}

	private void ToggleLvChanged(bool isActive)
	{
		LvLight.SetActive(isActive);
		if (isActive)
		{
			_curSelectSortNode = _levelSortCondition.get_Item(0);
			_supportCardSort.SetLvReversal(_isReversal);
			_supportCardSort.SortCard(_curArmyTypeCardList, _levelSortCondition);
			_supportCardSort.SortCard(_curShowCardList, _levelSortCondition);
			ShowCard();
		}
	}

	private void ToggleStarsChanged(bool isActive)
	{
		StarsLight.SetActive(isActive);
		if (isActive)
		{
			_curSelectSortNode = _starSortCondition.get_Item(0);
			_supportCardSort.SetStarsReversal(_isReversal);
			_supportCardSort.SortCard(_curArmyTypeCardList, _starSortCondition);
			_supportCardSort.SortCard(_curShowCardList, _starSortCondition);
			ShowCard();
		}
	}
}
