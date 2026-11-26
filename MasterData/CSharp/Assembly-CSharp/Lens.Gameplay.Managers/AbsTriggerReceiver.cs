using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers;

[ExecuteInEditMode]
[RequireComponent(typeof(Collider))]
public abstract class AbsTriggerReceiver : MonoBehaviour
{
	public LayerMask receiveMask;

	protected Collider m_collider;

	private Collider[] colliders = new Collider[4];

	private Dictionary<Collider, bool> m_attachColliderDic = new Dictionary<Collider, bool>(4);

	private List<Collider> m_exitColliderList = new List<Collider>(4);

	protected void OnEnable()
	{
		if (TryGetComponent<Collider>(out m_collider))
		{
			m_collider.isTrigger = true;
		}
		TriggerManager.Regist(this);
	}

	protected void OnDisable()
	{
		TriggerManager.UnRegist(this);
	}

	public bool CanTrigger(int layer)
	{
		return (((int)receiveMask >> layer) & 1) == 1;
	}

	protected void Update()
	{
		OverlapCollider();
	}

	private void OverlapCollider()
	{
		if (m_collider == null)
		{
			return;
		}
		int num = 0;
		if (m_collider is BoxCollider boxCollider)
		{
			num = Physics.OverlapBoxNonAlloc(boxCollider.center + transform.position, boxCollider.size * 0.5f, orientation: transform.rotation, results: colliders, mask: receiveMask);
		}
		else if (m_collider is CapsuleCollider capsuleCollider)
		{
			Vector3 position = transform.position;
			position.y = transform.position.y + (capsuleCollider.height * 0.5f - capsuleCollider.radius);
			Vector3 position2 = transform.position;
			position2.y = transform.position.y - (capsuleCollider.height * 0.5f - capsuleCollider.radius);
			num = Physics.OverlapCapsuleNonAlloc(position, position2, capsuleCollider.radius, colliders, receiveMask);
		}
		else if (m_collider is SphereCollider sphereCollider)
		{
			num = Physics.OverlapSphereNonAlloc(transform.position, sphereCollider.radius, colliders, receiveMask);
		}
		if (num == 0)
		{
			if (m_attachColliderDic.Count <= 0)
			{
				return;
			}
			foreach (KeyValuePair<Collider, bool> item in m_attachColliderDic)
			{
				OnTrigger_Exit(item.Key);
			}
			m_attachColliderDic.Clear();
			m_exitColliderList.Clear();
			return;
		}
		foreach (KeyValuePair<Collider, bool> item2 in m_attachColliderDic)
		{
			if (!ExistSame(num, item2.Key))
			{
				m_exitColliderList.Add(item2.Key);
			}
		}
		for (int i = 0; i < num; i++)
		{
			Collider collider = colliders[i];
			if (m_attachColliderDic.ContainsKey(collider))
			{
				OnTrigger_Stay(collider);
				continue;
			}
			m_attachColliderDic.Add(collider, value: true);
			OnTrigger_Enter(collider);
		}
		if (m_exitColliderList.Count <= 0)
		{
			return;
		}
		foreach (Collider exitCollider in m_exitColliderList)
		{
			OnTrigger_Exit(exitCollider);
			m_attachColliderDic.Remove(exitCollider);
		}
		m_exitColliderList.Clear();
	}

	private bool ExistSame(int count, Collider collider)
	{
		for (int i = 0; i < count; i++)
		{
			if (colliders[i] == collider)
			{
				return true;
			}
		}
		return false;
	}

	protected abstract void OnTrigger_Enter(Collider other);

	protected abstract void OnTrigger_Stay(Collider other);

	protected abstract void OnTrigger_Exit(Collider other);
}
