using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditGridSetting : HotBehaviour
{
	public GameObject goContentGrid;

	public Text textTips;

	public Text textPos;

	public GameObject goMerge;

	public QtumToggle toggleEnableForm;

	public Text faceToText;

	public QtumToggle toggleIsOriginPos;

	public QtumToggle toggleIsMirror;

	public InputField inputAreaId;

	public InputField inputRoomId;

	public InputField inputPosY;

	public Button btnSelectMonster;

	public Button btnSelectDecoration;

	public InputField inputHeightLevel;

	public BattleEditExtraPrefabSetting extraGDSetting;

	public BattleEditExtraPrefabSettingForLogic extraGDSettingForLogic;

	public GameObject addGridEffectAnchor;

	public GameObject[] HideForArtType;

	public GameObject[] HideForLogicType;

	public QtumToggle toggleCameraCenter;

	public Text slopeDirText;

	public InputField inputSlopeAngle;

	public InputField inputSlopeOffset;

	public InputField inputSlopeOffsetX;

	public GameObject slopeInfoAnchor;

	public Slider slopeAngleSlider;

	public Slider slopeOffsetForwardSlider;

	public Slider slopeOffsetXSlider;

	private List<MapGridItemCtrl> _items = new List<MapGridItemCtrl>();

	private List<MapGridItemCtrl> _lstTempSelecting;

	private List<BattleEditExtraGDTag> _extraGDTags = new List<BattleEditExtraGDTag>();

	private string[] dirStr = new string[5] { "无", "朝左", "朝右", "朝上", "朝下" };

	private BattleEditLogicEffectSelectCtrl _logicEffectSelectCtrl;

	private List<BattleEditLogicEffectTagCtrl> _effectTags = new List<BattleEditLogicEffectTagCtrl>();

	private GameObject _labelAfterDestroy;

	public List<MapGridItemCtrl> items
	{
		[CompilerGenerated]
		get
		{
			return _items;
		}
	}

	public bool isOld { get; set; }

	public static Dictionary<string, BattleEditGridArtData> GetArtDatasV2()
	{
		string path = "./ResourcesHot/UIPrefabsInMap/Scene/Grid";
		string dirPath = Path.Combine(Application.dataPath, path);
		Dictionary<string, BattleEditGridArtData> datas = new Dictionary<string, BattleEditGridArtData>();
		WMUtilFile.ProcessAllFiles(dirPath, (string assetPath) =>
		{
			if (assetPath.EndsWith(".prefab"))
			{
				assetPath = assetPath.Replace("\\", "/");
				string text = assetPath.Substring(assetPath.IndexOf("/ResourcesHot/") + "/ResourcesHot/".Length);
				string subPathByResPathV = BattleEditGridArtData.GetSubPathByResPathV2(text);
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
				datas.set_Item(subPathByResPathV, new BattleEditGridArtData(BattleEditGridArtType.Grid, subPathByResPathV, fileNameWithoutExtension, text));
			}
			return true;
		}, isAsset: true);
		return datas;
	}

	public void RefreshSelectOne(MapGridItemCtrl item, bool withCtrl)
	{
		bool isDelete = withCtrl && _items.Contains(item);
		RefreshSelect(new List<MapGridItemCtrl> { item }, withCtrl, isDelete);
	}

	public void RefreshSelect(List<MapGridItemCtrl> inItems, bool withCtrl, bool isDelete = false)
	{
		BattleEditScene.inst.monsterSetting.DeSelectLastMonster();
		RefreshSelectGrids(inItems, withCtrl, isDelete);
	}

	public void ClearSelect()
	{
		BattleEditScene.inst.monsterSetting.DeSelectLastMonster();
		RefreshSelectGrids(_items, withCtrl: true, isDelete: true);
	}

	private void RefreshSelectGrids(List<MapGridItemCtrl> inItems, bool withCtrl, bool isDelete = false)
	{
		if (withCtrl)
		{
			if (isDelete)
			{
				for (int i = 0; i < inItems.Count; i++)
				{
					if (_items.Contains(inItems.get_Item(i)))
					{
						BattleEditUtils.ClearGridColor(inItems.get_Item(i));
						_items.Remove(inItems.get_Item(i));
						i--;
					}
				}
			}
			else
			{
				for (int j = 0; j < inItems.Count; j++)
				{
					if (!_items.Contains(inItems.get_Item(j)))
					{
						_items.Add(inItems.get_Item(j));
					}
				}
			}
		}
		else
		{
			if (_items.Count > 0)
			{
				for (int k = 0; k < _items.Count; k++)
				{
					if (!(_items.get_Item(k).gameObject == null))
					{
						BattleEditUtils.ClearGridColor(_items.get_Item(k));
					}
				}
			}
			_items = inItems;
		}
		RefreshUI();
	}

	public void RefreshUI()
	{
		if (_items.Count == 0)
		{
			goContentGrid.SetActive(value: false);
			textTips.gameObject.SetActive(value: true);
			textTips.text = "请选择格子";
			extraGDSetting.gameObject.SetActive(value: false);
			extraGDSettingForLogic.gameObject.SetActive(value: false);
			return;
		}
		MakeDifferentByEditType();
		RefreshGridEffects();
		BattleEditScene.inst.gridEffectPreviewCtrl.Init();
		goContentGrid.SetActive(value: true);
		textTips.gameObject.SetActive(value: false);
		BattleEditUtils.ClearAllColor();
		for (int i = 0; i < _items.Count; i++)
		{
			BattleEditUtils.SetGridEnableColor(_items.get_Item(i));
		}
		MapGridItemCtrl firstItem = _items.get_Item(0);
		if (_items.Count == 1)
		{
			textPos.text = "(" + firstItem.data.pos.x + "," + firstItem.data.pos.y + ")";
			goMerge.SetActive(value: false);
		}
		else
		{
			MapGridItemCtrl mapGridItemCtrl = _items.get_Item(_items.Count - 1);
			textPos.text = _items.Count + "个";
		}
		addGridEffectAnchor.SetActive(firstItem.data.elementId == "-1");
		RefreshFaceTo(firstItem.data.faceTo);
		RefreshToggle(toggleEnableForm, "enableForm", firstItem.data.enableForm, () =>
		{
			if (_items.Count != 0)
			{
				FaceTo faceTo = FaceTo.Right;
				for (int j = 0; j < _items.Count; j++)
				{
					_items.get_Item(j).data.faceTo = faceTo;
				}
				RefreshFaceTo(faceTo);
			}
		});
		RefreshToggle(toggleIsOriginPos, "isOriginPos", firstItem.data.isOriginPos);
		RefreshToggle(toggleIsMirror, "isMirror", firstItem.data.isMirror, () =>
		{
			for (int j = 0; j < _items.Count; j++)
			{
				Vector3 localScale = ((!firstItem.data.isMirror) ? Vector3.one : new Vector3(-1f, 1f, 1f));
				_items.get_Item(j).gameObject.transform.localScale = localScale;
			}
		});
		RefreshToggle(toggleCameraCenter, "isCameraCenter", firstItem.data.isCameraCenter, () =>
		{
			foreach (KeyValuePair<int, MapGridItemCtrl> lstItem in MapGridLayout.inst.lstItems)
			{
				lstItem.Value.data.isCameraCenter = false;
			}
			if (toggleCameraCenter.isOn)
			{
				firstItem.data.isCameraCenter = true;
			}
		});
		RefreshInput(inputAreaId, "groupId", firstItem.data.groupId + string.Empty);
		RefreshInput(inputRoomId, "roomId", firstItem.data.roomId + string.Empty);
		inputSlopeAngle.text = _items.get_Item(0).data.slopeAngle.ToString();
		inputSlopeAngle.onEndEdit.AddListener((string str) =>
		{
			RefreshSlopeAngle(float.Parse(str));
		});
		slopeAngleSlider.value = _items.get_Item(0).data.slopeAngle / 90f;
		slopeAngleSlider.onValueChanged.AddListener((float var) =>
		{
			float angle = Mathf.Lerp(0f, 90f, var);
			RefreshSlopeAngle(angle);
		});
		inputSlopeOffset.text = _items.get_Item(0).data.slopeOffsetForward.ToString("0.00");
		inputSlopeOffset.onEndEdit.AddListener((string str) =>
		{
			RefreshSlopeOffset(float.Parse(str));
		});
		slopeOffsetForwardSlider.value = _items.get_Item(0).data.slopeOffsetForward + 0.5f;
		slopeOffsetForwardSlider.onValueChanged.AddListener((float var) =>
		{
			float offset = Mathf.Lerp(-0.5f, 0.5f, var);
			RefreshSlopeOffset(offset);
		});
		inputSlopeOffsetX.text = _items.get_Item(0).data.slopeOffsetX.ToString("0.00");
		inputSlopeOffsetX.onEndEdit.AddListener((string str) =>
		{
			RefreshSlopeOffsetX(float.Parse(str));
		});
		slopeOffsetXSlider.value = _items.get_Item(0).data.slopeOffsetX + 0.5f;
		slopeOffsetXSlider.onValueChanged.AddListener((float var) =>
		{
			float offset = Mathf.Lerp(-0.5f, 0.5f, var);
			RefreshSlopeOffsetX(offset);
		});
		RefreshYOffset();
		RefreshHeightLevel();
		btnSelectMonster.interactable = !BattleEditScene.inst.HasMoster(_items.get_Item(0).gridPos);
		btnSelectDecoration.interactable = !BattleEditScene.inst.HasDecoration(_items.get_Item(0).gridPos);
		RefreshExtraGDTag();
		RefreshSlopeInfo(_items.get_Item(0).data.slopeDir);
	}

	private void MakeDifferentByEditType()
	{
		if (BattleEditScene.inst.editType == BattleEditScene.EditType.Art)
		{
			for (int i = 0; i < HideForArtType.Length; i++)
			{
				HideForArtType[i].SetActive(value: false);
			}
			for (int j = 0; j < HideForLogicType.Length; j++)
			{
				HideForLogicType[j].SetActive(value: true);
			}
		}
		else if (BattleEditScene.inst.editType == BattleEditScene.EditType.Logic)
		{
			for (int k = 0; k < HideForLogicType.Length; k++)
			{
				HideForLogicType[k].SetActive(value: false);
			}
			for (int l = 0; l < HideForArtType.Length; l++)
			{
				HideForArtType[l].SetActive(value: true);
			}
		}
	}

	private void OnEnable()
	{
		inputPosY.onEndEdit.AddListener(OnPosInputYChanged);
		inputHeightLevel.onEndEdit.AddListener(OnHeightLevelChanged);
		RefreshUI();
	}

	private void OnDisable()
	{
		inputPosY.onEndEdit.RemoveListener(OnPosInputYChanged);
		inputHeightLevel.onEndEdit.RemoveListener(OnHeightLevelChanged);
	}

	public void TempSelecting(List<MapGridItemCtrl> inItems, bool firstCall)
	{
		if (!firstCall && _lstTempSelecting != null)
		{
			for (int i = 0; i < _lstTempSelecting.Count; i++)
			{
				if (!_items.Contains(_lstTempSelecting.get_Item(i)))
				{
					BattleEditUtils.ClearGridColor(_lstTempSelecting.get_Item(i));
				}
			}
		}
		for (int j = 0; j < inItems.Count; j++)
		{
			if (!_items.Contains(inItems.get_Item(j)))
			{
				BattleEditUtils.SetGridEnableColor(inItems.get_Item(j));
			}
		}
		_lstTempSelecting = inItems;
	}

	public void Clear()
	{
		_items.Clear();
		RefreshUI();
	}

	public void OnClickSelectNewArt()
	{
		isOld = false;
		string curId = ((_items.Count != 1) ? string.Empty : _items.get_Item(0).data.path);
		Dictionary<string, BattleEditGridArtData> artDatasV = GetArtDatasV2();
		BattleEditGridArtSelectorV2.Show(BattleEditScene.inst.transform, BattleEditGridArtType.Grid, artDatasV, curId, needDir: true, (BattleEditGridArtData data) =>
		{
			BattleEditScene.inst.MarkBeforeEdit();
			for (int i = 0; i < _items.Count; i++)
			{
				_items.get_Item(i).data.path = data.subPath;
				_items.get_Item(i).RefreshGrid();
				_items.get_Item(i).RefreshTips();
				BattleEditUtils.SetGridEnableColor(_items.get_Item(i));
			}
		});
	}

	public void OnClickSelectMonster()
	{
		if (!BattleEditScene.inst.HasMoster(_items.get_Item(0).gridPos))
		{
			GridVector curPos = _items.get_Item(0).data.pos;
			string empty = string.Empty;
			Dictionary<string, BattleEditGridArtData> enemyCardArtDatas = BattleEditUtils.GetEnemyCardArtDatas();
			BattleEditGridArtSelector.Show(BattleEditScene.inst.transform, BattleEditGridArtType.Card, enemyCardArtDatas, empty, needDir: true, (BattleEditGridArtData selectData) =>
			{
				BattleEditScene.inst.monsterSetting.AddMonster(curPos, selectData, isMonster: true);
			});
		}
	}

	public void OnClickSelectFriends()
	{
		if (!BattleEditScene.inst.HasMoster(_items.get_Item(0).gridPos))
		{
			GridVector curPos = _items.get_Item(0).data.pos;
			string empty = string.Empty;
			Dictionary<string, BattleEditGridArtData> friendCardArtDatas = BattleEditUtils.GetFriendCardArtDatas();
			BattleEditGridArtSelector.Show(BattleEditScene.inst.transform, BattleEditGridArtType.Card, friendCardArtDatas, empty, needDir: true, (BattleEditGridArtData selectData) =>
			{
				BattleEditScene.inst.monsterSetting.AddMonster(curPos, selectData, isMonster: false);
			});
		}
	}

	public void OnClickMerge()
	{
		AlertManager.ShowMini("开发中...");
	}

	private void RefreshToggle(QtumToggle toggle, string fieldName, bool firstVlue, CallBackVoid onChanged = null)
	{
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		FieldInfo field = typeof(MapGridItemData).GetField(fieldName, bindingAttr);
		if (field == null)
		{
			Debug.LogError("没有找到成员变量：" + fieldName);
			return;
		}
		toggle.onValueChanged.RemoveAllListeners();
		for (int i = 0; i < _items.Count; i++)
		{
			if (i == 0 || toggle.GetValue() != QtumBool.YesAndNo)
			{
				if ((bool)field.GetValue(_items.get_Item(i).data) == firstVlue)
				{
					toggle.SetValue((!firstVlue) ? QtumBool.No : QtumBool.Yes);
				}
				else
				{
					toggle.SetValue(QtumBool.YesAndNo);
				}
			}
		}
		ProcessListener(toggle, field, onChanged);
	}

	private void ProcessListener(QtumToggle toggle, FieldInfo field, CallBackVoid onChanged = null)
	{
		toggle.onValueChanged.AddListener((bool bValue) =>
		{
			toggle.onValueChanged.RemoveAllListeners();
			BattleEditScene.inst.MarkBeforeEdit();
			toggle.SetValue((!bValue) ? QtumBool.No : QtumBool.Yes);
			ProcessListener(toggle, field, onChanged);
			for (int i = 0; i < _items.Count; i++)
			{
				field.SetValue(_items.get_Item(i).data, bValue);
				_items.get_Item(i).RefreshTips();
			}
			onChanged?.Invoke();
		});
	}

	private void RefreshInput(InputField input, string fieldName, string firstValue, CallBackVoid onChanged = null)
	{
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		FieldInfo field = typeof(MapGridItemData).GetField(fieldName, bindingAttr);
		if (field == null)
		{
			Debug.LogError("没有找到成员变量：" + fieldName);
			return;
		}
		input.onEndEdit.RemoveAllListeners();
		for (int i = 0; i < _items.Count; i++)
		{
			if (i == 0 || !(input.text == "-"))
			{
				if (string.Concat(field.GetValue(_items.get_Item(i).data), string.Empty) == firstValue)
				{
					input.text = firstValue;
				}
				else
				{
					input.text = "-";
				}
			}
		}
		ProcessListener(input, field, onChanged);
	}

	private void ProcessListener(InputField input, FieldInfo field, CallBackVoid onChanged = null)
	{
		input.onEndEdit.AddListener((string strValue) =>
		{
			int result = 0;
			if (int.TryParse(strValue, out result))
			{
				BattleEditScene.inst.MarkBeforeEdit();
				for (int i = 0; i < _items.Count; i++)
				{
					field.SetValue(_items.get_Item(i).data, result);
				}
				Dictionary<int, MapGridItemCtrl> lstItems = BattleEditScene.inst.gridCtrl.lstItems;
				foreach (KeyValuePair<int, MapGridItemCtrl> item in lstItems)
				{
					item.Value.RefreshTips();
				}
				onChanged?.Invoke();
			}
		});
	}

	private void RefreshFaceTo(FaceTo faceTo)
	{
		faceToText.text = ((faceTo != FaceTo.Right) ? "朝左" : "朝右");
	}

	public void OnClickChangeFaceTo()
	{
		if (_items.Count != 0)
		{
			FaceTo faceTo = ((_items.get_Item(0).data.faceTo == FaceTo.Right) ? FaceTo.Left : FaceTo.Right);
			for (int i = 0; i < _items.Count; i++)
			{
				_items.get_Item(i).data.faceTo = faceTo;
			}
			RefreshFaceTo(faceTo);
		}
	}

	private void RefreshYOffset()
	{
		inputPosY.text = _items.get_Item(0).data.yOffset.ToString();
	}

	private void OnPosInputYChanged(string input)
	{
		for (int i = 0; i < _items.Count; i++)
		{
			_items.get_Item(i).data.yOffset = float.Parse(input);
			_items.get_Item(i).RefreshGrid();
		}
	}

	private void RefreshHeightLevel()
	{
		inputHeightLevel.text = _items.get_Item(0).data.heightLevel.ToString();
	}

	private void OnHeightLevelChanged(string input)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		for (int i = 0; i < _items.Count; i++)
		{
			int heightLevel = int.Parse(input);
			_items.get_Item(i).data.heightLevel = heightLevel;
			_items.get_Item(i).RefreshGrid();
		}
	}

	public void AddHeightLevel()
	{
		int num = ++_items.get_Item(0).data.heightLevel;
		inputHeightLevel.text = num.ToString();
		OnHeightLevelChanged(inputHeightLevel.text);
	}

	public void SubHeightLevel()
	{
		int num = --_items.get_Item(0).data.heightLevel;
		inputHeightLevel.text = num.ToString();
		OnHeightLevelChanged(inputHeightLevel.text);
	}

	public void Rotate()
	{
		for (int i = 0; i < _items.Count; i++)
		{
			_items.get_Item(i).data.yRotate++;
			_items.get_Item(i).data.yRotate %= 4;
			_items.get_Item(i).gameObject.transform.localEulerAngles = new Vector3(0f, _items.get_Item(i).data.yRotate * 90, 0f);
		}
	}

	public void OnClickSelectExtraGrid()
	{
		isOld = true;
		string curId = ((_items.Count != 1) ? string.Empty : _items.get_Item(0).data.path);
		Dictionary<string, BattleEditGridArtData> extraGridArtDatas = GetExtraGridArtDatas();
		BattleEditGridArtSelector.Show(BattleEditScene.inst.transform, BattleEditGridArtType.ExtraGridOrDecoration, extraGridArtDatas, curId, needDir: true, (BattleEditGridArtData data) =>
		{
			BattleEditScene.inst.MarkBeforeEdit();
			CreateMapExtraGridOrDecoration(data, _items.get_Item(0));
		});
	}

	public void OnClickSelectExtraDecoration()
	{
		isOld = true;
		string curId = ((_items.Count != 1) ? string.Empty : _items.get_Item(0).data.path);
		Dictionary<string, BattleEditGridArtData> extraDecorationArtDatas = GetExtraDecorationArtDatas();
		BattleEditGridArtSelector.Show(BattleEditScene.inst.transform, BattleEditGridArtType.ExtraGridOrDecoration, extraDecorationArtDatas, curId, needDir: true, (BattleEditGridArtData data) =>
		{
			BattleEditScene.inst.MarkBeforeEdit();
			CreateMapExtraGridOrDecoration(data, _items.get_Item(0));
		});
	}

	public void OnClickSelectExtraMat()
	{
		isOld = false;
		string curId = ((_items.Count != 1) ? string.Empty : _items.get_Item(0).data.path);
		Dictionary<string, BattleEditGridArtData> artDatasV = GetArtDatasV2();
		BattleEditGridArtSelectorV2.Show(BattleEditScene.inst.transform, BattleEditGridArtType.ExtraGridOrDecoration, artDatasV, curId, needDir: true, (BattleEditGridArtData data) =>
		{
			BattleEditScene.inst.MarkBeforeEdit();
			CreateMapExtraGridOrDecoration(data, _items);
		});
	}

	private void CreateMapExtraGridOrDecoration(BattleEditGridArtData data, List<MapGridItemCtrl> items)
	{
		for (int i = 0; i < items.Count; i++)
		{
			CreateMapExtraGridOrDecoration(data, items.get_Item(i));
		}
	}

	private void CreateMapExtraGridOrDecoration(BattleEditGridArtData data, MapGridItemCtrl item)
	{
		MapExtraGridOrDecorationData mapExtraGridOrDecorationData = new MapExtraGridOrDecorationData();
		GridVector pos = item.data.pos;
		mapExtraGridOrDecorationData.path = ((!isOld) ? data.subPath : data.id);
		mapExtraGridOrDecorationData.gridPos = new GridVector(pos.x, pos.y);
		mapExtraGridOrDecorationData.yRotateOffset = 0f;
		mapExtraGridOrDecorationData.isMirror = false;
		mapExtraGridOrDecorationData.scale = 1f;
		mapExtraGridOrDecorationData.baseHeight = BattleEditUtils.GetBaseHeight(item);
		mapExtraGridOrDecorationData.position = Vector3.zero;
		BattleEditMapGridLayoutExt.inst.AddExtraGridOrDecoration(mapExtraGridOrDecorationData);
		RefreshExtraGDTag();
	}

	private Dictionary<string, BattleEditGridArtData> GetExtraGridArtDatas()
	{
		string path = "./ResourcesHot/UIPrefabsInMap/MapGrid/auto/grids";
		string dirPath = Path.Combine(Application.dataPath, path);
		Dictionary<string, BattleEditGridArtData> datas = new Dictionary<string, BattleEditGridArtData>();
		WMUtilFile.ProcessAllFiles(dirPath, (string assetPath) =>
		{
			if (assetPath.EndsWith(".prefab"))
			{
				assetPath = assetPath.Replace("\\", "/");
				string text = assetPath.Substring(assetPath.IndexOf("/ResourcesHot/") + "/ResourcesHot/".Length);
				string subPathByResPath = BattleEditGridArtData.GetSubPathByResPath(text);
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
				datas.set_Item(subPathByResPath, new BattleEditGridArtData(BattleEditGridArtType.ExtraGridOrDecoration, subPathByResPath, fileNameWithoutExtension, text));
			}
			return true;
		}, isAsset: true);
		return datas;
	}

	private Dictionary<string, BattleEditGridArtData> GetExtraDecorationArtDatas()
	{
		string path = "./ResourcesHot/UIPrefabsInMap/MapGrid/auto/decoration";
		string dirPath = Path.Combine(Application.dataPath, path);
		Dictionary<string, BattleEditGridArtData> datas = new Dictionary<string, BattleEditGridArtData>();
		WMUtilFile.ProcessAllFiles(dirPath, (string assetPath) =>
		{
			if (assetPath.EndsWith(".prefab"))
			{
				assetPath = assetPath.Replace("\\", "/");
				string text = assetPath.Substring(assetPath.IndexOf("/ResourcesHot/") + "/ResourcesHot/".Length);
				string subPathByResPath = BattleEditGridArtData.GetSubPathByResPath(text);
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
				datas.set_Item(subPathByResPath, new BattleEditGridArtData(BattleEditGridArtType.ExtraGridOrDecoration, subPathByResPath, fileNameWithoutExtension, text));
			}
			return true;
		}, isAsset: true);
		return datas;
	}

	public void RefreshExtraGDTag()
	{
		while (_extraGDTags.Count > 0)
		{
			HotBehaviour.DestroyImmediate(_extraGDTags.get_Item(0).gameObject);
			_extraGDTags.RemoveAt(0);
		}
		if (BattleEditScene.inst.editType != BattleEditScene.EditType.Logic)
		{
			GridVector pos = ((_items.Count != 1) ? new GridVector(-1, -1) : _items.get_Item(0).gridPos);
			List<BattleEditMapPointExtraGD> extraGDByPos = BattleEditMapGridLayoutExt.inst.GetExtraGDByPos(pos);
			for (int i = 0; i < extraGDByPos.Count; i++)
			{
				extraGDByPos.get_Item(i).data.index = i;
				_extraGDTags.Add(BattleEditExtraGDTag.Show(this, extraGDByPos.get_Item(i)));
			}
		}
	}

	public BattleEditExtraGDTag GetExtraGDTagByData(MapExtraGridOrDecorationData data)
	{
		for (int i = 0; i < _extraGDTags.Count; i++)
		{
			if (_extraGDTags.get_Item(i).data.data == data)
			{
				return _extraGDTags.get_Item(i);
			}
		}
		return null;
	}

	public void OnClickFocusCameraCenter()
	{
		GridVector gridVector = GridVector.INVALID;
		foreach (KeyValuePair<int, MapGridItemCtrl> lstItem in MapGridLayout.inst.lstItems)
		{
			if (lstItem.Value.data.isCameraCenter)
			{
				gridVector = lstItem.Value.data.pos;
				break;
			}
		}
		if (gridVector.IsInvalid)
		{
			AlertManager.ShowMini("没有找到勾选相机初始位置的地格");
			return;
		}
		BattleEditUtils.ClearAllColor();
		BattleEdit_CameraCtrl.LookAt(gridVector);
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(gridVector);
		RefreshSelectOne(byPos, withCtrl: false);
	}

	public void OnClickSlopeDir()
	{
		int slopeDir = (int)_items.get_Item(0).data.slopeDir;
		slopeDir = (slopeDir + 1) % 5;
		SlopeDirection slopeDirection = (SlopeDirection)slopeDir;
		for (int i = 0; i < _items.Count; i++)
		{
			_items.get_Item(i).data.slopeDir = slopeDirection;
		}
		RefreshSlopeInfo(slopeDirection);
	}

	private void RefreshSlopeInfo(SlopeDirection dir)
	{
		slopeInfoAnchor.SetActive(dir != SlopeDirection.None);
		slopeDirText.text = dirStr[(int)dir];
		BattleEditUtils.RefreshSignBySlopeChange(_items);
	}

	private void RefreshSlopeAngle(float angle)
	{
		for (int i = 0; i < _items.Count; i++)
		{
			_items.get_Item(i).data.slopeAngle = angle;
		}
		BattleEditUtils.RefreshSignBySlopeChange(_items);
		inputSlopeAngle.text = angle.ToString();
	}

	private void RefreshSlopeOffset(float offset)
	{
		for (int i = 0; i < _items.Count; i++)
		{
			_items.get_Item(i).data.slopeOffsetForward = offset;
		}
		BattleEditUtils.RefreshSignBySlopeChange(_items);
		inputSlopeOffset.text = offset.ToString("0.00");
	}

	private void RefreshSlopeOffsetX(float offset)
	{
		for (int i = 0; i < _items.Count; i++)
		{
			_items.get_Item(i).data.slopeOffsetX = offset;
		}
		BattleEditUtils.RefreshSignBySlopeChange(_items);
		inputSlopeOffsetX.text = offset.ToString("0.00");
	}

	public void OnClickShowLogicEffectSelect()
	{
		if (_logicEffectSelectCtrl == null)
		{
			_logicEffectSelectCtrl = BattleEditLogicEffectSelectCtrl.Create(BattleEditScene.inst.transform, (object s) =>
			{
				AddOneGridEffectTag(s as BattleEditLogicEffectData);
			});
		}
		_logicEffectSelectCtrl.Show();
	}

	private void RefreshGridEffects()
	{
		DestroyAllEffectTags();
		for (int i = 0; i < _items.get_Item(0).data.effects.Count; i++)
		{
			_effectTags.Add(BattleEditLogicEffectTagCtrl.Show(goContentGrid.transform, _items.get_Item(0).data, i, RefreshGridEffects));
		}
		if (_items.get_Item(0).data.destroyEffects.Count > 0)
		{
			_labelAfterDestroy = new GameObject("破坏后的");
			RectTransform rectTransform = _labelAfterDestroy.AddComponent<RectTransform>();
			_labelAfterDestroy.transform.SetParent(goContentGrid.transform);
			rectTransform.localPosition = Vector3.zero;
			GameObject gameObject = new GameObject("Text");
			gameObject.transform.SetParent(_labelAfterDestroy.transform);
			Text text = gameObject.AddComponent<Text>();
			(gameObject.transform as RectTransform).anchoredPosition3D = new Vector3(-150f, 45f, 0f);
			text.text = "破坏后的效果:";
			text.fontSize = 22;
			text.font = goContentGrid.GetComponentInChildren<Text>().font;
			text.verticalOverflow = VerticalWrapMode.Overflow;
			text.horizontalOverflow = HorizontalWrapMode.Overflow;
			text.color = Color.white;
			text.alignment = TextAnchor.MiddleCenter;
			text.raycastTarget = false;
		}
		for (int j = 0; j < _items.get_Item(0).data.destroyEffects.Count; j++)
		{
			_effectTags.Add(BattleEditLogicEffectTagCtrl.Show(goContentGrid.transform, _items.get_Item(0).data, j, RefreshGridEffects, isOrigin: false));
		}
	}

	private void DestroyAllEffectTags()
	{
		for (int i = 0; i < _effectTags.Count; i++)
		{
			HotBehaviour.Destroy(_effectTags.get_Item(i).gameObject);
		}
		_effectTags.Clear();
		HotBehaviour.Destroy(_labelAfterDestroy);
		_labelAfterDestroy = null;
	}

	private void AddOneGridEffectTag(BattleEditLogicEffectData defaultData)
	{
		BattleEditScene.inst.MarkBeforeEdit();
		bool flag = !_items.get_Item(0).data.effects.Contains(defaultData.id);
		for (int i = 0; i < _items.Count; i++)
		{
			if (!_items.get_Item(i).data.effects.Contains(defaultData.id))
			{
				if (_items.get_Item(i).data.effects.Count != _items.get_Item(i).data.effectsParams.Count)
				{
					_items.get_Item(i).data.effects.Clear();
					_items.get_Item(i).data.effectsParams.Clear();
					Debug.LogError("1检测到遗漏bug,重新编辑本地格的格子效果即可修复. 格子坐标:" + _items.get_Item(i).data.pos);
				}
				_items.get_Item(i).data.effects.Add(defaultData.id);
				_items.get_Item(i).data.effectsParams.Add(defaultData.param);
			}
		}
		if (flag)
		{
			_effectTags.Add(BattleEditLogicEffectTagCtrl.Show(goContentGrid.transform, _items.get_Item(0).data, _items.get_Item(0).data.effects.Count - 1, RefreshGridEffects));
		}
		BattleEditScene.inst.gridEffectPreviewCtrl.Refresh();
	}
}
