using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using AzurEngine.States;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene.WP;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using WorldPartition;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class ColliderStreaming
{
	public static bool ShowRuntimeCollider = false;

	public static int ColliderCount = 0;

	public static int MeshColliderCount = 0;

	public static int BoxColliderCount = 0;

	public static int SphereColliderCount = 0;

	public static int CapsuleColliderCount = 0;

	public static bool ReplaceNonTerrainMeshCollider;

	public static long PackageColliderObjectMaxTime = 2L;

	public static long ReleaseColliderObjectMaxTime = 1L;

	public static long SceneBlockUpdateMaxTime = 1L;

	public static bool UseColliderPrefab = false;

	public static bool AutoSelectColliderConfig = true;

	public readonly ProbeRegister register = new ProbeRegister();

	private Dictionary<int, SceneBlock> m_tempBlockDict = new Dictionary<int, SceneBlock>();

	private readonly HashSet<string> m_activeLevels = new HashSet<string>();

	private Transform m_root;

	private bool m_noColliderInScene;

	private string m_currentSceneName;

	private string m_platformName;

	private int m_currentBlockID;

	private Vector3 m_tracingPosition;

	private ColliderConfigData2SOData m_configData2;

	private bool m_colliderDirty;

	private bool m_needFreshLod;

	private readonly Dictionary<string, Action<bool, string>> m_pendingLevelCallbacks = new Dictionary<string, Action<bool, string>>();

	private bool m_levelChanging;

	public bool m_isLowLod;

	private ColliderBlockStorage m_colliderBlockStorage;

	private ColliderLoader m_colliderLoader;

	private WorldSceneColliderRuntimeData m_worldSceneColliderRuntimeData;

	private AssetHandle m_handle;

	private AssetHandle m_handleWP;

	private ColliderLoader2 m_colliderLoader2;

	private ColliderCellModuleRuntime m_wpCellModuleRuntime;

	private WPController m_wpController;

	private Material m_wireMat;

	private Mesh m_cubeMesh;

	private Mesh m_sphereMesh;

	private Mesh m_cylinderMesh;

	private AssetOperation m_wireMatHandle;

	private AssetOperation m_cubeHandle;

	private AssetOperation m_sphereHandle;

	private AssetOperation m_cylinderHandle;

	private MaterialPropertyBlock m_normalBlock;

	private MaterialPropertyBlock m_lowBlock;

	private MaterialPropertyBlock m_obstacleBlock;

	public Dictionary<int, SceneBlock> streamBlocks { get; private set; } = new Dictionary<int, SceneBlock>();

	public ColliderConfigData2SOData ConfigData2 => m_configData2;

	public ColliderBlockStorage ColliderBlockStorage => m_colliderBlockStorage;

	public ColliderLoader ColliderLoader => m_colliderLoader;

	public ColliderLoader2 ColliderLoader2 => m_colliderLoader2;

	public void Test2Normal()
	{
		m_needFreshLod = true;
		m_isLowLod = false;
	}

	public void Test2Low()
	{
		m_needFreshLod = true;
		m_isLowLod = true;
	}

	private void InitializeWPCollider()
	{
		if (m_wpController == null)
		{
			return;
		}
		RuntimeContext runtimeContext = m_wpController.RuntimeContext;
		bool flag = Define.projectType == EProjectType.Bundle;
		string location = (flag ? ColliderConstants.GetWPSceneColliderConfigBytesPath(runtimeContext.SceneName, runtimeContext.Platform) : ColliderConstants.GetWPSceneColliderConfigPath(runtimeContext.SceneName, runtimeContext.Platform));
		WPColliderRuntimeData wPColliderRuntimeData = null;
		if (flag)
		{
			if (AzurAssets.CheckRawLocationValid(location))
			{
				RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(location);
				if (rawFileHandle.Status == EOperationStatus.Succeed)
				{
					wPColliderRuntimeData = WPColliderRuntimeData.FromPath(rawFileHandle.GetRawFilePath());
				}
				rawFileHandle.Release();
			}
		}
		else if (AzurAssets.CheckLocationValid(location))
		{
			AssetHandle assetHandle = AzurAssets.LoadAssetSync<WPColliderBakeData>(location);
			if (assetHandle.Status == EOperationStatus.Succeed)
			{
				wPColliderRuntimeData = WPColliderRuntimeData.FromAsset(assetHandle.GetAssetObject<WPColliderBakeData>());
			}
			assetHandle.Release();
		}
		if (wPColliderRuntimeData != null)
		{
			m_wpCellModuleRuntime = new ColliderCellModuleRuntime();
			m_wpCellModuleRuntime.Initialize(wPColliderRuntimeData, m_wpController.CellMgr, m_root);
			m_wpController.RegisterModule(m_wpCellModuleRuntime);
		}
	}

	public void SetWPController(WPController controller)
	{
		m_wpController = controller;
		if (controller == null)
		{
			m_wpCellModuleRuntime?.Dispose();
			m_wpCellModuleRuntime = null;
		}
		InitializeWPCollider();
	}

	public void Initialize(string sceneName, string platformName)
	{
		m_currentSceneName = sceneName;
		m_platformName = platformName;
		InitRoot();
		if (AutoSelectColliderConfig)
		{
			string sceneColliderConfigNewBytesPath = ColliderConstants.GetSceneColliderConfigNewBytesPath(sceneName, platformName);
			string sceneColliderConfigNewPath = ColliderConstants.GetSceneColliderConfigNewPath(sceneName, platformName);
			UseColliderPrefab = AzurAssets.CheckRawLocationValid(sceneColliderConfigNewBytesPath) || AzurAssets.CheckLocationValid(sceneColliderConfigNewPath);
		}
		else
		{
			UseColliderPrefab = false;
		}
		MJLog.LogImportant("场景：{0} 加载Prefab碰撞：{1}", sceneName, UseColliderPrefab, ELogModule.Collider);
		if (!UseColliderPrefab)
		{
			string sceneColliderConfigPath = ColliderConstants.GetSceneColliderConfigPath(sceneName, platformName);
			if (AzurAssets.CheckLocationValid(sceneColliderConfigPath))
			{
				m_configData2?.Dispose();
				m_configData2 = SODataManager.GetSOData<ColliderConfigData2SOData>(sceneColliderConfigPath);
				InitColliderStorage();
				m_colliderLoader = new ColliderLoader();
				m_colliderLoader.Init(this, m_configData2, m_root);
				m_noColliderInScene = false;
				register.Init(m_configData2, m_worldSceneColliderRuntimeData);
			}
			else
			{
				m_noColliderInScene = true;
			}
		}
		else
		{
			bool flag = Define.projectType == EProjectType.Bundle;
			string location = (flag ? ColliderConstants.GetSceneColliderConfigNewBytesPath(sceneName, platformName) : ColliderConstants.GetSceneColliderConfigNewPath(sceneName, platformName));
			WorldSceneColliderRuntimeData worldSceneColliderRuntimeData = null;
			if (flag)
			{
				if (AzurAssets.CheckRawLocationValid(location))
				{
					RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(location);
					if (rawFileHandle.Status == EOperationStatus.Succeed)
					{
						worldSceneColliderRuntimeData = WorldSceneColliderRuntimeData.FromPath(rawFileHandle.GetRawFilePath());
					}
					rawFileHandle.Release();
				}
			}
			else if (AzurAssets.CheckLocationValid(location))
			{
				m_handle = AzurAssets.LoadAssetSync<WorldSceneColliderSOData>(location);
				if (m_handle.Status == EOperationStatus.Succeed)
				{
					worldSceneColliderRuntimeData = WorldSceneColliderRuntimeData.FromAsset(m_handle.GetAssetObject<WorldSceneColliderSOData>());
				}
			}
			if (worldSceneColliderRuntimeData != null && worldSceneColliderRuntimeData.HasColliderData())
			{
				m_worldSceneColliderRuntimeData = worldSceneColliderRuntimeData;
				m_colliderLoader2 = new ColliderLoader2();
				m_colliderLoader2.Init(m_worldSceneColliderRuntimeData, m_root);
				m_noColliderInScene = false;
				register.Init(m_configData2, m_worldSceneColliderRuntimeData);
			}
			else
			{
				m_noColliderInScene = true;
			}
		}
		m_currentBlockID = -1;
		ColliderCount = 0;
		MeshColliderCount = 0;
		BoxColliderCount = 0;
		CapsuleColliderCount = 0;
		SphereColliderCount = 0;
	}

	private void InitRoot()
	{
		if (m_root == null)
		{
			m_root = new GameObject("[Bigworld-Runtime-Colliders]").transform;
			m_root.SetParent(UniversalRenderPipeline.rootNode);
			m_root.localPosition = Vector3.zero;
			m_root.localRotation = Quaternion.identity;
			m_root.localScale = Vector3.one;
		}
	}

	public void Clear()
	{
		foreach (SceneBlock value in streamBlocks.Values)
		{
			value.Release();
		}
		streamBlocks.Clear();
		m_pendingLevelCallbacks.Clear();
		m_activeLevels.Clear();
		m_levelChanging = false;
		m_configData2?.Dispose();
		m_configData2 = null;
		m_wireMatHandle.Dispose();
		m_cubeHandle.Dispose();
		m_sphereHandle.Dispose();
		register.Clear();
		m_colliderBlockStorage?.Dispose();
		m_colliderBlockStorage = null;
		m_worldSceneColliderRuntimeData?.Dispose();
		m_worldSceneColliderRuntimeData = null;
		if (m_root != null)
		{
			CoreUtils.Destroy(m_root.gameObject);
			m_root = null;
		}
		m_colliderLoader?.Release();
		m_colliderLoader = null;
		m_colliderLoader2?.Release();
		m_colliderLoader2 = null;
		m_handle?.Release();
		m_handle = null;
		m_handleWP?.Release();
		m_handleWP = null;
	}

	public void ReleaseAllBlock()
	{
	}

	public void ClearPools()
	{
		m_colliderLoader?.ClearPools();
	}

	public void Update(Transform _transmit)
	{
		if (!EngineFeatureManager.IsEnabled(EngineFeature.Collider))
		{
			return;
		}
		if (!UseColliderPrefab)
		{
			if (m_configData2 == null)
			{
				return;
			}
		}
		else if (m_worldSceneColliderRuntimeData == null)
		{
			return;
		}
		if (_transmit == null)
		{
			return;
		}
		m_colliderDirty |= register.Update();
		m_tracingPosition = _transmit.position;
		int sceneBlockID = ColliderCoordinateSystem.GetSceneBlockID(m_tracingPosition, UseColliderPrefab ? m_worldSceneColliderRuntimeData.blockSize : m_configData2.BlockSize);
		if (m_colliderDirty || m_currentBlockID != sceneBlockID)
		{
			UpdateStreamBlocks(sceneBlockID);
		}
		m_colliderLoader?.Update();
		bool flag = true;
		foreach (SceneBlock value in streamBlocks.Values)
		{
			if (!value.allLoaded)
			{
				value.Update();
			}
			flag &= value.allLoaded;
		}
		if (flag)
		{
			if (m_levelChanging)
			{
				m_levelChanging = false;
				foreach (KeyValuePair<string, Action<bool, string>> pendingLevelCallback in m_pendingLevelCallbacks)
				{
					pendingLevelCallback.Value?.Invoke(arg1: true, pendingLevelCallback.Key);
				}
				m_pendingLevelCallbacks.Clear();
			}
			if (m_needFreshLod)
			{
				m_needFreshLod = false;
				foreach (SceneBlock value2 in streamBlocks.Values)
				{
					value2.RefreshLodMesh(m_isLowLod, m_configData2);
				}
			}
		}
		m_colliderDirty = false;
	}

	public void SetTracingPosition(Vector3 position)
	{
		m_tracingPosition = position;
	}

	public ColliderStreamingState IsStreamAllLoaded()
	{
		if (UseColliderPrefab)
		{
			if (m_worldSceneColliderRuntimeData == null && m_noColliderInScene)
			{
				return ColliderStreamingState.Suc;
			}
			if (m_worldSceneColliderRuntimeData == null)
			{
				return ColliderStreamingState.Suc;
			}
			int sceneBlockID = ColliderCoordinateSystem.GetSceneBlockID(m_tracingPosition, m_worldSceneColliderRuntimeData.blockSize);
			if (!m_worldSceneColliderRuntimeData.HasBlock(sceneBlockID))
			{
				return ColliderStreamingState.PosNotInBlock;
			}
			if (!streamBlocks.ContainsKey(sceneBlockID))
			{
				return ColliderStreamingState.PosBlockNotLoaded;
			}
		}
		else
		{
			if (m_configData2 == null && m_noColliderInScene)
			{
				return ColliderStreamingState.Suc;
			}
			if (m_configData2 == null)
			{
				return ColliderStreamingState.Suc;
			}
			int sceneBlockID2 = ColliderCoordinateSystem.GetSceneBlockID(m_tracingPosition, m_configData2.BlockSize);
			if (m_colliderBlockStorage != null && !m_colliderBlockStorage.HasBlock(sceneBlockID2))
			{
				return ColliderStreamingState.PosNotInBlock;
			}
			if (!streamBlocks.ContainsKey(sceneBlockID2))
			{
				return ColliderStreamingState.PosBlockNotLoaded;
			}
		}
		foreach (SceneBlock value in streamBlocks.Values)
		{
			if (!value.allLoaded)
			{
				return ColliderStreamingState.None;
			}
		}
		return ColliderStreamingState.Suc;
	}

	public bool IsInCollisionArea(Transform probeTransform)
	{
		if (probeTransform == null)
		{
			return false;
		}
		return IsInCollisionArea(probeTransform.position);
	}

	public bool IsInCollisionArea(Vector3 worldPosition)
	{
		if (UseColliderPrefab)
		{
			if (m_worldSceneColliderRuntimeData == null && m_noColliderInScene)
			{
				return true;
			}
			if (m_worldSceneColliderRuntimeData == null)
			{
				return false;
			}
		}
		else
		{
			if (m_configData2 == null && m_noColliderInScene)
			{
				return true;
			}
			if (m_configData2 == null)
			{
				return false;
			}
		}
		if (streamBlocks == null)
		{
			return false;
		}
		int sceneBlockID = ColliderCoordinateSystem.GetSceneBlockID(worldPosition, UseColliderPrefab ? m_worldSceneColliderRuntimeData.blockSize : m_configData2.BlockSize);
		if (streamBlocks == null || !streamBlocks.TryGetValue(sceneBlockID, out var value))
		{
			return false;
		}
		if (!value.allLoaded)
		{
			return false;
		}
		return true;
	}

	public CollisionSoundTag GetSoundTagComponent(Collider collider)
	{
		if (m_colliderLoader != null)
		{
			return m_colliderLoader.GetSoundTagComponent(collider);
		}
		if (m_colliderLoader2 != null)
		{
			return m_colliderLoader2.GetSoundTagComponent(collider);
		}
		return null;
	}

	public void Hide()
	{
	}

	public void ShowLevel(string levelName, bool visible, Action<bool, string> callback)
	{
		if (visible)
		{
			m_activeLevels.Add(levelName);
		}
		else
		{
			m_activeLevels.Remove(levelName);
		}
		m_levelChanging = true;
		m_colliderDirty = true;
		foreach (SceneBlock value in streamBlocks.Values)
		{
			value.SetLevels(m_activeLevels);
		}
		if (callback == null)
		{
			return;
		}
		if (visible)
		{
			m_pendingLevelCallbacks.set_Item(levelName, callback);
			return;
		}
		m_pendingLevelCallbacks.Remove(levelName);
		try
		{
			callback(arg1: true, levelName);
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
		}
	}

	public int GetRemainderColliderNum()
	{
		int num = 0;
		foreach (SceneBlock value in streamBlocks.Values)
		{
			num += value.GetReminderColliderNum();
		}
		return num;
	}

	public void CloseObstacleColliderObject()
	{
		foreach (SceneBlock value in streamBlocks.Values)
		{
			value.CloseObstacleColliderObject();
		}
	}

	public int GetPackColliderNum()
	{
		if (m_colliderLoader != null)
		{
			return m_colliderLoader.PackageColliderNum;
		}
		return 0;
	}

	public int GetReleaseColliderNum()
	{
		if (m_colliderLoader != null)
		{
			return m_colliderLoader.ReleaseColliderNum;
		}
		return 0;
	}

	private void OnLodChange(EAzurQuality quality)
	{
		m_isLowLod = quality == EAzurQuality.Low;
		m_needFreshLod = true;
	}

	private void InitColliderStorage()
	{
		string colliderBlockBytePath = ColliderConstants.GetColliderBlockBytePath(m_currentSceneName, m_platformName);
		if (AzurAssets.CheckRawLocationValid(colliderBlockBytePath))
		{
			RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(colliderBlockBytePath);
			string rawFilePath = rawFileHandle.GetRawFilePath();
			rawFileHandle?.Release();
			m_colliderBlockStorage = new ColliderBlockStorage(rawFilePath);
		}
	}

	private void UpdateStreamBlocks(int _newBlockId)
	{
		m_currentBlockID = _newBlockId;
		m_tempBlockDict.Clear();
		foreach (int sampleBlock in register.sampleBlocks)
		{
			if (m_tempBlockDict.ContainsKey(sampleBlock))
			{
				continue;
			}
			if (streamBlocks.TryGetValue(sampleBlock, out var value))
			{
				m_tempBlockDict.set_Item(sampleBlock, value);
				streamBlocks.Remove(sampleBlock);
			}
			else if (UseColliderPrefab)
			{
				if (m_worldSceneColliderRuntimeData != null && m_worldSceneColliderRuntimeData.HasBlock(sampleBlock))
				{
					value = new SceneBlock();
					value.Init(m_currentSceneName, sampleBlock, m_platformName, m_activeLevels, m_isLowLod, this, m_worldSceneColliderRuntimeData);
					m_tempBlockDict.set_Item(sampleBlock, value);
				}
			}
			else if (m_colliderBlockStorage != null && m_colliderBlockStorage.HasBlock(sampleBlock))
			{
				value = new SceneBlock();
				value.Init(m_currentSceneName, sampleBlock, m_platformName, m_activeLevels, m_isLowLod, this, m_worldSceneColliderRuntimeData);
				m_tempBlockDict.set_Item(sampleBlock, value);
			}
		}
		int[] sceneOffset = ColliderCoordinateSystem.sceneOffset9;
		foreach (int num in sceneOffset)
		{
			int num2 = _newBlockId + num;
			if (m_tempBlockDict.ContainsKey(num2))
			{
				continue;
			}
			if (streamBlocks.TryGetValue(num2, out var value2))
			{
				m_tempBlockDict.set_Item(num2, value2);
				streamBlocks.Remove(num2);
			}
			else if (UseColliderPrefab)
			{
				if (m_worldSceneColliderRuntimeData != null)
				{
					if (m_worldSceneColliderRuntimeData.HasBlock(num2))
					{
						value2 = new SceneBlock();
						value2.Init(m_currentSceneName, num2, m_platformName, m_activeLevels, m_isLowLod, this, m_worldSceneColliderRuntimeData);
						m_tempBlockDict.set_Item(num2, value2);
					}
					else if (num2 == _newBlockId)
					{
					}
				}
			}
			else if (m_colliderBlockStorage != null && m_colliderBlockStorage.HasBlock(num2))
			{
				value2 = new SceneBlock();
				value2.Init(m_currentSceneName, num2, m_platformName, m_activeLevels, m_isLowLod, this, m_worldSceneColliderRuntimeData);
				m_tempBlockDict.set_Item(num2, value2);
			}
		}
		foreach (SceneBlock value3 in streamBlocks.Values)
		{
			value3.Release();
		}
		streamBlocks.Clear();
		Dictionary<int, SceneBlock> tempBlockDict = m_tempBlockDict;
		Dictionary<int, SceneBlock> tempBlockDict2 = streamBlocks;
		Dictionary<int, SceneBlock> dictionary = (streamBlocks = tempBlockDict);
		m_tempBlockDict = tempBlockDict2;
	}

	public void TryGetLoadingCounts(out int loadedCount, out int totalCount)
	{
		loadedCount = 0;
		totalCount = 0;
		foreach (SceneBlock value in streamBlocks.Values)
		{
			loadedCount += value.GetLoadedCount();
			totalCount += value.GetLoadingCount();
		}
	}

	public void RuntimeColliderViewer()
	{
		if (m_wireMat == null)
		{
			m_wireMatHandle = AssetManager.Instance.LoadAssetSync<Material>("Config/World/ColliderPreview/mat_runtimeColliderPreview.mat", EAssetOperationModule.World);
			if (m_wireMatHandle.Success)
			{
				m_wireMat = m_wireMatHandle.GetAsset<Material>();
			}
		}
		if (m_cubeMesh == null)
		{
			m_cubeHandle = AssetManager.Instance.LoadAssetSync<Mesh>("Config/World/ColliderPreview/ast_cube.asset", EAssetOperationModule.World);
			if (m_cubeHandle.Success)
			{
				m_cubeMesh = m_cubeHandle.GetAsset<Mesh>();
			}
		}
		if (m_sphereMesh == null)
		{
			m_sphereHandle = AssetManager.Instance.LoadAssetSync<Mesh>("Config/World/ColliderPreview/ast_sphere.asset", EAssetOperationModule.World);
			if (m_sphereHandle.Success)
			{
				m_sphereMesh = m_sphereHandle.GetAsset<Mesh>();
			}
		}
		if (m_cylinderMesh == null)
		{
			m_cylinderHandle = AssetManager.Instance.LoadAssetSync<Mesh>("Config/World/ColliderPreview/ast_cylinder.asset", EAssetOperationModule.World);
			if (m_cylinderHandle.Success)
			{
				m_cylinderMesh = m_cylinderHandle.GetAsset<Mesh>();
			}
		}
		if (m_normalBlock == null)
		{
			m_normalBlock = new MaterialPropertyBlock();
			m_normalBlock.SetColor("_BaseColor", Color.green);
		}
		if (m_lowBlock == null)
		{
			m_lowBlock = new MaterialPropertyBlock();
			m_lowBlock.SetColor("_BaseColor", Color.blue);
		}
		if (m_obstacleBlock == null)
		{
			m_obstacleBlock = new MaterialPropertyBlock();
			m_obstacleBlock.SetColor("_BaseColor", new Color(1f, 0.4f, 0f));
		}
		if (!(m_wireMat != null) || !(m_cubeMesh != null) || !(m_sphereMesh != null))
		{
			return;
		}
		if (!UseColliderPrefab)
		{
			foreach (KeyValuePair<int, SceneBlock> streamBlock in streamBlocks)
			{
				SceneBlock value = streamBlock.Value;
				if (!value.allLoaded)
				{
					continue;
				}
				foreach (int blockMesh in value.blockMeshes)
				{
					MeshData meshData = m_colliderLoader?.GetMeshData(blockMesh);
					if (!meshData.colliderInfo2.isTrigger)
					{
						DrawCollider(meshData.collider, null);
					}
				}
			}
		}
		else
		{
			foreach (KeyValuePair<Collider, CollisionSoundTag> streamSoundTag in m_colliderLoader2.StreamSoundTags)
			{
				Collider key = streamSoundTag.Key;
				CollisionSoundTag value2 = streamSoundTag.Value;
				if (!key.isTrigger)
				{
					DrawCollider(key, value2);
				}
			}
		}
		foreach (KeyValuePair<int, SceneBlock> streamBlock2 in streamBlocks)
		{
			Collider obstacleColliderObject = streamBlock2.Value.ObstacleColliderObject;
			if (obstacleColliderObject != null && obstacleColliderObject.enabled)
			{
				DrawObstacleCollider(obstacleColliderObject);
			}
		}
	}

	private void DrawCollider(Collider collider, CollisionSoundTag tag)
	{
		if (collider == null)
		{
			return;
		}
		Matrix4x4 identity = Matrix4x4.identity;
		Mesh mesh = null;
		EColliderType colliderType = GetColliderType(collider);
		bool hasSoundTag = tag != null && tag.SoundNameVString.isValid;
		switch (colliderType)
		{
		case EColliderType.Box:
		{
			mesh = m_cubeMesh;
			BoxCollider boxCollider = (BoxCollider)collider;
			Vector3 s = Vector3.Scale(boxCollider.size, collider.transform.lossyScale);
			identity = Matrix4x4.TRS(collider.transform.TransformPoint(boxCollider.center), collider.transform.rotation, s);
			DrawMeshSubMeshes(mesh, identity, m_wireMat, hasSoundTag);
			break;
		}
		case EColliderType.Sphere:
		{
			mesh = m_sphereMesh;
			float radius = ((SphereCollider)collider).radius;
			identity = Matrix4x4.TRS(collider.transform.position, collider.transform.rotation, Vector3.one * radius);
			DrawMeshSubMeshes(mesh, identity, m_wireMat, hasSoundTag);
			break;
		}
		case EColliderType.Capsule:
		{
			CapsuleCollider capsuleCollider = (CapsuleCollider)collider;
			Vector3 vector = collider.transform.TransformPoint(capsuleCollider.center);
			Vector3 vector2;
			if (capsuleCollider.direction != 0)
			{
				vector2 = ((capsuleCollider.direction == 2) ? Vector3.forward : Vector3.up);
			}
			else
			{
				vector2 = Vector3.right;
			}
			Vector3 normalized = (collider.transform.rotation * vector2).normalized;
			Vector3 lossyScale = collider.transform.lossyScale;
			float num;
			if (capsuleCollider.direction != 0)
			{
				num = ((capsuleCollider.direction != 1) ? Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.y)) : Mathf.Max(Mathf.Abs(lossyScale.x), Mathf.Abs(lossyScale.z)));
			}
			else
			{
				num = Mathf.Max(Mathf.Abs(lossyScale.y), Mathf.Abs(lossyScale.z));
			}
			float num2 = capsuleCollider.radius * num;
			float num3 = Mathf.Abs(lossyScale.get_Item(capsuleCollider.direction));
			float num4 = Mathf.Max(capsuleCollider.height, capsuleCollider.radius * 2f) * num3;
			float num5 = Mathf.Max(0f, num4 - 2f * num2);
			if (m_cylinderMesh != null && num5 > 0.0001f)
			{
				float num6 = num2 * 2f;
				Vector3 vector3;
				if (capsuleCollider.direction == 1)
				{
					vector3 = new Vector3(num6, num5, num6);
				}
				else
				{
					vector3 = ((capsuleCollider.direction != 0) ? new Vector3(num6, num6, num5) : new Vector3(num5, num6, num6));
				}
				Vector3 size = m_cylinderMesh.bounds.size;
				Vector3 s2 = new Vector3((size.x > 1E-06f) ? (vector3.x / size.x) : 1f, (size.y > 1E-06f) ? (vector3.y / size.y) : 1f, (size.z > 1E-06f) ? (vector3.z / size.z) : 1f);
				Quaternion q = collider.transform.rotation * Quaternion.FromToRotation(Vector3.up, vector2);
				Matrix4x4 matrix = Matrix4x4.TRS(vector, q, s2);
				DrawMeshSubMeshes(m_cylinderMesh, matrix, m_wireMat, hasSoundTag);
			}
			if (m_sphereMesh != null)
			{
				Vector3 size2 = m_sphereMesh.bounds.size;
				float num7 = num2 * 2f;
				float num8 = ((size2.x > 1E-06f) ? (num7 / size2.x) : num7);
				Vector3 s3 = Vector3.one * num8;
				Vector3 vector4 = normalized * (num5 * 0.5f);
				Vector3 pos = vector + vector4;
				Vector3 pos2 = vector - vector4;
				Matrix4x4 matrix2 = Matrix4x4.TRS(pos, collider.transform.rotation, s3);
				Matrix4x4 matrix3 = Matrix4x4.TRS(pos2, collider.transform.rotation, s3);
				DrawMeshSubMeshes(m_sphereMesh, matrix2, m_wireMat, hasSoundTag);
				DrawMeshSubMeshes(m_sphereMesh, matrix3, m_wireMat, hasSoundTag);
			}
			break;
		}
		case EColliderType.Mesh:
		{
			MeshCollider meshCollider = collider as MeshCollider;
			if (meshCollider != null)
			{
				mesh = meshCollider.sharedMesh;
				if (mesh != null)
				{
					Bounds bounds = mesh.bounds;
					identity = collider.transform.localToWorldMatrix * Matrix4x4.Translate(bounds.center) * Matrix4x4.Scale(Vector3.one * 1.0005f) * Matrix4x4.Translate(-bounds.center);
					DrawMeshSubMeshes(mesh, identity, m_wireMat, hasSoundTag);
				}
			}
			break;
		}
		}
	}

	private void DrawObstacleCollider(Collider collider)
	{
		BoxCollider boxCollider = collider as BoxCollider;
		if (boxCollider == null)
		{
			DrawCollider(collider, null);
			return;
		}
		Vector3 s = Vector3.Scale(boxCollider.size, collider.transform.lossyScale);
		Matrix4x4 matrix = Matrix4x4.TRS(collider.transform.TransformPoint(boxCollider.center), collider.transform.rotation, s);
		for (int i = 0; i < m_cubeMesh.subMeshCount; i++)
		{
			Graphics.DrawMesh(m_cubeMesh, matrix, m_wireMat, 0, null, i, m_obstacleBlock);
		}
	}

	private EColliderType GetColliderType(Collider collider)
	{
		if (!(collider is BoxCollider))
		{
			if (!(collider is SphereCollider))
			{
				if (!(collider is CapsuleCollider))
				{
					if (collider is MeshCollider)
					{
						return EColliderType.Mesh;
					}
					return EColliderType.None;
				}
				return EColliderType.Capsule;
			}
			return EColliderType.Sphere;
		}
		return EColliderType.Box;
	}

	private void DrawMeshSubMeshes(Mesh mesh, Matrix4x4 matrix, Material mat, bool hasSoundTag)
	{
		if (!(mesh == null) && !(mat == null))
		{
			bool flag = mesh.name.Contains("_terrain_");
			for (int i = 0; i < mesh.subMeshCount; i++)
			{
				Graphics.DrawMesh(mesh, matrix, mat, 0, null, i, (hasSoundTag | flag) ? m_normalBlock : m_lowBlock);
			}
		}
	}
}
