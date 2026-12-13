using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU;

namespace BlackJack.BJFramework.Runtime.UI;

public abstract class GameEntryUITaskBase : UITaskBase
{
	protected bool? m_startBundlePreDownloadByPlayer;

	protected int m_configDataInitLoadCount;

	public GameEntryUITaskBase(string _1)
		: base(_1)
	{
	}

	protected override void PostUpdateView()
	{
		if (ResourceManager.Instance.State == ResourceManager.RMState.Inited)
		{
			m_corutineHelper.StartCorutine(EntryPipeLine);
		}
	}

	protected virtual IEnumerator EntryPipeLine()
	{
		bool? ret = null;
		OnPipelineProcessingStart();
		yield return Singleton<ServerSettingManager>.Instance.InitServerSettingManager();
		if (!Singleton<ServerSettingManager>.Instance.ServerSettingSuccess)
		{
			OnServerSettingFail();
			yield break;
		}
		OnServerSettingSuccess();
		if (!UpdateAssetBundleDownloadUrl())
		{
			Debug.LogError("GameEntryUITaskBase::UpdateAssetBundleDownloadUrl failed! Skip EntryPipeLine");
			yield break;
		}
		ResourceManager.Instance.CheckBundleCache();
		ResourceManager.Instance.SetLoadPersistentFirst(Singleton<ServerSettingManager>.Instance.GetLoadPersistentFirst());
		GameManager.LogDeviceMemory("StreamingAssets begin");
		OnStreamingAssetsFilesProcessingStart();
		bool tret7;
		ResourceManager.Instance.StartStreamingAssetsFilesProcessing((bool flag) =>
		{
			ret = (tret7 = flag);
			OnStreamingAssetsFilesProcessingEnd(flag);
		});
		while (!ret.HasValue)
		{
			yield return null;
		}
		if (!ret.Value)
		{
			Debug.LogError("EntryPipeLine fail after StartStreamingAssetsFilesProcessing");
			yield break;
		}
		ret = null;
		GameManager.LogDeviceMemory("StreamingAssets end");
		GameManager.LogDeviceMemory("BundleData begin");
		OnBundleDataLoadingStart();
		ResourceManager.Instance.StartBundleDataLoading((ResourceManager.StateErrorCode stateErrorCode) =>
		{
			bool flag = stateErrorCode == ResourceManager.StateErrorCode.Success || stateErrorCode == ResourceManager.StateErrorCode.BasicVersionMisMatch;
			ret = (tret7 = flag);
			OnBundleDataLoadingEnd(flag);
		});
		while (!ret.HasValue)
		{
			yield return null;
		}
		if (!ret.Value)
		{
			Debug.LogError("EntryPipeLine fail after StartBundleDataLoading");
			yield break;
		}
		ret = null;
		GameManager.LogDeviceMemory("BundleData end");
		if (!GameManager.Instance.GameClientSetting.ResourcesSetting.DisableAssetBundleDownload && GameManager.Instance.GameClientSetting.LoginSetting.BasicVersion != ResourceManager.Instance.GetBundleDataBasicVersion())
		{
			Debug.LogError($"EntryPipeLine fail BasicVersion Unmatch, basicVersion = {GameManager.Instance.GameClientSetting.LoginSetting.BasicVersion}, bundleVersion = {ResourceManager.Instance.GetBundleDataBasicVersion()}");
			OnBasicVersionUnmatch();
			yield break;
		}
		long totalPreUpdateingDownloadBytes = ResourceManager.Instance.GetTotalPreUpdateingDownloadBytes();
		if (totalPreUpdateingDownloadBytes != 0L)
		{
			Debug.Log($"NotifyUserDownloadAndWait bytes={totalPreUpdateingDownloadBytes}");
			NotifyUserDownloadAndWait(totalPreUpdateingDownloadBytes);
			while (!m_startBundlePreDownloadByPlayer.HasValue)
			{
				yield return null;
			}
			if (!m_startBundlePreDownloadByPlayer.Value)
			{
				Debug.Log("BundlePreUpdateing cancel by player");
				OnAssetBundlePreUpdateingRefuse();
				yield break;
			}
			OnAssetBundlePreUpdateingStart();
			ResourceManager.Instance.StartAssetBundlePreUpdateing((bool flag) =>
			{
				ret = (tret7 = flag);
				OnAssetBundlePreUpdateingEnd(flag);
			});
			while (!ret.HasValue)
			{
				yield return null;
			}
			if (!ret.Value)
			{
				Debug.LogError("EntryPipeLine fail after StartAssetBundlePreUpdateing");
				yield break;
			}
			ret = null;
		}
		GameManager.LogDeviceMemory("BundleManifest begin");
		OnAssetBundleManifestLoadingStart();
		ResourceManager.Instance.StartAssetBundleManifestLoading((bool flag) =>
		{
			ret = (tret7 = flag);
			OnAssetBundleManifestLoadingEnd(flag);
		});
		while (!ret.HasValue)
		{
			yield return null;
		}
		if (!ret.Value)
		{
			Debug.LogError("EntryPipeLine fail after StartAssetBundleManifestLoading");
			yield break;
		}
		ret = null;
		GameManager.LogDeviceMemory("BundleManifest end");
		if (!Singleton<ServerSettingManager>.Instance.GetKeepInitBundlePaths())
		{
			Debug.LogWarning("EntryPipeLine BundleManifest end clean bundle asset paths");
			ResourceManager.Instance.ClearStreamingAssetBundleAssetList();
		}
		ret = null;
		GameManager.LogDeviceMemory("配置加载 begin");
		OnLoadConfigDataStart();
		GameManager.Instance.StartLoadConfigData((bool flag) =>
		{
			ret = (tret7 = flag);
			OnLoadConfigDataEnd(flag);
		}, out m_configDataInitLoadCount);
		while (!ret.HasValue)
		{
			yield return null;
		}
		if (!ret.Value)
		{
			Debug.LogError("EntryPipeLine fail after StartLoadConfigData");
			yield break;
		}
		ret = null;
		GameManager.LogDeviceMemory("配置加载 end");
		GameManager.LogDeviceMemory("音频文件处理 begin");
		OnStartAudioManagerStart();
		GameManager.Instance.StartAudioManager((bool flag) =>
		{
			ret = (tret7 = flag);
			OnStartAudioManagerEnd(flag);
		});
		while (!ret.HasValue)
		{
			yield return null;
		}
		if (!ret.Value)
		{
			Debug.LogError("EntryPipeLine fail after StartAudioManager");
			yield break;
		}
		ret = null;
		GameManager.LogDeviceMemory("音频文件处理 end");
		GameManager.LogDeviceMemory("初始化UItask的注册信息 begin");
		ret = InitUITaskRegister();
		if (!ret.Value)
		{
			Debug.LogError("EntryPipeLine fail in InitUITaskRegister");
			yield break;
		}
		ret = null;
		GameManager.LogDeviceMemory("初始化UItask的注册信息 end");
		GameManager.LogDeviceMemory("进行图形相关的初始化设置 begin");
		GameManager.Instance.InitGraphSetting((bool flag) =>
		{
			ret = (tret7 = flag);
		});
		while (!ret.HasValue)
		{
			yield return null;
		}
		if (!ret.Value)
		{
			Debug.LogError("EntryPipeLine fail in InitGraphSetting");
			yield break;
		}
		ret = null;
		GameManager.LogDeviceMemory("进行图形相关的初始化设置 end");
		GameManager.Instance.DeleteOverdueLogFile();
		LaunchLogin();
	}

