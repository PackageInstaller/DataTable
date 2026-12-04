using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandEntityCtrl : HomeLandSubBaseCtrl
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddNewEntityFromData_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BaseHomeLandEntity> _003C_003Et__builder;

		public HomeLandEntityData homeLandEntityData;

		public HomeLandEntityCtrl _003C_003E4__this;

		public bool newEntity;

		public bool selectForEdit;

		private BaseHomeLandEntity _003ChomeLandEntity_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HomeLandEntityCtrl homeLandEntityCtrl = _003C_003E4__this;
			BaseHomeLandEntity result;
			try
			{
				UniTask.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				_003ChomeLandEntity_003E5__2 = HomeLandEntityFactory.CreateEntity(homeLandEntityData);
				if (_003ChomeLandEntity_003E5__2 != null)
				{
					awaiter = _003ChomeLandEntity_003E5__2.LoadAndInstantiate().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0099;
				}
				ClassPool.PutAutoType(homeLandEntityData);
				result = null;
				goto end_IL_000e;
				IL_0099:
				awaiter.GetResult();
				if (!homeLandEntityCtrl.EntityCreated(_003ChomeLandEntity_003E5__2))
				{
					_003ChomeLandEntity_003E5__2.Free();
					result = null;
				}
				else
				{
					if (!(newEntity & selectForEdit))
					{
						goto IL_0101;
					}
					HomeLandEditCtrl editCtrl = homeLandEntityCtrl.homeLandMainCtrl.editCtrl;
					if (editCtrl == null || !editCtrl.IsFloorTileModeActive)
					{
						goto IL_0101;
					}
					homeLandEntityCtrl.RemoveEntity(_003ChomeLandEntity_003E5__2.id, validateWallDependencies: false);
					result = null;
				}
				goto end_IL_000e;
				IL_0101:
				if (!homeLandEntityCtrl.ShouldShowEntity(_003ChomeLandEntity_003E5__2, homeLandEntityCtrl.homeLandMainCtrl.currentFloor))
				{
					_003ChomeLandEntity_003E5__2.HideEntity();
				}
				if (newEntity & selectForEdit)
				{
					homeLandEntityCtrl.homeLandMainCtrl.editCtrl.NewEntity(_003ChomeLandEntity_003E5__2);
				}
				_003ChomeLandEntity_003E5__2.CheckTempPosValid();
				if (!newEntity)
				{
					_003ChomeLandEntity_003E5__2.EditEnd(save: true);
				}
				result = _003ChomeLandEntity_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003ChomeLandEntity_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003ChomeLandEntity_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreatePillarStretchPreview_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<HomeLandPillarEntity> _003C_003Et__builder;

		public HomeLandEntityDirection direction;

		public int floor;

		public Vector2Int position;

		public HomeLandEntityCtrl _003C_003E4__this;

		private UniTask<BaseHomeLandEntity>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HomeLandEntityCtrl homeLandEntityCtrl = _003C_003E4__this;
			HomeLandPillarEntity result;
			try
			{
				UniTask<BaseHomeLandEntity>.Awaiter awaiter;
				if (num != 0)
				{
					HomeLandEntityData homeLandEntityData = ClassPool<HomeLandEntityData>.Get();
					homeLandEntityData.size = HomeLandPillarEntity.PillarSize;
					homeLandEntityData.type = HomeLandEntityType.Pillar;
					homeLandEntityData.wallShape = HomeLandWallShape.Straight;
					homeLandEntityData.direction = direction;
					homeLandEntityData.id = HomeLandEntityFactory.GenerateNewId();
					homeLandEntityData.cid = 4;
					homeLandEntityData.floor = floor;
					homeLandEntityData.position = position;
					awaiter = homeLandEntityCtrl.AddNewEntityFromData(homeLandEntityData, newEntity: true, selectForEdit: false).GetAwaiter();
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
				result = awaiter.GetResult() as HomeLandPillarEntity;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddVirtualWallEntity_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<BaseHomeLandEntity> _003C_003Et__builder;

		public int cid;

		public HomeLandEntityType entityType;

		public HomeLandVirtualWallHit hit;

		public int floor;

		public HomeLandEntityCtrl _003C_003E4__this;

		private UniTask<BaseHomeLandEntity>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			HomeLandEntityCtrl homeLandEntityCtrl = _003C_003E4__this;
			BaseHomeLandEntity result;
			try
			{
				if (num == 0)
				{
					goto IL_00a2;
				}
				if (cid <= 0 || (entityType != HomeLandEntityType.WallFurniture && entityType != HomeLandEntityType.Door))
				{
					LogGame.LogError($"Invalid cid for {entityType}: {cid}");
					result = null;
				}
				else
				{
					if (hit.Span != null && hit.Span.Floor == floor)
					{
						goto IL_00a2;
					}
					LogGame.LogError($"Invalid virtual wall hit for {entityType}");
					result = null;
				}
				goto end_IL_000e;
				IL_00a2:
				try
				{
					UniTask<BaseHomeLandEntity>.Awaiter awaiter;
					if (num != 0)
					{
						HomeLandEntityData homeLandEntityData = homeLandEntityCtrl.CreateVirtualWallEntityData(cid, hit, entityType, floor);
						awaiter = homeLandEntityCtrl.AddNewEntityFromData(homeLandEntityData, newEntity: true).GetAwaiter();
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
					BaseHomeLandEntity result2 = awaiter.GetResult();
					if (result2 is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity)
					{
						homeLandVirtualWallMountedEntity.SetVirtualWallPlacement(hit);
					}
					result = result2;
				}
				catch (Exception ex)
				{
					LogGame.LogError($"Error creating {entityType}: {ex.Message}");
					result = null;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	private Dictionary<int, BaseHomeLandEntity> _entities = new Dictionary<int, BaseHomeLandEntity>(100);

	private Dictionary<int, BaseHomeLandEntity> _interactEntities = new Dictionary<int, BaseHomeLandEntity>(100);

	private readonly Dictionary<int, HashSet<HomeLandVirtualWallMountedEntity>> _virtualWallMountedEntitiesByPiece = new Dictionary<int, HashSet<HomeLandVirtualWallMountedEntity>>();

	private readonly Dictionary<HomeLandWallSpanId, bool> _requestedWallSpanVisibility = new Dictionary<HomeLandWallSpanId, bool>();

	private readonly HashSet<HomeLandWallSpanId> _attachmentVisibilitySpanIds = new HashSet<HomeLandWallSpanId>();

	private bool _isClearingEntities;

	private bool _floorTileVisibilityEnabled;

	private const float WallOcclusionTargetHeight = 1.2f;

	private const float WallOcclusionTargetHalfWidth = 0.3f;

	private const float WallOcclusionHorizontalPadding = 0.15f;

	private const float WallOcclusionVerticalPadding = 0.05f;

	public HomeLandWallTopologyManager PillarWallTopology { get; } = new HomeLandWallTopologyManager();

	public HomeLandDoorPassageManager DoorPassageManager { get; } = new HomeLandDoorPassageManager();

	public HomeLandInstancedEntityService InstancedEntityService { get; } = new HomeLandInstancedEntityService();

	public bool IsFloorTileVisibilityEnabled => _floorTileVisibilityEnabled;

	public async UniTask Init()
	{
		PillarWallTopology.TopologyChanged -= OnPillarWallTopologyChanged;
		PillarWallTopology.TopologyChanged += OnPillarWallTopologyChanged;
		await InstancedEntityService.Initialize(EstimateInstancedEntityCapacity());
		InitEntities();
		await UpdateEntityVisibilityByFloor(homeLandMainCtrl.currentFloor);
	}

	private int EstimateInstancedEntityCapacity()
	{
		HomeLandData homeData = Singleton<HomeLandModule>.Instance.HomeData;
		return Mathf.Max(64, homeData.GetPersistentEntityCount() + homeData.FloorTileCount);
	}

	protected override void OnModuleGameplayInit()
	{
		ManagerCenter.Entity.EnableGroup(21);
	}

	protected override void OnSceneLoaded()
	{
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		foreach (BaseHomeLandEntity value in _entities.Values)
		{
			value.OnUpdate(deltaTime);
		}
	}

	protected override void OnDispose()
	{
		PillarWallTopology.TopologyChanged -= OnPillarWallTopologyChanged;
		ClearEntities();
		InstancedEntityService.Dispose();
		ManagerCenter.Entity.DisableGroup(21);
	}

	public bool RegisterEntity(BaseHomeLandEntity entity)
	{
		if (entity == null || entity.id <= 0)
		{
			return false;
		}
		if (!_entities.TryAdd(entity.id, entity))
		{
			LogGame.LogError($"家园实体 ID 重复，注册失败: {entity.id}");
			return false;
		}
		if (entity.canInteract)
		{
			_interactEntities.TryAdd(entity.id, entity);
		}
		if (entity is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity)
		{
			AddVirtualWallMountedEntityIndex(homeLandVirtualWallMountedEntity.PreviewSpanId.EntityId, homeLandVirtualWallMountedEntity);
		}
		return true;
	}

	public void UnregisterEntity(BaseHomeLandEntity entity)
	{
		if (entity != null && _entities.TryGetValue(entity.id, out var value) && value == entity)
		{
			if (entity is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity)
			{
				RemoveVirtualWallMountedEntityIndex(homeLandVirtualWallMountedEntity.PreviewSpanId.EntityId, homeLandVirtualWallMountedEntity);
			}
			if (entity is HomeLandPillarEntity)
			{
				PillarWallTopology.RemovePiece(entity.id);
			}
			_entities.Remove(entity.id);
			if (entity.canInteract)
			{
				_interactEntities.Remove(entity.id);
			}
		}
	}

	private bool EntityCreated(BaseHomeLandEntity baseHomeLandEntity)
	{
		return baseHomeLandEntity?.OnEntityCreated(this) ?? false;
	}

	private void InitEntities()
	{
		PillarWallTopology.BeginBatchUpdate();
		try
		{
			InitEntitiesInternal();
		}
		finally
		{
			PillarWallTopology.EndBatchUpdate();
		}
		SyncAllVirtualWallAttachments();
	}

	private void InitEntitiesInternal()
	{
		List<HomeLandEntityData> list = Singleton<HomeLandModule>.Instance.HomeData.CreateEntityRuntimeCopies();
		int num = HomeLandEntityFactory.genId;
		if (list.Count > 0)
		{
			Dictionary<HomeLandEntityType, List<HomeLandEntityData>> dictionary = new Dictionary<HomeLandEntityType, List<HomeLandEntityData>>();
			foreach (HomeLandEntityData item in list)
			{
				num = Math.Max(num, item.id);
				if (item.type == HomeLandEntityType.None)
				{
					ClassPool.PutAutoType(item);
					continue;
				}
				if (!dictionary.TryGetValue(item.type, out var value))
				{
					value = ListPool<HomeLandEntityData>.Get();
					dictionary.set_Item(item.type, value);
				}
				value.Add(item);
			}
			foreach (HomeLandEntityType value3 in Enum.GetValues(typeof(HomeLandEntityType)))
			{
				if (value3 == HomeLandEntityType.None || !dictionary.TryGetValue(value3, out var value2))
				{
					continue;
				}
				foreach (HomeLandEntityData item2 in value2)
				{
					CreateEntityWithoutGameObject(item2);
				}
				ListPool<HomeLandEntityData>.Put(value2);
			}
			dictionary.Clear();
		}
		HomeLandEntityFactory.genId = num + 1;
	}

	private BaseHomeLandEntity CreateEntityWithoutGameObject(HomeLandEntityData homeLandEntityData)
	{
		BaseHomeLandEntity baseHomeLandEntity = HomeLandEntityFactory.CreateEntity(homeLandEntityData);
		if (baseHomeLandEntity == null)
		{
			ClassPool.PutAutoType(homeLandEntityData);
			return null;
		}
		if (!EntityCreated(baseHomeLandEntity))
		{
			baseHomeLandEntity.Free();
			return null;
		}
		baseHomeLandEntity.CheckTempPosValid();
		if (baseHomeLandEntity.posValid)
		{
			baseHomeLandEntity.SetMeshPosState(MeshUnitState.Occupied);
			SyncPillarWallTopology(baseHomeLandEntity);
			baseHomeLandEntity.RestoreCommittedPlacementState();
		}
		return baseHomeLandEntity;
	}

	[AsyncStateMachine(typeof(_003CAddNewEntityFromData_003Ed__34))]
	private UniTask<BaseHomeLandEntity> AddNewEntityFromData(HomeLandEntityData homeLandEntityData, bool newEntity, bool selectForEdit = true)
	{
		_003CAddNewEntityFromData_003Ed__34 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<BaseHomeLandEntity>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.homeLandEntityData = homeLandEntityData;
		stateMachine.newEntity = newEntity;
		stateMachine.selectForEdit = selectForEdit;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreatePillarStretchPreview_003Ed__35))]
	public UniTask<HomeLandPillarEntity> CreatePillarStretchPreview(Vector2Int position, HomeLandEntityDirection direction, int floor)
	{
		_003CCreatePillarStretchPreview_003Ed__35 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<HomeLandPillarEntity>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.position = position;
		stateMachine.direction = direction;
		stateMachine.floor = floor;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private HomeLandEntityData CreateVirtualWallEntityData(int cid, HomeLandVirtualWallHit hit, HomeLandEntityType entityType, int floor)
	{
		HomeLandEntityData homeLandEntityData = ClassPool<HomeLandEntityData>.Get();
		homeLandEntityData.size = TestHomeLandData.GetSize(entityType);
		homeLandEntityData.type = entityType;
		homeLandEntityData.direction = hit.Direction;
		homeLandEntityData.id = HomeLandEntityFactory.GenerateNewId();
		homeLandEntityData.cid = cid;
		homeLandEntityData.floor = floor;
		homeLandEntityData.position = ((entityType == HomeLandEntityType.Door) ? new Vector2Int(hit.Offset.x, 0) : hit.Offset);
		homeLandEntityData.wallSpanEntityId = hit.Span.Id.EntityId;
		homeLandEntityData.wallSpanSurfaceIndex = hit.Span.Id.SurfaceIndex;
		homeLandEntityData.wallSurfaceSide = hit.Side;
		return homeLandEntityData;
	}

	private HomeLandEntityData CreateEntityData(int cid, HomeLandEntityType type, Vector3 pos, int floor = 1, HomeLandWallShape wallShape = HomeLandWallShape.Straight)
	{
		HomeLandEntityData homeLandEntityData = ClassPool<HomeLandEntityData>.Get();
		homeLandEntityData.wallShape = wallShape;
		homeLandEntityData.size = ((type == HomeLandEntityType.Pillar) ? HomeLandPillarEntity.GetSize(wallShape) : TestHomeLandData.GetSize(type));
		homeLandEntityData.type = type;
		homeLandEntityData.direction = HomeLandEntityDirection.Up;
		homeLandEntityData.id = HomeLandEntityFactory.GenerateNewId();
		homeLandEntityData.cid = cid;
		homeLandEntityData.floor = floor;
		Vector2Int entityDataPos = HomeLandUtils.GetEntityDataPos(new Vector2(pos.x, pos.z), homeLandEntityData);
		homeLandEntityData.position = entityDataPos;
		return homeLandEntityData;
	}

	[AsyncStateMachine(typeof(_003CAddVirtualWallEntity_003Ed__38))]
	private UniTask<BaseHomeLandEntity> AddVirtualWallEntity(int cid, HomeLandVirtualWallHit hit, HomeLandEntityType entityType, int floor)
	{
		_003CAddVirtualWallEntity_003Ed__38 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<BaseHomeLandEntity>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.cid = cid;
		stateMachine.hit = hit;
		stateMachine.entityType = entityType;
		stateMachine.floor = floor;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public async UniTask AddNewDoor(int cid, HomeLandVirtualWallHit hit, int floor)
	{
		await AddVirtualWallEntity(cid, hit, HomeLandEntityType.Door, floor);
	}

	public async UniTask AddNewWallFurniture(int cid, HomeLandVirtualWallHit hit, int floor)
	{
		await AddVirtualWallEntity(cid, hit, HomeLandEntityType.WallFurniture, floor);
	}

	public async UniTask AddNewPillar(HomeLandWallShape wallShape, Vector3 pos, int floor = 1)
	{
		if (!Enum.IsDefined(typeof(HomeLandWallShape), wallShape))
		{
			LogGame.LogError("Invalid wall shape: " + wallShape);
			return;
		}
		try
		{
			HomeLandEntityData homeLandEntityData = CreateEntityData(4, HomeLandEntityType.Pillar, pos, floor, wallShape);
			await AddNewEntityFromData(homeLandEntityData, newEntity: true);
		}
		catch (Exception ex)
		{
			LogGame.LogError("Error creating wall: " + ex.Message);
		}
	}

	public async UniTask AddNewEntity(int cid, Vector3 pos, HomeLandEntityType type, int floor = 1)
	{
		if (cid <= 0)
		{
			LogGame.LogError("Invalid cid for entity: " + cid);
			return;
		}
		if (type == HomeLandEntityType.WallFurniture || type == HomeLandEntityType.Door)
		{
			LogGame.LogError($"{type} must be created from a virtual wall hit.");
			return;
		}
		try
		{
			HomeLandEntityData homeLandEntityData = CreateEntityData(cid, type, pos, floor);
			await AddNewEntityFromData(homeLandEntityData, newEntity: true);
		}
		catch (Exception ex)
		{
			LogGame.LogError("Error creating entity: " + ex.Message);
		}
	}

	public bool CommitEntity(BaseHomeLandEntity entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (!entity.CheckTempPosValid())
		{
			return false;
		}
		bool flag = !Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(entity.id);
		if (!entity.EditEnd(save: true))
		{
			return false;
		}
		if (!(flag ? Singleton<HomeLandModule>.Instance.HomeData.AddEntity(entity.homeLandEntityData) : Singleton<HomeLandModule>.Instance.HomeData.UpdateEntity(entity.homeLandEntityData)))
		{
			return false;
		}
		SyncPillarWallTopology(entity);
		if (entity is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity)
		{
			if (!SyncVirtualWallAttachment(entity))
			{
				return false;
			}
			homeLandVirtualWallMountedEntity.RefreshWallPlacementPresentation();
		}
		if (entity is DoorEntity)
		{
			DoorPassageManager.UpdateDoors(this, new int[1] { entity.id });
		}
		return true;
	}

	private void SyncPillarWallTopology(BaseHomeLandEntity entity)
	{
		if (entity is HomeLandPillarEntity homeLandPillarEntity && !PillarWallTopology.TryAddOrUpdatePiece(homeLandPillarEntity.WallPlacement, out var error))
		{
			LogGame.LogError($"同步柱子墙拓扑失败，entity={entity.id}, error={error}");
		}
	}

	private void SyncAllVirtualWallAttachments()
	{
		List<HomeLandVirtualWallMountedEntity> list = new List<HomeLandVirtualWallMountedEntity>();
		foreach (BaseHomeLandEntity value in _entities.Values)
		{
			if (value is HomeLandVirtualWallMountedEntity item)
			{
				list.Add(item);
			}
		}
		list.Sort((HomeLandVirtualWallMountedEntity left, HomeLandVirtualWallMountedEntity right) => left.id.CompareTo(right.id));
		foreach (HomeLandVirtualWallMountedEntity item2 in list)
		{
			bool entityPosState = SyncVirtualWallAttachment(item2, retainInvalid: true);
			item2.SetEntityPosState(entityPosState);
			item2.RefreshWallPlacementPresentation();
		}
		DoorPassageManager.Rebuild(this);
	}

	private bool SyncVirtualWallAttachment(BaseHomeLandEntity entity, bool retainInvalid = false)
	{
		if (!(entity is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity))
		{
			return false;
		}
		bool flag = (retainInvalid ? PillarWallTopology.TryRestoreAttachment(entity.id, homeLandVirtualWallMountedEntity.PreviewAttachment, out var error) : PillarWallTopology.TryAttach(entity.id, homeLandVirtualWallMountedEntity.PreviewAttachment, out error));
		if (!flag)
		{
			LogGame.LogError($"同步虚拟墙挂载失败，entity={entity.id}, error={error}");
		}
		return flag;
	}

	public void RefreshVirtualWallMountedPresentations(int wallPieceEntityId, ISet<int> affectedDoorEntityIds = null)
	{
		if (wallPieceEntityId <= 0 || !_virtualWallMountedEntitiesByPiece.TryGetValue(wallPieceEntityId, out var value))
		{
			return;
		}
		foreach (HomeLandVirtualWallMountedEntity item in value)
		{
			if (_floorTileVisibilityEnabled)
			{
				item.HideEntity();
			}
			else
			{
				item.RefreshWallPlacementPresentation();
			}
			if (item is DoorEntity)
			{
				affectedDoorEntityIds?.Add(item.id);
			}
		}
	}

	public void UpdateVirtualWallMountedEntityAnchor(HomeLandVirtualWallMountedEntity mountedEntity, int oldWallPieceEntityId, int newWallPieceEntityId)
	{
		if (mountedEntity != null && oldWallPieceEntityId != newWallPieceEntityId && GetEntityById(mountedEntity.id) == mountedEntity)
		{
			RemoveVirtualWallMountedEntityIndex(oldWallPieceEntityId, mountedEntity);
			AddVirtualWallMountedEntityIndex(newWallPieceEntityId, mountedEntity);
		}
	}

	public bool CanApplyCurrentPillarTopology(ISet<int> excludedEntityIds, out string error)
	{
		HomeLandWallTopologyManager homeLandWallTopologyManager = new HomeLandWallTopologyManager();
		homeLandWallTopologyManager.BeginBatchUpdate();
		try
		{
			foreach (BaseHomeLandEntity value in _entities.Values)
			{
				if (value is HomeLandPillarEntity homeLandPillarEntity && (excludedEntityIds == null || !excludedEntityIds.Contains(homeLandPillarEntity.id)) && !homeLandWallTopologyManager.TryAddOrUpdatePiece(homeLandPillarEntity.WallPlacement, out error))
				{
					return false;
				}
			}
		}
		finally
		{
			homeLandWallTopologyManager.EndBatchUpdate();
		}
		List<HomeLandVirtualWallMountedEntity> list = new List<HomeLandVirtualWallMountedEntity>();
		foreach (BaseHomeLandEntity value2 in _entities.Values)
		{
			if (value2 is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity && (excludedEntityIds == null || !excludedEntityIds.Contains(homeLandVirtualWallMountedEntity.id)))
			{
				list.Add(homeLandVirtualWallMountedEntity);
			}
		}
		list.Sort((HomeLandVirtualWallMountedEntity left, HomeLandVirtualWallMountedEntity right) => left.id.CompareTo(right.id));
		foreach (HomeLandVirtualWallMountedEntity item in list)
		{
			if (!homeLandWallTopologyManager.TryAttach(item.id, item.PreviewAttachment, out error))
			{
				error = $"墙面挂件 {item.id} 将失去有效墙面: {error}";
				return false;
			}
		}
		error = null;
		return true;
	}

	public bool CanRemoveEntity(int entityId, out string error)
	{
		return CanRemoveEntities(new HashSet<int> { entityId }, out error);
	}

	public bool CanRemoveEntities(ISet<int> entityIds, out string error)
	{
		if (entityIds == null || entityIds.Count == 0)
		{
			error = null;
			return true;
		}
		bool flag = false;
		foreach (int entityId in entityIds)
		{
			if (_entities.TryGetValue(entityId, out var value) && value is HomeLandPillarEntity && Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(entityId))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			error = null;
			return true;
		}
		return CanApplyCurrentPillarTopology(entityIds, out error);
	}

	private void OnPillarWallTopologyChanged(HomeLandWallTopologyChangeSet changeSet)
	{
		if (_isClearingEntities || changeSet == null || homeLandMainCtrl == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		if (changeSet.AffectedPieceEntityIds != null)
		{
			hashSet.UnionWith(changeSet.AffectedPieceEntityIds);
		}
		if (changeSet.AddedSpans != null)
		{
			foreach (HomeLandWallSpanId addedSpan in changeSet.AddedSpans)
			{
				hashSet.Add(addedSpan.EntityId);
			}
		}
		if (changeSet.RemovedSpans != null)
		{
			foreach (HomeLandWallSpanId removedSpan in changeSet.RemovedSpans)
			{
				hashSet.Add(removedSpan.EntityId);
			}
		}
		PrepareVirtualWallSectionVisibility();
		foreach (int item in hashSet)
		{
			if (GetEntityById(item) is HomeLandPillarEntity homeLandPillarEntity && homeLandPillarEntity.Floor == homeLandMainCtrl.currentFloor)
			{
				ApplyVirtualWallVisibility(homeLandPillarEntity);
			}
			RefreshVirtualWallMountedPresentations(item, hashSet2);
		}
		if (changeSet.InvalidatedDecorationIds != null)
		{
			foreach (int invalidatedDecorationId in changeSet.InvalidatedDecorationIds)
			{
				RefreshChangedVirtualWallAttachment(invalidatedDecorationId, hashSet2);
			}
		}
		if (changeSet.RevalidatedDecorationIds != null)
		{
			foreach (int revalidatedDecorationId in changeSet.RevalidatedDecorationIds)
			{
				RefreshChangedVirtualWallAttachment(revalidatedDecorationId, hashSet2);
			}
		}
		DoorPassageManager.UpdateDoors(this, hashSet2);
	}

	private void RefreshChangedVirtualWallAttachment(int decorationEntityId, ISet<int> affectedDoorEntityIds)
	{
		if (GetEntityById(decorationEntityId) is HomeLandVirtualWallMountedEntity homeLandVirtualWallMountedEntity)
		{
			homeLandVirtualWallMountedEntity.RefreshWallPlacementPresentation();
			if (homeLandVirtualWallMountedEntity is DoorEntity)
			{
				affectedDoorEntityIds.Add(homeLandVirtualWallMountedEntity.id);
			}
		}
	}

	private void AddVirtualWallMountedEntityIndex(int wallPieceEntityId, HomeLandVirtualWallMountedEntity mountedEntity)
	{
		if (wallPieceEntityId > 0)
		{
			if (!_virtualWallMountedEntitiesByPiece.TryGetValue(wallPieceEntityId, out var value))
			{
				value = new HashSet<HomeLandVirtualWallMountedEntity>();
				_virtualWallMountedEntitiesByPiece.Add(wallPieceEntityId, value);
			}
			value.Add(mountedEntity);
		}
	}

	private void RemoveVirtualWallMountedEntityIndex(int wallPieceEntityId, HomeLandVirtualWallMountedEntity mountedEntity)
	{
		if (_virtualWallMountedEntitiesByPiece.TryGetValue(wallPieceEntityId, out var value))
		{
			value.Remove(mountedEntity);
			if (value.Count == 0)
			{
				_virtualWallMountedEntitiesByPiece.Remove(wallPieceEntityId);
			}
		}
	}

	public void RemoveEntity(int entityId, bool validateWallDependencies = true)
	{
		if (!_entities.TryGetValue(entityId, out var value))
		{
			return;
		}
		bool flag = value is DoorEntity;
		bool flag2 = Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(value.id);
		if ((!_isClearingEntities & validateWallDependencies) && !CanRemoveEntity(entityId, out var error))
		{
			LogGame.LogError($"无法删除柱子 {entityId}: {error}");
		}
		else if (!(!_isClearingEntities & flag2) || Singleton<HomeLandModule>.Instance.HomeData.RemoveEntity(value.id))
		{
			value.OnEntityDestroyed(this);
			value.BroadcastComponentEvent(TComponentEvent.OnEntityObjectStartHide);
			value.Free();
			if (!_isClearingEntities && !flag2)
			{
				HomeLandEntityFactory.RecycleUncommittedId(entityId);
			}
			if (!_isClearingEntities & flag)
			{
				DoorPassageManager.UpdateDoors(this, new int[1] { entityId });
			}
		}
	}

	public void RefreshVirtualWallVisibility()
	{
		if (_isClearingEntities || homeLandMainCtrl == null)
		{
			return;
		}
		PrepareVirtualWallSectionVisibility();
		foreach (BaseHomeLandEntity value in _entities.Values)
		{
			if (value is HomeLandPillarEntity homeLandPillarEntity && homeLandPillarEntity.Floor == homeLandMainCtrl.currentFloor)
			{
				ApplyVirtualWallVisibility(homeLandPillarEntity);
			}
		}
	}

	public void RefreshVirtualWallVisibility(HomeLandPillarEntity pillar)
	{
		if (!_isClearingEntities && homeLandMainCtrl != null)
		{
			PrepareVirtualWallSectionVisibility();
			ApplyVirtualWallVisibility(pillar);
		}
	}

	private void ApplyVirtualWallVisibility(HomeLandPillarEntity pillar)
	{
		if (pillar == null)
		{
			return;
		}
		HomeLandMainCtrl homeLandMainCtrl = base.homeLandMainCtrl;
		if (homeLandMainCtrl == null)
		{
			return;
		}
		if (!_floorTileVisibilityEnabled)
		{
			HomeLandEditCtrl editCtrl = homeLandMainCtrl.editCtrl;
			if (editCtrl == null || !editCtrl.IsWallFurnitureModeActive)
			{
				if (homeLandMainCtrl.wallShowMode == WallShowMode.AlwaysShow)
				{
					pillar.SetVirtualWallVisible(visible: true);
					return;
				}
				if (homeLandMainCtrl.wallShowMode == WallShowMode.AlwaysHide)
				{
					pillar.SetVirtualWallVisible(visible: false);
					return;
				}
				HomeLandCameraCtrl cameraCtrl = homeLandMainCtrl.cameraCtrl;
				if ((cameraCtrl != null && cameraCtrl.IsPillarEditMode) || pillar.isDirty || !Singleton<HomeLandModule>.Instance.HomeData.ContainsEntity(pillar.id))
				{
					pillar.SetVirtualWallVisible(visible: true);
					return;
				}
				if (!PillarWallTopology.TryGetPiece(pillar.id, out var piece))
				{
					pillar.SetVirtualWallVisible(visible: true);
					return;
				}
				foreach (HomeLandVirtualWallSpan span in piece.Spans)
				{
					if (span.IsActive && _requestedWallSpanVisibility.TryGetValue(span.Id, out var value) && !value)
					{
						pillar.SetVirtualWallVisible(visible: false);
						return;
					}
				}
				pillar.SetVirtualWallVisible(visible: true);
				return;
			}
		}
		pillar.SetVirtualWallVisible(visible: true);
	}

	private void PrepareVirtualWallSectionVisibility()
	{
		_requestedWallSpanVisibility.Clear();
		HomeLandMainCtrl homeLandMainCtrl = base.homeLandMainCtrl;
		HomeLandCameraCtrl homeLandCameraCtrl = homeLandMainCtrl?.cameraCtrl;
		if (homeLandMainCtrl == null || homeLandCameraCtrl == null || homeLandMainCtrl.FakerPlayer == null || homeLandMainCtrl.wallShowMode != WallShowMode.Auto || homeLandCameraCtrl.IsPillarEditMode)
		{
			return;
		}
		HomeLandEditCtrl editCtrl = homeLandMainCtrl.editCtrl;
		if (editCtrl != null && editCtrl.IsWallFurnitureModeActive)
		{
			return;
		}
		Camera mainCamera = homeLandCameraCtrl.mainCamera;
		if (mainCamera == null)
		{
			return;
		}
		Vector3 position = mainCamera.transform.position;
		Vector3 targetPosition = homeLandMainCtrl.FakerPlayer.unityPosOfData + Vector3.up * 1.2f;
		Vector3 targetRight = Vector3.ProjectOnPlane(mainCamera.transform.right, Vector3.up);
		if (targetRight.sqrMagnitude < 0.0001f)
		{
			targetRight = Vector3.right;
		}
		else
		{
			targetRight.Normalize();
		}
		foreach (HomeLandVirtualWallSection activeWallSection in PillarWallTopology.ActiveWallSections)
		{
			if (activeWallSection.Floor != homeLandMainCtrl.currentFloor)
			{
				continue;
			}
			bool value = !IsWallSectionOccludingTarget(activeWallSection, position, targetPosition, targetRight);
			foreach (HomeLandVirtualWallSpan span in activeWallSection.Spans)
			{
				_requestedWallSpanVisibility.set_Item(span.Id, value);
			}
		}
	}

	public bool IsVirtualWallAttachmentVisible(HomeLandWallAttachmentRequest request)
	{
		if (_floorTileVisibilityEnabled)
		{
			return false;
		}
		if (!PillarWallTopology.TryCollectAttachmentSpanIds(request, _attachmentVisibilitySpanIds))
		{
			return false;
		}
		foreach (HomeLandWallSpanId attachmentVisibilitySpanId in _attachmentVisibilitySpanIds)
		{
			if (!(GetEntityById(attachmentVisibilitySpanId.EntityId) is HomeLandPillarEntity { VirtualWallVisible: not false }))
			{
				return false;
			}
		}
		return true;
	}

	public void ShowVirtualWalls(bool show)
	{
		foreach (BaseHomeLandEntity value in _entities.Values)
		{
			if (value is HomeLandPillarEntity homeLandPillarEntity)
			{
				homeLandPillarEntity.SetVirtualWallVisible(show);
			}
		}
	}

	private static bool IsWallSectionOccludingTarget(HomeLandVirtualWallSection section, Vector3 cameraPosition, Vector3 targetPosition, Vector3 targetRight)
	{
		foreach (HomeLandVirtualWallSpan span in section.Spans)
		{
			if (IsSpanOccludingLine(span, cameraPosition, targetPosition))
			{
				return true;
			}
			Vector3 vector = targetRight * 0.3f;
			if (IsSpanOccludingLine(span, cameraPosition, targetPosition - vector) || IsSpanOccludingLine(span, cameraPosition, targetPosition + vector))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsSpanOccludingLine(HomeLandVirtualWallSpan span, Vector3 cameraPosition, Vector3 targetPosition)
	{
		Vector3 vector = targetPosition - cameraPosition;
		float num;
		float num2;
		float num3;
		float num4;
		if (span.Axis == HomeLandWallEdgeAxis.Horizontal)
		{
			if (Mathf.Abs(vector.z) < 0.0001f)
			{
				return false;
			}
			num = ((float)span.Start2.y * HomelandConstant.WallTopologyUnitSize - cameraPosition.z) / vector.z;
			num2 = cameraPosition.x + vector.x * num;
			num3 = (float)Mathf.Min(span.Start2.x, span.End2.x) * HomelandConstant.WallTopologyUnitSize;
			num4 = (float)Mathf.Max(span.Start2.x, span.End2.x) * HomelandConstant.WallTopologyUnitSize;
		}
		else
		{
			if (Mathf.Abs(vector.x) < 0.0001f)
			{
				return false;
			}
			num = ((float)span.Start2.x * HomelandConstant.WallTopologyUnitSize - cameraPosition.x) / vector.x;
			num2 = cameraPosition.z + vector.z * num;
			num3 = (float)Mathf.Min(span.Start2.y, span.End2.y) * HomelandConstant.WallTopologyUnitSize;
			num4 = (float)Mathf.Max(span.Start2.y, span.End2.y) * HomelandConstant.WallTopologyUnitSize;
		}
		if (num <= 0f || num >= 1f || num2 < num3 - 0.15f || num2 > num4 + 0.15f)
		{
			return false;
		}
		float num5 = cameraPosition.y + vector.y * num;
		float num6 = (float)span.HeightUnits * HomelandConstant.WallTopologyUnitSize;
		if (num5 >= -0.05f)
		{
			return num5 <= num6 + 0.05f;
		}
		return false;
	}

	public async UniTask SetFloorTileVisibility(bool enabled)
	{
		_floorTileVisibilityEnabled = enabled;
		if (enabled)
		{
			ShowVirtualWalls(show: true);
		}
		await UpdateEntityVisibilityByFloor(homeLandMainCtrl.currentFloor);
		if ((_floorTileVisibilityEnabled == enabled) & enabled)
		{
			ShowVirtualWalls(show: true);
		}
	}

	private bool ShouldShowEntity(BaseHomeLandEntity entity, int currentFloor)
	{
		if (entity != null && entity.Floor == currentFloor)
		{
			if (_floorTileVisibilityEnabled)
			{
				return entity is HomeLandPillarEntity;
			}
			return true;
		}
		return false;
	}

	public void RefreshFloorTiles(int currentFloor)
	{
		List<HomeLandFloorTileData> list = ListPool<HomeLandFloorTileData>.Get();
		try
		{
			Singleton<HomeLandModule>.Instance.HomeData.CollectFloorTiles(currentFloor, list);
			InstancedEntityService.RefreshFloorTiles(list, currentFloor);
		}
		finally
		{
			ListPool<HomeLandFloorTileData>.Put(list);
		}
	}

	public async UniTask UpdateEntityVisibilityByFloor(int currentFloor)
	{
		RefreshFloorTiles(currentFloor);
		await UpdateEntityVisibility(_entities.Keys, currentFloor);
	}

	private async UniTask UpdateEntityVisibility(IEnumerable<int> entityIds, int currentFloor)
	{
		List<UniTask> tasks = ListPool<UniTask>.Get();
		List<BaseHomeLandEntity> entitiesCopy = ListPool<BaseHomeLandEntity>.Get();
		try
		{
			foreach (int entityId in entityIds)
			{
				BaseHomeLandEntity entityById = GetEntityById(entityId);
				if (entityById != null)
				{
					entitiesCopy.Add(entityById);
				}
			}
			foreach (BaseHomeLandEntity item in entitiesCopy)
			{
				if (ShouldShowEntity(item, currentFloor))
				{
					tasks.Add(LoadAndShowEntity(item, currentFloor));
				}
				else
				{
					item.HideEntity();
				}
			}
			await UniTask.WhenAll(tasks);
		}
		finally
		{
			ListPool<BaseHomeLandEntity>.Put(entitiesCopy);
			ListPool<UniTask>.Put(tasks);
		}
	}

	private async UniTask LoadAndShowEntity(BaseHomeLandEntity entity, int currentFloor)
	{
		if (!ShouldShowEntity(entity, currentFloor))
		{
			entity?.HideEntity();
			return;
		}
		await entity.ShowEntity();
		if (!ShouldShowEntity(entity, currentFloor))
		{
			entity.HideEntity();
		}
	}

	public BaseHomeLandEntity GetEntityById(int entityId)
	{
		return _entities.GetValueOrDefault(entityId);
	}

	public bool TryRaycastInstancedEntities(Ray ray, float maxDistance, int layerMask, out BaseHomeLandEntity entity, out float distance, int entityTypeMask = -1)
	{
		return InstancedEntityService.TryRaycast(ray, maxDistance, layerMask, out entity, out distance, entityTypeMask);
	}

	public Dictionary<int, BaseHomeLandEntity>.ValueCollection GetAllEntities()
	{
		return _entities.Values;
	}

	public async UniTask EnterHomeLand()
	{
		if (_entities.Count == 0)
		{
			InitEntities();
		}
		await UpdateEntityVisibilityByFloor(homeLandMainCtrl.currentFloor);
	}

	public void ExitHomeLand()
	{
		List<BaseHomeLandEntity> list = ListPool<BaseHomeLandEntity>.Get();
		list.AddRange(_entities.Values);
		foreach (BaseHomeLandEntity item in list)
		{
			item.HideEntity();
		}
		InstancedEntityService.ClearFloorTiles();
		ListPool<BaseHomeLandEntity>.Put(list);
	}

	public void ClearEntities()
	{
		_isClearingEntities = true;
		try
		{
			PillarWallTopology.Clear();
			List<BaseHomeLandEntity> list = ListPool<BaseHomeLandEntity>.Get();
			list.AddRange(_entities.Values);
			foreach (BaseHomeLandEntity item in list)
			{
				item.Free();
			}
			ListPool<BaseHomeLandEntity>.Put(list);
			_entities.Clear();
			_interactEntities.Clear();
			_virtualWallMountedEntitiesByPiece.Clear();
		}
		finally
		{
			_isClearingEntities = false;
		}
	}

	public async UniTask ReloadFromHomeData()
	{
		ClearEntities();
		InitEntities();
		await UpdateEntityVisibilityByFloor(homeLandMainCtrl.currentFloor);
	}

	public async UniTask RestoreChangedEntities(HomeLandEditChangeSet changes)
	{
		if (changes == null || !changes.HasEntityChanges)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		HashSet<int> hashSet2 = new HashSet<int>();
		HashSet<int> hashSet3 = new HashSet<int>();
		PillarWallTopology.BeginBatchUpdate();
		try
		{
			foreach (HomeEntityPOD addEntity in changes.addEntities)
			{
				hashSet2.Add(addEntity.id);
				if (GetEntityById(addEntity.id) is DoorEntity)
				{
					hashSet3.Add(addEntity.id);
				}
				RemoveEntity(addEntity.id, validateWallDependencies: false);
			}
			foreach (HomeEntityPOD updateEntity in changes.updateEntities)
			{
				if (Singleton<HomeLandModule>.Instance.HomeData.TryCreateEntityRuntimeCopy(updateEntity.id, out var runtimeData))
				{
					RestoreRuntimeEntity(runtimeData);
					CollectRestoredEntityIds(runtimeData, hashSet2, hashSet, hashSet3);
					ClassPool.PutAutoType(runtimeData);
				}
			}
			List<HomeLandEntityData> list = ListPool<HomeLandEntityData>.Get();
			foreach (int deleteEntityId in changes.deleteEntityIds)
			{
				if (Singleton<HomeLandModule>.Instance.HomeData.TryCreateEntityRuntimeCopy(deleteEntityId, out var runtimeData2))
				{
					list.Add(runtimeData2);
				}
			}
			list.Sort((HomeLandEntityData left, HomeLandEntityData right) => left.type.CompareTo(right.type));
			foreach (HomeLandEntityData item in list)
			{
				CreateEntityWithoutGameObject(item);
				CollectRestoredEntityIds(item, hashSet2, hashSet, hashSet3);
			}
			ListPool<HomeLandEntityData>.Put(list);
		}
		finally
		{
			PillarWallTopology.EndBatchUpdate();
		}
		foreach (int item2 in hashSet)
		{
			SyncVirtualWallAttachment(GetEntityById(item2), retainInvalid: true);
		}
		DoorPassageManager.UpdateDoors(this, hashSet3);
		await UpdateEntityVisibility(hashSet2, homeLandMainCtrl.currentFloor);
		homeLandMainCtrl.mapCtrl.RefreshJPSMap();
	}

	private static void CollectRestoredEntityIds(HomeLandEntityData restoredData, ISet<int> affectedEntityIds, ISet<int> attachmentIdsToSync, ISet<int> affectedDoorEntityIds)
	{
		affectedEntityIds.Add(restoredData.id);
		if (restoredData.type == HomeLandEntityType.WallFurniture || restoredData.type == HomeLandEntityType.Door)
		{
			attachmentIdsToSync.Add(restoredData.id);
		}
		if (restoredData.type == HomeLandEntityType.Door)
		{
			affectedDoorEntityIds.Add(restoredData.id);
		}
	}

	private void RestoreRuntimeEntity(HomeLandEntityData restoredData)
	{
		if (restoredData != null && _entities.TryGetValue(restoredData.id, out var value))
		{
			value.SetMeshPosState(MeshUnitState.Empty);
			if (value is HomeLandVirtualWallMountedEntity)
			{
				PillarWallTopology.Detach(value.id);
			}
			else if (value is HomeLandPillarEntity)
			{
				PillarWallTopology.RemovePiece(value.id);
			}
			value.homeLandEntityData.CopyFrom(restoredData);
			value.SetEntityPosState(valid: true);
			value.EditEnd(save: false);
			value.SetMeshPosState(MeshUnitState.Occupied);
			SyncPillarWallTopology(value);
		}
	}

	public BaseHomeLandEntity GetInteractFurnitureEntity(int floor, int npcId, HomeLandInteractType interactType = HomeLandInteractType.Interaction)
	{
		foreach (BaseHomeLandEntity value in _interactEntities.Values)
		{
			if (CanNpcInteractWithFurniture(value, floor, npcId, interactType))
			{
				return value;
			}
		}
		return null;
	}

	public BaseHomeLandEntity GetRandomInteractFurnitureEntity(int floor, int npcId, HomeLandInteractType interactType = HomeLandInteractType.Interaction)
	{
		List<BaseHomeLandEntity> list = ListPool<BaseHomeLandEntity>.Get();
		foreach (BaseHomeLandEntity value in _interactEntities.Values)
		{
			if (CanNpcInteractWithFurniture(value, floor, npcId, interactType))
			{
				list.Add(value);
			}
		}
		BaseHomeLandEntity result = null;
		if (list.Count > 0)
		{
			result = list.get_Item(UnityEngine.Random.Range(0, list.Count));
		}
		ListPool<BaseHomeLandEntity>.Put(list);
		return result;
	}

	private static bool CanNpcInteractWithFurniture(BaseHomeLandEntity entity, int floor, int npcId, HomeLandInteractType interactType)
	{
		if (!entity.canInteract || entity.Floor != floor)
		{
			return false;
		}
		HomeLandInteractComponent component = entity.GetComponent<HomeLandInteractComponent>(ETComponentType.HomeLandInteractComponent);
		if (component != null && component.interactType == interactType)
		{
			return component.HaveTriggerPos(npcId);
		}
		return false;
	}

	public BaseHomeLandEntity GetInteractNpcEntityByPos(int floor, Vector2Int pos)
	{
		foreach (BaseHomeLandEntity value in _interactEntities.Values)
		{
			if (value.canInteract && value.Floor == floor)
			{
				HomeLandInteractComponent component = value.GetComponent<HomeLandInteractComponent>(ETComponentType.HomeLandInteractComponent);
				if (component != null && component.CanInteractPos(pos))
				{
					return value;
				}
			}
		}
		return null;
	}
}
