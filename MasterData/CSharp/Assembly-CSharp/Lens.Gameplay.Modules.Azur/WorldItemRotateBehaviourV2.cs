using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemRotateBehaviourV2 : WorldItemBehaviourBaseV2WithShadowForceUpdate<WorldItemRotateConfig>
{
	[SerializeField]
	private bool m_IsPlatformMove;

	[SerializeField]
	private Rigidbody m_Rigidbody;

	private Quaternion m_StartRotation;

	private Quaternion m_TargetRotation;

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

	private void SetLocalRotation(Quaternion rotation)
	{
		transform.localRotation = rotation;
		if (m_IsPlatformMove && (bool)m_Rigidbody)
		{
			m_Rigidbody.rotation = transform.rotation;
		}
	}

	private void RotateLocal(Vector3 axis, float angle)
	{
		transform.Rotate(axis, angle);
		if (m_IsPlatformMove && (bool)m_Rigidbody)
		{
			m_Rigidbody.rotation = transform.rotation;
		}
	}

	protected override void OnPlay(WorldItemRotateConfig config)
	{
		m_PassTime = 0f;
		m_StartRotation = transform.localRotation;
		switch (config.rotateType)
		{
		case EWorldItemRotationType.AbsoluteAngle:
			m_TargetRotation = Quaternion.Euler(config.rotateAngle * config.rotateAxis);
			m_Duration = ((config.speed > 0f) ? (Quaternion.Angle(m_StartRotation, m_TargetRotation) / config.speed) : 0f);
			break;
		case EWorldItemRotationType.RelativeAngle:
			m_TargetRotation = m_StartRotation * Quaternion.Euler(config.rotateAngle * config.rotateAxis);
			m_Duration = ((config.speed > 0f) ? (Mathf.Abs(config.rotateAngle) / config.speed) : 0f);
			break;
		case EWorldItemRotationType.FixedTime:
			m_Duration = config.rotateTime;
			break;
		case EWorldItemRotationType.Infinite:
			m_Duration = float.MaxValue;
			break;
		}
		TryEnableEngineShadowForceUpdate();
	}

	protected override void OnPreTick(float deltaTime)
	{
		if (m_IsPlatformMove)
		{
			TickRotation(deltaTime);
		}
	}

	protected override void OnTick(float deltaTime)
	{
		if (!m_IsPlatformMove)
		{
			TickRotation(deltaTime);
		}
	}

	private void TickRotation(float deltaTime)
	{
		if (!TryGetPerform(m_CurrentPerformName, out var perform))
		{
			return;
		}
		float passTime = m_PassTime;
		m_PassTime += deltaTime;
		switch (perform.rotateType)
		{
		case EWorldItemRotationType.Infinite:
			RotateLocal(perform.rotateAxis, perform.speed * deltaTime);
			break;
		case EWorldItemRotationType.FixedTime:
			if (passTime < perform.rotateTime)
			{
				float num = deltaTime;
				if (m_PassTime >= perform.rotateTime)
				{
					num = perform.rotateTime - passTime;
				}
				RotateLocal(perform.rotateAxis, perform.speed * num);
			}
			if (m_PassTime >= perform.rotateTime)
			{
				CompleteRotation(perform);
			}
			break;
		case EWorldItemRotationType.RelativeAngle:
		case EWorldItemRotationType.AbsoluteAngle:
		{
			Quaternion localRotation = Quaternion.RotateTowards(transform.localRotation, m_TargetRotation, perform.speed * deltaTime);
			SetLocalRotation(localRotation);
			if (Quaternion.Angle(transform.localRotation, m_TargetRotation) < 0.01f)
			{
				CompleteRotation(perform);
			}
			break;
		}
		}
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (!TryGetPerform(performName, out var perform))
		{
			return;
		}
		m_CurrentPerformName = perform.performanceName;
		if (Mathf.Approximately(normalizedTime, 0f) || Mathf.Approximately(normalizedTime, 1f))
		{
			m_StartRotation = transform.localRotation;
			switch (perform.rotateType)
			{
			case EWorldItemRotationType.AbsoluteAngle:
				m_TargetRotation = Quaternion.Euler(perform.rotateAngle * perform.rotateAxis);
				break;
			case EWorldItemRotationType.RelativeAngle:
				m_TargetRotation = m_StartRotation * Quaternion.Euler(perform.rotateAngle * perform.rotateAxis);
				break;
			}
			if (Mathf.Approximately(normalizedTime, 0f))
			{
				m_IsPlaying = false;
				m_PassTime = 0f;
				TryDisableEngineShadowForceUpdate();
			}
			else if (Mathf.Approximately(normalizedTime, 1f))
			{
				m_PassTime = m_Duration;
				CompleteRotation(perform);
			}
		}
	}

	public override void Pause()
	{
		m_IsPlaying = false;
	}

	public override void Resume()
	{
		if (!string.IsNullOrEmpty(m_CurrentPerformName))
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
		TryDisableEngineShadowForceUpdate();
	}

	private void CompleteRotation(WorldItemRotateConfig config)
	{
		m_IsPlaying = false;
		if (config.rotateType == EWorldItemRotationType.AbsoluteAngle || config.rotateType == EWorldItemRotationType.RelativeAngle)
		{
			SetLocalRotation(m_TargetRotation);
		}
		TryDisableEngineShadowForceUpdate();
	}
}
