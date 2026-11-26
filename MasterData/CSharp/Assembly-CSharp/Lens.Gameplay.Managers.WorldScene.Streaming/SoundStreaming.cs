using System.Collections.Generic;
using AzurEngine.States;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene.Streaming.Runtime;
using UnityEngine;
using WorldPartition;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class SoundStreaming
{
	private AssetHandle m_configDataHandle;

	private SoundGroupStreaming m_group;

	private AssetHandle m_footstepConfigDataHandle;

	private HashSet<int> m_footstepExistsBlocks;

	private FootstepAreaLayerManager m_footstepAreaLayerManager;

	private SoundRuntimeContext m_soundRuntimeContext;

	private string m_sceneName;

	private SoundCellModuleRuntime m_wpCellModuleRuntime;

	private WPController m_wpController;

	private const string HomeLevelPrefix = "homelv_";

	public void Initialize(string sceneName, string platformName)
	{
		m_sceneName = sceneName;
		m_soundRuntimeContext = null;
		if (Define.projectType == EProjectType.Bundle)
		{
			string bakingSoundDataBytesPath = SoundConstants.GetBakingSoundDataBytesPath(sceneName, platformName);
			if (AzurAssets.CheckRawLocationValid(bakingSoundDataBytesPath))
			{
				RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(bakingSoundDataBytesPath);
				if (rawFileHandle.Status == EOperationStatus.Succeed)
				{
					SoundRuntimeBlob soundRuntimeBlob = SceneSoundRuntimeBuilder.DeserializeFromFile(rawFileHandle.GetRawFilePath());
					if (soundRuntimeBlob != null)
					{
						m_soundRuntimeContext = new SoundRuntimeContext(soundRuntimeBlob);
					}
				}
				rawFileHandle.Release();
			}
		}
		if (m_soundRuntimeContext != null)
		{
			WorldSceneSoundManager.InitContext(m_soundRuntimeContext);
			if (m_soundRuntimeContext.Blob.baseTileSize <= 0)
			{
				m_soundRuntimeContext.Blob.baseTileSize = 64;
			}
			SoundConstants.baseBlockSize = new Vector2Int(m_soundRuntimeContext.Blob.baseTileSize, m_soundRuntimeContext.Blob.baseTileSize);
		}
		else
		{
			SoundConstants.baseBlockSize = new Vector2Int(64, 64);
		}
		m_group = new SoundGroupStreaming();
		m_group.Initialize(m_sceneName, platformName);
		if (m_soundRuntimeContext != null)
		{
			m_group.BindContext(m_soundRuntimeContext);
		}
		m_footstepAreaLayerManager = new FootstepAreaLayerManager();
		m_footstepAreaLayerManager.Initialize(m_sceneName, platformName);
		m_footstepExistsBlocks = null;
	}

	public void ShowLevel(string levelName, bool enable)
	{
		m_group?.SetLevelActive(levelName, enable);
		if (!string.IsNullOrEmpty(levelName) && levelName.StartsWith("homelv_"))
		{
			if (enable)
			{
				m_footstepAreaLayerManager?.LoadLayer(levelName);
			}
			else
			{
				m_footstepAreaLayerManager?.UnloadLayer(levelName);
			}
		}
	}

	public void GetFootstepInfoIndex(Vector3 position, out uint footstepIndex, out uint footGrassIndex)
	{
		m_footstepAreaLayerManager.GetFootstepInfoIndex(position, out footstepIndex, out footGrassIndex);
	}

	public void SetWPController(WPController controller)
	{
		m_wpController = controller;
		if (controller == null)
		{
			m_wpCellModuleRuntime?.Dispose();
			m_wpCellModuleRuntime = null;
		}
		else
		{
			InitializeWPSound();
		}
	}

	private void InitializeWPSound()
	{
		if (m_wpController == null)
		{
			return;
		}
		RuntimeContext runtimeContext = m_wpController.RuntimeContext;
		bool flag = Define.projectType == EProjectType.Bundle;
		string location = (flag ? SoundConstants.GetWPBakingSoundDataBytesPath(runtimeContext.SceneName, runtimeContext.Platform) : SoundConstants.GetWPBakingSoundDataSOPath(runtimeContext.SceneName, runtimeContext.Platform));
		WPSoundRuntimeData wPSoundRuntimeData = null;
		if (flag && AzurAssets.CheckRawLocationValid(location))
		{
			RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(location);
			if (rawFileHandle.Status == EOperationStatus.Succeed)
			{
				wPSoundRuntimeData = WPSoundRuntimeData.FromPath(rawFileHandle.GetRawFilePath());
			}
			rawFileHandle.Release();
		}
		if (wPSoundRuntimeData != null)
		{
			WorldSceneSoundManager.SetWPSceneInfo(runtimeContext.SceneName, runtimeContext.Platform);
			m_wpCellModuleRuntime = new SoundCellModuleRuntime();
			m_wpCellModuleRuntime.Initialize(wPSoundRuntimeData);
			m_wpController.RegisterModule(m_wpCellModuleRuntime);
		}
	}

	public void Clear()
	{
		m_wpCellModuleRuntime?.Dispose();
		m_wpCellModuleRuntime = null;
		m_wpController = null;
		m_configDataHandle?.Release();
		m_footstepConfigDataHandle?.Release();
		m_footstepExistsBlocks = null;
		m_footstepAreaLayerManager?.Clear();
		m_footstepAreaLayerManager = null;
		m_group?.Clear();
		m_group = null;
		WorldSceneSoundManager.FreeAllSound();
		m_soundRuntimeContext = null;
	}

	public void Update(Transform transmit)
	{
		if (EngineFeatureManager.IsEnabled(EngineFeature.SceneAudio))
		{
			if (m_soundRuntimeContext != null)
			{
				m_group?.Update(transmit.localPosition, m_soundRuntimeContext);
			}
			if (m_footstepAreaLayerManager != null)
			{
				m_footstepAreaLayerManager.Update(transmit.localPosition);
			}
		}
	}
}
