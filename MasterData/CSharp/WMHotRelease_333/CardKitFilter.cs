using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardKitFilter : HotBehaviour
{
	public RawImage BG;

	public Transform Group;

	public Transform[] ArmyTypeGroups;

	public Transform TypeGroup;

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

	private List<KitFilterNode> _filterNodeList = new List<KitFilterNode>();

	private List<CardFilterItemCtrl> _filterNodeItemList = new List<CardFilterItemCtrl>();

	private int _allKitTypeNodeIndex;

	private string _groupNodeUIPath = "ScenePrefabs/CardFilter/GroupFilterItem.prefab";

	private List<int> _kitId = new List<int>();

	private CallBackobject _onConfirm;

	private List<int> _nowSelectIndexs = new List<int>();

	private KitType[] _kitType = new KitType[4]
	{
		KitType.Attack,
		KitType.Defense,
		KitType.Assist,
		KitType.Special
	};

	private Dictionary<int, KitData> _kitDatas;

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

	private bool _isChoseType;

	private bool _isChoseUsed;

	public static CardKitFilter Show()
	{
		CardKitFilter hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardKit/CardKitFilter", -1, string.Empty, isSetSizeZero: true).GetHotComponent<CardKitFilter>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void InitFilterNode(List<int> kitId, Dictionary<int, KitData> kitDatas, List<int> nowSelectIndexs, CallBackobject onConfirm)
	{
		EffectUtils.ShowBlurEffect(gameObject, BG);
		_kitId.AddRange(kitId);
		_nowSelectIndexs = nowSelectIndexs;
		_onConfirm = onConfirm;
		_kitDatas = kitDatas;
		CreateFilterNode(Group, _filterNodeList.Count, CardKitFilterType.IsUsed, CardKitFilterType.None, CardKitFilterType.AllIsUsed, 0, 0, isSelected: false, _groupNodeUIPath);
		for (int i = 0; i < _allArmyType.Length; i++)
		{
			ArmySoldier[] array = _armyTypeSoldier.get_Item(_allArmyType[i]);
			int parentNode = i + 1;
			for (int j = 0; j < array.Length; j++)
			{
				int count = _filterNodeList.Count;
				CreateFilterNode(ArmyTypeGroups[i], count, CardKitFilterType.ArmySoldier, CardKitFilterType.None, CardKitFilterType.AllSoldier, (int)array[j], parentNode, isSelected: false, _groupNodeUIPath);
			}
		}
		for (int k = 0; k < _kitType.Length; k++)
		{
			CreateFilterNode(TypeGroup, _filterNodeList.Count, CardKitFilterType.KitType, CardKitFilterType.None, CardKitFilterType.AllKitType, (int)_kitType[k], _allKitTypeNodeIndex, isSelected: false, _groupNodeUIPath);
		}
		if (_nowSelectIndexs.Count > 0)
		{
			for (int l = 0; l < _nowSelectIndexs.Count; l++)
			{
				_filterNodeItemList.get_Item(_nowSelectIndexs.get_Item(l)).OnSelect();
			}
		}
	}

	private void CreateFilterNode(Transform parent, int index, CardKitFilterType filterType, CardKitFilterType childFilterType, CardKitFilterType rootType, int filterParamId, int parentNode, bool isSelected, string nodeUIPath)
	{
		KitFilterNode item = new KitFilterNode(index, filterType, childFilterType, rootType, filterParamId, parentNode, isSelected);
		_filterNodeList.Add(item);
		CardFilterItemCtrl item2 = CardFilterItemCtrl.GetItem(parent, nodeUIPath);
		item2.Init(index, isSelected, GetName(filterType, filterParamId), isResponseDeselect: true, OnFilterNodeSelected, OnFilterNodeDeselected);
		_filterNodeItemList.Add(item2);
	}

	private void OnFilterNodeSelected(int index)
	{
		KitFilterNode kitFilterNode = _filterNodeList.get_Item(index);
		kitFilterNode.IsSelected = true;
	}

	private void OnFilterNodeDeselected(int index)
	{
		KitFilterNode kitFilterNode = _filterNodeList.get_Item(index);
		kitFilterNode.IsSelected = false;
	}

	public string GetName(CardKitFilterType type, int id)
	{
		switch (type)
		{
		case CardKitFilterType.ArmySoldier:
			return Define.GetArmySoldierName((ArmySoldier)id);
		case CardKitFilterType.ArmyType:
			return WMClientLanguage.GetString(_armyTypeName.get_Item((ArmyType)id));
		case CardKitFilterType.AllIsUsed:
		case CardKitFilterType.AllSoldier:
		case CardKitFilterType.AllKitType:
		case CardKitFilterType.IsUsed:
			return WMClientLanguage.GetString("Key1851");
		case CardKitFilterType.KitType:
			return Define.GetKitTypeName((KitType)id);
		default:
			Debug.LogError("字符串类未处理");
			return string.Empty;
		}
	}

	public void OnClickConfirm()
	{
		_nowSelectIndexs.Clear();
		Dictionary<CardKitFilterType, List<int>> conditionDic = new Dictionary<CardKitFilterType, List<int>>();
		for (int i = 0; i < _filterNodeList.Count; i++)
		{
			KitFilterNode kitFilterNode = _filterNodeList.get_Item(i);
			if (kitFilterNode.IsSelected)
			{
				_nowSelectIndexs.Add(kitFilterNode.Index);
				AddFilterNodeSelectInfoToDic(kitFilterNode.FilterType, kitFilterNode.FilterParamId, conditionDic);
			}
		}
		List<int> kitId = OnFilter(conditionDic);
		OnSort(kitId);
	}

	private void AddFilterNodeSelectInfoToDic(CardKitFilterType type, int param, Dictionary<CardKitFilterType, List<int>> conditionDic)
	{
		if (conditionDic.ContainsKey(type))
		{
			conditionDic.get_Item(type).Add(param);
			return;
		}
		conditionDic.Add(type, new List<int>());
		conditionDic.get_Item(type).Add(param);
	}

	private List<int> OnFilter(Dictionary<CardKitFilterType, List<int>> conditionDic)
	{
		if (conditionDic.Count == 0)
		{
			return _kitId;
		}
		List<int> list = new List<int>();
		_isChoseType = false;
		_isChoseUsed = conditionDic.ContainsKey(CardKitFilterType.IsUsed);
		if (conditionDic.ContainsKey(CardKitFilterType.ArmyType))
		{
			_isChoseType = true;
			List<int> list2 = conditionDic.get_Item(CardKitFilterType.ArmyType);
			for (int i = 0; i < _kitId.Count; i++)
			{
				int item = _kitId.get_Item(i);
				KitData kitData = _kitDatas.get_Item(_kitId.get_Item(i));
				if (list2.Contains((int)kitData.FitArmyType) || kitData.FitArmyType == ArmyType.Undefined)
				{
					list.Add(item);
				}
			}
		}
		if (conditionDic.ContainsKey(CardKitFilterType.ArmySoldier))
		{
			_isChoseType = true;
			List<int> list3 = conditionDic.get_Item(CardKitFilterType.ArmySoldier);
			for (int j = 0; j < _kitId.Count; j++)
			{
				int item2 = _kitId.get_Item(j);
				KitData kitData2 = _kitDatas.get_Item(_kitId.get_Item(j));
				if (list3.Contains((int)kitData2.FitArmySoldier) && !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		if (conditionDic.ContainsKey(CardKitFilterType.KitType))
		{
			List<int> list4 = conditionDic.get_Item(CardKitFilterType.KitType);
			List<int> list5 = ((!_isChoseType) ? _kitId : list);
			List<int> list6 = new List<int>();
			for (int k = 0; k < list5.Count; k++)
			{
				int item3 = list5.get_Item(k);
				KitData kitData3 = _kitDatas.get_Item(_kitId.get_Item(k));
				if (list4.Contains((int)kitData3.Type) && !list6.Contains(item3))
				{
					list6.Add(item3);
				}
			}
			_isChoseType = true;
			list = list6;
		}
		return list;
	}

	private void OnSort(List<int> kitId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("kitList", kitId);
		dictionary.Add("isChoseType", _isChoseType);
		dictionary.Add("_isChoseUsed", _isChoseUsed);
		dictionary.Add("sortIndexList", _nowSelectIndexs);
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
