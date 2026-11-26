using System;
using Azur.Gameplay.Core.Pool;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.World;
using UnityEngine;

namespace Azur.Gameplay.World.DropItems;

public class DropItemHandler : ICacheAble
{
	private DropItemData m_Data;

	private Vector3 m_BornPosition;

	private Action<DropItemData> m_CollectCallback;

	private Transform m_NormalRoot;

	private Action<GameObject> m_FreeDropItem;

	private string m_ElementParticleName = string.Empty;

	public bool cacheFlag { get; set; }

	public void Reset2Cache()
	{
	}

	public void Dispose()
	{
		m_Data = null;
		m_BornPosition = default;
		m_CollectCallback = null;
		m_NormalRoot = null;
		m_FreeDropItem = null;
	}

	public void Init(DropItemData data, Vector3 bornPosition, Action<DropItemData> collectCallback, Transform normalRoot, Action<GameObject> freeDropItem, string particleName = null)
	{
		m_Data = data;
		m_BornPosition = bornPosition;
		m_CollectCallback = collectCallback;
		m_NormalRoot = normalRoot;
		m_FreeDropItem = freeDropItem;
		m_ElementParticleName = particleName;
	}

	public void OnGet(uint instanceId, GameObject go)
	{
		DropItem component = go.GetComponent<DropItem>();
		component.cacheFlag = false;
		Transform transform = go.transform;
		transform.Reset(m_NormalRoot);
		float randomRotateAngle = UnityEngine.Random.Range(0f, 360f);
		if (!string.IsNullOrEmpty(m_ElementParticleName))
		{
			Transform transform2 = transform.Find("pre_common_loop");
			for (int i = 0; i < transform2.childCount; i++)
			{
				GameObject gameObject = transform2.GetChild(i).gameObject;
				gameObject.SetActive(gameObject.name.StartsWith(m_ElementParticleName));
			}
			Transform transform3 = transform.Find("pre_common_pickup");
			for (int j = 0; j < transform3.childCount; j++)
			{
				GameObject gameObject2 = transform3.GetChild(j).gameObject;
				gameObject2.SetActive(gameObject2.name.StartsWith(m_ElementParticleName));
			}
		}
		component.SetDropItemData(m_Data.height, m_Data.time, m_BornPosition, randomRotateAngle, m_CollectCallback, m_FreeDropItem, m_Data);
		AzurWorld.DropItemMgr.RecycleHandle(this);
	}
}
