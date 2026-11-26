using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Monitor;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.AreaTrigger;
using Azur.Gameplay.World.AutoTrigger;
using Azur.Gameplay.World.Bounce;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldItemEntity : WorldEntity
{
	public const string WORLD_ITEM_COLLIDER_NAME = "pre_collider_isTrigger";

	public new WorldItemData data;

	private int m_entityId;

	public new ItemHandler handler;

	public WorldItemController m_WorldItemController;

	private Animator[] m_allAnimators;

	private List<Collider> m_triggerColliderList = new List<Collider>();

	private float m_StartUpdateDist = 30f;

	private bool m_IsStartUpdate;

	private bool m_IsAddWorldAISystem;

	private bool m_IsForceFilterUpdate;

	private Action<bool, bool> m_OnActiveObj;

	private Action<float> m_OnUpdateFrame;

	private Action<float> m_OnUpdate;

	private Action<float> m_OnChangeAoiDistance;

	private Action<float> m_OnUpdateItemEffect;

	private Action<float> m_OnUpdateEveryFrame;

	private FadeClipComponent m_FadeClip;

	private bool m_Fading;

	private float m_FadeTime;

	private float m_FadeDuration;

	private EFadeMode m_FadeMode;

	private List<EWorldObjectType> m_FilterUpdateList = new List<EWorldObjectType>
	{
		EWorldObjectType.BreakableItem,
		EWorldObjectType.CollisionAirWall,
		EWorldObjectType.CommonAirWall,
		EWorldObjectType.RepairItem,
		EWorldObjectType.VehicleItem,
		EWorldObjectType.MoveVehicleItem,
		EWorldObjectType.BounceItem,
		EWorldObjectType.Environment,
		EWorldObjectType.RepairVehicleItem
	};

	public static readonly HashSet<int> ConvertColliderExceptLayers = new HashSet<int> { 22, 10 };

	private bool m_ChestSpawnOverlapChecked;

	private const float ChestUnstuckRadius = 3f;

	private const float ChestUnstuckMaximumHeightDifference = 2f;

	private const int ChestUnstuckSampleCount = 32;

	private static readonly Collider[] s_ChestUnstuckOverlaps = new Collider[128];

	public override string className => "WorldItemEntity";

	public bool IsStartUpdate => m_IsStartUpdate;

	public override void Ctor(BaseData data, BaseHandler handler = null)
	{
		this.data = data as WorldItemData;
		m_entityId = this.data.entityId;
		this.handler = (ItemHandler)handler;
		base.Ctor(data, handler);
		GameRuntimeStats.itemCount++;
	}

	public override async UniTask Initialize(EntityHandle bindHandle, CancellationToken? _token = null)
	{
		await base.Initialize(bindHandle, _token);
	}

	public override void SetVisible(bool visible)
	{
		base.SetVisible(visible);
		if (visible)
		{
			CheckChestSpawnOverlap();
		}
	}

	private void CheckChestSpawnOverlap()
	{
		if (!m_ChestSpawnOverlapChecked && IsValid() && worldData != null && worldData.active && !worldData.controlProperty.background)
		{
			EWorldObjectType worldType = worldData.worldType;
			if (worldType == EWorldObjectType.PuzzleChestItem || worldType == EWorldObjectType.Chest || worldType == EWorldObjectType.ChestWooden || worldType == EWorldObjectType.ChestSilver || worldType == EWorldObjectType.ChestIron || worldType == EWorldObjectType.ChestGold)
			{
				TryUnstuckPlayerOnChest();
			}
		}
	}

	private void TryUnstuckPlayerOnChest()
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.entity as AliveEntity;
		ItemModelControl itemModelControl = model as ItemModelControl;
		if (aliveEntity == null || !aliveEntity.IsValid() || aliveEntity.data == null || !aliveEntity.data.active || aliveEntity.data.controlProperty.background || !itemModelControl || !itemModelControl.gameObject.activeInHierarchy)
		{
			return;
		}
		Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement characterMovement = aliveEntity.characterMovement;
		if (!characterMovement || !characterMovement.collider || !characterMovement.collider.enabled || !characterMovement.collider.gameObject.activeInHierarchy || !float.IsFinite(characterMovement.radius) || !float.IsFinite(characterMovement.height) || characterMovement.radius <= 0f)
		{
			return;
		}
		Physics.SyncTransforms();
		bool flag = false;
		bool flag2 = false;
		foreach (TriggerCallback triggerCallback in itemModelControl.triggerCallbacks)
		{
			Collider collider = (triggerCallback ? triggerCallback.collider : null);
			if ((bool)collider && collider.enabled && !collider.isTrigger && collider.gameObject.activeInHierarchy && collider.transform.IsChildOf(itemModelControl.transform) && !characterMovement.ShouldFilter(collider))
			{
				flag2 = true;
				if (Physics.ComputePenetration(characterMovement.collider, characterMovement.collider.transform.position, characterMovement.collider.transform.rotation, collider, collider.transform.position, collider.transform.rotation, out var _, out var distance) && distance > 0.001f)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag2)
		{
			m_ChestSpawnOverlapChecked = true;
			if (flag && TryFindNearbyChestPlayerPosition(characterMovement, out var position))
			{
				characterMovement.velocity = Vector3.zero;
				characterMovement.ClearAccumulatedForces();
				characterMovement.SetPositionAndRotation(position, characterMovement.rotation);
				Physics.SyncTransforms();
			}
		}
	}

	private static bool TryFindNearbyChestPlayerPosition(Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement movement, out Vector3 position)
	{
		position = default;
		if (!movement || !movement.collider)
		{
			return false;
		}
		Physics.SyncTransforms();
		Vector3 origin = movement.position;
		return PhysicalUtility.TryFindNearbyValidPosition(searchExtent: new Vector3(3f, 2f, 3f), position: origin, sampleCount: 32, tryValidatePosition: TryValidateCandidate, validPosition: out position);
		bool TryValidateCandidate(Vector3 candidate, out Vector3 validPosition)
		{
			validPosition = origin;
			if (!movement.ValidateInitialPoint(candidate, out var result, EUnstuckMode.None))
			{
				return false;
			}
			Vector3 vector = result.validPosition - origin;
			if (Mathf.Abs(vector.y) > 2f || Vector3.ProjectOnPlane(vector, Vector3.up).sqrMagnitude > 9f || !HasChestUnstuckClearance(movement, result.validPosition))
			{
				return false;
			}
			validPosition = result.validPosition;
			return true;
		}
	}

	private static bool HasChestUnstuckClearance(Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement movement, Vector3 position)
	{
		int layerMask = movement.collisionLayers.value | 1 | 0x200 | 0x80 | 0x7FFFFFFF;
		Vector3 vector = movement.rotation * Vector3.up;
		Vector3 vector2 = position + movement.rotation * movement.rootTransformOffset + vector * movement.radius;
		Vector3 point = vector2 + vector * Mathf.Max(0f, movement.height - movement.radius * 2f);
		try
		{
			int num = Physics.OverlapCapsuleNonAlloc(vector2, point, movement.radius, s_ChestUnstuckOverlaps, layerMask, QueryTriggerInteraction.Collide);
			if (num >= s_ChestUnstuckOverlaps.Length)
			{
				return false;
			}
			for (int i = 0; i < num; i++)
			{
				Collider collider = s_ChestUnstuckOverlaps[i];
				if (!collider || movement.ShouldFilter(collider))
				{
					continue;
				}
				if (!collider.isTrigger)
				{
					return false;
				}
				EntityHandle entityHandle = CollisionManager.GetEntityFromCollider(collider).entityHandle;
				if (entityHandle == null || !entityHandle.IsValid() || !(entityHandle.entity is AliveEntity { data: not null } aliveEntity) || !aliveEntity.data.active || aliveEntity.data.controlProperty.background)
				{
					continue;
				}
				EEntityType entityType = aliveEntity.data.entityType;
				if (entityType == EEntityType.Hero || entityType == EEntityType.NPC || entityType == EEntityType.Monster || entityType == EEntityType.ControllableEntity || entityType == EEntityType.Mount)
				{
					Collider collider2 = (aliveEntity.characterMovement ? aliveEntity.characterMovement.collider : null);
					if (!collider2 || !collider2.enabled || !collider2.gameObject.activeInHierarchy || collider2 == collider || ((1 << collider2.gameObject.layer) & -2147483520) == 0)
					{
						return false;
					}
				}
			}
			return true;
		}
		finally
		{
			Array.Clear(s_ChestUnstuckOverlaps, 0, s_ChestUnstuckOverlaps.Length);
		}
	}

	protected override async UniTask InitSystem(CancellationToken? _token = null)
	{
		await base.InitSystem(_token);
		await AddSystem(ClassManager.Get<HudSystem>(), _token);
		await AddSystem(ClassManager.Get<EntityTipSystem>(), _token);
		if (CheckHasWorldAI())
		{
			m_IsAddWorldAISystem = true;
			await AddSystem(ClassManager.Get<WorldAISystem>(), _token);
		}
		if (CheckHasWorldFsm())
		{
			await AddSystem(ClassManager.Get<WorldFSMSystem>(), _token);
		}
		await AddSystem(ClassManager.Get<EffectSystem>(), _token);
		await AddSystem(ClassManager.Get<ItemRenderSystem>(), _token);
		await AddSystem(ClassManager.Get<AliveCollisionSystem>(), _token);
		EEntityType entityType = data.entityType;
		if ((uint)(entityType - 33) <= 1u)
		{
			await AddSystem(ClassManager.Get<AliveElementSystem>(), _token);
			if (CheckWorldItemSkillState())
			{
				await AddSystem(ClassManager.Get<AliveSkillSystem>(), _token);
			}
			if (CheckWorldItemAutoCastSkillState())
			{
				await AddSystem(ClassManager.Get<TrapAutoCastSkillSystem>(), _token);
			}
			if (CheckWorldItemElementCast())
			{
				await AddSystem(ClassManager.Get<ElementCastSystem>(), _token);
			}
		}
		switch (data.worldType)
		{
		case EWorldObjectType.VehicleItem:
		case EWorldObjectType.RepairVehicleItem:
			await AddSystem(ClassManager.Get<VehicleSystem>(), _token);
			break;
		case EWorldObjectType.AreaTrigger:
			await AddSystem(ClassManager.Get<AreaTriggerSystem>(), _token);
			break;
		case EWorldObjectType.AutoTrigger:
			await AddSystem(ClassManager.Get<AutoTriggerSystem>(), _token);
			break;
		case EWorldObjectType.BounceItem:
			if (data.worldUnitId == 0L)
			{
				await AddSystem(ClassManager.Get<BounceSystem>(), _token);
			}
			break;
		}
		m_WorldItemController = model?.Get<WorldItemController>();
		if (m_WorldItemController != null)
		{
			await AddSystem(ClassManager.Get<WorldItemControlSystem>(), _token);
			return;
		}
		await AddSystem(ClassManager.Get<MontageSystem>(), _token);
		if (model?.Get<Animator>() != null)
		{
			await AddSystem(ClassManager.Get<ItemAnimatorSystem>(), _token);
		}
	}

	protected override async UniTask InitCom(CancellationToken? _token = null)
	{
		if (string.IsNullOrEmpty(data.modelPath))
		{
			Debug.LogError("模型未加载到，模型没有获取到配置：" + data.spawnerId);
			return;
		}
		model = await ModelManager.Get(data.modelPath.GetHashCode(), null, worldData.bornPos, Quaternion.identity, autoActive: false, _token);
		_token?.ThrowIfCancellationRequested();
		if (model == null)
		{
			Debug.LogError("模型未加载到，蓝图对应模块数据不存在，加载模型信息为：" + data.spawnerId);
			Debug.LogError("模型未加载到，模型配置路径为：" + data.modelPath);
			return;
		}
		model.entityId = data.entityId;
		model.entityType = data.entityType;
		avatarBehaviour.entityAgent.entityId = data.entityId;
		avatarBehaviour.entityAgent.entityType = data.entityType;
		data.transform.Initialize(model.gameObject);
		SetAnimatorSpeed(1f);
		(model as ICollider)?.GetAllCollider(GetAllModelCollider);
		if (data.worldType == EWorldObjectType.CollisionAirWall || data.worldType == EWorldObjectType.CommonAirWall)
		{
			data.SetCollisionType(4096);
		}
		CheckSpecialUpdateDistance();
		CheckEnableModLod();
	}

	private void GetAllModelCollider(Collider collider, int colliderIndex)
	{
		if (!(collider == null) && (!collider.TryGetComponent<TriggerCallback>(out var component) || component.canAttack))
		{
			PreciseCollisionAttribute attribute = new PreciseCollisionAttribute
			{
				colliderIndex = colliderIndex,
				entityHandle = _bindHandle,
				collisionType = PreciseCollisionType.Head
			};
			CollisionManager.ColliderCreated(collider, attribute);
			m_triggerColliderList.Add(collider);
		}
	}

	public override void OnReset()
	{
		m_ChestSpawnOverlapChecked = false;
		ClearFade();
		m_allAnimators = null;
		for (int i = 0; i < m_triggerColliderList.Count; i++)
		{
			CollisionManager.RemoveCollider(m_triggerColliderList.get_Item(i));
		}
		m_triggerColliderList.Clear();
		m_IsAddWorldAISystem = false;
		m_IsStartUpdate = false;
		m_IsForceFilterUpdate = false;
		m_OnActiveObj = null;
		m_OnUpdateFrame = null;
		m_OnUpdate = null;
		m_OnUpdateEveryFrame = null;
		m_OnChangeAoiDistance = null;
		m_OnUpdateItemEffect = null;
		m_WorldItemController = null;
		base.OnReset();
		data = null;
		handler = null;
		GameRuntimeStats.itemCount--;
	}

	private void ClearFade()
	{
		m_Fading = false;
		m_FadeTime = 0f;
		m_FadeDuration = 0f;
		m_FadeMode = EFadeMode.None;
		FadeClipComponent fadeClipComponent = transform?.gameObject?.GetComponent<FadeClipComponent>();
		if (fadeClipComponent != null)
		{
			fadeClipComponent.ReleaseForRecycle();
		}
	}

	public void PlayAnimation(string animName, int layer = -1, float normalized = 0f)
	{
		try
		{
			if (m_allAnimators == null)
			{
				m_allAnimators = model.transform.GetComponentsInChildren<Animator>();
			}
			Animator[] allAnimators = m_allAnimators;
			for (int i = 0; i < allAnimators.Length; i++)
			{
				allAnimators[i].Play(animName, layer, normalized);
			}
		}
		catch (Exception)
		{
		}
	}

	public void SetAnimatorSpeed(float speed)
	{
		try
		{
			if (m_allAnimators == null)
			{
				m_allAnimators = model.transform.GetComponentsInChildren<Animator>();
			}
			for (int i = 0; i < m_allAnimators.Length; i++)
			{
				m_allAnimators[i].speed = speed;
			}
		}
		catch (Exception)
		{
		}
	}

	private bool CheckWorldItemSkillState()
	{
		TDWorldItem value = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId).resourceId);
		if (value == null)
		{
			return false;
		}
		if (value.skillList != null)
		{
			return value.skillBytesPath.Count > 0;
		}
		return false;
	}

	private bool CheckWorldItemAutoCastSkillState()
	{
		if (!CheckWorldItemSkillState())
		{
			return false;
		}
		string value2;
		if (data.worldMapId > 0)
		{
			TDWorldmap value = TDWorldmapTable.GetData(data.worldMapId, data.worldId);
			if (value != null && value.expandParams != null && value.expandParams.TryGetValue("autoCastSkill", out value2))
			{
				return true;
			}
		}
		if (data.spawnerId > 0)
		{
			TDWorldSpawner value3 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (value3 != null && value3.expandParams != null && value3.expandParams.TryGetValue("autoCastSkill", out value2))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckWorldItemElementCast()
	{
		if (data.worldMapId > 0)
		{
			TDWorldmap value = TDWorldmapTable.GetData(data.worldMapId, data.worldId);
			if (value != null && value.expandParams != null && value.expandParams.TryGetValue("elementCast", out var _))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckHasWorldAI()
	{
		if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId).aiTree <= 0 && data.AIId <= 0)
		{
			return data.BlueprintId > 0;
		}
		return true;
	}

	private bool CheckHasWorldFsm()
	{
		if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId).fsm <= 0)
		{
			return data.fsmId > 0;
		}
		return true;
	}

	private void CheckSpecialUpdateDistance()
	{
		if (data.worldMapId > 0)
		{
			TDWorldmap value = TDWorldmapTable.GetData(data.worldMapId, data.worldId);
			if (!(value == null) && value.expandParams != null)
			{
				string key = "specialUpdateDistance";
				if (value.expandParams.TryGetValue(key, out var value2) && float.TryParse(value2?.Trim(), out var result) && result > 0f)
				{
					m_StartUpdateDist = result;
				}
			}
		}
		else if (data.spawnerId > 0)
		{
			TDWorldSpawner value3 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (!(value3 == null) && value3.expandParams != null && value3.expandParams.TryGetValue("specialUpdateDistance", out var value4) && float.TryParse(value4?.Trim(), out var result2) && result2 > 0f)
			{
				m_StartUpdateDist = result2;
			}
		}
	}

	public new void SetFrameUpdatePriorityDistance(float dis)
	{
		m_StartUpdateDist = dis;
	}

	private void CheckEnableModLod()
	{
		data.EnableModLod = true;
		if (data.spawnerId > 0)
		{
			TDWorldSpawner value = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (!(value == null) && value.expandParams != null && value.expandParams.TryGetValue("enableModLod", out var value2) && int.TryParse(value2?.Trim(), out var result) && result == 0)
			{
				data.EnableModLod = false;
			}
		}
	}

	[BlackList]
	public void SetOnActiveObjCallback(Action<bool, bool> onActiveObj)
	{
		m_OnActiveObj = onActiveObj;
	}

	public void SetOnUpdateFrame(Action<float> onUpdateFrame)
	{
		m_OnUpdateFrame = onUpdateFrame;
	}

	public void SetOnUpdate(Action<float> onUpdate)
	{
		m_OnUpdate = onUpdate;
	}

	public void SetOnUpdateEveryFrame(Action<float> onUpdateEveryFrame)
	{
		m_OnUpdateEveryFrame = onUpdateEveryFrame;
	}

	public void SetOnChangeAoiDistance(Action<float> onChangeAoiDistance)
	{
		m_OnChangeAoiDistance = onChangeAoiDistance;
	}

	public void SetOnUpdateItemEffect(Action<float> onUpdateItemEffect)
	{
		m_OnChangeAoiDistance = onUpdateItemEffect;
	}

	private bool CheckIsFilterUpdateWorldItemType()
	{
		return m_FilterUpdateList.Contains(data.worldType);
	}

	public void SetForceFilterUpdate(bool isForceFilterUpdate)
	{
		m_IsForceFilterUpdate = isForceFilterUpdate;
	}

	public void SetUpdatePriority(bool enable)
	{
		if (enable)
		{
			frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Auto;
			forceFrameUpdatePriority = EFrameUpdatePriority.MAX;
			FrameUpdatePriority = EFrameUpdatePriority.High;
		}
		else
		{
			frameUpdatePriorityModifyMode = EFrameUpdatePriorityModifyMode.Manual;
			forceFrameUpdatePriority = EFrameUpdatePriority.None;
			FrameUpdatePriority = EFrameUpdatePriority.None;
		}
		m_IsStartUpdate = enable;
	}

	[BlackList]
	public void CloseWorldItemEntityUpdate()
	{
		if (!CheckIsFilterUpdateWorldItemType())
		{
			SetUpdatePriority(enable: false);
		}
	}

	[BlackList]
	public void UpdateWorldItemEntityDis()
	{
		if (AOIDist3D < 0f || m_IsForceFilterUpdate)
		{
			return;
		}
		if (CheckIsFilterUpdateWorldItemType())
		{
			if (data.worldType == EWorldObjectType.BreakableItem && m_OnChangeAoiDistance != null)
			{
				m_OnChangeAoiDistance(deltaTimeFrame);
			}
			return;
		}
		if (m_OnChangeAoiDistance != null)
		{
			m_OnChangeAoiDistance(AOIDist3D);
		}
		bool flag = CheckNeedUpdate();
		if (flag && !m_IsStartUpdate)
		{
			SetUpdatePriority(enable: true);
		}
		else if (!flag && (m_IsStartUpdate || FrameUpdatePriority != EFrameUpdatePriority.None))
		{
			SetUpdatePriority(enable: false);
		}
	}

	private bool CheckNeedUpdate()
	{
		if (worldData.spawnerId == 6021230 && (bool)worldData.WorldItemContrl)
		{
			IItemPlayer itemPlayer = worldData.WorldItemContrl?.GetItemPlayer(null);
			if (itemPlayer != null && string.Equals(itemPlayer.GetCurrentState(), "[Init][Finish]"))
			{
				return true;
			}
		}
		return AOIDist3D <= m_StartUpdateDist;
	}

	public void ConvertCollidersLayer()
	{
		if (worldData.worldType == EWorldObjectType.HomeTerrain || worldData.worldType == EWorldObjectType.CollisionAirWall || worldData.worldType == EWorldObjectType.CommonAirWall || worldData.worldType == EWorldObjectType.VehicleItem || worldData.worldType == EWorldObjectType.MoveVehicleItem || worldData.worldType == EWorldObjectType.BounceItem || !(model is ICollider collider))
		{
			return;
		}
		List<Collider> list = new List<Collider>();
		collider.GetAllColliders(list);
		foreach (Collider item in list)
		{
			if (!ConvertColliderExceptLayers.Contains(item.gameObject.layer))
			{
				item.gameObject.layer = 9;
			}
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		CheckChestSpawnOverlap();
		if (m_Fading && m_FadeClip != null)
		{
			float num = Mathf.Max(Time.deltaTime, 0.016f);
			m_FadeTime += num;
			m_FadeClip.OnUpdate(num);
			if (m_FadeTime >= m_FadeDuration)
			{
				ForceFadeEnd();
			}
		}
		if (IsValid() && m_IsStartUpdate)
		{
			m_OnUpdateEveryFrame?.Invoke(deltaTimeFrame);
		}
	}

	public override void OnUpdateFrame(EntityManager.FrameUpdateData frameUpdateData)
	{
		base.OnUpdateFrame(frameUpdateData);
		if (m_IsStartUpdate && m_OnUpdateFrame != null && IsValid())
		{
			m_OnUpdateFrame(deltaTimeFrame);
		}
	}

	public override void SetObjActive(bool active, EntityVisibleData.EEntityVisibleSourceType sourceType, EEffectHiddenType hiddenType = EEffectHiddenType.BackGround, int priority = 0, int operaCount = 1)
	{
		base.SetObjActive(active, sourceType, hiddenType, priority, operaCount);
		if (m_OnActiveObj != null)
		{
			m_OnActiveObj(active, arg2: false);
		}
		if (active)
		{
			CheckChestSpawnOverlap();
		}
	}

	public override void Transmit(ETransmitType type, ITransmitArgs args)
	{
		base.Transmit(type, args);
		switch (type)
		{
		case ETransmitType.SetWorldAIBevTree:
		{
			if (m_IsAddWorldAISystem)
			{
				break;
			}
			CommonArgs obj = args as CommonArgs;
			obj.TryGetValue<int>("BevTreeId", out var bevTreeId);
			obj.TryGetValue<int>("BlueprintId", out var blueprintId);
			UniTask.Void(async () =>
			{
				m_IsAddWorldAISystem = true;
				await AddSystem(ClassManager.Get<WorldAISystem>());
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				if (bevTreeId > 0)
				{
					commonArgs.SetValue("BevTreeId", bevTreeId);
				}
				if (blueprintId > 0)
				{
					commonArgs.SetValue("BlueprintId", blueprintId);
				}
				Transmit(ETransmitType.SetWorldAIBevTree, commonArgs);
				commonArgs.Free();
			});
			break;
		}
		case ETransmitType.GraduallyFade:
			if (args is GraduallyFadeArgs fadeArgs)
			{
				StartGraduallyFade(fadeArgs);
			}
			break;
		}
	}

	private void StartGraduallyFade(GraduallyFadeArgs fadeArgs)
	{
		bool visible = fadeArgs.visible;
		float duration = fadeArgs.duration;
		m_FadeClip = transform?.gameObject?.GetComponent<FadeClipComponent>();
		if (m_FadeClip == null && transform?.gameObject != null)
		{
			m_FadeClip = transform.gameObject.AddComponent<FadeClipComponent>();
		}
		if (!(m_FadeClip == null) && model != null)
		{
			m_FadeDuration = Mathf.Max(0f, duration);
			m_FadeTime = 0f;
			m_FadeMode = (visible ? EFadeMode.FadeIn : EFadeMode.FadeOut);
			m_Fading = true;
			m_FadeClip.InitFadeComponent(null, m_FadeDuration, model);
			m_FadeClip.StartFade(m_FadeMode, m_FadeDuration);
			if (m_FadeDuration <= 0f)
			{
				ForceFadeEnd();
			}
		}
	}

	private void ForceFadeEnd()
	{
		if (m_Fading)
		{
			m_FadeClip?.ForceFade();
			m_Fading = false;
			m_FadeTime = 0f;
			m_FadeDuration = 0f;
			m_FadeMode = EFadeMode.None;
		}
	}
}
