using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using DG.Tweening;
using Game.Render.PostProcessing;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleEditScene : WMBaseScene
{
	public enum EditType
	{
		Art,
		Logic,
		Camera
	}

	public enum RightSettingType
	{
		GridSetting,
		MonsterSetting,
		BlockSetting
	}

	private string _mapId;

	private string _logicId;

	private string _artId;

	private MapData _mapData;

	private EditType _editType;

	private static BattleEditScene _inst;

	private MapGridLayout _gridCtrl;

	private GameCamera _cameraCtrl;

	public RectTransform multiSelectArea;

	private Transform _mapTransform;

	public Text textTitle;

	public Text textTips;

	public Text textCountX;

	public Text textCountY;

	public BattleEditGridSetting gridSetting;

	public BattleEditMonsterSetting monsterSetting;

	public BattleEditBlockSetting blockSetting;

	public Button btnBackout;

	public GameObject baseSetting;

	public GameObject forcesSetting;

	public GameObject otherSetting;

	public BattleEdit_GridEffectPreviewCtrl gridEffectPreviewCtrl;

	public BattleEdit_EffectParamEditCtrl effectParamEditCtrl;

	public BattleEdit_AddUnitParamSettingCtrl addUnitParamSettingCtrl;

	public BattleEditViewCtrl battleEditViewCtrl;

	public BattleEdit_RoguelikeInfo battleEdit_RoguelikeInfo;

	public GameObject btnBackBattle;

	private List<object> _historyArt = new List<object>();

	private List<object> _historyLogic = new List<object>();

	private static string _lastSceneParam;

	private GameObject _bakeLight;

	private GameObject _mapEffect;

	private GameObject _mapEnv;

	public BattleEdit_SaveAsCtrl saveAsCtrl;

	private BattleEditForcesSetting _forcesSetting;

	private BattleEditOtherSetting _otherSetting;

	public Text btnClickSwitchText;

	private bool _isClickOnGrid = true;

	private List<TextMesh> _tips = new List<TextMesh>();

	private bool _hideTip;

	private bool isDestroying;

	private MapGridItemCtrl _selectItem;

	private MapExtraGridOrDecorationData _selectDecorationData;

	private IBattleEditDragElement _selectDragElement;

	public bool lockClickUnit;

	private bool _mouseDownOnUnit;

	private bool _rightClick;

	private bool _draged;

	private bool _isMultiSelect;

	private Vector2 _multiBeginScreenPos;

	private bool _isFirstCallTempSelecting;

	private List<MapGridItemCtrl> _lstMultiSelected;

	public static string selectElementId = string.Empty;

	public MapData mapData
	{
		[CompilerGenerated]
		get
		{
			return _mapData;
		}
	}

	public EditType editType
	{
		[CompilerGenerated]
		get
		{
			return _editType;
		}
	}

	public static BattleEditScene inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	public MapGridLayout gridCtrl
	{
		[CompilerGenerated]
		get
		{
			return _gridCtrl;
		}
	}

	public bool markEdited { get; private set; }

	public bool isClickOnGrid
	{
		[CompilerGenerated]
		get
		{
			return _isClickOnGrid;
		}
	}

	public bool mouseDownOnUnit
	{
		[CompilerGenerated]
		get
		{
			return _mouseDownOnUnit;
		}
	}

	public bool isMultiSelect
	{
		[CompilerGenerated]
		get
		{
			return _isMultiSelect;
		}
	}

	public void MarkBeforeEdit()
	{
		if (_historyLogic.Count >= 50)
		{
			_historyLogic.RemoveAt(0);
			_historyArt.RemoveAt(0);
		}
		object item = MapGridLayout.inst.gridData.SerializeLogic();
		_historyLogic.Add(item);
		object item2 = MapGridLayout.inst.gridData.SerializeArt();
		_historyArt.Add(item2);
		btnBackout.interactable = true;
		markEdited = true;
	}

	public void ClearMarkEdited()
	{
		_historyLogic.Clear();
		_historyArt.Clear();
		markEdited = false;
		btnBackout.interactable = false;
	}

	private void OnEnable()
	{
		_inst = this;
		GuestureCtrl.onPointDownUp = (GuestureCtrl.OnPointerDownUp)Delegate.Combine(GuestureCtrl.onPointDownUp, new GuestureCtrl.OnPointerDownUp(OnScreenDownUp));
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Combine(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
		UIRootCtrl.inst.uiCamera.orthographic = true;
	}

	private void OnDisable()
	{
		_inst = null;
		GuestureCtrl.onPointDownUp = (GuestureCtrl.OnPointerDownUp)Delegate.Remove(GuestureCtrl.onPointDownUp, new GuestureCtrl.OnPointerDownUp(OnScreenDownUp));
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Remove(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
		UIRootCtrl.inst.uiCamera.orthographic = false;
		if (_bakeLight != null)
		{
			HotBehaviour.Destroy(_bakeLight);
		}
		if (_mapEffect != null)
		{
			HotBehaviour.Destroy(_mapEffect);
		}
		if (_mapEnv != null)
		{
			HotBehaviour.Destroy(_mapEnv);
		}
		BattleEditMapGridLayoutExt.inst.Clear();
		GameCamera.inst.DisableDepth();
	}

	public void Start()
	{
		UIRootCtrl.inst.Open3DCamera();
		string empty = string.Empty;
		empty = ((sceneData.objParam != null && sceneData.objParam.ToString().Split('_').Length <= 3) ? sceneData.objParam.ToString() : _lastSceneParam);
		string[] array = empty.Split(',');
		try
		{
			_mapId = array[0];
			if (int.Parse(array[1]) == 1)
			{
				_mapData = new MapData(_mapId);
				_logicId = _mapData.logicConfigId;
				_artId = _mapData.artConfigId;
			}
			else
			{
				_artId = _mapId;
			}
		}
		catch
		{
			_mapData = new MapData(_mapId, _mapId);
			if (int.Parse(array[1]) == 1)
			{
				AlertManager.ShowMini("t_map表中需要先配置此关卡:" + array[0]);
				WMSceneManager.inst.Forward(Scenes.MainScene);
				return;
			}
		}
		try
		{
			_editType = (EditType)int.Parse(array[1]);
		}
		catch
		{
			_editType = EditType.Logic;
		}
		_lastSceneParam = empty;
		ShowRightSetting(RightSettingType.GridSetting);
		StartCoroutine(Load((string errmsg) =>
		{
			if (!string.IsNullOrEmpty(errmsg))
			{
				Debug.LogError(errmsg);
				AlertManager.Show(errmsg);
				WMSceneManager.inst.Forward(Scenes.MainScene);
			}
		}));
	}

	private IEnumerator Load(CallbackString callback)
	{
		LoadingCommon loading = LoadingCommon.Show(null, 1);
		loading.InitNextBaseProgress(1f);
		loading.SetProgress(0f, "加载中...");
		multiSelectArea.gameObject.SetActive(value: false);
		float beginTick = WMUtils.Tick;
		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("MapVillage", LoadSceneMode.Additive);
		if (asyncLoad == null)
		{
			loading.Destroy();
			callback?.Invoke("not find scene: MapVillage");
			yield break;
		}
		while (!asyncLoad.isDone)
		{
			loading.SetProgress(asyncLoad.progress, null, "加载新场景...");
			yield return 0;
		}
		MapCtrl mapCtrl = GameObject.Find("Map").gameObject.GetHotComponent<MapCtrl>();
		mapCtrl.hotRef.enabled = false;
		_mapTransform = mapCtrl.transform;
		textTitle.text = "关卡：" + _mapId;
		textTips.text = "提示：地图可拖拽移动、滚轮缩放；单击格子可编辑；按住ctrl键可多选";
		btnBackout.interactable = false;
		MapGridData gridData = null;
		if (_editType == EditType.Art)
		{
			gridData = new MapGridData().InitFromConfig(_mapId, _artId, _logicId);
			gridData.dicMonsterPoints.Clear();
			gridData.dicBlocksPoints.Clear();
		}
		else
		{
			gridData = new MapGridData().InitFromConfig(_mapId, _mapData.artConfigId, _mapData.logicConfigId);
		}
		_gridCtrl = MapGridLayout.Show(_mapTransform, gridData);
		CreateBakeLight(_artId);
		LoadMapEffect(_artId);
		LoadMapEnv(_artId);
		MapRender.LoadRender(_artId, "MapVillage", useIndependentScene: false);
		BattleEditMapGridLayoutExt.inst.Init();
		RefreshMapSize();
		RefreshMapGridTips();
		GameCamera cameraCtrl = UIRootCtrl.inst.defaultCamera.gameObject.RequireHotComponent<GameCamera>();
		cameraCtrl.Init();
		_cameraCtrl = cameraCtrl;
		cameraCtrl.EnableDepth();
		battleEditViewCtrl = gameObject.GetHotComponentInChildren<BattleEditViewCtrl>();
		battleEditViewCtrl.Init(_editType);
		battleEdit_RoguelikeInfo = gameObject.GetHotComponentInChildren<BattleEdit_RoguelikeInfo>();
		battleEdit_RoguelikeInfo.Init();
		loading.Destroy();
		UIRootCtrl.inst.defaultCanvas.renderMode = RenderMode.ScreenSpaceCamera;
		UIRootCtrl.inst.defaultCanvas.worldCamera = UIRootCtrl.inst.uiCamera;
		gameObject.GetHotComponent<BattleEdit_ShortcutKey>().Init(editType);
		gameObject.RequireHotComponent<BattleEdit_ElementPlace>();
		forcesSetting.SetActive(_editType != EditType.Art);
		otherSetting.SetActive(_editType != EditType.Art);
		btnBackBattle.SetActive(_editType == EditType.Logic);
		Transform cameraTansform = GameCamera.inst.transform;
		cameraTansform.position = new Vector3(-0.5f, 11f, -5.7f);
		cameraTansform.localEulerAngles = new Vector3(65f, 0f, 0f);
	}

	private void HideScanIn()
	{
		GameObject mapEffect = _mapEffect;
		if (!(mapEffect != null))
		{
			return;
		}
		PostProcessVolume componentInChildren = mapEffect.GetComponentInChildren<PostProcessVolume>();
		if (componentInChildren != null)
		{
			ScanIn setting = componentInChildren.profile.GetSetting<ScanIn>();
			if (setting != null)
			{
				setting.enabled.value = false;
			}
		}
	}

	private void CreateBakeLight(string artId)
	{
		try
		{
			_bakeLight = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>("Scenes/BattleMapData/BakeLight/LightBake_" + artId + ".prefab"));
			int childCount = _bakeLight.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				if (_bakeLight.transform.GetChild(i).name == "ShadowCastingGameObjects")
				{
					_bakeLight.transform.GetChild(i).gameObject.SetActive(value: false);
				}
			}
		}
		catch
		{
			_bakeLight = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>("Scenes/BattleMapData/BakeLight/LightForSceneEdit.prefab"));
		}
	}

	private void LoadMapEffect(string artId)
	{
		try
		{
			if (artId == string.Empty)
			{
				return;
			}
			_mapEffect = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>("Scenes/BattleMapData/Effects/MapEffect_" + artId));
			Renderer[] componentsInChildren = _mapEffect.GetComponentsInChildren<Renderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				Material[] materials = componentsInChildren[i].materials;
				for (int j = 0; j < materials.Length; j++)
				{
					if (materials[j].renderQueue > 3000)
					{
						materials[j].renderQueue = 3000;
					}
				}
			}
			HideScanIn();
		}
		catch
		{
			Debug.LogWarning(artId + "无场景特效.");
		}
	}

	private void LoadMapEnv(string artId)
	{
		try
		{
			if (!(artId == string.Empty))
			{
				_mapEnv = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>("Scenes/BattleMapData/MapEnvironment/MapEnvironment_" + artId));
			}
		}
		catch
		{
			Debug.LogWarning(artId + "无环境预制.");
		}
	}

	public void OnClickBackBattle()
	{
		if (markEdited)
		{
			AlertManager.ShowModal("还没有保存，是否放弃修改？", () =>
			{
				BackBattle();
			}, null, string.Empty, string.Empty);
		}
		else
		{
			BackBattle();
		}
	}

	private void BackBattle()
	{
		StartCoroutine(BeginUnloadBattle(() =>
		{
			if (GameCtrl.IsTestModel())
			{
				Define.EntryTestMap = true;
			}
			Cookie.SetPublic("TestMapId", _mapId);
			MapData mapData = new MapData(_mapId);
			IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(_mapId);
			bool flag = mapsDicByKey.get_Item("lock_unit") == "1";
			if (mapData.isOnlyStory)
			{
				AlertManager.ShowMini("纯剧情关卡,不能进入");
			}
			else if (flag)
			{
				Define.EntryTestMap = true;
				Dictionary<string, object> objParam = new Dictionary<string, object>
				{
					["mapId"] = _mapId,
					["teamId"] = 1,
					["teamUnitPos"] = string.Empty
				};
				WMSceneManager.inst.ReplaceScene(Scenes.BattleScene, objParam);
			}
			else
			{
				Define.EntryTestMap = true;
				CardGroupV3Ctrl.Show(mapData, new MapRecord
				{
					TeamId = 1,
					CardPosInBattle = string.Empty,
					DicNormalGroups = new Dictionary<int, CardGroupModel>(),
					IsFromMapEditor = true
				}, null, isFromMapEditor: false);
			}
		}));
	}

	public void OnClickBackHome()
	{
		if (markEdited)
		{
			AlertManager.ShowModal("还没有保存，是否放弃修改？", () =>
			{
				StartCoroutine(BeginUnloadBattle(() =>
				{
					WMSceneManager.inst.Forward(Scenes.MainScene);
				}));
			}, null, string.Empty, string.Empty);
		}
		else
		{
			StartCoroutine(BeginUnloadBattle(() =>
			{
				WMSceneManager.inst.Forward(Scenes.MainScene);
			}));
		}
	}

	public void OnClickBackout()
	{
		if (_historyLogic.Count > 0)
		{
			object dicObj = _historyArt.get_Item(_historyArt.Count - 1);
			_historyArt.RemoveAt(_historyArt.Count - 1);
			_gridCtrl.gridData.DeSerializeArt(dicObj);
			object dicObj2 = _historyLogic.get_Item(_historyLogic.Count - 1);
			_historyLogic.RemoveAt(_historyLogic.Count - 1);
			_gridCtrl.gridData.InjectionLogic(dicObj2);
			if (_historyLogic.Count <= 0)
			{
				btnBackout.interactable = false;
			}
			RecreateGrid();
			ResetSettingUI();
			if (editType == EditType.Logic)
			{
				gridEffectPreviewCtrl.Refresh();
			}
		}
	}

	public void OnClickSelectAll()
	{
		BattleEditUtils.ClearAllColor();
		ShowRightSetting(RightSettingType.GridSetting);
		Dictionary<int, MapGridItemCtrl> lstItems = MapGridLayout.inst.lstItems;
		List<MapGridItemCtrl> list = new List<MapGridItemCtrl>();
		foreach (KeyValuePair<int, MapGridItemCtrl> item in lstItems)
		{
			list.Add(item.Value);
		}
		gridSetting.RefreshSelect(list, withCtrl: true);
	}

	private void RecreateGrid()
	{
		_gridCtrl.Recreate();
		BattleEditMapGridLayoutExt.inst.Init();
	}

	public void OnClickSave()
	{
		AlertManager.ShowModal("是否确定保存？", () =>
		{
			inst.ClearMarkEdited();
			string text = null;
			try
			{
				if (_editType == EditType.Art)
				{
					text = WMJson.Serialize(_gridCtrl.gridData.SerializeArt());
				}
				else if (_editType == EditType.Logic)
				{
					text = WMJson.Serialize(_gridCtrl.gridData.SerializeLogic());
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.ToString());
				AlertManager.ShowMini(ex.Message);
				return;
			}
			string text2 = string.Empty;
			if (_editType == EditType.Art)
			{
				text2 = MapGridData.GetArtConfigPath(_artId);
			}
			else if (_editType == EditType.Logic)
			{
				text2 = MapGridData.GetLogicConfigPath(_logicId);
			}
			string text3 = Path.Combine(Application.dataPath, "./ResourcesHot/" + text2);
			Debug.LogError("文件保存成功，请提交SVN即可。文件字符数：" + text.Length + "，文件路径：" + text3);
			WMUtilFile.IOWriteUTF8(text3, text);
			EditorHelper.RefreshDataBase();
			AlertManager.ShowMini("保存成功！");
			ClearMarkEdited();
		}, null, string.Empty, string.Empty);
	}

	public void OnClickSaveAs()
	{
		saveAsCtrl.Show();
	}

	public void SaveAs(string id)
	{
		inst.ClearMarkEdited();
		string text = null;
		try
		{
			if (_editType == EditType.Art)
			{
				text = WMJson.Serialize(_gridCtrl.gridData.SerializeArt());
			}
			else if (_editType == EditType.Logic)
			{
				text = WMJson.Serialize(_gridCtrl.gridData.SerializeLogic());
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			AlertManager.ShowMini(ex.Message);
			return;
		}
		string text2 = string.Empty;
		if (_editType == EditType.Art)
		{
			text2 = MapGridData.GetArtConfigPath(id);
		}
		else if (_editType == EditType.Logic)
		{
			text2 = MapGridData.GetLogicConfigPath(id);
		}
		string text3 = Path.Combine(Application.dataPath, "./ResourcesHot/" + text2);
		Debug.LogError("文件保存成功，请提交SVN即可。文件字符数：" + text.Length + "，文件路径：" + text3);
		WMUtilFile.IOWriteUTF8(text3, text);
		EditorHelper.RefreshDataBase();
		AlertManager.ShowMini("保存成功！");
	}

	public void OnClickForcesSetting()
	{
		if (_forcesSetting == null)
		{
			_forcesSetting = BattleEditForcesSetting.Show(transform);
		}
		_forcesSetting.gameObject.SetActive(value: true);
	}

	public void OnClickOtherSetting()
	{
		if (_otherSetting == null)
		{
			_otherSetting = BattleEditOtherSetting.Show(transform);
		}
		_otherSetting.gameObject.SetActive(value: true);
	}

	public void OnClickFeedbackSwitch()
	{
		_isClickOnGrid = !_isClickOnGrid;
		btnClickSwitchText.text = ((!_isClickOnGrid) ? "点击响应切换 (当前为<color=#00ffff>装饰物</color>)" : "点击响应切换 (当前为地格)");
		if (_isClickOnGrid)
		{
			BattleEditMapGridLayoutExt.inst.SetAllGridsColliderState(enable: true);
			BattleEditMapGridLayoutExt.inst.SetAllDecorationsColliderState(enable: false);
		}
		else
		{
			BattleEditMapGridLayoutExt.inst.SetAllGridsColliderState(enable: false);
			BattleEditMapGridLayoutExt.inst.SetAllDecorationsColliderState(enable: true);
		}
	}

	public void HideOrShowTip()
	{
		_hideTip = !_hideTip;
		if (_hideTip)
		{
			_tips.Clear();
			TextMesh[] componentsInChildren = MapGridLayout.inst.gameObject.GetComponentsInChildren<TextMesh>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				_tips.Add(componentsInChildren[i]);
				componentsInChildren[i].gameObject.SetActive(value: false);
			}
			return;
		}
		for (int j = 0; j < _tips.Count; j++)
		{
			if (_tips.get_Item(j) != null)
			{
				_tips.get_Item(j).gameObject.SetActive(value: true);
			}
		}
	}

	public void OnClickMapSize()
	{
		BattleEditMapSizeDialog.Show(this);
	}

	public void OnClickMapSizeUpAdd()
	{
		OnMapSizeChange(0, 1, Direction.Top);
	}

	public void OnClickMapSizeUpSub()
	{
		OnMapSizeChange(0, -1, Direction.Top);
	}

	public void OnClickMapSizeRightAdd()
	{
		OnMapSizeChange(1, 0, Direction.Right);
	}

	public void OnClickMapSizeRightSub()
	{
		OnMapSizeChange(-1, 0, Direction.Right);
	}

	public void OnClickMapSizeDownAdd()
	{
		OnMapSizeChange(0, 1, Direction.Bottom);
	}

	public void OnClickMapSizeDownSub()
	{
		OnMapSizeChange(0, -1, Direction.Bottom);
	}

	public void OnClickMapSizeLeftAdd()
	{
		OnMapSizeChange(1, 0, Direction.Left);
	}

	public void OnClickMapSizeLeftSub()
	{
		OnMapSizeChange(-1, 0, Direction.Left);
	}

	public void OnMapSizeChange(int changeX, int changeY, Direction dir)
	{
		MarkBeforeEdit();
		MapGridData gridData = _gridCtrl.gridData;
		gridData.BattleEdit_SetGridCount(changeX, changeY, dir);
		Rebuild();
	}

	private void Rebuild()
	{
		RecreateGrid();
		ResetSettingUI();
		RemoveDecorationsBeyondBorder();
		RemoveMonstersBeyondBorder();
		RemoveBlockBeyondBorder();
		RemoveExtraGDBeyondBorder();
	}

	private void ResetSettingUI()
	{
		gridSetting.Clear();
		ShowRightSetting(RightSettingType.GridSetting);
		monsterSetting.Clear();
		blockSetting.Clear();
		RefreshMapSize();
		RefreshMapGridTips();
	}

	private void RemoveDecorationsBeyondBorder()
	{
		List<BattleEditMapPointDecoration> lstDecorationPoints = BattleEditMapGridLayoutExt.inst.lstDecorationPoints;
		List<BattleEditMapPointDecoration> list = new List<BattleEditMapPointDecoration>();
		for (int i = 0; i < lstDecorationPoints.Count; i++)
		{
			if (_gridCtrl.GetByPos(lstDecorationPoints.get_Item(i).data.pos) == null)
			{
				list.Add(lstDecorationPoints.get_Item(i));
				continue;
			}
			List<GridVector> gridsPos = lstDecorationPoints.get_Item(i).data.gridsPos;
			for (int j = 0; j < gridsPos.Count; j++)
			{
				if (_gridCtrl.GetByPos(gridsPos.get_Item(j)) == null)
				{
					gridsPos.RemoveAt(j);
					j--;
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			BattleEditMapGridLayoutExt.inst.DeleteDecoration(list.get_Item(k));
		}
	}

	private void RemoveMonstersBeyondBorder()
	{
		List<BattleEditMapPointUnit> lstMonsterPoints = BattleEditMapGridLayoutExt.inst.lstMonsterPoints;
		List<BattleEditMapPointUnit> list = new List<BattleEditMapPointUnit>();
		for (int i = 0; i < lstMonsterPoints.Count; i++)
		{
			if (_gridCtrl.GetByPos(lstMonsterPoints.get_Item(i).data.pos) == null)
			{
				list.Add(lstMonsterPoints.get_Item(i));
				continue;
			}
			List<GridVector> gridsPos = lstMonsterPoints.get_Item(i).data.gridsPos;
			for (int j = 0; j < gridsPos.Count; j++)
			{
				if (_gridCtrl.GetByPos(gridsPos.get_Item(j)) == null)
				{
					gridsPos.RemoveAt(j);
					j--;
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			BattleEditMapGridLayoutExt.inst.DeleteMonsterPoint(list.get_Item(k));
		}
	}

	private void RemoveBlockBeyondBorder()
	{
		List<BattleEditMapPointBlock> lstBlockPoints = BattleEditMapGridLayoutExt.inst.lstBlockPoints;
		List<BattleEditMapPointBlock> list = new List<BattleEditMapPointBlock>();
		for (int i = 0; i < lstBlockPoints.Count; i++)
		{
			if (_gridCtrl.GetByPos(lstBlockPoints.get_Item(i).data.pos) == null)
			{
				list.Add(lstBlockPoints.get_Item(i));
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			BattleEditMapGridLayoutExt.inst.DeleteBlock(list.get_Item(j));
		}
	}

	private void RemoveExtraGDBeyondBorder()
	{
		Dictionary<MapExtraGridOrDecorationData, BattleEditMapPointExtraGD> dicExtraGDPoints = BattleEditMapGridLayoutExt.inst.dicExtraGDPoints;
		List<BattleEditMapPointExtraGD> list = new List<BattleEditMapPointExtraGD>();
		foreach (KeyValuePair<MapExtraGridOrDecorationData, BattleEditMapPointExtraGD> item in dicExtraGDPoints)
		{
			if (_gridCtrl.GetByPos(item.Value.data.gridPos) == null)
			{
				list.Add(item.Value);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			BattleEditMapGridLayoutExt.inst.DeleteExtraGridOrDecoration(list.get_Item(i));
		}
	}

	public void RefreshMapSize()
	{
		if (editType == EditType.Logic)
		{
			transform.Find("BottomLeft/CtrlMapSize").gameObject.SetActive(value: false);
			return;
		}
		transform.Find("BottomLeft/CtrlMapSize").gameObject.SetActive(value: true);
		textCountX.text = "X(" + _gridCtrl.gridData.countX + ")";
		textCountY.text = "Y(" + _gridCtrl.gridData.countY + ")";
	}

	public void RefreshMapGridTips()
	{
		if (editType == EditType.Art)
		{
			return;
		}
		foreach (KeyValuePair<int, MapGridItemCtrl> lstItem in _gridCtrl.lstItems)
		{
			lstItem.Value.RefreshTips();
		}
	}

	public IEnumerator BeginUnloadBattle(CallbackVoid callback = null)
	{
		if (!isDestroying)
		{
			isDestroying = true;
			AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName("MapVillage"));
			while (!asyncUnload.isDone)
			{
				yield return 0;
			}
			isDestroying = false;
			UIRootCtrl.inst.Close3DCamera();
			callback?.Invoke();
			GameCamera.inst.Clear();
		}
	}

	public void OnScreenDownUp(PointerEventData eventData, bool isDown)
	{
		if (IsElementPlacing())
		{
			return;
		}
		_rightClick = false;
		if (Input.GetMouseButtonDown(1))
		{
			_rightClick = true;
			if (editType == EditType.Art)
			{
				return;
			}
		}
		if (isDown)
		{
			_mouseDownOnUnit = false;
			_draged = false;
			_selectItem = null;
			_selectDecorationData = null;
			_selectDragElement = null;
			Ray ray = _cameraCtrl.camera3D.ScreenPointToRay(eventData.position);
			if (Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerMap) && hitInfo.transform != null)
			{
				GridVector pos = _gridCtrl.ToGridPos(hitInfo.transform.position);
				_selectDragElement = BattleEditMapGridLayoutExt.inst.GetDragElementByPos(pos);
				if (_selectDragElement == null || lockClickUnit)
				{
					if (_isClickOnGrid)
					{
						_selectItem = _gridCtrl.GetByPos(pos);
					}
					else
					{
						try
						{
							_selectDecorationData = BattleEditMapGridLayoutExt.inst.collider2DecorationMap.get_Item(hitInfo.collider);
							_selectItem = BattleEditMapGridLayoutExt.inst.GetMapGridItemCtrlByDecoration(hitInfo.collider);
						}
						catch
						{
						}
					}
				}
				else if (_rightClick)
				{
					BattleEditUtils.DeleteDragElement(_selectDragElement);
					_selectDragElement = null;
				}
				else
				{
					_mouseDownOnUnit = true;
				}
			}
			if (Input.GetKey(KeyCode.LeftControl))
			{
				OnMultiSelectBegin(eventData.position);
			}
			return;
		}
		if (!_draged)
		{
			if (!Input.GetKey(KeyCode.LeftControl))
			{
				BattleEditUtils.ClearAllColor();
			}
			if (_mouseDownOnUnit)
			{
				BattleEditUtils.SelectDragElement(_selectDragElement);
			}
			else if (_selectItem != null)
			{
				if (_isClickOnGrid)
				{
					bool key = Input.GetKey(KeyCode.LeftControl);
					ShowRightSetting(RightSettingType.GridSetting);
					gridSetting.RefreshSelectOne(_selectItem, key);
				}
				else
				{
					ShowRightSetting(RightSettingType.GridSetting);
					gridSetting.RefreshSelectOne(_selectItem, withCtrl: false);
					gridSetting.GetExtraGDTagByData(_selectDecorationData).OnClickShowParams();
				}
			}
			else
			{
				gridSetting.Clear();
			}
		}
		else if (_mouseDownOnUnit)
		{
			Ray ray2 = _cameraCtrl.camera3D.ScreenPointToRay(eventData.position);
			if (Physics.Raycast(ray2, out var hitInfo2, 1000f, 1 << LayerDefine.LayerMap) && hitInfo2.transform != null)
			{
				GridVector gridVector = _gridCtrl.ToGridPos(hitInfo2.transform.position);
				IBattleEditDragElement dragElementByPos = BattleEditMapGridLayoutExt.inst.GetDragElementByPos(gridVector);
				if (dragElementByPos == null || dragElementByPos.GetDragType() != _selectDragElement.GetDragType())
				{
					MoveElement(_selectDragElement, gridVector);
				}
				else
				{
					CancelMoveElement(_selectDragElement);
				}
			}
			else
			{
				CancelMoveElement(_selectDragElement);
			}
		}
		if (_isMultiSelect)
		{
			OnMultiSelectEnd(eventData.position);
		}
	}

	private void MoveElement(IBattleEditDragElement element, GridVector gridPos)
	{
		MarkBeforeEdit();
		if (element is BattleEditMapPointUnit)
		{
			BattleEditMapPointUnit battleEditMapPointUnit = element as BattleEditMapPointUnit;
			BattleEditMapGridLayoutExt.inst.MoveMonsterPoint(battleEditMapPointUnit.data.pos, gridPos);
			battleEditMapPointUnit.gameObject.transform.DOMove(BattleEditUtils.ToWorldPosWithHeight(gridPos, offsetForZFight: true), 0.5f);
		}
		else if (element is BattleEditMapPointBlock)
		{
			BattleEditMapPointBlock battleEditMapPointBlock = element as BattleEditMapPointBlock;
			BattleEditMapGridLayoutExt.inst.MoveBlockPoint(battleEditMapPointBlock.data.pos, gridPos);
			battleEditMapPointBlock.gameObject.transform.DOMove(BattleEditUtils.ToWorldPosWithHeight(gridPos, offsetForZFight: true), 0.5f);
		}
	}

	private void CancelMoveElement(IBattleEditDragElement element)
	{
		if (element is BattleEditMapPointUnit)
		{
			BattleEditMapPointUnit battleEditMapPointUnit = element as BattleEditMapPointUnit;
			battleEditMapPointUnit.gameObject.transform.DOMove(BattleEditUtils.ToWorldPosWithHeight(battleEditMapPointUnit.data.pos, offsetForZFight: true), 0.5f);
		}
		else if (element is BattleEditMapPointBlock)
		{
			BattleEditMapPointBlock battleEditMapPointBlock = element as BattleEditMapPointBlock;
			battleEditMapPointBlock.gameObject.transform.DOMove(BattleEditUtils.ToWorldPosWithHeight(battleEditMapPointBlock.data.pos, offsetForZFight: true), 0.5f);
		}
	}

	private void ElementFollowPoint(PointerEventData eventData, GameObject go)
	{
		Ray ray = _cameraCtrl.camera3D.ScreenPointToRay(eventData.position);
		if (Physics.Raycast(ray, out var hitInfo, 1000f, 1 << LayerDefine.LayerMap) && hitInfo.transform != null)
		{
			GridVector pos = _gridCtrl.ToGridPos(hitInfo.point);
			MapGridItemCtrl byPos = _gridCtrl.GetByPos(pos);
			if (byPos != null)
			{
				go.transform.position = new Vector3(hitInfo.point.x, byPos.height + 0.01f, hitInfo.point.z);
			}
		}
	}

	public void OnScreenDrag(PointerEventData eventData)
	{
		if (IsElementPlacing() || Input.GetMouseButton(1))
		{
			return;
		}
		_draged = true;
		if (_isMultiSelect)
		{
			OnMultiSelectDrag(eventData.position);
		}
		else if (_mouseDownOnUnit)
		{
			if (_selectDragElement is BattleEditMapPointUnit)
			{
				ElementFollowPoint(eventData, (_selectDragElement as BattleEditMapPointUnit).gameObject);
			}
			else if (_selectDragElement is BattleEditMapPointBlock)
			{
				ElementFollowPoint(eventData, (_selectDragElement as BattleEditMapPointBlock).gameObject);
			}
		}
	}

	private void OnMultiSelectBegin(Vector2 screenPos)
	{
		ShowRightSetting(RightSettingType.GridSetting);
		_isMultiSelect = true;
		_lstMultiSelected = null;
		_multiBeginScreenPos = screenPos;
		_isFirstCallTempSelecting = true;
		multiSelectArea.anchoredPosition = ScreenPosToUGUIPos(screenPos, multiSelectArea);
		multiSelectArea.gameObject.SetActive(value: true);
		multiSelectArea.sizeDelta = Vector2.zero;
	}

	private void OnMultiSelectEnd(Vector2 screenPos)
	{
		_isMultiSelect = false;
		multiSelectArea.gameObject.SetActive(value: false);
		if (_lstMultiSelected != null)
		{
			ShowRightSetting(RightSettingType.GridSetting);
			gridSetting.RefreshSelect(_lstMultiSelected, withCtrl: true);
		}
	}

	private void OnMultiSelectDrag(Vector2 screenPos)
	{
		Vector2 vector = ScreenPosToUGUIPos(screenPos, multiSelectArea);
		Vector2 sizeDelta = vector - multiSelectArea.anchoredPosition;
		int num = 0;
		int num2 = 0;
		if (sizeDelta.x < 0f)
		{
			num = 1;
			sizeDelta.x = 0f - sizeDelta.x;
		}
		if (sizeDelta.y < 0f)
		{
			num2 = 1;
			sizeDelta.y = 0f - sizeDelta.y;
		}
		multiSelectArea.pivot = new Vector2(num, num2);
		multiSelectArea.sizeDelta = sizeDelta;
		Rect rect = new Rect(_multiBeginScreenPos, screenPos - _multiBeginScreenPos);
		if (rect.width < 0f)
		{
			rect.position = new Vector2(rect.position.x + rect.width, rect.position.y);
			rect.width = Mathf.Abs(rect.width);
		}
		if (rect.height < 0f)
		{
			rect.position = new Vector2(rect.position.x, rect.position.y + rect.height);
			rect.height = Mathf.Abs(rect.height);
		}
		List<MapGridItemCtrl> list = new List<MapGridItemCtrl>();
		foreach (KeyValuePair<int, MapGridItemCtrl> lstItem in _gridCtrl.lstItems)
		{
			MapGridItemCtrl value = lstItem.Value;
			Vector3 vector2 = _gridCtrl.ToWorldPos(value.data.pos);
			Vector2 vector3 = RectTransformUtility.WorldToScreenPoint(_cameraCtrl.camera3D, vector2);
			Vector3[] array = new Vector3[5]
			{
				new Vector3(0f, 0f, 0f),
				new Vector3(-1f, 0f, -1f),
				new Vector3(1f, 0f, -1f),
				new Vector3(1f, 0f, 1f),
				new Vector3(-1f, 0f, 1f)
			};
			bool flag = false;
			for (int i = 0; i < array.Length; i++)
			{
				array[i] *= 0.5f;
				array[i].y = value.height;
				Vector2 point = RectTransformUtility.WorldToScreenPoint(_cameraCtrl.camera3D, vector2 + array[i]);
				if (rect.Contains(point))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				list.Add(value);
			}
		}
		_lstMultiSelected = list;
		gridSetting.TempSelecting(_lstMultiSelected, _isFirstCallTempSelecting);
		_isFirstCallTempSelecting = false;
	}

	private Vector2 ScreenPosToUGUIPos(Vector2 screenPoint, RectTransform rectTrans)
	{
		rectTrans = rectTrans.transform.parent.GetComponent<RectTransform>();
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTrans, screenPoint, UIRootCtrl.inst.uiCamera, out var localPoint))
		{
			Debug.LogError("屏幕坐标到UGUI坐标转换失败");
		}
		return localPoint;
	}

	public void ShowRightSetting(RightSettingType type)
	{
		switch (type)
		{
		case RightSettingType.GridSetting:
			gridSetting.gameObject.SetActive(value: true);
			monsterSetting.gameObject.SetActive(value: false);
			blockSetting.gameObject.SetActive(value: false);
			break;
		case RightSettingType.MonsterSetting:
			gridSetting.gameObject.SetActive(value: false);
			monsterSetting.gameObject.SetActive(value: true);
			blockSetting.gameObject.SetActive(value: false);
			break;
		case RightSettingType.BlockSetting:
			gridSetting.gameObject.SetActive(value: false);
			monsterSetting.gameObject.SetActive(value: false);
			blockSetting.gameObject.SetActive(value: true);
			break;
		}
	}

	public bool HasMoster(GridVector pos)
	{
		return BattleEditMapGridLayoutExt.inst.GetMonsterPointByPos(pos) != null;
	}

	public bool HasBlock(GridVector pos)
	{
		return BattleEditMapGridLayoutExt.inst.GetBlockPointByPos(pos) != null;
	}

	public bool HasUnitOrBlock(GridVector pos)
	{
		return HasMoster(pos) || HasBlock(pos);
	}

	public bool HasDecoration(GridVector pos)
	{
		return BattleEditMapGridLayoutExt.inst.GetDecorationByPos(pos) != null;
	}

	public static bool IsElementPlacing()
	{
		return inst.editType == EditType.Logic && !string.IsNullOrEmpty(selectElementId);
	}

	public static void PlaceElementSuccese(GridVector curPos)
	{
		inst.blockSetting.AddBlock(curPos, selectElementId);
		selectElementId = string.Empty;
	}

	public static void CancelPlaceElement()
	{
		selectElementId = string.Empty;
	}
}
