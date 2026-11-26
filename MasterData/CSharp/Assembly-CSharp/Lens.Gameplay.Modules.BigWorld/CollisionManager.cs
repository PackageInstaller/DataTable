using System;
using System.Collections.Generic;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class CollisionManager : Singleton<CollisionManager>
{
	private static Collider[] m_colliderCastBuffer = new Collider[256];

	private static RaycastHit[] m_raycastHitBuffer = new RaycastHit[64];

	private static List<CollisionInfo> m_tempRaycastResult = new List<CollisionInfo>();

	private Dictionary<Collider, PreciseCollisionAttribute> m_colliderMap = new Dictionary<Collider, PreciseCollisionAttribute>();

	private static Dictionary<int, colliderSortResult> m_colliderByEntityResult = new Dictionary<int, colliderSortResult>();

	private static List<CollisionInfo> performanceCollisionInfos = new List<CollisionInfo>();

	private static List<Collider> m_homeColliders = new List<Collider>();

	private static LayerMask m_colliderCharacterLayerMask = -2147483520;

	private static LayerMask m_colliderSpecialHitLayerMask = 69206528;

	private static Dictionary<int, CollisionDefinitionData> m_initiativeList;

	private static float[] heightCollection = new float[2] { 0.5f, 2.5f };

	private static bool _layerMaskCache = false;

	private static int _layerMask = 0;

	private const string KIBO_PROCESS_RAY_CASTHIT = "KiboProcessRayCastHit";

	public override void ExitGame()
	{
		base.ExitGame();
		for (int i = 0; i < m_colliderCastBuffer.Length; i++)
		{
			m_colliderCastBuffer[i] = null;
		}
		m_tempRaycastResult.Clear();
		m_colliderMap.Clear();
		base.Reset();
	}

	public static void Raycast(LineRaycast raycast, List<RaycastHit> colliders, bool drawDebug = false)
	{
		m_tempRaycastResult.Clear();
		int num = (int)m_colliderCharacterLayerMask | (int)m_colliderSpecialHitLayerMask;
		Raycast(raycast, colliders, num);
		if (drawDebug && Macro.displayCollisionCheckBox)
		{
			VisualizeDebugManager.DrawLine(raycast.origin, raycast.origin + raycast.dir.normalized * raycast.maxDistance, Color.red, 3f);
		}
	}

	public static void Raycast(LineRaycast raycast, List<RaycastHit> colliders, LayerMask layerMask)
	{
		using (new ProfilerScopeName("CollisionManager.Raycast 3"))
		{
			int num = Physics.RaycastNonAlloc(raycast.origin, raycast.dir, m_raycastHitBuffer, raycast.maxDistance, layerMask);
			for (int i = 0; i < num; i++)
			{
				RaycastHit item = m_raycastHitBuffer[i];
				if (GetEntityFromCollider(item.collider).entityHandle == null)
				{
					colliders.Add(item);
				}
			}
		}
	}

	public static bool RaycastAny(LineRaycast raycast, LayerMask layerMask)
	{
		using (new ProfilerScopeName("CollisionManager.RaycastAny"))
		{
			return Physics.RaycastNonAlloc(raycast.origin, raycast.dir, m_raycastHitBuffer, raycast.maxDistance, layerMask) > 0;
		}
	}

	public static List<CollisionInfo> Raycast(LineRaycast raycast, CollisionFilter filter, int layer, List<Collider> colliders = null, bool drawDebug = false)
	{
		m_tempRaycastResult.Clear();
		Raycast(raycast, filter, drawDebug, layer, colliders);
		if (drawDebug && Macro.displayCollisionCheckBox)
		{
			VisualizeDebugManager.DrawLine(raycast.origin, raycast.origin + raycast.dir.normalized * raycast.maxDistance, Color.red, 3f);
		}
		return m_tempRaycastResult;
	}

	public static List<CollisionInfo> Raycast(LineRaycast raycast, CollisionFilter filter, bool drawDebug = false)
	{
		m_tempRaycastResult.Clear();
		int num = (int)m_colliderCharacterLayerMask | (int)m_colliderSpecialHitLayerMask;
		Raycast(raycast, filter, drawDebug, num);
		if (drawDebug && Macro.displayCollisionCheckBox)
		{
			VisualizeDebugManager.DrawLine(raycast.origin, raycast.origin + raycast.dir.normalized * raycast.maxDistance, Color.red, 3f);
		}
		return m_tempRaycastResult;
	}

	public static List<CollisionInfo> CapsuleCast(CapsuleRaycast capsuleRaycast, CollisionFilter filter, Vector3 direction, float distance, LayerMask layerMask)
	{
		using (new ProfilerScopeName("CollisionManager.CapsuleCast"))
		{
			m_tempRaycastResult.Clear();
			int num = Physics.CapsuleCastNonAlloc(capsuleRaycast.point1, capsuleRaycast.point2, capsuleRaycast.radius, direction, m_raycastHitBuffer, distance, layerMask, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < num; i++)
			{
				RaycastHit raycastHit = m_raycastHitBuffer[i];
				Collider collider = raycastHit.collider;
				if (IsValidEntityCollider(filter, collider, out var attribute))
				{
					m_tempRaycastResult.Add(new CollisionInfo
					{
						entity = attribute.entityHandle,
						collider = collider,
						point = raycastHit.point,
						normal = raycastHit.normal,
						collisionType = PreciseCollisionType.Body
					});
				}
			}
			return m_tempRaycastResult;
		}
	}

	public static void Raycast(LineRaycast raycast, CollisionFilter filter, bool drawDebug, LayerMask layerMask, List<Collider> colliders = null)
	{
		using (new ProfilerScopeName("CollisionManager.Raycast 5"))
		{
			int num = Physics.RaycastNonAlloc(raycast.origin, raycast.dir, m_raycastHitBuffer, raycast.maxDistance, layerMask);
			for (int i = 0; i < num; i++)
			{
				RaycastHit raycastHit = m_raycastHitBuffer[i];
				Collider collider = raycastHit.collider;
				colliders?.Add(collider);
				if (IsValidEntityCollider(filter, collider, out var attribute))
				{
					m_tempRaycastResult.Add(new CollisionInfo
					{
						entity = attribute.entityHandle,
						collider = collider,
						point = raycastHit.point,
						collisionType = attribute.collisionType
					});
					if (drawDebug && Macro.displayCollisionCheckBox)
					{
						VisualizeDebugManager.DrawLine(raycast.origin, raycast.origin + raycast.dir.normalized * raycast.maxDistance, Color.red, 3f);
					}
				}
			}
		}
	}

	public static List<CollisionInfo> SphereOverlap(SphereRaycast raycast, CollisionFilter filter, List<Collider> colliders, int layerMask, bool ignoreRepeat = false)
	{
		using (new ProfilerScopeName("CollisionManager.SphereOverlap 5"))
		{
			m_tempRaycastResult.Clear();
			m_colliderByEntityResult.Clear();
			int num = Physics.OverlapSphereNonAlloc(raycast.center, raycast.radius, m_colliderCastBuffer, layerMask);
			colliders?.Clear();
			for (int i = 0; i < num; i++)
			{
				Collider collider = m_colliderCastBuffer[i];
				colliders?.Add(collider);
				if (IsValidEntityCollider(filter, collider, out var attribute))
				{
					if (ignoreRepeat)
					{
						m_tempRaycastResult.Add(new CollisionInfo
						{
							entity = attribute.entityHandle,
							collider = collider,
							point = GetColliderClosestPoint(collider, raycast.center),
							collisionType = attribute.collisionType
						});
						SetPoint(attribute.entityHandle, raycast.center, collider);
					}
					else
					{
						Entity entity = attribute.entityHandle.GetEntity<Entity>();
						FilterCollision(raycast.center, collider, entity.data.entityId);
					}
				}
			}
			ProcessCollision(raycast.center, ignoreRepeat);
			if (Macro.displayCollisionCheckBox)
			{
				VisualizeDebugManager.DrawSphere(raycast.center, raycast.radius, 24, Color.red, 0.03f);
			}
			return m_tempRaycastResult;
		}
	}

	public static List<CollisionInfo> SphereOverlap(SphereRaycast raycast, CollisionFilter filter, bool ignoreRepeat = false, bool drawDebug = true, bool onlyCheckCharacter = false, List<Collider> m_collider = null)
	{
		using (new ProfilerScopeName("CollisionManager.SphereOverlap 2"))
		{
			m_tempRaycastResult.Clear();
			LayerMask layerMask = m_colliderCharacterLayerMask;
			int collidersRecordMask = -1;
			if (!onlyCheckCharacter && !BattleManager.IsInKiBoBattle())
			{
				layerMask = (int)layerMask | (int)m_colliderSpecialHitLayerMask;
				if (m_collider != null)
				{
					collidersRecordMask = m_colliderCharacterLayerMask;
				}
			}
			SphereOverlap(raycast, filter, layerMask, ignoreRepeat, m_collider, collidersRecordMask);
			if (drawDebug && Macro.displayCollisionCheckBox)
			{
				VisualizeDebugManager.DrawSphere(raycast.center, raycast.radius, 24, Color.red, 0.03f);
			}
			return m_tempRaycastResult;
		}
	}

	public static void SphereOverlap(SphereRaycast raycast, CollisionFilter filter, LayerMask layerMask, bool ignoreRepeat = false, List<Collider> colliders = null, int collidersRecordMask = -1)
	{
		using (new ProfilerScopeName("CollisionManager.SphereOverlap 6"))
		{
			m_colliderByEntityResult.Clear();
			int num = Physics.OverlapSphereNonAlloc(raycast.center, raycast.radius, m_colliderCastBuffer, layerMask);
			for (int i = 0; i < num; i++)
			{
				Collider collider = m_colliderCastBuffer[i];
				PreciseCollisionAttribute attribute;
				if (collider.gameObject.layer == 21)
				{
					m_homeColliders.Add(collider);
				}
				else if (IsValidEntityCollider(filter, collider, out attribute))
				{
					if (colliders != null && ShouldRecordCollider(collider.gameObject.layer, collidersRecordMask))
					{
						colliders.Add(collider);
					}
					if (ignoreRepeat)
					{
						m_tempRaycastResult.Add(new CollisionInfo
						{
							entity = attribute.entityHandle,
							collider = collider,
							point = GetColliderClosestPoint(collider, raycast.center),
							collisionType = attribute.collisionType
						});
						SetPoint(attribute.entityHandle, raycast.center, collider);
					}
					else
					{
						Entity entity = attribute.entityHandle.GetEntity<Entity>();
						FilterCollision(raycast.center, collider, entity.data.entityId);
					}
				}
			}
			AzurWorld.HomeMgr.CropModule.OnPlayerAttackCrop();
			ProcessCollision(raycast.center, ignoreRepeat);
		}
	}

	private static bool ShouldRecordCollider(int colliderLayer, int collidersRecordMask)
	{
		if (collidersRecordMask == -1)
		{
			return true;
		}
		int num = 1 << colliderLayer;
		return (collidersRecordMask & num) != 0;
	}

	public static List<CollisionInfo> CapsuleOverlap(CapsuleRaycast raycast, CollisionFilter filter, List<Collider> colliders = null, bool ignoreRepeat = false, bool drawDebug = true, bool onlyCheckCharacter = false)
	{
		using (new ProfilerScopeName("CollisionManager.CapsuleOverlap 2"))
		{
			m_tempRaycastResult.Clear();
			LayerMask layerMask = m_colliderCharacterLayerMask;
			int collidersRecordMask = -1;
			if (!onlyCheckCharacter && !BattleManager.IsInKiBoBattle())
			{
				layerMask = (int)layerMask | (int)m_colliderSpecialHitLayerMask;
				if (colliders != null)
				{
					collidersRecordMask = m_colliderCharacterLayerMask;
				}
			}
			CapsuleOverlap(raycast, filter, layerMask, colliders, ignoreRepeat, collidersRecordMask);
			if (drawDebug && Macro.displayCollisionCheckBox)
			{
				float num = Vector3.Distance(raycast.point1, raycast.point2) + raycast.radius * 2f;
				VisualizeDebugManager.DrawCapsule(Vector3.Lerp(raycast.point1, raycast.point2, 0.5f), Rotation: Quaternion.FromToRotation(Vector3.up, raycast.point1 - raycast.point2), HalfHeight: num / 2f, Radius: raycast.radius, Color: Color.red, LifeTime: 3f);
			}
			return m_tempRaycastResult;
		}
	}

	public static List<CollisionInfo> CapsuleOverlap(CapsuleRaycast raycast, CollisionFilter filter, int layer, List<Collider> colliders = null)
	{
		using (new ProfilerScopeName("CollisionManager.CapsuleOverlap 2"))
		{
			m_tempRaycastResult.Clear();
			CapsuleOverlap(raycast, filter, layer, colliders, false, -1);
			if (Macro.displayCollisionCheckBox)
			{
				float num = Vector3.Distance(raycast.point1, raycast.point2) + raycast.radius * 2f;
				VisualizeDebugManager.DrawCapsule(Vector3.Lerp(raycast.point1, raycast.point2, 0.5f), Rotation: Quaternion.FromToRotation(Vector3.up, raycast.point1 - raycast.point2), HalfHeight: num / 2f, Radius: raycast.radius, Color: Color.red, LifeTime: 3f);
			}
			return m_tempRaycastResult;
		}
	}

	public static void CapsuleOverlap(CapsuleRaycast raycast, CollisionFilter filter, LayerMask layerMask, List<Collider> colliders = null, bool ignoreRepeat = false, int collidersRecordMask = -1)
	{
		using (new ProfilerScopeName("CollisionManager.CapsuleOverlap"))
		{
			m_colliderByEntityResult.Clear();
			int num = Physics.OverlapCapsuleNonAlloc(raycast.point1, raycast.point2, raycast.radius, m_colliderCastBuffer, layerMask);
			colliders?.Clear();
			for (int i = 0; i < num; i++)
			{
				Collider collider = m_colliderCastBuffer[i];
				if (collider.gameObject.layer == 21)
				{
					m_homeColliders.Add(collider);
					continue;
				}
				if (colliders != null && ShouldRecordCollider(collider.gameObject.layer, collidersRecordMask))
				{
					colliders.Add(collider);
				}
				if (IsValidEntityCollider(filter, collider, out var attribute))
				{
					if (ignoreRepeat)
					{
						m_tempRaycastResult.Add(new CollisionInfo
						{
							entity = attribute.entityHandle,
							collider = collider,
							point = GetColliderClosestPoint(collider, raycast.center),
							collisionType = attribute.collisionType
						});
						SetPoint(attribute.entityHandle, raycast.center, collider);
					}
					else
					{
						Entity entity = attribute.entityHandle.GetEntity<Entity>();
						FilterCollision(raycast.center, collider, entity.data.entityId);
					}
				}
			}
			AzurWorld.HomeMgr.CropModule.OnPlayerAttackCrop();
			ProcessCollision(raycast.center, ignoreRepeat);
		}
	}

	public static List<CollisionInfo> BoxOverlap(BoxRaycast raycast, CollisionFilter filter, List<Collider> colliders, int layerMask, bool ignoreRepeat = false)
	{
		using (new ProfilerScopeName("CollisionManager.BoxOverlap"))
		{
			m_tempRaycastResult.Clear();
			m_colliderByEntityResult.Clear();
			int num = Physics.OverlapBoxNonAlloc(raycast.center, raycast.halfExtents, m_colliderCastBuffer, raycast.rot, layerMask);
			colliders?.Clear();
			Vector3 vector = raycast.center - raycast.rot * new Vector3(0f, 0f, raycast.halfExtents.z);
			for (int i = 0; i < num; i++)
			{
				Collider collider = m_colliderCastBuffer[i];
				colliders?.Add(collider);
				if (IsValidEntityCollider(filter, collider, out var attribute))
				{
					if (ignoreRepeat)
					{
						m_tempRaycastResult.Add(new CollisionInfo
						{
							entity = attribute.entityHandle,
							collider = collider,
							point = GetColliderClosestPoint(collider, raycast.center),
							collisionType = attribute.collisionType
						});
						SetPoint(attribute.entityHandle, raycast.center, collider);
					}
					else
					{
						Entity entity = attribute.entityHandle.GetEntity<Entity>();
						FilterCollision(vector, collider, entity.data.entityId);
					}
				}
			}
			ProcessCollision(vector, ignoreRepeat);
			if (Macro.displayCollisionCheckBox)
			{
				VisualizeDebugManager.DrawBox(raycast.center, raycast.rot, raycast.halfExtents * 2f, Color.red, 3f);
			}
			return m_tempRaycastResult;
		}
	}

	private static void SetPoint(EntityHandle entity, Vector3 center, Collider collider)
	{
		Entity entity2 = entity.GetEntity<Entity>();
		if (entity2 != null && entity2.data.collisionProperty != null)
		{
			Vector3 colliderClosestPoint = GetColliderClosestPoint(collider, center);
			Vector3 hitOffset = entity2.data.transform.worldToLocalMatrix.MultiplyPoint3x4(colliderClosestPoint);
			if (collider is CapsuleCollider { height: >=3f })
			{
				hitOffset.y = Mathf.Clamp(hitOffset.y, 0f, 3f);
			}
			entity2.data.collisionProperty.SetHitOffset(hitOffset);
		}
	}

	public static List<CollisionInfo> BoxOverlap(BoxRaycast raycast, CollisionFilter filter, bool ignoreRepeat = false, bool drawDebug = true, bool onlyCheckCharacter = false, List<Collider> m_colliders = null)
	{
		using (new ProfilerScopeName("CollisionManager.BoxOverlap 2"))
		{
			m_tempRaycastResult.Clear();
			LayerMask layerMask = m_colliderCharacterLayerMask;
			int collidersRecordMask = -1;
			if (!onlyCheckCharacter && !BattleManager.IsInKiBoBattle())
			{
				layerMask = (int)layerMask | (int)m_colliderSpecialHitLayerMask;
				if (m_colliders != null)
				{
					collidersRecordMask = m_colliderCharacterLayerMask;
				}
			}
			BoxOverlap(raycast, filter, layerMask, ignoreRepeat, m_colliders, collidersRecordMask);
			if (drawDebug && Macro.displayCollisionCheckBox)
			{
				VisualizeDebugManager.DrawBox(raycast.center, raycast.rot, raycast.halfExtents * 2f, Color.red, 3f);
			}
			return m_tempRaycastResult;
		}
	}

	public static void BoxOverlap(BoxRaycast raycast, CollisionFilter filter, LayerMask layerMask, bool ignoreRepeat = false, List<Collider> colliders = null, int collidersRecordMask = -1)
	{
		using (new ProfilerScopeName("CollisionManager.BoxOverlap"))
		{
			m_colliderByEntityResult.Clear();
			int num = Physics.OverlapBoxNonAlloc(raycast.center, raycast.halfExtents, m_colliderCastBuffer, raycast.rot, layerMask);
			Vector3 vector = raycast.center - raycast.rot * new Vector3(0f, 0f, raycast.halfExtents.z);
			for (int i = 0; i < num; i++)
			{
				Collider collider = m_colliderCastBuffer[i];
				PreciseCollisionAttribute attribute;
				if (collider.gameObject.layer == 21)
				{
					m_homeColliders.Add(collider);
				}
				else if (IsValidEntityCollider(filter, collider, out attribute))
				{
					if (colliders != null && ShouldRecordCollider(collider.gameObject.layer, collidersRecordMask))
					{
						colliders.Add(collider);
					}
					if (ignoreRepeat)
					{
						m_tempRaycastResult.Add(new CollisionInfo
						{
							entity = attribute.entityHandle,
							collider = collider,
							point = GetColliderClosestPoint(collider, raycast.center),
							collisionType = attribute.collisionType
						});
						SetPoint(attribute.entityHandle, raycast.center, collider);
					}
					else
					{
						Entity entity = attribute.entityHandle.GetEntity<Entity>();
						FilterCollision(vector, collider, entity.data.entityId);
					}
				}
			}
			AzurWorld.HomeMgr.CropModule.OnPlayerAttackCrop();
			ProcessCollision(vector, ignoreRepeat);
		}
	}

	[BlackList]
	public static List<CollisionInfo> SectorOverlap(SectorRaycastInfo raycastInfo, CollisionFilter filter, List<Collider> colliders, bool draw = true, bool onlyCheckCharacter = false)
	{
		using (new ProfilerScopeName("CollisionManager.SectorOverlap "))
		{
			List<CollisionInfo> list = CapsuleOverlap(new CapsuleRaycast
			{
				point1 = raycastInfo.botPos,
				point2 = raycastInfo.topPos,
				center = (raycastInfo.botPos + raycastInfo.topPos) / 2f,
				radius = raycastInfo.radius
			}, filter, colliders, ignoreRepeat: true, drawDebug: false, onlyCheckCharacter);
			if (draw && Macro.displayCollisionCheckBox)
			{
				Vector3 axis = raycastInfo.rot * Vector3.up;
				Vector3 vector = raycastInfo.rot * Vector3.forward;
				Vector3 vector2 = Quaternion.AngleAxis((0f - raycastInfo.angle) / 2f, axis) * vector;
				Vector3 vector3 = Quaternion.AngleAxis(raycastInfo.angle / 2f, axis) * vector;
				VisualizeDebugManager.DrawLine(raycastInfo.topPos, raycastInfo.topPos + vector2 * raycastInfo.radius, Color.red, 3f);
				VisualizeDebugManager.DrawLine(raycastInfo.topPos, raycastInfo.topPos + vector3 * raycastInfo.radius, Color.red, 3f);
				VisualizeDebugManager.DrawLine(raycastInfo.botPos, raycastInfo.botPos + vector2 * raycastInfo.radius, Color.red, 3f);
				VisualizeDebugManager.DrawLine(raycastInfo.botPos, raycastInfo.botPos + vector3 * raycastInfo.radius, Color.red, 3f);
				VisualizeDebugManager.DrawWireArc(raycastInfo.topPos, raycastInfo.rot, raycastInfo.angle, raycastInfo.radius, 24, Color.red, 3f);
				VisualizeDebugManager.DrawWireArc(raycastInfo.botPos, raycastInfo.rot, raycastInfo.angle, raycastInfo.radius, 24, Color.red, 3f);
				VisualizeDebugManager.DrawLine(raycastInfo.topPos + vector2 * raycastInfo.radius, raycastInfo.botPos + vector2 * raycastInfo.radius, Color.red, 3f);
				VisualizeDebugManager.DrawLine(raycastInfo.topPos + vector3 * raycastInfo.radius, raycastInfo.botPos + vector3 * raycastInfo.radius, Color.red, 3f);
				VisualizeDebugManager.DrawLine(raycastInfo.botPos, raycastInfo.topPos, Color.red, 3f);
			}
			Vector3 normalized = (raycastInfo.topPos - raycastInfo.botPos).normalized;
			for (int num = list.Count - 1; num >= 0; num--)
			{
				CollisionInfo collisionInfo = list.get_Item(num);
				if (Vector3.Angle(Vector3.ProjectOnPlane((collisionInfo.collider.bounds.center - raycastInfo.topPos).normalized, normalized), raycastInfo.dir) > raycastInfo.angle / 2f || !CollisionUtility.CastCylinder(collisionInfo.collider, raycastInfo.botPos, raycastInfo.topPos, raycastInfo.radius))
				{
					list.RemoveAt(num);
				}
			}
			Vector3 vector4 = raycastInfo.botPos - raycastInfo.dir * raycastInfo.radius / 3f;
			m_colliderByEntityResult.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				Entity entity = list.get_Item(i).entity.GetEntity<Entity>();
				FilterCollision(vector4, list.get_Item(i).collider, entity.data.entityId);
			}
			m_tempRaycastResult.Clear();
			ProcessCollision(vector4, ignoreRepeat: false);
			return m_tempRaycastResult;
		}
	}

	[Obsolete("使用(SectorOverlap(SectorRaycastInfo raycastInfo, CollisionFilter filter, List<Collider> colliders))代替")]
	public static List<CollisionInfo> SectorOverlap(SectorRaycast raycast, CollisionFilter filter, bool onlyCheckCharacter = false)
	{
		using (new ProfilerScopeName("CollisionManager.SectorOverlap Obsolete"))
		{
			List<CollisionInfo> list = SphereOverlap(new SphereRaycast
			{
				center = raycast.center,
				radius = raycast.radius
			}, filter, ignoreRepeat: false, drawDebug: false, onlyCheckCharacter);
			Vector3 to = new Vector3(raycast.dir.x, 0f, raycast.dir.z);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				Vector3 vector = list.get_Item(num).entity.GetEntity<Entity>().data.transform.position - raycast.center;
				vector.y = 0f;
				Vector3.Angle(vector, to);
				if (Vector3.Angle(vector, to) > raycast.angle / 2f)
				{
					list.RemoveAt(num);
				}
			}
			return list;
		}
	}

	public static CollisionInfo GetNearestCollision(Vector3 position, List<CollisionInfo> collisionInfos, EntityHandle target)
	{
		float num = float.MaxValue;
		int num2 = -1;
		if (collisionInfos != null)
		{
			for (int num3 = collisionInfos.Count - 1; num3 >= 0; num3--)
			{
				EntityHandle entity = collisionInfos.get_Item(num3).entity;
				if (entity != null && entity == target)
				{
					float num4 = Vector3.SqrMagnitude(collisionInfos.get_Item(num3).point - position);
					if (num4 < num)
					{
						num = num4;
						num2 = num3;
					}
				}
			}
		}
		if (num2 < 0)
		{
			return default;
		}
		return collisionInfos.get_Item(num2);
	}

	public static CollisionInfo GetNearestCollision(Vector3 position, List<CollisionInfo> collisionInfos)
	{
		float num = float.MaxValue;
		int num2 = -1;
		Vector3 vector = new Vector3(position.x, 0f, position.z);
		if (collisionInfos != null)
		{
			for (int num3 = collisionInfos.Count - 1; num3 >= 0; num3--)
			{
				float num4 = Vector3.SqrMagnitude(new Vector3(collisionInfos.get_Item(num3).point.x, 0f, collisionInfos.get_Item(num3).point.z) - vector);
				if (num4 < num)
				{
					num = num4;
					num2 = num3;
				}
			}
		}
		if (num2 < 0)
		{
			return default;
		}
		return collisionInfos.get_Item(num2);
	}

	private static bool Filter(BaseData data, CollisionFilter filter)
	{
		if (data == null)
		{
			return false;
		}
		if (((uint)filter.campMask & (uint)(1 << (int)data.campType)) == 0)
		{
			return false;
		}
		if ((filter.typeFilter & (1L << (int)data.entityType)) == 0L)
		{
			return false;
		}
		Entity entity = filter.filterEntity?.GetEntity<Entity>();
		if (entity != null && data.entityId == entity.data.entityId)
		{
			return false;
		}
		return true;
	}

	public static void ColliderCreated(Collider collider, PreciseCollisionAttribute attribute)
	{
		if (!Singleton<CollisionManager>.p_instance.m_colliderMap.ContainsKey(collider))
		{
			Singleton<CollisionManager>.p_instance.m_colliderMap.Add(collider, attribute);
		}
	}

	public static void RemoveCollider(Collider collider)
	{
		Singleton<CollisionManager>.p_instance.m_colliderMap.Remove(collider);
	}

	public static PreciseCollisionAttribute GetEntityFromCollider(Collider collider)
	{
		if (Singleton<CollisionManager>.p_instance.m_colliderMap.TryGetValue(collider, out var value))
		{
			return value;
		}
		return new PreciseCollisionAttribute
		{
			collisionType = PreciseCollisionType.Body,
			colliderIndex = 0
		};
	}

	public static bool CheckMask(int passiveType, ECollisionDefinitionType type, AliveData data)
	{
		CharacterCommonControlSO characterCommonControlConfig = BattleConfigManager.GetCharacterCommonControlConfig();
		if (m_initiativeList == null)
		{
			m_initiativeList = new Dictionary<int, CollisionDefinitionData>(16);
			foreach (CollisionDefinitionData initiative in characterCommonControlConfig.initiativeList)
			{
				m_initiativeList.Add((int)initiative.colliderDefinitionType, initiative);
			}
		}
		if (m_initiativeList.TryGetValue(data.collisionType, out var value))
		{
			return data.CheckMask(value, type, passiveType);
		}
		return false;
	}

	public static int GetColliderIndex(Collider collider)
	{
		if (collider == null)
		{
			return 0;
		}
		if (Singleton<CollisionManager>.p_instance.m_colliderMap.TryGetValue(collider, out var value))
		{
			return value.colliderIndex;
		}
		return 0;
	}

	public static Collider GetColliderByIndex(EntityHandle entity, int colliderIndex)
	{
		AliveEntity entity2 = entity.GetEntity<AliveEntity>();
		if (entity2 == null || !entity2.IsValid())
		{
			return null;
		}
		if (entity2.model is ICollider collider)
		{
			return collider.GetCollider(colliderIndex);
		}
		return null;
	}

	public static void SetEntityForCollider(Collider collider, EntityHandle entity)
	{
		if (Singleton<CollisionManager>.p_instance.m_colliderMap.TryGetValue(collider, out var value))
		{
			value.entityHandle = entity;
			Singleton<CollisionManager>.p_instance.m_colliderMap.set_Item(collider, value);
		}
	}

	public static bool IsPlayerCollider(Collider other)
	{
		AliveEntity entity = GetEntityFromCollider(other).entityHandle.GetEntity<AliveEntity>();
		if (entity == null || entity.data == null)
		{
			return false;
		}
		AliveEntity entity2 = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity2 == null)
		{
			return false;
		}
		int entityId = entity2.data.entityId;
		if (entity2.data.entityType == EEntityType.Mount)
		{
			entityId = (entity2 as MountEntity).data.rider.entity.data.entityId;
		}
		return entity.data.entityId == entityId;
	}

	private static bool IsValidEntityCollider(CollisionFilter filter, Collider collider, out PreciseCollisionAttribute attribute)
	{
		attribute = GetEntityFromCollider(collider);
		AliveEntity aliveEntity = attribute.entityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			return false;
		}
		if (aliveEntity.model == null)
		{
			return false;
		}
		if (aliveEntity.IsWaitDelete())
		{
			return false;
		}
		AliveData data = aliveEntity.data;
		if (!data.banishProperty.canBeCollided)
		{
			return false;
		}
		Entity entity = filter.filterEntity?.entity;
		if (entity != null && data.entityId == entity.data.entityId)
		{
			return false;
		}
		if (!Filter(data, filter))
		{
			return false;
		}
		return true;
	}

	private static void FilterCollision(Vector3 center, Collider collider, int entityId)
	{
		Vector3 colliderClosestPoint = GetColliderClosestPoint(collider, center);
		float num = Vector3.SqrMagnitude(colliderClosestPoint - center);
		if (!m_colliderByEntityResult.TryGetValue(entityId, out var value))
		{
			value = new colliderSortResult
			{
				collider = collider,
				minDistance = num,
				point = colliderClosestPoint
			};
			m_colliderByEntityResult.set_Item(entityId, value);
		}
		else if (num < value.minDistance)
		{
			value.collider = collider;
			value.minDistance = num;
			value.point = colliderClosestPoint;
			m_colliderByEntityResult.set_Item(entityId, value);
		}
	}

	private static void ProcessCollision(Vector3 point, bool ignoreRepeat)
	{
		if (ignoreRepeat)
		{
			return;
		}
		foreach (colliderSortResult value in m_colliderByEntityResult.Values)
		{
			PreciseCollisionAttribute entityFromCollider = GetEntityFromCollider(value.collider);
			m_tempRaycastResult.Add(new CollisionInfo
			{
				entity = entityFromCollider.entityHandle,
				point = value.point,
				collider = value.collider,
				collisionType = entityFromCollider.collisionType
			});
			SetPoint(entityFromCollider.entityHandle, point, value.collider);
		}
	}

	public static void GetCropCollidersNonAlloc(List<Collider> outColliders)
	{
		outColliders.Clear();
		foreach (Collider homeCollider in m_homeColliders)
		{
			if (!outColliders.Contains(homeCollider))
			{
				outColliders.Add(homeCollider);
			}
		}
		m_homeColliders.Clear();
	}

	public static List<CollisionInfo> GetPerformanceCollisionInfos(List<Collider> colliders, EntityHandle target, Vector3 attackPos)
	{
		performanceCollisionInfos.Clear();
		attackPos.y += 0.5f;
		int num = 0;
		for (int i = 0; i < colliders.Count; i++)
		{
			PreciseCollisionAttribute entityFromCollider = GetEntityFromCollider(colliders.get_Item(i));
			PreciseCollisionType collisionType = entityFromCollider.collisionType;
			if (entityFromCollider.entityHandle == target)
			{
				int num2 = 1 << (int)collisionType;
				if ((num & num2) == 0)
				{
					num |= num2;
					performanceCollisionInfos.Add(new CollisionInfo
					{
						entity = entityFromCollider.entityHandle,
						collider = colliders.get_Item(i),
						point = GetColliderClosestPoint(colliders.get_Item(i), attackPos),
						collisionType = entityFromCollider.collisionType
					});
				}
			}
		}
		return performanceCollisionInfos;
	}

	private static Vector3 GetColliderClosestPoint(Collider collider, Vector3 pos)
	{
		if (!(collider is MeshCollider { convex: false }))
		{
			return collider.ClosestPoint(pos);
		}
		return pos;
	}

	public static bool IsMoveBlock(EntityHandle entityHandle, ref Vector3 velocity, float[] heightCollection, float SkillMoveBlockDistance)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (velocity == Vector3.zero || entity == null || entity.characterMovement == null || entity.data.collisionType == 1024 || entity.data.collisionType == 8192 || entity.data.collisionType == 16384 || entity.data.moveProperty.IgnoreEntityBlock || !BattleManager.IsInBattle(entityHandle))
		{
			return false;
		}
		if (!_layerMaskCache)
		{
			_layerMaskCache = true;
			_layerMask = LayerMask.GetMask("Character", "CharacterHit");
		}
		Vector3 vector = velocity;
		vector.y = 0f;
		float deltaTime = entityHandle.GetEntity<AliveEntity>().state.globalData.deltaTime;
		float num = vector.magnitude * deltaTime + SkillMoveBlockDistance + entityHandle.GetEntity<AliveEntity>().characterMovement.radius;
		float num2 = num;
		bool flag = false;
		for (int i = 0; i < heightCollection.Length; i++)
		{
			Vector3 position = entityHandle.GetEntity<AliveEntity>().transform.position;
			position.y = entity.data.characterControlProperty.groundLevel + heightCollection[i];
			if (ProcessRayCastHit(entityHandle, position, vector.normalized, num + 1f, _layerMask, out var hitDistance))
			{
				flag = true;
				if (num2 > hitDistance)
				{
					num2 = hitDistance;
				}
			}
		}
		if (flag)
		{
			float num3 = Mathf.Max(0f, num2 - SkillMoveBlockDistance);
			vector = Vector3.ClampMagnitude(vector, num3 / deltaTime);
			velocity = new Vector3(vector.x, velocity.y, vector.z);
		}
		return flag;
	}

	private static bool ProcessRayCastHit(EntityHandle entityHandle, Vector3 pos, Vector3 direction, float distance, int layerMask, out float hitDistance)
	{
		using (new ProfilerScopeName("KiboProcessRayCastHit"))
		{
			bool result = false;
			hitDistance = distance;
			int num = Physics.RaycastNonAlloc(pos, direction, m_raycastHitBuffer, distance, layerMask);
			if (num > 0)
			{
				float num2 = distance;
				for (int i = 0; i < num; i++)
				{
					AliveEntity entity = GetEntityFromCollider(m_raycastHitBuffer[i].collider).entityHandle.GetEntity<AliveEntity>();
					if (entity == null)
					{
						continue;
					}
					ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(entityHandle.GetEntity<AliveEntity>().data.campType, ETargetType.Ally);
					if (((uint)(1 << (int)entity.data.campType) & (uint)targetCampType) == 0)
					{
						float num3 = 0f;
						if (m_raycastHitBuffer[i].point != Vector3.zero)
						{
							num3 = Vector3.Distance(entityHandle.GetEntity<AliveEntity>().transform.position, m_raycastHitBuffer[i].point) - entityHandle.GetEntity<AliveEntity>().characterMovement.radius;
							TryGetShortestDistanceXZ(pos, direction, entity.transform.position, entity?.characterMovement?.radius ?? 1f, out var distance2);
							num3 = Mathf.Min(num3, distance2);
						}
						result = true;
						if (num2 > num3)
						{
							num2 = num3;
						}
					}
				}
				hitDistance = num2;
			}
			Debug.DrawLine(pos, pos + direction * hitDistance, Color.green, 0.01f);
			return result;
		}
	}

	public static bool TryGetShortestDistanceXZ(Vector3 rayOrigin, Vector3 rayDirection, Vector3 targetCenter, float customRadius, out float distance)
	{
		distance = 0f;
		Vector2 vector = new Vector2(rayOrigin.x, rayOrigin.z);
		Vector2 normalized = new Vector2(rayDirection.x, rayDirection.z).normalized;
		Vector2 vector2 = new Vector2(targetCenter.x, targetCenter.z);
		if (normalized.sqrMagnitude < 0.0001f)
		{
			return false;
		}
		Vector2 lhs = vector2 - vector;
		float num = Vector2.Dot(lhs, normalized);
		float sqrMagnitude = lhs.sqrMagnitude;
		float num2 = customRadius * customRadius;
		if (num < 0f && sqrMagnitude > num2)
		{
			return false;
		}
		float num3 = sqrMagnitude - num * num;
		if (num3 > num2)
		{
			return false;
		}
		float num4 = Mathf.Sqrt(num2 - num3);
		float num5 = num - num4;
		float num6 = num + num4;
		if (num5 >= 0f)
		{
			distance = num5;
			return true;
		}
		if (num6 >= 0f)
		{
			distance = num6;
			return true;
		}
		return false;
	}

	public override void Dispose()
	{
		m_colliderMap.Clear();
		base.Dispose();
	}
}
