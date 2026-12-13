using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using EZ_Pooling;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class BattleGridEffect : BattleGridBase
{
	protected Dictionary<string, GameObject> m_prefabs = new Dictionary<string, GameObject>();

	protected Dictionary<string, Transform> m_transforms = new Dictionary<string, Transform>();

	public override Vector3 Offset => new Vector3(0f, 0.01f, 0f);

	public void InitializePrefab(GameObject _1, string _1)
	{
		if (!m_prefabs.ContainsKey(_1))
		{
			m_prefabs.set_Item(_1, _1);
		}
	}

	public void InitializePosition(Vector3 _1)
	{
		m_position = _1;
	}

	public void SetParent(Transform _1)
	{
		foreach (KeyValuePair<string, Transform> transform in m_transforms)
		{
			transform.Value.SetParent(_1, worldPositionStays: false);
		}
	}

	public void HideAll()
	{
		foreach (KeyValuePair<string, Transform> transform in m_transforms)
		{
			EZ_PoolManager.Despawn(transform.Value);
		}
		m_transforms.Clear();
	}

	public override void Dispose()
	{
		foreach (KeyValuePair<string, Transform> transform in m_transforms)
		{
			if (transform.Value != null)
			{
				EZ_PoolManager.Despawn(transform.Value);
			}
		}
		m_prefabs.Clear();
		m_transforms.Clear();
		base.Dispose();
	}

	public void Show(string _1, Mesh _1 = null, float _1 = 0f)
	{
		if (_1 == null || m_transforms.ContainsKey(_1))
		{
			return;
		}
		if (m_prefabs.TryGetValue(_1, out var value))
		{
			m_transforms.set_Item(_1, EZ_PoolManager.Spawn(value.transform, m_position + Offset, Quaternion.identity));
			m_transforms.get_Item(_1).gameObject.SetActive(value: false);
		}
		if (_1 != null && m_transforms.get_Item(_1) != null)
		{
			UpdateMesh(m_transforms.get_Item(_1), _1);
		}
		int rotation = Rotation;
		Action action = () =>
		{
			if (m_transforms.TryGetValue(_1, out var value2))
			{
				value2.SetActiveSafely(_1: true);
				value2.rotation = Quaternion.Euler(new Vector3(0f, rotation, 0f));
			}
		};
		if ((double)_1 > 0.001 && Singleton<BattleManager>.Instance != null)
		{
			Singleton<TimerManager>.Instance.Start(_1, action);
		}
		else
		{
			action();
		}
	}

	public void Hide(string _1, float _1 = 0f)
	{
		if (_1 != null && m_transforms.TryGetValue(_1, out var value))
		{
			EZ_PoolManager.Despawn(value);
			m_transforms.Remove(_1);
		}
	}

	private void GetPhysicsGroundPosition(Transform _1)
	{
		if (_1 != null)
		{
			_1.position = SceneUtility.GetPhysicsGroundPosition(_1.position) + Offset;
		}
	}

	private void UpdateMesh(Transform _1, Mesh _1)
	{
		ParticleSystemRenderer[] componentsInChildren = _1.GetComponentsInChildren<ParticleSystemRenderer>();
		foreach (ParticleSystemRenderer particleSystemRenderer in componentsInChildren)
		{
			if (particleSystemRenderer.gameObject.name.StartsWith("plane_"))
			{
				particleSystemRenderer.mesh = _1;
			}
		}
	}
}
