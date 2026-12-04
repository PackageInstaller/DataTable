#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class DecorationAvatarLoaderLogicSocket : BaseMeshLoaderLogicSocket
{
	public List<DecorationContainer> decorationContainers;

	private List<long> decorationVfxList = new List<long>();

	private const int DecorationShowModeConfigId = 31000;

	protected override void OnInit()
	{
		m_LoadComplete = false;
		if (!CheckNeedToShow())
		{
			m_LoadComplete = true;
			return;
		}
		RoleAndWeaponSkinComponent component = Entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component != null)
		{
			if (component.DecorationList == null || component.DecorationList.Count <= 0)
			{
				m_LoadComplete = true;
			}
		}
		else
		{
			m_LoadComplete = true;
		}
		if (!m_LoadComplete)
		{
			decorationContainers = CollectionPool<List<DecorationContainer>, DecorationContainer>.Get();
		}
	}

	protected override void OnReset()
	{
		Shutdown();
		base.OnReset();
	}

	protected override void OnShutDown()
	{
		Shutdown();
		base.OnShutDown();
	}

	private void Shutdown()
	{
		if (decorationContainers != null)
		{
			CommonObjectPool.Instance().RecycleContainerAllToPool(decorationContainers);
			CollectionPool<List<DecorationContainer>, DecorationContainer>.Release(decorationContainers);
			decorationContainers = null;
		}
		m_LoadComplete = false;
		DecorationStopPermanentVFX();
	}

	public List<Material> GetDecorationsMaterials()
	{
		List<Material> list = new List<Material>();
		if (!m_LoadComplete || decorationContainers == null)
		{
			return list;
		}
		for (int i = 0; i < decorationContainers.Count; i++)
		{
			Material[] allMaterialArray = decorationContainers.get_Item(i).DecorationMeshLoader.AllMaterialArray;
			foreach (Material item in allMaterialArray)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void OnRolePawnMeshLoadComplete(AssetLogicLoader meshloader)
	{
		if (LoadComplete)
		{
			return;
		}
		if (decorationContainers == null)
		{
			decorationContainers = CollectionPool<List<DecorationContainer>, DecorationContainer>.Get();
		}
		if (!(meshloader is BaseMeshLoader baseMeshLoader))
		{
			return;
		}
		RoleAndWeaponSkinComponent component = Entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component == null)
		{
			return;
		}
		Tables tables = World.GetService<PbConfigService>(EServiceType.PbConfig).GetTables();
		TbAvatarDecoration tbAvatarDecoration = tables.TbAvatarDecoration;
		TbAvatarDecorationLocation tbAvatarDecorationLocation = tables.TbAvatarDecorationLocation;
		foreach (DecorationInfo decoration in component.DecorationList)
		{
			int decorationId = decoration.decorationId;
			int socketId = decoration.socketId;
			int num = 0;
			AvatarDecoration avatarDecoration = tbAvatarDecoration.Get(decorationId);
			if (avatarDecoration == null)
			{
				Log.Error($"[MeshLoader][Decoration]decoration表中未找到目标,挂件Id{decorationId},socketId{socketId}");
				continue;
			}
			num = ((socketId < 10) ? (decorationId * 10 + socketId) : (decorationId * 100 + socketId));
			Vector3 localPosition = Vector3.zero;
			Vector3 localRotationEuler = Vector3.zero;
			Vector3 localScale = Vector3.one;
			Vector3 velocityFactor = DecorationContainer.DefaultVelocityFactor;
			bool needSpringFollow = false;
			AvatarDecorationLocation avatarDecorationLocation = tbAvatarDecorationLocation.Get(num);
			if (avatarDecorationLocation == null)
			{
				Log.Error($"[MeshLoader][Decoration]decorationLocation表中未找到目标挂点配置{num},挂件Id{decorationId},socketId{socketId}");
			}
			else if (avatarDecorationLocation.Position.Length < 3 || avatarDecorationLocation.Rotation.Length < 3 || avatarDecorationLocation.Scale.Length < 3)
			{
				Log.Error($"[MeshLoader][Decoration]decorationLocation表中目标挂点配置{num}异常,posLength:{avatarDecorationLocation.Position.Length},rotLength{avatarDecorationLocation.Rotation.Length},scaleLength{avatarDecorationLocation.Scale.Length}");
			}
			else
			{
				localPosition = new Vector3(avatarDecorationLocation.Position[0], avatarDecorationLocation.Position[1], avatarDecorationLocation.Position[2]);
				localRotationEuler = new Vector3(avatarDecorationLocation.Rotation[0], avatarDecorationLocation.Rotation[1], avatarDecorationLocation.Rotation[2]);
				localScale = new Vector3(avatarDecorationLocation.Scale[0], avatarDecorationLocation.Scale[1], avatarDecorationLocation.Scale[2]);
				needSpringFollow = avatarDecorationLocation.NeedSpringFollow;
				velocityFactor = new Vector3(avatarDecorationLocation.Speed[0], avatarDecorationLocation.Speed[1], avatarDecorationLocation.Speed[2]);
			}
			string resourceName = avatarDecoration.ResourceName;
			if (AssetCtrl.CanLoadTemp(resourceName))
			{
				DecorationSocket decorationSocket = (DecorationSocket)socketId;
				string text = ((object)decorationSocket/*cast due to constrained. prefix*/).ToString();
				Transform transform = baseMeshLoader.FindTransformFromAvatarMesh(text);
				if (transform == null)
				{
					Log.Error($"[Decoration] {Entity.ID}身上没有找到挂件挂点，socketName:{text},挂件:{decorationId}挂载失败");
					continue;
				}
				BaseMeshLoader decorationMeshLoader = new BaseMeshLoader(Entity, World, resourceName, transform, asyncLoad: false);
				DecorationContainer oneObject = CommonObjectPool.Instance().GetOneObject<DecorationContainer>();
				oneObject.DecorationId = decorationId;
				oneObject.SocketId = socketId;
				oneObject.LocalPosition = localPosition;
				oneObject.LocalRotationEuler = localRotationEuler;
				oneObject.LocalScale = localScale;
				oneObject.VelocityFactor = velocityFactor;
				oneObject.NeedSpringFollow = needSpringFollow;
				oneObject.DecorationMeshLoader = decorationMeshLoader;
				decorationContainers.Add(oneObject);
			}
		}
		if (decorationContainers.Count == 0 && component.DecorationList.Count != 0)
		{
			string text2 = "";
			foreach (DecorationInfo decoration2 in component.DecorationList)
			{
				text2 += $"{{Id:{decoration2.decorationId}, Socket:{decoration2.socketId}}} ";
			}
			m_LoadComplete = true;
			return;
		}
		uint entityID = ((Entity != null) ? Entity.ID : 0u);
		foreach (DecorationContainer decorationContainer in decorationContainers)
		{
			BaseMeshLoader decorationMeshLoader2 = decorationContainer.DecorationMeshLoader;
			decorationMeshLoader2.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(decorationMeshLoader2.MeshLoadComplete, new BaseMeshLoader.MeshLoadCompleteCallback(OnMeshLoadComplete));
			decorationContainer.DecorationMeshLoader.BeginLoadMesh(entityID);
		}
	}

	protected override void OnMeshLoadComplete(AssetLogicLoader meshloader)
	{
		if (!(meshloader is BaseMeshLoader baseMeshLoader))
		{
			return;
		}
		baseMeshLoader.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Remove(baseMeshLoader.MeshLoadComplete, new BaseMeshLoader.MeshLoadCompleteCallback(OnMeshLoadComplete));
		GameObject avatarMesh = baseMeshLoader.AvatarMesh;
		for (int i = 0; i < decorationContainers.Count; i++)
		{
			DecorationContainer decorationContainer = decorationContainers.get_Item(i);
			if (decorationContainer.DecorationMeshLoader != baseMeshLoader)
			{
				continue;
			}
			Animator component = avatarMesh.GetComponent<Animator>();
			if (!(component == null))
			{
				decorationContainer.Animator = component;
			}
			if (decorationContainer.NeedSpringFollow)
			{
				Transform modelRoot = null;
				if (EntityActor is RoleEntityActor4Client roleEntityActor4Client)
				{
					modelRoot = roleEntityActor4Client.presentationRoot;
				}
				decorationContainer.SpringFollower = new SpringFollower(avatarMesh.transform, baseMeshLoader.AvatarMesh.transform.parent, decorationContainer.LocalPosition, Quaternion.Euler(decorationContainer.LocalRotationEuler), modelRoot);
			}
			baseMeshLoader.SetMeshAttachedToSocket(baseMeshLoader.AvatarMesh.transform.parent, OnAttachComplete, decorationContainer.LocalPosition, decorationContainer.LocalRotationEuler, decorationContainer.LocalScale);
			break;
		}
		foreach (DecorationContainer decorationContainer2 in decorationContainers)
		{
			if (decorationContainer2.DecorationMeshLoader.AvatarMesh == null)
			{
				return;
			}
		}
		m_LoadComplete = true;
		DecorationPlayPermanentVFX();
	}

	public void AfterModelRootUpdate(Vector3 velocity, float dt)
	{
		if (decorationContainers == null)
		{
			return;
		}
		foreach (DecorationContainer decorationContainer in decorationContainers)
		{
			if (decorationContainer.NeedSpringFollow && decorationContainer.SpringFollower != null)
			{
				decorationContainer.SpringFollower.OnUpdate(velocity, decorationContainer.VelocityFactor, dt);
			}
		}
	}

	private void OnAttachComplete(object obj)
	{
		if (EntityActor is RoleEntityActor4Client roleEntityActor4Client)
		{
			roleEntityActor4Client.TryInitDefaultMeshMaterials();
		}
	}

	private bool CheckNeedToShow()
	{
		IPbConfigService service = World.GetService<IPbConfigService>(EServiceType.PbConfig);
		if (service == null)
		{
			return false;
		}
		TbGameConst tbGameConst = service.GetTables().TbGameConst;
		int num = 1;
		GameConst gameConst = tbGameConst.Get(31000);
		if (gameConst == null)
		{
			return false;
		}
		switch ((DecorationShowMode)gameConst.IntData)
		{
		case DecorationShowMode.All:
			return true;
		case DecorationShowMode.Allied:
		{
			Entity two = PawnUtil.LocalRoleEntity(World);
			if (TeamUtils.IsTeamMate(Entity, two))
			{
				return true;
			}
			break;
		}
		case DecorationShowMode.Self:
			if (Entity.IsAutonomousEntity(World))
			{
				return true;
			}
			break;
		}
		return false;
	}

	public void OnKilled()
	{
		if (m_LoadComplete && decorationContainers != null)
		{
			DecorationStopPermanentVFX();
		}
	}

	public void OnRespawn()
	{
		if (m_LoadComplete && decorationContainers != null)
		{
			DecorationPlayPermanentVFX();
			ResetDecorationPosition();
		}
	}

	public void ResetDecorationPosition()
	{
		foreach (DecorationContainer decorationContainer in decorationContainers)
		{
			if (decorationContainer.DecorationMeshLoader != null)
			{
				Transform transform = decorationContainer.DecorationMeshLoader.AvatarMesh.transform;
				transform.localPosition = decorationContainer.LocalPosition;
				transform.localRotation = Quaternion.Euler(decorationContainer.LocalRotationEuler);
				transform.localScale = decorationContainer.LocalScale;
			}
		}
	}

	public void SetBool(string param, bool value)
	{
		if (!m_LoadComplete || decorationContainers == null)
		{
			return;
		}
		foreach (DecorationContainer decorationContainer in decorationContainers)
		{
			decorationContainer.Animator?.SetBool(param, value);
		}
	}

	private void DecorationPlayPermanentVFX()
	{
		if (decorationVfxList != null && decorationVfxList.Count > 0)
		{
			return;
		}
		TbAvatarDecoration tbAvatarDecoration = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAvatarDecoration;
		foreach (DecorationContainer decorationContainer in decorationContainers)
		{
			int decorationId = decorationContainer.DecorationId;
			AvatarDecoration avatarDecoration = tbAvatarDecoration.Get(decorationId);
			if (avatarDecoration == null || avatarDecoration.EffectId.Count == 0 || avatarDecoration.EffectSocket.Count == 0 || avatarDecoration.EffectId.Count != avatarDecoration.EffectSocket.Count)
			{
				continue;
			}
			for (int i = 0; i < avatarDecoration.EffectId.Count; i++)
			{
				int num = avatarDecoration.EffectId.get_Item(i);
				if (num != 0)
				{
					string text = avatarDecoration.EffectSocket.get_Item(i);
					if (!(text == ""))
					{
						Transform parent = decorationContainer.DecorationMeshLoader.FindTransformFromAvatarMesh(text);
						VFXBaseSpawnParam oneObject = CommonObjectPool.Instance().GetOneObject<VFXBaseSpawnParam>();
						oneObject.VFXTypeId = 0u;
						oneObject.VFXIndexId = num;
						oneObject.ReceiverEntityId = (oneObject.SpawnerEntityId = Entity.ID);
						oneObject.Parent = parent;
						long item = VFXUtils.SpawnVFX(World, oneObject);
						decorationVfxList.Add(item);
					}
				}
			}
		}
	}

	private void DecorationStopPermanentVFX()
	{
		if (decorationVfxList != null)
		{
			for (int i = 0; i < decorationVfxList.Count; i++)
			{
				long vfxIndex = decorationVfxList.get_Item(i);
				VFXUtils.DeSpawnVFX(World, vfxIndex);
			}
			decorationVfxList.Clear();
		}
	}

	public override void SetAllRendererEnabled(bool value)
	{
		if (!m_LoadComplete)
		{
			return;
		}
		foreach (DecorationContainer decorationContainer in decorationContainers)
		{
			BaseMeshLoader decorationMeshLoader = decorationContainer.DecorationMeshLoader;
			if (decorationMeshLoader == null)
			{
				continue;
			}
			foreach (Renderer item in decorationMeshLoader.AllRenderer)
			{
				item.enabled = value;
			}
		}
	}
}
