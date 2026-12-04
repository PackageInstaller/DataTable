#define LOG_PUBLISH
#define MiniMap_Debug
using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public abstract class AbstractMapHandler : IMapHandler
{
	private float Radius = 120f;

	protected Transform transmask;

	protected Transform transcontainer;

	protected Transform transelementContainer;

	private bool _disposed;

	protected MapStyle mInitMapStyle;

	protected MapStyle mMapStyle;

	public Vector2 ZoomLevel = Vector2.one;

	protected float CurScaleFactor = 1f;

	protected float CurBlipScaleFactor = 1f;

	protected bool LockRotation;

	protected bool KeepCenter = true;

	protected bool RadarLockRotation;

	public float FieldOfViewScale = 1f;

	public float BlipScale = 1f;

	protected Vector3 MapOrigin;

	protected Vector3 MapRotation = Vector3.zero;

	protected Vector2 MapSize;

	protected Vector2 RadarSize = new Vector2(1024f, 1024f);

	public Vector2 WorldToRadarScale;

	protected Vector3 RadarViewpointWorld;

	protected Vector2 RadarViewpointMap;

	protected Vector3 RadarRotation;

	protected Vector3 mCompassRotaion = Vector3.zero;

	protected Vector2 mMapPostion = Vector2.zero;

	protected Vector2 mMapScale = Vector2.zero;

	private HudDataService _hudDataService;

	private PoolService _poolService;

	protected NavigationDataController navigationController;

	protected Dictionary<uint, BlipObject> mBlipObjectDic = new Dictionary<uint, BlipObject>();

	protected Dictionary<uint, EnemyBlipObject> mEnemyBlipObjectDic = new Dictionary<uint, EnemyBlipObject>();

	protected Dictionary<uint, TurretBlipObject> mTurretBlipObjectDic = new Dictionary<uint, TurretBlipObject>();

	protected Dictionary<uint, InteractBlipObject> mInteractBlipObjectDic = new Dictionary<uint, InteractBlipObject>();

	protected MissionBlipObject mMissionBlipObject;

	protected Transform playerRenderRoot;

	protected Transform enemyRenderRoot;

	protected Transform missionRenderRoot;

	protected List<Transform> renderRootLst = new List<Transform>();

	protected GameObject tempRenderRoot;

	protected IMapModifier _mapModifier;

	protected MiniMapController _miniMapController;

	protected Vector2 xRot = Vector2.right;

	protected Vector2 yRot = Vector2.up;

	protected Vector2 xDRot = -Vector2.right;

	protected Vector2 yDRot = -Vector2.up;

	private string mMapTexPath = string.Empty;

	private uint lastFrame;

	private const uint UpdateInterval = 4u;

	protected uint lastUpdateFrame;

	public ulong SceneName { get; set; }

	protected virtual eMapControllerId GetMapId()
	{
		return eMapControllerId.None;
	}

	public AbstractMapHandler(MapStyle stype)
	{
		mInitMapStyle = stype;
		CurScaleFactor = 1f;
	}

	public virtual void Init(Transform mask, Transform container, Transform elementContainer)
	{
		try
		{
			transmask = mask;
			transcontainer = container;
			transelementContainer = elementContainer;
			_hudDataService = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<HudDataService>("HudDataService");
			_poolService = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IService>("NewPoolService") as PoolService;
			navigationController = _hudDataService.navigationController;
			mMapPostion = Vector2.zero;
			mMapScale = Vector2.zero;
			SetMapScale(CurScaleFactor);
			transcontainer.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
			transcontainer.localEulerAngles = Vector3.zero;
			transelementContainer.localScale = Vector3.one * CurScaleFactor;
			if (transelementContainer.childCount > 0 && playerRenderRoot == null)
			{
				Transform child = transelementContainer.GetChild(0);
				tempRenderRoot = child.gameObject;
				tempRenderRoot.SetActive(value: false);
				GameObject gameObject = UnityEngine.Object.Instantiate(tempRenderRoot, transelementContainer.transform, worldPositionStays: false);
				gameObject.SetActive(value: true);
				Transform transform = gameObject.transform;
				missionRenderRoot = transform;
				GameObject gameObject2 = UnityEngine.Object.Instantiate(tempRenderRoot, transelementContainer.transform, worldPositionStays: false);
				gameObject2.SetActive(value: true);
				Transform transform2 = gameObject2.transform;
				enemyRenderRoot = transform2;
				GameObject gameObject3 = UnityEngine.Object.Instantiate(tempRenderRoot, transelementContainer.transform, worldPositionStays: false);
				gameObject3.SetActive(value: true);
				Transform transform3 = gameObject3.transform;
				playerRenderRoot = transform3;
			}
		}
		catch (Exception ex)
		{
			Log.Error("[Radar]  AbstractMapHandler Init error: " + ex);
		}
		InitMap();
	}

	public void Shutdown()
	{
		foreach (KeyValuePair<uint, BlipObject> item in mBlipObjectDic)
		{
			_poolService.GetDefault().Release(item.Value.gameObject);
		}
		foreach (KeyValuePair<uint, EnemyBlipObject> item2 in mEnemyBlipObjectDic)
		{
			_poolService.GetDefault().Release(item2.Value.gameObject);
		}
		foreach (KeyValuePair<uint, TurretBlipObject> item3 in mTurretBlipObjectDic)
		{
			_poolService.GetDefault().Release(item3.Value.gameObject);
		}
		foreach (KeyValuePair<uint, InteractBlipObject> item4 in mInteractBlipObjectDic)
		{
			_poolService.GetDefault().Release(item4.Value.gameObject);
		}
		if (mMissionBlipObject != null)
		{
			_poolService.GetDefault().Release(mMissionBlipObject.gameObject);
		}
		mBlipObjectDic.Clear();
		mEnemyBlipObjectDic.Clear();
		mTurretBlipObjectDic.Clear();
		mInteractBlipObjectDic.Clear();
		mMissionBlipObject = null;
		UnityEngine.Object.Destroy(playerRenderRoot.gameObject);
		UnityEngine.Object.Destroy(enemyRenderRoot.gameObject);
		UnityEngine.Object.Destroy(missionRenderRoot.gameObject);
		for (int num = renderRootLst.Count - 1; num >= 0; num--)
		{
			UnityEngine.Object.Destroy(renderRootLst.get_Item(num).gameObject);
		}
		if ((bool)_miniMapController)
		{
			_miniMapController.Clear();
			UnityEngine.Object.Destroy(_miniMapController.gameObject);
			_miniMapController = null;
		}
	}

	public void ResetMap()
	{
		mMapPostion = Vector2.zero;
		mMapScale = Vector2.zero;
		SetMapScale(CurScaleFactor);
		transcontainer.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
		transcontainer.localEulerAngles = Vector3.zero;
	}

	private void InitMap()
	{
		try
		{
			if (_hudDataService.SceneID > 0 && _hudDataService.PBService != null)
			{
				BaseSceneConfig baseSceneConfig = _hudDataService.PBService.GetTables().TbBaseSceneConfig.Get(_hudDataService.SceneID);
				SceneGameModeConfig sceneGameModeConfig = _hudDataService.PBService.GetTables().TbGameModesConfig.Get((int)DSConnectionBlackBoard.GameMapId);
				if (baseSceneConfig != null)
				{
					loadMap(baseSceneConfig.SceneMapPath, baseSceneConfig.SceneMap);
					ulong sceneName = (ulong)((sceneGameModeConfig == null || !sceneGameModeConfig.SceneName.HasValue) ? baseSceneConfig.Name.Value : sceneGameModeConfig.SceneName.Value);
					MapOrigin = new Vector3(baseSceneConfig.CenterX, baseSceneConfig.CenterY, baseSceneConfig.CenterZ);
					MapSize = new Vector2(baseSceneConfig.MapSizeX, baseSceneConfig.MapSizeY);
					MapRotation = new Vector3(0f, baseSceneConfig.MapRotation, 0f);
					SceneName = sceneName;
					FieldOfViewScale = baseSceneConfig.MiniMapFOV;
					WorldToRadarScale = GetWorldToRadarScale();
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error("[Radar] InitMap error: " + ex);
		}
	}

	public virtual void AddListeners()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.AddListenerCB<uint>(7001u, RemovePlayer);
			service?.AddListenerCB<uint>(7006u, RemoveEnemy);
			service?.AddListenerCB<uint>(7101u, RemoveTurret);
			service?.AddListenerCB<uint>(6512u, RemoveInteract);
			service?.AddListenerCB<uint>(6513u, RemoveInteract);
			Signals.Get<DirectionEndSignal>().AddListener(RemoveMission);
		}
	}

	public virtual void RemoveListeners()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
			service?.RemoveListenerCB<uint>(7001u, RemovePlayer);
			service?.RemoveListenerCB<uint>(7006u, RemoveEnemy);
			service?.RemoveListenerCB<uint>(7101u, RemoveTurret);
			service?.RemoveListenerCB<uint>(6512u, RemoveInteract);
			service?.RemoveListenerCB<uint>(6513u, RemoveInteract);
			Signals.Get<DirectionEndSignal>().RemoveListener(RemoveMission);
		}
		SetBoxCountChangeCallback(null);
	}

	public virtual BlipObject CreateBlipElment()
	{
		BlipObject component = _poolService.GetDefault().Spawn("PlayerStyleBlip", playerRenderRoot).GetGameObject()
			.GetComponent<BlipObject>();
		component.Clear();
		component.IsActive = false;
		component.transform.localScale = Vector3.one * CurBlipScaleFactor;
		component.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		return component;
	}

	public void CreatePlayer(uint dataID)
	{
		if (!mBlipObjectDic.TryGetValue(dataID, out var value))
		{
			value = CreateBlipElment();
			mBlipObjectDic.Add(dataID, value);
		}
	}

	public void RemovePlayer(uint dataID)
	{
		if (mBlipObjectDic.TryGetValue(dataID, out var value))
		{
			_poolService.GetDefault().Release(value.gameObject, keepParent: true);
			mBlipObjectDic.Remove(dataID);
			Debug("RemovePlayer", $"Remove({dataID})");
		}
	}

	public EnemyBlipObject CreateEnemyBlipElement(EnemyBlipElement data)
	{
		IRecycleObject recycleObject = _poolService.GetDefault().Spawn("NmlEnemyStyleBlip", enemyRenderRoot);
		EnemyBlipObject component = recycleObject.GetGameObject().GetComponent<EnemyBlipObject>();
		component.Clear();
		component.IsActive = false;
		Transform[] componentsInChildren = component.GetComponentsInChildren<Transform>(includeInactive: true);
		transmask.GetComponent<UISoftMask>().UpdateChildrenMaskable(componentsInChildren);
		recycleObject.GetGameObject().transform.localScale = Vector3.one * CurBlipScaleFactor;
		component.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		component.Init(data.MonsterType, data.GroupId, data.BirthTime, data.IconId, data.ShowLv);
		component.EntityId = data.EntityID;
		return component;
	}

	public virtual void RemoveEnemy(uint dataID)
	{
		if (mEnemyBlipObjectDic.TryGetValue(dataID, out var value))
		{
			mEnemyBlipObjectDic.Remove(dataID);
			if (value != null)
			{
				_poolService.GetDefault().Release(value.gameObject, keepParent: true);
			}
		}
	}

	public TurretBlipObject CreateTurretBlipElement(uint groupId, bool isTeamMate)
	{
		TurretBlipObject component = _poolService.GetDefault().Spawn("TurretStyleBlip", null).GetGameObject()
			.GetComponent<TurretBlipObject>();
		component.Clear();
		component.IsActive = false;
		component.Init(groupId, isTeamMate);
		SetParent(component);
		component.transform.localScale = Vector3.one * CurBlipScaleFactor;
		component.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		return component;
	}

	public virtual void RemoveTurret(uint dataID)
	{
		if (mTurretBlipObjectDic.TryGetValue(dataID, out var value))
		{
			value.Clear();
			mTurretBlipObjectDic.Remove(dataID);
			if (value != null)
			{
				_poolService.GetDefault().Release(value.gameObject, keepParent: true);
			}
		}
	}

	public InteractBlipObject CreateInteractBlipElement(InteractBlipElement date)
	{
		int interactSubType = date.InteractSubType;
		int disaplayIcon = date.DisaplayIcon;
		InteractBlipObject component = _poolService.GetDefault().Spawn("InteractStyleBlip", null).GetGameObject()
			.GetComponent<InteractBlipObject>();
		component.Init();
		component.Clear();
		component.IsActive = false;
		SetParent(component);
		Vector3 vector;
		if (mInitMapStyle == MapStyle.MapMinimap)
		{
			if (interactSubType == 5)
			{
				vector = new Vector3(1.2f, 1.2f, 1.2f) * CurBlipScaleFactor;
			}
			else
			{
				vector = Vector3.one * CurBlipScaleFactor;
				if (date.HasFlags(eInteractDisplayType.ADAPT_AREA))
				{
					Vector2 areaScale = GetWorldToRadarScale() / vector;
					component.SetAreaScale(areaScale);
				}
			}
		}
		else
		{
			vector = Vector3.one * CurBlipScaleFactor;
			if (date.HasFlags(eInteractDisplayType.ADAPT_AREA))
			{
				component.SetAreaScale(GetWorldToRadarScale());
			}
		}
		component.transform.localScale = vector;
		component.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		component.SetIcon(disaplayIcon);
		return component;
	}

	public virtual void CreateInteract(uint dataID)
	{
	}

	public virtual void RemoveInteract(uint dataID)
	{
		if (mInteractBlipObjectDic.TryGetValue(dataID, out var value))
		{
			if (value != null && value.gameObject != null)
			{
				_poolService.GetDefault().Release(value.gameObject, keepParent: true);
			}
			mInteractBlipObjectDic.Remove(dataID);
		}
	}

	public MissionBlipObject CreateMissionBlipElement()
	{
		MissionBlipObject component = _poolService.GetDefault().Spawn("MissionStyleBlip", missionRenderRoot).GetGameObject()
			.GetComponent<MissionBlipObject>();
		component.Clear();
		component.IsActive = false;
		component.transform.localScale = Vector3.one * CurBlipScaleFactor;
		component.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		return component;
	}

	public virtual void RemoveMission()
	{
		if (mMissionBlipObject != null)
		{
			_poolService.GetDefault().Release(mMissionBlipObject.gameObject, keepParent: true);
			mMissionBlipObject = null;
		}
	}

	protected void ApplySpectatorModes()
	{
		MapStyle mapStyle = mInitMapStyle;
		SwitchRadarToRound(mapStyle);
	}

	protected virtual void SwitchRadarToRound(MapStyle mapStyle)
	{
		if (_mapModifier == null || mapStyle != mMapStyle)
		{
			mMapStyle = mapStyle;
			switch (mapStyle)
			{
			case MapStyle.RadarCircle:
				_mapModifier = new RadarCircleMapModifier();
				_mapModifier.Init(transmask);
				break;
			case MapStyle.RadarSquare:
				_mapModifier = new RadarSquareMapModifier();
				_mapModifier.Init(transmask);
				break;
			case MapStyle.MapMinimap:
				_mapModifier = new MapMinimapModifier();
				_mapModifier.Init(transmask);
				RadarViewpointMap = -TransformPosition(navigationController.GetObserverPlayerPos());
				break;
			}
			_mapModifier.ModifierMapState(ref LockRotation, ref KeepCenter);
			ResetMap();
		}
	}

	protected void PositionRadarViewpoint()
	{
		Vector3 mapOrigin = MapOrigin;
		switch (mMapStyle)
		{
		case MapStyle.RadarCircle:
		case MapStyle.RadarSquare:
			if (KeepCenter)
			{
				RadarViewpointWorld = navigationController.GetObserverPlayerPos();
			}
			else
			{
				RadarViewpointWorld = mapOrigin;
			}
			if (!RadarLockRotation)
			{
				RadarRotation = navigationController.GetObserverPlayerRotation();
			}
			else
			{
				RadarRotation = MapRotation;
			}
			break;
		case MapStyle.MapMinimap:
			RadarViewpointWorld = mapOrigin;
			RadarRotation = MapRotation;
			break;
		}
	}

	public virtual void SetParent(AbstracBlipObject element)
	{
		if (renderRootLst.Count <= element.RenderOrder)
		{
			for (int i = renderRootLst.Count; i <= element.RenderOrder; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(tempRenderRoot, transelementContainer.transform, worldPositionStays: false);
				gameObject.SetActive(value: true);
				Transform transform = gameObject.transform;
				transform.SetSiblingIndex(i);
				renderRootLst.Add(transform);
			}
		}
		element.transform.SetParent(renderRootLst.get_Item(element.RenderOrder), worldPositionStays: false);
		Transform[] componentsInChildren = element.transform.GetComponentsInChildren<Transform>(includeInactive: true);
		transmask.GetComponent<UISoftMask>().UpdateChildrenMaskable(componentsInChildren);
	}

	protected virtual Vector2 TransformPosition(Vector3 worldPosition)
	{
		Vector3 vector = worldPosition - RadarViewpointWorld;
		Vector2 result;
		if (mMapStyle == MapStyle.MapMinimap || LockRotation)
		{
			Vector3 vector2 = Quaternion.Euler(0f, 0f - MapRotation.y, 0f) * vector;
			result = new Vector2(vector2.x, vector2.z);
		}
		else
		{
			Vector3 vector3 = Quaternion.Euler(0f, 0f - RadarRotation.y, 0f) * vector;
			result = new Vector2(vector3.x, vector3.z);
		}
		result.x *= WorldToRadarScale.x;
		result.y *= WorldToRadarScale.y;
		float num = ((mMapStyle != MapStyle.MapMinimap) ? FieldOfViewScale : 1f);
		result.x *= ZoomLevel.x * num;
		result.y *= ZoomLevel.y * num;
		return result;
	}

	protected virtual void TransformPlayerToHudMap(BlipElement blipObject, out Vector2 hudPosition, out Vector3 hudRotation, out bool outOfBounds)
	{
		hudPosition = TransformPosition(blipObject.Position);
		hudRotation = Vector3.zero;
		outOfBounds = false;
		hudPosition = KeepInBounds(hudPosition, out outOfBounds);
		if (outOfBounds)
		{
			hudRotation = OutBoundsRotation(hudPosition);
		}
		if (!outOfBounds)
		{
			if (blipObject.IsDead || !blipObject.IsSpotted || (blipObject.PlayerType == 7 && !blipObject.IsSelected))
			{
				hudRotation = Vector3.zero;
			}
			else
			{
				hudRotation = TransformRotation(blipObject.Angle);
			}
		}
	}

	protected virtual void TransformPortalToHudMap(InteractBlipElement blipObject, out Vector2 hudPosition, out Vector3 hudRotation, out bool outOfBounds)
	{
		hudPosition = TransformPosition(blipObject.Position);
		hudRotation = Vector3.zero;
		outOfBounds = false;
		if (mMapStyle != MapStyle.MapMinimap)
		{
			hudPosition = KeepInBounds(hudPosition, out outOfBounds);
			if (outOfBounds)
			{
				hudRotation = OutBoundsRotation(hudPosition);
			}
		}
		if (!outOfBounds)
		{
			hudRotation = Vector3.zero;
		}
	}

	protected virtual void TransformDropToHudMap(DropItemBlipElement blipObject, out Vector2 hudPosition, out Vector3 hudRotation, out bool outOfBounds)
	{
		hudPosition = TransformPosition(blipObject.Position);
		hudRotation = Vector3.zero;
		outOfBounds = false;
		hudPosition = KeepInBounds(hudPosition, out outOfBounds);
		if (outOfBounds)
		{
			hudRotation = OutBoundsRotation(hudPosition);
		}
		if (!outOfBounds)
		{
			hudRotation = Vector3.zero;
		}
	}

	protected virtual void TransformMissionToHudMap(MissionBlipElement blipObject, out Vector2 hudPosition, out Vector3 hudRotation, out bool outOfBounds)
	{
		hudPosition = TransformPosition(blipObject.Position);
		hudRotation = Vector3.zero;
		outOfBounds = false;
		if (mMapStyle != MapStyle.MapMinimap)
		{
			hudPosition = KeepInBounds(hudPosition, out outOfBounds);
			if (outOfBounds)
			{
				hudRotation = OutBoundsRotation(hudPosition);
			}
		}
		if (!outOfBounds)
		{
			hudRotation = Vector3.zero;
		}
	}

	protected Vector2 MinimapRotationOffset(Vector2 position)
	{
		return position.x * xRot + position.y * yRot;
	}

	protected Vector3 DeTransformPosition(Vector2 position)
	{
		float num = ((mMapStyle != MapStyle.MapMinimap) ? FieldOfViewScale : 1f);
		position.x /= ZoomLevel.x * num;
		position.y /= ZoomLevel.y * num;
		Vector3 position2 = new Vector3(position.x, position.y, 0f);
		if (!LockRotation)
		{
			position2 = DeMinimapRotationOffset(position2);
		}
		return new Vector3(position2.x / WorldToRadarScale.x, 0f, position2.y / WorldToRadarScale.y) + RadarViewpointWorld;
	}

	public void SetFieldOfViewScale(float scale)
	{
		FieldOfViewScale = Mathf.Max(0.1f, scale);
		SetMapScale(CurScaleFactor);
	}

	public void SetBlipScale(float scale)
	{
		CurBlipScaleFactor = scale;
		foreach (BlipObject value in mBlipObjectDic.Values)
		{
			value.transform.localScale = Vector3.one * scale;
		}
		foreach (EnemyBlipObject value2 in mEnemyBlipObjectDic.Values)
		{
			value2.transform.localScale = Vector3.one * scale;
		}
		foreach (TurretBlipObject value3 in mTurretBlipObjectDic.Values)
		{
			value3.transform.localScale = Vector3.one * scale;
		}
		foreach (InteractBlipObject value4 in mInteractBlipObjectDic.Values)
		{
			value4.transform.localScale = Vector3.one * scale;
		}
	}

	protected Vector3 DeMinimapRotationOffset(Vector3 position)
	{
		DeserializeCalculateCenterRotate(RadarRotation);
		return position.x * xDRot + position.y * yDRot;
	}

	protected virtual void DeserializeCalculateCenterRotate(Vector3 rotation)
	{
		Vector3 euler = -rotation;
		euler.x = 0f;
		Quaternion quaternion = Quaternion.Euler(euler);
		Vector3 vector = quaternion * Vector3.right;
		Vector3 vector2 = quaternion * Vector3.forward;
		xDRot.x = vector.x;
		xDRot.y = 0f - vector.z;
		yDRot.x = 0f - vector2.x;
		yDRot.y = vector2.z;
	}

	protected virtual void CalculateCenterRotate(Vector3 rotation)
	{
		rotation.x = 0f;
		Quaternion quaternion = Quaternion.Euler(rotation);
		Vector3 vector = quaternion * Vector3.right;
		Vector3 vector2 = quaternion * Vector3.forward;
		xRot.x = vector.x;
		xRot.y = 0f - vector.z;
		yRot.x = 0f - vector2.x;
		yRot.y = vector2.z;
	}

	private void loadMap(string mapPath, string mapTexPath)
	{
		Debug("loadMap", "loadMap begin:" + mapPath + "---" + mapTexPath);
		mMapTexPath = mapTexPath;
		if (!string.IsNullOrEmpty(mapPath))
		{
			transcontainer.GetComponent<RawImage>().enabled = false;
			AssetFacade4Battle.LoadAssetAsync<GameObject>(mapPath, OnMapLoadCompleted, null);
		}
		else if (!string.IsNullOrEmpty(mapTexPath))
		{
			transcontainer.GetComponent<RawImage>().enabled = true;
			loadMapTex(mapTexPath);
		}
	}

	private void OnMapLoadCompleted(IUserAsset asset, object param)
	{
		if (asset == null)
		{
			Log.Error($"[MiniMap] loadMap error: asset is null :{_hudDataService.SceneID}");
		}
		if (asset.IsDone())
		{
			if (transmask == null)
			{
				Log.Error("[Minimap] OnMapLoadCompleted error, transmask == null");
				return;
			}
			GameObjectEncasing gameObjectEncasing = AssetBundleManager.Instantiate(asset, transcontainer);
			if (gameObjectEncasing == null || gameObjectEncasing.obj == null)
			{
				Log.Error("[Minimap] OnMapLoadCompleted error, prefab == null");
				return;
			}
			RectTransform component = gameObjectEncasing.obj.GetComponent<RectTransform>();
			component.SetAsFirstSibling();
			Transform[] componentsInChildren = component.GetComponentsInChildren<Transform>(includeInactive: true);
			transmask.GetComponent<UISoftMask>().UpdateChildrenMaskable(componentsInChildren);
			component.anchoredPosition = Vector2.zero;
			_miniMapController = component.GetComponent<MiniMapController>();
			if (_miniMapController == null)
			{
				Log.Error("[Minimap] OnMapLoadCompleted error, MiniMapController == null");
				return;
			}
			_miniMapController.Init();
			_miniMapController.SetAbstractMapHandler(this, mMapTexPath);
		}
		else
		{
			Log.Error($"[MiniMap] loadMap error: asset is waring :{_hudDataService.SceneID}");
		}
	}

	private void loadMapTex(string mapTexPath)
	{
		AssetFacade4Battle.LoadAssetAsync<Texture>(mapTexPath, OnMapTexLoadCompleted, null);
	}

	private void OnMapTexLoadCompleted(IUserAsset asset, object param)
	{
		if (!(transcontainer == null))
		{
			if (asset.IsDone() && asset.Error == BundleAssetError.None)
			{
				transcontainer.GetComponent<RawImage>().texture = asset.GetAssetObject<Texture>();
			}
			else
			{
				Log.Error("[MiniMap] loadMapTex error: asset is null :" + mMapTexPath);
			}
		}
	}

	public void SetMapScale(float factor)
	{
		CurScaleFactor = factor;
		float num = ((mMapStyle != MapStyle.MapMinimap) ? FieldOfViewScale : 1f);
		Vector2 roomSize = ZoomLevel * factor * num;
		if (Mathf.Abs(mMapScale.x - roomSize.x) > 0.001f)
		{
			mMapScale = roomSize;
			transcontainer.localScale = new Vector3(roomSize.x, roomSize.y, 1f);
			_mapModifier?.SetRoomSize(roomSize);
		}
	}

	public void SetMapRotation(Vector3 angles, MapStyle mapStyle)
	{
		if (mCompassRotaion != angles)
		{
			mCompassRotaion = angles;
			transcontainer.localEulerAngles = angles;
		}
	}

	public virtual void SetMapPostion(Vector2 position)
	{
		if (mMapPostion != position)
		{
			mMapPostion = position;
			transcontainer.localPosition = position;
		}
	}

	private Vector2 RotatePoint(Vector2 oriPos)
	{
		double num = (double)(MapRotation.y * MathF.PI) / 180.0;
		float num2 = Mathf.Cos((float)num);
		float num3 = Mathf.Sin((float)num);
		float x = oriPos.x * num2 - oriPos.y * num3;
		float y = oriPos.x * num3 + oriPos.y * num2;
		return new Vector2(x, y);
	}

	protected Vector2 GetWorldToRadarScale()
	{
		Debug("GetWorldToRadarScale", $"mapScale = {new Vector2(RadarSize.x / MapSize.x, RadarSize.y / MapSize.y)}");
		return new Vector2(RadarSize.x / MapSize.x, RadarSize.y / MapSize.y);
	}

	[Conditional("MiniMap_Debug")]
	private void Debug(string funName, string str)
	{
		if (!Application.isPlaying)
		{
			UnityEngine.Debug.Log("<color=yellow><b>[MiniMap] " + funName + " : " + str + "</b></color>");
		}
	}

	public virtual void Update()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world) || navigationController == null || !navigationController.Ready || lastFrame == world.CommandFrame)
		{
			return;
		}
		lastFrame = world.CommandFrame;
		uint frameCount = (uint)Time.frameCount;
		if (frameCount - lastUpdateFrame >= 4)
		{
			lastUpdateFrame = frameCount;
			ApplySpectatorModes();
			PositionRadarViewpoint();
			UpdateMap();
			UpdatePlayers(navigationController.PlayerDic);
			UpdateEnemy(navigationController.EnemyDic);
			UpdateTurret(navigationController.TurretDic);
			UpdateInteract(navigationController.InteractDic);
			UpdateMission(navigationController.MissionBlip);
			if (mMapStyle == MapStyle.MapMinimap || LockRotation)
			{
				SetMapRotation(Vector3.zero, mMapStyle);
			}
			else
			{
				float z = RadarRotation.y - MapRotation.y;
				SetMapRotation(new Vector3(0f, 0f, z), mMapStyle);
			}
			if (KeepCenter)
			{
				SetMapPostion(RadarViewpointMap);
			}
		}
	}

	protected void UpdateMap()
	{
		if (_miniMapController != null)
		{
			foreach (StrongHoldItem value in _miniMapController.StrongHoldMap.Values)
			{
				Vector3 vector = ((mMapStyle == MapStyle.MapMinimap) ? transmask.InverseTransformPoint(value.transform.position) : transelementContainer.InverseTransformPoint(value.transform.position));
				bool isValid = CheckInBounds(vector);
				value.IsValid = isValid;
			}
			if (navigationController.IsStrongHoldChange || !_miniMapController.IsInitData)
			{
				_miniMapController.SetStrongHoldData(navigationController.StrongHoldData);
				navigationController.IsStrongHoldChange = false;
			}
		}
		if (mMapStyle != MapStyle.MapMinimap)
		{
			RadarViewpointMap = TransformPosition(MapOrigin);
		}
	}

	protected void UpdatePlayers(Dictionary<uint, BlipElement> playerDataDic)
	{
		foreach (KeyValuePair<uint, BlipElement> item in playerDataDic)
		{
			if (!mBlipObjectDic.TryGetValue(item.Key, out var value))
			{
				value = CreateBlipElment();
				mBlipObjectDic.Add(item.Key, value);
			}
			if (!value.IsActive && item.Value.PlayerIndex > 0)
			{
				value.SetPlayerIndex(item.Value.PlayerIndex);
				value.IsActive = true;
			}
			if (!(value == null) && item.Value != null)
			{
				TransformPlayerToHudMap(item.Value, out var hudPosition, out var hudRotation, out var outOfBounds);
				item.Value.SetupIconsFromStates(outOfBounds, out var flags, out var alpha);
				value.UpdateComplexElem(item.Value);
				value.SetVisibilityFlags(flags);
				value.SetAlpha(alpha);
				value.UpdateIconsPostion(hudPosition, hudRotation);
			}
		}
	}

	private void UpdateEnemy(Dictionary<uint, EnemyBlipElement> EnemyDataDic)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		foreach (KeyValuePair<uint, EnemyBlipElement> item in EnemyDataDic)
		{
			bool flag = mEnemyBlipObjectDic.TryGetValue(item.Key, out var value);
			if (!GameModeUtils.IsARAMMode(world) && item.Value.CheckIsOver())
			{
				if (flag)
				{
					RemoveEnemy(item.Key);
				}
				item.Value.RemoveEntityNavigation();
				continue;
			}
			TransformBlipToHudMap(item.Value, out var hudPosition, out var hudRotation, out var outOfBounds);
			item.Value.SetupIconsFromStates(outOfBounds, out var flags, out var _);
			if (flags == 0 && CheckInView(item.Value.Position, item.Value.FieldOfView))
			{
				flags = 1;
			}
			if (flags <= 0)
			{
				if (flag)
				{
					value.SetVisibilityFlags(flags);
				}
				item.Value.RemoveEntityNavigation();
				continue;
			}
			if (!flag)
			{
				value = CreateEnemyBlipElement(item.Value);
				mEnemyBlipObjectDic.Add(item.Key, value);
				value.EntityId = item.Key;
			}
			value.SetVisibilityFlags(flags);
			value.UpdateIconsPostion(hudPosition, hudRotation);
			value.SetTakeDamageFrame(MonoSingleton<UIViewManager>.Instance.GetWorld(), item.Value.TakeDamageFrame, item.Value.DamageGrp);
			item.Value.CreateEntityNavigation(MonoSingleton<UIViewManager>.Instance.GetWorld());
		}
	}

	private void UpdateTurret(Dictionary<uint, TurretBlipElement> TurretDataDic)
	{
		foreach (KeyValuePair<uint, TurretBlipElement> item in TurretDataDic)
		{
			if (!mTurretBlipObjectDic.TryGetValue(item.Key, out var value))
			{
				value = CreateTurretBlipElement(item.Value.GroupId, item.Value.IsTeamMate);
				mTurretBlipObjectDic.Add(item.Key, value);
			}
			TransformBlipToHudMap(item.Value, out var hudPosition, out var hudRotation, out var outOfBounds);
			item.Value.SetupIconsFromStates(outOfBounds, out var flags, out var alpha);
			value.SetVisibilityFlags(flags);
			if (value.SetTakeDamageFrame(MonoSingleton<UIViewManager>.Instance.GetWorld(), item.Value.TakeDamageFrame))
			{
				hudPosition = KeepInBounds(hudPosition, out outOfBounds);
				alpha = 1f;
			}
			value.SetAlpha(alpha);
			value.UpdateIconsPostion(hudPosition, hudRotation);
			item.Value.CreateEntityNavigation(MonoSingleton<UIViewManager>.Instance.GetWorld());
		}
	}

	private void UpdateInteract(Dictionary<uint, InteractBlipElement> InteractDataDic)
	{
		foreach (KeyValuePair<uint, InteractBlipElement> item in InteractDataDic)
		{
			if (!mInteractBlipObjectDic.TryGetValue(item.Key, out var value))
			{
				value = CreateInteractBlipElement(item.Value);
				mInteractBlipObjectDic.Add(item.Key, value);
			}
			TransformPortalToHudMap(item.Value, out var hudPosition, out var hudRotation, out var outOfBounds);
			if (outOfBounds)
			{
				if (value.IsActive)
				{
					value.IsActive = false;
				}
				value.SetVisible(visible: false);
				continue;
			}
			if (!value.IsActive)
			{
				value.IsActive = true;
			}
			item.Value.SetupIconsFromStates(outOfBounds, out var flags, out var alpha);
			value.SetVisibilityFlags(flags);
			value.SetAlpha(alpha);
			value.UpdateIconsPostion(hudPosition, hudRotation);
			if (item.Value.DeadTime < 0f)
			{
				value.SetTimer(-1f);
			}
			else
			{
				float timer = item.Value.DeadTime - MonoSingleton<UIViewManager>.Instance.GetWorld().CommandFrameTime;
				value.SetTimer(timer);
			}
			if ((item.Value.DirtyScreen & GetMapId()) > eMapControllerId.None)
			{
				item.Value.DirtyScreen ^= GetMapId();
				value.SetIcon(item.Value.DisaplayIcon);
			}
		}
	}

	private void UpdateMission(MissionBlipElement missionData)
	{
		if (missionData.EntityID != 0)
		{
			if (mMissionBlipObject == null)
			{
				mMissionBlipObject = CreateMissionBlipElement();
			}
			if (!mMissionBlipObject.IsActive)
			{
				mMissionBlipObject.IsActive = true;
			}
			mMissionBlipObject.SetIcon(missionData.MissionIndex);
			TransformMissionToHudMap(missionData, out var hudPosition, out var hudRotation, out var outOfBounds);
			missionData.SetupIconsFromStates(outOfBounds, out var flags, out var _);
			mMissionBlipObject.SetVisibilityFlags(flags);
			mMissionBlipObject.UpdateIconsPostion(hudPosition, hudRotation);
		}
		else
		{
			RemoveMission();
		}
	}

	protected virtual void TransformBlipToHudMap(IBlipData blipData, out Vector2 hudPosition, out Vector3 hudRotation, out bool outOfBounds)
	{
		hudPosition = TransformPosition(blipData.Position);
		hudRotation = Vector3.zero;
		outOfBounds = false;
		if (!blipData.KeepInView || mMapStyle == MapStyle.MapMinimap)
		{
			outOfBounds = !CheckInBounds(hudPosition, blipData.Radius);
			return;
		}
		hudPosition = KeepInBounds(hudPosition, out outOfBounds);
		if (outOfBounds)
		{
			hudRotation = OutBoundsRotation(hudPosition);
		}
	}

	public bool CheckInView(Vector2 hudPosition, float fieldOfView = -1f)
	{
		if (fieldOfView < 0f)
		{
			return false;
		}
		Vector2 vector = navigationController.GetObserverPlayerPos();
		if ((hudPosition - vector).magnitude < fieldOfView)
		{
			return true;
		}
		return false;
	}

	public virtual bool CheckInBounds(Vector2 hudPosition, float radius = 0f)
	{
		return _mapModifier.CheckInBounds(hudPosition, radius);
	}

	public Vector2 KeepInBounds(Vector2 hudPosition, out bool outOfBounds)
	{
		return _mapModifier.KeepInBounds(hudPosition, out outOfBounds);
	}

	public Vector3 OutBoundsRotation(Vector2 hudPosition)
	{
		Vector3 zero = Vector3.zero;
		MapStyle mapStyle = mMapStyle;
		if ((uint)(mapStyle - 1) <= 1u)
		{
			Vector2 vector = hudPosition;
			float num = Mathf.Atan2(vector.y, vector.x);
			num -= MathF.PI / 2f;
			zero.z = num * 57.29578f;
		}
		return zero;
	}

	public Vector2 TransformPosition(Vector3 position, bool isMap = false)
	{
		Vector3 vector = position;
		if (isMap)
		{
			vector -= MapOrigin;
		}
		else
		{
			vector -= RadarViewpointWorld;
		}
		Vector3 vector2 = new Vector3(vector.x * WorldToRadarScale.x, vector.z * WorldToRadarScale.y, 0f);
		vector2 = RotatePoint(vector2);
		if (!LockRotation)
		{
			MinimapRotationOffset(vector2);
		}
		return new Vector2(vector2.x, vector2.y);
	}

	public Vector3 TransformRotation(Vector3 blipWorldRotation)
	{
		float z = ((mMapStyle != MapStyle.MapMinimap && !LockRotation) ? (RadarRotation.y - blipWorldRotation.y) : (MapRotation.y - blipWorldRotation.y));
		return new Vector3(0f, 0f, z);
	}

	public void SetBoxCountChangeCallback(Action<int, int> callback)
	{
		navigationController.SetBoxCountChangeCallback(callback);
	}
}
