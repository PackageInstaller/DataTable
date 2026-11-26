using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AliveCollisionSystem : IClass, ISystem, ITransmit
{
	private EntityHandle m_entity;

	protected List<SkinnedMeshRenderer> m_SkinMeshRenderTempList = new List<SkinnedMeshRenderer>(5);

	protected List<MeshCollider> m_SnapShotColliders = new List<MeshCollider>(5);

	protected List<GameObject> m_SnapShotNodes = new List<GameObject>(5);

	public string className { get; set; } = "AliveCollisionSystem";

	public bool isUpdateFrameAble { get; } = true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	async UniTask ISystem.Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_entity.GetEntity<AliveEntity>().handler.AddOnColliderActiveChangeHandler(SetColliderActive);
		m_entity.GetEntity<AliveEntity>().model.Gets(ref m_SkinMeshRenderTempList);
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.Dead:
			if (m_entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Monster)
			{
				SetColliderActive(active: false);
			}
			break;
		case ETransmitType.PetCatchSnapShotCreate:
		{
			CommonArgs obj = args as CommonArgs;
			int value = EnableMeshCollider();
			obj.SetValue("SnapShotMeshCount", value);
			break;
		}
		case ETransmitType.PetCatchSnapShotDestroy:
			DisableMeshCollider();
			break;
		}
	}

	void IClass.OnReset()
	{
		if (m_entity.GetEntity<AliveEntity>().model is ICollider collider && m_entity.GetEntity<AliveEntity>().model.IsValid())
		{
			collider.ActiveAllCollider(isActive: true);
		}
		m_entity.GetEntity<AliveEntity>().handler.RemoveOnColliderActiveChangeHandler(SetColliderActive);
		m_SkinMeshRenderTempList.Clear();
		DisableMeshCollider();
	}

	private void SetColliderActive(bool active)
	{
		if (m_entity.GetEntity<AliveEntity>()?.model is ICollider collider && m_entity.GetEntity<AliveEntity>().model.IsValid())
		{
			collider.ActiveAllCollider(active);
		}
	}

	private int EnableMeshCollider()
	{
		if (m_SnapShotNodes.Count == 0 && m_SkinMeshRenderTempList.Count > 0)
		{
			int num = 0;
			int num2 = 0;
			{
				foreach (SkinnedMeshRenderer skinMeshRenderTemp in m_SkinMeshRenderTempList)
				{
					if (m_entity.GetEntity<AliveEntity>().model is ICollider collider)
					{
						string name = $"SnapShotColliderNode[{num2}]";
						GameObject gameObject = new GameObject(name);
						gameObject.layer = 20;
						gameObject.transform.SetParent(m_entity.GetEntity<AliveEntity>().transform.GetRawTransform(), worldPositionStays: false);
						m_SnapShotNodes.Add(gameObject);
						MeshCollider meshCollider = collider.AddCollider<MeshCollider>(name, isTrigger: false);
						meshCollider.enabled = true;
						PreciseCollisionAttribute attribute = new PreciseCollisionAttribute
						{
							colliderIndex = num2,
							entityHandle = m_entity,
							collisionType = PreciseCollisionType.Head
						};
						CollisionManager.ColliderCreated(meshCollider, attribute);
						m_SnapShotColliders.Add(meshCollider);
						Mesh mesh = AssetManager.Instance.NewMesh("AliveCollisionSystem");
						skinMeshRenderTemp.BakeMesh(mesh);
						meshCollider.sharedMesh = mesh;
						num += mesh.vertexCount;
						num2++;
					}
				}
				return num;
			}
		}
		return -1;
	}

	private void DisableMeshCollider()
	{
		if (m_SnapShotNodes.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (GameObject snapShotNode in m_SnapShotNodes)
		{
			string name = $"SnapShotColliderNode[{num}]";
			ICollider obj = m_entity.GetEntity<AliveEntity>().model as ICollider;
			MeshCollider meshCollider = obj.GetCollider(name) as MeshCollider;
			if (meshCollider != null && (bool)meshCollider.sharedMesh)
			{
				ExternalManager.Destroy(meshCollider.sharedMesh);
			}
			obj.RemoveCollider(name);
			CollisionManager.RemoveCollider(m_SnapShotColliders.get_Item(num));
			ExternalManager.Destroy(snapShotNode);
			num++;
		}
		m_SnapShotColliders.Clear();
		m_SnapShotNodes.Clear();
	}
}
