using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Runtime.Collision;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class LocalWeatherTrigger : MonoBehaviour
{
	public int priority;

	public string weatherTheme;

	[Min(0f)]
	public float fadeRadius;

	public AnimationCurve fadeCurve;

	[Min(0.1f)]
	public float exitCheckInterval = 0.5f;

	private bool entityIsInCollider;

	private Collider m_collider;

	private TriggerCallback m_triggerCallback;

	private bool m_hasPlayerStaying;

	private bool m_hasRegistered;

	private int m_CurrentHeroEntityId = -1;

	private bool m_pendingEnter;

	private bool m_triggerOnceCheck;

	private float m_exitCheckTimer;

	private const ECollisionMask kMask = ECollisionMask.LocalWeather;

	public float lerpPercent { get; private set; }

	private void Start()
	{
		m_triggerCallback = GetComponentInChildren<TriggerCallback>();
		if (m_triggerCallback != null)
		{
			m_collider = m_triggerCallback.collider;
		}
		GameFlow.flowEvent.Listen(EGameFlowEvent.StartScnensOperation, OnStartScnensOperation);
		Register();
		m_triggerOnceCheck = true;
	}

	private void OnDestroy()
	{
		GameFlow.flowEvent.Cancel(EGameFlowEvent.StartScnensOperation, OnStartScnensOperation);
		if (m_hasPlayerStaying)
		{
			DoWeatherTriggerExit();
		}
		Unregister();
		m_triggerOnceCheck = false;
	}

	private void OnEnable()
	{
		m_triggerOnceCheck = true;
	}

	private void Update()
	{
		if (m_triggerOnceCheck && IsWeatherSystemReady())
		{
			CheckPlayerPosition();
			m_triggerOnceCheck = false;
		}
		if (m_pendingEnter && IsWeatherSystemReady())
		{
			m_pendingEnter = false;
			AzurWorld.WeatherMgr.OnTriggerEnter(this);
		}
		CheckPlayerColliderState();
	}

	private void CheckPlayerColliderState()
	{
		m_exitCheckTimer += Time.deltaTime;
		if (m_exitCheckTimer < exitCheckInterval)
		{
			return;
		}
		m_exitCheckTimer = 0f;
		Vector3? heroPosition = GetHeroPosition();
		if (!heroPosition.HasValue)
		{
			return;
		}
		entityIsInCollider = IsInsideCollider(heroPosition.Value);
		if (m_hasPlayerStaying && !entityIsInCollider)
		{
			DoWeatherTriggerExit();
		}
		else if (!m_hasPlayerStaying && entityIsInCollider && IsWeatherSystemReady())
		{
			int controllingHeroEntityId = GetControllingHeroEntityId();
			if (controllingHeroEntityId >= 0)
			{
				m_CurrentHeroEntityId = controllingHeroEntityId;
				CalculateLerpPercent(heroPosition.Value);
				OnPlayerEnter();
			}
		}
	}

	private bool IsInsideCollider(Vector3 position)
	{
		if (m_collider == null)
		{
			return false;
		}
		if (m_collider is SphereCollider sphereCollider)
		{
			return (sphereCollider.transform.InverseTransformPoint(position) - sphereCollider.center).sqrMagnitude <= sphereCollider.radius * sphereCollider.radius;
		}
		if (m_collider is BoxCollider boxCollider)
		{
			Vector3 vector = boxCollider.transform.InverseTransformPoint(position) - boxCollider.center;
			Vector3 vector2 = boxCollider.size * 0.5f;
			if (Mathf.Abs(vector.x) <= vector2.x && Mathf.Abs(vector.y) <= vector2.y)
			{
				return Mathf.Abs(vector.z) <= vector2.z;
			}
			return false;
		}
		return m_collider.bounds.Contains(position);
	}

	private Vector3? GetHeroPosition()
	{
		return (EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>())?.data.GetPosition();
	}

	private void OnStartScnensOperation(EGameFlowEvent id, VarList args)
	{
		if (m_hasPlayerStaying)
		{
			DoWeatherTriggerExit();
		}
	}

	private void Register()
	{
		if (!m_hasRegistered && !(m_triggerCallback == null))
		{
			m_hasRegistered = true;
			m_triggerCallback.AddCollisionProbeEnter(ECollisionMask.LocalWeather, isTrigger: true, OnCollisionProbeEnter);
			m_triggerCallback.AddCollisionProbeStay(ECollisionMask.LocalWeather, isTrigger: true, OnCollisionProbeStay);
			m_triggerCallback.AddCollisionProbeExit(ECollisionMask.LocalWeather, isTrigger: true, OnDetectorExit);
		}
	}

	private void Unregister()
	{
		if (m_hasRegistered && !(m_triggerCallback == null))
		{
			m_hasRegistered = false;
			m_triggerCallback.RemoveCollisionProbeEnter(ECollisionMask.LocalWeather, OnCollisionProbeEnter);
			m_triggerCallback.RemoveCollisionProbeStay(ECollisionMask.LocalWeather, OnCollisionProbeStay);
			m_triggerCallback.RemoveCollisionProbeExit(ECollisionMask.LocalWeather, OnDetectorExit);
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		HandleHeroInRange(probe);
	}

	private void OnCollisionProbeStay(ICollisionProbe probe)
	{
		HandleHeroInRange(probe);
	}

	private void HandleHeroInRange(ICollisionProbe probe)
	{
		if ((probe.kMask & ECollisionMask.LocalWeather) == 0)
		{
			return;
		}
		int entityIdFromProbe = GetEntityIdFromProbe(probe);
		if (entityIdFromProbe >= 0 && IsCurrentControllingHero(entityIdFromProbe))
		{
			float4 probe2 = probe.GetProbe();
			Vector3 position = new Vector3(probe2.x, probe2.y, probe2.z);
			CalculateLerpPercent(position);
			if (!m_hasPlayerStaying)
			{
				OnPlayerEnter();
			}
			m_CurrentHeroEntityId = entityIdFromProbe;
		}
	}

	private void OnDetectorExit(ICollisionProbe probe)
	{
		if (IsInStory() || (probe.kMask & ECollisionMask.LocalWeather) == 0)
		{
			return;
		}
		int entityIdFromProbe = GetEntityIdFromProbe(probe);
		if (entityIdFromProbe >= 0 && entityIdFromProbe == m_CurrentHeroEntityId)
		{
			int controllingHeroEntityId = GetControllingHeroEntityId();
			if (controllingHeroEntityId >= 0 && controllingHeroEntityId != entityIdFromProbe)
			{
				m_CurrentHeroEntityId = controllingHeroEntityId;
			}
			else
			{
				DoWeatherTriggerExit();
			}
		}
	}

	private void CheckPlayerPosition()
	{
		Vector3? heroPosition = GetHeroPosition();
		if (heroPosition.HasValue && IsInsideCollider(heroPosition.Value))
		{
			int entityId = EntityManager.ControllingHeroEntity.entity.data.entityId;
			m_CurrentHeroEntityId = entityId;
			CalculateLerpPercent(heroPosition.Value, immediately: true);
			if (!m_hasPlayerStaying)
			{
				OnPlayerEnter();
			}
		}
	}

	private static int GetEntityIdFromProbe(ICollisionProbe probe)
	{
		if (probe is IEntityCollisionProbe { entityHandle: not null } entityCollisionProbe && entityCollisionProbe.entityHandle.IsValid())
		{
			return entityCollisionProbe.entityHandle.entity.data.entityId;
		}
		if (probe is LocalWeatherProbe { entityHandle: not null } localWeatherProbe && localWeatherProbe.entityHandle.IsValid())
		{
			return localWeatherProbe.entityHandle.entity.data.entityId;
		}
		return -1;
	}

	private static bool IsCurrentControllingHero(int entityId)
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			return false;
		}
		return controllingHeroEntity.entity.data.entityId == entityId;
	}

	private static int GetControllingHeroEntityId()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			return -1;
		}
		return controllingHeroEntity.entity.data.entityId;
	}

	private bool IsWeatherSystemReady()
	{
		if (AzurWorld.WeatherMgr == null || !Singleton<RealWeather>.isInstanced)
		{
			return false;
		}
		RealWeatherController currentWeatherController = RealWeather.getCurrentWeatherController();
		if (currentWeatherController == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(weatherTheme) && !currentWeatherController.HasTheme(weatherTheme))
		{
			return false;
		}
		return true;
	}

	private static bool IsInStory()
	{
		if (AzurWorld.StoryMgr != null)
		{
			return AzurWorld.StoryMgr.IsPlaying;
		}
		return false;
	}

	private void OnPlayerEnter()
	{
		m_hasPlayerStaying = true;
		m_exitCheckTimer = 0f;
		if (IsWeatherSystemReady())
		{
			m_pendingEnter = false;
			AzurWorld.WeatherMgr.OnTriggerEnter(this);
		}
		else
		{
			m_pendingEnter = true;
		}
	}

	private void DoWeatherTriggerExit()
	{
		m_hasPlayerStaying = false;
		m_CurrentHeroEntityId = -1;
		m_pendingEnter = false;
		lerpPercent = 0f;
		if (AzurWorld.WeatherMgr != null)
		{
			AzurWorld.WeatherMgr.OnTriggerExit(this);
		}
	}

	private void CalculateLerpPercent(Vector3 position, bool immediately = false)
	{
		if ((fadeRadius <= 0.01f) | immediately)
		{
			lerpPercent = 1f;
			return;
		}
		if (m_collider == null)
		{
			lerpPercent = 1f;
			return;
		}
		Vector3 playerLocalPos = m_collider.transform.InverseTransformPoint(position);
		if (m_collider is SphereCollider collider)
		{
			CalculateSphere(collider, playerLocalPos);
		}
		else if (m_collider is BoxCollider collider2)
		{
			CalculateBox(collider2, playerLocalPos);
		}
		else
		{
			lerpPercent = 1f;
		}
		if (fadeCurve != null)
		{
			lerpPercent = fadeCurve.Evaluate(lerpPercent);
		}
	}

	private void CalculateSphere(SphereCollider collider, Vector3 playerLocalPos)
	{
		float radius = collider.radius;
		float magnitude = playerLocalPos.magnitude;
		lerpPercent = Mathf.Clamp01((radius - magnitude) / fadeRadius);
	}

	private void CalculateBox(BoxCollider collider, Vector3 playerLocalPos)
	{
		float num = collider.size.x * 0.5f - Mathf.Abs(playerLocalPos.x);
		float num2 = collider.size.y * 0.5f - Mathf.Abs(playerLocalPos.y);
		float num3 = collider.size.z * 0.5f - Mathf.Abs(playerLocalPos.z);
		float num4 = Mathf.Min(num, num2, num3);
		lerpPercent = Mathf.Clamp01(num4 / fadeRadius);
	}
}
