using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class UIN_BaseMapContainer : UIBaseNode
{
	protected class UIB_UIN_BaseMapContainer
	{
		public RectTransform bgRoot { get; protected set; }

		public RectTransform layer1 { get; protected set; }

		public RectTransform layer2 { get; protected set; }

		public RectTransform layer3 { get; protected set; }

		public RectTransform root { get; protected set; }

		public RectTransform player { get; protected set; }

		public RectTransform trackFrame { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("bgRoot", out var value);
			bgRoot = value;
			__binding.TryGetVariableValue<RectTransform>("layer1", out var value2);
			layer1 = value2;
			__binding.TryGetVariableValue<RectTransform>("layer2", out var value3);
			layer2 = value3;
			__binding.TryGetVariableValue<RectTransform>("layer3", out var value4);
			layer3 = value4;
			__binding.TryGetVariableValue<RectTransform>("root", out var value5);
			root = value5;
			__binding.TryGetVariableValue<RectTransform>("player", out var value6);
			player = value6;
			__binding.TryGetVariableValue<RectTransform>("trackFrame", out var value7);
			trackFrame = value7;
		}
	}

	public enum MapType
	{
		Comprehensive,
		RealtimeAround
	}

	protected UIMapBackground _mapBackground;

	protected CfgScene _cfgScene;

	protected List<UIN_MapEntityIcon> _allEntityIcons = new List<UIN_MapEntityIcon>();

	protected UIN_MapEntityIcon _selectedEntityIcon;

	protected Dictionary<int, List<UIN_MapEntityIcon>> _roomEntityMap = new Dictionary<int, List<UIN_MapEntityIcon>>();

	private bool _showProcessing;

	private bool _isMapActive;

	protected UIB_UIN_BaseMapContainer ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected abstract MapType type { get; }

	protected abstract Quaternion mapRotationOffset { get; }

	public float factor => _cfgScene.MapDefaultScale;

	public List<MapUIEntityData> entityDataList { get; protected set; } = new List<MapUIEntityData>();

	public int regionCid { get; protected set; }

	protected int playerRoomId
	{
		get
		{
			IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
			if (curSceneArea == null)
			{
				return 0;
			}
			if (regionCid == 0)
			{
				return 0;
			}
			int playerMapRoom = curSceneArea.playerMapRoom;
			if (regionCid == curSceneArea.curRegionCid)
			{
				return playerMapRoom;
			}
			return 0;
		}
	}

	public bool isDisabled
	{
		get
		{
			if (_isMapActive)
			{
				return !isActive;
			}
			return true;
		}
	}

	protected bool isTrackingEntity => ui.trackFrame.gameObject.activeSelf;

	public event Action<MapUIEntityData> onEntityIconSelected;

	public event Action onMapBackgroundLoaded;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BaseMapContainer();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.trackFrame.gameObject.SetActive(value: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_cfgScene = null;
		ReleaseAll();
		ui.trackFrame.gameObject.SetActive(value: false);
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<int, int>(MsgEventType.TrackEntityChanged, OnTrackEntityChanged);
	}

	protected override void OnDispose()
	{
		onEntityIconSelected = null;
		onMapBackgroundLoaded = null;
	}

	protected abstract UniTask HandleEntityIconsOnShow(int regionCid);

	public async UniTask Show(int regionCid)
	{
		if (_showProcessing)
		{
			LogGame.LogError($"地图加载中Show再次被调用。cur region：{this.regionCid}, new region: {regionCid}");
		}
		_showProcessing = true;
		ReleaseAll();
		Show();
		_isMapActive = true;
		this.regionCid = regionCid;
		CfgRegionInstance cfgRegionInstance = TableCenter.regionInstance.Get(regionCid);
		_cfgScene = TableCenter.scene.Get(cfgRegionInstance.SceneId);
		ui.root.anchoredPosition = Vector2.zero;
		ui.root.localScale = Vector3.one;
		_mapBackground = await Singleton<UIMapPublicPool>.Instance.LoadBackground(_cfgScene.MapBackground_fullPath);
		if (isDisabled)
		{
			_mapBackground = null;
			_showProcessing = false;
			return;
		}
		if (_mapBackground != null)
		{
			_mapBackground.transform.SetParent(ui.bgRoot, worldPositionStays: false);
			_mapBackground.InitView(mapRotationOffset * (_cfgScene.BlockOffset.ToVector2() * (0f - factor) + _cfgScene.MapBGOffset.ToVector2()), mapRotationOffset);
		}
		onMapBackgroundLoaded?.Invoke();
		await HandleEntityIconsOnShow(regionCid);
		if (isDisabled)
		{
			_showProcessing = false;
			return;
		}
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		RefreshTrackingEntity(curSceneArea?.curRegionCid ?? 0, (curSceneArea?.GetTrackingEntity()?.id).GetValueOrDefault());
		_showProcessing = false;
	}

	protected virtual void AddNormalEntity(MapUIEntityData entityData, int playerRoomId)
	{
		UIN_MapEntityIcon one = Singleton<UIMapPublicPool>.Instance.entityIconPool.GetOne();
		if (belongWindow != null)
		{
			one.SetParentNodeForFreeChild(belongWindow);
		}
		if (type == MapType.Comprehensive)
		{
			one.onSelect += OnSelectIcon;
		}
		Transform parent = ui.layer1;
		if ((entityData.isCheckPoint && entityData.isCheckPointActive) || entityData.isMainQuestTarget)
		{
			parent = ui.layer3;
		}
		one.transform.SetParent(parent, worldPositionStays: false);
		one.Show(entityData, type, mapRotationOffset, Singleton<UIMapPublicPool>.Instance.entityIconResLoader, factor, playerRoomId).Forget();
		one.transform.anchoredPosition = WorldPos2MapPos(entityData.position);
		if (!_roomEntityMap.TryGetValue(entityData.mapRoomId, out var value))
		{
			value = ListPool<UIN_MapEntityIcon>.Get();
			_roomEntityMap.Add(entityData.mapRoomId, value);
		}
		value.Add(one);
		_allEntityIcons.Add(one);
	}

	protected void RemoveIcon(UIN_MapEntityIcon icon)
	{
		if (_roomEntityMap.TryGetValue(icon.data.mapRoomId, out var value))
		{
			value.Remove(icon);
		}
		icon.transform.SetParent(ManagerCenter.UI.commonPoolRoot, worldPositionStays: false);
		icon.SetParentNodeForFreeChild(null);
		Singleton<UIMapPublicPool>.Instance.entityIconPool.HideOne(icon);
		_allEntityIcons.Remove(icon);
	}

	private void OnSelectIcon(UIN_MapEntityIcon icon)
	{
		ClearEntitySelection();
		_selectedEntityIcon = icon;
		onEntityIconSelected?.Invoke(icon.data);
	}

	public void ClearEntitySelection()
	{
		if (_selectedEntityIcon != null)
		{
			_selectedEntityIcon.isOn = false;
			_selectedEntityIcon = null;
		}
	}

	public virtual void Focus(Vector3 worldPos)
	{
		ui.root.anchoredPosition = WorldPos2MapPos(worldPos) * -1f;
		UpdatePlayer();
	}

	public void UpdatePlayer()
	{
		IGameplaySceneArea curSceneArea = Singleton<GameplayAreaManager>.Instance.curSceneArea;
		int num = curSceneArea?.curRegionCid ?? 0;
		ui.player.gameObject.SetActive(regionCid == num);
		if (regionCid == num)
		{
			TViewEntity playerAvatarEntity = curSceneArea.GetPlayerAvatarEntity();
			ui.player.anchoredPosition = WorldPos2MapPos(playerAvatarEntity.transform.position);
			ui.player.localRotation = WorldRotation2MapRotation(playerAvatarEntity.transform.rotation, mapRotationOffset);
		}
	}

	protected Vector2 WorldPos2MapPos(Vector3 worldPos)
	{
		return mapRotationOffset * new Vector2(worldPos.x, worldPos.z) * factor;
	}

	protected void RefreshTrackingEntity(int playerRegionCid, int trackingEntityId)
	{
		bool num = regionCid == playerRegionCid && trackingEntityId != 0;
		ui.trackFrame.gameObject.SetActive(value: false);
		if (!num)
		{
			return;
		}
		foreach (MapUIEntityData entityData in entityDataList)
		{
			if (entityData.entityId == trackingEntityId)
			{
				ui.trackFrame.gameObject.SetActive(value: true);
				ui.trackFrame.anchoredPosition = WorldPos2MapPos(entityData.position);
				break;
			}
		}
	}

	private void OnTrackEntityChanged(int playerRegionCid, int entityId)
	{
		RefreshTrackingEntity(playerRegionCid, entityId);
	}

	protected void HighlightRoom(int roomId)
	{
		foreach (KeyValuePair<int, List<UIN_MapEntityIcon>> item in _roomEntityMap)
		{
			foreach (UIN_MapEntityIcon item2 in item.Value)
			{
				item2.RefreshColor(roomId);
			}
		}
		_mapBackground?.HilightRoom(roomId);
	}

	internal static Quaternion WorldRotation2MapRotation(Quaternion worldRotation, Quaternion mapRotationOffset)
	{
		return mapRotationOffset * Quaternion.Euler(0f, 0f, 0f - worldRotation.eulerAngles.y);
	}

	public virtual void ReleaseAll()
	{
		UIItemPool<UIN_MapEntityIcon> entityIconPool = Singleton<UIMapPublicPool>.Instance.entityIconPool;
		foreach (UIN_MapEntityIcon allEntityIcon in _allEntityIcons)
		{
			allEntityIcon.transform.SetParent(ManagerCenter.UI.commonPoolRoot, worldPositionStays: false);
			allEntityIcon.SetParentNodeForFreeChild(null);
			entityIconPool.HideOne(allEntityIcon);
		}
		_allEntityIcons.Clear();
		foreach (KeyValuePair<int, List<UIN_MapEntityIcon>> item in _roomEntityMap)
		{
			ListPool<UIN_MapEntityIcon>.Put(item.Value);
		}
		_roomEntityMap.Clear();
		_mapBackground?.ResetView();
		_mapBackground = null;
		_isMapActive = false;
		_selectedEntityIcon = null;
	}
}
