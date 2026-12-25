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

	public void InitializePrefab(GameObject p1, string p2)
	{
		if (!m_prefabs.ContainsKey(p2))
		{
			m_prefabs.set_Item(p2, p1);
		}
	}

	public void InitializePosition(Vector3 p1)
	{
		m_position = p1;
	}

	public void SetParent(Transform p1)
	{
		foreach (KeyValuePair<string, Transform> transform in m_transforms)
		{
			transform.Value.SetParent(p1, worldPositionStays: false);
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

	public void Show(string p1, Mesh p2 = null, float p3 = 0f)
	{
		if (p1 == null || m_transforms.ContainsKey(p1))
		{
			return;
		}
		if (m_prefabs.TryGetValue(p1, out var value))
		{
			m_transforms.set_Item(p1, EZ_PoolManager.Spawn(value.transform, m_position + Offset, Quaternion.identity));
			m_transforms.get_Item(p1).gameObject.SetActive(value: false);
		}
		if (p2 != null && m_transforms.get_Item(p1) != null)
		{
			UpdateMesh(m_transforms.get_Item(p1), p2);
		}
		int rotation = Rotation;
		Action action = () =>
		{
			if (m_transforms.TryGetValue(p1, out var value2))
			{
				value2.SetActiveSafely(p2: true);
				value2.rotation = Quaternion.Euler(new Vector3(0f, rotation, 0f));
			}
		};
		if ((double)p3 > 0.001 && Singleton<BattleManager>.Instance != null)
		{
			Singleton<TimerManager>.Instance.Start(p3, action);
		}
		else
		{
			action();
		}
	}

	public void Hide(string p1, float p2 = 0f)
	{
		if (p1 != null && m_transforms.TryGetValue(p1, out var value))
		{
			EZ_PoolManager.Despawn(value);
			m_transforms.Remove(p1);
		}
	}

	private void GetPhysicsGroundPosition(Transform p1)
	{
		if (p1 != null)
		{
			p1.position = SceneUtility.GetPhysicsGroundPosition(p1.position) + Offset;
		}
	}

	private void UpdateMesh(Transform p1, Mesh p2)
	{
		ParticleSystemRenderer[] componentsInChildren = p1.GetComponentsInChildren<ParticleSystemRenderer>();
		foreach (ParticleSystemRenderer particleSystemRenderer in componentsInChildren)
		{
			if (particleSystemRenderer.gameObject.name.StartsWith("plane_"))
			{
				particleSystemRenderer.mesh = p2;
			}
		}
	}
}
