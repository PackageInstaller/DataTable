using Azur.Gameplay.Graph.BevTree;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class LookAtSystem : ISystem, IClass, ITransmit, IUpdate
{
	private struct LookAtRequest
	{
		public bool isValid;

		public LookAtTargetData.LookAtType type;

		public Transform target;

		public int entityId;

		public string boneName;
	}

	private EntityHandle m_entityHandle;

	private bool m_isLookingAt;

	private bool updateAnimator;

	private int m_lookAtOverrideLayerIndex = -1;

	private int m_lookAtOverrideClothLayerIndex = -1;

	private Transform lookTargetTransform;

	private Transform headTransform;

	private IKSolverLookAt.LookAtBone m_leftEyeBone;

	private IKSolverLookAt.LookAtBone m_rightEyeBone;

	private Quaternion m_leftEyeRestLocal = Quaternion.identity;

	private Quaternion m_rightEyeRestLocal = Quaternion.identity;

	private Vector2 m_smoothedEyeDelta = Vector2.zero;

	private float m_currentLookAtWeight;

	private float m_currentX;

	private float m_currentY;

	private float m_weightVelocity;

	private float m_timeSinceActivation;

	private bool m_isPause;

	private BaseHandler m_lookAtEventHandler;

	private LookAtRequest m_lookAtRequest;

	private bool m_restoreLookAtRequest;

	private bool m_wasLookingAtBeforeFrozen;

	private bool m_isFrozenIKDisabled;

	private const float maxAngle_X = 60f;

	private const float maxAngle_Y = 45f;

	private const float speed_X = 3.5f;

	private const float speed_Y = 3f;

	private const float STARTUP_DURATION = 0.5f;

	public string className { get; set; } = "LookAtSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticBeforeUpdateCondition { get; }

	public bool staticLateUpdateCondition { get; } = true;

	public async UniTask Initialize(EntityHandle entity)
	{
		UnregisterLookAtEvents();
		ClearLookAtRequest();
		m_entityHandle = entity;
		m_lookAtEventHandler = entity.GetEntity<AliveEntity>().handler;
		m_lookAtEventHandler.onFsmStateChange.Add(OnFsmStateChanged);
		m_lookAtEventHandler.boardCastEventHandler.Add(OnBoardCastEvent);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		AliveEntity entity = m_entityHandle.GetEntity<AliveEntity>();
		switch (type)
		{
		case ETransmitType.EnableLookAtIK:
			if (args is LookAtTargetData lookAtTargetData)
			{
				ClearLookAtRequest();
				if (lookAtTargetData.lookAtType == LookAtTargetData.LookAtType.LookEntityId && lookAtTargetData.lookAtEntityId != 0)
				{
					EntityHandle aliveEntity = EntityManager.GetAliveEntity(lookAtTargetData.lookAtEntityId);
					if (aliveEntity == null)
					{
						break;
					}
					if (string.IsNullOrEmpty(lookAtTargetData.lookatBoneName))
					{
						entity.data.characterControlProperty.SetLookAtIkPoint(aliveEntity, entity.data.unitConfig.lookAtIkPoint);
					}
					else
					{
						entity.data.characterControlProperty.SetLookAtIkPoint(aliveEntity, lookAtTargetData.lookatBoneName);
					}
					CacheLookAtRequest(lookAtTargetData);
				}
				else if ((bool)entity.data.characterControlProperty.lookAtController)
				{
					LookAtIK lookAtIK = entity.data.characterControlProperty.lookAtIK;
					if (lookAtIK?.solver?.IsValid() != true)
					{
						entity.data.characterControlProperty.IKPropertyInit(m_entityHandle);
						if ((bool)lookAtIK)
						{
							lookAtIK.solver.Initiate(lookAtIK.transform);
						}
						if (entity.data.OnMount)
						{
							entity.data.characterControlProperty.RideStateLookAtIK(isEnable: true);
						}
					}
					if (lookAtTargetData.lookAtType == LookAtTargetData.LookAtType.HeroIdleLookAt && m_entityHandle.GetEntity<HeroEntity>() != null && !m_entityHandle.GetEntity<HeroEntity>().data.OnMount)
					{
						updateAnimator = true;
						m_isPause = false;
						lookTargetTransform = lookAtTargetData.tarTrans;
						IKSolverLookAt solver = entity.data.characterControlProperty.lookAtController.ik.solver;
						headTransform = solver.head.transform;
						if (solver.eyes != null && solver.eyes.Length >= 2)
						{
							m_leftEyeBone = solver.eyes[0];
							m_rightEyeBone = solver.eyes[1];
							m_smoothedEyeDelta = Vector2.zero;
							if (!entity.data.characterControlProperty.blinkEyePlaying)
							{
								if (m_leftEyeBone != null && m_leftEyeBone.transform != null)
								{
									m_leftEyeRestLocal = m_leftEyeBone.transform.localRotation;
								}
								if (m_rightEyeBone != null && m_rightEyeBone.transform != null)
								{
									m_rightEyeRestLocal = m_rightEyeBone.transform.localRotation;
								}
							}
						}
						m_currentY = 0f;
						m_currentX = 0f;
						m_weightVelocity = 0f;
						m_currentLookAtWeight = 0f;
						m_timeSinceActivation = 0f;
						CacheLookAtOverrideLayers();
						PlayLookAtOverlayState();
						SetLookAtOverlayWeight(0f);
						m_entityHandle.entity.data.animator.SetFloat(AnimParamHash.LookAt_X, 0f);
						m_entityHandle.entity.data.animator.SetFloat(AnimParamHash.LookAt_Y, 0f);
					}
					else
					{
						entity.data.characterControlProperty.lookAtController.slerpSpeed = 0f;
						entity.data.characterControlProperty.lookAtController.StartLookingTarget(lookAtTargetData.tarTrans);
						entity.data.characterControlProperty.lookAtController.slerpSpeed = 1f;
						CacheLookAtRequest(lookAtTargetData);
					}
				}
			}
			entity.data.characterControlProperty.SetLookAtControllerEnable(isEnable: true);
			m_isLookingAt = true;
			break;
		case ETransmitType.DisableLookAtIK:
			entity.data.characterControlProperty.SetLookAtControllerEnable(isEnable: false);
			entity.data.characterControlProperty.ResetLookAtIkPoint();
			m_isLookingAt = false;
			m_wasLookingAtBeforeFrozen = false;
			ClearLookAtRequest();
			if (updateAnimator)
			{
				updateAnimator = false;
				m_entityHandle.entity.data.animator.SetFloat(AnimParamHash.LookAt_X, 0f);
				m_entityHandle.entity.data.animator.SetFloat(AnimParamHash.LookAt_Y, 0f);
				entity.data.animator.SetFloat(AnimParamHash.LookAt, 0f);
				SetLookAtOverlayWeight(0f);
				PlayLookAtEmptyState();
			}
			break;
		case ETransmitType.GetLookAtIKState:
			(args as LookAtTargetState).isLookintAt = m_isLookingAt;
			break;
		case ETransmitType.OnSkillStop:
			RequestLookAtRestore();
			break;
		case ETransmitType.HeroLookAtIKInfoChange:
			if (args is GenericBoolTransmitArgs genericBoolTransmitArgs)
			{
				entity.data.characterControlProperty.RideStateLookAtIK(genericBoolTransmitArgs.value);
			}
			break;
		case ETransmitType.EnterFrozen:
		{
			CharacterControlProperty characterControlProperty2 = entity.data.characterControlProperty;
			if (characterControlProperty2.lookAtIK != null && characterControlProperty2.lookAtIK.enabled)
			{
				m_wasLookingAtBeforeFrozen = m_isLookingAt;
				m_isFrozenIKDisabled = true;
				characterControlProperty2.SetLookAtControllerEnable(isEnable: false);
				characterControlProperty2.lookAtIK.enabled = false;
				if (characterControlProperty2.lookAtController != null)
				{
					characterControlProperty2.lookAtController.enabled = false;
				}
				m_isLookingAt = false;
			}
			break;
		}
		case ETransmitType.ExitFrozen:
			if (m_isFrozenIKDisabled)
			{
				CharacterControlProperty characterControlProperty = entity.data.characterControlProperty;
				if (characterControlProperty.lookAtIK != null)
				{
					characterControlProperty.lookAtIK.enabled = true;
				}
				if (characterControlProperty.lookAtController != null)
				{
					characterControlProperty.lookAtController.enabled = true;
				}
				if (m_wasLookingAtBeforeFrozen)
				{
					characterControlProperty.SetLookAtControllerEnable(isEnable: true);
					m_isLookingAt = true;
					RequestLookAtRestore();
				}
				m_wasLookingAtBeforeFrozen = false;
				m_isFrozenIKDisabled = false;
			}
			break;
		}
	}

	public void OnReset()
	{
		UnregisterLookAtEvents();
		ClearLookAtRequest();
		m_isLookingAt = false;
		updateAnimator = false;
		m_lookAtOverrideLayerIndex = -1;
		m_lookAtOverrideClothLayerIndex = -1;
		lookTargetTransform = null;
		headTransform = null;
		m_leftEyeBone = null;
		m_rightEyeBone = null;
		m_leftEyeRestLocal = Quaternion.identity;
		m_rightEyeRestLocal = Quaternion.identity;
		m_isPause = false;
		m_smoothedEyeDelta = Vector2.zero;
		m_wasLookingAtBeforeFrozen = false;
		m_isFrozenIKDisabled = false;
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		UpdateAnimatorParam();
		TryRestoreLookAtRequest();
	}

	private void CacheLookAtRequest(LookAtTargetData data)
	{
		m_lookAtRequest = new LookAtRequest
		{
			isValid = true,
			type = data.lookAtType,
			target = data.tarTrans,
			entityId = data.lookAtEntityId,
			boneName = data.lookatBoneName
		};
		m_restoreLookAtRequest = false;
	}

	private void ClearLookAtRequest()
	{
		m_lookAtRequest = default;
		m_restoreLookAtRequest = false;
	}

	private void UnregisterLookAtEvents()
	{
		if (m_lookAtEventHandler != null)
		{
			m_lookAtEventHandler.onFsmStateChange.Remove(OnFsmStateChanged);
			m_lookAtEventHandler.boardCastEventHandler.Remove(OnBoardCastEvent);
			m_lookAtEventHandler = null;
		}
	}

	private static bool IsCombatLookAtState(EFsmStateType state)
	{
		if (state != EFsmStateType.Engage && state != EFsmStateType.EngageIdle && state != EFsmStateType.EngageAir && state != EFsmStateType.EngageIdleAir && state != EFsmStateType.EngageWater)
		{
			return state == EFsmStateType.EngageIdleWater;
		}
		return true;
	}

	private void OnFsmStateChanged(EFsmStateType previous, EFsmStateType current)
	{
		if (IsCombatLookAtState(previous) || previous == EFsmStateType.Skill || previous == EFsmStateType.JointStrikeSkill)
		{
			RequestLookAtRestore();
		}
	}

	private void OnBoardCastEvent(EBoardCastEventType type, int value)
	{
		if (type == EBoardCastEventType.OnSkillEnd)
		{
			RequestLookAtRestore();
		}
	}

	private void RequestLookAtRestore()
	{
		if (m_isLookingAt && m_lookAtRequest.isValid && !updateAnimator)
		{
			m_restoreLookAtRequest = true;
		}
	}

	private void TryRestoreLookAtRequest()
	{
		if (!m_restoreLookAtRequest || !m_lookAtRequest.isValid || !m_isLookingAt || updateAnimator || m_isFrozenIKDisabled)
		{
			return;
		}
		AliveEntity aliveEntity = m_entityHandle?.GetEntity<AliveEntity>();
		CharacterControlProperty characterControlProperty = aliveEntity?.data?.characterControlProperty;
		LookAtController lookAtController = characterControlProperty?.lookAtController;
		if (lookAtController == null)
		{
			return;
		}
		if (!characterControlProperty.GetLookAtControllerEnable() || lookAtController.IsStopping)
		{
			m_restoreLookAtRequest = false;
			return;
		}
		if (lookAtController.target != null)
		{
			m_restoreLookAtRequest = false;
			return;
		}
		LookAtIK ik = lookAtController.ik;
		if (!lookAtController.enabled || ik == null || !ik.enabled || ik.solver == null || ik.solver.target != null)
		{
			return;
		}
		Fsm state = aliveEntity.state;
		SkillSyncInfo skillSyncInfo = aliveEntity.data.skillSyncInfo;
		if ((state != null && state.IsSkill()) || (skillSyncInfo != null && (skillSyncInfo.curSkillId > 0 || skillSyncInfo.skillState != ESkillStateType.None)) || !ik.solver.IsValid())
		{
			return;
		}
		if (m_lookAtRequest.type == LookAtTargetData.LookAtType.LookEntityId && m_lookAtRequest.entityId != 0)
		{
			if (!aliveEntity.data.isMainControl)
			{
				m_restoreLookAtRequest = false;
				return;
			}
			EntityHandle aliveEntity2 = EntityManager.GetAliveEntity(m_lookAtRequest.entityId);
			IModel model = aliveEntity2?.GetEntity<AliveEntity>()?.model;
			if (model == null)
			{
				return;
			}
			string text = (string.IsNullOrEmpty(m_lookAtRequest.boneName) ? aliveEntity.data.unitConfig.lookAtIkPoint : m_lookAtRequest.boneName);
			if (model.GetTransform(string.IsNullOrEmpty(text) ? "HitPoint" : text) == null)
			{
				return;
			}
			characterControlProperty.SetLookAtIkPoint(aliveEntity2, text);
		}
		else
		{
			if (m_lookAtRequest.target == null)
			{
				ClearLookAtRequest();
				return;
			}
			lookAtController.target = m_lookAtRequest.target;
		}
		m_restoreLookAtRequest = false;
	}

	private bool CanPlayLookAtOverlay()
	{
		if (AzurWorld.photoMgr.pagePhotoOpened && m_entityHandle.entity is HeroEntity)
		{
			string currentStateName = m_entityHandle.entity.data.animator.GetCurrentStateName(0);
			if (currentStateName != "Idle" && currentStateName != "Idle_LookAt")
			{
				return false;
			}
		}
		IFsmState currentState = m_entityHandle.entity.state.currentState;
		if (currentState is IdleState || currentState is SwimState)
		{
			return true;
		}
		return false;
	}

	private void CacheLookAtOverrideLayers()
	{
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = m_entityHandle.entity.data.animator;
		if (animator == null)
		{
			m_lookAtOverrideLayerIndex = -1;
			m_lookAtOverrideClothLayerIndex = -1;
		}
		else
		{
			m_lookAtOverrideLayerIndex = animator.GetLayerIndex("LookAt Override Layer");
			m_lookAtOverrideClothLayerIndex = animator.GetLayerIndex("LookAtOverrideClothLayer");
		}
	}

	private void PlayLookAtOverlayState()
	{
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = m_entityHandle.entity.data.animator;
		if (!(animator == null))
		{
			int runtimeLayerIndex = animator.GetRuntimeLayerIndex("LookAt Override Layer");
			if (runtimeLayerIndex >= 0)
			{
				animator.Play("Idle_LookAt", runtimeLayerIndex, float.NegativeInfinity, enablePoseMatching: false);
			}
		}
	}

	private void PlayLookAtEmptyState()
	{
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = m_entityHandle.entity.data.animator;
		if (animator == null)
		{
			return;
		}
		int runtimeLayerIndex = animator.GetRuntimeLayerIndex("LookAt Override Layer");
		if (runtimeLayerIndex >= 0)
		{
			if (!animator.HasState("Empty", runtimeLayerIndex))
			{
				animator.AddState("Empty", (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.Motion)null, runtimeLayerIndex);
			}
			animator.Play("Empty", runtimeLayerIndex, float.NegativeInfinity, enablePoseMatching: false);
		}
	}

	private void SetLookAtOverlayWeight(float weight)
	{
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator = m_entityHandle.entity.data.animator;
		if (!(animator == null))
		{
			if (m_lookAtOverrideLayerIndex >= 0)
			{
				animator.SetLayerWeight(m_lookAtOverrideLayerIndex, weight);
			}
			if (m_lookAtOverrideClothLayerIndex >= 0)
			{
				animator.SetLayerWeight(m_lookAtOverrideClothLayerIndex, weight);
			}
		}
	}

	private void UpdateAnimatorParam()
	{
		if (updateAnimator)
		{
			if (!m_isPause && !CanPlayLookAtOverlay())
			{
				m_isPause = true;
				m_currentY = 0f;
				m_currentX = 0f;
				m_weightVelocity = 0f;
				m_currentLookAtWeight = 0f;
				m_timeSinceActivation = 0f;
				m_entityHandle.entity.data.animator.SetFloat(AnimParamHash.LookAt_X, m_currentX);
				m_entityHandle.entity.data.animator.SetFloat(AnimParamHash.LookAt_Y, m_currentY);
				m_entityHandle.entity.data.animator.SetFloat(AnimParamHash.LookAt, m_currentLookAtWeight);
				SetLookAtOverlayWeight(0f);
				PlayLookAtEmptyState();
			}
			else if (m_isPause && CanPlayLookAtOverlay())
			{
				m_isPause = false;
				PlayLookAtOverlayState();
			}
			if (!m_isPause)
			{
				float deltaTime = m_entityHandle.entity.data.deltaTime;
				m_timeSinceActivation += deltaTime;
				float num = Mathf.Clamp01(m_timeSinceActivation / 0.5f);
				float num2 = num * num * (3f - 2f * num);
				Vector3 position = headTransform.position;
				Vector3 normalized = (lookTargetTransform.position - position).normalized;
				Vector3 vector = m_entityHandle.entity.transform.InverseTransformDirection(normalized);
				float num3 = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
				float x = Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
				float num4 = Mathf.Atan2(vector.y, x) * 57.29578f;
				float x2 = Mathf.Clamp(num3 / 60f, -1f, 1f);
				float y = Mathf.Clamp(num4 / 45f, -1f, 1f);
				Vector2 vector2 = new Vector2(m_currentX, m_currentY);
				Vector2 vector3 = new Vector2(x2, y);
				Vector2 vector4 = vector3 - vector2;
				float num5 = Mathf.Abs(vector4.x);
				float num6 = Mathf.Abs(vector4.y);
				float num7 = num5 + num6 + 0.0001f;
				float num8 = 3.5f * (num5 / num7) + 3f * (num6 / num7);
				float maxDistanceDelta = vector4.magnitude * num8 * num2 * deltaTime;
				Vector2 vector5 = Vector2.MoveTowards(vector2, vector3, maxDistanceDelta);
				m_currentX = vector5.x;
				m_currentY = vector5.y;
				m_currentLookAtWeight = Mathf.SmoothDamp(m_currentLookAtWeight, 1f, ref m_weightVelocity, 0.25f, float.PositiveInfinity, deltaTime);
				m_entityHandle.entity.data.animator.SetFloat(AnimParamHash.LookAt_X, m_currentX);
				m_entityHandle.entity.data.animator.SetFloat(AnimParamHash.LookAt_Y, m_currentY);
				m_entityHandle.entity.data.animator.SetFloat(AnimParamHash.LookAt, m_currentLookAtWeight);
				SetLookAtOverlayWeight(m_currentLookAtWeight);
			}
		}
	}

	public void OnLateUpdate()
	{
		bool wroteEyes = false;
		if (m_isLookingAt && updateAnimator && m_currentLookAtWeight > 0.1f && !m_isPause && headTransform != null && lookTargetTransform != null && m_leftEyeBone != null && m_leftEyeBone.transform != null && m_leftEyeBone.transform.parent != null)
		{
			wroteEyes = RotateLookAtEyes();
		}
		ApplyBlinkEyePose(wroteEyes);
	}

	private void ApplyBlinkEyePose(bool wroteEyes)
	{
		CharacterControlProperty characterControlProperty = m_entityHandle.GetEntity<AliveEntity>()?.data.characterControlProperty;
		if (characterControlProperty != null && characterControlProperty.blinkEyePlaying)
		{
			IKSolverLookAt.LookAtBone[] array = ((characterControlProperty.lookAtIK != null && characterControlProperty.lookAtIK.solver != null) ? characterControlProperty.lookAtIK.solver.eyes : null);
			Transform eye;
			if (m_leftEyeBone != null)
			{
				eye = m_leftEyeBone.transform;
			}
			else
			{
				eye = ((array != null && array.Length != 0) ? array[0].transform : null);
			}
			object eye2;
			if (m_rightEyeBone != null)
			{
				eye2 = m_rightEyeBone.transform;
			}
			else
			{
				eye2 = ((array != null && array.Length > 1) ? array[1].transform : null);
			}
			ApplyBlinkEyeDelta(eye, characterControlProperty.blinkLeftEyeOrigin, characterControlProperty.blinkLeftEyeDelta, wroteEyes);
			ApplyBlinkEyeDelta((Transform)eye2, characterControlProperty.blinkRightEyeOrigin, characterControlProperty.blinkRightEyeDelta, wroteEyes);
		}
	}

	private static void ApplyBlinkEyeDelta(Transform eye, Quaternion origin, Quaternion delta, bool wroteEyes)
	{
		if (!(eye == null))
		{
			Quaternion quaternion = (wroteEyes ? eye.localRotation : origin);
			eye.localRotation = quaternion * delta;
		}
	}

	private bool RotateLookAtEyes()
	{
		Vector3 normalized = (lookTargetTransform.position - headTransform.position).normalized;
		Vector3 vector = m_entityHandle.entity.transform.InverseTransformDirection(normalized);
		float num = Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		float x = Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
		float num2 = Mathf.Atan2(vector.y, x) * 57.29578f;
		float num3 = Mathf.Abs(num);
		float num4 = Mathf.Abs(num2);
		float num5 = 70f;
		float num6 = 40f;
		bool flag = num3 >= num5;
		bool flag2 = num4 >= num6;
		float x2 = 0f;
		float y = 0f;
		if (flag2)
		{
			x2 = Mathf.Clamp(num2 * 0.2f, -0.5f, 1f);
		}
		if (flag)
		{
			y = Mathf.Clamp(num * 0.2f, -1.5f, 1.5f);
		}
		if (!flag && !flag2 && m_smoothedEyeDelta.sqrMagnitude < 0.0001f)
		{
			m_smoothedEyeDelta = Vector2.zero;
			return false;
		}
		float deltaTime = m_entityHandle.entity.data.deltaTime;
		float num7 = 5f;
		m_smoothedEyeDelta = Vector2.Lerp(b: new Vector2(x2, y), a: m_smoothedEyeDelta, t: 1f - Mathf.Exp((0f - num7) * deltaTime));
		Vector2 vector2 = m_smoothedEyeDelta * m_currentLookAtWeight;
		Vector3 right = m_entityHandle.entity.transform.right;
		Vector3 up = m_entityHandle.entity.transform.up;
		Quaternion worldDelta = Quaternion.AngleAxis(vector2.x, right) * Quaternion.AngleAxis(vector2.y, up);
		ApplyEyeWorldDelta(m_leftEyeBone, m_leftEyeRestLocal, worldDelta);
		ApplyEyeWorldDelta(m_rightEyeBone, m_rightEyeRestLocal, worldDelta);
		return true;
	}

	private void ApplyEyeWorldDelta(IKSolverLookAt.LookAtBone eyeBone, Quaternion restLocal, Quaternion worldDelta)
	{
		if (eyeBone != null && !(eyeBone.transform == null) && !(eyeBone.transform.parent == null))
		{
			Quaternion quaternion = eyeBone.transform.parent.rotation * restLocal;
			eyeBone.transform.localRotation = Quaternion.Inverse(eyeBone.transform.parent.rotation) * (worldDelta * quaternion);
		}
	}
}
