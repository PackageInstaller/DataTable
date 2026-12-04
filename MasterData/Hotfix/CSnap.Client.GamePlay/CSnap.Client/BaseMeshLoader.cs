#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using CSnap.Execution;
using CSnap.Framework.PrefabPool;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class BaseMeshLoader : AssetLogicLoader
{
	public delegate void MeshLoadCompleteCallback(AssetLogicLoader meshloader);

	public delegate void MeshActorInitedCompleteCallback();

	protected Entity m_AttachedEntity;

	protected World m_AttachedWorld;

	protected MeshLoadingState m_CurrentAvatarState;

	protected string m_AvatarAssetName;

	protected SocketFindFactory transformSocketFinder;

	private TaskOperationHandle<uint> loadTaskOperationHandle;

	private ExecutorService executorService;

	public TaskPriority Priority;

	protected Transform m_DefaultAvatarSocketTS;

	public MeshLoadCompleteCallback MeshLoadComplete;

	protected IRecycleObject m_AvatarMesh;

	protected GameObject m_AvatarMeshGameObject;

	private Renderer m_Renderer;

	private readonly List<Renderer> m_AllRenderer = new List<Renderer>();

	private readonly List<Material> m_AllMaterials = new List<Material>();

	private Material[] m_AllMaterialArray;

	private bool _asyncLoad = true;

	private Action<TaskOperationHandle<uint>> _spawnMeshAction;

	protected uint entityIDCacheLoader;

	private Transform DelayAttachedToTransform;

	private Vector3 AttachedToTransformPosition = Vector3.zero;

	private Vector3 AttachedToTransformRotation = Vector3.zero;

	private Vector3 AttachedToTransformScale = Vector3.one;

	private Action<object> m_AttachedCallBack;

	public string AvatarAssetName
	{
		get
		{
			return m_AvatarAssetName;
		}
		set
		{
			m_AvatarAssetName = value;
		}
	}

	public GameObject AvatarMesh => m_AvatarMeshGameObject;

	public Transform AvatarMeshRoot => m_DefaultAvatarSocketTS;

	public Renderer MeshRenderer
	{
		get
		{
			if (AvatarMesh == null)
			{
				return null;
			}
			if (m_Renderer == null)
			{
				m_Renderer = AvatarMesh.GetComponentInChildren<Renderer>();
			}
			return m_Renderer;
		}
		set
		{
			m_Renderer = value;
		}
	}

	public List<Renderer> AllRenderer => m_AllRenderer;

	public Material SharedMaterial
	{
		get
		{
			if (MeshRenderer == null)
			{
				return null;
			}
			return MeshRenderer.sharedMaterial;
		}
	}

	public List<Material> AllMaterials
	{
		get
		{
			if (m_AllMaterials.Count <= 0)
			{
				foreach (Renderer item in AllRenderer)
				{
					m_AllMaterials.AddRange(item.materials);
				}
			}
			return m_AllMaterials;
		}
	}

	public Material[] AllMaterialArray
	{
		get
		{
			if (m_AllMaterialArray == null)
			{
				m_AllMaterialArray = AllMaterials.ToArray();
			}
			return m_AllMaterialArray;
		}
	}

	public Material[] AllSharedMaterials
	{
		get
		{
			if (MeshRenderer == null)
			{
				return null;
			}
			return MeshRenderer.sharedMaterials;
		}
	}

	public BaseMeshLoader(Entity entity, World world, string roleAvatarAsset, Transform parentTs, bool asyncLoad)
	{
		m_AttachedEntity = entity;
		m_AttachedWorld = world;
		m_AvatarAssetName = roleAvatarAsset;
		m_DefaultAvatarSocketTS = parentTs;
		transformSocketFinder = new SocketFindFactory(entity.ID, roleAvatarAsset);
		_asyncLoad = asyncLoad;
		executorService = m_AttachedWorld?.GetService<ExecutorService>("ExecutorService");
		_spawnMeshAction = DoLoadBundleAndDependencies;
	}

	public virtual void Reset()
	{
		if (m_AvatarMesh != null)
		{
			Log.Publish($"[MeshLoader]:{m_AvatarMesh},Hash:{m_AvatarMesh.GetHashCode()} Reset Release by {entityIDCacheLoader},m_AttachedEntity:{m_AttachedEntity?.ID}");
			m_AvatarMesh.Release();
			if (m_AttachedEntity != null && PawnUtil.IsRole(m_AttachedEntity))
			{
				Log.Publish($"[MESH_LOG] DestroyAvatarModel on reset,id:{m_AttachedEntity.ID},team:{TeamUtils.GetTeamGroupId(m_AttachedWorld, m_AttachedEntity)}, {m_AvatarAssetName},{new StackTrace(fNeedFileInfo: true)}");
			}
			m_AvatarMesh = null;
		}
		m_AllRenderer.Clear();
		m_AllMaterials.Clear();
	}

	public void BeginLoadMesh(uint entityID = 0u)
	{
		entityIDCacheLoader = entityID;
		TransitionToState(MeshLoadingState.AvatarModelLoading);
	}

	public virtual void ShutDown()
	{
		TransitionToState(MeshLoadingState.AvatarModelDestroying);
		transformSocketFinder = null;
		if (m_AvatarMesh != null)
		{
			m_AvatarMesh.Release();
			if (m_AttachedEntity != null && PawnUtil.IsRole(m_AttachedEntity))
			{
				Log.Publish($"[MESH_LOG]:{m_AttachedEntity.ID} DestroyAvatarModel on shutdown,id:{m_AttachedEntity.ID},team:{TeamUtils.GetTeamGroupId(m_AttachedWorld, m_AttachedEntity)}, {m_AvatarAssetName}");
			}
			m_AvatarMesh = null;
		}
		m_AllRenderer.Clear();
		m_AllMaterials.Clear();
	}

	private void TransitionToState(MeshLoadingState newState)
	{
		MeshLoadingState currentAvatarState = m_CurrentAvatarState;
		m_CurrentAvatarState = newState;
		OnStateEnter(newState, currentAvatarState);
	}

	private void OnStateEnter(MeshLoadingState state, MeshLoadingState fromState)
	{
		switch (state)
		{
		case MeshLoadingState.AvatarModelLoading:
			LoadAvatarModel();
			break;
		case MeshLoadingState.AvatarModelLoaded:
			if (DelayAttachedToTransform != null)
			{
				TransitionToState(MeshLoadingState.AvatarModelAttachToSocket);
			}
			break;
		case MeshLoadingState.AvatarModelAttachToSocket:
			AttachedMeshToTargetSocket();
			break;
		case MeshLoadingState.AvatarModelAttachToDefaultSocket:
			ResetMeshToDefaultActorSocket();
			break;
		case MeshLoadingState.AvatarModelDestroying:
			DestroyModel();
			break;
		case MeshLoadingState.Init:
		case MeshLoadingState.AvatarModelHasAttachedToSocket:
			break;
		}
	}

	public virtual void LoadAvatarModel()
	{
		if (!(m_AttachedWorld?.GetService<IService>("NewPoolService") is PoolService poolService) || string.IsNullOrEmpty(m_AvatarAssetName))
		{
			return;
		}
		if (_asyncLoad)
		{
			m_AvatarMesh = poolService.GetDefault().SpawnAsync(m_AvatarAssetName, (GameObject avatarMesh, object data) =>
			{
				m_AvatarMeshGameObject = avatarMesh;
				OnAvatarLoadedComplete(m_AvatarAssetName, avatarMesh);
				TransitionToState(MeshLoadingState.AvatarModelLoaded);
				if (avatarMesh != null)
				{
					Log.Publish($"[MeshLoader]:LoadAvatarModel {m_AvatarAssetName} Over {avatarMesh},Hash:{avatarMesh.GetHashCode()} SpawnAsync by {entityIDCacheLoader},m_AttachedEntity:{m_AttachedEntity?.ID}");
				}
				else
				{
					Log.Publish($"[MeshLoader]:LoadAvatarModel {m_AvatarAssetName} Over but avatarMesh null, SpawnAsync by {entityIDCacheLoader},m_AttachedEntity:{m_AttachedEntity?.ID}");
				}
			}, null, m_DefaultAvatarSocketTS);
		}
		else
		{
			m_AvatarMesh = poolService.GetDefault().Spawn(m_AvatarAssetName, m_DefaultAvatarSocketTS);
			m_AvatarMeshGameObject = m_AvatarMesh.GetGameObject();
			OnAvatarLoadedComplete(m_AvatarAssetName, m_AvatarMeshGameObject);
			TransitionToState(MeshLoadingState.AvatarModelLoaded);
		}
	}

	public void LoadMesh()
	{
		loadTaskOperationHandle = executorService.GetExecutor().StartSpawnTaskOperation((int)Priority);
		loadTaskOperationHandle.Completed += _spawnMeshAction;
	}

	protected void DoLoadBundleAndDependencies(TaskOperationHandle<uint> handle)
	{
		if (!string.IsNullOrEmpty(m_AvatarAssetName) && m_AttachedWorld?.GetService<IService>("NewPoolService") is PoolService poolService)
		{
			if (m_AttachedEntity != null && PawnUtil.IsRole(m_AttachedEntity))
			{
				Log.Publish($"[MESH_LOG]:{m_AttachedEntity.ID} LoadAvatarModel on DoLoadBundle,id:{m_AttachedEntity.ID},team:{TeamUtils.GetTeamGroupId(m_AttachedWorld, m_AttachedEntity)}, {m_AvatarAssetName}");
			}
			m_AvatarMesh = poolService.GetDefault().SpawnAsync(m_AvatarAssetName, (GameObject t, object data) =>
			{
				m_AvatarMeshGameObject = t;
				OnAvatarLoadedComplete(m_AvatarAssetName, m_AvatarMeshGameObject);
				TransitionToState(MeshLoadingState.AvatarModelLoaded);
			}, m_DefaultAvatarSocketTS);
		}
	}

	private void DestroyModel()
	{
		if (executorService != null)
		{
			executorService.GetExecutor().ReleaseSpawnTaskOperation(loadTaskOperationHandle);
		}
		executorService = null;
		if (m_AvatarMesh != null)
		{
			m_AvatarMesh.Release();
			if (m_AttachedEntity != null && PawnUtil.IsRole(m_AttachedEntity))
			{
				Log.Publish($"[MESH_LOG]:{m_AttachedEntity.ID} DestroyAvatarModel,id:{m_AttachedEntity.ID},team:{TeamUtils.GetTeamGroupId(m_AttachedWorld, m_AttachedEntity)}, {m_AvatarAssetName}");
			}
			m_AvatarMesh = null;
		}
	}

	protected virtual void OnAvatarLoadedComplete(string assetName, GameObject obj)
	{
		if (m_AttachedEntity == null)
		{
			Log.Error("[MESH_LOG]:AttachedEntity = null,Avatar Loaded Error: assetName:" + assetName);
			return;
		}
		if (obj == null)
		{
			Log.Error($"[MESH_LOG]:{m_AttachedEntity.ID},Avatar Loaded Error: assetName:{assetName}");
			return;
		}
		if (m_DefaultAvatarSocketTS != null)
		{
			obj.transform.parent = m_DefaultAvatarSocketTS;
		}
		obj.transform.localPosition = Vector3.zero;
		obj.transform.localRotation = Quaternion.identity;
		obj.transform.localScale = Vector3.one;
		obj.SetActive(value: true);
		TransformSocketMap component = obj.GetComponent<TransformSocketMap>();
		if (transformSocketFinder != null)
		{
			transformSocketFinder.SetTransformSocketMap(component);
		}
		Renderer[] componentsInChildren = obj.GetComponentsInChildren<Renderer>(includeInactive: true);
		m_AllRenderer.Clear();
		Renderer[] array = componentsInChildren;
		foreach (Renderer item in array)
		{
			m_AllRenderer.Add(item);
		}
		MeshLoadComplete?.Invoke(this);
	}

	protected virtual void AttachedMeshToTargetSocket()
	{
		if (m_AvatarMesh != null && m_AvatarMeshGameObject != null)
		{
			m_AvatarMeshGameObject.transform.SetParent(DelayAttachedToTransform);
			m_AvatarMeshGameObject.transform.SetLocalPositionAndRotation(AttachedToTransformPosition, Quaternion.Euler(AttachedToTransformRotation));
			m_AvatarMeshGameObject.transform.localScale = AttachedToTransformScale;
			m_AttachedCallBack(m_AvatarMeshGameObject);
			TransitionToState(MeshLoadingState.AvatarModelHasAttachedToSocket);
		}
	}

	protected virtual void ResetMeshToDefaultActorSocket()
	{
		DelayAttachedToTransform = null;
		if (m_AvatarMesh != null && m_AvatarMeshGameObject != null)
		{
			m_AvatarMeshGameObject.transform.SetParent(m_DefaultAvatarSocketTS);
			m_AvatarMeshGameObject.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
			m_AvatarMeshGameObject.transform.localScale = Vector3.one;
			TransitionToState(MeshLoadingState.Init);
		}
	}

	public virtual void SetMeshAttachedToSocket(Transform transform, Action<object> callback, Vector3 pos = default(Vector3), Vector3 rot = default(Vector3), Vector3 localScale = default(Vector3))
	{
		if (transform == null)
		{
			DelayAttachedToTransform = null;
			m_AttachedCallBack = null;
			if (m_CurrentAvatarState != MeshLoadingState.AvatarModelLoading)
			{
				TransitionToState(MeshLoadingState.AvatarModelAttachToDefaultSocket);
			}
			return;
		}
		DelayAttachedToTransform = transform;
		AttachedToTransformPosition = pos;
		AttachedToTransformRotation = rot;
		AttachedToTransformScale = ((localScale != default(Vector3)) ? localScale : Vector3.one);
		m_AttachedCallBack = callback;
		if (m_CurrentAvatarState != MeshLoadingState.AvatarModelLoading)
		{
			TransitionToState(MeshLoadingState.AvatarModelAttachToSocket);
		}
	}

	public Transform FindTransformFromAvatarMesh(string socketName, int deep = 0, bool hasChild = false, bool debugError = true)
	{
		if (transformSocketFinder != null)
		{
			if (m_AvatarMeshGameObject != null)
			{
				return transformSocketFinder.FindSocket(socketName, hasChild, debugError);
			}
			return null;
		}
		return UnityUtil.FindSocketTsFromTarget(socketName, m_AvatarMeshGameObject.transform);
	}
}
