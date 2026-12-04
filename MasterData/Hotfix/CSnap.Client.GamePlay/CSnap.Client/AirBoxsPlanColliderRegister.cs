using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using UnityEngine;

namespace CSnap.Client;

public class AirBoxsPlanColliderRegister : MonoBehaviour
{
	protected PoolService m_poolService;

	private const string AirBoxVFXAssetName = "AirBlock_Dynamic";

	private const string AirBoxTriggerRoot = "TriggerRoot";

	private const string Layer_World = "Layer_World";

	public List<AirBoxCollider> m_DynamicColliderObjList = new List<AirBoxCollider>();

	[SerializeField]
	public List<Collider> m_FixedColliderObjList = new List<Collider>();

	[HideInInspector]
	public Dictionary<GameObject, GameObject> collider2VFX;

	private void OnEnable()
	{
		CloseAllDynamicAirBoxsStateNotVFXOnly();
		ChangeAllFixedAirBoxsState(MonoSingleton<UIViewManager>.Instance.GetWorld(), showState: true);
	}

	public void Clear()
	{
		m_DynamicColliderObjList.Clear();
		m_FixedColliderObjList.Clear();
		collider2VFX?.Clear();
	}

	public void ChangeAllFixedAirBoxsState(World world, bool showState)
	{
		for (int i = 0; i < m_FixedColliderObjList.Count; i++)
		{
			Collider collider = m_FixedColliderObjList.get_Item(i);
			collider.gameObject.SetActive(showState);
			ChangeVFXAsync(world, showState, collider);
		}
	}

	public void ChangeAllDynamicAirBoxsState(World world, bool showState)
	{
		for (int i = 0; i < m_DynamicColliderObjList.Count; i++)
		{
			AirBoxCollider airBoxCollider = m_DynamicColliderObjList.get_Item(i);
			airBoxCollider.gameObject.SetActive(showState);
			ChangeVFXAsync(world, showState, airBoxCollider);
		}
	}

	private void ChangeVFXAsync(World world, bool showState, Collider colliderObj)
	{
		if (world != null)
		{
			if (showState)
			{
				LoadVFXAsync(world, colliderObj.gameObject);
				LoadTriggerCollider(colliderObj);
			}
			else
			{
				UnLoadVFXAsync(world, colliderObj.gameObject);
			}
		}
	}

	public void LoadTriggerCollider(Collider colliderObj)
	{
		if (!(colliderObj.transform.Find("TriggerRoot") != null))
		{
			GameObject gameObject = new GameObject("TriggerRoot")
			{
				layer = LayerMask.NameToLayer("Layer_World")
			};
			gameObject.transform.SetParent(colliderObj.transform);
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localScale = Vector3.one;
			if (colliderObj as BoxCollider != null)
			{
				BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
				boxCollider.size = ((BoxCollider)colliderObj).size + new Vector3(0.01f, 0.01f, 0.01f);
				boxCollider.center = ((BoxCollider)colliderObj).center;
				boxCollider.isTrigger = true;
			}
			else if (colliderObj as SphereCollider != null)
			{
				SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
				sphereCollider.radius = ((SphereCollider)colliderObj).radius * 1.01f;
				sphereCollider.center = ((SphereCollider)colliderObj).center;
				sphereCollider.isTrigger = true;
			}
			else if (colliderObj as CapsuleCollider != null)
			{
				CapsuleCollider capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
				capsuleCollider.center = ((CapsuleCollider)colliderObj).center;
				capsuleCollider.radius = ((CapsuleCollider)colliderObj).radius * 1.01f;
				capsuleCollider.height = ((CapsuleCollider)colliderObj).height;
				capsuleCollider.isTrigger = true;
			}
		}
	}

	public void ChangeSingleDynamicAirBoxsState(World world, Collider dynamicColliderObj, bool contains)
	{
		if (dynamicColliderObj != null)
		{
			dynamicColliderObj.gameObject.SetActive(contains);
			ChangeVFXAsync(world, contains, dynamicColliderObj);
		}
	}

	public void CloseAllDynamicAirBoxsStateNotVFXOnly()
	{
		for (int i = 0; i < m_DynamicColliderObjList.Count; i++)
		{
			m_DynamicColliderObjList.get_Item(i).gameObject.SetActive(value: false);
		}
	}

	public void LoadVFXAsync(World world, GameObject colliderGO)
	{
		if (world == null)
		{
			return;
		}
		if (collider2VFX == null)
		{
			collider2VFX = new Dictionary<GameObject, GameObject>();
		}
		if (m_poolService == null)
		{
			m_poolService = world.GetService<IService>("NewPoolService") as PoolService;
		}
		_ = m_poolService;
		m_poolService.GetDefault().SpawnAsync("AirBlock_Dynamic", (GameObject go, object data) =>
		{
			if (!(go == null))
			{
				go.transform.SetParent(colliderGO.transform, worldPositionStays: true);
				go.transform.localPosition = Vector3.zero;
				go.transform.localScale = Vector3.one;
				go.transform.localRotation = Quaternion.identity;
				go.SetActive(value: true);
				if (!collider2VFX.ContainsKey(colliderGO))
				{
					collider2VFX.Add(colliderGO, go);
				}
				else
				{
					m_poolService?.GetDefault().Release(collider2VFX.get_Item(colliderGO));
					collider2VFX.set_Item(colliderGO, go);
				}
			}
		});
	}

	public void UnLoadVFXAsync(World world, GameObject colliderGO)
	{
		if (collider2VFX != null)
		{
			if (m_poolService == null)
			{
				m_poolService = world.GetService<IService>("NewPoolService") as PoolService;
			}
			if (m_poolService != null && collider2VFX.ContainsKey(colliderGO))
			{
				m_poolService.GetDefault().Release(collider2VFX.get_Item(colliderGO));
				collider2VFX.Remove(colliderGO);
			}
		}
	}
}
