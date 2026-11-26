using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

public class FollowTargetObject : MonoBehaviour
{
	[SerializeField]
	private Vector3 m_PositionOffset;

	[SerializeField]
	private Vector3 m_RotationOffset;

	[SerializeField]
	private GameObject m_TargetGameObject;

	private EntityHandle m_TargetEntity;

	private bool m_UsingMainControlEntity;

	[SerializeField]
	private string m_AnimationName;

	[SerializeField]
	private bool m_UseDoTweenFloat;

	private const string TABLE_KEY = "FOLLOW_ITEM_PARAM";

	private float m_FloatAmplitude = 0.05f;

	private float m_FloatDuration = 3f;

	private float m_PositionSmoothTime = 0.15f;

	private float m_RotationSmoothTime = 0.15f;

	[SerializeField]
	[Tooltip("跟随物体的最大速度限制，0表示不限制")]
	private float m_MaxFollowSpeed;

	private Animation m_Animation;

	private bool m_IsFollowing;

	private Vector3 m_PosVelocity;

	private Vector3 m_RotVelocity;

	private float m_FloatElapsed;

	private bool m_IsFlying;

	private EntityHandle m_FlyTargetEntity;

	private Transform m_FlyTargetTransform;

	private Vector3 m_FlyTargetOffset;

	private Vector3 m_FlyTargetWorldPos;

	private Quaternion m_FlyTargetRotation;

	private bool m_UseFlyWorldPos;

	private float m_FlyDuration;

	private float m_FlyElapsed;

	private Vector3 m_FlyStartPos;

	private Quaternion m_FlyStartRot;

	private Vector3 m_FlyStartEuler;

	private bool m_UseFlyTargetYaw;

	private float m_FlyTargetYaw;

	private Vector3 m_FlyStartScale;

	private Vector3 m_FlyTargetScale;

	private Action m_FlyOnComplete;

	private bool m_IsFading;

	private FadeClipComponent m_FadeClip;

	private float m_FlyFadeDuration;

	private Action m_FlyOnArrived;

	public void InitFollowTargetObject(GameObject targetGameObject, string animationName, bool useDoTweenFloat, Vector3 positionOffset, Vector3 rotationOffset, float maxFollowSpeed = 0f)
	{
		InitFollowTargetObjectInternal(targetGameObject, animationName, useDoTweenFloat, positionOffset, rotationOffset, maxFollowSpeed);
		m_TargetEntity = null;
		m_UsingMainControlEntity = false;
	}

	public void InitFollowTargetObject(EntityHandle targetEntity, string animationName, bool useDoTweenFloat, Vector3 positionOffset, Vector3 rotationOffset, float maxFollowSpeed = 0f, bool usingMainControlEntity = false)
	{
		TryResolveEntityTarget(targetEntity, usingMainControlEntity, out var resolvedEntity, out var targetTransform);
		InitFollowTargetObjectInternal((targetTransform != null) ? targetTransform.gameObject : null, animationName, useDoTweenFloat, positionOffset, rotationOffset, maxFollowSpeed);
		m_TargetEntity = resolvedEntity;
		m_UsingMainControlEntity = usingMainControlEntity;
	}

	private void InitFollowTargetObjectInternal(GameObject targetGameObject, string animationName, bool useDoTweenFloat, Vector3 positionOffset, Vector3 rotationOffset, float maxFollowSpeed)
	{
		StopFlying();
		m_IsFollowing = true;
		m_TargetGameObject = targetGameObject;
		m_AnimationName = animationName;
		m_UseDoTweenFloat = useDoTweenFloat;
		m_PositionOffset = positionOffset;
		m_RotationOffset = rotationOffset;
		m_MaxFollowSpeed = maxFollowSpeed;
		m_PosVelocity = Vector3.zero;
		m_RotVelocity = Vector3.zero;
		m_FloatElapsed = 0f;
		LoadConfigFromTable();
		if (!m_UseDoTweenFloat)
		{
			PlayAnimation();
		}
	}

	private void LoadConfigFromTable()
	{
		TDGame data = TDGameTable.GetData("FOLLOW_ITEM_PARAM");
		if (!(data == null))
		{
			IReadOnlyList<float> readOnlyList = data.floatListVal();
			if (readOnlyList != null && readOnlyList.Count >= 4)
			{
				m_FloatAmplitude = readOnlyList.get_Item(0);
				m_FloatDuration = readOnlyList.get_Item(1);
				m_PositionSmoothTime = readOnlyList.get_Item(2);
				m_RotationSmoothTime = readOnlyList.get_Item(3);
			}
		}
	}

