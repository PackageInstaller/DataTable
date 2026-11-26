using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class ProbeRegister
{
	public struct Probe
	{
		public bool isRay;

		public Transform trans;

		public float length;
	}

	public struct LayeredPosition
	{
		public long id;

		public Vector3 position;

		public int layerMask;
	}

	public readonly List<Probe> probes = new List<Probe>();

	public Dictionary<long, int> samplePoints = new Dictionary<long, int>();

	public HashSet<int> sampleBlocks = new HashSet<int>();

	private Dictionary<long, int> m_tempDict = new Dictionary<long, int>();

	private readonly List<LayeredPosition> layeredPositions = new List<LayeredPosition>();

	private HashSet<int> m_tempBlocks = new HashSet<int>();

	private ColliderConfigData2SOData m_configData2SoData;

	private WorldSceneColliderRuntimeData m_worldSceneColliderRuntimeData;

	public void Init(ColliderConfigData2SOData data, WorldSceneColliderRuntimeData worldSceneColliderRuntimeData)
	{
		m_configData2SoData = data;
		m_worldSceneColliderRuntimeData = worldSceneColliderRuntimeData;
	}

	public void Clear()
	{
		samplePoints?.Clear();
		m_tempDict?.Clear();
		sampleBlocks?.Clear();
		m_tempBlocks?.Clear();
		m_configData2SoData = null;
	}

	public bool Update()
	{
		m_tempBlocks.Clear();
		for (int num = probes.Count - 1; num >= 0; num--)
		{
			Probe probe = probes.get_Item(num);
			if (!probe.trans)
			{
				probes.RemoveAt(num);
			}
			else
			{
				int sceneBlockID = ColliderCoordinateSystem.GetSceneBlockID(probe.trans.position, 64);
				m_tempBlocks.Add(sceneBlockID);
			}
		}
		for (int num2 = layeredPositions.Count - 1; num2 >= 0; num2--)
		{
			int sceneBlockID2 = ColliderCoordinateSystem.GetSceneBlockID(layeredPositions.get_Item(num2).position, 64);
			m_tempBlocks.Add(sceneBlockID2);
		}
		HashSet<int> tempBlocks = m_tempBlocks;
		HashSet<int> tempBlocks2 = sampleBlocks;
		sampleBlocks = tempBlocks;
		m_tempBlocks = tempBlocks2;
		bool flag = true;
		if (m_tempBlocks.Count != sampleBlocks.Count)
		{
			return true;
		}
		foreach (int sampleBlock in sampleBlocks)
		{
			if (!m_tempBlocks.Contains(sampleBlock))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			foreach (int tempBlock in m_tempBlocks)
			{
				if (!sampleBlocks.Contains(tempBlock))
				{
					flag = false;
					break;
				}
			}
		}
		return !flag;
	}

	public void RegisterPointProbe(Transform _transform, float _length = 0f)
	{
		probes.Add(new Probe
		{
			isRay = false,
			length = _length,
			trans = _transform
		});
	}

	public void RegisterRayProbe(Transform _transform, float _length)
	{
		probes.Add(new Probe
		{
			isRay = true,
			length = _length,
			trans = _transform
		});
	}

	public void UnRegisterProbe(Transform _transform)
	{
		for (int i = 0; i < probes.Count; i++)
		{
			if (probes.get_Item(i).trans == _transform)
			{
				probes.RemoveAt(i);
				break;
			}
		}
	}

	public long RegisterLayeredPosition(Vector3 _position, int _layerMask)
	{
		long layeredPosId = ColliderCoordinateSystem.GetLayeredPosId(_position, _layerMask, 64);
		layeredPositions.Add(new LayeredPosition
		{
			id = layeredPosId,
			position = _position,
			layerMask = _layerMask
		});
		return layeredPosId;
	}

	public void UnRegisterLayeredPosition(long posId)
	{
		for (int i = 0; i < layeredPositions.Count; i++)
		{
			if (layeredPositions.get_Item(i).id == posId)
			{
				layeredPositions.RemoveAt(i);
				break;
			}
		}
	}
}
