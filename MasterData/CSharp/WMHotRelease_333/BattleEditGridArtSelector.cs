using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditGridArtSelector : HotBehaviour
{
	public GridLayoutGroup grid;

	public GridLayoutGroup gridDir;

	public ScrollGridAutoSetup autoSetup;

	public ScrollGridAutoSetup autoSetupDir;

	public InputField filter;

	private CallbackVoid _cbClose;

	private BattleEditGridArtType _type;

	private Dictionary<string, Dictionary<string, BattleEditGridArtData>> _dicDatas = new Dictionary<string, Dictionary<string, BattleEditGridArtData>>();

	private BattleEditGridArtDir _curSelectDir;

	private BattleEditGridArtDir _lastSelectDir;

	private Coroutine _initCor;

	private string _cardId;

	private OnSelectGridArtItem _cbSelect;

	public Dropdown armyTypeDropdown;

	public Dropdown armySoldierDropdown;

	public Dropdown armySpecifyDropdown;

	private ArmyType _curArmyType = ArmyType.Undefined;

	private ArmySoldier _curArmySoldier = ArmySoldier.Undefined;

	private ArmySpecify _curArmySpecify = ArmySpecify.Undefined;

	private string[] armyTypeNames = new string[4] { "所有", "海", "陆", "空" };

	private ArmyType[] armyTypes = new ArmyType[4]
	{
		ArmyType.Undefined,
		ArmyType.Sea,
		ArmyType.Land,
		ArmyType.Air
	};

	private string[] armySpecifyNames = new string[4] { "所有", "轻型", "中型", "重型" };

	private ArmySpecify[] armySpecifies = new ArmySpecify[4]
	{
		ArmySpecify.Undefined,
		ArmySpecify.Light,
		ArmySpecify.Medium,
		ArmySpecify.Heavy
	};

	private string[] soldierNames = new string[23]
	{
		"所有", "坦克", "歼击车", "自行火炮", "防空炮", "维修车", "战斗机", "攻击机", "轰炸机", "特殊空中单位",
		"驱逐舰", "巡航舰", "战列舰", "航母", "潜艇", "特殊舰艇", "特殊地面单位", "指挥车", "炮台", "司令官",
		"运输机", "地形车", "人形单位"
	};

	private ArmySoldier[] armySoldiers = new ArmySoldier[23]
	{
		ArmySoldier.Undefined,
		ArmySoldier.LandTanks,
		ArmySoldier.LandCar,
		ArmySoldier.LandSelfGun,
		ArmySoldier.LandAntiAirGun,
		ArmySoldier.RepairVehicle,
		ArmySoldier.AirFighter,
		ArmySoldier.AirAttacker,
		ArmySoldier.AirBomber,
		ArmySoldier.AirSpecialUnit,
		ArmySoldier.SeaDestroyer,
		ArmySoldier.SeaCruiser,
		ArmySoldier.SeaBattleship,
		ArmySoldier.SeaCarrier,
		ArmySoldier.SeaSubmarine,
		ArmySoldier.SeaSpecialShip,
		ArmySoldier.LandSpecialUnit,
		ArmySoldier.CommandVehicle,
		ArmySoldier.Barbette,
		ArmySoldier.Commander,
		ArmySoldier.AirTransport,
		ArmySoldier.TerrainVehicle,
		ArmySoldier.Humanoid
	};

	private void OnEnable()
	{
		HideOtherMeshs(isHide: true);
		filter.onValueChanged.AddListener(CardFilterByInput);
		armyTypeDropdown.onValueChanged.AddListener(OnArmyTypeChanged);
		armySoldierDropdown.onValueChanged.AddListener(OnArmySoldierChanged);
		armySpecifyDropdown.onValueChanged.AddListener(OnArmySpecifyChanged);
	}

	private void OnDisable()
	{
		HideOtherMeshs(isHide: false);
		filter.onValueChanged.RemoveAllListeners();
		armyTypeDropdown.onValueChanged.RemoveAllListeners();
		armySoldierDropdown.onValueChanged.RemoveAllListeners();
		armySpecifyDropdown.onValueChanged.RemoveAllListeners();
	}

	private void HideOtherMeshs(bool isHide)
	{
		if (!(MapGridLayout.inst == null))
		{
			TextMesh[] componentsInChildren = MapGridLayout.inst.gameObject.GetComponentsInChildren<TextMesh>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].color = new Color(componentsInChildren[i].color.r, componentsInChildren[i].color.g, componentsInChildren[i].color.b, (!isHide) ? 1f : 0f);
			}
			List<BattleEditMapPointUnit> lstMonsterPoints = BattleEditMapGridLayoutExt.inst.lstMonsterPoints;
			for (int j = 0; j < lstMonsterPoints.Count; j++)
			{
				lstMonsterPoints.get_Item(j).gameObject.SetActive(!isHide);
			}
		}
	}

	public void SetRenderQueue()
	{
		BattleEditGridArtItem[] hotComponentsInChildren = gameObject.GetHotComponentsInChildren<BattleEditGridArtItem>();
		for (int i = 0; i < hotComponentsInChildren.Length; i++)
		{
			GameObject itemGo = hotComponentsInChildren[i].itemGo;
			if (itemGo == null)
			{
				continue;
			}
			SkeletonMecanim[] componentsInChildren = itemGo.GetComponentsInChildren<SkeletonMecanim>();
			MeshRenderer[] componentsInChildren2 = itemGo.GetComponentsInChildren<MeshRenderer>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].enabled = false;
			}
			for (int k = 0; k < componentsInChildren2.Length; k++)
			{
				Material[] materials = componentsInChildren2[k].materials;
				for (int l = 0; l < materials.Length; l++)
				{
					materials[l].renderQueue = 3005;
				}
			}
		}
	}

	public static BattleEditGridArtSelector Show(Transform parent, BattleEditGridArtType type, Dictionary<string, BattleEditGridArtData> datas, string curId, bool needDir, OnSelectGridArtItem cbSelect, CallbackVoid cbClose = null)
	{
		BattleEditGridArtSelector ctrl = LogicUtils.AddChild<BattleEditGridArtSelector>(parent, "UIPrefabsScenes/BattleEditScene/BattleEditGridArtSelector", -1, string.Empty);
		ctrl._cbClose = cbClose;
		ctrl.Init(type, datas, curId, needDir, (BattleEditGridArtData data) =>
		{
			ctrl.DestroySelf();
			cbSelect(data);
		});
		return ctrl;
	}

	private void Init(BattleEditGridArtType type, Dictionary<string, BattleEditGridArtData> datas, string curId, bool needDir, OnSelectGridArtItem cbSelect)
	{
		_type = type;
		if (_type == BattleEditGridArtType.Card)
		{
			filter.transform.parent.gameObject.SetActive(value: true);
			InitOptions(armySoldierDropdown, soldierNames);
			InitOptions(armyTypeDropdown, armyTypeNames);
			InitOptions(armySpecifyDropdown, armySpecifyNames);
		}
		grid.transform.localPosition += new Vector3(0f, 0f, -30f);
		_dicDatas.Clear();
		string text = null;
		string text2 = null;
		foreach (KeyValuePair<string, BattleEditGridArtData> data in datas)
		{
			try
			{
				string subPath = data.Value.subPath;
				string text3 = (needDir ? Path.GetDirectoryName(subPath).Replace("\\", "/") : "NO_DIR");
				if (!_dicDatas.ContainsKey(text3))
				{
					_dicDatas.set_Item(text3, new Dictionary<string, BattleEditGridArtData>());
				}
				_dicDatas.get_Item(text3).set_Item(data.Key, data.Value);
				if (text2 == null)
				{
					text2 = text3;
				}
				if (text == null && data.Value.id == curId)
				{
					text = text3;
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("配置错误：" + data.Value.id + "  错误信息：" + ex.Message);
			}
		}
		if (text2 == null)
		{
			Debug.LogError("没有任何可选项！");
			return;
		}
		string text4 = Cookie.GetPublic("LastSelectDir_" + _type, string.Empty);
		if (text4 != string.Empty)
		{
			text = text4;
		}
		if (text == null || !_dicDatas.ContainsKey(text))
		{
			text = text2;
		}
		if (_dicDatas.Count > 1)
		{
			foreach (KeyValuePair<string, Dictionary<string, BattleEditGridArtData>> dicData in _dicDatas)
			{
				string key = dicData.Key;
				BattleEditGridArtDir battleEditGridArtDir = CreateDirChild(dicData.Key, curId, cbSelect);
				autoSetupDir.RefreshGrid();
				if (key == text)
				{
					battleEditGridArtDir.Selected(isSelect: true);
					_lastSelectDir = battleEditGridArtDir;
				}
			}
		}
		else
		{
			autoSetupDir.gameObject.SetActive(value: false);
		}
		_initCor = StartCoroutine(RefreshItems(text, curId, cbSelect));
	}

	private BattleEditGridArtDir CreateDirChild(string subDirPath, string curId, OnSelectGridArtItem cbSelect)
	{
		return BattleEditGridArtDir.Show(gridDir.transform, subDirPath, (BattleEditGridArtDir dirCtrl) =>
		{
			if (_lastSelectDir != null)
			{
				_lastSelectDir.Selected(isSelect: false);
				_lastSelectDir = dirCtrl;
			}
			dirCtrl.Selected(isSelect: true);
			Cookie.SetPublic("LastSelectDir_" + _type, dirCtrl.subDirPath);
			StartCoroutine(RefreshItems(dirCtrl.subDirPath, curId, cbSelect));
		});
	}

	private IEnumerator RefreshItems(string subDirPath, string curId, OnSelectGridArtItem cbSelect)
	{
		_cbSelect = cbSelect;
		_cardId = curId;
		LogicUtils.ClearAllOldContents(grid.transform, true);
		foreach (KeyValuePair<string, BattleEditGridArtData> kv in _dicDatas.get_Item(subDirPath))
		{
			BattleEditGridArtItem newItem = BattleEditGridArtItem.Show(_type, grid.transform, kv.Value, cbSelect);
			if (kv.Value.id == curId)
			{
				newItem.Selected();
			}
			autoSetup.RefreshGrid();
			yield return 0;
		}
		SetRenderQueue();
	}

	private bool CheckFilter(BattleEditGridArtData artData)
	{
		string text = filter.text;
		if (artData.id.Contains(text.ToLower()) || artData.subPath.ToLower().Contains(text.ToLower()) || BattleEditGridArtItem.GetNumberBasicByCardId(int.Parse(artData.id)).ToLower().Contains(text.ToLower()))
		{
			return true;
		}
		return false;
	}

	private void CardFilterByInput(string input)
	{
		if (_initCor != null)
		{
			StopCoroutine(_initCor);
			_initCor = null;
		}
		Dictionary<string, BattleEditGridArtData> dictionary = new Dictionary<string, BattleEditGridArtData>();
		foreach (KeyValuePair<string, BattleEditGridArtData> item in _dicDatas.get_Item(string.Empty))
		{
			if (CheckFilter(item.Value))
			{
				dictionary.set_Item(item.Key, item.Value);
			}
		}
		RefreshItemsForCardFilter(dictionary, _cardId);
	}

	private void RefreshItemsForCardFilter(Dictionary<string, BattleEditGridArtData> _dicCardFilter, string curId)
	{
		LogicUtils.ClearAllOldContents(grid.transform, true);
		foreach (KeyValuePair<string, BattleEditGridArtData> item in _dicCardFilter)
		{
			BattleEditGridArtItem battleEditGridArtItem = BattleEditGridArtItem.Show(_type, grid.transform, item.Value, _cbSelect);
			if (item.Value.id == curId)
			{
				battleEditGridArtItem.Selected();
			}
		}
		autoSetup.RefreshGrid();
		SetRenderQueue();
	}

	private void OnArmyTypeChanged(int index)
	{
		_curArmyType = armyTypes[index];
		CardFilterBySoldier();
	}

	private void OnArmySoldierChanged(int index)
	{
		_curArmySoldier = armySoldiers[index];
		CardFilterBySoldier();
	}

	private void OnArmySpecifyChanged(int index)
	{
		_curArmySpecify = armySpecifies[index];
		CardFilterBySoldier();
	}

	private void CardFilterBySoldier()
	{
		if (_initCor != null)
		{
			StopCoroutine(_initCor);
			_initCor = null;
		}
		Dictionary<string, BattleEditGridArtData> dictionary = new Dictionary<string, BattleEditGridArtData>();
		foreach (KeyValuePair<string, BattleEditGridArtData> item in _dicDatas.get_Item(string.Empty))
		{
			int num = int.Parse(item.Value.id);
			bool flag = true;
			IReadOnlyDictionary<string, string> readOnlyDictionary = ((num >= 10000) ? LogicCache.DicMonsterConfig.get_Item(num) : LogicCache.DicCardConfig.get_Item(num));
			if (_curArmyType != ArmyType.Undefined)
			{
				ArmyType armyType = (ArmyType)int.Parse(readOnlyDictionary.get_Item("army_type"));
				flag = armyType == _curArmyType;
			}
			if (flag && _curArmySoldier != ArmySoldier.Undefined)
			{
				ArmySoldier armySoldier = (ArmySoldier)int.Parse(readOnlyDictionary.get_Item("army_soldier"));
				flag = armySoldier == _curArmySoldier;
			}
			if (flag && _curArmySpecify != ArmySpecify.Undefined)
			{
				ArmySpecify armySpecify = (ArmySpecify)int.Parse(readOnlyDictionary.get_Item("army_specify"));
				flag = armySpecify == _curArmySpecify;
			}
			if (flag)
			{
				dictionary.set_Item(item.Key, item.Value);
			}
		}
		RefreshItemsForCardFilter(dictionary, _cardId);
	}

	private void InitOptions(Dropdown dorpDown, string[] names)
	{
		dorpDown.ClearOptions();
		List<Dropdown.OptionData> list = new List<Dropdown.OptionData>();
		for (int i = 0; i < names.Length; i++)
		{
			Dropdown.OptionData item = new Dropdown.OptionData(names[i]);
			list.Add(item);
		}
		dorpDown.AddOptions(list);
	}

	public void OnClickMask()
	{
		DestroySelf();
	}

	public void DestroySelf()
	{
		UnityEngine.Object.Destroy(gameObject);
		if (_cbClose != null)
		{
			_cbClose();
		}
	}
}