	public void StartFlyAndFollow(Transform target, Vector3 offset, float duration, float scale, Action onComplete, float fadeDuration = 0f)
	{
		StartFlyAndFollowInternal(target, null, offset, duration, scale, onComplete, fadeDuration, usingMainControlEntity: false);
	}

	public void StartFlyAndFollow(EntityHandle targetEntity, Vector3 offset, float duration, float scale, Action onComplete, float fadeDuration = 0f, bool usingMainControlEntity = false)
	{
		TryResolveEntityTarget(targetEntity, usingMainControlEntity, out var resolvedEntity, out var targetTransform);
		StartFlyAndFollowInternal(targetTransform, resolvedEntity, offset, duration, scale, onComplete, fadeDuration, usingMainControlEntity);
	}

	private void StartFlyAndFollowInternal(Transform target, EntityHandle targetEntity, Vector3 offset, float duration, float scale, Action onComplete, float fadeDuration, bool usingMainControlEntity)
	{
		StopFollowing();
		m_IsFlying = true;
		m_FlyTargetEntity = targetEntity;
		m_FlyTargetTransform = target;
		m_FlyTargetOffset = offset;
		m_UseFlyWorldPos = false;
		m_FlyDuration = Mathf.Max(duration, 0.01f);
		m_FlyStartScale = transform.localScale;
		m_FlyTargetScale = scale.ToVector3();
		m_FlyElapsed = 0f;
		m_FlyStartPos = transform.position;
		m_FlyStartRot = transform.rotation;
		m_FlyTargetWorldPos = ((target != null) ? target.TransformPoint(offset) : m_FlyStartPos);
		m_FlyTargetRotation = ((target != null) ? target.rotation : m_FlyStartRot);
		m_UseFlyTargetYaw = false;
		m_FlyOnComplete = onComplete;
		m_FlyFadeDuration = fadeDuration;
		m_UsingMainControlEntity = usingMainControlEntity;
	}

	public void StartFly(Vector3 worldPos, float duration, float scale, Action onComplete, float fadeDuration = 0f, Action onArrived = null, float? targetYaw = null)
	{
		StopFollowing();
		m_IsFlying = true;
		m_FlyTargetEntity = null;
		m_FlyTargetWorldPos = worldPos;
		m_UseFlyWorldPos = true;
		m_FlyTargetTransform = null;
		m_FlyDuration = Mathf.Max(duration, 0.01f);
		m_FlyStartScale = transform.localScale;
		m_FlyTargetScale = scale.ToVector3();
		m_FlyElapsed = 0f;
		m_FlyStartPos = transform.position;
		m_FlyStartRot = transform.rotation;
		m_FlyStartEuler = transform.eulerAngles;
		m_FlyTargetRotation = transform.rotation;
		m_UseFlyTargetYaw = targetYaw.HasValue;
		m_FlyTargetYaw = targetYaw.GetValueOrDefault(m_FlyStartEuler.y);
		m_FlyOnComplete = onComplete;
		m_FlyFadeDuration = fadeDuration;
		m_FlyOnArrived = onArrived;
		m_UsingMainControlEntity = false;
	}

	public void Reset()
	{
		StopFlying();
		StopFollowing();
		m_TargetEntity = null;
		m_TargetGameObject = null;
		m_AnimationName = string.Empty;
		m_UseDoTweenFloat = false;
		m_PositionOffset = Vector3.zero;
		m_RotationOffset = Vector3.zero;
		LoadConfigFromTable();
		m_MaxFollowSpeed = 0f;
		m_PosVelocity = Vector3.zero;
		m_RotVelocity = Vector3.zero;
		m_FloatElapsed = 0f;
		m_FlyFadeDuration = 0f;
		m_FlyOnArrived = null;
		m_UsingMainControlEntity = false;
	}

	private void OnEnable()
	{
		if (!m_IsFlying && !m_UseDoTweenFloat)
		{
			PlayAnimation();
		}
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
		Reset();
	}

