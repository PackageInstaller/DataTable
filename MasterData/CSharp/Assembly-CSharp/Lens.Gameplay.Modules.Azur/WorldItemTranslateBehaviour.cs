using System.Collections.Generic;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemTranslateBehaviour : WorldItemBehaviourBaseV2WithShadowForceUpdate<WorldItemTranslateConfig>
{
	private const float ReachDistance = 0.001f;

	[SerializeField]
	private List<WorldItemTranslatePathPoint> m_PathPoints = new List<WorldItemTranslatePathPoint>();

	[SerializeField]
	private float m_MaxSpeedMeterPerSecond = 1f;

	[SerializeField]
	private float m_AccelerationMeterPerSecondSquared = 5f;

	[SerializeField]
	private bool m_IsPlatformMove;

	[SerializeField]
	private Rigidbody m_Rigidbody;

	private float m_CurrentPathProgress;

	private float m_StartPathProgress;

	private float m_TargetPathProgress;

	private int m_MoveDirection;

	private float m_MaxSpeed;

	private float m_Acceleration;

	private bool m_EnableEarlyDeceleration;

	private float m_TotalPathDistance;

	private float m_CurrentMoveSpeed;

	public override bool NeedPreTick => m_IsPlatformMove;

	private void OnIsPlatformMoveChanged()
	{
		if (m_IsPlatformMove)
		{
			if (m_Rigidbody == null)
			{
				m_Rigidbody = gameObject.GetOrAddComponent<Rigidbody>();
			}
			m_Rigidbody.isKinematic = true;
			m_Rigidbody.useGravity = false;
		}
		else
		{
			Object.DestroyImmediate(m_Rigidbody);
			m_Rigidbody = null;
		}
	}

	public override void Init(WorldItemDataAggregate dataAggregate)
	{
		base.Init(dataAggregate);
		m_CurrentPathProgress = FindClosestProgressOnPath(transform.localPosition);
		transform.localPosition = GetPositionByProgress(m_CurrentPathProgress);
	}

	protected override void OnPlay(WorldItemTranslateConfig config)
	{
		if (!TryPrepareRoute(config))
		{
			StopAll();
			return;
		}
		m_IsPlaying = true;
		m_PassTime = 0f;
		TryEnableEngineShadowForceUpdate();
	}

	protected override void OnPreTick(float deltaTime)
	{
		if (m_IsPlatformMove)
		{
			TickMovement(deltaTime);
		}
	}

	protected override void OnTick(float deltaTime)
	{
		if (!m_IsPlatformMove)
		{
			TickMovement(deltaTime);
		}
	}

	private void TickMovement(float deltaTime)
	{
		if (m_MaxSpeed <= 0f)
		{
			return;
		}
		float num = CalculatePathDistance(m_CurrentPathProgress, m_TargetPathProgress);
		if (num <= 0.001f)
		{
			CompleteMovement();
			return;
		}
		float num2 = m_MaxSpeed;
		if (m_EnableEarlyDeceleration && m_Acceleration > 0f)
		{
			float b = Mathf.Sqrt(Mathf.Max(0f, 2f * m_Acceleration * num));
			num2 = Mathf.Min(num2, b);
		}
		if (m_Acceleration > 0f)
		{
			m_CurrentMoveSpeed = Mathf.MoveTowards(m_CurrentMoveSpeed, num2, m_Acceleration * deltaTime);
		}
		else
		{
			m_CurrentMoveSpeed = num2;
		}
		m_CurrentMoveSpeed = Mathf.Clamp(m_CurrentMoveSpeed, 0f, m_MaxSpeed);
		float num3 = m_CurrentMoveSpeed * deltaTime;
		if (num3 >= num - 1E-05f)
		{
			CompleteMovement();
			return;
		}
		m_CurrentPathProgress = GetProgressAfterDistance(m_CurrentPathProgress, m_TargetPathProgress, num3, m_MoveDirection);
		Vector3 positionByProgress = GetPositionByProgress(m_CurrentPathProgress);
		if (m_IsPlatformMove && (bool)m_Rigidbody)
		{
			m_Rigidbody.position = transform.parent.TransformPoint(positionByProgress);
		}
		transform.localPosition = positionByProgress;
		m_PassTime += deltaTime;
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (!TryGetPerform(performName, out var perform))
		{
			return;
		}
		m_CurrentPerformName = perform.performanceName;
		if (!Mathf.Approximately(normalizedTime, 0f) && !Mathf.Approximately(normalizedTime, 1f))
		{
			return;
		}
		if (!TryPrepareRoute(perform))
		{
			m_IsPlaying = false;
			m_CurrentMoveSpeed = 0f;
			if (Mathf.Approximately(normalizedTime, 1f))
			{
				m_PassTime = m_Duration;
			}
			TryDisableEngineShadowForceUpdate();
		}
		else if (Mathf.Approximately(normalizedTime, 0f))
		{
			m_IsPlaying = false;
			m_CurrentPathProgress = m_StartPathProgress;
			Vector3 positionByProgress = GetPositionByProgress(m_CurrentPathProgress);
			if (m_IsPlatformMove && (bool)m_Rigidbody)
			{
				m_Rigidbody.position = transform.parent.TransformPoint(positionByProgress);
			}
			transform.localPosition = positionByProgress;
			m_PassTime = 0f;
			m_CurrentMoveSpeed = 0f;
			TryDisableEngineShadowForceUpdate();
		}
		else if (Mathf.Approximately(normalizedTime, 1f))
		{
			m_PassTime = m_Duration;
			CompleteMovement();
		}
	}

	public override void Pause()
	{
		m_IsPlaying = false;
	}

	public override void Resume()
	{
		if (!string.IsNullOrEmpty(m_CurrentPerformName) && !IsReachTargetProgress())
		{
			m_IsPlaying = true;
		}
	}

	protected override void OnStop(string performName)
	{
		TryDisableEngineShadowForceUpdate();
	}

	public override void StopAll()
	{
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
		m_PassTime = 0f;
		m_Duration = 0f;
		m_TotalPathDistance = 0f;
		m_CurrentMoveSpeed = 0f;
		TryDisableEngineShadowForceUpdate();
	}

	private bool TryPrepareRoute(WorldItemTranslateConfig config)
	{
		if (m_PathPoints == null || m_PathPoints.Count == 0)
		{
			return false;
		}
		m_MaxSpeed = Mathf.Max(0f, m_MaxSpeedMeterPerSecond);
		m_Acceleration = Mathf.Max(0f, m_AccelerationMeterPerSecondSquared);
		if (m_MaxSpeed <= 0f)
		{
			return false;
		}
		m_CurrentPathProgress = FindClosestProgressOnPath(transform.localPosition);
		transform.localPosition = GetPositionByProgress(m_CurrentPathProgress);
		m_StartPathProgress = m_CurrentPathProgress;
		m_TargetPathProgress = Mathf.Clamp(config.targetPointIndex, 0, m_PathPoints.Count - 1);
		m_MoveDirection = ((m_TargetPathProgress >= m_StartPathProgress) ? 1 : (-1));
		m_EnableEarlyDeceleration = config.enableEarlyDeceleration;
		m_TotalPathDistance = CalculatePathDistance(m_StartPathProgress, m_TargetPathProgress);
		if (m_TotalPathDistance <= 0.001f)
		{
			m_CurrentPathProgress = m_TargetPathProgress;
			transform.localPosition = GetPositionByProgress(m_CurrentPathProgress);
			m_Duration = 0f;
			m_CurrentMoveSpeed = 0f;
			return false;
		}
		m_Duration = ((m_MaxSpeed > 0f) ? (m_TotalPathDistance / m_MaxSpeed) : 0f);
		m_PassTime = 0f;
		m_CurrentMoveSpeed = 0f;
		return true;
	}

	private void CompleteMovement()
	{
		m_IsPlaying = false;
		m_CurrentPathProgress = m_TargetPathProgress;
		transform.localPosition = GetPositionByProgress(m_TargetPathProgress);
		m_CurrentMoveSpeed = 0f;
		TryDisableEngineShadowForceUpdate();
	}

	private bool IsReachTargetProgress()
	{
		if (m_MoveDirection < 0)
		{
			return m_CurrentPathProgress <= m_TargetPathProgress + 0.0001f;
		}
		return m_CurrentPathProgress >= m_TargetPathProgress - 0.0001f;
	}

	private float CalculatePathDistance(float startProgress, float endProgress)
	{
		if (Mathf.Approximately(startProgress, endProgress))
		{
			return 0f;
		}
		int num = ((endProgress > startProgress) ? 1 : (-1));
		float num2 = 0f;
		float num3 = startProgress;
		while ((num > 0) ? (num3 < endProgress) : (num3 > endProgress))
		{
			float num4 = ((num > 0) ? Mathf.Min(GetForwardBoundaryProgress(num3), endProgress) : Mathf.Max(GetBackwardBoundaryProgress(num3), endProgress));
			Vector3 positionByProgress = GetPositionByProgress(num3);
			Vector3 positionByProgress2 = GetPositionByProgress(num4);
			num2 += Vector3.Distance(positionByProgress, positionByProgress2);
			if (Mathf.Approximately(num4, num3))
			{
				break;
			}
			num3 = num4;
		}
		return num2;
	}

	private float GetProgressAfterDistance(float startProgress, float endProgress, float distance, int direction)
	{
		if (distance <= 0f)
		{
			return startProgress;
		}
		float num = startProgress;
		float num2 = distance;
		while (num2 > 0f && ((direction > 0) ? (num < endProgress) : (num > endProgress)))
		{
			float num3 = ((direction > 0) ? Mathf.Min(GetForwardBoundaryProgress(num), endProgress) : Mathf.Max(GetBackwardBoundaryProgress(num), endProgress));
			Vector3 positionByProgress = GetPositionByProgress(num);
			Vector3 positionByProgress2 = GetPositionByProgress(num3);
			float num4 = Vector3.Distance(positionByProgress, positionByProgress2);
			if (num4 <= 1E-05f)
			{
				if (Mathf.Approximately(num3, num))
				{
					break;
				}
				num = num3;
				continue;
			}
			if (num2 < num4)
			{
				float t = num2 / num4;
				return Mathf.Lerp(num, num3, t);
			}
			num2 -= num4;
			num = num3;
		}
		return endProgress;
	}

	private float GetForwardBoundaryProgress(float progress)
	{
		float num = Mathf.Ceil(progress);
		if (Mathf.Approximately(num, progress))
		{
			num++;
		}
		return Mathf.Clamp(num, 0f, m_PathPoints.Count - 1);
	}

	private float GetBackwardBoundaryProgress(float progress)
	{
		float num = Mathf.Floor(progress);
		if (Mathf.Approximately(num, progress))
		{
			num--;
		}
		return Mathf.Clamp(num, 0f, m_PathPoints.Count - 1);
	}

	private float FindClosestProgressOnPath(Vector3 position)
	{
		if (m_PathPoints == null || m_PathPoints.Count == 0)
		{
			return 0f;
		}
		if (m_PathPoints.Count == 1)
		{
			return 0f;
		}
		float num = float.MaxValue;
		float result = 0f;
		for (int i = 0; i < m_PathPoints.Count - 1; i++)
		{
			Vector3 vector = m_PathPoints.get_Item(i)?.GetTargetPosition(transform.parent) ?? Vector3.zero;
			Vector3 vector2 = (m_PathPoints.get_Item(i + 1)?.GetTargetPosition(transform.parent) ?? vector) - vector;
			float sqrMagnitude = vector2.sqrMagnitude;
			if (!(sqrMagnitude <= 1E-07f))
			{
				float num2 = Mathf.Clamp01(Vector3.Dot(position - vector, vector2) / sqrMagnitude);
				float sqrMagnitude2 = (vector + vector2 * num2 - position).sqrMagnitude;
				if (sqrMagnitude2 < num)
				{
					num = sqrMagnitude2;
					result = (float)i + num2;
				}
			}
		}
		if (num < float.MaxValue)
		{
			return result;
		}
		int num3 = 0;
		for (int j = 0; j < m_PathPoints.Count; j++)
		{
			float sqrMagnitude3 = ((m_PathPoints.get_Item(j)?.GetTargetPosition(transform.parent) ?? Vector3.zero) - position).sqrMagnitude;
			if (sqrMagnitude3 < num)
			{
				num = sqrMagnitude3;
				num3 = j;
			}
		}
		return num3;
	}

	private Vector3 GetPositionByProgress(float progress)
	{
		if (m_PathPoints == null || m_PathPoints.Count == 0)
		{
			return transform.localPosition;
		}
		float num = Mathf.Clamp(progress, 0f, m_PathPoints.Count - 1);
		int num2 = Mathf.FloorToInt(num);
		int num3 = Mathf.CeilToInt(num);
		Vector3 vector = m_PathPoints.get_Item(num2)?.GetTargetPosition(transform.parent) ?? Vector3.zero;
		if (num2 == num3)
		{
			return vector;
		}
		Vector3 b = m_PathPoints.get_Item(num3)?.GetTargetPosition(transform.parent) ?? vector;
		float t = num - (float)num2;
		return Vector3.LerpUnclamped(vector, b, t);
	}
}
