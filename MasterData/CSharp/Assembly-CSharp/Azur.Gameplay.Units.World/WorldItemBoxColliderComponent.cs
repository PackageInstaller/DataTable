using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class WorldItemBoxColliderComponent : AzurUnitComponent, IWorldUnitInstanceLifeCycle
{
	private WorldInstanceCreationData m_Placement;

	private GameObject m_ProxyColliderRoot;

	private int m_RemoveTimerId;

	protected override void OnCreate()
	{
		AzurUnit target = m_Target;
		if (target == null)
		{
			return;
		}
		if (target is WorldUnit worldUnit)
		{
			m_Placement = new WorldInstanceCreationData
			{
				pos = worldUnit.BornPos,
				rot = worldUnit.BornRot,
				scale = Vector3.one,
				spawnerId = worldUnit.SpawnerId
			};
		}
		else
		{
			if (!(target is PlayableObject playableObject))
			{
				return;
			}
			m_Placement = new WorldInstanceCreationData
			{
				pos = playableObject.Pos,
				rot = playableObject.Cfg.bornRot,
				scale = Vector3.one,
				spawnerId = playableObject.SpawnerID
			};
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_Placement.spawnerId);
		if (data == null)
		{
			return;
		}
		TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
		if (data2.IsHasAABBData())
		{
			m_ProxyColliderRoot = new GameObject("_WorldItemAoiProxyBox");
			Transform parent = ((AzurWorld.Instance != null) ? AzurWorld.Instance.RootNode : null);
			m_ProxyColliderRoot.transform.SetParent(parent, worldPositionStays: false);
			m_ProxyColliderRoot.transform.SetPositionAndRotation(m_Placement.pos, m_Placement.rot);
			Vector3 vector = m_Placement.scale;
			if (vector == Vector3.zero)
			{
				vector = Vector3.one;
			}
			m_ProxyColliderRoot.transform.localScale = vector;
			BoxCollider boxCollider = m_ProxyColliderRoot.AddComponent<BoxCollider>();
			boxCollider.isTrigger = true;
			boxCollider.center = data2.GetWorldItemAABBCenter();
			boxCollider.size = data2.GetWorldItemAABBSize();
			AOIHelper.SetAoiProxyBoxHeight(boxCollider.bounds.max.y + 0.5f);
		}
	}

	public void OnInstanceCreated(IWorldInstance instance)
	{
		ScheduleDeferredRemove();
	}

	public void OnInstanceDestroy()
	{
	}

	private void ScheduleDeferredRemove()
	{
		if (m_RemoveTimerId != 0)
		{
			TimerMgr.instance.Stop(m_RemoveTimerId);
		}
		if (m_ProxyColliderRoot == null)
		{
			m_RemoveTimerId = 0;
			m_Target.RemoveComponent<WorldItemBoxColliderComponent>();
			return;
		}
		m_RemoveTimerId = TimerMgr.instance.Once((float _) =>
		{
			if (m_ProxyColliderRoot != null)
			{
				Object.Destroy(m_ProxyColliderRoot);
				m_ProxyColliderRoot = null;
			}
			m_RemoveTimerId = 0;
			m_Target.RemoveComponent<WorldItemBoxColliderComponent>();
		}, 0.1f);
	}

	protected override void OnDispose()
	{
		ScheduleDeferredRemove();
	}
}
