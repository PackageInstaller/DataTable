using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIMap : UIBaseWindow
{
	protected class UIB_UIMap
	{
		public GameObject scaleSlider { get; protected set; }

		public GameObject questPanel { get; protected set; }

		public GameObject regionPanel { get; protected set; }

		public GameObject entityInfoPanel { get; protected set; }

		public ShortClickOnly btnToDefaultPanel { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public GameObject mapContainer { get; protected set; }

		public ExImage blockAllInterbehavior { get; protected set; }

		public RectTransform touchArea { get; protected set; }

		public GameObject worldPanel { get; protected set; }

		public GameObject bgRoot { get; protected set; }

		public ExButton btnIconIntroduce { get; protected set; }

		public GameObject collectionItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("scaleSlider", out var value);
			scaleSlider = value;
			__binding.TryGetVariableValue<GameObject>("questPanel", out var value2);
			questPanel = value2;
			__binding.TryGetVariableValue<GameObject>("regionPanel", out var value3);
			regionPanel = value3;
			__binding.TryGetVariableValue<GameObject>("entityInfoPanel", out var value4);
			entityInfoPanel = value4;
			__binding.TryGetVariableValue<ShortClickOnly>("btnToDefaultPanel", out var value5);
			btnToDefaultPanel = value5;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value6);
			topLeftBack = value6;
			__binding.TryGetVariableValue<GameObject>("mapContainer", out var value7);
			mapContainer = value7;
			__binding.TryGetVariableValue<ExImage>("blockAllInterbehavior", out var value8);
			blockAllInterbehavior = value8;
			__binding.TryGetVariableValue<RectTransform>("touchArea", out var value9);
			touchArea = value9;
			__binding.TryGetVariableValue<GameObject>("worldPanel", out var value10);
			worldPanel = value10;
			__binding.TryGetVariableValue<GameObject>("bgRoot", out var value11);
			bgRoot = value11;
			__binding.TryGetVariableValue<ExButton>("btnIconIntroduce", out var value12);
			btnIconIntroduce = value12;
			__binding.TryGetVariableValue<GameObject>("collectionItem", out var value13);
			collectionItem = value13;
		}
	}

	public enum SidePanelType
	{
		Region,
		World,
		EntityInfo,
		Quest
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIMap",
		parentPath = "Map",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private UIN_MapComprehensive _mapCore;

	private UIN_MapScaleSlider _scaleSlider;

	private ListScrollAdapter<UIN_MapCollectionIten> _collectionList;

	private UIN_MapRegionPanel _regionPanel;

	private UIN_MapWorldPanel _worldPanel;

	private UIN_MapEntityInfoPanel _entityInfoPanel;

	private UIN_MapQuestPanel _questPanel;

	private UIBaseNode _curSidePanel;

	private int _selectedRegionCid;

	private Dictionary<int, List<CfgRegionInstance>> _tempRegionCategories = new Dictionary<int, List<CfgRegionInstance>>();

	private Dictionary<int, List<RegionCategory>> _regionCategories = new Dictionary<int, List<RegionCategory>>();

	private Comparison<CfgRegionInstance> _regionComparasion = (CfgRegionInstance x1, CfgRegionInstance x2) => x1.Id - x2.Id;

	private Comparison<RegionCategory> _categoryComparasion = (RegionCategory x1, RegionCategory x2) => x1.categoryCid - x2.categoryCid;

	private UIBaseNode[] _panels = new UIBaseNode[4];

	private List<Graphic> _bgImages = new List<Graphic>();

	private Dictionary<int, Vector4> _mapOperationRecord = new Dictionary<int, Vector4>();

	private int _selectEntityOnOpen;

	private bool _playQuestTrackHintOnOpen;

	private int _showMapVersion;

	private RegionEntityCollectType[] _collectionTypes;

	private List<(RegionEntityCollectType, int, int)> _validCollectionDataList;

	private Dictionary<int, bool> _regionCategoryIsOn = new Dictionary<int, bool>();

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIMap ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIMap();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_collectionTypes = (RegionEntityCollectType[])Enum.GetValues(typeof(RegionEntityCollectType));
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_mapCore = InitChildNode<UIN_MapComprehensive>(ui.mapContainer);
		_mapCore.onEntityIconSelected += OnEntityIconSelected;
		_mapCore.onMapRootScale += OnMapRootScaleByTouch;
		_mapCore.onMapBackgroundLoaded += OnMapBackgroundLoaded;
		_scaleSlider = InitChildNode<UIN_MapScaleSlider>(ui.scaleSlider, showFollowParent: true);
		_scaleSlider.onValueChanged += OnScaleSliderValueChanged;
		_collectionList = InitListScroll<UIN_MapCollectionIten>(ui.collectionItem, OnCollectionItemUpdate);
		_regionPanel = InitChildNode<UIN_MapRegionPanel>(ui.regionPanel);
		_regionPanel.onRegionItemSelected += OnRegionItemSelected;
		_regionPanel.onClickBtnWorldPanel += OnClickBtnWorldPanel;
		_worldPanel = InitChildNode<UIN_MapWorldPanel>(ui.worldPanel);
		_worldPanel.onClickWorld += OnClickWorld;
		_entityInfoPanel = InitChildNode<UIN_MapEntityInfoPanel>(ui.entityInfoPanel);
		_entityInfoPanel.onClickQuestItem += OnClickQuestItem;
		_questPanel = InitChildNode<UIN_MapQuestPanel>(ui.questPanel);
		_panels[0] = _regionPanel;
		_panels[1] = _worldPanel;
		_panels[2] = _entityInfoPanel;
		_panels[3] = _questPanel;
		MaskableGraphic[] componentsInChildren = ui.bgRoot.GetComponentsInChildren<MaskableGraphic>(includeInactive: true);
		foreach (MaskableGraphic maskableGraphic in componentsInChildren)
		{
			if (maskableGraphic is ExImage || maskableGraphic is ExRawImage)
			{
				_bgImages.Add(maskableGraphic);
			}
		}
	}

	protected override void OnShow(UIBaseData data)
	{
		_mapCore.SetTouchArea(ui.touchArea);
		UD_Map uD_Map = data as UD_Map;
		_selectEntityOnOpen = uD_Map.targetEntityMcid;
		_playQuestTrackHintOnOpen = uD_Map.playQuestTrackHint;
		_showMapVersion++;
		ClearRegionCategories();
		_tempRegionCategories.Clear();
		foreach (CfgRegionInstance data2 in TableCenter.regionInstance.DataList)
		{
			bool flag = data2.IsHide;
			if (!flag)
			{
				flag = !ConditionSystemUtil.Check(data2.ShowCondition).Item1;
			}
			if (!flag || Singleton<UIMapModule>.Instance.debugIgnoreHideFlag)
			{
				if (!_tempRegionCategories.TryGetValue(data2.Category, out var value))
				{
					value = new List<CfgRegionInstance>();
					_tempRegionCategories.Add(data2.Category, value);
				}
				value.Add(data2);
			}
		}
		foreach (KeyValuePair<int, IReadOnlyList<int>> item in TableCenter.regionCategory.worldGroupMap)
		{
			int key = item.Key;
			IReadOnlyList<int> value2 = item.Value;
			if (!_regionCategories.TryGetValue(key, out var value3))
			{
				value3 = new List<RegionCategory>();
				_regionCategories.Add(key, value3);
			}
			foreach (int item2 in value2)
			{
				if (_tempRegionCategories.TryGetValue(item2, out var value4))
				{
					value4.Sort(_regionComparasion);
					RegionCategory regionCategory = ClassPool<RegionCategory>.Get();
					regionCategory.categoryCid = item2;
					regionCategory.regions = value4;
					value3.Add(regionCategory);
				}
			}
			value3.Sort(_categoryComparasion);
		}
		_tempRegionCategories.Clear();
		ShowRegion(GetWorldGroupIdOfRegion(uD_Map.regionCid), uD_Map.regionCid);
	}

	protected override void OnHide()
	{
		_showMapVersion++;
		_selectEntityOnOpen = 0;
		_playQuestTrackHintOnOpen = false;
		_selectedRegionCid = 0;
		ClearRegionCategories();
		_regionCategories.Clear();
		_mapOperationRecord.Clear();
		_regionCategoryIsOn.Clear();
	}

	protected override void AddUGUIListener()
	{
		ui.btnToDefaultPanel.onShortClick += OnClickBtnToDefaultPanel;
		ui.btnIconIntroduce.onClick.AddListener(OnClickBtnIconIntroduce);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_bgImages.Clear();
	}

	private void ClearRegionCategories()
	{
		foreach (KeyValuePair<int, List<RegionCategory>> regionCategory in _regionCategories)
		{
			foreach (RegionCategory item in regionCategory.Value)
			{
				ClassPool<RegionCategory>.Put(item);
			}
			regionCategory.Value.Clear();
		}
	}

	private async UniTaskVoid ShowMap(int regionCid, int targetEntityMcid, bool playQuestTrackHint)
	{
		if (regionCid == _selectedRegionCid)
		{
			return;
		}
		int showMapVersion = ++_showMapVersion;
		if (_selectedRegionCid != 0)
		{
			_mapOperationRecord.set_Item(_selectedRegionCid, _mapCore.GetMapDragScale());
		}
		Vector4 curMapDragScale = (_mapOperationRecord.TryGetValue(regionCid, out var value) ? value : default(Vector4));
		_ = (Vector2)curMapDragScale;
		_selectedRegionCid = regionCid;
		RefreshCollections();
		ui.blockAllInterbehavior.gameObject.SetActive(value: true);
		await _mapCore.Show(regionCid, curMapDragScale);
		if (!isActive || showMapVersion != _showMapVersion)
		{
			return;
		}
		ui.blockAllInterbehavior.gameObject.SetActive(value: false);
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		int num = ((regionCid == curSceneArea.curRegionCid) ? curSceneArea.playerMapRoom : 0);
		foreach (Graphic bgImage in _bgImages)
		{
			bgImage.color = ((num == 0) ? Color.white : APIUIMap.BgColorOutOfPlayerRoom);
		}
		_scaleSlider.UpdateScaleValue((curMapDragScale.w == 0f) ? 1f : curMapDragScale.w, notifyChange: true);
		await UniTask.Yield();
		if (!isActive || showMapVersion != _showMapVersion)
		{
			return;
		}
		UIN_MapEntityIcon uIN_MapEntityIcon = _mapCore.SelectEntity(targetEntityMcid, out var terrainMapUiEntityCid);
		if (playQuestTrackHint)
		{
			if (uIN_MapEntityIcon != null)
			{
				uIN_MapEntityIcon.ShowQuestTrackHint().Forget();
			}
			else if (terrainMapUiEntityCid != 0)
			{
				LogGame.LogError($"任务跟踪配置错误：地区 {regionCid} 的实体 {targetEntityMcid} 使用 MapUiEntity {terrainMapUiEntityCid}，StaticTerrainMimetic=true 的拟态地形无法在地图上选中，不能配置为任务跟踪目标。");
			}
		}
	}

	private void OnMapBackgroundLoaded()
	{
		Vector3 worldPos = (Singleton<GameplayAreaManager>.Instance.curSceneArea?.GetPlayerAvatarEntity())?.transform.position ?? Vector3.zero;
		_mapCore.Focus(worldPos);
	}

	private void RefreshCollections()
	{
		if (_validCollectionDataList == null)
		{
			_validCollectionDataList = new List<(RegionEntityCollectType, int, int)>();
		}
		_validCollectionDataList.Clear();
		RegionEntityCollectType[] collectionTypes = _collectionTypes;
		foreach (RegionEntityCollectType regionEntityCollectType in collectionTypes)
		{
			CfgRegionInstance cfgRegionInstance = TableCenter.regionInstance.Get(_selectedRegionCid);
			if ((regionEntityCollectType != RegionEntityCollectType.SoulShade || Singleton<FunctionModule>.Instance.CheckIsOpen(10023)) && cfgRegionInstance.IsCollectValid(regionEntityCollectType))
			{
				int item = cfgRegionInstance.EntityCollectItem.get_Item((int)regionEntityCollectType);
				int item2 = cfgRegionInstance.EntityCollectItemNum.get_Item((int)regionEntityCollectType);
				_validCollectionDataList.Add((regionEntityCollectType, item, item2));
			}
		}
		_collectionList.RefillCells(_validCollectionDataList.Count);
	}

	private void OnCollectionItemUpdate(UIN_MapCollectionIten cell, int index)
	{
		var (type, itemCid, total) = _validCollectionDataList.get_Item(index);
		cell.Show(type, itemCid, total);
	}

	private void ShowWorld()
	{
		ShowPanel(SidePanelType.World, null, 0, 0, 0);
	}

	private void ShowEntityInfo(MapUIEntityData entity)
	{
		ShowPanel(SidePanelType.EntityInfo, entity, 0, 0, 0);
	}

	private void ShowQuest(MapUIEntityData entity, int questCid)
	{
		ShowPanel(SidePanelType.Quest, entity, questCid, 0, 0);
	}

	private void ShowRegion(int worldGroupId, int defaultSelectRegion)
	{
		ShowPanel(SidePanelType.Region, null, 0, worldGroupId, defaultSelectRegion);
	}

	private void ShowPanel(SidePanelType type, MapUIEntityData entity, int questCid, int worldGroupId, int defaultSelectRegion)
	{
		_curSidePanel?.Hide();
		ui.btnToDefaultPanel.gameObject.SetActive(type != SidePanelType.Region);
		bool flag = true;
		switch (type)
		{
		case SidePanelType.Region:
			_regionPanel.Show(_regionCategories.get_Item(worldGroupId), defaultSelectRegion, _regionCategoryIsOn);
			break;
		case SidePanelType.World:
			_worldPanel.Show(_regionCategories);
			break;
		case SidePanelType.EntityInfo:
			_entityInfoPanel.Show(_selectedRegionCid, entity, _mapCore.entityDataList);
			break;
		case SidePanelType.Quest:
			_questPanel.Show(_selectedRegionCid, entity, questCid, _mapCore.entityDataList);
			break;
		default:
			LogGame.LogError($"Not supported: {type}");
			flag = false;
			break;
		}
		_curSidePanel = (flag ? _panels[(int)type] : null);
	}

	private void OnClickBtnToDefaultPanel()
	{
		_mapCore.ClearEntitySelection();
		ShowRegion(GetWorldGroupIdOfRegion(_selectedRegionCid), _selectedRegionCid);
	}

	private void OnEntityIconSelected(MapUIEntityData data)
	{
		ShowEntityInfo(data);
	}

	private void OnRegionItemSelected(int regionCid)
	{
		int selectEntityOnOpen = _selectEntityOnOpen;
		bool playQuestTrackHintOnOpen = _playQuestTrackHintOnOpen;
		_selectEntityOnOpen = 0;
		_playQuestTrackHintOnOpen = false;
		ShowMap(regionCid, selectEntityOnOpen, playQuestTrackHintOnOpen).Forget();
	}

	private void OnMapRootScaleByTouch(float value)
	{
		_scaleSlider.UpdateScaleValue(value);
	}

	private void OnScaleSliderValueChanged(float value)
	{
		_mapCore.Scale(value);
	}

	private void OnClickBtnWorldPanel()
	{
		ShowWorld();
	}

	private void OnClickWorld(int worldGroupId)
	{
		ShowRegion(worldGroupId, Singleton<GameplayAreaManager>.Instance.curSceneArea.curRegionCid);
	}

	private int GetWorldGroupIdOfRegion(int regionCid)
	{
		CfgRegionInstance cfgRegionInstance = TableCenter.regionInstance.Get(regionCid);
		return TableCenter.regionCategory.Get(cfgRegionInstance.Category).WorldGroup;
	}

	private void OnClickQuestItem(MapUIEntityData entityData, int questCid)
	{
		ShowQuest(entityData, questCid);
	}

	private void OnClickBtnIconIntroduce()
	{
		OpenUI<UIMapIconIntroduce>();
	}
}
