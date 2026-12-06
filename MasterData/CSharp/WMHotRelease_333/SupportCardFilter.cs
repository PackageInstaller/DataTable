using System.Collections.Generic;
using UnityEngine;

public class SupportCardFilter : HotBehaviour
{
	public Transform[] ArmyTypeGroups;

	public Transform TeamGroup;

	public Transform ArmySpecifyGroup;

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

	private List<FilterNode> _filterNodeList = new List<FilterNode>();

	private int _allCampNodeIndex;

	private int _allArmySpecifyNodeIndex;

	private string _groupNodeUIPath = "ScenePrefabs/CardGroupV2/CardGroupFilterItem.prefab";

	private List<int> _nowSelectIndexs = new List<int>();

	private CallBackDic _onConfirm;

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

	public void InitFilterNode(CallBackDic onConfirm)
	{
		_onConfirm = onConfirm;
		Dictionary<ArmyType, int> dictionary = new Dictionary<ArmyType, int>();
		_filterNodeList.Clear();
		for (int i = 0; i < _allArmyType.Length; i++)
		{
			ArmySoldier[] array = _armyTypeSoldier.get_Item(_allArmyType[i]);
			int parentNode = i + 1;
			ArmyTypeGroups[i].DestroyAllChildren();
			for (int j = 0; j < array.Length; j++)
			{
				int count = _filterNodeList.Count;
				CreateFilterNode(ArmyTypeGroups[i], count, CardFilterType.ArmySoldier, CardFilterType.None, CardFilterType.AllSoldier, (int)array[j], parentNode, isSelected: false, _groupNodeUIPath);
			}
		}
		TeamGroup.DestroyAllChildren();
		for (int k = 0; k < _areaType.Length; k++)
		{
			CreateFilterNode(TeamGroup, _filterNodeList.Count, CardFilterType.Camp, CardFilterType.None, CardFilterType.AllCamp, (int)_areaType[k], _allCampNodeIndex, isSelected: false, _groupNodeUIPath);
		}
		ArmySpecifyGroup.DestroyAllChildren();
		for (int l = 0; l < _specifyType.Length; l++)
		{
			CreateFilterNode(ArmySpecifyGroup, _filterNodeList.Count, CardFilterType.ArmySpecify, CardFilterType.None, CardFilterType.AllArmySpecify, (int)_specifyType[l], _allArmySpecifyNodeIndex, isSelected: false, _groupNodeUIPath);
		}
	}

	public void CreateFilterNode(Transform parent, int index, CardFilterType filterType, CardFilterType childFilterType, CardFilterType rootType, int filterParamId, int parentNode, bool isSelected, string nodeUIPath)
	{
		FilterNode item = new FilterNode(index, filterType, childFilterType, rootType, filterParamId, parentNode, isSelected);
		_filterNodeList.Add(item);
		CardFilterItemCtrl item2 = CardFilterItemCtrl.GetItem(parent, nodeUIPath);
		item2.Init(index, isSelected, GetName(filterType, filterParamId), isResponseDeselect: true, OnFilterNodeSelected, OnFilterNodeDeselected);
	}

	private void OnFilterNodeSelected(int index)
	{
		FilterNode filterNode = _filterNodeList.get_Item(index);
		filterNode.IsSelected = true;
		OnClickConfirm();
	}

	private void OnFilterNodeDeselected(int index)
	{
		FilterNode filterNode = _filterNodeList.get_Item(index);
		filterNode.IsSelected = false;
		OnClickConfirm();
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
		Dictionary<CardFilterType, List<int>> conditionDic = new Dictionary<CardFilterType, List<int>>();
		for (int i = 0; i < _filterNodeList.Count; i++)
		{
			FilterNode filterNode = _filterNodeList.get_Item(i);
			if (filterNode.IsSelected)
			{
				AddFilterNodeSelectInfoToDic(filterNode.FilterType, filterNode.FilterParamId, conditionDic);
			}
		}
		Dictionary<string, object> dic = OnFilter(conditionDic);
		if (_onConfirm != null)
		{
			_onConfirm(dic);
		}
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

	private Dictionary<string, object> OnFilter(Dictionary<CardFilterType, List<int>> conditionDic)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<DefenceArea> list = new List<DefenceArea>();
		List<ArmySpecify> list2 = new List<ArmySpecify>();
		List<ArmySoldier> list3 = new List<ArmySoldier>();
		if (conditionDic.ContainsKey(CardFilterType.ArmySoldier))
		{
			List<int> list4 = conditionDic.get_Item(CardFilterType.ArmySoldier);
			for (int i = 0; i < list4.Count; i++)
			{
				list3.Add((ArmySoldier)list4.get_Item(i));
			}
		}
		if (conditionDic.ContainsKey(CardFilterType.Camp))
		{
			List<int> list5 = conditionDic.get_Item(CardFilterType.Camp);
			for (int j = 0; j < list5.Count; j++)
			{
				list.Add((DefenceArea)list5.get_Item(j));
			}
		}
		if (conditionDic.ContainsKey(CardFilterType.ArmySpecify))
		{
			List<int> list6 = conditionDic.get_Item(CardFilterType.ArmySpecify);
			for (int k = 0; k < list6.Count; k++)
			{
				list2.Add((ArmySpecify)list6.get_Item(k));
			}
		}
		dictionary.Add("areaList", list);
		dictionary.Add("specialList", list2);
		dictionary.Add("soldierList", list3);
		return dictionary;
	}
}
