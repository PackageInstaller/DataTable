using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterFilesSceneCtrl : WMBaseScene
{
	public Toggle ToggleLand;

	public GameObject LandLight;

	public GameObject LandHide;

	public Toggle ToggleAir;

	public GameObject AirLight;

	public GameObject AirHide;

	public GameObject ContentGrid;

	public GameObject ItemHideParent;

	public WMScrollGridGroup ScrollGridGroup;

	public Text AllCount;

	public Text Count;

	public Text AreaName;

	public Text AreaEnglishName;

	public ToggleGroup AreaGroup;

	public RawImage TeamLogo;

	public GameObject NoCard;

	private Dictionary<int, CardBaseModel> _allCardId = new Dictionary<int, CardBaseModel>();

	private List<int> _selectCardId = new List<int>();

	private List<int> _haveCardList = new List<int>();

	private List<int> _showFileCardList = new List<int>();

	public Dictionary<int, CardFileItemCtrl> _cardItemDic = new Dictionary<int, CardFileItemCtrl>();

	private Queue<CardFileItemCtrl> _itemQueue = new Queue<CardFileItemCtrl>();

	private ArmyType _selectType = ArmyType.Undefined;

	private CountryArea _selectArea;

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _countryReaName = LogicCache.DicCountryAreaConfig;

	private Dictionary<CountryArea, string> _nameDic = new Dictionary<CountryArea, string>
	{
		{
			CountryArea.Undefined,
			HotBehaviour.LANG("167")
		},
		{
			CountryArea.DG,
			HotBehaviour.LANG("1264")
		},
		{
			CountryArea.SL,
			HotBehaviour.LANG("1265")
		},
		{
			CountryArea.MG,
			HotBehaviour.LANG("1266")
		},
		{
			CountryArea.YG,
			HotBehaviour.LANG("1269")
		},
		{
			CountryArea.FG,
			HotBehaviour.LANG("1268")
		},
		{
			CountryArea.RB,
			HotBehaviour.LANG("1267")
		},
		{
			CountryArea.YDL,
			HotBehaviour.LANG("1270")
		}
	};

	private Dictionary<CountryArea, FileButtomItemCtrl> _typeItem = new Dictionary<CountryArea, FileButtomItemCtrl>();

	private CardSort _cardSort;

	private ArmyType _jumpType = ArmyType.Land;

	private CountryArea _jumpArea;

	private List<int> _starSortCondition = new List<int> { 1, 16, 15, 14 };

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		if (sceneData.objParam != null)
		{
			string[] array = sceneData.objParam.ToString().Split('_');
			_jumpArea = (CountryArea)int.Parse(array[0]);
			_jumpType = (ArmyType)int.Parse(array[1]);
		}
	}

	private void Start()
	{
		Init();
	}

	private void OnDestroy()
	{
		ToggleLand.onValueChanged.RemoveAllListeners();
		ToggleAir.onValueChanged.RemoveAllListeners();
	}

	private void Init()
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardConfig = LogicCache.DicCardConfig;
		_cardSort = new CardSort();
		_allCardId.Clear();
		_selectCardId.Clear();
		_haveCardList.Clear();
		_showFileCardList.Clear();
		foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item2 in dicCardConfig)
		{
			if (!(item2.Value.get_Item("is_open") == "0"))
			{
				int num = int.Parse(item2.Value.get_Item("id"));
				if (CardManager.Inst.DicCardIdCards.ContainsKey(num))
				{
					_haveCardList.Add(num);
				}
				_selectCardId.Add(num);
			}
		}
		_cardSort.SortCardId(_selectCardId, _starSortCondition);
		foreach (int item3 in _selectCardId)
		{
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(item3);
			_allCardId.Add(item3, cardByCardId);
		}
		AllCount.text = "<color=#ff7000>" + _haveCardList.Count + "</color>/" + _allCardId.Count;
		ScrollGridGroup.Init(ShowItem, HideItem, RefreshItemIndex, RefreshItemPos);
		ToggleLand.onValueChanged.AddListener(ToggleLandChanged);
		ToggleAir.onValueChanged.AddListener(ToggleAirChanged);
		if (_jumpType == ArmyType.Land)
		{
			ToggleLand.isOn = true;
		}
		else if (_jumpType == ArmyType.Air)
		{
			ToggleAir.isOn = true;
		}
		_typeItem.Clear();
		CountryArea key = CountryArea.Undefined;
		foreach (KeyValuePair<CountryArea, string> item4 in _nameDic)
		{
			int key2 = (int)item4.Key;
			FileButtomItemCtrl item = FileButtomItemCtrl.GetItem(AreaGroup.transform);
			item.Init(key2, item4.Value, _countryReaName.get_Item(key2).get_Item("name"), AreaGroup, SelectArea);
			_typeItem.Add(item4.Key, item);
			key = item4.Key;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(AreaGroup.GetComponent<RectTransform>());
		_typeItem.get_Item(_jumpArea).ToggleItem.isOn = true;
		_typeItem.get_Item(key).HideLine();
	}

	private CardFileItemCtrl GetItem(GameObject parent)
	{
		if (_itemQueue.Count == 0)
		{
			return CardFileItemCtrl.GetItem(parent);
		}
		return _itemQueue.Dequeue();
	}

	private void ShowItem(int index, Vector2 pos, ScrollRect scroll)
	{
		int num = _selectCardId.get_Item(index);
		CardBaseModel cardInfo = _allCardId.get_Item(num);
		CardFileItemCtrl item = GetItem(ContentGrid);
		item.transform.SetParent(ScrollGridGroup.transform);
		item.transform.localPosition = pos;
		item.ShowCard(cardInfo, OnClickCard, !_haveCardList.Contains(num));
		_cardItemDic.Add(num, item);
	}

	private void HideItem(int index)
	{
		int key = _selectCardId.get_Item(index);
		CardFileItemCtrl cardFileItemCtrl = _cardItemDic.get_Item(key);
		cardFileItemCtrl.transform.SetParent(ItemHideParent.transform);
		_cardItemDic.Remove(key);
		_itemQueue.Enqueue(cardFileItemCtrl);
	}

	private void RefreshItemIndex(int index, int newIndex, Vector2 pos)
	{
		int key = _selectCardId.get_Item(index);
		CardFileItemCtrl cardFileItemCtrl = _cardItemDic.get_Item(key);
		int num = _selectCardId.get_Item(newIndex);
		CardBaseModel cardInfo = _allCardId.get_Item(num);
		cardFileItemCtrl.transform.localPosition = pos;
		cardFileItemCtrl.ShowCard(cardInfo, OnClickCard, !_haveCardList.Contains(num));
		_cardItemDic.Remove(key);
		_cardItemDic.Add(num, cardFileItemCtrl);
	}

	private void RefreshItemPos(int index, Vector2 pos, ScrollRect scroll)
	{
		int key = _selectCardId.get_Item(index);
		CardFileItemCtrl cardFileItemCtrl = _cardItemDic.get_Item(key);
		cardFileItemCtrl.transform.localPosition = pos;
	}

	private void OnClickCard(int cardId)
	{
		int num = _showFileCardList.IndexOf(cardId);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("cardIdList", (object)_showFileCardList);
		dictionary.set_Item("selectIndex", (object)num);
		dictionary.set_Item("initType", (object)18);
		sceneData.objParam = (int)_selectArea + "_" + (int)_selectType;
		WMSceneManager.inst.Forward(Scenes.CardDevelopScene, dictionary);
	}

	private void ToggleLandChanged(bool isChange)
	{
		LandLight.SetActive(isChange);
		LandHide.SetActive(!isChange);
		if (isChange && _selectType != ArmyType.Land)
		{
			_selectType = ArmyType.Land;
			ShowCards();
		}
	}

	private void ToggleAirChanged(bool isChange)
	{
		AirLight.SetActive(isChange);
		AirHide.SetActive(!isChange);
		if (isChange && _selectType != ArmyType.Air)
		{
			_selectType = ArmyType.Air;
			ShowCards();
		}
	}

	private void SelectArea(int defenceId)
	{
		if (defenceId != (int)_selectArea)
		{
			_selectArea = (CountryArea)defenceId;
			WMResourcesHelper.LoadTextureToRawImage(TeamLogo, "Textures/FileScene/ui-rwda-" + defenceId + ".png", (Texture tex) =>
			{
				TeamLogo.SetNativeSize();
			});
			ShowCards();
		}
	}

	private void ShowCards()
	{
		List<int> list = new List<int>();
		_showFileCardList.Clear();
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, CardBaseModel> item in _allCardId)
		{
			CardBaseModel value = item.Value;
			if (_selectArea != CountryArea.Undefined && value.Country != (int)_selectArea)
			{
				continue;
			}
			num++;
			if (_haveCardList.Contains(value.CardId))
			{
				num2++;
			}
			if (value.ArmyTypes.Contains(_selectType))
			{
				if (_haveCardList.Contains(value.CardId))
				{
					_showFileCardList.Add(value.CardId);
				}
				list.Add(value.CardId);
			}
		}
		Count.text = "<color=#ff7000>" + num2 + "</color>/" + num;
		AreaName.text = _nameDic.get_Item(_selectArea);
		AreaEnglishName.text = _countryReaName.get_Item((int)_selectArea).get_Item("name");
		_selectCardId.Clear();
		_selectCardId.AddRange(list);
		if (_cardItemDic.Count > 0)
		{
			foreach (KeyValuePair<int, CardFileItemCtrl> item2 in _cardItemDic)
			{
				CardFileItemCtrl value2 = item2.Value;
				value2.transform.SetParent(ItemHideParent.transform);
				_itemQueue.Enqueue(value2);
			}
			_cardItemDic.Clear();
		}
		ScrollGridGroup.RefreshShow(_selectCardId.Count);
		NoCard.SetActive(_selectCardId.Count == 0);
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene(sceneData.objParam);
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}
}
