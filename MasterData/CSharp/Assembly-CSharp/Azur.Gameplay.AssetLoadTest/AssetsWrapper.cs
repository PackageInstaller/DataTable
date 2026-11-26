using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Azur.Gameplay.AssetLoadTest;

public class AssetsWrapper
{
	private string m_AssetPath;

	private AssetsRecorder m_Recorder = new AssetsRecorder();

	private bool m_ReqLoadFlag;

	public bool m_HasLoaded;

	public float m_LoadStartTime;

	public float m_UnLoadStartTime;

	private AssetOperation m_Handle;

	private LoadTestConst.TestLoadStrategy currentStrategy;

	private UnityEngine.Object m_ResourceObject;

	public string AssetPath => m_AssetPath;

	public Type ResourceType { get; private set; }

	public LoadTestConst.AssetsType Type { get; private set; }

	public LoadTestConst.AssetsStage Statge { get; private set; }

	public AssetsRecorder Recorder => m_Recorder;

	public bool IsLoadingOrLoaded
	{
		get
		{
			if (!m_IsLoading)
			{
				return m_HasLoaded;
			}
			return true;
		}
	}

	public bool m_IsLoading => Statge == LoadTestConst.AssetsStage.Loading;

	public AssetsWrapper(string path, LoadTestConst.AssetsType type)
	{
		m_AssetPath = path;
		m_Recorder.Init(this);
		Type = type;
	}

	public bool IsValid()
	{
		if (string.IsNullOrEmpty(m_AssetPath))
		{
			return false;
		}
		return true;
	}

	public void Load(LoadTestConst.TestLoadStrategy loadStrategy)
	{
		m_ReqLoadFlag = true;
		currentStrategy = loadStrategy;
	}

	public void UnLoad()
	{
		m_ReqLoadFlag = false;
	}

	private void InternalTryLoad()
	{
		m_LoadStartTime = Time.realtimeSinceStartup;
		if (currentStrategy == LoadTestConst.TestLoadStrategy.AzurAssetsAsync)
		{
			m_Handle = AssetManager.Instance.LoadAssetAsync<UnityEngine.Object>(m_AssetPath, EAssetOperationModule.World);
		}
		Statge = LoadTestConst.AssetsStage.Loading;
	}

	private void InternalTryUnLoad()
	{
		if (currentStrategy == LoadTestConst.TestLoadStrategy.AzurAssetsAsync)
		{
			m_Handle.Dispose(0f);
		}
		m_ReqLoadFlag = false;
		m_ResourceObject = null;
		Statge = LoadTestConst.AssetsStage.UnLoading;
		m_HasLoaded = false;
		m_UnLoadStartTime = Time.realtimeSinceStartup;
	}

	private void OnLoadDone(bool success)
	{
		Statge = LoadTestConst.AssetsStage.LoadDone;
		m_HasLoaded = success;
		LoadTestConst.SingleData data = default;
		if (success)
		{
			data.scucess = true;
			data.cost = Time.realtimeSinceStartup - m_LoadStartTime;
		}
		else
		{
			data.scucess = false;
			data.cost = float.NaN;
		}
		m_Recorder.RecordOne(data);
	}

	public void Update()
	{
		if (Statge == LoadTestConst.AssetsStage.NotLoad)
		{
			if (m_ReqLoadFlag)
			{
				InternalTryLoad();
			}
		}
		else if (Statge == LoadTestConst.AssetsStage.Loading)
		{
			if (m_Handle.IsValid)
			{
				if (m_Handle.IsDone)
				{
					if (m_Handle.Success)
					{
						m_ResourceObject = m_Handle.GetAsset<UnityEngine.Object>();
						ResourceType = m_ResourceObject.GetType();
						OnLoadDone(success: true);
					}
					else if (!m_Handle.Success)
					{
						MJLog.LogError("资源加载失败 {0} /n{1}", m_AssetPath, m_Handle.IsValid);
						OnLoadDone(success: false);
					}
				}
			}
			else
			{
				Statge = LoadTestConst.AssetsStage.NotLoad;
			}
		}
		else if (Statge == LoadTestConst.AssetsStage.LoadDone)
		{
			if (!m_ReqLoadFlag)
			{
				InternalTryUnLoad();
			}
		}
		else if (Statge == LoadTestConst.AssetsStage.UnLoading && Time.realtimeSinceStartup - m_UnLoadStartTime >= 0.5f)
		{
			Statge = LoadTestConst.AssetsStage.NotLoad;
		}
	}
}
