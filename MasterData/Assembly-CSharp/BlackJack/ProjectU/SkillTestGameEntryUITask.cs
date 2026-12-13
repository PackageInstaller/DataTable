using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU;

public class SkillTestGameEntryUITask(string _1) : GameEntryUITaskBase(_1)
{
	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EntryUILayer",
			m_layerResPath = "Assets/GameProject/Resources/UI/EntryUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EntryUILayer",
			m_attachPath = "EntryUIPrefab",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.ProjectUGameEntryUIController"),
			m_ctrlName = "GameEntryUIController"
		}
	};

	private ProjectUGameEntryUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => LayerDescArray1;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public LayerDesc[] LayerDescArray1
	{
		get
		{
			return LayerDescArray2;
		}
		set
		{
			LayerDescArray2 = value;
		}
	}

	public LayerDesc[] LayerDescArray2
	{
		get
		{
			return m_layerDescArray;
		}
		set
		{
			m_layerDescArray = value;
		}
	}

	protected override void PostOnLoadAllResCompleted()
	{
		m_mainCtrl = m_uiCtrlArray[0] as ProjectUGameEntryUIController;
		base.PostOnLoadAllResCompleted();
	}

	protected override void UpdateView()
	{
	}

	protected override void OnStreamingAssetsFilesProcessingStart()
	{
		m_mainCtrl.SetMsg("OnStreamingAssetsFilesProcessingStart");
		m_mainCtrl.SetProcessBar(_1: true, 0f);
	}

	protected override void OnStreamingAssetsFilesProcessingEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnStreamingAssetsFilesProcessingEnd fail");
		}
		m_mainCtrl.SetProcessBar(_1: true, 1f);
	}

	protected override void OnBundleDataLoadingStart()
	{
		m_mainCtrl.SetMsg("OnBundleDataLoadingStart");
		m_mainCtrl.SetProcessBar(_1: true, 0f);
	}

	protected override void OnBundleDataLoadingEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnBundleDataLoadingEnd fail");
		}
		m_mainCtrl.SetProcessBar(_1: true, 1f);
	}

	protected override void NotifyUserDownloadAndWait(long _1)
	{
		StartPreDownload();
	}

	protected override void OnAssetBundlePreUpdateingRefuse()
	{
	}

	protected override void OnAssetBundlePreUpdateingStart()
	{
		m_mainCtrl.SetMsg("OnAssetBundlePreUpdateingStart");
		m_mainCtrl.SetProcessBar(_1: true, 0f);
	}

	protected override void OnAssetBundlePreUpdateingEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnAssetBundlePreUpdateingEnd fail");
		}
		m_mainCtrl.SetProcessBar(_1: true, 1f);
	}

	protected override void OnAssetBundleManifestLoadingStart()
	{
		m_mainCtrl.SetMsg("OnAssetBundleManifestLoadingStart");
		m_mainCtrl.SetProcessBar(_1: true, 0f);
	}

	protected override void OnAssetBundleManifestLoadingEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnAssetBundleManifestLoadingEnd fail");
		}
		m_mainCtrl.SetProcessBar(_1: true, 1f);
	}

	protected override void OnLoadDynamicAssemblysStart()
	{
		m_mainCtrl.SetMsg("OnLoadDynamicAssemblysStart");
		m_mainCtrl.SetProcessBar(_1: true, 0f);
	}

	protected override void OnLoadDynamicAssemblysEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnLoadDynamicAssemblysEnd fail");
		}
		m_mainCtrl.SetProcessBar(_1: true, 1f);
	}

	protected override void OnStartLuaManagerStart()
	{
		m_mainCtrl.SetMsg("OnStartLuaManagerStart");
		m_mainCtrl.SetProcessBar(_1: true, 0f);
	}

	protected override void OnStartLuaManagerEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnStartLuaManagerEnd fail");
		}
		m_mainCtrl.SetProcessBar(_1: true, 1f);
	}

	protected override void OnLoadConfigDataStart()
	{
		m_mainCtrl.SetMsg("OnLoadConfigDataStart");
		m_mainCtrl.SetProcessBar(_1: true, 0f);
	}

	protected override void OnLoadConfigDataEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnLoadConfigDataEnd fail");
		}
		m_mainCtrl.SetProcessBar(_1: true, 1f);
	}

	protected override void OnStartAudioManagerStart()
	{
		m_mainCtrl.SetMsg("OnStartAudioManagerStart");
		m_mainCtrl.SetProcessBar(_1: true, 0f);
	}

	protected override void OnStartAudioManagerEnd(bool _1)
	{
		m_mainCtrl.SetMsg("OnStartAudioManagerEnd");
		m_mainCtrl.SetProcessBar(_1: true, 1f);
	}

	protected override void LaunchLogin()
	{
		NetWorkTransactionTask.EventReLoginBySession += ReLoginBySession;
		NetWorkTransactionTask.EventReturnToLoginUI += ReturnToLoginUI;
		NetWorkTransactionTask.EventShowUIWaiting += ShowUIWaiting;
		UIManager.Instance.EventReturnToLoginUI += ReturnToLoginUI;
		Stop();
	}

	protected override void UpdateView4StreamingAssetsFilesProcessing()
	{
	}

	protected override void UpdateView4BundleDataLoading()
	{
	}

	protected override void UpdateView4AssetBundlePreUpdateing()
	{
		m_mainCtrl.SetProcessBar(_1: true, ResourceManager.Instance.GetAssetBundleUpdateingPercent());
	}

	protected override void UpdateView4AssetBundleManifestLoading()
	{
	}

	private static void ReLoginBySession(Action _1)
	{
		ReloginBySessionUIIntent reloginBySessionUIIntent = new ReloginBySessionUIIntent("ReloginUITask", _1);
		if (UIManager.Instance.StartUITask(reloginBySessionUIIntent) == null)
		{
			Debug.LogError("StartUITask for ReloginUITask fail");
		}
	}

	private static void ReturnToLoginUI(bool _1)
	{
		if (UIManager.Instance.StartUITask(new UIIntent("LoginUITask"), true, true) == null)
		{
			Debug.LogError("StartUITask for LoginUITask fail");
		}
	}

	private static void ShowUIWaiting(bool _1)
	{
	}
}
