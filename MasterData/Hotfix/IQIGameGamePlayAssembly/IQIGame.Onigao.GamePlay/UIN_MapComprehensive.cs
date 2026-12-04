using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapComprehensive : UIN_BaseMapContainer
{
	public class Fog : IReusableClass
	{
		public int entityId;

		public GameObject fog;

		public uint MaxStore => 10u;

		public void OnReset()
		{
			entityId = 0;
			fog = null;
		}
	}

	private UIRoomDrag _uiRoomDrag;

	private List<Fog> _fogs = new List<Fog>();

	private Vector2 _posRecord;

	private MapUIData _mapData;

	protected override MapType type => MapType.Comprehensive;

	protected override Quaternion mapRotationOffset => Quaternion.Euler(0f, 0f, _cfgScene.MapRotation);

	public event Action<float> onMapRootScale;

	protected override void OnInit()
	{
		base.OnInit();
		_uiRoomDrag = gameObject.GetComponent<UIRoomDrag>();
		_uiRoomDrag.onDrag += OnDrag;
		_uiRoomDrag.onScale += OnScale;
	}

	protected override void AddMsgListeners()
	{
		base.AddMsgListeners();
		uiMsgDispatcher.AddListener<int>(MsgEventType.Level_EntityStartHide, OnLevelEntityHide);
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		onMapRootScale = null;
	}

	public async UniTask Show(int regionCid, Vector2 posRecord)
	{
		_posRecord = posRecord;
		await Show(regionCid);
	}

	protected override async UniTask HandleEntityIconsOnShow(int regionCid)
	{
		if (_mapData != null)
		{
			_mapData.Put2Pool();
			_mapData = null;
		}
		_mapData = await Singleton<UIMapModule>.Instance.GetMapData(regionCid);
		if (!isActive)
		{
			_mapData?.Put2Pool();
			_mapData = null;
		}
		else
		{
			if (_mapData == null || _mapData.entities.Count == 0)
			{
				return;
			}
			entityDataList.Clear();
			entityDataList.AddRange(_mapData.entities);
			List<UniTask<GameObject>> fogTasks = ListPool<UniTask<GameObject>>.Get();
			List<int> fogEntityIds = ListPool<int>.Get();
			List<MapUIEntityData> waitForShowEntityDatas = ListPool<MapUIEntityData>.Get();
			foreach (MapUIEntityData entityData in entityDataList)
			{
				CfgMapUiEntity cfgMapUiEntity = TableCenter.mapUiEntity.Get(entityData.mapUIEntityCid);
				if (cfgMapUiEntity.MapDisplay != MapDisplayType.OnlySmallMap)
				{
					if (!string.IsNullOrEmpty(cfgMapUiEntity.Icon) && !string.IsNullOrEmpty(cfgMapUiEntity.SmallIcon))
					{
						waitForShowEntityDatas.Add(entityData);
					}
					else if (!string.IsNullOrEmpty(cfgMapUiEntity.Prefab))
					{
						fogTasks.Add(Singleton<UIMapPublicPool>.Instance.LoadFog(_cfgScene.Id, cfgMapUiEntity.Prefab_fullPath));
						fogEntityIds.Add(entityData.entityId);
					}
					else
					{
						LogGame.LogError($"MapUiEntity.Id:{entityData.mapUIEntityCid}没有正确配置icon，也没有配置预设。");
					}
				}
			}
			for (int i = fogTasks.Count - 1; i >= 0; i--)
			{
				UniTask<GameObject> task = fogTasks.get_Item(i);
				int entityId = fogEntityIds.get_Item(i);
				GameObject gameObject = await task;
				fogTasks.Remove(task);
				if (!isActive)
				{
					ListPool<UniTask<GameObject>>.Put(fogTasks);
					ListPool<int>.Put(fogEntityIds);
					ListPool<MapUIEntityData>.Put(waitForShowEntityDatas);
					return;
				}
				gameObject.SetActive(value: true);
				gameObject.transform.SetParent(ui.layer2, worldPositionStays: false);
				Fog fog = ClassPool<Fog>.Get();
				fog.fog = gameObject;
				fog.entityId = entityId;
				_fogs.Add(fog);
			}
			ListPool<UniTask<GameObject>>.Put(fogTasks);
			ListPool<int>.Put(fogEntityIds);
			int roomId = playerRoomId;
			if (isActive)
			{
				foreach (MapUIEntityData item in waitForShowEntityDatas)
				{
					AddNormalEntity(item, roomId);
				}
			}
			ListPool<MapUIEntityData>.Put(waitForShowEntityDatas);
			_mapBackground?.HilightRoom(roomId);
		}
	}

	private void OnDrag(Vector2 deltaPos)
	{
		Vector2 anchoredPosition = ui.root.anchoredPosition;
		anchoredPosition += deltaPos;
		ui.root.anchoredPosition = anchoredPosition;
		ConstrainRootPosition();
	}

	private void OnScale(float scale)
	{
		float num = ui.root.localScale.x * scale;
		Scale(num);
		onMapRootScale?.Invoke(num);
	}

	public void Scale(float scale)
	{
		scale = Mathf.Clamp(scale, 0.5f, 2f);
		Vector3 localScale = new Vector3(scale, scale, 1f);
		ui.root.localScale = localScale;
		ConstrainRootPosition();
	}

	private void ConstrainRootPosition()
	{
		Vector2 vector = ((_mapBackground == null) ? Vector2.zero : (_mapBackground.wh * ui.root.localScale.x));
		Vector2 mapCenterOffset = GetMapCenterOffset();
		Vector2 anchoredPosition = ui.root.anchoredPosition;
		anchoredPosition.x = Mathf.Clamp(anchoredPosition.x, (0f - vector.x) * 0.5f - mapCenterOffset.x, vector.x * 0.5f - mapCenterOffset.x);
		anchoredPosition.y = Mathf.Clamp(anchoredPosition.y, (0f - vector.y) * 0.5f - mapCenterOffset.y, vector.y * 0.5f - mapCenterOffset.y);
		ui.root.anchoredPosition = anchoredPosition;
	}

	private Vector2 GetMapCenterOffset()
	{
		if (!(_mapBackground == null))
		{
			return _mapBackground.centerOffset * ui.root.localScale.x;
		}
		return Vector2.zero;
	}

	public void SetTouchArea(RectTransform touchArea)
	{
		_uiRoomDrag.touchArea = GetScreenRect(touchArea);
	}

	private Rect GetScreenRect(RectTransform rectTransform)
	{
		Vector3[] array = new Vector3[4];
		rectTransform.GetWorldCorners(array);
		Vector2 vector = RectTransformUtility.WorldToScreenPoint(ManagerCenter.UI.UICamera, array[0]);
		Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(ManagerCenter.UI.UICamera, array[2]);
		return new Rect(vector.x, vector.y, vector2.x - vector.x, vector2.y - vector.y);
	}

	public UIN_MapEntityIcon SelectEntity(int targetEntityMcid, out int terrainMapUiEntityCid)
	{
		terrainMapUiEntityCid = 0;
		if (targetEntityMcid <= 0)
		{
			return null;
		}
		foreach (UIN_MapEntityIcon allEntityIcon in _allEntityIcons)
		{
			if (allEntityIcon.data.entityMcid == targetEntityMcid)
			{
				if (!allEntityIcon.cfgMapUIEntity.StaticTerrainMimetic)
				{
					allEntityIcon.isOn = true;
					return allEntityIcon;
				}
				terrainMapUiEntityCid = allEntityIcon.cfgMapUIEntity.Id;
			}
		}
		return null;
	}

	private void OnLevelEntityHide(int entityId)
	{
		Fog fog = null;
		int index = -1;
		for (int i = 0; i < _fogs.Count; i++)
		{
			Fog fog2 = _fogs.get_Item(i);
			if (fog2.entityId == entityId)
			{
				fog = fog2;
				index = i;
				break;
			}
		}
		if (fog != null)
		{
			ReleaseFog(fog);
			_fogs.RemoveAt(index);
		}
	}

	private void ReleaseFog(Fog fog)
	{
		GameObject fog2 = fog.fog;
		fog2.SetActive(value: false);
		fog2.transform.SetParent(ManagerCenter.UI.commonPoolRoot, worldPositionStays: false);
		(fog2.transform as RectTransform).anchoredPosition = Vector2.zero;
		ClassPool<Fog>.Put(fog);
	}

	public override void Focus(Vector3 worldPos)
	{
		if (_posRecord == default(Vector2))
		{
			int num = Singleton<GameplayAreaManager>.Instance.curSceneArea?.curRegionCid ?? 0;
			if (regionCid == num)
			{
				ui.root.anchoredPosition = WorldPos2MapPos(worldPos) * -1f;
			}
			else
			{
				Vector2 mapCenterOffset = GetMapCenterOffset();
				ui.root.anchoredPosition = -mapCenterOffset;
			}
			ConstrainRootPosition();
		}
		else
		{
			ui.root.anchoredPosition = _posRecord;
			_posRecord = default;
		}
		UpdatePlayer();
	}

	public Vector4 GetMapDragScale()
	{
		Vector4 result = ui.root.anchoredPosition;
		result.w = ui.root.localScale.x;
		return result;
	}

	public override void ReleaseAll()
	{
		base.ReleaseAll();
		if (_mapData != null)
		{
			_mapData.Put2Pool();
			_mapData = null;
		}
		entityDataList.Clear();
		foreach (Fog fog in _fogs)
		{
			ReleaseFog(fog);
		}
		_fogs.Clear();
	}
}
