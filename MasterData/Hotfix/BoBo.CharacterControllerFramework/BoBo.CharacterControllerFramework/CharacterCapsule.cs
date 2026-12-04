using System;
using BoBo.CharacterControllerFramework.Internal;
using UnityEngine;

namespace BoBo.CharacterControllerFramework;

public class CharacterCapsule : MonoBehaviour
{
	[SerializeField]
	[Tooltip("Height of the capsule.")]
	private float height = 2f;

	private float cdoHeight = 2f;

	[SerializeField]
	[Tooltip("Raidus of the capsule.")]
	[Min(0f)]
	private float radius = 0.5f;

	[SerializeField]
	[Tooltip("Vertical offset from the game object position to the bottom of the capsule.")]
	private float verticalOffset;

	[Min(0f)]
	[Tooltip("Small distance from the surface of the capsule used as a safety margin to avoid that the capsule is directly in contact with other colliders.")]
	public float contactOffset = 0.01f;

	[Tooltip("Overlaps with colliders in layers excluded from this mask will be ignored if the attempt to resolve all overlaps fails.")]
	public LayerMask prioritizedOverlap = -1;

	[NonSerialized]
	public bool useTransform = true;

	internal const float overlapMargin = 0.001f;

	private Vector3 _position;

	private Quaternion _rotation;

	private CapsuleCollider capsuleCollider;

	private LayerMask collisionMask;

	public float Height
	{
		get
		{
			return height;
		}
		set
		{
			height = value;
			ValidateHeight();
			SetColliderProperties();
		}
	}

	public float CDOHeight
	{
		get
		{
			return cdoHeight;
		}
		private set
		{
			cdoHeight = value;
		}
	}

	public float Radius
	{
		get
		{
			return radius;
		}
		set
		{
			radius = value;
			ValidateHeight();
			SetColliderProperties();
		}
	}

	public float VerticalOffset
	{
		get
		{
			return verticalOffset;
		}
		set
		{
			verticalOffset = value;
			SetColliderProperties();
		}
	}

	public Vector3 Position
	{
		get
		{
			if (!useTransform)
			{
				return _position;
			}
			return transform.position;
		}
		set
		{
			if (useTransform)
			{
				transform.position = value;
			}
			else
			{
				_position = value;
			}
		}
	}

	public Quaternion Rotation
	{
		get
		{
			if (!useTransform)
			{
				return _rotation;
			}
			return transform.rotation;
		}
		set
		{
			if (useTransform)
			{
				transform.rotation = value;
			}
			else
			{
				_rotation = value;
			}
		}
	}

	public Vector3 UpDirection
	{
		get
		{
			return Rotation * new Vector3(0f, 1f, 0f);
		}
		set
		{
			Rotation = Quaternion.FromToRotation(UpDirection, value) * Rotation;
		}
	}

	public Vector3 Center => Position + Rotation * LocalCenter;

	public Vector3 LowerHemisphereCenter => Position + Rotation * LocalLowerHemisphereCenter;

	public Vector3 UpperHemisphereCenter => Position + Rotation * LocalUpperHemisphereCenter;

	public Vector3 LocalCenter => new Vector3(0f, verticalOffset + 0.5f * height, 0f);

	public Vector3 LocalLowerHemisphereCenter => CapsuleUtils.GetLocalLowerCenter_YAxis(radius, height, LocalCenter);

	public Vector3 LocalUpperHemisphereCenter => CapsuleUtils.GetLocalUpperCenter_YAxis(radius, height, LocalCenter);

	public LayerMask CollisionMask => collisionMask;

	public Collider Collider => capsuleCollider;

	public Rigidbody Rigidbody { get; private set; }

	internal CapsuleCollider CapsuleCollider => capsuleCollider;

	public void SetCapsuleSize(float newRadius, float newHalfHeight, bool bUpdateOverlaps = true)
	{
		Height = 2f * Mathf.Max(0f, newHalfHeight, newRadius);
		Radius = Mathf.Max(0f, newRadius);
	}

	private void Awake()
	{
		cdoHeight = height;
		DoPreliminaryCheck();
		InstantiateComponents();
		collisionMask = gameObject.GetCollisionMask();
	}

	public bool CheckOverlap()
	{
		return OverlapUtils.CheckCapsuleOverlap(LowerHemisphereCenter, UpperHemisphereCenter, radius + 0.001f, collisionMask, capsuleCollider);
	}

	public bool CheckOverlap(LayerMask layerMask)
	{
		return OverlapUtils.CheckCapsuleOverlap(LowerHemisphereCenter, UpperHemisphereCenter, radius + 0.001f, layerMask, capsuleCollider);
	}

	public int CollectOverlaps(Collider[] overlaps)
	{
		return OverlapUtils.OverlapCapsule(LowerHemisphereCenter, UpperHemisphereCenter, radius + 0.001f, overlaps, collisionMask, capsuleCollider);
	}

	public int CollectOverlaps(Collider[] overlaps, LayerMask layerMask)
	{
		return OverlapUtils.OverlapCapsule(LowerHemisphereCenter, UpperHemisphereCenter, radius + 0.001f, overlaps, layerMask, capsuleCollider);
	}

	public bool TryResolveOverlap()
	{
		Vector3 position = Position;
		Quaternion rotation = Rotation;
		if (OverlapResolver.TryResolveCapsuleOverlap(position, rotation, capsuleCollider, 0.001f, contactOffset, collisionMask, out var suggestedPosition))
		{
			Position = suggestedPosition;
			return true;
		}
		LayerMask layerMask = (int)collisionMask & (int)prioritizedOverlap;
		if ((int)layerMask == (int)collisionMask)
		{
			Position = suggestedPosition;
			return false;
		}
		OverlapResolver.TryResolveCapsuleOverlap(position, rotation, capsuleCollider, 0.001f, contactOffset, layerMask, out suggestedPosition);
		Position = suggestedPosition;
		return false;
	}

	private void DoPreliminaryCheck()
	{
		if (!Mathf.Approximately(transform.lossyScale.x, 1f) || !Mathf.Approximately(transform.lossyScale.y, 1f) || !Mathf.Approximately(transform.lossyScale.z, 1f))
		{
			Debug.LogWarning("CharacterCapsule: Object scale is not (1, 1, 1).");
		}
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>(includeInactive: true);
		foreach (Collider collider in componentsInChildren)
		{
			if (collider != capsuleCollider && !collider.isTrigger && !Physics.GetIgnoreLayerCollision(gameObject.layer, collider.gameObject.layer))
			{
				Debug.LogWarning("CharacterCapsule: Found other colliders on this gameobject or in its childrens which collision between two layers cannot be ignored.");
				break;
			}
		}
	}

	private void InstantiateComponents()
	{
		capsuleCollider = gameObject.GetComponent<CapsuleCollider>();
		if (capsuleCollider == null)
		{
			capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
			SetColliderProperties();
		}
		Rigidbody = gameObject.AddComponent<Rigidbody>();
		Rigidbody.isKinematic = true;
	}

	private void ValidateHeight()
	{
		if (!(height >= 2f * radius))
		{
			height = 2f * radius;
		}
	}

	private void SetColliderProperties()
	{
		if ((object)capsuleCollider != null)
		{
			capsuleCollider.center = LocalCenter;
			capsuleCollider.height = height;
			capsuleCollider.radius = radius;
			capsuleCollider.direction = 1;
		}
	}

	private void OnValidate()
	{
		ValidateHeight();
		if (capsuleCollider != null)
		{
			SetColliderProperties();
		}
	}
}