	protected virtual void OnServerSettingSuccess()
	{
		Debug.Log("OnServerSettingSuccess");
	}

	protected virtual void OnServerSettingFail()
	{
		Debug.Log("OnServerSettingFail");
	}

	protected bool UpdateAssetBundleDownloadUrl()
	{
		if (GameManager.Instance.GameClientSetting.ResourcesSetting.DisableAssetBundleDownload)
		{
			return true;
		}
		string vaildAssetBundleDownLoadUrl = Singleton<ServerSettingManager>.Instance.VaildAssetBundleDownLoadUrl;
		if (string.IsNullOrEmpty(vaildAssetBundleDownLoadUrl))
		{
			Debug.Log("GameEntryUITaskBase:UpdateAssetBundleDownloadUrl string.IsNullOrEmpty(vaildBundleDownloadUrl)");
			return OnUpdateAssetBundleDownloadUrl(_1: false);
		}
		ResourceManager.Instance.SetDownloadBundleUrl(vaildAssetBundleDownLoadUrl);
		return OnUpdateAssetBundleDownloadUrl(_1: true);
	}

	protected virtual bool OnUpdateAssetBundleDownloadUrl(bool _1)
	{
		return true;
	}

	protected virtual void OnUpdateBundleDownloadUrlStart()
	{
		Debug.Log("OnUpdateBundleDownloadUrlStart");
	}

