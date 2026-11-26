using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class CutStoneState : BaseState
{
	private int m_weaponId;

	private int m_stoneId;

	private ECollectType m_collectType;

	private bool m_slidingMove;

	private Vector3 m_destination;

	private float speed;

	private Transform m_Spine;

	private readonly List<Transform> m_spineDirectChildren = new List<Transform>();

	private float m_angle;

	private bool m_isArrived;

	private bool isSetIk;

	private EntityHandle m_stoneEntity;

	private bool isLockAnimator;

	private float m_deltaTime;

	private float m_loopDuration;

	private float startTime;

	private float hitTime;

	private float loopTime;

	private float ikUpRate;

	private float ikDownRate;

	private float lockTime;

	private bool m_isHit;

	private float shouldShowWeaponTime = 0.33f;

	private bool m_shouldShowWeapon;

	private bool m_inState;

	private float m_enterDuration;

	private bool m_collectionComplete;

	private bool m_isEnding;

	private float m_endAnimDuration;

	private float m_weaponRecallTime;

	private bool m_weaponRecalled;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		if (entity != null && entity.IsValid())
		{
			AliveEntity entity2 = entity.GetEntity<AliveEntity>();
			if (entity2?.model != null)
			{
				m_Spine = entity2.model.GetTransform("Spine");
				CollectSpineDirectChildren();
			}
		}
	}

	public override void OnUpdate()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		m_deltaTime += blackBoard.deltaTime;
		if (m_isEnding)
		{
			if (entity.data.isMainControl && entity.data.characterControlProperty.GetMovementDirection() != Vector3.zero)
			{
				m_isEnding = false;
				TransitionToMovementState(entity);
				return;
			}
			if (!m_weaponRecalled && m_endAnimDuration <= m_weaponRecallTime)
			{
				m_weaponRecalled = true;
				RecallWeaponWithDissolve(entity);
			}
			m_endAnimDuration -= blackBoard.deltaTime;
			if (m_endAnimDuration <= 0f)
			{
				m_isEnding = false;
				entity.data.animator.CrossFadeInFixedTime("Idle", 0.25f);
				entity.state.ChangeState(EFsmStateType.Idle);
			}
			return;
		}
		if (m_collectionComplete)
		{
			m_collectionComplete = false;
			m_isEnding = true;
			UnLockAnimator();
			string stateName = ((m_collectType == ECollectType.CutStone) ? "Strike_End" : "Slash_End");
			entity.CrossFadeInFixedTime(stateName, 0.25f);
			m_endAnimDuration = entity.data.animator.GetStateLength(stateName) ?? 1f;
			m_weaponRecallTime = m_endAnimDuration - GetWeaponDissolveTime();
			return;
		}
		if (m_deltaTime >= lockTime)
		{
			UnLockAnimator();
			if (entity.data.isMainControl && entity.data.characterControlProperty.GetMovementDirection() != Vector3.zero)
			{
				TransitionToMovementState(entity);
				return;
			}
		}
		if (!m_shouldShowWeapon && m_deltaTime >= shouldShowWeaponTime)
		{
			m_shouldShowWeapon = true;
			ApplyWeaponVisibility(entity, show: true);
		}
		if (!(m_deltaTime >= startTime))
		{
			return;
		}
		m_isArrived = true;
		if (!isSetIk)
		{
			isSetIk = true;
			GetModifyAngle();
			entity.data.AddFreshBonesCallBack(OnFreshBonesCallBack);
		}
		if (!m_isHit && hitTime <= m_loopDuration)
		{
			m_isHit = true;
			if (entity.data.collectProperty.collectEntityId > 0)
			{
				EntityHandle entityHandle = EntityManager.GetEntity(entity.data.collectProperty.collectEntityId);
				if (entityHandle == null && m_stoneEntity != null && m_stoneEntity.IsValid())
				{
					entityHandle = m_stoneEntity;
				}
				if (entityHandle != null)
				{
					EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HitStone, VarList.Get() < entity.data.collectProperty.haveHitPoint < entity.data.collectProperty.hitPoint < entity.data.isMainControl < entity.data.collectProperty.targetGuid);
				}
			}
		}
		m_loopDuration += blackBoard.deltaTime;
		if (m_loopDuration >= loopTime)
		{
			m_loopDuration -= loopTime;
			m_isHit = false;
		}
	}

	private EntityHandle ResolveStoneEntityByGuid(int guid)
	{
		if (guid == 0)
		{
			return null;
		}
		return (AzurWorld.WorldMapMgr.GetWorldMapUnit(guid) as BreakableItem)?.GetBreakItemEntityHandle();
	}

	private float GetWeaponDissolveTime()
	{
		HeroData heroData = m_entity.GetEntity<AliveEntity>().data as HeroData;
		List<float> list = ((m_collectType == ECollectType.CutStone) ? heroData.heroConfig.GetCutStoneParam() : heroData.heroConfig.GetCutTreeParam());
		if (list.Count <= 6)
		{
			return 1f;
		}
		return list.get_Item(6) / 60f;
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Enter(IFsmArgs args)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		speed = 0.2f;
		m_weaponId = entity.data.collectProperty.weaponId;
		m_stoneId = entity.data.collectProperty.collectEntityId;
		m_collectType = entity.data.collectProperty.collectType;
		m_slidingMove = entity.data.collectProperty.slidingMove;
		m_destination = entity.data.collectProperty.destination;
		m_stoneEntity = EntityManager.GetEntity(m_stoneId);
		if (!entity.data.isMainControl)
		{
			EntityHandle entityHandle = ResolveStoneEntityByGuid(entity.data.collectProperty?.targetGuid ?? 0);
			if (entityHandle != null && entityHandle.IsValid())
			{
				m_stoneEntity = entityHandle;
			}
		}
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.StartCutStone);
		HeroData heroData = entity.data as HeroData;
		List<float> list = ((m_collectType == ECollectType.CutStone) ? heroData.heroConfig.GetCutStoneParam() : heroData.heroConfig.GetCutTreeParam());
		startTime = list.get_Item(0) / 60f;
		hitTime = list.get_Item(1) / 60f;
		loopTime = list.get_Item(2) / 60f;
		ikUpRate = list.get_Item(3);
		ikDownRate = list.get_Item(4);
		shouldShowWeaponTime = ((list.Count > 5) ? (list.get_Item(5) / 60f) : shouldShowWeaponTime);
		string stateName = GetCollectAnimBaseName() + "_Start";
		lockTime = entity.data.animator.GetStateLength(stateName).Value * 0.75f;
		base.Enter(args);
	}

	public override void Leave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		m_inState = false;
		ResetEndingState();
		UnLockAnimator();
		entity.data.RemoveFreshBonesCallBack(OnFreshBonesCallBack);
		entity.handler.hitCollectionStepChangeHandler.Remove(OnHitCollectionStepChange);
		entity.handler.collectionCompleteHandler.Remove(OnCollectionComplete);
		blackBoard.pose = EFsmPoseType.Default;
		using WeaponAdditionTransmitArgs weaponAdditionTransmitArgs = ClassManager.Get<WeaponAdditionTransmitArgs>();
		weaponAdditionTransmitArgs.weaponId = m_weaponId;
		weaponAdditionTransmitArgs.add = false;
		weaponAdditionTransmitArgs.callback = null;
		entity?.Transmit(ETransmitType.AddWeapon, weaponAdditionTransmitArgs);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.CollectionBreak);
		m_stoneEntity = null;
		base.Leave(toStateId);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_inState = false;
		ResetEndingState();
		UnLockAnimator();
		m_Spine = null;
		m_spineDirectChildren.Clear();
		if (!m_entity.IsValid() && m_entity.entity is HeroEntity heroEntity && !heroEntity.data.isPhotoHero)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.CollectionBreak);
		}
		m_stoneEntity = null;
	}

	public void LockAnimator()
	{
		if (!isLockAnimator)
		{
			isLockAnimator = true;
			m_entity.GetEntity<AliveEntity>().data.animator.lockState = true;
		}
	}

	public void UnLockAnimator()
	{
		if (isLockAnimator)
		{
			isLockAnimator = false;
			m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
		}
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		isSetIk = false;
		m_deltaTime = 0f;
		m_loopDuration = 0f;
		m_isHit = false;
		m_isArrived = false;
		m_shouldShowWeapon = false;
		m_inState = true;
		ResetEndingState();
		isLockAnimator = false;
		m_enterDuration = TDGameTable.GetData("COLLECTION_INTERACT_TIME").intVal;
		entity.CrossFadeInFixedTime(GetCollectAnimBaseName() + "_Start", 0.15f);
		LockAnimator();
		using WeaponAdditionTransmitArgs weaponAdditionTransmitArgs = ClassManager.Get<WeaponAdditionTransmitArgs>();
		weaponAdditionTransmitArgs.weaponId = m_weaponId;
		weaponAdditionTransmitArgs.add = true;
		weaponAdditionTransmitArgs.callback = OnAddWeaponCallback;
		entity?.Transmit(ETransmitType.AddWeapon, weaponAdditionTransmitArgs);
		ApplyWeaponVisibility(entity, show: false);
		entity.handler.hitCollectionStepChangeHandler.Add(OnHitCollectionStepChange);
		entity.handler.collectionCompleteHandler.Add(OnCollectionComplete);
	}

	private void RecallWeaponWithDissolve(AliveEntity aliveEntity)
	{
		if (aliveEntity == null)
		{
			return;
		}
		using WeaponActiveTransmitArgs weaponActiveTransmitArgs = ClassManager.Get<WeaponActiveTransmitArgs>();
		weaponActiveTransmitArgs.show = false;
		weaponActiveTransmitArgs.weaponId = m_weaponId;
		weaponActiveTransmitArgs.hideEffect = false;
		aliveEntity.Transmit(ETransmitType.ChangeWeaponActive, weaponActiveTransmitArgs);
	}

	private void ApplyWeaponVisibility(AliveEntity aliveEntity, bool show)
	{
		if (aliveEntity == null)
		{
			return;
		}
		using WeaponActiveTransmitArgs weaponActiveTransmitArgs = ClassManager.Get<WeaponActiveTransmitArgs>();
		weaponActiveTransmitArgs.show = show;
		weaponActiveTransmitArgs.weaponId = m_weaponId;
		aliveEntity.Transmit(ETransmitType.ChangeWeaponActive, weaponActiveTransmitArgs);
	}

	private void OnAddWeaponCallback(ModelControl _)
	{
		if (m_inState)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			ApplyWeaponVisibility(entity, m_shouldShowWeapon);
		}
	}

	private void OnHitCollectionStepChange()
	{
		GetModifyAngle();
	}

	private void OnCollectionComplete()
	{
		m_collectionComplete = true;
	}

	private void ResetEndingState()
	{
		m_collectionComplete = false;
		m_isEnding = false;
		m_endAnimDuration = 0f;
		m_weaponRecallTime = 0f;
		m_weaponRecalled = false;
	}

	private string GetCollectAnimBaseName()
	{
		if (m_collectType != ECollectType.CutStone)
		{
			return "Slash";
		}
		return "Strike";
	}

	private void TransitionToMovementState(AliveEntity aliveEntity)
	{
		aliveEntity.data.animator.CrossFadeInFixedTime(aliveEntity.data.onWalk ? "Walk" : "Run", 0.1f);
		aliveEntity.state.ChangeState(EFsmStateType.Run);
	}

	protected override void UpdateRotation()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (m_stoneEntity != null && m_stoneEntity.entity != null && m_stoneEntity.entity.transform != null && entity != null && entity.transform != null)
		{
			Vector3 zero = Vector3.zero;
			zero = ((!entity.data.collectProperty.haveHitPoint) ? (m_stoneEntity.entity.transform.position - entity.transform.position).normalized : (entity.data.collectProperty.hitPoint - entity.transform.position).normalized);
			zero.y = 0f;
			float num = Mathf.Abs(entity.data.characterControlProperty.lowSpeedRotationRate + (entity.data.characterControlProperty.rotationRate - entity.data.characterControlProperty.lowSpeedRotationRate) * blackBoard.fastRunSpeedRate);
			entity.characterMovement.RotateTowardsOrientToMovement((entity.data.characterControlProperty.rotationRate >= 0f) ? zero : (-zero), num * 0.5f * blackBoard.deltaTime);
		}
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!m_isArrived)
		{
			Vector3 vector = (m_destination - entity.transform.position).normalized * speed;
			float sqrMagnitude = (entity.transform.position - m_destination).toXZ().sqrMagnitude;
			if (sqrMagnitude <= vector.sqrMagnitude || sqrMagnitude <= 0.225f)
			{
				m_isArrived = true;
				entity.Translate((m_destination - entity.transform.position) / TimeManager.fixedDeltaTime, TimeManager.fixedDeltaTime, accumulatedVelocity: false);
				entity.characterMovement.velocity = Vector3.zero;
			}
			else
			{
				entity.Translate(vector / TimeManager.fixedDeltaTime, TimeManager.fixedDeltaTime, accumulatedVelocity: false);
			}
		}
	}

	private void GetModifyAngle()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (!entity.data.collectProperty.haveHitPoint)
		{
			m_angle = 0f;
			return;
		}
		Vector3 forward = entity.transform.forward;
		Vector3 vector = entity.transform.InverseTransformDirection(forward);
		Vector3 vector2 = new Vector3(0f, vector.y, vector.z);
		Vector3 vector3 = entity.data.collectProperty.hitPoint - (entity.model as ModelControl).triggerCallbacks.get_Item(0).collider.bounds.center;
		Vector3 vector4 = entity.transform.InverseTransformDirection(vector3.normalized);
		Vector3 vector5 = new Vector3(0f, vector4.y, vector4.z);
		m_angle = Vector3.Angle(vector2, vector5);
		_ = m_angle;
		_ = 45f;
		m_angle = Mathf.Min(m_angle, 45f);
		if (Vector3.Cross(vector2, vector5).x < 0f)
		{
			m_angle *= ikUpRate;
		}
		else
		{
			m_angle *= ikDownRate;
		}
	}

	private void CollectSpineDirectChildren()
	{
		m_spineDirectChildren.Clear();
		if (m_Spine == null)
		{
			return;
		}
		for (int i = 0; i < m_Spine.childCount; i++)
		{
			Transform child = m_Spine.GetChild(i);
			if (child.name.Contains("Cloth"))
			{
				m_spineDirectChildren.Add(child);
			}
		}
	}

	private void OnFreshBonesCallBack()
	{
		if (m_Spine == null)
		{
			return;
		}
		Quaternion quaternion = Quaternion.Euler(0f, 0f, m_angle);
		m_Spine.localRotation *= quaternion;
		if (m_spineDirectChildren.Count == 0)
		{
			return;
		}
		Quaternion quaternion2 = Quaternion.Inverse(quaternion);
		for (int i = 0; i < m_spineDirectChildren.Count; i++)
		{
			Transform transform = m_spineDirectChildren.get_Item(i);
			if (transform != null)
			{
				transform.localRotation = quaternion2 * transform.localRotation;
			}
		}
	}
}
