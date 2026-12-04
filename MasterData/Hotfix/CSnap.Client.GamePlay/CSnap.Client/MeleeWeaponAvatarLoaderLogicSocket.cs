using System;
using CSnap.Core;
using CSnap.Execution;
using CustomGamePlay;
using UnityEngine;
using cfg.GamePlay;

namespace CSnap.Client;

public class MeleeWeaponAvatarLoaderLogicSocket : BaseMeshLoaderLogicSocket
{
	protected override void OnInit()
	{
	}

	public void OnRolePawnMeshLoadComplete(AssetLogicLoader meshloader)
	{
		Debug.Log("[meleeWeapon] OnRolePawnMeshLoadComplete");
		base.OnMeshLoadComplete(meshloader);
		if (!(meshloader is BaseMeshLoader baseMeshLoader))
		{
			return;
		}
		RoleAndWeaponSkinComponent component = Entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component != null && component.MeleeWeaponSkin != null)
		{
			int id = component.MeleeWeaponSkin.Id;
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, (uint)id);
			if (weaponPersistenceConfigData != null)
			{
				bool flag = Entity.IsAutonomousEntity(World);
				m_DefaultMeshPrefabName = (flag ? weaponPersistenceConfigData.MeshAssetName1P : weaponPersistenceConfigData.MeshAssetName3P);
				m_DefaultMeshSocketTs = baseMeshLoader.FindTransformFromAvatarMesh(weaponPersistenceConfigData.WeaponSocketName);
				if (m_DefaultMeshSocketTs == null)
				{
					Debug.LogError($"[meleeWeapon] {Entity.ID}身上没有找到武器挂点: {m_DefaultMeshSocketTs}，socketName:{weaponPersistenceConfigData.WeaponSocketName},武器:{id}挂载失败");
				}
				else
				{
					Debug.Log($"[meleeWeapon] {Entity.ID}BeginLoadMesh: 挂点{m_DefaultMeshSocketTs}，武器:{id}开始挂载");
					m_MeshLoader = new BaseMeshLoader(Entity, World, m_DefaultMeshPrefabName, m_DefaultMeshSocketTs, asyncLoad: false);
					m_MeshLoader.Priority = TaskPriority.WEAPON;
					BaseMeshLoader meshLoader = m_MeshLoader;
					meshLoader.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(meshLoader.MeshLoadComplete, new BaseMeshLoader.MeshLoadCompleteCallback(OnMeshLoadComplete));
					BeginLoadMesh();
				}
			}
		}
		else
		{
			Debug.Log("[meleeWeapon] skinComp == null || skinComp.MeleeWeaponSkin == null");
		}
	}

	protected override void OnMeshLoadComplete(AssetLogicLoader meshloader)
	{
		base.OnMeshLoadComplete(meshloader);
		Debug.Log("[meleeWeapon] MeshLoadComplete:" + (meshloader as BaseMeshLoader).AvatarMesh);
	}

	public override void SetAllRendererEnabled(bool value)
	{
		if (!m_LoadComplete)
		{
			return;
		}
		foreach (Renderer item in m_MeshLoader.AllRenderer)
		{
			item.enabled = value;
		}
	}
}
