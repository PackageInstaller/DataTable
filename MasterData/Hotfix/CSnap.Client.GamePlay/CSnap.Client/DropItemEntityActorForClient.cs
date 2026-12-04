using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using GamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class DropItemEntityActorForClient : TPSBaseEntityActorClient
{
	private static readonly Dictionary<int, int> Grade2VfxDic = new Dictionary<int, int>
	{
		[1] = 200025,
		[2] = 200025,
		[3] = 200026,
		[4] = 200027
	};

	private DropItemNetDataComponent _netData;

	private TransformPositionComponent _transformPosition;

	private VFXBase _popBase;

	private VFXBase _vfxBase;

	private World m_World;

	private bool isDropItemUIClose;

	private Vector3 dropStartPoint;

	private Vector3 dropGroundPoint;

	private Vector3 dropDirect;

	private float dropLength;

	private Parabola3D _parabola3D;

	private DropItemConfig dropItemConfig;

	private bool usePopEffect;

	public float moveDuration = 0.2f;

	public float controlPointDistance = 2f;

	public AnimationCurve easeCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	private Vector3 startPosition;

	private Vector3 controlPoint1;

	private Vector3 controlPoint2;

	private float elapsedTime;

	private bool bHasFollowEntity;

	private uint targetEntityID;

	private bool bDropIsGround;

	private float bDropGroundTime = 0.5f;

	protected override void OnInit(World world, Entity ownerEntity)
	{
		base.OnInit(world, ownerEntity);
		BeReset();
		m_World = world;
		InitializeComponents(ownerEntity);
		SetupDropItemConfig();
		HandleVisibility();
		BroadcastDropItemSpawn();
	}

	private void BeReset()
	{
		isDropItemUIClose = false;
		_parabola3D = null;
		elapsedTime = 0f;
		bHasFollowEntity = false;
		bDropIsGround = false;
		startPosition = Vector3.zero;
		controlPoint1 = Vector3.zero;
		controlPoint2 = Vector3.zero;
		targetEntityID = 0u;
	}

	protected override void OnShutdown()
	{
		if (LevelUtils.ChecKWorldValid(m_World))
		{
			HandleShutdownVisibility();
			BroadcastDropItemDespawn();
		}
		base.OnShutdown();
	}

	private void InitializeComponents(Entity ownerEntity)
	{
		_netData = ownerEntity.GetComponent<DropItemNetDataComponent, Game>();
		_transformPosition = ownerEntity.GetComponent<TransformPositionComponent, Game>();
		transform.position = _transformPosition.LogicPosition.ToVector3();
	}

	private void SetupDropItemConfig()
	{
		dropItemConfig = m_World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbDropItemConfig.Get(_netData.DropItemId);
		_ = dropItemConfig;
	}

	private void HandleVisibility()
	{
		uint localPlayerEntityId = m_World.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId;
		if (_netData.VisibleEntityId == -1 || localPlayerEntityId == _netData.VisibleEntityId)
		{
			AddShowEventMovementController();
			AddShowEventHUDController();
			InitDropPopEffect();
			SetupBoundingSphere();
		}
	}

	private void HandleShutdownVisibility()
	{
		if (_netData.VisibleEntityId == -1 && m_World.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId != _netData.VisibleEntityId)
		{
			RemoveShowEventMovementController();
			RemoveShowEventHUDController();
			if (!isDropItemUIClose)
			{
				RemoveDropItem();
				isDropItemUIClose = false;
			}
		}
	}

	private void InitDropItemEffect()
	{
		if (dropItemConfig != null)
		{
			VFXBaseSpawnParam spawnParam = CreateVFXSpawnParam();
			long vfxIndex = VFXUtils.SpawnVFX(World, spawnParam);
			_vfxBase = VFXUtils.GetVFX(World, vfxIndex) as VFXBase;
		}
	}

	private VFXBaseSpawnParam CreateVFXSpawnParam()
	{
		return new VFXBaseSpawnParam
		{
			VFXTypeId = 0u,
			VFXIndexId = GetDropItemVFXIndexId(dropItemConfig),
			Position = OwnerEntity.GetComponent<TransformPositionComponent>().LogicPosition,
			Rotation = transform.rotation.eulerAngles.ToQuaternion(),
			Scale = new float3(1f, 1f, 1f),
			ReceiverEntityId = OwnerEntity.ID,
			SpawnerEntityId = OwnerEntity.ID,
			Parent = transform
		};
	}

	private int GetDropItemVFXIndexId(DropItemConfig dropItemConfig)
	{
		int value = dropItemConfig.EffectIndex;
		if (dropItemConfig.DropType == EDropItemTypeEnum.SpecialBD)
		{
			PassiveSkillGroup passiveSkillGroup = m_World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup.Get(_netData.ActualId);
			if (passiveSkillGroup != null && !Grade2VfxDic.TryGetValue(passiveSkillGroup.GradeLevel, out value))
			{
				value = dropItemConfig.EffectIndex;
			}
		}
		return value;
	}

	private void InitDropPopEffect()
	{
		SetupDropPositions();
		usePopEffect = dropItemConfig.PopEffectIndex != 0;
		if (!usePopEffect)
		{
			InitDropItemEffect();
		}
		else
		{
			CreatePopEffect();
		}
		bDropIsGround = false;
		bDropGroundTime = dropItemConfig.PickUpCD;
	}

	private void SetupDropPositions()
	{
		dropGroundPoint = OwnerEntity.GetComponent<TransformPositionComponent>().LogicPosition.ToVector3();
		dropStartPoint = _netData.StartPosition.ToVector3();
		dropDirect = dropGroundPoint - dropStartPoint;
		_parabola3D = new Parabola3D(dropStartPoint, dropGroundPoint, 0.3f);
		dropLength = Mathf.Sqrt(dropDirect.x * dropDirect.x + dropDirect.z * dropDirect.z);
	}

	private void CreatePopEffect()
	{
		VFXBaseSpawnParam spawnParam = new VFXBaseSpawnParam
		{
			VFXTypeId = 0u,
			VFXIndexId = GetDropItemPopVFXIndexId(),
			Position = _netData.StartPosition,
			Rotation = transform.rotation.eulerAngles.ToQuaternion(),
			Scale = new float3(1f, 1f, 1f),
			ReceiverEntityId = OwnerEntity.ID,
			SpawnerEntityId = OwnerEntity.ID,
			Parent = transform
		};
		long vfxIndex = VFXUtils.SpawnVFX(World, spawnParam);
		_popBase = VFXUtils.GetVFX(World, vfxIndex) as VFXBase;
	}

	private int GetDropItemPopVFXIndexId()
	{
		return 200027;
	}

	private void BroadcastDropItemSpawn()
	{
		(m_World?.GetService<IMessageSystem>("MessageService")).DoBroadCast(7200u, OwnerEntity.ID);
	}

	private void BroadcastDropItemDespawn()
	{
		m_World.GetService<IMessageSystem>("MessageService").DoBroadCast(7201u, OwnerEntity.ID);
	}

	private void AddShowEventHUDController()
	{
		OwnerEntity.GetComponent<DropItemShowDataComponent>().OnRep_ShowInHUDEntities.AddOnRepListener(OnShowInHUDEntitiesChange);
	}

	private void RemoveShowEventHUDController()
	{
		OwnerEntity.GetComponent<DropItemShowDataComponent>().OnRep_ShowInHUDEntities.RemoveOnRepListener(OnShowInHUDEntitiesChange);
	}

	private void OnShowInHUDEntitiesChange(VersionList<uint> oldValue, VersionList<uint> newValue)
	{
		uint localPlayerEntityId = m_World.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId;
		if (newValue.Contains(localPlayerEntityId))
		{
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("DropItemBtnHudPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("DropItemBtnHudPanelController");
			}
			DropItemShowDataComponent component = OwnerEntity.GetComponent<DropItemShowDataComponent>();
			if (component != null)
			{
				Signals.Get<DropItemFillAddSignal>().Dispatch(component.DropItemID, OwnerEntity.ID);
			}
		}
		else
		{
			isDropItemUIClose = true;
			RemoveDropItem();
		}
	}

	private void RemoveDropItem()
	{
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("DropItemBtnHudPanelController"))
		{
			DropItemShowDataComponent component = OwnerEntity.GetComponent<DropItemShowDataComponent>();
			if (component != null)
			{
				Signals.Get<DropItemFillRemoveSignal>().Dispatch(component.DropItemID, OwnerEntity.ID);
			}
		}
	}

	private void AddShowEventMovementController()
	{
		OwnerEntity.GetComponent<DropItemShowDataComponent>().OnRep_FollowEntityID.AddOnRepListener(OnFollowEntityChange);
	}

	private void RemoveShowEventMovementController()
	{
		OwnerEntity.GetComponent<DropItemShowDataComponent>().OnRep_FollowEntityID.RemoveOnRepListener(OnFollowEntityChange);
	}

	private void OnFollowEntityChange(uint oldValue, uint newValue)
	{
		if (_vfxBase != null)
		{
			CalCurrentTargetEntity();
			StartMoving();
			SetColliderEnable<CapsuleCollider>(enable: false);
			SetColliderEnable<BoxCollider>(enable: false);
		}
	}

	private void CalCurrentTargetEntity()
	{
		DropItemShowDataComponent component = OwnerEntity.GetComponent<DropItemShowDataComponent>();
		if (component == null)
		{
			return;
		}
		uint id = (targetEntityID = component.FollowEntityID);
		Entity entity = m_World.GetEntity(id);
		if (entity != null && PawnUtil.IsPlayer(entity))
		{
			uint? num = entity.GetComponent<PlayerCurrentRoleComponent>()?.CurrentRoleEntityId;
			if (num.HasValue)
			{
				targetEntityID = num.Value;
			}
		}
	}

	private void SetColliderEnable<T>(bool enable) where T : Collider
	{
		T[] componentsInChildren = _vfxBase.transform.GetComponentsInChildren<T>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = enable;
		}
	}

	public void StartMoving()
	{
		if (_vfxBase != null)
		{
			startPosition = _vfxBase.transform.position;
			elapsedTime = 0f;
			bHasFollowEntity = true;
			GetAbsordAnimTime();
			UpdateControlPoints();
		}
	}

	private void GetAbsordAnimTime()
	{
		Entity ownerEntity = OwnerEntity;
		int? num = ((ownerEntity == null) ? ((int?)null) : ownerEntity.GetComponent<DropItemNetDataComponent>()?.DropItemId);
		if (num.HasValue)
		{
			DropItemConfig dropItemConfig = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbDropItemConfig.Get(num.Value);
			moveDuration = ((dropItemConfig.AdsorbAnimTime == 0f) ? 0.2f : dropItemConfig.AdsorbAnimTime);
		}
	}

	private void UpdateControlPoints()
	{
		Entity entity = World.GetEntity(targetEntityID);
		Vector3? vector = ((entity == null) ? ((Vector3?)null) : entity.GetComponent<TransformPositionComponent>()?.LogicPosition.ToVector3());
		if (vector.HasValue)
		{
			Vector3 normalized = (vector.Value - startPosition).normalized;
			Vector3 normalized2 = Vector3.Cross(normalized, Vector3.up).normalized;
			controlPoint1 = startPosition + normalized * controlPointDistance + normalized2 * controlPointDistance * 0.5f;
			controlPoint2 = vector.Value - normalized * controlPointDistance + normalized2 * controlPointDistance * 0.5f;
		}
	}

	private Vector3 CalculateCubicBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
	{
		float num = 1f - t;
		float num2 = t * t;
		float num3 = num * num;
		float num4 = num3 * num;
		float num5 = num2 * t;
		return num4 * p0 + 3f * num3 * t * p1 + 3f * num * num2 * p2 + num5 * p3;
	}

	public override void MonoUpdate(float deltaTime)
	{
		base.Execute();
		VFXBase vFXBase = (usePopEffect ? _popBase : _vfxBase);
		if (vFXBase != null && !bDropIsGround)
		{
			elapsedTime += deltaTime;
			float x = elapsedTime * dropLength * 1.3f / bDropGroundTime;
			vFXBase.transform.position = _parabola3D.GetPoint(x).ToVector3();
			if (Vector3.Distance(dropGroundPoint, vFXBase.transform.position) <= 0.1f || elapsedTime > bDropGroundTime)
			{
				if (usePopEffect)
				{
					_popBase.gameObject.SetActive(value: false);
					VFXUtils.DeSpawnVFX(World, _popBase);
					_popBase = null;
					InitDropItemEffect();
				}
				bDropIsGround = true;
				elapsedTime = 0f;
			}
		}
		if (!(_vfxBase != null) || !bHasFollowEntity)
		{
			return;
		}
		elapsedTime += deltaTime;
		CalCurrentTargetEntity();
		Entity entity = World.GetEntity(targetEntityID);
		Vector3? vector = ((entity == null) ? ((Vector3?)null) : entity.GetComponent<TransformPositionComponent>()?.LogicPosition.ToVector3());
		if (vector.HasValue)
		{
			if (elapsedTime >= moveDuration)
			{
				_vfxBase.transform.position = vector.Value;
				bHasFollowEntity = false;
				return;
			}
			float t = easeCurve.Evaluate(elapsedTime / moveDuration);
			UpdateControlPoints();
			Vector3 position = CalculateCubicBezierPoint(t, startPosition, controlPoint1, controlPoint2, vector.Value);
			_vfxBase.transform.position = position;
			if (Vector3.Distance(vector.Value, _vfxBase.transform.position) <= 0.1f || elapsedTime >= moveDuration)
			{
				_vfxBase.gameObject.SetActive(value: false);
				VFXUtils.DeSpawnVFX(World, _vfxBase);
				_vfxBase = null;
			}
		}
		else
		{
			_vfxBase.transform.position = OwnerEntity.GetComponent<TransformPositionComponent>().LogicPosition.ToVector3();
		}
	}
}
