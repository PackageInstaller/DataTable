using UnityEngine;

namespace CSnap.Gameplay;

public class BaseMonoBehaviour : MonoBehaviour
{
	protected Transform m_Transform;

	public Transform CachedTransform
	{
		get
		{
			if (m_Transform == null)
			{
				m_Transform = transform;
			}
			return m_Transform;
		}
	}

	public virtual Vector3 Position
	{
		get
		{
			return CachedTransform.position;
		}
		set
		{
			CachedTransform.position = value;
		}
	}

	public virtual Quaternion Rotation
	{
		get
		{
			return CachedTransform.rotation;
		}
		set
		{
			CachedTransform.rotation = value;
		}
	}

	public Vector3 LocalPosition
	{
		get
		{
			return CachedTransform.localPosition;
		}
		set
		{
			CachedTransform.localPosition = value;
		}
	}

	public Quaternion LocalRotation
	{
		get
		{
			return CachedTransform.localRotation;
		}
		set
		{
			CachedTransform.localRotation = value;
		}
	}

	public Vector3 Forward
	{
		get
		{
			return CachedTransform.forward;
		}
		set
		{
			CachedTransform.forward = value;
		}
	}

	public Vector3 Right
	{
		get
		{
			return CachedTransform.right;
		}
		set
		{
			CachedTransform.right = value;
		}
	}

	public Vector3 Up
	{
		get
		{
			return CachedTransform.up;
		}
		set
		{
			CachedTransform.up = value;
		}
	}

	public Vector3 LocalScale
	{
		get
		{
			return CachedTransform.localScale;
		}
		set
		{
			CachedTransform.localScale = value;
		}
	}
}
