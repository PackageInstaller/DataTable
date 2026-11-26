using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class AirWallRendererComponent : AzurUnitComponent, IUnitComponentWorldUpdate, IUnitBaseUpdate<IUnitComponentWorldUpdate>, IWorldUnitUpdateOwner
{
	private const float DEFAULT_CHECK_DISTANCE = 0.1f;

	private const float DEFAULT_COOLDOWN_TIME = 2f;

	private const float DEFAULT_EFFECT_DURATION = 2f;

	private float m_CheckDistance = 0.1f;

	private RaycastHit[] m_CheckColliders = new RaycastHit[4];

	private CollisionAirWall m_CollisionUnit;

	private CommonAirWall m_CommonWorldUnit;

	private bool m_IsProcessing;

	private float m_CooldownTime = 2f;

	private float m_CurrentCooldown;

	private string m_EffectMediaPackName = "21_0047";

	private float m_EffectDuration = 2f;

	private RaycastHit? m_LastCollisionHit;

	private Vector3 m_AccurateCollisionNormal = Vector3.zero;

	private GameObject m_CollisionMarker;

	bool IUnitComponentWorldUpdate.FollowOwnerUpdateLod => true;

	protected override void OnCreate()
	{
	}

	public void Init()
	{
		if (m_Target is CollisionAirWall collisionUnit)
		{
			m_CollisionUnit = collisionUnit;
		}
		if (m_Target is CommonAirWall commonWorldUnit)
		{
			m_CommonWorldUnit = commonWorldUnit;
		}
		if (m_CollisionUnit == null && m_CommonWorldUnit == null)
		{
			Debug.LogError("AirWallRendererComponent: m_WorldUnit is null");
		}
		else
		{
			SetMeshRenderer();
		}
	}

	private void SetMeshRenderer()
	{
		if (m_CollisionUnit != null && m_CollisionUnit.worldInstance != null)
		{
			IModel component = m_CollisionUnit.worldInstance.GetComponent<IModel>();
			List<MeshRenderer> list = AzurCollectionPool<List<MeshRenderer>, MeshRenderer>.Get();
			component.Gets(ref list);
			foreach (MeshRenderer item in list)
			{
				item.enabled = false;
			}
		}
		if (m_CommonWorldUnit == null || !(m_CommonWorldUnit.worldInstance != null))
		{
			return;
		}
		IModel component2 = m_CommonWorldUnit.worldInstance.GetComponent<IModel>();
		List<MeshRenderer> list2 = AzurCollectionPool<List<MeshRenderer>, MeshRenderer>.Get();
		component2.Gets(ref list2);
		foreach (MeshRenderer item2 in list2)
		{
			item2.enabled = false;
		}
	}

	protected override void OnDispose()
	{
		m_CollisionUnit = null;
		m_CommonWorldUnit = null;
		m_CheckColliders = null;
		DestroyCollisionMarker();
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		base.OnWorldUpdate(deltaTime);
		if (m_IsProcessing)
		{
			m_CurrentCooldown -= deltaTime;
			if (m_CurrentCooldown <= 0f)
			{
				m_IsProcessing = false;
				m_CurrentCooldown = 0f;
			}
		}
		else if (CheckPlayerEntityCollision())
		{
			PlayEffectAtCollisionPoint();
		}
	}

	private string GetEffectMediaPackName(int spawnerId)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			return "";
		}
		return data.GetExpandParam("effectMediaPackName") ?? "";
	}

	private bool CheckPlayerEntityCollision()
	{
		if (EntityManager.ControllingEntity == null || !EntityManager.ControllingEntity.IsValid())
		{
			return false;
		}
		if (!(EntityManager.ControllingEntity.entity is AliveEntity { transform: not null } aliveEntity))
		{
			return false;
		}
		if (aliveEntity.characterMovement == null)
		{
			return false;
		}
		if (GetAirTransform() == null)
		{
			return false;
		}
		Vector3[] array = new Vector3[4]
		{
			aliveEntity.transform.forward,
			-aliveEntity.transform.forward,
			aliveEntity.transform.right,
			-aliveEntity.transform.right
		};
		RaycastHit value = default;
		bool flag = false;
		int num = 1537;
		float maxDistance = 0.15f;
		foreach (Vector3 offset in array)
		{
			int num2 = aliveEntity.characterMovement.RaycastCapsuleNonAlloc(offset, m_CheckColliders, num, maxDistance, 0.1f);
			for (int j = 0; j < num2; j++)
			{
				RaycastHit raycastHit = m_CheckColliders[j];
				if (raycastHit.collider != null && CheckAirTransform(raycastHit.collider.transform.parent) && (!flag || raycastHit.distance < value.distance))
				{
					value = raycastHit;
					flag = true;
				}
			}
		}
		if (flag)
		{
			m_LastCollisionHit = value;
			return true;
		}
		m_LastCollisionHit = null;
		m_AccurateCollisionNormal = Vector3.zero;
		HideCollisionMarker();
		return false;
	}

	private void PlayEffectAtCollisionPoint()
	{
		if (!string.IsNullOrEmpty(m_EffectMediaPackName) && EntityManager.ControllingEntity != null && EntityManager.ControllingEntity.IsValid() && EntityManager.ControllingEntity.entity is AliveEntity { transform: not null } aliveEntity && m_LastCollisionHit.HasValue)
		{
			Vector3 normal = m_LastCollisionHit.Value.normal;
			Vector3 vector = aliveEntity.transform.position + new Vector3(0f, 1.3f, 0f);
			m_AccurateCollisionNormal = normal;
			if (vector != Vector3.zero && m_CollisionMarker != null)
			{
				m_CollisionMarker.SetActive(value: true);
			}
			Vector3 vector2 = Vector3.ProjectOnPlane(normal, Vector3.up).normalized;
			if (vector2.sqrMagnitude < 0.01f)
			{
				vector2 = Vector3.forward;
			}
			float y = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f;
			Quaternion rot = Quaternion.Euler(90f, y, 0f);
			MediaPackUtility.MediaPackPlayOnPosition(m_EffectMediaPackName, m_EffectDuration, vector, rot);
			m_IsProcessing = true;
			m_CurrentCooldown = m_CooldownTime;
		}
	}

	public void SetCheckDistance(float distance)
	{
		m_CheckDistance = distance;
	}

	public void SetCooldownTime(float cooldown)
	{
		m_CooldownTime = Mathf.Max(0.1f, cooldown);
	}

	public void SetEffectMediaPackName(string effectName)
	{
		m_EffectMediaPackName = effectName;
	}

	public void SetEffectDuration(float duration)
	{
		m_EffectDuration = Mathf.Max(0.1f, duration);
	}

	private Transform GetAirTransform()
	{
		if (m_CollisionUnit != null && m_CollisionUnit.worldInstance != null)
		{
			return m_CollisionUnit.worldInstance.transform;
		}
		if (m_CommonWorldUnit != null && m_CommonWorldUnit.worldInstance != null)
		{
			return m_CommonWorldUnit.worldInstance.transform;
		}
		return null;
	}

	private bool CheckAirTransform(Transform trans)
	{
		if (trans == null)
		{
			return false;
		}
		if (trans == AzurWorld.Instance.GetWorldNode("[Node-Preparing]"))
		{
			return false;
		}
		if (trans == GetAirTransform())
		{
			return true;
		}
		return CheckAirTransform(trans.parent);
	}

	private void UpdateCollisionMarker(Vector3 position, Vector3 normal)
	{
		if (m_CollisionMarker == null)
		{
			m_CollisionMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			m_CollisionMarker.name = "AirWallCollisionMarker";
			m_CollisionMarker.transform.localScale = Vector3.one * 0.2f;
			Renderer component = m_CollisionMarker.GetComponent<Renderer>();
			if (component != null)
			{
				Material material = new Material(Shader.Find("Standard"));
				material.color = Color.red;
				component.material = material;
			}
			Collider component2 = m_CollisionMarker.GetComponent<Collider>();
			if (component2 != null)
			{
				Object.Destroy(component2);
			}
		}
		m_CollisionMarker.transform.position = position;
		m_CollisionMarker.SetActive(value: true);
		if (normal.sqrMagnitude > 0.01f)
		{
			m_CollisionMarker.transform.rotation = Quaternion.LookRotation(normal);
		}
	}

	private void HideCollisionMarker()
	{
		if (m_CollisionMarker != null)
		{
			m_CollisionMarker.SetActive(value: false);
		}
	}

	private void DestroyCollisionMarker()
	{
		if (m_CollisionMarker != null)
		{
			Object.Destroy(m_CollisionMarker);
			m_CollisionMarker = null;
		}
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentWorldUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame(shouldCheckDirty: false, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentWorldUpdate>.Update(in UpdateContext context)
	{
		OnWorldUpdate(context.deltaTime);
	}
}
