using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class CardFieldCtrl : HotBehaviour
{
	public ScrollRect ScrollCtrl;

	public GameObject CardParent;

	public CardGroupFilterPanelCtrl FilterPanel;

	public Toggle LvToggle;

	public GameObject LvLight;

	public Toggle StartsToggle;

	public GameObject StarsLight;

	public Transform Reversal;

	private List<ArmyType> _needArmyType;

	private List<ArmySoldier> _needArmySolider;

	private Dictionary<int, CardBaseModel> _allCanUseCard = new Dictionary<int, CardBaseModel>();

	private Dictionary<int, CardGroupSelectedCardItemCtrl> _currentShowCardDic = new Dictionary<int, CardGroupSelectedCardItemCtrl>();

	private List<int> _allCanUseCardIdList = new List<int>();

	private List<int> _cardIdForFilterList = new List<int>();

	private List<int> _currentShowCardIdList = new List<int>();

	private List<int> _teamCardIdList = new List<int>();

	private Dictionary<ArmyType, int> _typeSortWeight = new Dictionary<ArmyType, int>
	{
		{
			ArmyType.Land,
			2
		},
		{
			ArmyType.Air,
			1
		},
		{
			ArmyType.Sea,
			0
		}
	};

	private int _currentTeamId;

	private int _maxCardInTeam = 6;

	private CardGroupV2Ctrl _cardGroupCtrl;

	private List<int> _fixedCardIds = new List<int>();

	private List<int> _fixedCardElite;

	private List<int> _fixedCardLv;

	private static Dictionary<ArmyType, List<ArmySoldier>> _typeSoldiersDic = new Dictionary<ArmyType, List<ArmySoldier>>
	{
		{
			ArmyType.Land,
			new List<ArmySoldier>
			{
				ArmySoldier.LandTanks,
				ArmySoldier.LandCar,
				ArmySoldier.LandSelfGun,
				ArmySoldier.LandAntiAirGun,
				ArmySoldier.RepairVehicle
			}
		},
		{
			ArmyType.Air,
			new List<ArmySoldier>
			{
				ArmySoldier.AirFighter,
				ArmySoldier.AirAttacker,
				ArmySoldier.AirBomber,
				ArmySoldier.AirTransport
			}
		}
	};

	private Dictionary<int, CardBaseModel> _tryCards;

	private Dictionary<int, CardGroupSelectedCardItemCtrl> _tryShowCardDic = new Dictionary<int, CardGroupSelectedCardItemCtrl>();

	private List<int> _useTryCards = new List<int>();

	private MapData _mapData;

	private List<ArmySoldier> _filterSoldiers = new List<ArmySoldier>();

	private List<ArmySpecify> _filterArmySpecify = new List<ArmySpecify>
	{
		ArmySpecify.Light,
		ArmySpecify.Medium,
		ArmySpecify.Heavy
	};

	private List<DefenceArea> _filterDefenceArea = new List<DefenceArea>
	{
		DefenceArea.XiBoLiYa,
		DefenceArea.YaMeiNiJian,
		DefenceArea.PuLuShi,
		DefenceArea.GaoLu,
		DefenceArea.BuLieDian,
		DefenceArea.YaPingLing,
		DefenceArea.FuSang
	};

	private List<int> _tempNeedShowCardOnChangeTeam = new List<int>();

	private List<int> _tempNewTeamCardId = new List<int>();

	private List<int> _nowSelectIndexs = new List<int>();

	private int _selectSortNode;

	private int _currentSelectSortNode;

	private CardSort _cardSort;

	private List<int> _tempSortList = new List<int>();

	private object _rst;

	private bool _isReversal;

	private List<int> _levelSortCondition = new List<int> { 0, 1, 14, 10 };

	private List<int> _starSortCondition = new List<int> { 1, 0, 14, 10 };

	public static Dictionary<ArmyType, List<ArmySoldier>> TypeSoldiersDic
	{
		[CompilerGenerated]
		get
		{
			return _typeSoldiersDic;
		}
	}

	public void InitShowCardField(List<ArmyType> needArmyType, List<ArmySoldier> needArmySolider, int teamId, IReadOnlyDictionary<string, string> mapInfo, CardGroupV2Ctrl cardGroupCtrl, List<int> fixedCardIds, List<int> fixedCardElite, List<int> fixedCardLv, Dictionary<int, CardBaseModel> tryCards)
	{
		_mapData = new MapData(mapInfo.get_Item("id"));
		_cardSort = new CardSort();
		_currentTeamId = teamId;
		_cardGroupCtrl = cardGroupCtrl;
		_maxCardInTeam = int.Parse(mapInfo.get_Item("limit_count"));
		_needArmyType = needArmyType;
		_needArmySolider = needArmySolider;
		_fixedCardIds = fixedCardIds;
		_fixedCardElite = fixedCardElite;
		_fixedCardLv = fixedCardLv;
		_tryCards = tryCards;
		_filterSoldiers.Clear();
		if (_needArmySolider.Count == 0)
		{
			for (int i = 0; i < _needArmyType.Count; i++)
			{
				_needArmySolider.AddRange(TypeSoldiersDic.get_Item(_needArmyType.get_Item(i)));
			}
		}
		_filterSoldiers.AddRange(_needArmySolider);
		IReadOnlyDictionary<int, CardBaseModel> dicCardIdCards = CardManager.Inst.DicCardIdCards;
		foreach (KeyValuePair<int, CardBaseModel> item in dicCardIdCards)
		{
			CardBaseModel value = item.Value;
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(value.CardId);
			if (!(readOnlyDictionary.get_Item("is_open") == "0") && CheckCardCanEnterBattle(value.ArmyTypes) && CheckCardCanEnterBattleBySolider(value.ArmySoldier) && ((_mapData.type != MapType.MultiRaid && _mapData.type != MapType.MultiRaidHard) || !MultiRaidSceneCtrl.RaidRecordInfo.ContainsKey(_mapData.nodeId) || !MultiRaidSceneCtrl.RaidRecordInfo.get_Item(_mapData.nodeId).Contains(value.CardId)))
			{
				_allCanUseCard.Add(value.CardId, value);
				_allCanUseCardIdList.Add(value.CardId);
			}
		}
		LvToggle.onValueChanged.AddListener(ToggleLvChanged);
		StartsToggle.onValueChanged.AddListener(ToggleStarsChanged);
		LvToggle.isOn = true;
		ShowTryCards();
		CardGroupModel cardGroupModel = CardGroupManager.Inst.DicNormalGroups.get_Item(_currentTeamId);
		OnFilterSoldier();
		FilterPanel.InitFilterNode(_allCanUseCardIdList, _nowSelectIndexs, CardFilterRst);
		ShowInitCards();
	}

	private void ShowTryCards()
	{
		if (_tryCards.Count == 0)
		{
			return;
		}
		_useTryCards.Clear();
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, CardBaseModel> tryCard in _tryCards)
		{
			CardGroupSelectedCardItemCtrl selectCardItem = _cardGroupCtrl.GetSelectCardItem();
			selectCardItem.transform.SetParent(CardParent.transform);
			selectCardItem.ShowCardField(tryCard.Value, OnClickCard, OnCardLongPress, ScrollCtrl);
			selectCardItem.ShowTryTip();
			_tryShowCardDic.Add(tryCard.Value.CardId, selectCardItem);
			List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(_currentTeamId).CardList;
			if (!cardList.Contains(tryCard.Value.CardId))
			{
				selectCardItem.ShowMask(isShow: false);
			}
			else
			{
				selectCardItem.ShowMask(isShow: true);
				_useTryCards.Add(tryCard.Value.CardId);
			}
			list.Add(tryCard.Value.CardId);
		}
		List<int> list2 = new List<int>();
		list2.Add(0);
		list2.Add(1);
		list2.Add(14);
		List<int> conditionId = list2;
		_cardSort.SortCardId(list, conditionId);
		for (int i = 0; i < list.Count; i++)
		{
			_tryShowCardDic.get_Item(list.get_Item(i)).transform.SetAsLastSibling();
		}
	}

	private void ClearUseTryCards()
	{
		foreach (KeyValuePair<int, CardGroupSelectedCardItemCtrl> item in _tryShowCardDic)
		{
			item.Value.ShowMask(isShow: false);
			item.Value.ShowUseMask(isShow: false);
			if (_currentShowCardDic.ContainsKey(item.Key))
			{
				_currentShowCardDic.get_Item(item.Key).ShowUseMask(isShow: false);
			}
		}
		_useTryCards.Clear();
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

	private void ShowInitCards()
	{
		if (_rst != null)
		{
			OnFilterSoldier();
			RefreshSortCard();
			_currentShowCardIdList.Clear();
			_currentShowCardIdList.AddRange(_cardIdForFilterList);
			_tempSortList.Clear();
			_tempSortList.AddRange(_cardIdForFilterList);
		}
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.OnSelectArmyType);
		ShowCard();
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

	private bool CheckCardCanShow(CardBaseModel cardData)
	{
		if (!_filterSoldiers.Contains(cardData.ArmySoldier))
		{
			return false;
		}
		if (!_filterArmySpecify.Contains(cardData.ArmySpecify))
		{
			return false;
		}
		if (!_filterDefenceArea.Contains(cardData.DefenceArea))
		{
			return false;
		}
		return true;
	}

	public void OnTeamRemoveCard(int cardId)
	{
		CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardId);
		if (_useTryCards.Contains(cardId))
		{
			_useTryCards.Remove(cardId);
			_tryShowCardDic.get_Item(cardId).ShowMask(isShow: false);
			if (_currentShowCardDic.ContainsKey(cardId))
			{
				_currentShowCardDic.get_Item(cardId).ShowUseMask(isShow: false);
			}
		}
		else if (_tryShowCardDic.ContainsKey(cardId))
		{
			_tryShowCardDic.get_Item(cardId).ShowUseMask(isShow: false);
		}
		if (_filterSoldiers.Contains(cardByCardId.ArmySoldier))
		{
			InsertCard(cardByCardId);
			ShowCard();
		}
	}

	public void OnChangeTeam(int teamId)
	{
		if (_currentTeamId == teamId)
		{
			return;
		}
		List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(teamId).CardList;
		ClearUseTryCards();
		for (int i = 0; i < cardList.Count; i++)
		{
			int num = cardList.get_Item(i);
			if (_maxCardInTeam < _tempNewTeamCardId.Count)
			{
				continue;
			}
			if (_tryShowCardDic.ContainsKey(num))
			{
				CardGroupSelectedCardItemCtrl cardGroupSelectedCardItemCtrl = _tryShowCardDic.get_Item(num);
				cardGroupSelectedCardItemCtrl.ShowMask(isShow: true);
				_useTryCards.Add(num);
			}
			else
			{
				if (!_currentShowCardDic.ContainsKey(num))
				{
					continue;
				}
				CardGroupSelectedCardItemCtrl cardGroupSelectedCardItemCtrl2 = _currentShowCardDic.get_Item(num);
				cardGroupSelectedCardItemCtrl2.ShowMask(isShow: true);
			}
			_tempNewTeamCardId.Add(num);
		}
		if (_currentTeamId > 0)
		{
			List<int> cardList2 = CardGroupManager.Inst.DicNormalGroups.get_Item(_currentTeamId).CardList;
			for (int j = 0; j < cardList2.Count; j++)
			{
				int num2 = cardList2.get_Item(j);
				if (!cardList.Contains(num2) && _currentShowCardDic.ContainsKey(num2))
				{
					_currentShowCardDic.get_Item(num2).ShowMask(isShow: false);
				}
			}
		}
		_currentTeamId = teamId;
		_tempNeedShowCardOnChangeTeam.Clear();
		_tempNewTeamCardId.Clear();
		ShowCard();
	}

	private void RefreshSortCard()
	{
		List<int> list = new List<int>();
		list.Add(0);
		list.Add(1);
		list.Add(14);
		list.Add(10);
		List<int> list2 = list;
		if (list2.Contains(_currentSelectSortNode))
		{
			list2.Remove(_currentSelectSortNode);
			list2.Insert(0, _currentSelectSortNode);
		}
		list2.Insert(0, _currentSelectSortNode);
		_cardSort.SortCardId(_cardIdForFilterList, list2, _fixedCardIds, _fixedCardElite, _fixedCardLv);
	}

	private void CardFilterRst(object rst)
	{
		_rst = rst;
		Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
		List<int> list = dictionary.get_Item("cardList") as List<int>;
		_nowSelectIndexs.Clear();
		_nowSelectIndexs = dictionary.get_Item("sortIndexList") as List<int>;
		bool flag = bool.Parse(dictionary.get_Item("isChoseType").ToString());
		if (list.Count == 0 && !flag)
		{
			RefreshSortCard();
			_currentShowCardIdList.Clear();
			_currentShowCardIdList.AddRange(_cardIdForFilterList);
			_tempSortList.Clear();
			_tempSortList.AddRange(_cardIdForFilterList);
			ShowCard();
			return;
		}
		for (int i = 0; i < _currentShowCardIdList.Count; i++)
		{
			int key = _currentShowCardIdList.get_Item(i);
			if (_currentShowCardDic.ContainsKey(key))
			{
				CardGroupSelectedCardItemCtrl card = _currentShowCardDic.get_Item(key);
				_cardGroupCtrl.HideSelectCardItem(card);
				_currentShowCardDic.Remove(key);
			}
		}
		_currentShowCardIdList.Clear();
		_currentShowCardIdList.AddRange(list);
		_tempSortList.Clear();
		_tempSortList.AddRange(list);
		ShowCard();
	}

	private void OnFilterSoldier()
	{
		_cardIdForFilterList.Clear();
		for (int i = 0; i < _allCanUseCardIdList.Count; i++)
		{
			int num = _allCanUseCardIdList.get_Item(i);
			CardBaseModel cardBaseModel = _allCanUseCard.get_Item(num);
			if (_needArmySolider.Contains(cardBaseModel.ArmySoldier))
			{
				_cardIdForFilterList.Add(num);
			}
		}
	}

	public void ShowCard()
	{
		ClearCurrentShowCard();
		for (int i = 0; i < CardGroupManager.Inst.DicNormalGroups.get_Item(_currentTeamId).CardList.Count; i++)
		{
			_teamCardIdList.Add(CardGroupManager.Inst.DicNormalGroups.get_Item(_currentTeamId).CardList.get_Item(i));
		}
		if (_maxCardInTeam < _teamCardIdList.Count)
		{
			_teamCardIdList.RemoveRange(_maxCardInTeam, _teamCardIdList.Count - _maxCardInTeam);
		}
		if (_rst == null)
		{
			for (int j = 0; j < _allCanUseCardIdList.Count; j++)
			{
				int num = _allCanUseCardIdList.get_Item(j);
				CardBaseModel cardData = _allCanUseCard.get_Item(num);
				cardData = UseFixedCardDataIfContainsAndBetter(num, cardData, _fixedCardIds, _fixedCardElite, _fixedCardLv);
				if (CheckCardCanShow(cardData))
				{
					InsertCard(cardData);
					_currentShowCardDic.get_Item(cardData.CardId).ShowMask(isShow: false);
				}
			}
		}
		else
		{
			for (int k = 0; k < _tempSortList.Count; k++)
			{
				int key = _tempSortList.get_Item(k);
				CardBaseModel cardBaseModel = _allCanUseCard.get_Item(key);
				if (CheckCardCanShow(cardBaseModel))
				{
					ShowCardItem(cardBaseModel, k);
					_currentShowCardDic.get_Item(cardBaseModel.CardId).ShowMask(isShow: false);
				}
			}
		}
		SortTeam();
	}

	public static CardBaseModel UseFixedCardDataIfContainsAndBetter(int cardId, CardBaseModel cardData, List<int> fixedCardIds, List<int> fixedCardElite, List<int> fixedCardLv)
	{
		if (fixedCardIds != null && fixedCardIds.Contains(cardId))
		{
			int num = fixedCardIds.IndexOf(cardId);
			int num2 = ((num != -1) ? fixedCardElite.get_Item(num) : 0);
			int num3 = ((num == -1) ? 1 : fixedCardLv.get_Item(num));
			if (cardData.Elite < num2 || (cardData.Elite == num2 && cardData.Level < num3))
			{
				return CardManager.Inst.GetCardByCardId(cardId, num2, num3, initNew: true);
			}
			return cardData;
		}
		return cardData;
	}

	private void SortTeam()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < _teamCardIdList.Count; i++)
		{
			if (_currentShowCardIdList.Contains(_teamCardIdList.get_Item(i)))
			{
				list.Add(_teamCardIdList.get_Item(i));
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (!_allCanUseCard.ContainsKey(list.get_Item(j)))
			{
				continue;
			}
			CardBaseModel cardData = _allCanUseCard.get_Item(list.get_Item(j));
			if (!CheckCardCanShow(cardData))
			{
				continue;
			}
			if (_useTryCards.Contains(list.get_Item(j)))
			{
				_tryShowCardDic.get_Item(list.get_Item(j)).ShowMask(isShow: true);
				_currentShowCardDic.get_Item(list.get_Item(j)).ShowUseMask(isShow: true);
				continue;
			}
			_currentShowCardDic.get_Item(list.get_Item(j)).ShowMask(isShow: true);
			if (_tryShowCardDic.ContainsKey(list.get_Item(j)))
			{
				_tryShowCardDic.get_Item(list.get_Item(j)).ShowUseMask(isShow: true);
			}
		}
	}

	private void InsertCard(CardBaseModel cardData)
	{
		if (!_currentShowCardIdList.Contains(cardData.CardId))
		{
			_currentShowCardIdList.Add(cardData.CardId);
			List<int> list = new List<int>();
			list.Add(0);
			list.Add(1);
			list.Add(14);
			list.Add(10);
			List<int> list2 = list;
			if (list2.Contains(_currentSelectSortNode))
			{
				list2.Remove(_currentSelectSortNode);
				list2.Insert(0, _currentSelectSortNode);
			}
			list2.Insert(0, _currentSelectSortNode);
			_cardSort.SortCardId(_currentShowCardIdList, list2, _fixedCardIds, _fixedCardElite, _fixedCardLv);
		}
		ShowCardItem(cardData, _currentShowCardIdList.IndexOf(cardData.CardId));
	}

	private void ShowCardItem(CardBaseModel cardData, int index)
	{
		if (_currentShowCardDic.ContainsKey(cardData.CardId))
		{
			_currentShowCardDic.get_Item(cardData.CardId).ShowMask(isShow: false);
			return;
		}
		CardGroupSelectedCardItemCtrl selectCardItem = _cardGroupCtrl.GetSelectCardItem();
		selectCardItem.transform.SetParent(CardParent.transform);
		selectCardItem.ShowCardField(cardData, OnClickCard, OnCardLongPress, ScrollCtrl);
		selectCardItem.transform.SetSiblingIndex(index + _tryCards.Count);
		_currentShowCardDic.Add(cardData.CardId, selectCardItem);
		List<int> cardList = CardGroupManager.Inst.DicNormalGroups.get_Item(_currentTeamId).CardList;
		if (!cardList.Contains(cardData.CardId))
		{
			selectCardItem.ShowMask(isShow: false);
		}
		else if (_useTryCards.Contains(cardData.CardId))
		{
			selectCardItem.ShowUseMask(isShow: true);
		}
		else
		{
			selectCardItem.ShowMask(isShow: true);
		}
	}

	private void OnCardLongPress(bool isTry, object cardObj)
	{
		int num = int.Parse(cardObj.ToString());
		if (_fixedCardIds.Contains(num))
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key735"));
		}
		else if (isTry)
		{
			_cardGroupCtrl.OnLongPressCard(num, _tryShowCardDic.get_Item(num), isTry);
		}
		else
		{
			_cardGroupCtrl.OnLongPressCard(num, _currentShowCardDic.get_Item(num));
		}
	}

	private void ClearCurrentShowCard()
	{
		for (int i = 0; i < _currentShowCardIdList.Count; i++)
		{
			int key = _currentShowCardIdList.get_Item(i);
			if (_currentShowCardDic.ContainsKey(key))
			{
				CardGroupSelectedCardItemCtrl card = _currentShowCardDic.get_Item(key);
				_cardGroupCtrl.HideSelectCardItem(card);
			}
		}
		_currentShowCardDic.Clear();
		_currentShowCardIdList.Clear();
		for (int j = 0; j < _tempSortList.Count; j++)
		{
			_currentShowCardIdList.Add(_tempSortList.get_Item(j));
		}
		_teamCardIdList.Clear();
	}

	private void OnClickCard(bool isTry, object cardObj)
	{
		int num = int.Parse(cardObj.ToString());
		if (!_cardGroupCtrl.OnSelectCardFromCardField(isTry, num))
		{
			return;
		}
		CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(num);
		CardBaseModel cardByCardId2 = CardManager.Inst.GetCardByCardId(num);
		GameAudioManger.Inst.PlayVoice(num, "20", null, cardByCardId2.SkinId);
		if (isTry && _useTryCards.Contains(num))
		{
			_useTryCards.Remove(num);
			_tryShowCardDic.get_Item(num).ShowMask(isShow: false);
			if (_currentShowCardDic.ContainsKey(num))
			{
				_currentShowCardDic.get_Item(num).ShowUseMask(isShow: false);
			}
		}
		else if (isTry && !_useTryCards.Contains(num))
		{
			_useTryCards.Add(num);
			_tryShowCardDic.get_Item(num).ShowMask(isShow: true);
			if (_currentShowCardDic.ContainsKey(num))
			{
				_currentShowCardDic.get_Item(num).ShowUseMask(isShow: true);
			}
		}
		else
		{
			ShowCard();
		}
	}

	private int GetInsertCardToFieldIndex(CardBaseModel newCard, List<int> templist)
	{
		int result = templist.Count;
		for (int i = 0; i < templist.Count; i++)
		{
			int num = templist.get_Item(i);
			CardBaseModel cardData = _allCanUseCard.get_Item(num);
			cardData = UseFixedCardDataIfContainsAndBetter(num, cardData, _fixedCardIds, _fixedCardElite, _fixedCardLv);
			switch (_cardGroupCtrl.CheckCardNumParam(newCard.Elite, cardData.Elite))
			{
			case CardGroupV2Ctrl.CheckResult.Insert:
				result = i;
				break;
			default:
				switch (_cardGroupCtrl.CheckCardNumParam(newCard.Level, cardData.Level))
				{
				case CardGroupV2Ctrl.CheckResult.Insert:
					result = i;
					break;
				default:
					switch (_cardGroupCtrl.CheckCardNumParam(newCard.Stars, cardData.Stars))
					{
					case CardGroupV2Ctrl.CheckResult.Insert:
						result = i;
						break;
					default:
						switch (_cardGroupCtrl.CheckCardNumParam(_typeSortWeight.get_Item(newCard.ArmyTypes.get_Item(0)), _typeSortWeight.get_Item(cardData.ArmyTypes.get_Item(0))))
						{
						case CardGroupV2Ctrl.CheckResult.Insert:
							result = i;
							break;
						default:
							switch (_cardGroupCtrl.CheckCardId(newCard.CardId, cardData.CardId))
							{
							case CardGroupV2Ctrl.CheckResult.Insert:
								break;
							default:
								continue;
							}
							result = i;
							break;
						case CardGroupV2Ctrl.CheckResult.Jump:
							continue;
						}
						break;
					case CardGroupV2Ctrl.CheckResult.Jump:
						continue;
					}
					break;
				case CardGroupV2Ctrl.CheckResult.Jump:
					continue;
				}
				break;
			case CardGroupV2Ctrl.CheckResult.Jump:
				continue;
			}
			break;
		}
		return result;
	}

	public List<int> ReturnTryCardUse()
	{
		return _useTryCards;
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
			_currentSelectSortNode = _levelSortCondition.get_Item(0);
			_cardSort.SetLvReversal(_isReversal);
			_cardSort.SortCardId(_allCanUseCardIdList, _levelSortCondition, _fixedCardIds, _fixedCardElite, _fixedCardLv);
			_cardSort.SortCardId(_tempSortList, _levelSortCondition, _fixedCardIds, _fixedCardElite, _fixedCardLv);
			ShowCard();
		}
	}

	private void ToggleStarsChanged(bool isActive)
	{
		StarsLight.SetActive(isActive);
		if (isActive)
		{
			_currentSelectSortNode = _starSortCondition.get_Item(0);
			_cardSort.SetStarsReversal(_isReversal);
			_cardSort.SortCardId(_allCanUseCardIdList, _starSortCondition, _fixedCardIds, _fixedCardElite, _fixedCardLv);
			_cardSort.SortCardId(_tempSortList, _starSortCondition, _fixedCardIds, _fixedCardElite, _fixedCardLv);
			ShowCard();
		}
	}
}
