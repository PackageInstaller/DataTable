using System.Collections.Generic;
using UnityEngine;

namespace BlackJack;

[ExecuteInEditMode]
public class AreaWindReceiver : MonoBehaviour
{
	public List<GameObject> m_receivers;

	public WindManagerObject m_windManager;

	private BoxCollider m_boxCollider;

	private Bounds m_autoBounds;

	private List<GameObject> m_lastReceivers = new List<GameObject>(1);

	private CAreaWindReceiverManager.CReceiver m_internal = ObjectPool<CAreaWindReceiverManager.CReceiver>.Get();

	private void Start()
	{
		m_boxCollider = gameObject.GetComponent<BoxCollider>();
	}

	private void Update()
	{
		if (null == m_windManager || m_receivers == null || m_receivers.Count == 0)
		{
			return;
		}
		if (null == m_boxCollider)
		{
			if (!_IsReceiversChanged())
			{
				return;
			}
			foreach (GameObject receiver in m_receivers)
			{
				if (!(null == receiver))
				{
					Bounds bounds = receiver.GetComponent<MeshRenderer>().bounds;
					m_autoBounds.SetMinMax(Vector3.Min(bounds.min, m_autoBounds.min), Vector3.Max(bounds.max, m_autoBounds.max));
				}
			}
			if (m_internal.m_bounds != m_autoBounds)
			{
				m_internal.m_bounds = m_autoBounds;
				m_windManager.m_windManager.m_areaWindReceiverManager.RemoveReceiver(m_internal);
				m_windManager.m_windManager.m_areaWindReceiverManager.AddReceiver(m_internal);
			}
			m_lastReceivers.Clear();
			m_lastReceivers.AddRange(m_receivers);
		}
		else if (m_internal.m_bounds != m_boxCollider.bounds)
		{
			m_internal.m_bounds = m_boxCollider.bounds;
			m_windManager.m_windManager.m_areaWindReceiverManager.RemoveReceiver(m_internal);
			m_windManager.m_windManager.m_areaWindReceiverManager.AddReceiver(m_internal);
		}
	}

	private bool _IsReceiversChanged()
	{
		bool flag = m_receivers.Count != m_lastReceivers.Count;
		if (!flag)
		{
			for (int i = 0; i < m_receivers.Count; i++)
			{
				flag |= m_receivers.get_Item(i) != m_lastReceivers.get_Item(i);
			}
		}
		return flag;
	}
}
