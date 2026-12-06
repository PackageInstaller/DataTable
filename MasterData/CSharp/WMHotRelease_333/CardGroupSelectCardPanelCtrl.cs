using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardGroupSelectCardPanelCtrl : WMBaseDialog
{
	private enum SelectModel
	{
		Normal,
		Quick
	}

	public GameObject NoCardInfoBg;

	public Transform CardInfoPanelAnchor;

	public Transform CardItemParent;

	public ScrollRect ScrollCtrl;

	public Transform ReversalIcon;

	public GameObject CardInfoGo;

	public GridLayoutGroup CardItemGLG;

	public GameObject QuickSelectDefaultGo;

	public GameObject QuickSelectLightGo;

	public Toggle LvToggle;

	public GameObject LvSelectedGo;

	public Toggle StarsToggle;

	public GameObject StarsSelectedGo;

	public CardGroupFilterPanelCtrl CardFilterPanel;

	private MapData _curMapData;

	private CallBackInt _onNormalConfirm;

	private CallBackIntList _onQuickSelectConfirm;

	private CallBackVoid _onAfterHideCb;

	private int _curShowInfoCardId = -1;

	private CardGroupSelectCardInfoPanelCtrl _panel;

	private bool _isReversal;

	private CardSort _cardSortComponent;

	private SelectModel _curSelectModel;

	private List<int> _fixedCardIdList;

	private List<int> _fixedCardEliteList;

	private List<int> _fixedCardLvList;

	private List<int> _fixedCardSkinIds = new List<int>();

	private Dictionary<int, CardBaseModel> _allCanUseCardDic;

	private List<int> _allCanUseCardIdList;

	private List<int> _curFilterIndexList;

	private List<int> _cardIdForFilterList;

	private List<int> _finalCardIdList;

	private Dictionary<int, CardGroupSelectedCardItemCtrl> _curShowCardItemDic;

	private int _teamId;

	private List<int> _curTeamCardIdList;

	private CardBaseModel _enterClickCard;

	private int _enterClickCardIndexOfTeam = -1;

	private UIItemPoolComponent<CardGroupSelectedCardItemCtrl> _cardItemPool;

	private List<int> _balanceCardIdList = new List<int>();

	private int _selectedCardId = -1;

	private List<int> _selectedCardIdList;

	private MapRecord _mapRecordInfo;

	private List<int> _forbidCard = new List<int>();

	private List<int> _lvSortCondition = new List<int> { 0, 1, 16, 14 };

	private List<int> _starSortCondition = new List<int> { 1, 0, 16, 14 };

	private bool _hasInited;

	public static CardGroupSelectCardPanelCtrl Show(MapData mapData, MapRecord mapRecordInfo, int teamId, List<int> curTeamCardIdList, CallBackInt onNormalConfirm, CallBackIntList onQuickSelectConfirm, CallBackVoid onAfterHideCb, CardBaseModel enterClickCard = null)
	{
		CardGroupSelectCardPanelCtrl cardGroupSelectCardPanelCtrl = LogicUtils.AddChild<CardGroupSelectCardPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardGroupV2/CardGroupSelectCardPanel", -1, string.Empty);
		cardGroupSelectCardPanelCtrl.InitAndRefresh(mapData, mapRecordInfo, teamId, curTeamCardIdList, onNormalConfirm, onQuickSelectConfirm, onAfterHideCb, enterClickCard);
		return cardGroupSelectCardPanelCtrl;
	}

	private void InitAndRefresh(MapData mapData, MapRecord mapRecordInfo, int teamId, List<int> curTeamCardIdList, CallBackInt onNormalConfirm, CallBackIntList onQuickSelectConfirm, CallBackVoid onAfterHideCb, CardBaseModel enterClickCard)
	{
		_curMapData = mapData;
		_mapRecordInfo = mapRecordInfo;
		_teamId = teamId;
		_curTeamCardIdList = curTeamCardIdList;
		_onNormalConfirm = onNormalConfirm;
		_onQuickSelectConfirm = onQuickSelectConfirm;
		_onAfterHideCb = onAfterHideCb;
		_enterClickCard = enterClickCard;
		if (enterClickCard != null)
		{
			_enterClickCardIndexOfTeam = curTeamCardIdList.IndexOf(enterClickCard.CardId);
		}
		List<ArmySoldier> list = new List<ArmySoldier>();
		if (string.IsNullOrEmpty(mapData.limitArmySoldierParam))
		{
			List<ArmyType> list2 = new List<ArmyType>();
			string[] array = mapData.limitArmyTypeParam.Split(';');
			string[] array2 = array;
			foreach (string s in array2)
			{
				list2.Add((ArmyType)int.Parse(s));
			}
			foreach (ArmyType item in list2)
			{
				list.AddRange(CardGroupManager.TypeSoldiersDic.get_Item(item));
			}
		}
		else
		{
			string[] array3 = mapData.limitArmySoldierParam.Split(';');
			string[] array4 = array3;
			foreach (string s2 in array4)
			{
				list.Add((ArmySoldier)int.Parse(s2));
			}
		}
		_balanceCardIdList.Clear();
		_fixedCardIdList = new List<int>();
		_fixedCardEliteList = new List<int>();
		_fixedCardLvList = new List<int>();
		_fixedCardSkinIds = new List<int>();
		foreach (KeyValuePair<int, CardBaseModel> fixedCardMode in mapData.fixedCardModes)
		{
			_fixedCardIdList.Add(fixedCardMode.Key);
			_fixedCardEliteList.Add(fixedCardMode.Value.Elite);
			_fixedCardLvList.Add(fixedCardMode.Value.Level);
			_fixedCardSkinIds.Add(fixedCardMode.Value.SkinId);
		}
		_allCanUseCardDic = new Dictionary<int, CardBaseModel>();
		_allCanUseCardIdList = new List<int>();
		_forbidCard = new List<int>();
		IReadOnlyDictionary<int, CardBaseModel> dicCardIdCards = CardManager.Inst.DicCardIdCards;
		foreach (KeyValuePair<int, CardBaseModel> item2 in dicCardIdCards)
		{
			CardBaseModel value = item2.Value;
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(item2.Key);
			if (readOnlyDictionary.get_Item("is_open") == "0" || !list.Contains(value.ArmySoldier) || ((mapData.type == MapType.MultiRaid || mapData.type == MapType.MultiRaidHard) && MultiRaidSceneCtrl.RaidRecordInfo.ContainsKey(mapData.nodeId) && MultiRaidSceneCtrl.RaidRecordInfo.get_Item(mapData.nodeId).Contains(item2.Key)) || (mapData.isLimitStars && value.Stars > mapData.limitStars))
			{
				continue;
			}
			if (mapData.limitCards.Contains(value.CardId))
			{
				_forbidCard.Add(value.CardId);
			}
			else if (_mapRecordInfo.HaveWin || !mapData.notWinLimitCards.Contains(value.CardId))
			{
				value = CardGroupManager.UseFixedCardDataIfContainsAndBetter(item2.Key, value, _fixedCardIdList, _fixedCardEliteList, _fixedCardLvList, _fixedCardSkinIds);
				if (mapData.useBalance && (value.Elite < mapData.recommendElite || (value.Elite == mapData.recommendElite && value.Level < mapData.recommendLevel)))
				{
					value = CardManager.Inst.GetCardByCardId(value.CardId, mapData.recommendElite, mapData.recommendLevel, initNew: true, value.SkinId, value);
					_balanceCardIdList.Add(value.CardId);
				}
				_allCanUseCardDic.Add(value.CardId, value);
				_allCanUseCardIdList.Add(value.CardId);
			}
		}
		for (int k = 0; k < _fixedCardIdList.Count; k++)
		{
			int num = _fixedCardIdList.get_Item(k);
			if (!_allCanUseCardIdList.Contains(num))
			{
				CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(num, _fixedCardEliteList.get_Item(k), _fixedCardLvList.get_Item(k), initNew: true, _fixedCardSkinIds.get_Item(k));
				_allCanUseCardDic.Add(num, cardByCardId);
				_allCanUseCardIdList.Add(num);
			}
		}
		_cardIdForFilterList = new List<int>();
		_cardIdForFilterList.AddRange(_allCanUseCardIdList);
		_cardSortComponent = new CardSort();
		_curFilterIndexList = new List<int>();
		CardFilterPanel.InitFilterNode(_allCanUseCardIdList, _curFilterIndexList, CardFilterRst);
		_cardItemPool = new UIItemPoolComponent<CardGroupSelectedCardItemCtrl>();
		_cardItemPool.Init(CreateCardItem, HideCardItem);
		_curShowCardItemDic = new Dictionary<int, CardGroupSelectedCardItemCtrl>();
		_curSelectModel = SelectModel.Normal;
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.OnSelectArmyType);
		LvToggle.onValueChanged.AddListener(ToggleLvChanged);
		StarsToggle.onValueChanged.AddListener(ToggleStarsChanged);
		LvToggle.isOn = true;
		if (enterClickCard != null)
		{
			_selectedCardId = enterClickCard.CardId;
			_curShowCardItemDic.get_Item(_selectedCardId).ChoseMask.SetActive(value: true);
			RefreshCardInfoPanel(enterClickCard);
		}
		else
		{
			foreach (int finalCardId in _finalCardIdList)
			{
				if (_curTeamCardIdList.Contains(finalCardId))
				{
					continue;
				}
				_selectedCardId = finalCardId;
				_curShowCardItemDic.get_Item(_selectedCardId).ChoseMask.SetActive(value: true);
				RefreshCardInfoPanel(_allCanUseCardDic.get_Item(_selectedCardId));
				break;
			}
		}
		OnClickQuickSelect();
	}

	public void OnClickReversal()
	{
		_isReversal = !_isReversal;
		if (_isReversal)
		{
			ReversalIcon.localRotation = Quaternion.Euler(new Vector3(0f, 180f, 0f));
		}
		else
		{
			ReversalIcon.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
		}
		if (LvToggle.isOn)
		{
			ToggleLvChanged(isOn: true);
		}
		else
		{
			ToggleStarsChanged(isOn: true);
		}
	}

	private void ToggleLvChanged(bool isOn)
	{
		LvSelectedGo.SetActive(isOn);
		if (isOn)
		{
			_cardSortComponent.SetLvReversal(_isReversal);
			_cardSortComponent.SortCardId(_allCanUseCardIdList, _lvSortCondition, _fixedCardIdList, _fixedCardEliteList, _fixedCardLvList);
			_cardSortComponent.SortCardId(_cardIdForFilterList, _lvSortCondition, _fixedCardIdList, _fixedCardEliteList, _fixedCardLvList);
			RefreshCardItems();
		}
	}

	private void ToggleStarsChanged(bool isOn)
	{
		StarsSelectedGo.SetActive(isOn);
		if (isOn)
		{
			_cardSortComponent.SetStarsReversal(_isReversal);
			_cardSortComponent.SortCardId(_allCanUseCardIdList, _starSortCondition, _fixedCardIdList, _fixedCardEliteList, _fixedCardLvList);
			_cardSortComponent.SortCardId(_cardIdForFilterList, _starSortCondition, _fixedCardIdList, _fixedCardEliteList, _fixedCardLvList);
			RefreshCardItems();
		}
	}

	private void RefreshCardItems(bool needRefreshInTeamUI = false)
	{
		_finalCardIdList = new List<int>();
		if (_curSelectModel == SelectModel.Normal)
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			foreach (int cardIdForFilter in _cardIdForFilterList)
			{
				if (_fixedCardIdList.Contains(cardIdForFilter))
				{
					list.Add(cardIdForFilter);
				}
				else if (_curTeamCardIdList.Contains(cardIdForFilter))
				{
					list2.Add(cardIdForFilter);
				}
				else
				{
					list3.Add(cardIdForFilter);
				}
			}
			_finalCardIdList.AddRange(list);
			_finalCardIdList.AddRange(list2);
			_finalCardIdList.AddRange(list3);
			if (_forbidCard.Count > 0)
			{
				for (int i = 0; i < _forbidCard.Count; i++)
				{
					int num = _forbidCard.get_Item(i);
					CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(num);
					CardGroupSelectedCardItemCtrl cardGroupSelectedCardItemCtrl = _cardItemPool.GetObject();
					cardGroupSelectedCardItemCtrl.ChangeLvColor(_balanceCardIdList.Contains(num));
					cardGroupSelectedCardItemCtrl.ShowCardField(cardByCardId, OnClickCardItem, OnLongPressCardItem, ScrollCtrl, isForbidToGo: true);
				}
			}
			for (int j = 0; j < _finalCardIdList.Count; j++)
			{
				int num2 = _finalCardIdList.get_Item(j);
				CardBaseModel cardModel = _allCanUseCardDic.get_Item(num2);
				if (!_curShowCardItemDic.ContainsKey(num2))
				{
					CardGroupSelectedCardItemCtrl cardGroupSelectedCardItemCtrl2 = _cardItemPool.GetObject();
					cardGroupSelectedCardItemCtrl2.gameObject.SetActive(value: true);
					cardGroupSelectedCardItemCtrl2.ChangeLvColor(_balanceCardIdList.Contains(num2));
					cardGroupSelectedCardItemCtrl2.ShowCardField(cardModel, OnClickCardItem, OnLongPressCardItem, ScrollCtrl);
					if (_fixedCardIdList.Contains(num2))
					{
						cardGroupSelectedCardItemCtrl2.ShowFixed(isShow: true);
					}
					else if (_curTeamCardIdList.Contains(num2))
					{
						cardGroupSelectedCardItemCtrl2.ShowInTeam(isShow: true);
					}
					_curShowCardItemDic.Add(num2, cardGroupSelectedCardItemCtrl2);
				}
				_curShowCardItemDic.get_Item(num2).transform.SetAsLastSibling();
			}
		}
		else
		{
			List<int> list4 = new List<int>();
			List<int> list5 = new List<int>();
			List<int> list6 = new List<int>();
			foreach (int cardIdForFilter2 in _cardIdForFilterList)
			{
				if (_fixedCardIdList.Contains(cardIdForFilter2))
				{
					list4.Add(cardIdForFilter2);
				}
				else if (_selectedCardIdList.Contains(cardIdForFilter2))
				{
					list5.Add(cardIdForFilter2);
				}
				else
				{
					list6.Add(cardIdForFilter2);
				}
			}
			_finalCardIdList.AddRange(list4);
			_finalCardIdList.AddRange(list5);
			_finalCardIdList.AddRange(list6);
			for (int k = 0; k < _finalCardIdList.Count; k++)
			{
				int num3 = _finalCardIdList.get_Item(k);
				CardBaseModel cardModel2 = _allCanUseCardDic.get_Item(num3);
				if (!_curShowCardItemDic.ContainsKey(num3))
				{
					CardGroupSelectedCardItemCtrl cardGroupSelectedCardItemCtrl3 = _cardItemPool.GetObject();
					cardGroupSelectedCardItemCtrl3.gameObject.SetActive(value: true);
					cardGroupSelectedCardItemCtrl3.ChangeLvColor(_balanceCardIdList.Contains(num3));
					cardGroupSelectedCardItemCtrl3.ShowCardField(cardModel2, OnClickCardItem, OnLongPressCardItem, ScrollCtrl);
					if (_fixedCardIdList.Contains(num3))
					{
						cardGroupSelectedCardItemCtrl3.ShowFixed(isShow: true);
					}
					else if (_selectedCardIdList.Contains(num3))
					{
						cardGroupSelectedCardItemCtrl3.ShowInTeam(isShow: true);
					}
					_curShowCardItemDic.Add(num3, cardGroupSelectedCardItemCtrl3);
				}
				else if (needRefreshInTeamUI)
				{
					_curShowCardItemDic.get_Item(num3).ShowInTeam(_curTeamCardIdList.Contains(num3));
				}
				_curShowCardItemDic.get_Item(num3).transform.SetAsLastSibling();
			}
		}
		List<int> list7 = new List<int>();
		foreach (KeyValuePair<int, CardGroupSelectedCardItemCtrl> item in _curShowCardItemDic)
		{
			if (!_finalCardIdList.Contains(item.Key))
			{
				list7.Add(item.Key);
			}
		}
		foreach (int item2 in list7)
		{
			_cardItemPool.HideObject(_curShowCardItemDic.get_Item(item2));
			_curShowCardItemDic.Remove(item2);
		}
		list7.Clear();
		float parentHeight = (CardItemGLG.transform.parent as RectTransform).rect.size.y;
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			float size = Mathf.Max(parentHeight, CardItemGLG.preferredHeight);
			(CardItemGLG.transform as RectTransform).SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
		});
	}

	private void OnClickCardItem(bool isTry, object cardObj)
	{
		int num = int.Parse(cardObj.ToString());
		if (_curMapData.limitCards.Contains(num))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2262"));
			return;
		}
		CardBaseModel cardBaseModel = _allCanUseCardDic.get_Item(num);
		if (_curSelectModel == SelectModel.Normal)
		{
			if (_enterClickCard != null && _fixedCardIdList.Contains(_enterClickCard.CardId))
			{
				AlertManager.ShowMini(HotBehaviour.LANG("735"));
			}
			else if (_selectedCardId != -1)
			{
				if (num == _selectedCardId)
				{
					_curShowCardItemDic.get_Item(num).ChoseMask.SetActive(value: false);
					RefreshCardInfoPanel(null);
					_selectedCardId = -1;
					return;
				}
				GameAudioManger.Inst.PlayVoice(num, "20", null, cardBaseModel.SkinId);
				if (_curShowCardItemDic.ContainsKey(_selectedCardId))
				{
					_curShowCardItemDic.get_Item(_selectedCardId).ChoseMask.SetActive(value: false);
				}
				_curShowCardItemDic.get_Item(num).ChoseMask.SetActive(value: true);
				RefreshCardInfoPanel(cardBaseModel);
				_selectedCardId = num;
			}
			else
			{
				GameAudioManger.Inst.PlayVoice(num, "20", null, cardBaseModel.SkinId);
				_curShowCardItemDic.get_Item(num).ChoseMask.SetActive(value: true);
				RefreshCardInfoPanel(cardBaseModel);
				_selectedCardId = num;
			}
		}
		else if (_fixedCardIdList.Contains(num))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("735"));
		}
		else if (_selectedCardIdList.Contains(num))
		{
			_curShowCardItemDic.get_Item(num).ShowMask(isShow: false);
			RefreshCardInfoPanel(cardBaseModel);
			_selectedCardIdList.Remove(num);
		}
		else if (_selectedCardIdList.Count == _curMapData.limitUnitCount)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("415"));
		}
		else
		{
			GameAudioManger.Inst.PlayVoice(num, "20", null, cardBaseModel.SkinId);
			_curShowCardItemDic.get_Item(num).ShowMask(isShow: true);
			RefreshCardInfoPanel(cardBaseModel);
			_selectedCardIdList.Add(num);
		}
	}

	private void OnLongPressCardItem(bool isTry, object cardObj)
	{
		int cardId = int.Parse(cardObj.ToString());
		if (_fixedCardIdList.Contains(cardId))
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key735"));
			return;
		}
		if (_curMapData.limitCards.Contains(cardId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2262"));
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("teamId", (object)_teamId);
		dictionary.set_Item("pcidArr", (object)_curTeamCardIdList);
		RpcClient.inst.RpcWait("main.logic_card_group.on_updateCardGroup", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			CardGroupManager.Inst.UpdateNormalGroup(_teamId, dictionary2.get_Item("corpData") as Dictionary<string, object>);
			int num = _finalCardIdList.IndexOf(cardId);
			Dictionary<string, object> objParam = new Dictionary<string, object>
			{
				["cardIdList"] = _finalCardIdList,
				["selectIndex"] = num,
				["GroupJumpMapData"] = _curMapData,
				["GroupJumpMapRecord"] = _mapRecordInfo
			};
			WMSceneManager.inst.Forward(Scenes.CardDevelopScene, objParam);
			Input.GetMouseButtonUp(1);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void RefreshCardInfoPanel(CardBaseModel card)
	{
		if (card == null)
		{
			NoCardInfoBg.SetActive(value: true);
			CardInfoPanelAnchor.gameObject.SetActive(value: false);
			return;
		}
		NoCardInfoBg.SetActive(value: false);
		CardInfoPanelAnchor.gameObject.SetActive(value: true);
		if (_curShowInfoCardId != card.CardId)
		{
			_curShowInfoCardId = card.CardId;
			if (_panel == null)
			{
				_panel = CardGroupSelectCardInfoPanelCtrl.GetPanel(CardInfoPanelAnchor, card);
				return;
			}
			_panel.gameObject.SetActive(value: true);
			_panel.RefreshModelAndUI(card);
		}
	}

	private void CardFilterRst(object rst)
	{
		_cardIdForFilterList.Clear();
		Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
		List<int> list = dictionary.get_Item("cardList") as List<int>;
		_curFilterIndexList = dictionary.get_Item("sortIndexList") as List<int>;
		bool flag = bool.Parse(dictionary.get_Item("isChoseType").ToString());
		if (list.Count == 0 && !flag)
		{
			_cardIdForFilterList.AddRange(_allCanUseCardIdList);
			RefreshCardItems();
			return;
		}
		_cardIdForFilterList.AddRange(list);
		if (LvToggle.isOn)
		{
			_cardSortComponent.SortCardId(_cardIdForFilterList, _lvSortCondition, _fixedCardIdList, _fixedCardEliteList, _fixedCardLvList);
		}
		else
		{
			_cardSortComponent.SortCardId(_cardIdForFilterList, _starSortCondition, _fixedCardIdList, _fixedCardEliteList, _fixedCardLvList);
		}
		RefreshCardItems();
	}

	private CardGroupSelectedCardItemCtrl CreateCardItem()
	{
		return CardGroupSelectedCardItemCtrl.GetItem(CardItemParent);
	}

	private void HideCardItem(CardGroupSelectedCardItemCtrl item)
	{
		item.ShowMask(isShow: false);
		item.ShowFixed(isShow: false);
		item.ShowInTeam(isShow: false);
		item.gameObject.SetActive(value: false);
	}

	public void ShowOrHideFilter()
	{
		bool activeSelf = CardFilterPanel.gameObject.activeSelf;
		CardFilterPanel.gameObject.SetActive(!activeSelf);
		CardInfoGo.SetActive(activeSelf);
	}

	private void OnClickConfirm()
	{
		if (_curSelectModel == SelectModel.Normal)
		{
			if (_onNormalConfirm != null)
			{
				_onNormalConfirm(_selectedCardId);
			}
		}
		else if (_onQuickSelectConfirm != null)
		{
			_onQuickSelectConfirm(_selectedCardIdList);
		}
		HideDialog();
	}

	private void OnClickQuickSelect()
	{
		if (_curSelectModel == SelectModel.Normal)
		{
			if (_selectedCardId != -1 && _curShowCardItemDic.ContainsKey(_selectedCardId))
			{
				_curShowCardItemDic.get_Item(_selectedCardId).ShowMask(isShow: false);
			}
			RefreshCardInfoPanel(_enterClickCard);
			if (_selectedCardIdList == null)
			{
				_selectedCardIdList = new List<int>();
				_selectedCardIdList.AddRange(_curTeamCardIdList);
			}
			foreach (int selectedCardId in _selectedCardIdList)
			{
				if (_curShowCardItemDic.ContainsKey(selectedCardId))
				{
					_curShowCardItemDic.get_Item(selectedCardId).ShowMask(isShow: true);
				}
			}
			_curSelectModel = SelectModel.Quick;
		}
		else
		{
			if (_onQuickSelectConfirm != null)
			{
				_onQuickSelectConfirm(_selectedCardIdList);
			}
			_selectedCardIdList = SortCardIdListAndClassify(_selectedCardIdList);
			_curTeamCardIdList.Clear();
			_curTeamCardIdList.AddRange(_selectedCardIdList);
			RefreshCardItems(needRefreshInTeamUI: true);
			foreach (int selectedCardId2 in _selectedCardIdList)
			{
				if (_curShowCardItemDic.ContainsKey(selectedCardId2))
				{
					_curShowCardItemDic.get_Item(selectedCardId2).ShowMask(isShow: false);
				}
			}
			if (_enterClickCardIndexOfTeam != -1)
			{
				if (_enterClickCardIndexOfTeam >= _selectedCardIdList.Count)
				{
					_enterClickCard = null;
					_enterClickCardIndexOfTeam = -1;
				}
				else
				{
					_enterClickCard = _allCanUseCardDic.get_Item(_selectedCardIdList.get_Item(_enterClickCardIndexOfTeam));
				}
			}
			if (_enterClickCard != null)
			{
				_selectedCardId = _enterClickCard.CardId;
				if (_curShowCardItemDic.ContainsKey(_selectedCardId))
				{
					_curShowCardItemDic.get_Item(_selectedCardId).ChoseMask.SetActive(value: true);
				}
				RefreshCardInfoPanel(_enterClickCard);
			}
			else if (_finalCardIdList.Count > 0)
			{
				bool flag = false;
				foreach (int finalCardId in _finalCardIdList)
				{
					if (_curTeamCardIdList.Contains(finalCardId))
					{
						continue;
					}
					flag = true;
					_selectedCardId = finalCardId;
					_curShowCardItemDic.get_Item(_selectedCardId).ChoseMask.SetActive(value: true);
					RefreshCardInfoPanel(_allCanUseCardDic.get_Item(_selectedCardId));
					break;
				}
				if (!flag)
				{
					RefreshCardInfoPanel(null);
				}
			}
			else
			{
				RefreshCardInfoPanel(null);
			}
			_curSelectModel = SelectModel.Normal;
		}
		QuickSelectDefaultGo.SetActive(_curSelectModel == SelectModel.Normal);
		QuickSelectLightGo.SetActive(_curSelectModel == SelectModel.Quick);
	}

	private List<int> SortCardIdListAndClassify(List<int> cardIdList)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		CardSort cardSort = new CardSort();
		cardSort.SortCardId(cardIdList, new List<int> { 0, 1, 16, 14 }, _fixedCardIdList, _fixedCardEliteList, _fixedCardLvList);
		foreach (int cardId in cardIdList)
		{
			if (_fixedCardIdList.Contains(cardId))
			{
				list.Add(cardId);
			}
			else
			{
				list2.Add(cardId);
			}
		}
		List<int> list3 = new List<int>();
		list3.AddRange(list);
		list3.AddRange(list2);
		return list3;
	}

	private void OnClickClose()
	{
		HideDialog();
	}

	public override void AfterHide()
	{
		base.AfterHide();
		if (_onAfterHideCb != null)
		{
			_onAfterHideCb();
		}
	}

	private void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}
}
