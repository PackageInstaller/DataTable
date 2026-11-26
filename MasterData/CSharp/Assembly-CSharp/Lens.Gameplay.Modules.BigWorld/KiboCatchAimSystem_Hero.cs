using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using MagicaCloth2;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiboCatchAimSystem_Hero : BaseManualUpdateSystem, ITransmit, IBorn, IDead
{
	private struct KiboCatchHandIkPose
	{
		public const float LerpSharpness = 10f;

		public const float IntentIdleSqr = 0.0001f;

		private Vector3 m_moveOffset;

		private Vector3 m_idleOffset;

		private Vector3 m_current;

		private bool m_active;

		public bool isActive => m_active;

		public Vector3 currentOffset => m_current;

		public void Begin(CharacterControlProperty property)
		{
			m_moveOffset = property.kiboCatchHandTargetOffset;
			m_idleOffset = property.kiboCatchIdleHandTargetOffset;
			m_current = Select(property.GetMovementDirection());
			m_active = true;
		}

		public Vector3 Tick(float deltaTime, Vector3 movementDirection)
		{
			if (!m_active)
			{
				return m_current;
			}
			float t = 1f - Mathf.Exp(-10f * Mathf.Max(0f, deltaTime));
			m_current = Vector3.Lerp(m_current, Select(movementDirection), t);
			return m_current;
		}

		public void End()
		{
			m_active = false;
		}

		private Vector3 Select(Vector3 movementDirection)
		{
			if (!(movementDirection.sqrMagnitude <= 0.0001f))
			{
				return m_moveOffset;
			}
			return m_idleOffset;
		}
	}

	private KiboCatchCameraTacticsManager m_kiboCatchCameraTactics;

	private float time;

	private float aimTime;

	private bool m_hasShootBullet;

	private EntityHandle m_entity;

	private KiboCatchProperty.KiboCatchStatus m_kiboCatchStatus;

	private Transform m_rightHandWeapon;

	private MagicaCloth m_breastMagicaCloth;

	private List<(MagicaCloth cloth, float originWeight)> m_clothInfoList = new List<(MagicaCloth, float)>();

	private KiboCatchHandIkPose m_handIkPose;

	public override bool staticLateUpdateCondition => true;

	private AliveEntity m_aliveEntity => m_entity?.GetEntity<AliveEntity>();

	public override bool isUpdateFrameAble => true;

	public override string className { get; set; } = "KiboCatchAimSystem";

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		IModel model = m_entity.GetEntity<AliveEntity>().model;
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.NoAim;
		m_rightHandWeapon = model.GetTransform("RightHandWeapon", isDefault: false);
		m_entity.GetData<AliveData>().kiboCatchProperty.SetCatchCardCenter(model.GetTransform("CatchCardCenter"));
		MagicaCloth[] componentsInChildren = m_aliveEntity.model.transform.gameObject.GetComponentsInChildren<MagicaCloth>();
		m_clothInfoList.Clear();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].magicClothType == MagicaCloth.EMagicClothType.Breast)
			{
				m_breastMagicaCloth = componentsInChildren[i];
			}
			else if (componentsInChildren[i].magicClothType == MagicaCloth.EMagicClothType.Cloth)
			{
				m_clothInfoList.Add((componentsInChildren[i], componentsInChildren[i].SerializeData.blendWeight));
			}
		}
	}

	private void UpdateClothWeight(float weight)
	{
		foreach (var clothInfo in m_clothInfoList)
		{
			clothInfo.cloth.SerializeData.blendWeight = weight;
			clothInfo.cloth.SetParameterChange();
		}
	}

	private void ResetClothWeight()
	{
		foreach (var clothInfo in m_clothInfoList)
		{
			clothInfo.cloth.SerializeData.blendWeight = clothInfo.originWeight;
			clothInfo.cloth.SetParameterChange();
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (m_kiboCatchStatus == KiboCatchProperty.KiboCatchStatus.Shoot)
		{
			UpdateShoot(deltaTime);
		}
		else if (m_kiboCatchStatus == KiboCatchProperty.KiboCatchStatus.Aim)
		{
			UpdateAim(deltaTime);
		}
		if ((m_kiboCatchStatus == KiboCatchProperty.KiboCatchStatus.Aim || m_kiboCatchStatus == KiboCatchProperty.KiboCatchStatus.Shoot) && m_kiboCatchCameraTactics != null && m_handIkPose.isActive)
		{
			CharacterControlProperty characterControlProperty = m_entity.GetEntity<AliveEntity>().data.characterControlProperty;
			m_handIkPose.Tick(deltaTime, characterControlProperty.GetMovementDirection());
			m_kiboCatchCameraTactics.SetHandTargetOffset(m_handIkPose.currentOffset);
		}
	}

	public override void OnLateUpdate()
	{
		if (m_kiboCatchStatus == KiboCatchProperty.KiboCatchStatus.Shoot)
		{
			UpdateCardCenter();
		}
		else if (m_kiboCatchStatus == KiboCatchProperty.KiboCatchStatus.Aim)
		{
			UpdateCardCenter();
		}
	}

	private void UpdateCardCenter()
	{
		if (m_entity.GetEntity<HeroEntity>().data.kiboCatchProperty.GetCardEnable())
		{
			Vector3 targetPosition = m_rightHandWeapon.position + m_entity.entity.data.transform.GetRawTransform().rotation * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.kiboCatchCardOffset;
			m_entity.GetEntity<HeroEntity>().data.kiboCatchProperty.SetCardPosition(targetPosition, BattleConfigManager.Data.kiboCatchCardFollowSpeed, useLerp: true);
		}
	}

	private void UpdateShoot(float deltaTime)
	{
		time += deltaTime;
		float shootDuration = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetShootDuration();
		UpdateShootBullet(shootDuration);
		UpdateBreastShake();
		if (time >= shootDuration)
		{
			ShootOver();
		}
	}

	private void UpdateShootBullet(float shootDuration)
	{
		KiboCatchProperty kiboCatchProperty = m_entity.GetEntity<HeroEntity>().data.kiboCatchProperty;
		CharacterControlProperty characterControlProperty = m_entity.GetEntity<HeroEntity>().data.characterControlProperty;
		float num = Mathf.Max(0f, characterControlProperty.kiboCatchBulletShootTime);
		if (m_hasShootBullet)
		{
			return;
		}
		if (time >= num || time >= shootDuration)
		{
			if (kiboCatchProperty.GetCardEnable())
			{
				kiboCatchProperty.SetCardEnable(enable: false);
			}
			Vector3 forward = CameraManager.mainCamera.transform.forward;
			Vector3 visualPos = m_rightHandWeapon.position + m_entity.entity.data.transform.rotation * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.kiboCatchCardOffset;
			EntityManager.CreateCatchBullet(kiboCatchProperty.cardType, m_entity, Quaternion.LookRotation(forward), CameraManager.mainCamera.transform.position + Quaternion.LookRotation(forward) * characterControlProperty.kiboCatchCardBulletOffset, CameraManager.mainCamera.transform.forward, visualPos);
			m_hasShootBullet = true;
		}
		else if (!kiboCatchProperty.GetCardEnable())
		{
			m_entity.GetEntity<HeroEntity>().data.kiboCatchProperty.SetCardEnable(enable: true);
			Vector3 targetPosition = m_rightHandWeapon.position + m_entity.entity.data.transform.GetRawTransform().rotation * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.kiboCatchCardOffset;
			m_entity.GetEntity<HeroEntity>().data.kiboCatchProperty.SetCardPosition(targetPosition, 0f, useLerp: false);
		}
	}

	private void UpdateBreastShake()
	{
		CharacterControlProperty characterControlProperty = m_entity.GetEntity<HeroEntity>().data.characterControlProperty;
		AnimationCurve kiboCatchBreastShakeCurve = characterControlProperty.kiboCatchBreastShakeCurve;
		Keyframe[] array = kiboCatchBreastShakeCurve?.keys;
		if (!characterControlProperty.kiboCatchUseBreastShake || array == null || array.Length == 0)
		{
			return;
		}
		float num = array[0].time;
		float num2 = array[^1].time;
		if (!(time < num) && !(time > num2))
		{
			float num3 = kiboCatchBreastShakeCurve.Evaluate(time) * characterControlProperty.kiboCatchBreastShakeForceScale;
			Vector3 normalized = characterControlProperty.kiboCatchBreastShakeAxis.normalized;
			Vector3 forceDirection = m_entity.entity.data.transform.rotation * ((num3 >= 0f) ? normalized : (-normalized));
			ClothForceMode fmode = ClothForceMode.VelocityChange;
			if (m_breastMagicaCloth != null)
			{
				m_breastMagicaCloth.AddForce(forceDirection, Mathf.Abs(num3), fmode);
			}
		}
	}

	private void UpdateAim(float deltaTime)
	{
		if (m_entity.GetEntity<AliveEntity>().state.IsKiboCatchAim())
		{
			KiboCatchProperty kiboCatchProperty = m_entity.GetEntity<HeroEntity>().data.kiboCatchProperty;
			aimTime += deltaTime;
			if (aimTime > 0.2f && !kiboCatchProperty.GetCardEnable())
			{
				m_entity.GetEntity<HeroEntity>().data.kiboCatchProperty.SetCardEnable(enable: true);
				Vector3 targetPosition = m_rightHandWeapon.position + m_entity.entity.data.transform.GetRawTransform().rotation * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.kiboCatchCardOffset;
				m_entity.GetEntity<HeroEntity>().data.kiboCatchProperty.SetCardPosition(targetPosition, 0f, useLerp: false);
			}
		}
	}

	private void AimStart(RealTimeStartCatchArgs args)
	{
		if (m_kiboCatchCameraTactics == null)
		{
			m_kiboCatchCameraTactics = CameraManager.CreateTactics<KiboCatchCameraTacticsManager>(ECameraType.KiboCatch);
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 zero = Vector3.zero;
		zero.y = entity.data.characterControlProperty.kiboCatchCameraOffsetHeight;
		m_kiboCatchCameraTactics.SetCameraDefaultOffset(zero, isApply: true);
		m_kiboCatchCameraTactics.SetCameraScreenOffset(entity.data.characterControlProperty.kiboCatchScreenOffset);
		m_kiboCatchCameraTactics.SetCameraDis(entity.data.characterControlProperty.kiboCatchCameraDistance);
		m_kiboCatchCameraTactics.SetEnabled(isEnable: true);
		m_handIkPose.Begin(entity.data.characterControlProperty);
		using KiboCatchAimIKTransmitArgs kiboCatchAimIKTransmitArgs = ClassManager.Get<KiboCatchAimIKTransmitArgs>();
		kiboCatchAimIKTransmitArgs.shootHandType = NormalIKSystem.ShootHandType.RightHandShooting;
		kiboCatchAimIKTransmitArgs.handTargetOffset = m_handIkPose.currentOffset;
		m_entity.entity.Transmit(ETransmitType.KiboCatchAimIKStart, kiboCatchAimIKTransmitArgs);
		m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.IsKiboCatchAim, v: true);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.IsKiboCatchAim, value: true);
		m_entity.GetEntity<HeroEntity>().data.kiboCatchProperty.SetCardType(args.ballType);
		aimTime = 0f;
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.Aim;
		m_entity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetKiboCatchStatus(m_kiboCatchStatus);
	}

	private void ChangeCard(RealTimeCatchCardChangedArgs args)
	{
		m_entity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetCardType(args.ballType);
	}

	private void AimOver()
	{
		m_handIkPose.End();
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.NoAim;
		m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.IsKiboCatchAim, v: false);
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.IsKiboCatchAim, value: false);
		m_entity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetKiboCatchStatus(m_kiboCatchStatus);
		m_entity.GetEntity<HeroEntity>().data.kiboCatchProperty.ClearCard();
		if (m_kiboCatchCameraTactics != null)
		{
			m_kiboCatchCameraTactics.SetEnabled(isEnable: false);
			m_kiboCatchCameraTactics = null;
		}
		m_entity.entity.Transmit(ETransmitType.KiboCatchAimIKOver, null);
	}

	private void ShootStart()
	{
		if (!m_entity.GetEntity<AliveEntity>().state.IsKiboCatchAim() || m_kiboCatchStatus == KiboCatchProperty.KiboCatchStatus.Shoot)
		{
			return;
		}
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.Shoot;
		m_entity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetKiboCatchStatus(m_kiboCatchStatus);
		time = 0f;
		m_hasShootBullet = false;
		m_entity.entity.Transmit(ETransmitType.KiboCatchShootIKStart, null);
		using ArmIKLockClothWeightTransmitArgs armIKLockClothWeightTransmitArgs = ClassManager.Get<ArmIKLockClothWeightTransmitArgs>();
		armIKLockClothWeightTransmitArgs.leftWeight = 0f;
		armIKLockClothWeightTransmitArgs.rightWeight = 1f;
		m_entity.entity.Transmit(ETransmitType.SetArmIKLockClothWeight, armIKLockClothWeightTransmitArgs);
	}

	private void ShootOver()
	{
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.Aim;
		m_entity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetKiboCatchStatus(m_kiboCatchStatus);
		aimTime = 0f;
		m_entity.entity.Transmit(ETransmitType.KiboCatchShootIKOver, null);
		using ArmIKLockClothWeightTransmitArgs armIKLockClothWeightTransmitArgs = ClassManager.Get<ArmIKLockClothWeightTransmitArgs>();
		armIKLockClothWeightTransmitArgs.leftWeight = 0f;
		armIKLockClothWeightTransmitArgs.rightWeight = 0f;
		m_entity.entity.Transmit(ETransmitType.SetArmIKLockClothWeight, armIKLockClothWeightTransmitArgs);
	}

	public override bool CheckDirty()
	{
		return true;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (EntityManager.IsControlEntity(m_entity.entity.data.entityId))
		{
			switch (type)
			{
			case ETransmitType.KiboCatchAimStart:
				AimStart(args as RealTimeStartCatchArgs);
				break;
			case ETransmitType.KiboCatchShoot:
				ShootStart();
				break;
			case ETransmitType.KiboCatchAimStop:
				AimOver();
				break;
			case ETransmitType.RealTimeCatchCardChanged:
				ChangeCard(args as RealTimeCatchCardChangedArgs);
				break;
			}
		}
	}

	public void OnBorn()
	{
	}

	public void OnDead()
	{
	}

	public override void OnReset()
	{
		m_handIkPose.End();
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.NoAim;
		m_hasShootBullet = false;
		m_breastMagicaCloth = null;
		m_rightHandWeapon = null;
		time = 0f;
		aimTime = 0f;
		m_entity = null;
		if (m_kiboCatchCameraTactics != null)
		{
			m_kiboCatchCameraTactics.SetEnabled(isEnable: false);
			m_kiboCatchCameraTactics = null;
		}
		m_clothInfoList.Clear();
		base.OnReset();
	}
}
