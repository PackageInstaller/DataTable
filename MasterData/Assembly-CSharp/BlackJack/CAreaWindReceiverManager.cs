using System.Collections.Generic;
using Hapki.Spatial;
using UnityEngine;

namespace BlackJack;

public class CAreaWindReceiverManager
{
	public class CReceiver
	{
		public Bounds m_bounds;

		public Material m_material;
	}

	public abstract class CAlgorithm
	{
		public abstract void AddReceiver(CReceiver p1);

		public abstract void RemoveReceiver(CReceiver p1);

		public abstract bool Cull(Bounds p1, ICollection<CReceiver> p2);
	}

	public class CSimple : CAlgorithm
	{
		private List<CReceiver> m_receivers = new List<CReceiver>();

		public override void AddReceiver(CReceiver p1)
		{
			m_receivers.Add(p1);
		}

		public override void RemoveReceiver(CReceiver p1)
		{
			m_receivers.Remove(p1);
		}

		public override bool Cull(Bounds p1, ICollection<CReceiver> p2)
		{
			bool result = false;
			foreach (CReceiver receiver in m_receivers)
			{
				if (receiver.m_bounds.Intersects(p1))
				{
					p2.Add(receiver);
					result = true;
				}
			}
			return result;
		}
	}

	public class COctree : CAlgorithm
	{
		private Octree<CReceiver> m_internal;

		private List<Octree<CReceiver>.Data> m_cullCaches = new List<Octree<CReceiver>.Data>();

		public override void AddReceiver(CReceiver p1)
		{
			if (!m_internal.Add(new Octree<CReceiver>.Data
			{
				bounds = p1.m_bounds,
				value = p1
			}))
			{
				Bounds p2 = default;
				p2.SetMinMax(Vector3.Min(m_internal._bounds.min, p1.m_bounds.min) - Vector3.one, Vector3.Max(m_internal._bounds.max, p1.m_bounds.max) + Vector3.one);
				m_internal = Octree<CReceiver>.Create(p2);
				AddReceiver(p1);
			}
		}

		public override void RemoveReceiver(CReceiver p1)
		{
			m_internal.Remove(new Octree<CReceiver>.Data
			{
				bounds = p1.m_bounds,
				value = p1
			});
		}

		public override bool Cull(Bounds p1, ICollection<CReceiver> p2)
		{
			m_cullCaches.Clear();
			m_internal.QueryIntersecting(p1, m_cullCaches);
			bool result = m_cullCaches.Count > 0;
			foreach (Octree<CReceiver>.Data cullCache in m_cullCaches)
			{
				p2.Add(cullCache.value);
			}
			return result;
		}
	}

	public enum EAlgorithm
	{
		Simple,
		Octree
	}

	private CAlgorithm m_staticAlgorithm = new CSimple();

	private CAlgorithm m_dynamicAlgorithm;

	public CAreaWindReceiverManager(EAlgorithm p1)
	{
		switch (p1)
		{
		case EAlgorithm.Simple:
			m_dynamicAlgorithm = new CSimple();
			break;
		case EAlgorithm.Octree:
			m_dynamicAlgorithm = new COctree();
			break;
		default:
			m_dynamicAlgorithm = new CSimple();
			break;
		}
	}

	public void AddReceiver(CReceiver p1, bool p2 = true)
	{
		if (p2)
		{
			m_dynamicAlgorithm.AddReceiver(p1);
		}
		else
		{
			m_staticAlgorithm.AddReceiver(p1);
		}
	}

	public void RemoveReceiver(CReceiver p1)
	{
		m_dynamicAlgorithm.RemoveReceiver(p1);
		m_staticAlgorithm.RemoveReceiver(p1);
	}

	public bool Cull(Bounds p1, ICollection<CReceiver> p2)
	{
		if (!m_dynamicAlgorithm.Cull(p1, p2))
		{
			return m_staticAlgorithm.Cull(p1, p2);
		}
		return true;
	}
}