	protected virtual void OnUpdateBundleDownloadUrlEnd(bool _1)
	{
		Debug.Log("OnUpdateBundleDownloadUrlEnd ret:" + _1);
	}

	protected virtual void OnPipelineProcessingStart()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnStreamingAssetsFilesProcessingStart()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnStreamingAssetsFilesProcessingEnd(bool _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void OnBundleDataLoadingStart()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnBundleDataLoadingEnd(bool _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void OnBasicVersionUnmatch()
	{
		throw new NotImplementedException();
	}

	protected virtual void NotifyUserDownloadAndWait(long _1)
	{
		throw new NotImplementedException();
	}

	public void StartPreDownload()
	{
		m_startBundlePreDownloadByPlayer = true;
	}

	public void RefusePreDownload()
	{
		m_startBundlePreDownloadByPlayer = false;
	}

	protected virtual void OnAssetBundlePreUpdateingRefuse()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnAssetBundlePreUpdateingStart()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnAssetBundlePreUpdateingEnd(bool _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void OnAssetBundleManifestLoadingStart()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnAssetBundleManifestLoadingEnd(bool _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void OnLoadDynamicAssemblysStart()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnLoadDynamicAssemblysEnd(bool _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void OnStartLuaManagerStart()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnStartLuaManagerEnd(bool _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void OnStartHotfixManagerStart()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnStartHotfixManagerEnd(bool _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void OnLoadConfigDataStart()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnLoadingConfigData(float _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void OnLoadConfigDataEnd(bool _1)
	{
		throw new NotImplementedException();
	}

	protected virtual void OnStartAudioManagerStart()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnStartAudioManagerEnd(bool _1)
	{
		throw new NotImplementedException();
	}

	protected virtual bool InitUITaskRegister()
	{
		if (ClassLoader.Instance.CreateInstance(new TypeDNName(GameManager.Instance.GameClientSetting.UITaskRegisterTypeDNName)) == null)
		{
			Debug.LogError("UITaskRegister fail");
			return false;
		}
		return true;
	}

	protected virtual void LaunchLogin()
	{
		Debug.Log("GameEntryUITaskBase.LaunchLogin");
		Stop();
		if (UIManager.Instance.StartUITask(new UIIntent("LoginUITask"), true) == null)
		{
			Debug.LogError("StartUITask for LoginUITask fail");
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		switch (ResourceManager.Instance.State)
		{
		case ResourceManager.RMState.StreamingAssetsFilesProcessing:
			UpdateView4StreamingAssetsFilesProcessing();
			break;
		case ResourceManager.RMState.BundleDataLoading:
			UpdateView4BundleDataLoading();
			break;
		case ResourceManager.RMState.AssetBundlePreUpdateing:
			UpdateView4AssetBundlePreUpdateing();
			break;
		case ResourceManager.RMState.AssetBundleManifestLoading:
			UpdateView4AssetBundleManifestLoading();
			break;
		case ResourceManager.RMState.StreamingAssetsFilesProcessEnd:
		case ResourceManager.RMState.BundleDataLoadEnd:
		case ResourceManager.RMState.AssetBundlePreUpdateEnd:
			break;
		}
	}

	protected virtual void UpdateView4StreamingAssetsFilesProcessing()
	{
		throw new NotImplementedException();
	}

	protected virtual void UpdateView4BundleDataLoading()
	{
		throw new NotImplementedException();
	}

	protected virtual void UpdateView4AssetBundlePreUpdateing()
	{
		throw new NotImplementedException();
	}

	protected virtual void UpdateView4AssetBundleManifestLoading()
	{
		throw new NotImplementedException();
	}
}