	private void Update()
	{
		if (m_IsFading && m_FadeClip != null)
		{
			m_FadeClip.OnUpdate(Time.deltaTime);
		}
		else
		{
			if (!m_IsFlying)
			{
				return;
			}
			m_FlyElapsed += Time.deltaTime;
			float num = Mathf.Clamp01(m_FlyElapsed / m_FlyDuration);
			float num2 = EaseInOutCubic(num);
			Vector3 flyTargetPos = GetFlyTargetPos();
			Quaternion flyTargetRot = GetFlyTargetRot();
			transform.position = Vector3.Lerp(m_FlyStartPos, flyTargetPos, num2);
			transform.rotation = GetFlyRotation(flyTargetRot, num2);
			transform.localScale = Vector3.Lerp(m_FlyStartScale, m_FlyTargetScale, num2);
			if (num >= 1f)
			{
				m_IsFlying = false;
				transform.position = flyTargetPos;
				transform.rotation = GetFlyRotation(flyTargetRot, 1f);
				Action flyOnArrived = m_FlyOnArrived;
				m_FlyOnArrived = null;
				flyOnArrived?.Invoke();
				if (m_FlyFadeDuration > 0f)
				{
					StartFlyFadeOut();
					return;
				}
				Action flyOnComplete = m_FlyOnComplete;
				m_FlyOnComplete = null;
				flyOnComplete?.Invoke();
			}
		}
	}

	private void LateUpdate()
	{
		if (m_IsFollowing && RefreshFollowTarget())
		{
			Transform transform = m_TargetGameObject.transform;
			Vector3 vector = transform.TransformPoint(m_PositionOffset);
			Quaternion target = transform.rotation * Quaternion.Euler(m_RotationOffset);
			Vector3 position = base.transform.position;
			Vector3 current = new Vector3(position.x, 0f, position.z);
			Vector3 target2 = new Vector3(vector.x, 0f, vector.z);
			Vector3 vector2 = Vector3.SmoothDamp(current, target2, ref m_PosVelocity, m_PositionSmoothTime, (m_MaxFollowSpeed > 0f) ? m_MaxFollowSpeed : float.PositiveInfinity, Time.deltaTime);
			float num = 0f;
			if (m_UseDoTweenFloat && m_FloatDuration > 0f)
			{
				m_FloatElapsed += Time.deltaTime;
				num = Mathf.Sin(m_FloatElapsed * MathF.PI * 2f / m_FloatDuration) * m_FloatAmplitude;
			}
			base.transform.position = new Vector3(vector2.x, vector.y + num, vector2.z);
			base.transform.rotation = SmoothDampQuaternion(base.transform.rotation, target, ref m_RotVelocity, m_RotationSmoothTime, Time.deltaTime);
		}
	}

	private static Quaternion SmoothDampQuaternion(Quaternion current, Quaternion target, ref Vector3 velocity, float smoothTime, float deltaTime)
	{
		(target * Quaternion.Inverse(current)).ToAngleAxis(out var angle, out var axis);
		if (angle > 180f)
		{
			angle -= 360f;
		}
		Vector3 b = axis * angle;
		float num = deltaTime / Mathf.Max(smoothTime, 0.0001f);
		float t = 1f - Mathf.Exp((0f - num) * 3f);
		Vector3 vector = Vector3.Lerp(Vector3.zero, b, t);
		velocity = vector / Mathf.Max(deltaTime, 0.0001f);
		Vector3 vector2 = vector.normalized;
		if (vector2 == Vector3.zero)
		{
			vector2 = Vector3.up;
		}
		return Quaternion.AngleAxis(vector.magnitude, vector2) * current;
	}

	private Vector3 GetFlyTargetPos()
	{
		if (m_UseFlyWorldPos)
		{
			return m_FlyTargetWorldPos;
		}
		if (!RefreshFlyTarget())
		{
			return m_FlyTargetWorldPos;
		}
		m_FlyTargetWorldPos = m_FlyTargetTransform.TransformPoint(m_FlyTargetOffset);
		return m_FlyTargetWorldPos;
	}

	private Quaternion GetFlyTargetRot()
	{
		if (m_UseFlyWorldPos)
		{
			return m_FlyTargetRotation;
		}
		if (!RefreshFlyTarget())
		{
			return m_FlyTargetRotation;
		}
		m_FlyTargetRotation = m_FlyTargetTransform.rotation;
		return m_FlyTargetRotation;
	}

