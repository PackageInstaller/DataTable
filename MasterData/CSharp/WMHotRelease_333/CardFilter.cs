using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardFilter : HotBehaviour
{
	public RawImage BG;

	public Transform Group;

	public Transform AttributeGroup;

	public Transform[] ArmyTypeGroups;

	public Transform TeamGroup;

	public Transform ArmySpecifyGroup;

	public Text TitleText;

	private ArmyType[] _allArmyType = new ArmyType[2]
	{
		ArmyType.Land,
		ArmyType.Air
	};

	private Dictionary<ArmyType, ArmySoldier[]> _armyTypeSoldier = new Dictionary<ArmyType, ArmySoldier[]>
	{
		{
			ArmyType.Land,
			new ArmySoldier[5]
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
			new ArmySoldier[4]
			{
				ArmySoldier.AirFighter,
				ArmySoldier.AirAttacker,
				ArmySoldier.AirBomber,
				ArmySoldier.AirTransport
			}
		},
		{
			ArmyType.Sea,
			new ArmySoldier[6]
			{
				ArmySoldier.SeaDestroyer,
				ArmySoldier.SeaCruiser,
				ArmySoldier.SeaBattleship,
				ArmySoldier.SeaCarrier,
				ArmySoldier.SeaSubmarine,
				ArmySoldier.SeaSpecialShip
			}
		}
	};

	private List<FilterNode> _filterNodeList = new List<FilterNode>();

	private List<CardFilterItemCtrl> _filterNodeItemList = new List<CardFilterItemCtrl>();

	private List<CardFilterItemCtrl> _sortNodeItemList = new List<CardFilterItemCtrl>();

	private int _allCampNodeIndex;

	private int _allArmySpecifyNodeIndex;

	private int _lastSelectSortNode = -1;

	private string _groupNodeUIPath = "ScenePrefabs/CardFilter/GroupFilterItem.prefab";

	private List<int> _cardId = new List<int>();

	private CallBackobject _onConfirm;

	private List<int> _nowSelectIndexs = new List<int>();

	private int _selectSortNode;

	private DefenceArea[] _areaType = new DefenceArea[7]
	{
		DefenceArea.XiBoLiYa,
		DefenceArea.YaMeiNiJian,
		DefenceArea.PuLuShi,
		DefenceArea.GaoLu,
		DefenceArea.BuLieDian,
		DefenceArea.YaPingLing,
		DefenceArea.FuSang
	};

	private ArmySpecify[] _specifyType = new ArmySpecify[3]
	{
		ArmySpecify.Light,
		ArmySpecify.Medium,
		ArmySpecify.Heavy
	};

	private Dictionary<ArmyType, string> _armyTypeName = new Dictionary<ArmyType, string>
	{
		{
			ArmyType.Land,
			"Key13"
		},
		{
			ArmyType.Air,
			"Key14"
		},
		{
			ArmyType.Sea,
			"Key15"
		}
	};

	private Dictionary<ArmySoldier, string> _armySoldierName = new Dictionary<ArmySoldier, string>
	{
		{
			ArmySoldier.LandTanks,
			"Key112"
		},
		{
			ArmySoldier.LandCar,
			"Key113"
		},
		{
			ArmySoldier.LandSelfGun,
			"Key114"
		},
		{
			ArmySoldier.LandAntiAirGun,
			"Key115"
		},
		{
			ArmySoldier.RepairVehicle,
			"Key453"
		},
		{
			ArmySoldier.AirFighter,
			"Key116"
		},
		{
			ArmySoldier.AirAttacker,
			"Key117"
		},
		{
			ArmySoldier.AirBomber,
			"Key118"
		},
		{
			ArmySoldier.SeaDestroyer,
			"Key119"
		},
		{
			ArmySoldier.SeaCruiser,
			"Key120"
		},
		{
			ArmySoldier.SeaBattleship,
			"Key121"
		},
		{
			ArmySoldier.SeaCarrier,
			"Key122"
		},
		{
			ArmySoldier.SeaSubmarine,
			"Key123"
		},
		{
			ArmySoldier.SeaSpecialShip,
			"Key111"
		},
		{
			ArmySoldier.AirTransport,
			"Key1052"
		}
	};

	private Dictionary<DefenceArea, string> _areaName = new Dictionary<DefenceArea, string>
	{
		{
			DefenceArea.PuLuShi,
			"Key1264"
		},
		{
			DefenceArea.XiBoLiYa,
			"Key1265"
		},
		{
			DefenceArea.YaMeiNiJian,
			"Key1266"
		},
		{
			DefenceArea.FuSang,
			"Key1267"
		},
		{
			DefenceArea.GaoLu,
			"Key1268"
		},
		{
			DefenceArea.BuLieDian,
			"Key1269"
		},
		{
			DefenceArea.YaPingLing,
			"Key1270"
		}
	};

	private Dictionary<ArmySpecify, string> _specifyName = new Dictionary<ArmySpecify, string>
	{
		{
			ArmySpecify.Light,
			"Key773"
		},
		{
			ArmySpecify.Medium,
			"Key774"
		},
		{
			ArmySpecify.Heavy,
			"Key775"
		}
	};

	private bool _isChoseType;

	private void Awake()
	{
	}

	public static CardFilter Show()
	{
		CardFilter hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardFilter/CardFilter", -1, string.Empty, isSetSizeZero: true).GetHotComponent<CardFilter>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void InitFilterNode(List<int> cardId, List<int> nowSelectIndexs, int selectSortNode, CallBackobject onConfirm)
	{
		EffectUtils.ShowBlurEffect(gameObject, BG);
		_cardId.AddRange(cardId);
		_nowSelectIndexs = nowSelectIndexs;
		_selectSortNode = selectSortNode;
		_onConfirm = onConfirm;
		Dictionary<ArmyType, int> dictionary = new Dictionary<ArmyType, int>();
		for (int i = 0; i < _allArmyType.Length; i++)
		{
			ArmySoldier[] array = _armyTypeSoldier.get_Item(_allArmyType[i]);
			int parentNode = i + 1;
			for (int j = 0; j < array.Length; j++)
			{
				int count = _filterNodeList.Count;
				CreateFilterNode(ArmyTypeGroups[i], count, CardFilterType.ArmySoldier, CardFilterType.None, CardFilterType.AllSoldier, (int)array[j], parentNode, isSelected: false, _groupNodeUIPath);
			}
		}
		for (int k = 0; k < _areaType.Length; k++)
		{
			CreateFilterNode(TeamGroup, _filterNodeList.Count, CardFilterType.Camp, CardFilterType.None, CardFilterType.AllCamp, (int)_areaType[k], _allCampNodeIndex, isSelected: false, _groupNodeUIPath);
		}
		for (int l = 0; l < _specifyType.Length; l++)
		{
			CreateFilterNode(ArmySpecifyGroup, _filterNodeList.Count, CardFilterType.ArmySpecify, CardFilterType.None, CardFilterType.AllArmySpecify, (int)_specifyType[l], _allArmySpecifyNodeIndex, isSelected: false, _groupNodeUIPath);
		}
		if (_nowSelectIndexs.Count > 0)
		{
			for (int m = 0; m < _nowSelectIndexs.Count; m++)
			{
				_filterNodeItemList.get_Item(_nowSelectIndexs.get_Item(m)).OnSelect();
			}
		}
		ShowSortNode();
	}

	private void CreateFilterNode(Transform parent, int index, CardFilterType filterType, CardFilterType childFilterType, CardFilterType rootType, int filterParamId, int parentNode, bool isSelected, string nodeUIPath)
	{
		FilterNode item = new FilterNode(index, filterType, childFilterType, rootType, filterParamId, parentNode, isSelected);
		_filterNodeList.Add(item);
		CardFilterItemCtrl item2 = CardFilterItemCtrl.GetItem(parent, nodeUIPath);
		item2.Init(index, isSelected, GetName(filterType, filterParamId), isResponseDeselect: true, OnFilterNodeSelected, OnFilterNodeDeselected);
		_filterNodeItemList.Add(item2);
	}

	private void OnFilterNodeSelected(int index)
	{
		FilterNode filterNode = _filterNodeList.get_Item(index);
		filterNode.IsSelected = true;
	}

	private void OnFilterNodeDeselected(int index)
	{
		FilterNode filterNode = _filterNodeList.get_Item(index);
		filterNode.IsSelected = false;
	}

	private void OnSortNodeSelected(int index)
	{
		if (_lastSelectSortNode != -1)
		{
			_sortNodeItemList.get_Item(_lastSelectSortNode).ShowDeselectUI();
		}
		_lastSelectSortNode = index;
		_selectSortNode = index;
	}

	private void ShowSortNode()
	{
		for (int i = 0; i <= 10; i++)
		{
			Transform parent = AttributeGroup;
			if (i <= 1)
			{
				parent = Group;
			}
			CardFilterItemCtrl item = CardFilterItemCtrl.GetItem(parent, _groupNodeUIPath);
			item.Init(i, isInitSelect: false, CardSort.GetConditionNameById(i), isResponseDeselect: false, OnSortNodeSelected, null);
			item.gameObject.SetActive(value: true);
			_sortNodeItemList.Add(item);
		}
		_lastSelectSortNode = _selectSortNode;
		_sortNodeItemList.get_Item(_lastSelectSortNode).ShowSelectUI();
	}

	public string GetName(CardFilterType type, int id)
	{
		switch (type)
		{
		case CardFilterType.ArmySoldier:
			return WMClientLanguage.GetString(_armySoldierName.get_Item((ArmySoldier)id));
		case CardFilterType.ArmyType:
			return WMClientLanguage.GetString(_armyTypeName.get_Item((ArmyType)id));
		case CardFilterType.AllSoldier:
		case CardFilterType.AllArmySpecify:
		case CardFilterType.AllCamp:
			return WMClientLanguage.GetString("Key17");
		case CardFilterType.Camp:
			return WMClientLanguage.GetString(_areaName.get_Item((DefenceArea)id));
		case CardFilterType.ArmySpecify:
			return WMClientLanguage.GetString(_specifyName.get_Item((ArmySpecify)id));
		default:
			Debug.LogError("字符串类未处理");
			return string.Empty;
		}
	}

	public void OnClickConfirm()
	{
		if (_cardId.Count == 0)
		{
			OnClickCancel();
			return;
		}
		_nowSelectIndexs.Clear();
		Dictionary<CardFilterType, List<int>> conditionDic = new Dictionary<CardFilterType, List<int>>();
		for (int i = 0; i < _filterNodeList.Count; i++)
		{
			FilterNode filterNode = _filterNodeList.get_Item(i);
			if (filterNode.IsSelected)
			{
				_nowSelectIndexs.Add(filterNode.Index);
				AddFilterNodeSelectInfoToDic(filterNode.FilterType, filterNode.FilterParamId, conditionDic);
			}
		}
		List<int> cardId = OnFilter(conditionDic);
		OnSort(cardId);
	}

	private void AddFilterNodeSelectInfoToDic(CardFilterType type, int param, Dictionary<CardFilterType, List<int>> conditionDic)
	{
		if (conditionDic.ContainsKey(type))
		{
			conditionDic.get_Item(type).Add(param);
			return;
		}
		conditionDic.Add(type, new List<int>());
		conditionDic.get_Item(type).Add(param);
	}

	private List<int> OnFilter(Dictionary<CardFilterType, List<int>> conditionDic)
	{
		if (conditionDic.Count == 0)
		{
			return _cardId;
		}
		List<int> list = new List<int>();
		_isChoseType = false;
		if (conditionDic.ContainsKey(CardFilterType.ArmyType))
		{
			_isChoseType = true;
			List<int> list2 = conditionDic.get_Item(CardFilterType.ArmyType);
			for (int i = 0; i < _cardId.Count; i++)
			{
				int item = _cardId.get_Item(i);
				CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(_cardId.get_Item(i));
				for (int j = 0; j < cardByCardId.ArmyTypes.Count; j++)
				{
					if (list2.Contains((int)cardByCardId.ArmyTypes.get_Item(j)))
					{
						list.Add(item);
						break;
					}
				}
			}
		}
		if (conditionDic.ContainsKey(CardFilterType.ArmySoldier))
		{
			_isChoseType = true;
			List<int> list3 = conditionDic.get_Item(CardFilterType.ArmySoldier);
			for (int k = 0; k < _cardId.Count; k++)
			{
				int item2 = _cardId.get_Item(k);
				CardBaseModel cardByCardId2 = CardManager.Inst.GetCardByCardId(_cardId.get_Item(k));
				if (list3.Contains((int)cardByCardId2.ArmySoldier) && !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		if (conditionDic.ContainsKey(CardFilterType.Camp))
		{
			List<int> list4 = conditionDic.get_Item(CardFilterType.Camp);
			List<int> list5 = ((!_isChoseType) ? _cardId : list);
			List<int> list6 = new List<int>();
			for (int l = 0; l < list5.Count; l++)
			{
				int item3 = list5.get_Item(l);
				CardBaseModel cardByCardId3 = CardManager.Inst.GetCardByCardId(list5.get_Item(l));
				if (list4.Contains((int)cardByCardId3.DefenceArea) && !list6.Contains(item3))
				{
					list6.Add(item3);
				}
			}
			_isChoseType = true;
			list = list6;
		}
		if (conditionDic.ContainsKey(CardFilterType.ArmySpecify))
		{
			List<int> list7 = conditionDic.get_Item(CardFilterType.ArmySpecify);
			List<int> list8 = ((!_isChoseType) ? _cardId : list);
			List<int> list9 = new List<int>();
			for (int m = 0; m < list8.Count; m++)
			{
				int item4 = list8.get_Item(m);
				CardBaseModel cardByCardId4 = CardManager.Inst.GetCardByCardId(list8.get_Item(m));
				if (list7.Contains((int)cardByCardId4.ArmySpecify) && !list9.Contains(item4))
				{
					list9.Add(item4);
				}
			}
			_isChoseType = true;
			list = list9;
		}
		return list;
	}

	private void OnSort(List<int> cardId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (cardId.Count == 0)
		{
			dictionary.Add("cardList", cardId);
			dictionary.Add("isChoseType", _isChoseType);
			dictionary.Add("sortIndexList", _nowSelectIndexs);
			dictionary.Add("selectSortNode", _selectSortNode);
			if (_onConfirm != null)
			{
				_onConfirm(dictionary);
			}
			OnClickCancel();
			return;
		}
		List<int> list = new List<int>();
		list.Add(0);
		list.Add(1);
		list.Add(14);
		list.Add(10);
		List<int> list2 = list;
		if (list2.Contains(_lastSelectSortNode))
		{
			list2.Remove(_lastSelectSortNode);
			list2.Insert(0, _lastSelectSortNode);
		}
		list2.Insert(0, _lastSelectSortNode);
		CardSort cardSort = new CardSort();
		cardSort.SortCardId(cardId, list2);
		dictionary.Add("cardList", cardId);
		dictionary.Add("isChoseType", _isChoseType);
		dictionary.Add("sortIndexList", _nowSelectIndexs);
		dictionary.Add("selectSortNode", _selectSortNode);
		if (_onConfirm != null)
		{
			_onConfirm(dictionary);
		}
		OnClickCancel();
	}

	public void OnClickCancel()
	{
		HotBehaviour.Destroy(gameObject);
	}
}
