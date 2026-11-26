using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetUltimateCameraSystem : ISystem, IClass, ITransmit, IUpdate
{
	public EntityHandle petEntity;

	public PetData petData;

	private float m_curCoolDownPetOperateDuration;

	private bool m_isIgnoreOeprate;

	private float m_commonCameraDuration;

	private PetUltimateSkillCommonTacticsManager m_cameraTactics;

	private bool _isControllerCamera;

	private const string cameraPath = "Program/Camera/pre_cinemachineVirtualCamera.prefab";

	private bool isControllerCamera
	{
		get
		{
			return _isControllerCamera;
		}
		set
		{
			if (_isControllerCamera != value)
			{
				_isControllerCamera = value;
				if (m_cameraTactics != null)
				{
					m_cameraTactics.SetEnabled(_isControllerCamera);
				}
			}
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "PetUltimateCameraSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public void OnReset()
	{
		m_curCoolDownPetOperateDuration = 0f;
		m_isIgnoreOeprate = false;
		m_commonCameraDuration = 0f;
		isControllerCamera = false;
		m_cameraTactics = null;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		petEntity = entity;
		petData = petEntity.GetEntity<PetEntity>().data;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.FluentBehavior:
		{
			FluentBehaviorArgs fluentBehaviorArgs = args as FluentBehaviorArgs;
			if (fluentBehaviorArgs.behaviorType != EFluentBehaviorType.SwitchEnter)
			{
				if (fluentBehaviorArgs.behaviorType == EFluentBehaviorType.SwitchExit)
				{
					isControllerCamera = false;
				}
				else if (fluentBehaviorArgs.behaviorType != EFluentBehaviorType.PetUltimate && fluentBehaviorArgs.behaviorType != EFluentBehaviorType.Die && fluentBehaviorArgs.behaviorType == EFluentBehaviorType.Reborn)
				{
					isControllerCamera = false;
				}
			}
			break;
		}
		case ETransmitType.PetUltimateCamera:
			if (!CameraManager.pettimelineIgnore)
			{
				Vector2 direction = (args as FluentBehaviorArgs).direction;
				OnStarPetUltimateCamera(direction);
			}
			break;
		}
	}

	private void OnStarPetUltimateCamera(Vector2 dir)
	{
		if (CheckCameraCanMove() && !CameraManager.petZhihuiFinalIgnore && !CameraManager.IsCurrentCamera(ECameraType.LookAt))
		{
			float petUltimateTimeSlowDuration;
			MyCurve petUltimateTimeSlowCurve;
			float petUltimateCommonCemeraDuration;
			float petUltimateCommonCemeraStayTime;
			MyCurve petUltimateCommonCemeraHRotationCurve;
			float petUltimateCommonCemeraVRotation;
			MyCurve petUltimateCommonCemeraVRotationCurve;
			float petUltimateCommonCemeraDis;
			MyCurve petUltimateCommonCemeraDisCurve;
			MyVector3 petUltimateCommonCemeraOffset;
			MyCurve petUltimateCommonCemeraOffsetCurve;
			float petUltimateCommonCemeraFov;
			MyCurve petUltimateCommonCemeraFovCurve;
			if (petData.GetPetUltimateCfgProperty() == null || !petData.GetPetUltimateCfgProperty()._isCustomed)
			{
				petUltimateTimeSlowDuration = BattleConfigManager.Data.petUltimateTimeSlowDuration;
				petUltimateTimeSlowCurve = BattleConfigManager.Data.petUltimateTimeSlowCurve;
				petUltimateCommonCemeraDuration = BattleConfigManager.Data.petUltimateCommonCemeraDuration;
				petUltimateCommonCemeraStayTime = BattleConfigManager.Data.petUltimateCommonCemeraStayTime;
				petUltimateCommonCemeraHRotationCurve = BattleConfigManager.Data.petUltimateCommonCemeraHRotationCurve;
				petUltimateCommonCemeraVRotation = BattleConfigManager.Data.petUltimateCommonCemeraVRotation;
				petUltimateCommonCemeraVRotationCurve = BattleConfigManager.Data.petUltimateCommonCemeraVRotationCurve;
				petUltimateCommonCemeraDis = BattleConfigManager.Data.petUltimateCommonCemeraDis;
				petUltimateCommonCemeraDisCurve = BattleConfigManager.Data.petUltimateCommonCemeraDisCurve;
				petUltimateCommonCemeraOffset = BattleConfigManager.Data.petUltimateCommonCemeraOffset;
				petUltimateCommonCemeraOffsetCurve = BattleConfigManager.Data.petUltimateCommonCemeraOffsetCurve;
				petUltimateCommonCemeraFov = BattleConfigManager.Data.petUltimateCommonCemeraFov;
				petUltimateCommonCemeraFovCurve = BattleConfigManager.Data.petUltimateCommonCemeraFovCurve;
			}
			else
			{
				petUltimateTimeSlowDuration = petData.GetPetUltimateCfgProperty()._petUltimateTimeSlowDuration;
				petUltimateTimeSlowCurve = petData.GetPetUltimateCfgProperty()._petUltimateTimeSlowCurve;
				petUltimateCommonCemeraDuration = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraDuration;
				petUltimateCommonCemeraStayTime = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraStayTime;
				petUltimateCommonCemeraHRotationCurve = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraHRotationCurve;
				petUltimateCommonCemeraVRotation = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraVRotation;
				petUltimateCommonCemeraVRotationCurve = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraVRotationCurve;
				petUltimateCommonCemeraDis = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraDis;
				petUltimateCommonCemeraDisCurve = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraDisCurve;
				petUltimateCommonCemeraOffset = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraOffset;
				petUltimateCommonCemeraOffsetCurve = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraOffsetCurve;
				petUltimateCommonCemeraFov = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraFov;
				petUltimateCommonCemeraFovCurve = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraFovCurve;
			}
			if (!AzurWorld.Instance.IsMulitPlayerOnlineMode && petUltimateTimeSlowDuration > 0f)
			{
				TimeScaleManager.SetGlobalTimeScaleCurve(petUltimateTimeSlowCurve, petUltimateTimeSlowDuration, TimeScalePriority.UltimateSkill);
			}
			m_commonCameraDuration = petUltimateCommonCemeraDuration + petUltimateCommonCemeraStayTime;
			m_cameraTactics = CameraManager.GetTactics(ECameraType.PetCommon) as PetUltimateSkillCommonTacticsManager;
			if (m_cameraTactics == null)
			{
				m_cameraTactics = CameraManager.CreatPetCommonTactics();
			}
			ECameraType cameraType = CameraManager.GetTactics().cameraType;
			float target = CalculateH(dir);
			CameraManager.CopyCameraParam(cameraType, ECameraType.PetCommon, onlyPov: false);
			isControllerCamera = true;
			m_cameraTactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, isAbsolute: true, target, petUltimateCommonCemeraHRotationCurve, petUltimateCommonCemeraDuration, unscaleTime: true);
			float target2 = petUltimateCommonCemeraVRotation;
			m_cameraTactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, isAbsolute: true, target2, petUltimateCommonCemeraVRotationCurve, petUltimateCommonCemeraDuration, unscaleTime: true);
			m_cameraTactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EDis, isAbsolute: true, petUltimateCommonCemeraDis, petUltimateCommonCemeraDisCurve, petUltimateCommonCemeraDuration, unscaleTime: true);
			m_cameraTactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ECameraOffset, isAbsolute: true, new Vector3(petUltimateCommonCemeraOffset.x, 0f, petUltimateCommonCemeraOffset.z), petUltimateCommonCemeraOffsetCurve, petUltimateCommonCemeraDuration, unscaleTime: true);
			m_cameraTactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EOffset, isAbsolute: true, new Vector3(0f, petUltimateCommonCemeraOffset.y, 0f), petUltimateCommonCemeraOffsetCurve, petUltimateCommonCemeraDuration, unscaleTime: true);
			m_cameraTactics.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, isAbsolute: true, petUltimateCommonCemeraFov, petUltimateCommonCemeraFovCurve, petUltimateCommonCemeraDuration, unscaleTime: true);
		}
	}

	private float CalculateH(Vector2 dir)
	{
		float num = 0f;
		num = ((!(dir == Vector2.zero)) ? Quaternion.LookRotation(dir.ToVector3XZ()).eulerAngles.y : petEntity.GetEntity<PetEntity>().data.heroEntity.entity.transform.rotation.eulerAngles.y);
		float num2 = ((petData.GetPetUltimateCfgProperty() != null && petData.GetPetUltimateCfgProperty()._isCustomed) ? petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraHRotation : BattleConfigManager.Data.petUltimateCommonCemeraHRotation);
		float num3 = num2;
		float num4 = 0f;
		num4 = ((!(BattleConfigManager.Data.petUltimateCastPoint.x < 0)) ? (num - num3) : (num + num3));
		if (num4 < -180f)
		{
			num4 += 360f;
		}
		if (num4 > 180f)
		{
			num4 -= 360f;
		}
		return num4;
	}

	private bool CheckCameraCanMove()
	{
		return petData.heroEntity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillSlot == 5;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (petData.heroEntity?.GetEntity<HeroEntity>() != EntityManager.ControllingEntity?.entity || !isControllerCamera)
		{
			return;
		}
		m_commonCameraDuration -= deltaTime;
		m_commonCameraDuration = Mathf.Max(m_commonCameraDuration, 0f);
		float petUltimateCommonCemeraPOVX;
		float petUltimateCommonCemeraPOVY;
		if (petData.GetPetUltimateCfgProperty() == null || !petData.GetPetUltimateCfgProperty()._isCustomed)
		{
			petUltimateCommonCemeraPOVX = BattleConfigManager.Data.petUltimateCommonCemeraPOVX;
			petUltimateCommonCemeraPOVY = BattleConfigManager.Data.petUltimateCommonCemeraPOVY;
		}
		else
		{
			petUltimateCommonCemeraPOVX = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraPOVX;
			petUltimateCommonCemeraPOVY = petData.GetPetUltimateCfgProperty()._petUltimateCommonCemeraPOVY;
		}
		if (m_commonCameraDuration <= 0f)
		{
			isControllerCamera = false;
			NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
			NewCameraTacticsBase tactics2 = CameraManager.GetTactics(ECameraType.PetCommon);
			if (tactics2 != null)
			{
				tactics.cineMachineCamera.ForceCameraPosition(tactics2.cineMachineCamera.transform.position, tactics2.cineMachineCamera.transform.rotation);
				tactics.pov.m_HorizontalAxis.Value += petUltimateCommonCemeraPOVX;
				tactics.pov.m_VerticalAxis.Value = petUltimateCommonCemeraPOVY;
			}
		}
	}

	public void OnLateUpdate()
	{
	}
}
