using System;
using System.Collections.Generic;
using Runtime.Collision;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Tools.ModelComponents;

public class DuangComponent : MonoBehaviour, ICollisionFieldTrigger, ICollisionTrigger, ICollisionField, ICollisionComponent, IHandles
{
	private enum EShapeType
	{
		None,
		Sphere,
		Box,
		Capsule
	}

	[SerializeField]
	public Transform duangTarget;

	public float duangDuration = 1f;

	public float duangMaxAngle = 20f;

	public bool BoneMoveMode;

	public float BoneMoveAngle = 0.2f;

	private float boneReset;

	private AnimationCurve duangCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.25f, 0.2f), new Keyframe(0.75f, -0.2f), new Keyframe(1f, 0f));

	private float timeElapsed;

	private Vector3 enterDir = Vector3.zero;

	private float HeroDirX;

	private float HeroDirZ;

	private bool isCollide;

	private Quaternion boneStartRotation;

	private Animator animator;

	private bool m_CollisionFieldRegistered;

	private EShapeType m_ShapeType;

	private float3 m_LocalCenter;

	private float m_CachedRadius;

	private float3 m_CachedExtents;

	private float m_CachedHeight;

	private float3 m_CachedNormal;

	public bool m_Triggered { get; set; }

	public HashSet<ICollisionComponent> m_TriggerComparision { get; set; }

	public ECollisionMask kMask => ECollisionMask.Hero;

	public ISDF m_ShapeWS { get; set; }

	public GBox m_BoundsWS { get; set; }

	public GSphere m_SphereWS { get; set; }

	public HashSet<ICollisionProbe> m_TriggeredProbes { get; set; }

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject == EntityManager.ControllingEntity?.entity.data.transform.gameObject && !isCollide)
		{
			timeElapsed = 0f;
			enterDir = CalColliderDirection(other.transform);
			isCollide = true;
			boneReset = duangDuration;
		}
	}

	public void OnCollisionProbeEnter(ICollisionProbe probe)
	{
		if ((probe.kMask & ECollisionMask.Hero) != 0 && !isCollide && probe is IEntityCollisionProbe { entityHandle: var entityHandle })
		{
			AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				timeElapsed = 0f;
				enterDir = CalColliderDirection(aliveEntity.transform.GetRawTransform());
				isCollide = true;
				boneReset = duangDuration;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		isCollide = false;
	}

	public void OnCollisionProbeExit(ICollisionProbe probe)
	{
		isCollide = false;
	}

	private void Awake()
	{
		Collider component = GetComponent<Collider>();
		CacheShapeParams(component);
		RegisterCollisionField();
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
		if (duangTarget == null)
		{
			return;
		}
		if (timeElapsed < duangDuration)
		{
			boneReset -= Time.deltaTime;
			float num = timeElapsed / duangDuration;
			float num2 = Mathf.Lerp(duangMaxAngle, 0f, num);
			float num3 = Mathf.Sin(num * MathF.PI * 1f);
			Quaternion rotation = base.transform.rotation;
			if (HeroDirX < -0.5f && HeroDirZ < 0.5f)
			{
				Quaternion localRotation = Quaternion.Euler(rotation.x, rotation.y, num2 * num3);
				duangTarget.transform.localRotation = localRotation;
			}
			if (HeroDirX < 0.5f && HeroDirZ > 0.5f)
			{
				Quaternion localRotation2 = Quaternion.Euler(num2 * num3, rotation.y, rotation.z);
				duangTarget.transform.localRotation = localRotation2;
			}
			if (HeroDirX > 0.5f && HeroDirZ > 0.5f)
			{
				Quaternion localRotation3 = Quaternion.Euler(num2 * num3, rotation.y, rotation.z);
				duangTarget.transform.localRotation = localRotation3;
			}
			if (HeroDirX > 0.5f && HeroDirZ < 0.5f)
			{
				Quaternion localRotation4 = Quaternion.Euler(rotation.x, rotation.y, num2 * num3 * -1f);
				duangTarget.transform.localRotation = localRotation4;
			}
			if (HeroDirX > 0.5f && HeroDirZ < -0.5f)
			{
				Quaternion localRotation5 = Quaternion.Euler(rotation.x, rotation.y, num2 * num3 * -1f);
				duangTarget.transform.localRotation = localRotation5;
			}
			if (HeroDirX < 0.5f && HeroDirZ < -0.5f)
			{
				Quaternion localRotation6 = Quaternion.Euler(num2 * num3 * -1f, rotation.y, rotation.z);
				duangTarget.transform.localRotation = localRotation6;
			}
			timeElapsed += Time.deltaTime;
		}
		else
		{
			duangTarget.transform.localRotation = Quaternion.identity;
		}
		if (!BoneMoveMode || duangDuration == 0f)
		{
			return;
		}
		duangCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(duangDuration / 4f, BoneMoveAngle), new Keyframe(duangDuration / 4f * 3f, 0f - BoneMoveAngle), new Keyframe(duangDuration - 0.05f, 0f));
		SkinnedMeshRenderer componentInChildren = duangTarget.GetComponentInChildren<SkinnedMeshRenderer>();
		if (!(componentInChildren != null))
		{
			return;
		}
		Transform[] bones = componentInChildren.bones;
		animator = duangTarget.GetComponentInChildren<Animator>();
		Transform[] array = bones;
		foreach (Transform transform in array)
		{
			if (animator != null && boneReset >= 0f)
			{
				animator.enabled = false;
				if (transform.name.Contains("Root") || transform.name.Contains("root") || transform.name.Contains("00") || transform.name.Contains("01"))
				{
					boneStartRotation = transform.transform.rotation;
				}
				else if (HeroDirX < -0.5f && HeroDirZ < 0.5f)
				{
					transform.transform.Rotate(0f, 0f, duangCurve.Evaluate(timeElapsed));
				}
				else if (HeroDirX < 0.5f && HeroDirZ > 0.5f)
				{
					transform.transform.Rotate(0f, duangCurve.Evaluate(timeElapsed), 0f);
				}
				else if (HeroDirX > 0.5f && HeroDirZ < 0.5f)
				{
					transform.transform.Rotate(0f, 0f, -1f * duangCurve.Evaluate(timeElapsed));
				}
				else if (HeroDirX > 0.5f && HeroDirZ < -0.5f)
				{
					transform.transform.Rotate(0f, 0f, -1f * duangCurve.Evaluate(timeElapsed));
				}
				else if (HeroDirX < 0.5f && HeroDirZ < -0.5f)
				{
					transform.transform.Rotate(0f, -1f * duangCurve.Evaluate(timeElapsed), 0f);
				}
			}
			else if (animator != null && boneReset < 0f)
			{
				animator.enabled = true;
			}
		}
	}

	private Vector3 CalColliderDirection(Transform otherTransform)
	{
		Vector3 localPosition = otherTransform.localPosition;
		HeroDirX = otherTransform.forward.x;
		HeroDirZ = otherTransform.forward.z;
		return localPosition;
	}

	private void RegisterCollisionField()
	{
		if (!m_CollisionFieldRegistered)
		{
			UpdateFieldTransform();
			this.Register();
			m_CollisionFieldRegistered = true;
		}
	}

	public void UnRegisterCollisionField()
	{
		if (m_CollisionFieldRegistered)
		{
			this.UnRegister();
			m_CollisionFieldRegistered = false;
		}
	}

	private void CacheShapeParams(Collider collider)
	{
		m_ShapeType = EShapeType.None;
		if (collider == null || transform == null)
		{
			return;
		}
		Vector3 lossyScale = transform.lossyScale;
		if (!(collider is SphereCollider sphereCollider))
		{
			if (!(collider is BoxCollider boxCollider))
			{
				if (collider is CapsuleCollider capsuleCollider)
				{
					m_ShapeType = EShapeType.Capsule;
					m_LocalCenter = capsuleCollider.center;
					float num = math.max(math.abs(lossyScale.x), math.max(math.abs(lossyScale.y), math.abs(lossyScale.z)));
					m_CachedRadius = capsuleCollider.radius * num;
					m_CachedHeight = math.max(0f, capsuleCollider.height * num - m_CachedRadius * 2f);
					m_CachedNormal = capsuleCollider.direction switch
					{
						0 => transform.right, 
						1 => transform.up, 
						2 => transform.forward, 
						_ => transform.up, 
					};
				}
				else
				{
					m_ShapeType = EShapeType.Box;
					m_LocalCenter = collider.bounds.center - transform.position;
					m_CachedExtents = collider.bounds.extents;
				}
			}
			else
			{
				m_ShapeType = EShapeType.Box;
				m_LocalCenter = boxCollider.center;
				m_CachedExtents = math.abs(Vector3.Scale(boxCollider.size * 0.5f, lossyScale));
			}
		}
		else
		{
			m_ShapeType = EShapeType.Sphere;
			m_LocalCenter = sphereCollider.center;
			float num2 = math.max(math.abs(lossyScale.x), math.max(math.abs(lossyScale.y), math.abs(lossyScale.z)));
			m_CachedRadius = sphereCollider.radius * num2;
		}
	}

	private void UpdateFieldTransform()
	{
		if (!(transform == null))
		{
			float3 float5 = transform.TransformPoint(m_LocalCenter);
			switch (m_ShapeType)
			{
			case EShapeType.Sphere:
				this.UpdateField(new GSphere(float5, m_CachedRadius));
				break;
			case EShapeType.Box:
				this.UpdateField(new GBox(float5, m_CachedExtents));
				break;
			case EShapeType.Capsule:
				this.UpdateField(new GCapsule(float5, m_CachedRadius, m_CachedNormal, m_CachedHeight));
				break;
			}
		}
	}
}
