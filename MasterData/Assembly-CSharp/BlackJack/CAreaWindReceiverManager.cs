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
		public abstract void AddReceiver(CReceiver _1);

		public abstract void RemoveReceiver(CReceiver _1);

		public abstract bool Cull(Bounds _1, ICollection<CReceiver> _1);
	}

	public class CSimple : CAlgorithm
	{
		private List<CReceiver> m_receivers = new List<CReceiver>();

		public override void AddReceiver(CReceiver _1)
		{
			m_receivers.Add(_1);
		}

		public override void RemoveReceiver(CReceiver _1)
		{
			m_receivers.Remove(_1);
		}

		public override bool Cull(Bounds _1, ICollection<CReceiver> _1)
		{
			bool result = false;
			foreach (CReceiver receiver in m_receivers)
			{
				if (receiver.m_bounds.Intersects(_1))
				{
					_1.Add(receiver);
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

		public override void AddReceiver(CReceiver _1)
		{
			if (!m_internal.Add(new Octree<CReceiver>.Data
			{
				bounds = _1.m_bounds,
				value = _1
			}))
			{
				Bounds bounds = default;
				bounds.SetMinMax(Vector3.Min(m_internal._bounds.min, _1.m_bounds.min) - Vector3.one, Vector3.Max(m_internal._bounds.max, _1.m_bounds.max) + Vector3.one);
				m_internal = Octree<CReceiver>.Create(bounds);
				AddReceiver(_1);
			}
		}

		public override void RemoveReceiver(CReceiver _1)
		{
			m_internal.Remove(new Octree<CReceiver>.Data
			{
				bounds = _1.m_bounds,
				value = _1
			});
		}

		public override bool Cull(Bounds _1, ICollection<CReceiver> _1)
		{
			m_cullCaches.Clear();
			m_internal.QueryIntersecting(_1, m_cullCaches);
			bool result = m_cullCaches.Count > 0;
			foreach (Octree<CReceiver>.Data cullCache in m_cullCaches)
			{
				_1.Add(cullCache.value);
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

	public CAreaWindReceiverManager(EAlgorithm _1)
	{
		switch (_1)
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

	public void AddReceiver(CReceiver _1, bool _1 = true)
	{
		if (_1)
		{
			m_dynamicAlgorithm.AddReceiver(_1);
		}
		else
		{
			m_staticAlgorithm.AddReceiver(_1);
		}
	}

	public void RemoveReceiver(CReceiver _1)
	{
		m_dynamicAlgorithm.RemoveReceiver(_1);
		m_staticAlgorithm.RemoveReceiver(_1);
	}

	public bool Cull(Bounds _1, ICollection<CReceiver> _1)
	{
		if (!m_dynamicAlgorithm.Cull(_1, _1))
		{
			return m_staticAlgorithm.Cull(_1, _1);
		}
		return true;
	}
}
