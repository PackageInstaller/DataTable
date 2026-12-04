using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Rendering.InstancedObjects;
using Unity.Mathematics;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public sealed class HomeLandInstancedEntityService : IDisposable
{
	private readonly struct FloorTileRecord(InstanceHandle handle, int tileCid)
	{
		public readonly InstanceHandle Handle = handle;

		public readonly int TileCid = tileCid;
	}

	private sealed class InstanceRecord
	{
		public readonly BaseHomeLandEntity Entity;

		public InstanceHandle Handle;

		public bool Visible;

		public InstanceRecord(BaseHomeLandEntity entity)
		{
			Entity = entity;
			Handle = InstanceHandle.Invalid;
			Visible = true;
		}
	}

	private sealed class EntityDefinition
	{
		public readonly InstanceDefinitionId DefinitionId;

		public readonly Bounds LocalBounds;

		public readonly Vector3[] InteractLocalPoints;

		public EntityDefinition(InstanceDefinitionId definitionId, Bounds localBounds, Vector3[] interactLocalPoints)
		{
			DefinitionId = definitionId;
			LocalBounds = localBounds;
			InteractLocalPoints = interactLocalPoints;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadPrefab_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GameObject> _003C_003Et__builder;

		public HomeLandInstancedEntityService _003C_003E4__this;

		public string path;

		private UniTask<GameObject>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HomeLandInstancedEntityService homeLandInstancedEntityService = _003C_003E4__this;
			GameObject result2;
			try
			{
				UniTask<GameObject>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = homeLandInstancedEntityService._resourceLoader.LoadABAssetAwait<GameObject>(path).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				GameObject result = awaiter.GetResult();
				if (result == null)
				{
					throw new InvalidOperationException("Failed to load HomeLand prefab: " + path);
				}
				result2 = result;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string FloorPrefabPath = "Res/03_Prefabs/HomeLand/Furniture/Floor.prefab";

	private const string RedFloorMaterialPath = "Res/03_Prefabs/HomeLand/Materials/Floor_Red_Instanced.mat";

	private const int AllEntityTypesMask = -1;

	private readonly Dictionary<HomeLandEntityType, EntityDefinition> _definitions = new Dictionary<HomeLandEntityType, EntityDefinition>();

	private readonly Dictionary<HomeLandWallShape, EntityDefinition> _pillarDefinitions = new Dictionary<HomeLandWallShape, EntityDefinition>();

	private readonly Dictionary<int, InstanceRecord> _recordsByEntityId = new Dictionary<int, InstanceRecord>();

	private readonly Dictionary<InstanceHandle, BaseHomeLandEntity> _entitiesByHandle = new Dictionary<InstanceHandle, BaseHomeLandEntity>();

	private readonly Dictionary<int, FloorTileRecord> _floorTileHandles = new Dictionary<int, FloorTileRecord>();

	private readonly HashSet<int> _floorTileRefreshKeys = new HashSet<int>();

	private readonly List<int> _staleFloorTileKeys = new List<int>();

	private readonly Dictionary<int, InstanceDefinitionId> _floorDefinitionIds = new Dictionary<int, InstanceDefinitionId>();

	private readonly HashSet<int> _selectedEntityIds = new HashSet<int>();

	private readonly HashSet<int> _invalidEntityIds = new HashSet<int>();

	private ResLoader _resourceLoader;

	private InstancedObject _system;

	private bool _ownsSystem;

	private bool _definitionsReady;

	public bool IsInitialized
	{
		get
		{
			if (_definitionsReady && _system != null)
			{
				return _system.IsInitialized;
			}
			return false;
		}
	}

	public async UniTask Initialize(int estimatedEntityCount)
	{
		if (IsInitialized)
		{
			return;
		}
		_resourceLoader = ResLoader.Create();
		bool succeeded = false;
		try
		{
			GameObject furniturePrefab = await LoadPrefab("Res/03_Prefabs/HomeLand/Furniture/Sofa.prefab");
			GameObject pillarPrefab = await LoadPrefab("Res/03_Prefabs/HomeLand/Furniture/Pillar.prefab");
			GameObject pillarCornerPrefab = await LoadPrefab("Res/03_Prefabs/HomeLand/Furniture/PillarCorner.prefab");
			GameObject pillarTJunctionPrefab = await LoadPrefab("Res/03_Prefabs/HomeLand/Furniture/PillarTJunction.prefab");
			GameObject pillarCrossPrefab = await LoadPrefab("Res/03_Prefabs/HomeLand/Furniture/PillarCross.prefab");
			GameObject windowPrefab = await LoadPrefab("Res/03_Prefabs/HomeLand/Furniture/Window.prefab");
			GameObject doorPrefab = await LoadPrefab("Res/03_Prefabs/HomeLand/Furniture/Door.prefab");
			GameObject floorPrefab = await LoadPrefab("Res/03_Prefabs/HomeLand/Furniture/Floor.prefab");
			Material material = await _resourceLoader.LoadABAssetAwait<Material>("Res/03_Prefabs/HomeLand/Materials/Floor_Red_Instanced.mat");
			if (material == null)
			{
				throw new InvalidOperationException("Failed to load HomeLand floor material: Res/03_Prefabs/HomeLand/Materials/Floor_Red_Instanced.mat");
			}
			_system = InstancedObject.Instance;
			InstanceDefinitionRegistry registry = (_system.IsInitialized ? null : new InstanceDefinitionRegistry(HomelandConstant.UnitSize));
			RegisterEntityDefinition(HomeLandEntityType.Furniture, 1, furniturePrefab, registry);
			RegisterEntityDefinition(HomeLandEntityType.WallFurniture, 2, windowPrefab, registry);
			RegisterEntityDefinition(HomeLandEntityType.Door, 3, doorPrefab, registry);
			RegisterPillarDefinition(HomeLandWallShape.Straight, 4, pillarPrefab, registry);
			RegisterPillarDefinition(HomeLandWallShape.Corner, 7, pillarCornerPrefab, registry);
			RegisterPillarDefinition(HomeLandWallShape.TJunction, 8, pillarTJunctionPrefab, registry);
			RegisterPillarDefinition(HomeLandWallShape.Cross, 9, pillarCrossPrefab, registry);
			RegisterFloorDefinitions(floorPrefab, material, registry);
			if (!_system.IsInitialized)
			{
				_system.Initialize(registry, Mathf.Max(64, estimatedEntityCount));
				_ownsSystem = true;
			}
			_definitionsReady = true;
			succeeded = true;
		}
		finally
		{
			if (!succeeded)
			{
				ResLoader resourceLoader = _resourceLoader;
				_resourceLoader = null;
				resourceLoader?.Put2Pool();
				_definitions.Clear();
				_pillarDefinitions.Clear();
				_floorDefinitionIds.Clear();
				_system = null;
				_ownsSystem = false;
			}
		}
	}

	public bool Contains(BaseHomeLandEntity entity)
	{
		if (entity != null)
		{
			return _recordsByEntityId.ContainsKey(entity.id);
		}
		return false;
	}

	public bool Create(BaseHomeLandEntity entity)
	{
		if (!IsInitialized || entity?.homeLandEntityData == null || !TryGetDefinition(entity, out var _))
		{
			return false;
		}
		DestroyInstance(entity.id);
		InstanceRecord instanceRecord = new InstanceRecord(entity);
		_recordsByEntityId.Add(entity.id, instanceRecord);
		CreateHandle(instanceRecord);
		return true;
	}

	public void SetFloorTile(int floor, int x, int y, int tileCid, int visibleFloor)
	{
		int key = HomeLandFloorTileData.PackKey(floor, x, y);
		FloorTileRecord value2;
		if (!IsInitialized || tileCid <= 0 || floor != visibleFloor || !_floorDefinitionIds.TryGetValue(tileCid, out var value))
		{
			DestroyFloorTile(key);
		}
		else if (!_floorTileHandles.TryGetValue(key, out value2) || value2.TileCid != tileCid || !value2.Handle.IsValid)
		{
			DestroyFloorTile(key);
			InstancePose pose = CreateFloorTilePose(x, y);
			InstanceHandle handle = _system.Create(value, in pose);
			if (handle.IsValid)
			{
				_floorTileHandles.Add(key, new FloorTileRecord(handle, tileCid));
			}
		}
	}

	public void RefreshFloorTiles(IReadOnlyList<HomeLandFloorTileData> floorTiles, int visibleFloor)
	{
		if (!IsInitialized)
		{
			ClearFloorTiles();
			return;
		}
		_floorTileRefreshKeys.Clear();
		_staleFloorTileKeys.Clear();
		try
		{
			if (floorTiles != null)
			{
				for (int i = 0; i < floorTiles.Count; i++)
				{
					HomeLandFloorTileData homeLandFloorTileData = floorTiles.get_Item(i);
					if (homeLandFloorTileData != null && homeLandFloorTileData.tileCid > 0 && homeLandFloorTileData.floor == visibleFloor)
					{
						_floorTileRefreshKeys.Add(homeLandFloorTileData.PackedKey);
						SetFloorTile(homeLandFloorTileData.floor, homeLandFloorTileData.x, homeLandFloorTileData.y, homeLandFloorTileData.tileCid, visibleFloor);
					}
				}
			}
			foreach (int key in _floorTileHandles.Keys)
			{
				if (!_floorTileRefreshKeys.Contains(key))
				{
					_staleFloorTileKeys.Add(key);
				}
			}
			for (int j = 0; j < _staleFloorTileKeys.Count; j++)
			{
				DestroyFloorTile(_staleFloorTileKeys.get_Item(j));
			}
		}
		finally
		{
			_floorTileRefreshKeys.Clear();
			_staleFloorTileKeys.Clear();
		}
	}

	public void ClearFloorTiles()
	{
		if (_system != null && _system.IsInitialized)
		{
			foreach (FloorTileRecord value in _floorTileHandles.Values)
			{
				if (value.Handle.IsValid)
				{
					_system.Destroy(value.Handle);
				}
			}
		}
		_floorTileHandles.Clear();
	}

	private void DestroyFloorTile(int key)
	{
		if (_floorTileHandles.Remove(key, out var value) && value.Handle.IsValid && _system != null && _system.IsInitialized)
		{
			_system.Destroy(value.Handle);
		}
	}

	public void Destroy(BaseHomeLandEntity entity)
	{
		if (entity != null)
		{
			DestroyInstance(entity.id);
			_selectedEntityIds.Remove(entity.id);
			_invalidEntityIds.Remove(entity.id);
		}
	}

	public bool SetPose(BaseHomeLandEntity entity)
	{
		if (!TryGetRecord(entity, out var record))
		{
			return false;
		}
		if (!record.Handle.IsValid)
		{
			return true;
		}
		InstancePose pose = CreatePose(entity);
		return _system.SetPose(record.Handle, in pose);
	}

	public void SetVisible(BaseHomeLandEntity entity, bool visible)
	{
		if (TryGetRecord(entity, out var record) && record.Visible != visible)
		{
			record.Visible = visible;
			if (visible)
			{
				CreateHandle(record);
			}
			else
			{
				DestroyHandle(record);
			}
		}
	}

	public void SetSelected(BaseHomeLandEntity entity, bool selected)
	{
		if (entity != null)
		{
			if (selected)
			{
				_selectedEntityIds.Add(entity.id);
			}
			else
			{
				_selectedEntityIds.Remove(entity.id);
			}
			if (TryGetHandle(entity, out var handle))
			{
				_system.SetSelectionIntensity(handle, selected ? 1f : 0f);
			}
		}
	}

	public void SetPlacementValid(BaseHomeLandEntity entity, bool valid)
	{
		if (entity != null)
		{
			if (valid)
			{
				_invalidEntityIds.Remove(entity.id);
			}
			else
			{
				_invalidEntityIds.Add(entity.id);
			}
			if (TryGetHandle(entity, out var handle))
			{
				_system.SetInvalid(handle, !valid);
			}
		}
	}

	public bool TryRaycast(Ray ray, float maxDistance, int layerMask, out BaseHomeLandEntity entity, out float distance, int entityTypeMask = -1)
	{
		entity = null;
		distance = float.PositiveInfinity;
		if (!IsInitialized || maxDistance < 0f || ray.direction.sqrMagnitude <= 0f)
		{
			return false;
		}
		InstanceRayQuery query = new InstanceRayQuery(new float3(ray.origin.x, ray.origin.y, ray.origin.z), new float3(ray.direction.x, ray.direction.y, ray.direction.z), maxDistance, layerMask);
		if (!_system.RaycastClosest(in query, out var hit) || !_entitiesByHandle.TryGetValue(hit.Handle, out var value) || value?.homeLandEntityData == null || (entityTypeMask & (1 << (int)value.homeLandEntityData.type)) == 0)
		{
			return false;
		}
		entity = value;
		distance = hit.Distance;
		return true;
	}

	public bool TryGetScreenBounds(BaseHomeLandEntity entity, Camera camera, out Rect screenBounds)
	{
		screenBounds = default;
		if (camera == null || !TryGetRecord(entity, out var record) || !record.Visible || !record.Handle.IsValid || entity.homeLandEntityData == null || !TryGetDefinition(entity, out var definition))
		{
			return false;
		}
		InstancePose instancePose = CreatePose(entity);
		Vector3 center = definition.LocalBounds.center;
		Vector3 extents = definition.LocalBounds.extents;
		float num = float.PositiveInfinity;
		float num2 = float.PositiveInfinity;
		float num3 = float.NegativeInfinity;
		float num4 = float.NegativeInfinity;
		bool flag = false;
		for (int i = 0; i < 8; i++)
		{
			Vector3 vector = center + new Vector3(((i & 1) == 0) ? (0f - extents.x) : extents.x, ((i & 2) == 0) ? (0f - extents.y) : extents.y, ((i & 4) == 0) ? (0f - extents.z) : extents.z);
			float3 float5 = instancePose.Position + math.rotate(instancePose.Rotation, new float3(vector.x, vector.y, vector.z) * instancePose.UniformScale);
			Vector3 vector2 = camera.WorldToScreenPoint(new Vector3(float5.x, float5.y, float5.z));
			if (!(vector2.z <= 0f))
			{
				flag = true;
				num = Mathf.Min(num, vector2.x);
				num2 = Mathf.Min(num2, vector2.y);
				num3 = Mathf.Max(num3, vector2.x);
				num4 = Mathf.Max(num4, vector2.y);
			}
		}
		if (!flag)
		{
			return false;
		}
		screenBounds = Rect.MinMaxRect(num, num2, num3, num4);
		return true;
	}

	public int GetInteractWorldPoints(BaseHomeLandEntity entity, List<Vector3> results)
	{
		if (results == null || !TryGetRecord(entity, out var record) || !record.Visible || entity.homeLandEntityData == null || !TryGetDefinition(entity, out var definition))
		{
			return 0;
		}
		InstancePose instancePose = CreatePose(entity);
		int count = results.Count;
		for (int i = 0; i < definition.InteractLocalPoints.Length; i++)
		{
			Vector3 vector = definition.InteractLocalPoints[i];
			float3 float5 = instancePose.Position + math.rotate(instancePose.Rotation, new float3(vector.x, vector.y, vector.z) * instancePose.UniformScale);
			results.Add(new Vector3(float5.x, float5.y, float5.z));
		}
		return results.Count - count;
	}

	public void Dispose()
	{
		try
		{
			if (_system == null || !_system.IsInitialized)
			{
				return;
			}
			foreach (InstanceRecord value in _recordsByEntityId.Values)
			{
				if (value.Handle.IsValid)
				{
					_system.Destroy(value.Handle);
				}
			}
			ClearFloorTiles();
			if (_ownsSystem)
			{
				_system.Dispose();
			}
		}
		finally
		{
			_recordsByEntityId.Clear();
			_entitiesByHandle.Clear();
			_floorTileHandles.Clear();
			_floorTileRefreshKeys.Clear();
			_staleFloorTileKeys.Clear();
			_floorDefinitionIds.Clear();
			_definitions.Clear();
			_pillarDefinitions.Clear();
			_selectedEntityIds.Clear();
			_invalidEntityIds.Clear();
			ResLoader resourceLoader = _resourceLoader;
			_resourceLoader = null;
			resourceLoader?.Put2Pool();
			_definitionsReady = false;
			_ownsSystem = false;
			_system = null;
		}
	}

	private bool TryGetDefinition(BaseHomeLandEntity entity, out EntityDefinition definition)
	{
		definition = null;
		if (entity?.homeLandEntityData == null)
		{
			return false;
		}
		if (entity.homeLandEntityData.type == HomeLandEntityType.Pillar)
		{
			return _pillarDefinitions.TryGetValue(entity.homeLandEntityData.wallShape, out definition);
		}
		return _definitions.TryGetValue(entity.homeLandEntityData.type, out definition);
	}

	private bool TryGetRecord(BaseHomeLandEntity entity, out InstanceRecord record)
	{
		record = null;
		if (IsInitialized && entity != null && _recordsByEntityId.TryGetValue(entity.id, out record))
		{
			return record.Entity == entity;
		}
		return false;
	}

	private bool TryGetHandle(BaseHomeLandEntity entity, out InstanceHandle handle)
	{
		handle = InstanceHandle.Invalid;
		if (!TryGetRecord(entity, out var record) || !record.Handle.IsValid)
		{
			return false;
		}
		handle = record.Handle;
		return true;
	}

	private void DestroyInstance(int entityId)
	{
		if (_recordsByEntityId.TryGetValue(entityId, out var value))
		{
			DestroyHandle(value);
			_recordsByEntityId.Remove(entityId);
		}
	}

	private void CreateHandle(InstanceRecord record)
	{
		if (record != null && !record.Handle.IsValid && record.Visible && record.Entity?.homeLandEntityData != null && TryGetDefinition(record.Entity, out var definition))
		{
			InstancePose pose = CreatePose(record.Entity);
			record.Handle = _system.Create(definition.DefinitionId, in pose);
			_entitiesByHandle.Add(record.Handle, record.Entity);
			_system.SetSelectionIntensity(record.Handle, _selectedEntityIds.Contains(record.Entity.id) ? 1f : 0f);
			_system.SetInvalid(record.Handle, _invalidEntityIds.Contains(record.Entity.id));
		}
	}

	private void DestroyHandle(InstanceRecord record)
	{
		if (record != null && record.Handle.IsValid)
		{
			InstanceHandle handle = record.Handle;
			_entitiesByHandle.Remove(handle);
			if (_system != null && _system.IsInitialized)
			{
				_system.Destroy(handle);
			}
			record.Handle = InstanceHandle.Invalid;
		}
	}

	private static InstancePose CreatePose(BaseHomeLandEntity entity)
	{
		Vector3 centerPos = entity.GetCenterPos();
		Quaternion dirEulerQuaternion = HomeLandUtils.GetDirEulerQuaternion(entity.Direction);
		return new InstancePose(new float3(centerPos.x, centerPos.y, centerPos.z), new quaternion(dirEulerQuaternion.x, dirEulerQuaternion.y, dirEulerQuaternion.z, dirEulerQuaternion.w), 1f);
	}

	private static InstancePose CreateFloorTilePose(int x, int y)
	{
		Vector3 vector = HomeLandUtils.GridToWorld(x, y);
		return new InstancePose(new float3(vector.x, vector.y, vector.z), quaternion.identity, 1f);
	}

	[AsyncStateMachine(typeof(_003CLoadPrefab_003Ed__43))]
	private UniTask<GameObject> LoadPrefab(string path)
	{
		_003CLoadPrefab_003Ed__43 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<GameObject>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void RegisterEntityDefinition(HomeLandEntityType entityType, int definitionValue, GameObject prefab, InstanceDefinitionRegistry registry)
	{
		InstanceDefinitionId definitionId = new InstanceDefinitionId(definitionValue);
		GameObject gameObject = CreateDefinitionRoot(prefab, entityType.ToString());
		try
		{
			EntityDefinition value = BuildEntityDefinition(entityType, definitionId, gameObject);
			_definitions.Add(entityType, value);
			RegisterDefinition(definitionId, gameObject, registry);
		}
		finally
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void RegisterPillarDefinition(HomeLandWallShape wallShape, int definitionValue, GameObject prefab, InstanceDefinitionRegistry registry)
	{
		InstanceDefinitionId definitionId = new InstanceDefinitionId(definitionValue);
		GameObject gameObject = CreateDefinitionRoot(prefab, wallShape.ToString());
		try
		{
			EntityDefinition value = BuildEntityDefinition(HomeLandEntityType.Pillar, definitionId, gameObject);
			_pillarDefinitions.Add(wallShape, value);
			RegisterDefinition(definitionId, gameObject, registry);
		}
		finally
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private void RegisterFloorDefinitions(GameObject prefab, Material redMaterial, InstanceDefinitionRegistry registry)
	{
		RegisterFloorDefinition(1, new InstanceDefinitionId(5), prefab, null, registry);
		RegisterFloorDefinition(2, new InstanceDefinitionId(6), prefab, redMaterial, registry);
	}

	private void RegisterFloorDefinition(int tileCid, InstanceDefinitionId definitionId, GameObject prefab, Material overrideMaterial, InstanceDefinitionRegistry registry)
	{
		GameObject gameObject = CreateDefinitionRoot(prefab, $"Floor{tileCid}");
		try
		{
			if (overrideMaterial != null)
			{
				ApplyMaterial(gameObject, overrideMaterial);
			}
			RegisterDefinition(definitionId, gameObject, registry);
			_floorDefinitionIds.Add(tileCid, definitionId);
		}
		finally
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	private static void ApplyMaterial(GameObject root, Material material)
	{
		MeshRenderer[] componentsInChildren = root.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] sharedMaterials = componentsInChildren[i].sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				sharedMaterials[j] = material;
			}
			componentsInChildren[i].sharedMaterials = sharedMaterials;
		}
	}

	private void RegisterDefinition(InstanceDefinitionId definitionId, GameObject definitionRoot, InstanceDefinitionRegistry registry)
	{
		if (registry != null)
		{
			registry.RegisterPrefab(definitionId, definitionRoot);
		}
		else if (!_system.RegisterPrefab(definitionId, definitionRoot))
		{
			throw new InvalidOperationException($"HomeLand InstanceDefinitionId {definitionId.Value} is already registered.");
		}
	}

	private static GameObject CreateDefinitionRoot(GameObject prefab, string definitionName)
	{
		GameObject gameObject = new GameObject("HomeLandInstanced" + definitionName + "Definition");
		gameObject.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
		gameObject.transform.localScale = Vector3.one;
		GameObject gameObject2 = UnityEngine.Object.Instantiate(prefab, gameObject.transform, worldPositionStays: false);
		gameObject2.transform.localPosition = prefab.transform.localPosition;
		gameObject2.transform.localRotation = prefab.transform.localRotation;
		gameObject2.transform.localScale = prefab.transform.localScale;
		gameObject.SetActive(value: false);
		return gameObject;
	}

	private static EntityDefinition BuildEntityDefinition(HomeLandEntityType entityType, InstanceDefinitionId definitionId, GameObject definitionRoot)
	{
		MeshRenderer[] componentsInChildren = definitionRoot.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		bool flag = false;
		Bounds bounds = default;
		Transform transform = definitionRoot.transform;
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			MeshFilter component = meshRenderer.GetComponent<MeshFilter>();
			if (meshRenderer.enabled && !(component?.sharedMesh == null) && IsActiveBelowRoot(transform, meshRenderer.transform))
			{
				Matrix4x4 matrix = transform.worldToLocalMatrix * meshRenderer.transform.localToWorldMatrix;
				Bounds bounds2 = TransformBounds(component.sharedMesh.bounds, matrix);
				if (flag)
				{
					bounds.Encapsulate(bounds2);
					continue;
				}
				bounds = bounds2;
				flag = true;
			}
		}
		Vector3[] array = Array.Empty<Vector3>();
		if (entityType == HomeLandEntityType.Furniture)
		{
			Transform transform2 = FindChild(transform, "Interact");
			if (transform2 != null && transform2.childCount > 0)
			{
				array = new Vector3[transform2.childCount];
				for (int j = 0; j < transform2.childCount; j++)
				{
					array[j] = transform.InverseTransformPoint(transform2.GetChild(j).position);
				}
			}
		}
		return new EntityDefinition(definitionId, flag ? bounds : new Bounds(Vector3.zero, Vector3.zero), array);
	}

	private static Transform FindChild(Transform root, string childName)
	{
		Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != root && componentsInChildren[i].name == childName)
			{
				return componentsInChildren[i];
			}
		}
		return null;
	}

	private static bool IsActiveBelowRoot(Transform root, Transform current)
	{
		Transform transform = current;
		while (transform != null && transform != root)
		{
			if (!transform.gameObject.activeSelf)
			{
				return false;
			}
			transform = transform.parent;
		}
		return transform == root;
	}

	private static Bounds TransformBounds(Bounds bounds, Matrix4x4 matrix)
	{
		Vector3 extents = bounds.extents;
		return new Bounds(size: new Vector3(Mathf.Abs(matrix.m00) * extents.x + Mathf.Abs(matrix.m01) * extents.y + Mathf.Abs(matrix.m02) * extents.z, Mathf.Abs(matrix.m10) * extents.x + Mathf.Abs(matrix.m11) * extents.y + Mathf.Abs(matrix.m12) * extents.z, Mathf.Abs(matrix.m20) * extents.x + Mathf.Abs(matrix.m21) * extents.y + Mathf.Abs(matrix.m22) * extents.z) * 2f, center: matrix.MultiplyPoint3x4(bounds.center));
	}
}
