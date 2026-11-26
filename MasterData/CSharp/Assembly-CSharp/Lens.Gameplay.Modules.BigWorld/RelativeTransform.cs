using System;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RelativeTransform : IClass
{
	private Transform m_transform;

	private Rigidbody m_targetRigidBody;

	public Vector3 forward => m_transform.forward;

	public Rigidbody rigidbody
	{
		get
		{
			if (m_targetRigidBody == null)
			{
				m_targetRigidBody = gameObject.GetComponent<Rigidbody>();
			}
			return m_targetRigidBody;
		}
	}

	public Transform parent => m_transform.parent;

	public int layer
	{
		get
		{
			return m_transform.gameObject.layer;
		}
		set
		{
			m_transform.gameObject.layer = value;
		}
	}

	public Vector3 right => m_transform.right;

	public Vector3 up => m_transform.up;

	public string name
	{
		get
		{
			return m_transform.name;
		}
		set
		{
			m_transform.name = value;
		}
	}

	public RelativeTransform transform => this;

	public GameObject gameObject
	{
		get
		{
			return m_transform?.gameObject;
		}
		set
		{
			Debug.LogError("Dont change relativeTransform object:" + value);
		}
	}

	public Vector3 worldPosition => m_transform.position;

	public Matrix4x4 localToWorldMatrix => m_transform.localToWorldMatrix;

	public Matrix4x4 worldToLocalMatrix => m_transform.worldToLocalMatrix;

	public Quaternion worldRotation => m_transform.rotation;

	public Vector3 worldEulerAngles => m_transform.eulerAngles;

	public Vector3 position
	{
		get
		{
			if (m_transform == null)
			{
				return Vector3.zero;
			}
			return m_transform.position;
		}
		set
		{
			m_transform.position = value;
		}
	}

	public Quaternion rotation
	{
		get
		{
			return m_transform.localRotation;
		}
		set
		{
			m_transform.localRotation = value;
		}
	}

	public Vector3 eulerAngles => m_transform.localEulerAngles;

	public Vector3 localPosition
	{
		get
		{
			return m_transform.localPosition;
		}
		set
		{
			m_transform.localPosition = value;
		}
	}

	public Quaternion localRotation
	{
		get
		{
			return m_transform.localRotation;
		}
		set
		{
			m_transform.localRotation = value;
		}
	}

	public Vector3 localEulerAngles => m_transform.localEulerAngles;

	public Vector3 localScale
	{
		get
		{
			return m_transform.localScale;
		}
		set
		{
			m_transform.localScale = value;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Initialize(GameObject obj)
	{
		m_transform = obj.transform;
	}

	public void SetChild(Transform trans)
	{
		trans.SetParent(m_transform);
	}

	public void SetParent(Transform trans)
	{
		m_transform.SetParent(trans);
	}

	public Vector3 InverseTransformDirection(Vector3 dir)
	{
		return m_transform.InverseTransformDirection(dir);
	}

	public Vector3 InverseTransformPoint(Vector3 point)
	{
		return m_transform.InverseTransformPoint(point);
	}

	public Transform GetRawTransform()
	{
		return m_transform;
	}

	public Component GetComponent(Type type)
	{
		return m_transform.GetComponent(type);
	}

	public void SetPositionAndRotation(Vector3 pos, Quaternion qua)
	{
		position = pos;
		rotation = qua;
	}

	public Vector3 TransformDirection(Vector3 dir)
	{
		return m_transform.TransformDirection(dir);
	}

	public Vector3 TransformPoint(Vector3 point)
	{
		return m_transform.TransformPoint(point);
	}

	public void Rotate(Vector3 rot, Space space = Space.Self)
	{
		m_transform.Rotate(rot, space);
	}

	public bool IsTransformValid()
	{
		return m_transform != null;
	}

	public void Translate(Vector3 trans, Space space = Space.Self)
	{
		m_transform.Translate(trans, space);
	}

	public void OnReset()
	{
		m_targetRigidBody = null;
		m_transform = null;
	}
}
