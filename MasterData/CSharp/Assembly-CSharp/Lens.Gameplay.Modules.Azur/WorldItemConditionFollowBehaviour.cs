using System;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemConditionFollowBehaviour : WorldItemBehaviourBaseV2WithShadowForceUpdate<WorldItemConditionFollowConfig>
{
	private enum FollowState
	{
		Inactive,
		InitialHiddenWaiting,
		Following
	}

	private const float C_MIN_CHECK_INTERVAL = 0.01f;

	private const float C_MIN_SCALE = 0.001f;

	private const float C_EXPONENTIAL_SETTLE_FACTOR = 4.60517f;

	private const float C_SHADOW_DISTANCE_HYSTERESIS = 1.1f;

	private ulong m_WorldUnitId;

	private WorldUnit m_WorldUnit;

	private FollowState m_FollowState;

	private WorldItemConditionFollowConfig m_ActiveConfig;

	private float m_CheckTimer;

	private Vector3 m_SampledTargetPosition;

	private Vector3 m_SampledPlayerPosition;

	private Vector3 m_OriginalScale;

	private Vector3 m_OriginalPosition;

	private bool m_HasOriginalPosition;

	private Renderer[] m_Renderers = Array.Empty<Renderer>();

	private Collider[] m_Colliders = Array.Empty<Collider>();

	private bool[] m_RendererEnabledStates = Array.Empty<bool>();

	private bool[] m_ColliderEnabledStates = Array.Empty<bool>();

	private float m_LateTickDeltaTime;

	private bool m_HasPendingLateTick;

	private Vector3 m_SmoothedPosition;

	private bool m_IsShadowForceUpdateNear;

	public override void Init(WorldItemDataAggregate dataAggregate)
	{
		base.Init(dataAggregate);
		m_WorldUnitId = ((dataAggregate != null) ? dataAggregate.WorldUnitId : 0);
		m_WorldUnit = ((m_WorldUnitId != 0) ? AzurWorld.worldUnitMgr.GetWorldUnit(m_WorldUnitId) : null);
		m_OriginalScale = transform.localScale;
		m_HasOriginalPosition = m_WorldUnit != null;
		if (m_HasOriginalPosition)
		{
			m_OriginalPosition = m_WorldUnit.GetCurrentPos();
		}
		CacheVisualStates();
	}

	public override void Dispose()
	{
		CleanupFollow();
		m_WorldUnit = null;
		m_WorldUnitId = 0uL;
		m_OriginalPosition = Vector3.zero;
		m_HasOriginalPosition = false;
		base.Dispose();
	}

	protected override void OnPlay(WorldItemConditionFollowConfig config)
	{
		CleanupFollow();
		m_WorldUnit = ((m_WorldUnitId != 0) ? AzurWorld.worldUnitMgr.GetWorldUnit(m_WorldUnitId) : null);
		if (m_WorldUnit == null || config == null)
		{
			m_IsPlaying = false;
			return;
		}
		if (!m_HasOriginalPosition)
		{
			m_OriginalPosition = m_WorldUnit.GetCurrentPos();
			m_HasOriginalPosition = true;
		}
		NormalizeConfig(config);
		m_ActiveConfig = config;
		m_IsPlaying = true;
		m_CheckTimer = 0f;
		m_FollowState = FollowState.InitialHiddenWaiting;
		SetVisualVisible(visible: false);
		WorldItemConditionFollowRegistry.Register(this, m_WorldUnitId);
	}

	protected override void OnTick(float deltaTime)
	{
		if (m_ActiveConfig != null && m_WorldUnit != null)
		{
			m_LateTickDeltaTime = deltaTime;
			m_HasPendingLateTick = true;
		}
	}

	private void LateUpdate()
	{
		if (!m_HasPendingLateTick)
		{
			return;
		}
		m_HasPendingLateTick = false;
		if (m_ActiveConfig != null && m_WorldUnit != null)
		{
			if (m_FollowState == FollowState.InitialHiddenWaiting)
			{
				TickInitialHiddenWaiting(m_LateTickDeltaTime);
			}
			else
			{
				TickSmoothFollowing(m_LateTickDeltaTime);
			}
		}
	}

	protected override void OnStop(string performName)
	{
		CleanupFollow();
	}

	public override void StopAll()
	{
		CleanupFollow();
		m_CurrentPerformName = string.Empty;
	}

	private void TickInitialHiddenWaiting(float deltaTime)
	{
		m_CheckTimer += deltaTime;
		if (!(m_CheckTimer < m_ActiveConfig.checkInterval) && TryCalculatePlayerRelativePosition(out var targetPosition, out var playerPosition))
		{
			m_WorldUnit.SetCurrentPos(targetPosition);
			m_SampledTargetPosition = targetPosition;
			m_SampledPlayerPosition = playerPosition;
			m_SmoothedPosition = targetPosition;
			transform.localScale = m_ActiveConfig.followScale;
			SetFollowVisibleWithoutCollision();
			UpdateShadowForceUpdate(playerPosition, targetPosition);
			m_CheckTimer = 0f;
			m_FollowState = FollowState.Following;
		}
	}

	private void TickSmoothFollowing(float deltaTime)
	{
		m_CheckTimer += deltaTime;
		if (m_CheckTimer >= m_ActiveConfig.checkInterval && TryCalculatePlayerRelativePosition(out var targetPosition, out var playerPosition))
		{
			m_SampledTargetPosition = targetPosition;
			m_SampledPlayerPosition = playerPosition;
			m_CheckTimer = Mathf.Max(0f, m_CheckTimer - m_ActiveConfig.checkInterval);
		}
		if (m_ActiveConfig.returnDuration <= 0f)
		{
			m_SmoothedPosition = m_SampledTargetPosition;
		}
		else
		{
			float value = 1f - Mathf.Exp(-4.60517f * deltaTime / m_ActiveConfig.returnDuration);
			m_SmoothedPosition = Vector3.LerpUnclamped(m_SmoothedPosition, m_SampledTargetPosition, Mathf.Clamp01(value));
		}
		Vector3 currentPos = m_WorldUnit.GetCurrentPos();
		UpdateShadowForceUpdate(m_SampledPlayerPosition, currentPos);
		float num = m_ActiveConfig.minMoveDistance * m_ActiveConfig.minMoveDistance;
		if (!((m_SmoothedPosition - currentPos).sqrMagnitude <= num))
		{
			m_WorldUnit.SetCurrentPos(m_SmoothedPosition);
		}
	}

	private void UpdateShadowForceUpdate(Vector3 playerPosition, Vector3 currentPosition)
	{
		float shadowForceUpdateDistance = m_ActiveConfig.shadowForceUpdateDistance;
		float num = shadowForceUpdateDistance * 1.1f;
		float num2 = (m_IsShadowForceUpdateNear ? num : shadowForceUpdateDistance);
		bool flag = shadowForceUpdateDistance > 0f && (currentPosition - playerPosition).sqrMagnitude <= num2 * num2;
		if (flag != m_IsShadowForceUpdateNear)
		{
			m_IsShadowForceUpdateNear = flag;
			if (flag)
			{
				TryEnableEngineShadowForceUpdate();
			}
			else
			{
				TryDisableEngineShadowForceUpdate();
			}
		}
	}

	private bool TryCalculatePlayerRelativePosition(out Vector3 targetPosition, out Vector3 playerPosition)
	{
		targetPosition = Vector3.zero;
		playerPosition = Vector3.zero;
		Transform transform = (EntityManager.ControllingHeroEntity?.GetEntity<AliveEntity>())?.model?.transform;
		if (transform == null)
		{
			return false;
		}
		playerPosition = transform.position;
		Quaternion quaternion = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
		targetPosition = playerPosition + quaternion * m_ActiveConfig.relativeOffset;
		return true;
	}

	private void CacheVisualStates()
	{
		m_Renderers = GetComponentsInChildren<Renderer>(includeInactive: true);
		m_Colliders = GetComponentsInChildren<Collider>(includeInactive: true);
		m_RendererEnabledStates = new bool[m_Renderers.Length];
		m_ColliderEnabledStates = new bool[m_Colliders.Length];
		for (int i = 0; i < m_Renderers.Length; i++)
		{
			m_RendererEnabledStates[i] = m_Renderers[i] != null && m_Renderers[i].enabled;
		}
		for (int j = 0; j < m_Colliders.Length; j++)
		{
			m_ColliderEnabledStates[j] = m_Colliders[j] != null && m_Colliders[j].enabled;
		}
	}

	private void SetVisualVisible(bool visible)
	{
		for (int i = 0; i < m_Renderers.Length; i++)
		{
			if (m_Renderers[i] != null)
			{
				m_Renderers[i].enabled = visible && m_RendererEnabledStates[i];
			}
		}
		for (int j = 0; j < m_Colliders.Length; j++)
		{
			if (m_Colliders[j] != null)
			{
				m_Colliders[j].enabled = visible && m_ColliderEnabledStates[j];
			}
		}
	}

	private void SetFollowVisibleWithoutCollision()
	{
		for (int i = 0; i < m_Renderers.Length; i++)
		{
			if (m_Renderers[i] != null)
			{
				m_Renderers[i].enabled = m_RendererEnabledStates[i];
			}
		}
		for (int j = 0; j < m_Colliders.Length; j++)
		{
			if (m_Colliders[j] != null)
			{
				m_Colliders[j].enabled = false;
			}
		}
	}

	private void CleanupFollow()
	{
		WorldItemConditionFollowRegistry.Unregister(this);
		m_IsPlaying = false;
		m_FollowState = FollowState.Inactive;
		m_ActiveConfig = null;
		m_CheckTimer = 0f;
		m_SampledTargetPosition = Vector3.zero;
		m_SampledPlayerPosition = Vector3.zero;
		m_LateTickDeltaTime = 0f;
		m_HasPendingLateTick = false;
		m_SmoothedPosition = Vector3.zero;
		m_IsShadowForceUpdateNear = false;
		TryDisableEngineShadowForceUpdate();
		transform.localScale = m_OriginalScale;
		SetVisualVisible(visible: true);
	}

	internal void ReturnToOriginalPositionAfterReplaced()
	{
		if (m_WorldUnit != null && m_HasOriginalPosition)
		{
			m_WorldUnit.SetCurrentPos(m_OriginalPosition);
		}
		CleanupFollow();
		m_CurrentPerformName = string.Empty;
	}

	private static void NormalizeConfig(WorldItemConditionFollowConfig config)
	{
		config.checkInterval = Mathf.Max(0.01f, config.checkInterval);
		config.returnDuration = Mathf.Max(0f, config.returnDuration);
		config.minMoveDistance = Mathf.Max(0f, config.minMoveDistance);
		config.shadowForceUpdateDistance = Mathf.Max(0f, config.shadowForceUpdateDistance);
		config.followScale = ClampScale(config.followScale);
	}

	private static Vector3 ClampScale(Vector3 scale)
	{
		scale.x = Mathf.Max(0.001f, scale.x);
		scale.y = Mathf.Max(0.001f, scale.y);
		scale.z = Mathf.Max(0.001f, scale.z);
		return scale;
	}
}