	private bool RefreshFollowTarget()
	{
		if (m_TargetEntity == null && !m_UsingMainControlEntity)
		{
			return m_TargetGameObject != null;
		}
		if (!TryResolveEntityTarget(m_TargetEntity, m_UsingMainControlEntity, out var resolvedEntity, out var targetTransform))
		{
			return false;
		}
		GameObject gameObject = targetTransform.gameObject;
		if (m_TargetGameObject != gameObject)
		{
			m_TargetGameObject = gameObject;
			m_PosVelocity = Vector3.zero;
			m_RotVelocity = Vector3.zero;
		}
		m_TargetEntity = resolvedEntity;
		return true;
	}

	private bool RefreshFlyTarget()
	{
		if (m_FlyTargetEntity == null && !m_UsingMainControlEntity)
		{
			return m_FlyTargetTransform != null;
		}
		if (!TryResolveEntityTarget(m_FlyTargetEntity, m_UsingMainControlEntity, out var resolvedEntity, out var targetTransform))
		{
			return false;
		}
		m_FlyTargetEntity = resolvedEntity;
		m_FlyTargetTransform = targetTransform;
		return true;
	}

	private static bool TryResolveEntityTarget(EntityHandle targetEntity, bool usingMainControlEntity, out EntityHandle resolvedEntity, out Transform targetTransform)
	{
		resolvedEntity = targetEntity;
		if (TryGetAvailableEntityTransform(resolvedEntity, out targetTransform))
		{
			return true;
		}
		if (!usingMainControlEntity)
		{
			return false;
		}
		resolvedEntity = EntityManager.ControllingHeroEntity;
		return TryGetAvailableEntityTransform(resolvedEntity, out targetTransform);
	}

	private static bool TryGetAvailableEntityTransform(EntityHandle targetEntity, out Transform targetTransform)
	{
		targetTransform = null;
		if (targetEntity == null || !targetEntity.IsValid())
		{
			return false;
		}
		AliveEntity entity = targetEntity.GetEntity<AliveEntity>();
		if (entity != null && !entity.data.controlProperty.show)
		{
			return false;
		}
		RelativeTransform relativeTransform = targetEntity.entity?.data?.transform;
		if (relativeTransform == null)
		{
			return false;
		}
		GameObject gameObject = relativeTransform.gameObject;
		if (gameObject == null)
		{
			return false;
		}
		targetTransform = gameObject.transform;
		return true;
	}

	private Quaternion GetFlyRotation(Quaternion targetRotation, float progress)
	{
		if (!m_UseFlyTargetYaw)
		{
			return Quaternion.Slerp(m_FlyStartRot, targetRotation, progress);
		}
		float y = Mathf.LerpAngle(m_FlyStartEuler.y, m_FlyTargetYaw, progress);
		return Quaternion.Euler(m_FlyStartEuler.x, y, m_FlyStartEuler.z);
	}

	private void StopFlying()
	{
		m_IsFlying = false;
		m_FlyOnComplete = null;
		m_FlyOnArrived = null;
		m_FlyTargetEntity = null;
		m_FlyTargetTransform = null;
		m_UseFlyTargetYaw = false;
		StopFading();
	}

	private void StopFading()
	{
		m_IsFading = false;
		if (m_FadeClip != null)
		{
			m_FadeClip.ClearFade();
		}
	}

	private void StartFlyFadeOut()
	{
		m_FadeClip = gameObject.GetComponent<FadeClipComponent>();
		if (m_FadeClip == null)
		{
			m_FadeClip = gameObject.AddComponent<FadeClipComponent>();
		}
		Action cb = m_FlyOnComplete;
		m_FlyOnComplete = null;
		m_IsFading = true;
		m_FadeClip.InitFadeComponent((EFadeMode _) =>
		{
			m_IsFading = false;
			cb?.Invoke();
		}, m_FlyFadeDuration);
		m_FadeClip.StartFade(EFadeMode.FadeOut, m_FlyFadeDuration);
	}

	private void StopFollowing()
	{
		m_IsFollowing = false;
	}

	private static float EaseInOutCubic(float t)
	{
		if (!(t < 0.5f))
		{
			return 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
		}
		return 4f * t * t * t;
	}

	private void PlayAnimation()
	{
		if (!string.IsNullOrEmpty(m_AnimationName))
		{
			if (m_Animation == null)
			{
				m_Animation = GetComponent<Animation>();
			}
			if (m_Animation != null)
			{
				m_Animation.Play(m_AnimationName);
			}
		}
	}
}
