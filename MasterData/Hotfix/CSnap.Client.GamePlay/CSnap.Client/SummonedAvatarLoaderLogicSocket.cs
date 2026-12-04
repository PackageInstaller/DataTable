using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class SummonedAvatarLoaderLogicSocket : BaseMeshLoaderLogicSocket
{
	public const string AvatarModelRootName = "Model";

	private SummonedMeshLoader m_AvatarLoader;

	private Dictionary<string, SummonedMeshLoader> m_WeaponLoaderMap;

	public GameObject AvatarMesh => m_AvatarLoader.AvatarMesh;

	public Material AvatarSharedMaterial => m_AvatarLoader.SharedMaterial;

	public Material[] AvatarAllSharedMaterials => m_AvatarLoader.AllSharedMaterials;

	public List<Material> AvatarAllMaterials => m_AvatarLoader.AllMaterials;

	public Renderer MeshRenderer => m_AvatarLoader.MeshRenderer;

	protected override void OnInit()
	{
		SummonedInfoComponent component = Entity.GetComponent<SummonedInfoComponent>();
		m_WeaponLoaderMap = new Dictionary<string, SummonedMeshLoader>();
		if (component != null && component.HasInitialized)
		{
			InitAvatarLoader(component);
			uint entityID = ((Entity != null) ? Entity.ID : 0u);
			BeginLoadMesh(entityID);
		}
	}

	protected override void OnShutDown()
	{
		m_LoadComplete = false;
		m_AvatarLoader?.ShutDown();
		foreach (SummonedMeshLoader value in m_WeaponLoaderMap.Values)
		{
			value?.ShutDown();
		}
		m_WeaponLoaderMap.Clear();
	}

	private void InitAvatarLoader(SummonedInfoComponent _infoComponent)
	{
		string prefabPath = _infoComponent.TypeInfo.PrefabPath;
		m_AvatarLoader = new SummonedMeshLoader(Entity, World, prefabPath, m_DefaultMeshSocketTs, AsyncLoad);
		SummonedMeshLoader avatarLoader = m_AvatarLoader;
		avatarLoader.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(avatarLoader.MeshLoadComplete, (BaseMeshLoader.MeshLoadCompleteCallback)((AssetLogicLoader _loader) =>
		{
			base.OnMeshLoadComplete(_loader);
			Transform transform = m_AvatarLoader.AvatarMesh.transform.Find("Model");
			if (!(null == transform))
			{
				Vector3 scale = _infoComponent.TypeInfo.Scale;
				transform.localScale = scale;
			}
			Renderer renderer = (m_AvatarLoader.MeshRenderer = m_AvatarLoader.AvatarMesh.GetComponentInChildren<Renderer>());
			Renderer renderer2 = renderer;
			Bounds bounds = renderer2.bounds;
			float radius = Vector3.Distance(bounds.max, bounds.center);
			CapsuleCollider component = EntityActor.GetComponent<CapsuleCollider>();
			component.radius = radius;
			component.height = renderer2.bounds.size.y;
			component.center = new Vector3(0f, component.height * 0.5f, 0f);
			GameObject logicGameObject = (EntityActor as IViewExtend).GetLogicGameObject();
			if ((bool)logicGameObject)
			{
				Collider[] componentsInChildren = logicGameObject.GetComponentsInChildren<Collider>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].enabled = true;
				}
			}
		}));
		if (_infoComponent.TypeInfo.WeaponMap.Count > 0)
		{
			SummonedMeshLoader avatarLoader2 = m_AvatarLoader;
			avatarLoader2.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(avatarLoader2.MeshLoadComplete, (BaseMeshLoader.MeshLoadCompleteCallback)((AssetLogicLoader _) =>
			{
			}));
		}
	}

	public override void BeginLoadMesh(uint entityID)
	{
		m_AvatarLoader.BeginLoadMesh(entityID);
	}

	public override Transform FindTransformFromAvatarMesh(string socketName, int deep = 1, bool debugError = true)
	{
		Transform transform = FindTransformFromAvatarMeshNoWeapon(socketName, debugError);
		if (transform == null)
		{
			deep--;
			if (deep < 0)
			{
				deep = 0;
			}
			return FindTransformFromWeaponMesh(socketName, deep, debugError);
		}
		return transform;
	}

	private Transform FindTransformFromAvatarMeshNoWeapon(string socketName, bool debugError = true)
	{
		return m_AvatarLoader?.FindTransformFromAvatarMesh(socketName, 0, hasChild: false, debugError);
	}

	private Transform FindTransformFromWeaponMesh(string socketName, int deep, bool debugError = true)
	{
		foreach (SummonedMeshLoader value in m_WeaponLoaderMap.Values)
		{
			Transform transform = value.FindTransformFromAvatarMesh(socketName, deep, hasChild: false, debugError);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public override void SetMeshAttachedToSocket(Transform transform, Action<object> callback, Vector3 pos = default(Vector3), Vector3 rot = default(Vector3))
	{
		m_AvatarLoader?.SetMeshAttachedToSocket(transform, callback, pos, rot);
	}

	public virtual void SetWeaponAttachToSocket(string weaponName = "", string socketName = "Weapon_Socket_R", Action<object> callback = null, Vector3 pos = default(Vector3), Vector3 rot = default(Vector3))
	{
		Transform transform = FindTransformFromAvatarMeshNoWeapon(socketName);
		foreach (KeyValuePair<string, SummonedMeshLoader> item in m_WeaponLoaderMap)
		{
			if (string.IsNullOrEmpty(weaponName))
			{
				item.Value.SetMeshAttachedToSocket(transform, callback, pos, rot);
			}
			else if (item.Key == weaponName)
			{
				item.Value.SetMeshAttachedToSocket(transform, callback, pos, rot);
				break;
			}
		}
	}

	private void TempCreateClientMonsterMesh()
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Capsule);
		gameObject.transform.SetParent(EntityActor.transform, worldPositionStays: false);
		gameObject.transform.localPosition = new Vector3(0f, 1f, 0f);
		GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
		gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
		gameObject2.transform.localPosition = new Vector3(0f, 1f, 0.5f);
		gameObject2.transform.localScale = new Vector3(0.2f, 0.2f, 1f);
	}

	public Renderer GetWeaponRenderer(string weaponName)
	{
		if (m_WeaponLoaderMap != null && m_WeaponLoaderMap.TryGetValue(weaponName, out var value))
		{
			return value.MeshRenderer;
		}
		return null;
	}

	public override void SetAllRendererEnabled(bool value)
	{
		if (!m_LoadComplete)
		{
			return;
		}
		foreach (Renderer item in m_AvatarLoader.AllRenderer)
		{
			item.enabled = value;
		}
	}
}
