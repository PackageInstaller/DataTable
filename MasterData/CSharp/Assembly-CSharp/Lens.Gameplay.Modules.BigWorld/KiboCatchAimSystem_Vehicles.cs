using System.Collections.Generic;
using Azur.Gameplay.Graph.BevTree;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using MagicaCloth2;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiboCatchAimSystem_Vehicles : BaseManualUpdateSystem, ITransmit, IBorn, IDead
{
	public int m_overrideClothLayerIndex;

	public int m_overrideBaseLayerIndex;

	public int m_overrideBaseRuntimeLayerIndex;

	public float m_shootLAnimDuration;

	public float m_shootRAnimDuration;

	public float m_enterAimTime;

	public float m_enterAimDuration = 0.25f;

	private KiboCatchCameraTacticsManager m_kiboCatchCameraTactics;

	private float time;

	private float m_currentShootAnimDruation;

	private float aimTime;

	private bool m_hasShootBullet;

	private EntityHandle m_mountEntity;

	private EntityHandle m_riderEntity;

	private KiboCatchProperty.KiboCatchStatus m_kiboCatchStatus;

	private Transform m_HandWeapon;

	private Transform m_lookAtTarget;

	private Transform m_lookAtStandardTarget;

	private MagicaCloth m_breastMagicaCloth;

	private List<(MagicaCloth cloth, float originWeight)> m_clothInfoList = new List<(MagicaCloth, float)>();

	private string riderIdleStateName;

	private string riderShootLStateName;

	private string riderShootLAgainStateName;

	private string riderShootRStateName;

	private string riderShootRAgainStateName;

	private string m_HandWeaponName;

	private KiboCatchProperty.BulletFiringActionType m_bulletFiringActionType;

	public override bool staticLateUpdateCondition => true;

	private AliveEntity m_aliveEntity => m_mountEntity?.GetEntity<AliveEntity>();

	public override bool isUpdateFrameAble => true;

	public override string className { get; set; } = "KiboCatchAimSystem";

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_mountEntity = entity;
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.NoAim;
		TDVehicle data = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(m_mountEntity.entity.data.configId);
		m_bulletFiringActionType = (KiboCatchProperty.BulletFiringActionType)data.bulletFiringActionType;
		if (m_bulletFiringActionType == KiboCatchProperty.BulletFiringActionType.Left)
		{
			riderIdleStateName = data.riderStateNamePrefix + "_Idle";
			riderShootLStateName = data.riderStateNamePrefix + "_ShootL";
			riderShootLAgainStateName = data.riderStateNamePrefix + "_ShootLAgain";
			riderShootRStateName = data.riderStateNamePrefix + "_ShootR";
			riderShootRAgainStateName = data.riderStateNamePrefix + "_ShootRAgain";
			m_HandWeaponName = "LeftHandWeapon";
		}
		else if (m_bulletFiringActionType == KiboCatchProperty.BulletFiringActionType.Right)
		{
			riderIdleStateName = data.riderStateNamePrefix + "_Idle";
			riderShootLStateName = data.riderStateNamePrefix + "_ShootL";
			riderShootLAgainStateName = data.riderStateNamePrefix + "_ShootLAgain";
			riderShootRStateName = data.riderStateNamePrefix + "_ShootR";
			riderShootRAgainStateName = data.riderStateNamePrefix + "_ShootRAgain";
			m_HandWeaponName = "RightHandWeapon";
		}
		else if (m_bulletFiringActionType == KiboCatchProperty.BulletFiringActionType.OldGround)
		{
			riderIdleStateName = "RideCatchIdle";
			riderShootLStateName = "RideCatchShootL";
			riderShootLAgainStateName = "RideCatchShootLAgain";
			riderShootRStateName = "RideCatchShootR";
			riderShootRAgainStateName = "RideCatchShootRAgain";
			m_HandWeaponName = "RightHandWeapon";
		}
		else if (m_bulletFiringActionType == KiboCatchProperty.BulletFiringActionType.OldHang)
		{
			riderIdleStateName = "RideCatchIdle_H";
			riderShootLStateName = "RideCatchShootL_H";
			riderShootLAgainStateName = "RideCatchShootLAgain_H";
			riderShootRStateName = "RideCatchShootR_H";
			riderShootRAgainStateName = "RideCatchShootRAgain_H";
			m_HandWeaponName = "LeftHandWeapon";
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		switch (m_kiboCatchStatus)
		{
		case KiboCatchProperty.KiboCatchStatus.EnterAim:
			UpdateEnterAim(deltaTime);
			break;
		case KiboCatchProperty.KiboCatchStatus.Aim:
			UpdateAim(deltaTime);
			break;
		case KiboCatchProperty.KiboCatchStatus.ExitAim:
			UpdateExitAim(deltaTime);
			break;
		case KiboCatchProperty.KiboCatchStatus.Shoot:
			UpdateShoot(deltaTime);
			break;
		}
		UpdateLookAtTarget();
	}

	public override void OnLateUpdate()
	{
		UpdateCardCenter();
	}

	private void UpdateCardCenter()
	{
		KiboCatchProperty.KiboCatchStatus kiboCatchStatus = m_kiboCatchStatus;
		if (kiboCatchStatus != KiboCatchProperty.KiboCatchStatus.NoAim && kiboCatchStatus != KiboCatchProperty.KiboCatchStatus.ExitAim && m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.GetCardEnable())
		{
			m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetCardPosition(GetCardPosition(), BattleConfigManager.Data.kiboRideCatchCardFollowSpeed, useLerp: true);
		}
	}

	private void UpdateLookAtTarget()
	{
		KiboCatchProperty.KiboCatchStatus kiboCatchStatus = m_kiboCatchStatus;
		if (kiboCatchStatus != KiboCatchProperty.KiboCatchStatus.NoAim && kiboCatchStatus != KiboCatchProperty.KiboCatchStatus.ExitAim)
		{
			Vector3 vector = Quaternion.Euler(0f, 30f, 0f) * CameraManager.mainCamera.transform.forward.toXZ();
			m_lookAtTarget.position = m_lookAtStandardTarget.position + new Vector3(0f, 0.4f, 0f) + vector.normalized * 2f;
		}
	}

	private void UpdateShoot(float deltaTime)
	{
		time += deltaTime;
		float shootDuration = m_riderEntity.GetEntity<AliveEntity>().data.characterControlProperty.GetShootDuration();
		UpdateShootBullet(shootDuration);
		UpdateBreastShake();
		if (time >= shootDuration)
		{
			ShootOver();
		}
	}

	private void UpdateShootBullet(float shootDuration)
	{
		KiboCatchProperty kiboCatchProperty = m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty;
		CharacterControlProperty characterControlProperty = m_riderEntity.GetEntity<AliveEntity>().data.characterControlProperty;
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
			EntityManager.CreateCatchBullet(kiboCatchProperty.cardType, m_riderEntity, Quaternion.LookRotation(forward), CameraManager.mainCamera.transform.position + Quaternion.LookRotation(forward) * characterControlProperty.kiboCatchCardBulletOffset, CameraManager.mainCamera.transform.forward, GetCardPosition());
			m_hasShootBullet = true;
		}
		else if (time > m_currentShootAnimDruation && !kiboCatchProperty.GetCardEnable())
		{
			m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetCardPosition(GetCardPosition(), 0f, useLerp: false);
		}
	}

	private Vector3 GetCardPosition()
	{
		if (m_bulletFiringActionType == KiboCatchProperty.BulletFiringActionType.Left)
		{
			return m_HandWeapon.position + m_riderEntity.GetEntity<AliveEntity>().transform.GetRawTransform().rotation * m_riderEntity.GetEntity<AliveEntity>().data.characterControlProperty.kiboCatchMountLeftHandCardOffset;
		}
		if (m_bulletFiringActionType == KiboCatchProperty.BulletFiringActionType.Right)
		{
			return m_HandWeapon.position + m_riderEntity.GetEntity<AliveEntity>().transform.GetRawTransform().rotation * m_riderEntity.GetEntity<AliveEntity>().data.characterControlProperty.kiboCatchMountRightHandCardOffset;
		}
		if (m_bulletFiringActionType == KiboCatchProperty.BulletFiringActionType.OldHang)
		{
			return m_HandWeapon.position + m_riderEntity.GetEntity<AliveEntity>().transform.GetRawTransform().rotation * m_riderEntity.GetEntity<AliveEntity>().data.characterControlProperty.kiboCatchMountLeftHandCardOffset;
		}
		if (m_bulletFiringActionType == KiboCatchProperty.BulletFiringActionType.OldGround)
		{
			return m_HandWeapon.position + m_riderEntity.GetEntity<AliveEntity>().transform.GetRawTransform().rotation * m_riderEntity.GetEntity<AliveEntity>().data.characterControlProperty.kiboCatchMountRightHandCardOffset;
		}
		return Vector3.zero;
	}

	private void UpdateBreastShake()
	{
		CharacterControlProperty characterControlProperty = m_riderEntity.GetEntity<AliveEntity>().data.characterControlProperty;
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
			Vector3 forceDirection = m_riderEntity.entity.data.transform.rotation * ((num3 >= 0f) ? normalized : (-normalized));
			ClothForceMode fmode = ClothForceMode.VelocityChange;
			if (m_breastMagicaCloth != null)
			{
				m_breastMagicaCloth.AddForce(forceDirection, Mathf.Abs(num3), fmode);
			}
		}
	}

	private void UpdateEnterAim(float deltaTime)
	{
		m_enterAimTime += deltaTime;
		if (m_enterAimTime < m_enterAimDuration)
		{
			m_riderEntity.entity.data.animator.SetLayerWeight(m_overrideBaseLayerIndex, m_enterAimTime / m_enterAimDuration);
			m_riderEntity.entity.data.animator.SetLayerWeight(m_overrideClothLayerIndex, m_enterAimTime / m_enterAimDuration);
			return;
		}
		m_enterAimTime = m_enterAimDuration;
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.Aim;
		m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetKiboCatchStatus(m_kiboCatchStatus);
		m_riderEntity.entity.data.animator.SetLayerWeight(m_overrideBaseLayerIndex, 1f);
		m_riderEntity.entity.data.animator.SetLayerWeight(m_overrideClothLayerIndex, 1f);
	}

	private void UpdateExitAim(float deltaTime)
	{
		m_enterAimTime -= deltaTime;
		if (m_enterAimTime > 0f)
		{
			m_riderEntity.entity.data.animator.SetLayerWeight(m_overrideBaseLayerIndex, m_enterAimTime / m_enterAimDuration);
			m_riderEntity.entity.data.animator.SetLayerWeight(m_overrideClothLayerIndex, m_enterAimTime / m_enterAimDuration);
			return;
		}
		m_enterAimTime = 0f;
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.NoAim;
		m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetKiboCatchStatus(m_kiboCatchStatus);
		m_riderEntity.entity.data.animator.SetLayerWeight(m_overrideBaseLayerIndex, 0f);
		m_riderEntity.entity.data.animator.SetLayerWeight(m_overrideClothLayerIndex, 0f);
	}

	private void UpdateAim(float deltaTime)
	{
		KiboCatchProperty kiboCatchProperty = m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty;
		if (!kiboCatchProperty.GetCardEnable())
		{
			kiboCatchProperty.SetCardEnable(enable: true);
			kiboCatchProperty.SetCardPosition(GetCardPosition(), 0f, useLerp: false);
		}
	}

	private void AimStart(RealTimeStartCatchArgs args)
	{
		m_riderEntity = m_mountEntity.GetEntity<MountEntity>().data.rider;
		HeroEntity entity = m_riderEntity.GetEntity<HeroEntity>();
		using SkillStopTransmitArgs args2 = ClassManager.Get<SkillStopTransmitArgs>();
		m_mountEntity.entity.Transmit(ETransmitType.SkillStop, args2);
		if (m_kiboCatchCameraTactics == null)
		{
			m_kiboCatchCameraTactics = CameraManager.CreateTactics<KiboCatchCameraTacticsManager>(ECameraType.KiboCatch);
		}
		AliveEntity entity2 = m_mountEntity.GetEntity<AliveEntity>();
		Vector3 zero = Vector3.zero;
		zero.y = entity2.data.characterControlProperty.kiboCatchCameraOffsetHeight;
		m_kiboCatchCameraTactics.SetCameraDefaultOffset(zero, isApply: true);
		m_kiboCatchCameraTactics.SetCameraScreenOffset(entity2.data.characterControlProperty.kiboCatchScreenOffset);
		m_kiboCatchCameraTactics.SetCameraDis(entity2.data.characterControlProperty.kiboCatchCameraDistance);
		m_kiboCatchCameraTactics.SetEnabled(isEnable: true);
		m_overrideBaseLayerIndex = m_riderEntity.entity.data.animator.GetLayerIndex("Override Base Layer");
		m_overrideClothLayerIndex = m_riderEntity.entity.data.animator.GetLayerIndex("OverrideClothLayer");
		m_overrideBaseRuntimeLayerIndex = m_riderEntity.entity.data.animator.GetRuntimeLayerIndex("Override Base Layer");
		if (m_bulletFiringActionType != KiboCatchProperty.BulletFiringActionType.NoAnim)
		{
			m_shootLAnimDuration = m_riderEntity.entity.data.animator.GetAnimatorStateLength(riderShootLStateName, m_overrideBaseRuntimeLayerIndex).Value;
			m_shootRAnimDuration = m_riderEntity.entity.data.animator.GetAnimatorStateLength(riderShootRStateName, m_overrideBaseRuntimeLayerIndex).Value;
		}
		m_HandWeapon = entity.model.GetTransform(m_HandWeaponName, isDefault: false);
		m_lookAtStandardTarget = entity.model.GetTransform("Head");
		if (m_lookAtTarget == null)
		{
			GameObject gameObject = new GameObject("LookAtTarget");
			m_lookAtTarget = gameObject.transform;
			Vector3 vector = Quaternion.Euler(0f, 30f, 0f) * CameraManager.mainCamera.transform.forward.toXZ();
			m_lookAtTarget.position = m_lookAtStandardTarget.position + new Vector3(0f, 0.4f, 0f) + vector.normalized * 2f;
		}
		using LookAtTargetData lookAtTargetData = ClassManager.Get<LookAtTargetData>();
		lookAtTargetData.lookAtType = LookAtTargetData.LookAtType.LookTrans;
		lookAtTargetData.tarTrans = m_lookAtTarget;
		m_riderEntity.entity.Transmit(ETransmitType.EnableLookAtIK, lookAtTargetData);
		MagicaCloth[] componentsInChildren = entity.model.transform.gameObject.GetComponentsInChildren<MagicaCloth>();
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
		entity.data.kiboCatchProperty.SetCatchCardCenter(entity.model.GetTransform("CatchCardCenter"));
		entity.data.kiboCatchProperty.SetCardType(args.ballType);
		m_riderEntity.entity.data.animator.Play(riderIdleStateName);
		aimTime = 0f;
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.EnterAim;
		m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetKiboCatchStatus(m_kiboCatchStatus);
	}

	private void ChangeCard(RealTimeCatchCardChangedArgs args)
	{
		KiboCatchProperty.KiboCatchStatus kiboCatchStatus = m_kiboCatchStatus;
		if (kiboCatchStatus != KiboCatchProperty.KiboCatchStatus.NoAim && kiboCatchStatus != KiboCatchProperty.KiboCatchStatus.ExitAim)
		{
			m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetCardType(args.ballType);
		}
	}

	private void AimOver(RealTimeStopCatchArgs args)
	{
		if (args.isForceExit)
		{
			m_enterAimTime = 0f;
			m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.NoAim;
			m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetKiboCatchStatus(m_kiboCatchStatus);
			m_riderEntity.entity.data.animator.SetLayerWeight(m_overrideBaseLayerIndex, 0f);
			m_riderEntity.entity.data.animator.SetLayerWeight(m_overrideClothLayerIndex, 0f);
		}
		else
		{
			m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.ExitAim;
		}
		if (m_lookAtTarget != null)
		{
			Object.Destroy(m_lookAtTarget.gameObject);
			m_lookAtTarget = null;
		}
		m_riderEntity.entity.Transmit(ETransmitType.DisableLookAtIK, null);
		m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetKiboCatchStatus(m_kiboCatchStatus);
		m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.ClearCard();
		m_lookAtStandardTarget = null;
		if (m_kiboCatchCameraTactics != null)
		{
			m_kiboCatchCameraTactics.SetEnabled(isEnable: false);
			m_kiboCatchCameraTactics = null;
		}
	}

	private void ShootStart()
	{
		if (m_kiboCatchStatus == KiboCatchProperty.KiboCatchStatus.Aim)
		{
			bool flag = Vector3.Cross(Quaternion.Euler(0f, -30f, 0f) * m_mountEntity.entity.transform.forward, CameraManager.mainCamera.transform.forward).y < 0f;
			string currentStateName = m_riderEntity.entity.data.animator.GetCurrentStateName(m_overrideBaseRuntimeLayerIndex);
			if (currentStateName == riderShootLStateName || currentStateName == riderShootRStateName)
			{
				m_riderEntity.entity.data.animator.CrossFadeInFixedTime(flag ? riderShootLAgainStateName : riderShootRAgainStateName, 0.1f, m_overrideBaseRuntimeLayerIndex);
			}
			else
			{
				m_riderEntity.entity.data.animator.CrossFadeInFixedTime(flag ? riderShootLStateName : riderShootRStateName, 0.1f, m_overrideBaseRuntimeLayerIndex);
			}
			m_currentShootAnimDruation = (flag ? m_shootLAnimDuration : m_shootRAnimDuration) * 0.8f;
			m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.Shoot;
			m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetKiboCatchStatus(m_kiboCatchStatus);
			time = 0f;
			m_hasShootBullet = false;
		}
	}

	private void ShootOver()
	{
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.Aim;
		m_riderEntity.GetEntity<AliveEntity>().data.kiboCatchProperty.SetKiboCatchStatus(m_kiboCatchStatus);
		aimTime = 0f;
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
		if (EntityManager.IsControlEntity(m_mountEntity.entity.data.entityId))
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
				AimOver(args as RealTimeStopCatchArgs);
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
		if (m_lookAtTarget != null)
		{
			Object.Destroy(m_lookAtTarget.gameObject);
			m_lookAtTarget = null;
		}
		m_kiboCatchStatus = KiboCatchProperty.KiboCatchStatus.NoAim;
		m_hasShootBullet = false;
		m_breastMagicaCloth = null;
		m_HandWeapon = null;
		m_HandWeaponName = null;
		m_lookAtTarget = null;
		m_lookAtStandardTarget = null;
		time = 0f;
		aimTime = 0f;
		m_mountEntity = null;
		if (m_kiboCatchCameraTactics != null)
		{
			m_kiboCatchCameraTactics.SetEnabled(isEnable: false);
			m_kiboCatchCameraTactics = null;
		}
		m_clothInfoList.Clear();
		base.OnReset();
	}
}
