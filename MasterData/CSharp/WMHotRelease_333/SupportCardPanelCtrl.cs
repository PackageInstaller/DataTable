using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SupportCardPanelCtrl : WMBaseDialog
{
	public GameObject NoCardInfoBg;

	public SupportCardInfoCtrl SupportCardInfoPanel;

	public Transform CardInfoPanelAnchor;

	public Transform CardItemParent;

	public ScrollRect ScrollCtrl;

	public Transform ReversalIcon;

	public GameObject CardInfoGo;

	public Toggle LvToggle;

	public GameObject LvSelectedGo;

	public Toggle StarsToggle;

	public GameObject StarsSelectedGo;

	public SupportCardFilter SupportFilterPanel;

	public GameObject NoSupportCardTips;

	private List<ArmyType> _needArmyType;

	private List<ArmySoldier> _needArmySolider;

	private ArmyType _curSelectType = ArmyType.Undefined;

	private Dictionary<SupportCardData, CardGroupSelectedCardItemCtrl> _curShowCardItemDic;

	private Dictionary<string, Dictionary<int, SupportCardData>> _showDatasDic;

	private List<SupportCardData> _curArmyTypeCardList = new List<SupportCardData>();

	private List<SupportCardData> _curShowCardList = new List<SupportCardData>();

	private SupportCardSort _supportCardSort;

	private SupportCardData _curSupportCardData;

	private int _maxNeedCardCount;

	private int _maxSameCardIdAppearCount = 3;

	private Dictionary<int, CardBaseModel> _curTeamCardInfoDic;

	private ArmyType _lastReqArmyType = ArmyType.Undefined;

	private List<List<string>> _last2GetUidsList = new List<List<string>>();

	private MapData _curMapData;

	private IReadOnlyDictionary<string, string> _curMapConfig;

	private CallBackobject _onConfirm;

	private int _curShowInfoCardId = -1;

	private CardGroupSelectCardInfoPanelCtrl _panel;

	private bool _isReversal;

	private UIItemPoolComponent<CardGroupSelectedCardItemCtrl> _cardItemPool;

	private CallbackVoid _onAfterHideCb;

	private MapRecord _mapRecordInfo;

	private List<int> _starSortCondition = new List<int> { 1, 17, 14 };

	public static SupportCardPanelCtrl Show()
	{
		return LogicUtils.AddChild<SupportCardPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardGroupV2/SupportCardPanel", -1, string.Empty);
	}

	public void InitAndRefresh(MapData mapData, MapRecord mapRecordInfo, Dictionary<int, CardBaseModel> curTeamCardInfoDic, SupportCardData curSupportCardData, List<ArmyType> needArmyType, List<ArmySoldier> needArmySolider, CallBackobject onConfirm, CallbackVoid onAfterHideCb)
	{
		_curMapData = mapData;
		_mapRecordInfo = mapRecordInfo;
		_curMapConfig = LogicCache.GetMapsDicByKey(mapData.id);
		_onConfirm = onConfirm;
		_onAfterHideCb = onAfterHideCb;
		_curSupportCardData = curSupportCardData;
		_needArmyType = needArmyType;
		_curTeamCardInfoDic = curTeamCardInfoDic;
		if (needArmyType.Count == 1 && needArmySolider.Count != 1)
		{
			_curSelectType = needArmyType.get_Item(0);
		}
		_maxNeedCardCount = ((_curSupportCardData == null || (_curSelectType != ArmyType.Undefined && !_curSupportCardData.CardModel.ArmyTypes.Contains(_curSelectType))) ? 18 : 17);
		_needArmySolider = needArmySolider;
		if (_needArmySolider.Count == 0)
		{
			for (int i = 0; i < _needArmyType.Count; i++)
			{
				_needArmySolider.AddRange(CardFieldCtrl.TypeSoldiersDic.get_Item(_needArmyType.get_Item(i)));
			}
		}
		_last2GetUidsList.Clear();
		_supportCardSort = new SupportCardSort();
		_cardItemPool = new UIItemPoolComponent<CardGroupSelectedCardItemCtrl>();
		_cardItemPool.Init(CreateCardItem, HideCardItem);
		_curShowCardItemDic = new Dictionary<SupportCardData, CardGroupSelectedCardItemCtrl>();
		_showDatasDic = new Dictionary<string, Dictionary<int, SupportCardData>>();
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.OnSelectArmyType);
		StarsToggle.onValueChanged.AddListener(ToggleStarsChanged);
		ReqSupportCardData(() =>
		{
			_curShowCardList.Clear();
			_curShowCardList.AddRange(_curArmyTypeCardList);
			StarsToggle.isOn = true;
			SupportFilterPanel.InitFilterNode(OnFilterCb);
		});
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
		foreach (KeyValuePair<int, CardBaseModel> fixedCardMode in _curMapData.fixedCardModes)
		{
			if (!list2.Contains(fixedCardMode.Key))
			{
				list2.Add(fixedCardMode.Key);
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
			dictionary.set_Item("army_soldier", (object)(int)_needArmySolider.get_Item(0));
		}
		RpcClient.inst.RpcWait("main.logic_support_card.select_support_card", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			_curArmyTypeCardList.Clear();
			List<string> list3 = new List<string>();
			int elite = int.Parse(_curMapConfig.get_Item("elite_level"));
			int level = int.Parse(_curMapConfig.get_Item("level"));
			List<object> list4 = dictionary2.get_Item("friendSupport") as List<object>;
			foreach (object item3 in list4)
			{
				if (item3 != null)
				{
					Dictionary<string, object> dictionary3 = item3 as Dictionary<string, object>;
					Dictionary<string, object> dictionary4 = dictionary3.get_Item("cardData") as Dictionary<string, object>;
					int num = int.Parse(dictionary4.get_Item("cardId").ToString());
					string text = dictionary3.get_Item("uid").ToString();
					if (_curSupportCardData == null || _curSupportCardData.CardModel.CardId != num || !(_curSupportCardData.Uid == text))
					{
						SupportCardData supportCardData = new SupportCardData();
						supportCardData.InitShowData(item3, isFriend: true, elite, level);
						if ((_needArmyType.Count < 1 || CheckCardCanEnterBattle(supportCardData.CardModel.ArmyTypes)) && (_needArmySolider.Count < 1 || _needArmySolider.Contains(supportCardData.CardModel.ArmySoldier)) && (!_curMapData.isLimitStars || supportCardData.CardModel.Stars <= _curMapData.limitStars) && !_curMapData.limitCards.Contains(supportCardData.CardModel.CardId) && (_mapRecordInfo.HaveWin || !_curMapData.notWinLimitCards.Contains(supportCardData.CardModel.CardId)))
						{
							_curArmyTypeCardList.Add(supportCardData);
							if (!list3.Contains(supportCardData.Uid))
							{
								list3.Add(supportCardData.Uid);
							}
						}
					}
				}
			}
			Dictionary<int, int> dictionary5 = new Dictionary<int, int>();
			List<object> list5 = dictionary2.get_Item("result") as List<object>;
			foreach (object item4 in list5)
			{
				if (_curArmyTypeCardList.Count >= _maxNeedCardCount)
				{
					break;
				}
				if (item4 != null)
				{
					Dictionary<string, object> dictionary6 = item4 as Dictionary<string, object>;
					Dictionary<string, object> dictionary7 = dictionary6.get_Item("cardData") as Dictionary<string, object>;
					int num2 = int.Parse(dictionary7.get_Item("cardId").ToString());
					if (!dictionary5.ContainsKey(num2) || dictionary5.get_Item(num2) < _maxSameCardIdAppearCount)
					{
						string text2 = dictionary6.get_Item("uid").ToString();
						if (_curSupportCardData == null || _curSupportCardData.CardModel.CardId != num2 || !(_curSupportCardData.Uid == text2))
						{
							if (dictionary5.ContainsKey(num2))
							{
								dictionary5.get_Item(num2)++;
							}
							else
							{
								dictionary5.Add(num2, 1);
							}
							SupportCardData supportCardData2 = new SupportCardData();
							supportCardData2.InitShowData(item4, isFriend: false, elite, level);
							if ((_needArmyType.Count < 1 || CheckCardCanEnterBattle(supportCardData2.CardModel.ArmyTypes)) && (_needArmySolider.Count < 1 || _needArmySolider.Contains(supportCardData2.CardModel.ArmySoldier)) && (!_curMapData.isLimitStars || supportCardData2.CardModel.Stars <= _curMapData.limitStars) && !_curMapData.limitCards.Contains(supportCardData2.CardModel.CardId) && (_mapRecordInfo.HaveWin || !_curMapData.notWinLimitCards.Contains(supportCardData2.CardModel.CardId)))
							{
								_curArmyTypeCardList.Add(supportCardData2);
								if (!list3.Contains(supportCardData2.Uid))
								{
									list3.Add(supportCardData2.Uid);
								}
							}
						}
					}
				}
			}
			_last2GetUidsList.Add(list3);
			if (_curSupportCardData != null && (_curSelectType == ArmyType.Undefined || _curSupportCardData.CardModel.ArmyTypes.Contains(_curSelectType)))
			{
				_curArmyTypeCardList.Add(_curSupportCardData);
			}
			callBack?.Invoke();
		}, (string ex) =>
		{
			Debug.LogError("SupportCardPanelCtrl.ReqSupportCardData error: " + ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void OnFilterCb(Dictionary<string, object> dicBack)
	{
		List<DefenceArea> list = dicBack.get_Item("areaList") as List<DefenceArea>;
		List<ArmySpecify> list2 = dicBack.get_Item("specialList") as List<ArmySpecify>;
		List<ArmySoldier> list3 = dicBack.get_Item("soldierList") as List<ArmySoldier>;
		if (list.Count == 0 && list2.Count == 0 && list3.Count == 0)
		{
			SortByStarsAndRelation();
			OnFilterSoldier();
			ShowCard(needShow: false);
		}
		else
		{
			SortByStarsAndRelation();
			OnFilterSoldierAndArea(list, list2, list3);
			ShowCard(needShow: false);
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
			if (needShow)
			{
				ShowSupportCardInfo(_curSupportCardData);
			}
		}
		else
		{
			_curSupportCardData = null;
			HideSupportCardInfo();
		}
		NoSupportCardTips.SetActive(_curShowCardList.Count == 0);
	}

	private void ShowCardItem(SupportCardData cardData)
	{
		CardGroupSelectedCardItemCtrl cardGroupSelectedCardItemCtrl = _cardItemPool.GetObject();
		cardGroupSelectedCardItemCtrl.ShowCardField(cardData, OnClickCard, null, ScrollCtrl);
		cardGroupSelectedCardItemCtrl.gameObject.SetActive(value: true);
		cardGroupSelectedCardItemCtrl.transform.SetAsLastSibling();
		_curShowCardItemDic.Add(cardData, cardGroupSelectedCardItemCtrl);
		if (!_showDatasDic.ContainsKey(cardData.Uid))
		{
			_showDatasDic.Add(cardData.Uid, new Dictionary<int, SupportCardData>());
		}
		_showDatasDic.get_Item(cardData.Uid).Add(cardData.CardModel.CardId, cardData);
	}

	private void OnClickCard(bool isTry, object showCardDataObj)
	{
		SupportCardData showData = (SupportCardData)showCardDataObj;
		if (_curSupportCardData != null && _curSupportCardData.Uid == showData.Uid && _curSupportCardData.CardModel.CardId == showData.CardModel.CardId)
		{
			_curShowCardItemDic.get_Item(_showDatasDic.get_Item(_curSupportCardData.Uid).get_Item(_curSupportCardData.CardModel.CardId)).ShowMask(isShow: false);
			_curSupportCardData = null;
			HideSupportCardInfo();
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("otherUid", (object)showData.Uid);
		dictionary.set_Item("areaId", (object)showData.AreaId);
		dictionary.set_Item("cardId", (object)showData.CardModel.CardId);
		dictionary.set_Item("needPlayerData", (object)true);
		RpcClient.inst.RpcWait("main.logic_support_card.get_one_support_card_info", dictionary, (object rst) =>
		{
			foreach (KeyValuePair<SupportCardData, CardGroupSelectedCardItemCtrl> item in _curShowCardItemDic)
			{
				item.Value.ShowMask(item.Key == showData);
			}
			SupportCardData supportCardData = new SupportCardData(rst, _curMapConfig);
			_curSupportCardData = supportCardData;
			ShowSupportCardInfo(supportCardData);
		}, (string ex) =>
		{
			Debug.LogError("SupportCardPanelCtrl.OnClickCard error: " + ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void ClearCurShowCard()
	{
		foreach (KeyValuePair<SupportCardData, CardGroupSelectedCardItemCtrl> item in _curShowCardItemDic)
		{
			item.Value.ShowMask(isShow: false);
			_cardItemPool.HideObject(item.Value);
		}
		_curShowCardItemDic.Clear();
		_showDatasDic.Clear();
	}

	public void ShowSupportCardInfo(SupportCardData supportCardData)
	{
		NoCardInfoBg.SetActive(value: false);
		SupportCardInfoPanel.gameObject.SetActive(value: true);
		CardInfoPanelAnchor.gameObject.SetActive(value: false);
		SupportCardInfoPanel.InitData(supportCardData, RefreshCardInfoPanel);
	}

	public void HideSupportCardInfo()
	{
		NoCardInfoBg.SetActive(value: true);
		SupportCardInfoPanel.gameObject.SetActive(value: false);
		CardInfoPanelAnchor.gameObject.SetActive(value: false);
	}

	public void Refresh()
	{
		ReqSupportCardData(() =>
		{
			OnFilterSoldier();
			ShowCard();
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

	private void ToggleStarsChanged(bool isOn)
	{
		StarsSelectedGo.SetActive(isOn);
		if (isOn)
		{
			SortByStarsAndRelation();
			ShowCard();
		}
	}

	private void SortByStarsAndRelation()
	{
		_supportCardSort.SetStarsReversal(_isReversal);
		_supportCardSort.SortCard(_curArmyTypeCardList, _starSortCondition);
		_supportCardSort.SortCard(_curShowCardList, _starSortCondition);
		_curArmyTypeCardList = SortRelation(_curArmyTypeCardList);
		_curShowCardList = SortRelation(_curShowCardList);
	}

	private List<SupportCardData> SortRelation(List<SupportCardData> originList)
	{
		List<SupportCardData> list = new List<SupportCardData>();
		List<SupportCardData> list2 = new List<SupportCardData>();
		List<SupportCardData> list3 = new List<SupportCardData>();
		foreach (SupportCardData origin in originList)
		{
			if (origin.IsFriend)
			{
				list2.Add(origin);
			}
			else
			{
				list3.Add(origin);
			}
		}
		list.AddRange(list2);
		list.AddRange(list3);
		return list;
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
		ToggleStarsChanged(isOn: true);
	}

	public void ShowOrHideFilter()
	{
		bool activeSelf = SupportFilterPanel.gameObject.activeSelf;
		SupportFilterPanel.gameObject.SetActive(!activeSelf);
		CardInfoGo.SetActive(activeSelf);
	}

	public void HideCardInfoPanel()
	{
		_curShowInfoCardId = -1;
		CardInfoPanelAnchor.gameObject.SetActive(value: false);
		SupportCardInfoPanel.gameObject.SetActive(value: true);
	}

	private void RefreshCardInfoPanel()
	{
		CardBaseModel cardModel = _curSupportCardData.CardModel;
		CardInfoPanelAnchor.gameObject.SetActive(value: true);
		SupportCardInfoPanel.gameObject.SetActive(value: false);
		if (_curShowInfoCardId != cardModel.CardId)
		{
			_curShowInfoCardId = cardModel.CardId;
			if (_panel == null)
			{
				_panel = CardGroupSelectCardInfoPanelCtrl.GetPanel(CardInfoPanelAnchor, cardModel);
			}
			else
			{
				_panel.RefreshModelAndUI(cardModel);
			}
		}
	}

	private CardGroupSelectedCardItemCtrl CreateCardItem()
	{
		return CardGroupSelectedCardItemCtrl.GetItem(CardItemParent);
	}

	private void HideCardItem(CardGroupSelectedCardItemCtrl item)
	{
		item.HideHead();
		item.gameObject.SetActive(value: false);
	}

	private void OnClickConfirm()
	{
		if (_onConfirm != null)
		{
			_onConfirm(_curSupportCardData);
		}
		HideDialog();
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

	private void OnDisable()
	{
		_curSelectType = ArmyType.Undefined;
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
}
