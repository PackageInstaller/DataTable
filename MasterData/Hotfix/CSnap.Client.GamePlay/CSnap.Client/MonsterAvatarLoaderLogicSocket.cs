#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.Rendering;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class MonsterAvatarLoaderLogicSocket : BaseMeshLoaderLogicSocket, IKillAction
{
	private MonsterMeshLoader m_AvatarLoader;

	private Dictionary<string, MonsterWeaponMeshLoader> m_WeaponLoaderMap;

	private List<MonsterWeaponMeshLoader> m_CompletedWeaponLoaders = new List<MonsterWeaponMeshLoader>();

	public float cachedBodyScaleCoe = 1f;

	public Vector3 cachedModelScale = Vector3.one;

	private string m_MeshPrefabName;

	private int m_completedWeaponNum;

	private int _cullingMode = -1;

	private BaseMeshLoader.MeshLoadCompleteCallback _meshLoadCompleteCallback;

	private OnPropertyChange _onPropertyChange;

	public MonsterMeshLoader MonsterMeshLoader => m_AvatarLoader;

	public Dictionary<string, MonsterWeaponMeshLoader> WeaponLoaderMap => m_WeaponLoaderMap;

	public Collider SceneCapsuleCollider { get; private set; }

	public Collider AimAssistBoxCollider { get; private set; }

	public Collider AutoFireBoxCollider { get; private set; }

	public Vector3 AvatarScale { get; private set; }

	public string AvatarMeshPath => m_MeshPrefabName;

	public bool IsWeaponLoadCompleted { get; private set; }

	public override bool LoadComplete
	{
		get
		{
			if (m_LoadComplete)
			{
				return IsWeaponLoadCompleted;
			}
			return false;
		}
	}

	public MonsterAvatarLoaderLogicSocket()
	{
		_meshLoadCompleteCallback = OnAvatarMeshLoadComplete;
		_onPropertyChange = OnScaleChange;
	}

	protected override void OnShutDown()
	{
		ReSetWeaponSocketVisual();
		ResetBodyScaleSetting();
		if (Entity != null)
		{
			Entity.GetComponent<PropertyComponent, Game>()?.UnRegisterOnValueChangeEvent(EPropertyEnum.BodyScaleCoe, OnScaleChange);
		}
		if (m_WeaponLoaderMap != null)
		{
			foreach (MonsterWeaponMeshLoader value in m_WeaponLoaderMap.Values)
			{
				value?.ShutDown();
			}
			m_WeaponLoaderMap.Clear();
			CollectionPool<Dictionary<string, MonsterWeaponMeshLoader>, KeyValuePair<string, MonsterWeaponMeshLoader>>.Release(m_WeaponLoaderMap);
			m_WeaponLoaderMap = null;
		}
		m_LoadComplete = false;
		m_AvatarLoader?.ShutDown();
		SceneCapsuleCollider = null;
		if (AimAssistBoxCollider != null)
		{
			AimAssistBoxCollider.enabled = false;
		}
		AimAssistBoxCollider = null;
		if (AutoFireBoxCollider != null)
		{
			AutoFireBoxCollider.enabled = false;
		}
		AutoFireBoxCollider = null;
		m_AvatarLoader = null;
		IsWeaponLoadCompleted = false;
		m_completedWeaponNum = 0;
		m_CompletedWeaponLoaders.Clear();
	}

	protected override void OnInit()
	{
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent, Game>();
		if (component == null || !component.HasInitialized)
		{
			Log.Error($"[Monster] OnInit skip: infoComponent={component != null},HasInitialized={component?.HasInitialized}");
			return;
		}
		_cullingMode = component.InstanceInfo.CullingMode;
		IsWeaponLoadCompleted = false;
		m_MeshPrefabName = GetAvatarPath();
		m_AvatarLoader = new MonsterMeshLoader(Entity, World, m_MeshPrefabName, m_DefaultMeshSocketTs, AsyncLoad);
		MonsterMeshLoader avatarLoader = m_AvatarLoader;
		avatarLoader.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(avatarLoader.MeshLoadComplete, _meshLoadCompleteCallback);
		if (Entity != null)
		{
			Entity.GetComponent<PropertyComponent, Game>()?.RegisterOnValueChangeEvent(EPropertyEnum.BodyScaleCoe, _onPropertyChange);
		}
	}

	protected string GetAvatarPath()
	{
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent, Game>();
		string result = component.TypeInfo.PrefabPath;
		if (GameModeUtils.IsPVPMode(World) && !TeamUtils.IsLocalTeamMate(World, Entity))
		{
			result = component.TypeInfo.PrefabPathEnemy;
		}
		return result;
	}

	protected Dictionary<string, string> GetWeaponMap()
	{
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent, Game>();
		Dictionary<string, string> result = component.TypeInfo.WeaponMap;
		if (GameModeUtils.IsPVPMode(World) && !TeamUtils.IsLocalTeamMate(World, Entity))
		{
			Dictionary<string, string> weaponMapEnemy = component.TypeInfo.WeaponMapEnemy;
			if (weaponMapEnemy.Count > 0)
			{
				result = weaponMapEnemy;
			}
		}
		return result;
	}

	public void OnScaleChange(PropertyChangeInfo propertyChangeInfo)
	{
		float newValue = propertyChangeInfo.newValue;
		cachedBodyScaleCoe = 1f + newValue;
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent, Game>();
		cachedModelScale = component.TypeInfo.Scale * cachedBodyScaleCoe;
		SetModelScale(MonsterMeshLoader, cachedModelScale);
	}

	private void ResetBodyScaleSetting()
	{
		cachedModelScale = Vector3.one;
		cachedBodyScaleCoe = 1f;
	}

	public override void BeginLoadMesh(uint entityID)
	{
		m_AvatarLoader.BeginLoadMesh(entityID);
	}

	private void OnAvatarMeshLoadComplete(AssetLogicLoader loader)
	{
		base.OnMeshLoadComplete(loader);
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent, Game>();
		MonsterMeshLoader monsterMeshLoader = (MonsterMeshLoader)loader;
		cachedBodyScaleCoe = PawnUtil.GetPawnBodyScaleCoe(World, Entity.ID);
		cachedModelScale = component.TypeInfo.Scale * cachedBodyScaleCoe;
		SetModelPosition(component.TypeInfo.PrefabYOffset);
		SetModelScale(monsterMeshLoader, cachedModelScale);
		MonsterEntityActor4Client monsterEntityActor4Client = EntityActor as MonsterEntityActor4Client;
		if (PawnUtil.IsAlive(Entity))
		{
			ForceTurretLODGroup();
			SocketAvatarColliderLogicSocket socketAvatarColliderLogicSocket = EntityActor.FindLogicSocket<SocketAvatarColliderLogicSocket>();
			socketAvatarColliderLogicSocket.OnMeshLoadComplete(loader);
			SceneCapsuleCollider = BindCollider(socketAvatarColliderLogicSocket, "SceneCapsuleCollider");
			AimAssistBoxCollider = BindCollider(socketAvatarColliderLogicSocket, "AimAssistBox");
			AimAssistAutoFireBoxUtil.PostBindAimAssistAutoFireBox(World, AimAssistBoxCollider, Entity);
			AutoFireBoxCollider = BindCollider(socketAvatarColliderLogicSocket, "AutoFireBox");
			AimAssistAutoFireBoxUtil.PostBindAimAssistAutoFireBox(World, AutoFireBoxCollider, Entity);
			monsterEntityActor4Client.InitSceneCapsuleCollider();
			monsterEntityActor4Client.SetVisibleStateDirty();
			CollectionPool<Dictionary<string, MonsterWeaponMeshLoader>, KeyValuePair<string, MonsterWeaponMeshLoader>>.Get(out m_WeaponLoaderMap);
			Dictionary<string, string> weaponMap = GetWeaponMap();
			if (weaponMap.Count > 0)
			{
				IsWeaponLoadCompleted = false;
				StartCoroutine(LoadWeapons(weaponMap));
			}
			else
			{
				IsWeaponLoadCompleted = true;
				monsterEntityActor4Client.OnMeshLoadComplete();
			}
			monsterEntityActor4Client.SetupBoundingSphere();
			EntityActor.FindLogicSocket<MonsterHudLogicSocket>().OnMeshLoadComplete();
		}
		EntityActor.FindLogicSocket<MonsterDismembermentLogicSocket>()?.OnMeshLoadComplete(monsterMeshLoader);
		EntityActor.FindLogicSocket<MonsterAnimationLogicSocket>().OnMeshLoadComplete(loader);
	}

	private void ForceTurretLODGroup()
	{
		if (!Entity.HasTag(1018))
		{
			return;
		}
		m_AvatarLoader.AvatarMesh.TryGetComponent<LODGroup>(out var component);
		component.ForceLOD(1);
		foreach (Renderer item in m_AvatarLoader.AllRenderer)
		{
			item.shadowCastingMode = ShadowCastingMode.On;
		}
	}

	private void SetModelPosition(float yOffset)
	{
		m_AvatarLoader.AvatarMesh.transform.localPosition = new Vector3(0f, yOffset, 0f);
	}

	private void SetModelScale(MonsterMeshLoader loader, Vector3 scale)
	{
		m_DefaultMeshSocketTs.localScale = scale;
		AvatarScale = scale;
	}

	private Collider BindCollider(SocketAvatarColliderLogicSocket socketAvatarColliderLogicSocket, string colliderName)
	{
		ColliderActorBinder colliderActorBinder = socketAvatarColliderLogicSocket.GetColliderActorBinder(colliderName);
		if (colliderActorBinder != null)
		{
			colliderActorBinder.BindColliderToEntityActor(EntityActor);
			return colliderActorBinder.GetComponent<Collider>();
		}
		return null;
	}

	private IEnumerator LoadWeapons(Dictionary<string, string> weaponMap)
	{
		yield return null;
		int num = 1;
		foreach (KeyValuePair<string, string> item in weaponMap)
		{
			Transform transform = m_AvatarLoader.FindTransformFromAvatarMesh(item.Value);
			if (!(transform == null))
			{
				MonsterWeaponMeshLoader monsterWeaponMeshLoader = new MonsterWeaponMeshLoader(Entity, World, item.Key, transform, AsyncLoad, num);
				monsterWeaponMeshLoader.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(monsterWeaponMeshLoader.MeshLoadComplete, new BaseMeshLoader.MeshLoadCompleteCallback(WeaponMeshEquipComplete));
				monsterWeaponMeshLoader.BeginLoadMesh();
				m_WeaponLoaderMap.TryAdd(item.Value, monsterWeaponMeshLoader);
				num++;
			}
		}
	}

	protected void WeaponMeshEquipComplete(AssetLogicLoader meshloader)
	{
		if (meshloader is MonsterWeaponMeshLoader monsterWeaponMeshLoader)
		{
			m_CompletedWeaponLoaders.Add(monsterWeaponMeshLoader);
			if (monsterWeaponMeshLoader.AvatarMesh != null)
			{
				SetDefaultWeaponShaderEffect(monsterWeaponMeshLoader);
				EntityActor.FindLogicSocket<SocketAvatarColliderLogicSocket>().RegisterFireCollider(meshloader);
				(EntityActor as MonsterEntityActor4Client)?.SetVisibleStateDirty();
			}
		}
		m_completedWeaponNum++;
		MonsterInfoComponent component = Entity.GetComponent<MonsterInfoComponent, Game>();
		if (m_completedWeaponNum >= component.TypeInfo.WeaponMap.Count)
		{
			IsWeaponLoadCompleted = true;
			(EntityActor as MonsterEntityActor4Client).OnMeshLoadComplete();
		}
	}

	private void SetDefaultWeaponShaderEffect(MonsterWeaponMeshLoader weaponLoader)
	{
		if (!LoadComplete)
		{
			return;
		}
		int shaderEffect = Entity.GetComponent<MonsterInfoComponent, Game>().TypeInfo.ShaderEffect;
		if (shaderEffect <= 0)
		{
			return;
		}
		MonsterEntityActor4Client monsterEntityActor4Client = EntityActor as MonsterEntityActor4Client;
		if (shaderEffect == 101)
		{
			if (monsterEntityActor4Client.AnimCurve != null)
			{
				monsterEntityActor4Client.AnimCurve.AnimationCurveMap.TryGetValue(EAnimCurveType.EnterHolographic, out var value);
				if (value != null)
				{
					monsterEntityActor4Client.OuterSetShaderEffect(new FOuterSetShaderEffectData
					{
						EffectType = (EffectType)shaderEffect,
						Delay = 0f,
						Duration = value.GetInitDuration(),
						ReleaseWhenEventEnd = false,
						CreateImmediately = true,
						AnimationCurve = value
					}, weaponLoader.AllMaterialArray);
				}
			}
		}
		else
		{
			monsterEntityActor4Client.OuterSetShaderEffect(new FOuterSetShaderEffectData
			{
				EffectType = (EffectType)shaderEffect,
				Delay = 0f,
				Duration = float.MaxValue,
				ReleaseWhenEventEnd = false,
				AutoRelease = false,
				CreateImmediately = true
			}, weaponLoader.AllMaterialArray);
		}
	}

	public override Transform FindTransformFromAvatarMesh(string socketName, int deep = 1, bool debugError = true)
	{
		bool checkChild = m_WeaponLoaderMap != null && m_WeaponLoaderMap.Count > 0;
		Transform transform = FindTransformFromAvatarMeshNoWeapon(socketName, 0, checkChild, debugError);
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

	public Transform FindTransformFromAvatarMeshNoWeapon(string socketName, int deep = 0, bool checkChild = false, bool debugError = true)
	{
		return m_AvatarLoader?.FindTransformFromAvatarMesh(socketName, deep, checkChild, debugError);
	}

	private Transform FindTransformFromWeaponMesh(string socketName, int deep, bool debugError = true)
	{
		if (m_WeaponLoaderMap == null)
		{
			return null;
		}
		int count = m_WeaponLoaderMap.Count;
		int num = 0;
		foreach (MonsterWeaponMeshLoader value in m_WeaponLoaderMap.Values)
		{
			Transform transform = value.FindTransformFromAvatarMesh(socketName, deep, ++num < count, debugError);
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
		foreach (KeyValuePair<string, MonsterWeaponMeshLoader> item in m_WeaponLoaderMap)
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

	public void SetWeaponSocketVisual(EFireColliderHardness hardness, bool active)
	{
		switch (hardness)
		{
		case EFireColliderHardness.LeftArm:
			SetWeaponSocketVisual("Weapon_Socket_L", active);
			break;
		case EFireColliderHardness.RightArm:
			SetWeaponSocketVisual("Weapon_Socket_R", active);
			break;
		case EFireColliderHardness.Extra:
			UnloadWeaponSocketVisual("Weapon_Socket_Extra");
			break;
		case EFireColliderHardness.LeftLeg:
		case EFireColliderHardness.RightLeg:
			SetWeaponSocketVisual("Weapon_Socket_L", active);
			SetWeaponSocketVisual("Weapon_Socket_R", active);
			break;
		}
	}

	private void UnloadWeaponSocketVisual(string socketName)
	{
		if (!string.IsNullOrEmpty(socketName) && m_WeaponLoaderMap.TryGetValue(socketName, out var value))
		{
			value.ShutDown();
			m_WeaponLoaderMap.Remove(socketName);
		}
	}

	private void SetWeaponSocketVisual(string socketName, bool active)
	{
		if (!string.IsNullOrEmpty(socketName) && m_WeaponLoaderMap.TryGetValue(socketName, out var value))
		{
			GameObject gameObject = value.AvatarMeshRoot?.gameObject ?? value.AvatarMesh;
			if (gameObject != null)
			{
				gameObject.SetActive(active);
			}
		}
	}

	private void ReSetWeaponSocketVisual()
	{
		if (m_WeaponLoaderMap == null)
		{
			return;
		}
		foreach (KeyValuePair<string, MonsterWeaponMeshLoader> item in m_WeaponLoaderMap)
		{
			if (!string.IsNullOrEmpty(item.Key) && m_WeaponLoaderMap.TryGetValue(item.Key, out var value) && value != null)
			{
				GameObject gameObject = ((value.AvatarMeshRoot != null) ? value.AvatarMeshRoot.gameObject : value.AvatarMesh);
				if (gameObject != null)
				{
					gameObject.SetActive(value: true);
				}
			}
		}
	}

	public BaseMeshLoader GetWeaponLoader(string socketName)
	{
		if (!string.IsNullOrEmpty(socketName) && m_WeaponLoaderMap.TryGetValue(socketName, out var value))
		{
			return value;
		}
		return null;
	}

	public GameObject GetByName(string name = "")
	{
		if (name == "MainMesh")
		{
			GameObject avatarMesh = MonsterMeshLoader.AvatarMesh;
			if (!avatarMesh)
			{
				return null;
			}
			Transform transform = avatarMesh.transform.Find("Model");
			if (!transform)
			{
				return null;
			}
			return transform.gameObject;
		}
		Transform transform2 = FindTransformFromAvatarMesh(name, 1);
		if (!transform2)
		{
			return null;
		}
		return transform2.gameObject;
	}

	public void OnKilled(BattleKillNotifyKeyMsg msg)
	{
		if (AimAssistBoxCollider != null)
		{
			AimAssistBoxCollider.enabled = false;
		}
		if (AutoFireBoxCollider != null)
		{
			AutoFireBoxCollider.enabled = false;
		}
		if (!AIUtility.IsHidePerformance(msg.KillNotifyInfo.DeathType))
		{
			return;
		}
		m_AvatarLoader.AvatarMesh?.SetActive(value: false);
		if (m_WeaponLoaderMap == null)
		{
			return;
		}
		foreach (MonsterWeaponMeshLoader value in m_WeaponLoaderMap.Values)
		{
			value.AvatarMesh?.SetActive(value: false);
		}
	}

	public override void SetAllRendererEnabled(bool value)
	{
		if (m_AvatarLoader == null || !m_LoadComplete)
		{
			return;
		}
		foreach (Renderer item in m_AvatarLoader.AllRenderer)
		{
			item.enabled = value;
		}
	}

	public override void SetAllRendererForceRenderingOff(bool value)
	{
		if (m_AvatarLoader != null && m_LoadComplete)
		{
			foreach (Renderer item in m_AvatarLoader.AllRenderer)
			{
				if (_cullingMode == 1)
				{
					item.shadowCastingMode = ((!value) ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);
				}
				else
				{
					item.forceRenderingOff = value;
				}
			}
		}
		foreach (MonsterWeaponMeshLoader completedWeaponLoader in m_CompletedWeaponLoaders)
		{
			foreach (Renderer item2 in completedWeaponLoader.AllRenderer)
			{
				if (_cullingMode == 1)
				{
					item2.shadowCastingMode = ((!value) ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);
				}
				else
				{
					item2.forceRenderingOff = value;
				}
			}
		}
	}
}
