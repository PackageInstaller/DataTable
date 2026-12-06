using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardBookSceneCtrl : WMBaseScene
{
	public Toggle ToggleLv;

	public Toggle ToggleStars;

	public Text ToggleLvText;

	public Text ToggleStarsText;

	public Image[] ToggleLvIcon;

	public Image[] ToggleStarsIcon;

	public GameObject NewTip;

	public GameObject NoNewCard;

	public Text NewNumber;

	public GameObject ItemHideParent;

	public WMScrollGridGroup ScrollGridGroup;

	public CanvasGroup canvasGroup;

	private CardSort _cardSort;

	private List<int> _allCardId = new List<int>();

	private List<int> _selectCardId = new List<int>();

	public Dictionary<int, CardItemV3Ctrl> _cardItemDic = new Dictionary<int, CardItemV3Ctrl>();

	private List<int> _getNewCard = new List<int>();

	private List<int> _getNewCardMaterial = new List<int>();

	private List<int> _getNewCanUpCard = new List<int>();

	private bool _isShowNew;

	private Queue<CardItemV3Ctrl> _itemQueue = new Queue<CardItemV3Ctrl>();

	private List<int> _nowSelectIndexs = new List<int>();

	private int _selectSortNode;

	private string _lvStr = HotBehaviour.LANG("20");

	private string _starsStr = HotBehaviour.LANG("21");

	private string _chooseColorStr = "<color=#faf7ef>{0}</color>";

	private string _noChooseColorStr = "<color=#5f5f5d>{0}</color>";

	private bool _potenUp;

	private bool _eliteUp;

	private bool _skillUp;

	private bool _isLvReversal;

	private bool _isLvToggleOn;

	private bool _isStarReversal;

	private bool _isStarsToggleOn;

	private List<int> _levelSortCondition = new List<int> { 0, 1, 14, 10 };

	private List<int> _starSortCondition = new List<int> { 1, 0, 14, 10 };

	private bool _isSelectShowNew;

	private List<int> _lastSelectCardId = new List<int>();

	public override void OnSceneForwarded()
	{
		_cardSort = new CardSort();
		RpcClient.inst.RpcWait("main.logic_card.on_updateNewGetCard", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			List<object> list = dictionary.get_Item("getNewCard") as List<object>;
			List<object> list2 = dictionary.get_Item("getNewCardMaterial") as List<object>;
			if (list.Count > 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					int num = int.Parse(list.get_Item(i).ToString());
					if (!_getNewCard.Contains(num) && !LogicCache.DicCardCommanderConfig.ContainsKey(num))
					{
						_getNewCard.Add(num);
					}
				}
			}
			if (list2.Count > 0)
			{
				for (int j = 0; j < list2.Count; j++)
				{
					int num2 = int.Parse(list2.get_Item(j).ToString());
					if (!_getNewCardMaterial.Contains(num2) && !LogicCache.DicCardCommanderConfig.ContainsKey(num2))
					{
						_getNewCardMaterial.Add(num2);
					}
				}
			}
			List<object> list3 = dictionary.get_Item("cardUpInfo") as List<object>;
			if (list3.Count > 0)
			{
				for (int k = 0; k < list3.Count; k++)
				{
					Dictionary<string, object> dictionary2 = list3.get_Item(k) as Dictionary<string, object>;
					foreach (KeyValuePair<string, object> item2 in dictionary2)
					{
						if (RefreshRedPoint(item2.Key, item2.Value))
						{
							int item = int.Parse(item2.Key);
							if (!_getNewCanUpCard.Contains(item) && !LogicCache.DicCardCommanderConfig.ContainsKey(int.Parse(item2.Key)))
							{
								_getNewCanUpCard.Add(item);
							}
						}
					}
				}
			}
			Dictionary<string, object> dictionary3 = dictionary.get_Item("extraCountDic") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item3 in dictionary3)
			{
				int cardId = int.Parse(item3.Key);
				int count = int.Parse(item3.Value.ToString());
				CardManager.Inst.UpdateCardExtraCount(cardId, count);
			}
			Dictionary<string, object> dictionary4 = dictionary.get_Item("specialitySkillLv") as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item4 in dictionary4)
			{
				int cardId2 = int.Parse(item4.Key);
				List<object> lvInfo = item4.Value as List<object>;
				CardManager.Inst.UpdateSpecialitySkillLv(cardId2, lvInfo);
			}
			Init();
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public bool RefreshRedPoint(string cardId, object redPointData)
	{
		Dictionary<string, object> dictionary = redPointData as Dictionary<string, object>;
		_potenUp = bool.Parse(dictionary.get_Item("potenUp").ToString());
		_eliteUp = bool.Parse(dictionary.get_Item("eliteUp").ToString());
		_skillUp = bool.Parse(dictionary.get_Item("skillUp").ToString());
		int num = int.Parse(Cookie.GetPrivate("cardRedPoint_" + cardId, "0"));
		int num2 = 0;
		if (_potenUp && !FeatureUnlockManager.FeatureLocked(FeatureType.CardPoten))
		{
			num2++;
		}
		if (_eliteUp && !FeatureUnlockManager.FeatureLocked(FeatureType.CardElite))
		{
			num2++;
		}
		if (_skillUp && !FeatureUnlockManager.FeatureLocked(FeatureType.CardSkill))
		{
			num2++;
		}
		return num2 > num;
	}

	private void Init()
	{
		foreach (KeyValuePair<int, CardBaseModel> dicCardIdCard in CardManager.Inst.DicCardIdCards)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(dicCardIdCard.Key);
			if (!(readOnlyDictionary.get_Item("is_open") == "0"))
			{
				_allCardId.Add(dicCardIdCard.Key);
			}
		}
		ScrollGridGroup.Init(ShowItem, HideItem, RefreshItemIndex, RefreshItemPos);
		ToggleLv.onValueChanged.AddListener(ToggleLvChanged);
		ToggleStars.onValueChanged.AddListener(ToggleStarsChanged);
		if (sceneData.objParam == null)
		{
			_selectCardId.AddRange(_allCardId);
			ToggleLv.isOn = true;
			ShowNew();
			return;
		}
		Dictionary<string, object> dictionary = sceneData.objParam as Dictionary<string, object>;
		_selectCardId = dictionary.get_Item("selectCardIdList") as List<int>;
		_lastSelectCardId = dictionary.get_Item("lastSelectCardId") as List<int>;
		_nowSelectIndexs = dictionary.get_Item("selectIndexList") as List<int>;
		_selectSortNode = (int)dictionary.get_Item("selectSortNode");
		_isSelectShowNew = bool.Parse(dictionary.get_Item("isSelectShowNew").ToString());
		_isLvReversal = bool.Parse(dictionary.get_Item("isLvReversal").ToString());
		_isStarReversal = bool.Parse(dictionary.get_Item("isStarReversal").ToString());
		if (_selectSortNode == 0)
		{
			ToggleLv.isOn = true;
		}
		else if (_selectSortNode == 1)
		{
			ToggleStars.isOn = true;
		}
		UpdateCardInfo();
		ShowNew();
	}

	private void ShowNew()
	{
		List<int> list = new List<int>();
		ListAddDistinct(list, _getNewCard);
		ListAddDistinct(list, _getNewCardMaterial);
		ListAddDistinct(list, _getNewCanUpCard);
		_isShowNew = list.Count > 0;
		NewNumber.text = list.Count.ToString();
		NewTip.SetActive(_isShowNew);
		NoNewCard.SetActive(!_isShowNew);
	}

	private CardItemV3Ctrl GetItem(GameObject parent)
	{
		if (_itemQueue.Count == 0)
		{
			return CardItemV3Ctrl.GetItem(parent);
		}
		return _itemQueue.Dequeue();
	}

	private void ShowItem(int index, Vector2 pos, ScrollRect scroll)
	{
		int num = _selectCardId.get_Item(index);
		CardBaseModel cardInfo = CardManager.Inst.DicCardIdCards.get_Item(num);
		CardItemV3Ctrl item = GetItem(ScrollGridGroup.gameObject);
		item.transform.SetParent(ScrollGridGroup.transform);
		item.transform.localPosition = pos;
		item.ShowCard(cardInfo, OnClickCard);
		_cardItemDic.Add(num, item);
		_cardItemDic.get_Item(num).ShowRedPoint(_getNewCard.Contains(num), _getNewCardMaterial.Contains(num), _getNewCanUpCard.Contains(num));
	}

	private void HideItem(int index)
	{
		int key = _selectCardId.get_Item(index);
		CardItemV3Ctrl cardItemV3Ctrl = _cardItemDic.get_Item(key);
		cardItemV3Ctrl.transform.SetParent(ItemHideParent.transform);
		_cardItemDic.Remove(key);
		_itemQueue.Enqueue(cardItemV3Ctrl);
	}

	private void RefreshItemIndex(int index, int newIndex, Vector2 pos)
	{
		int key = _selectCardId.get_Item(index);
		CardItemV3Ctrl cardItemV3Ctrl = _cardItemDic.get_Item(key);
		int key2 = _selectCardId.get_Item(newIndex);
		CardBaseModel cardInfo = CardManager.Inst.DicCardIdCards.get_Item(key2);
		cardItemV3Ctrl.transform.localPosition = pos;
		cardItemV3Ctrl.ShowCard(cardInfo, OnClickCard);
		_cardItemDic.Remove(key);
		_cardItemDic.Add(key2, cardItemV3Ctrl);
	}

	private void RefreshItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		int key = _selectCardId.get_Item(index);
		CardItemV3Ctrl cardItemV3Ctrl = _cardItemDic.get_Item(key);
		cardItemV3Ctrl.transform.localPosition = pos;
	}

	private void OnClickCard(int selectCardId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.CardAttribute, showTips: true))
		{
			int num = _selectCardId.IndexOf(selectCardId);
			canvasGroup.alpha = 0f;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("cardIdList", (object)_selectCardId);
			dictionary.set_Item("selectIndex", (object)num);
			WMSceneManager.inst.Forward(Scenes.CardDevelopScene, dictionary);
		}
	}

	private void UpdateCardInfo()
	{
		RefreshSortCard();
		ShowSortCard();
	}

	private void RefreshSortCard()
	{
		List<int> list = new List<int>();
		list.Add(0);
		list.Add(1);
		list.Add(14);
		list.Add(10);
		List<int> list2 = list;
		if (list2.Contains(_selectSortNode))
		{
			list2.Remove(_selectSortNode);
			list2.Insert(0, _selectSortNode);
		}
		else
		{
			list2.Insert(0, _selectSortNode);
		}
		_cardSort.SortCardId(_selectCardId, list2);
	}

	private void ShowSortCard()
	{
		if (_cardItemDic.Count > 0)
		{
			foreach (KeyValuePair<int, CardItemV3Ctrl> item in _cardItemDic)
			{
				CardItemV3Ctrl value = item.Value;
				value.transform.SetParent(ItemHideParent.transform);
				_itemQueue.Enqueue(value);
			}
			_cardItemDic.Clear();
		}
		ScrollGridGroup.RefreshShow(_selectCardId.Count);
	}

	private void ToggleLvChanged(bool isActive)
	{
		if (_isLvToggleOn && isActive)
		{
			_isLvReversal = !_isLvReversal;
		}
		if (isActive)
		{
			_isLvToggleOn = true;
			ToggleLv.group.allowSwitchOff = false;
			ToggleLvText.text = string.Format(_chooseColorStr, _lvStr);
			ToggleLvIcon[0].fillAmount = 0.5f;
			ToggleLvIcon[1].fillAmount = 0.5f;
			if (_isLvReversal)
			{
				ToggleLvIcon[0].fillOrigin = 1;
				ToggleLvIcon[1].fillOrigin = 0;
			}
			else
			{
				ToggleLvIcon[0].fillOrigin = 0;
				ToggleLvIcon[1].fillOrigin = 1;
			}
			_cardSort.SetLvReversal(_isLvReversal);
			_selectSortNode = _levelSortCondition.get_Item(0);
			_cardSort.SortCardId(_selectCardId, _levelSortCondition);
			SaveFilterInfoInSceneParam();
			ShowSortCard();
		}
		else
		{
			_isLvToggleOn = false;
			ToggleLvText.text = string.Format(_noChooseColorStr, _lvStr);
			ToggleLvIcon[0].fillAmount = 0f;
			ToggleLvIcon[1].fillAmount = 1f;
		}
	}

	private void ToggleStarsChanged(bool isActive)
	{
		if (_isStarsToggleOn && isActive)
		{
			_isStarReversal = !_isStarReversal;
		}
		if (isActive)
		{
			_isStarsToggleOn = true;
			ToggleLv.group.allowSwitchOff = false;
			ToggleStarsText.text = string.Format(_chooseColorStr, _starsStr);
			ToggleStarsIcon[0].fillAmount = 0.5f;
			ToggleStarsIcon[1].fillAmount = 0.5f;
			if (_isStarReversal)
			{
				ToggleStarsIcon[0].fillOrigin = 1;
				ToggleStarsIcon[1].fillOrigin = 0;
			}
			else
			{
				ToggleStarsIcon[0].fillOrigin = 0;
				ToggleStarsIcon[1].fillOrigin = 1;
			}
			_cardSort.SetStarsReversal(_isStarReversal);
			_selectSortNode = _starSortCondition.get_Item(0);
			_cardSort.SortCardId(_selectCardId, _starSortCondition);
			SaveFilterInfoInSceneParam();
			ShowSortCard();
		}
		else
		{
			_isStarsToggleOn = false;
			ToggleStarsText.text = string.Format(_noChooseColorStr, _starsStr);
			ToggleStarsIcon[0].fillAmount = 0f;
			ToggleStarsIcon[1].fillAmount = 1f;
		}
	}

	public void OnClickOpenFilter()
	{
		CardFilter cardFilter = CardFilter.Show();
		cardFilter.InitFilterNode(_allCardId, _nowSelectIndexs, _selectSortNode, OnFilterFinish);
	}

	private void OnFilterFinish(object rst)
	{
		Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
		List<int> list = dictionary.get_Item("cardList") as List<int>;
		_nowSelectIndexs = dictionary.get_Item("sortIndexList") as List<int>;
		int num = int.Parse(dictionary.get_Item("selectSortNode").ToString());
		if (_selectSortNode != num)
		{
			switch (num)
			{
			case 0:
				ToggleLv.isOn = true;
				break;
			case 1:
				ToggleStars.isOn = true;
				break;
			default:
				ToggleLv.group.allowSwitchOff = true;
				ToggleLv.isOn = false;
				ToggleStars.isOn = false;
				break;
			}
			_selectSortNode = num;
		}
		bool flag = bool.Parse(dictionary.get_Item("isChoseType").ToString());
		_selectCardId.Clear();
		if (list.Count == 0 && !flag)
		{
			_selectCardId.AddRange(_allCardId);
		}
		else
		{
			_selectCardId.AddRange(list);
		}
		SaveFilterInfoInSceneParam();
		UpdateCardInfo();
	}

	private void SaveFilterInfoInSceneParam()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("selectCardIdList", (object)_selectCardId);
		dictionary.set_Item("lastSelectCardId", (object)_lastSelectCardId);
		dictionary.set_Item("selectIndexList", (object)_nowSelectIndexs);
		dictionary.set_Item("selectSortNode", (object)_selectSortNode);
		dictionary.set_Item("isSelectShowNew", (object)_isSelectShowNew);
		dictionary.set_Item("isLvReversal", (object)_isLvReversal);
		dictionary.set_Item("isStarReversal", (object)_isStarReversal);
		sceneData.objParam = dictionary;
	}

	public void OnClickClose()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public void OnClickShowNewCardGet()
	{
		List<int> list = new List<int>();
		if (!_isSelectShowNew)
		{
			_lastSelectCardId.Clear();
			_lastSelectCardId.AddRange(_selectCardId);
			ListAddDistinct(list, _getNewCard);
			ListAddDistinct(list, _getNewCardMaterial);
			ListAddDistinct(list, _getNewCanUpCard);
			_isSelectShowNew = true;
		}
		else
		{
			_isSelectShowNew = false;
			list.AddRange(_lastSelectCardId);
		}
		_selectCardId.Clear();
		_selectCardId.AddRange(list);
		UpdateCardInfo();
		SaveFilterInfoInSceneParam();
	}

	public void ListAddDistinct(List<int> list1, List<int> list2)
	{
		foreach (int item in list2)
		{
			if (!list1.Contains(item))
			{
				list1.Add(item);
			}
		}
	}
}
