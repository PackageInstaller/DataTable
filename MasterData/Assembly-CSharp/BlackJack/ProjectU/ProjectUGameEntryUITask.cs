using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Loc;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using GameProject.Script.Runtime.Static.GameEntry;
using ProjectU.BT;
using UnityEngine;
using behaviac;

namespace BlackJack.ProjectU;

public class ProjectUGameEntryUITask(string _1) : GameEntryUITaskBase(_1)
{
	private const float mcsAutodownloadSize = 5f;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EntryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Resources_ABS/EntryUI/EntryUIPrefab.prefab",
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

	private string msPath = "Assets/GameProject/RuntimeAssets/SensitiveWord/swearwords.txt";

	private ProjectUGameEntryLoc m_projectUGameEntryLoc;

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

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_projectUGameEntryLoc = new ProjectUGameEntryLoc(GameManager.Instance.CurrLocalization);
		m_projectUGameEntryLoc.ReadGameEntryLang();
		Singleton<ProjectUGameStateMachine>.Instance._0024gOb(ProjectUGameStateMachine.E_GAMESTATE.E_ENTRY);
		return base.OnStart(_1, _1);
	}

	protected override void PostOnLoadAllResCompleted()
	{
		m_mainCtrl = m_uiCtrlArray[0] as ProjectUGameEntryUIController;
		base.PostOnLoadAllResCompleted();
	}

	protected override void PostUpdateView()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.SetEntryLoc(m_projectUGameEntryLoc);
		}
		if (!m_currPipeLineCtx.m_isTaskResume && !m_currPipeLineCtx.m_isInitPipeLine)
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateShowUIProcess(), _1: true, delegate
		{
			if (ResourceManager.Instance.State == ResourceManager.RMState.Inited)
			{
				m_corutineHelper.StartCorutine(EntryPipeLine);
			}
		});
	}

	protected override void OnServerSettingFail()
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.ServerConfigAcquiredFailed]);
		m_mainCtrl.MsgBoxCtrl.Show(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.ServerConfigAcquiredFailed_QuitGame], Application.Quit, Application.Quit, 1);
		base.OnServerSettingFail();
	}

	protected override void OnPipelineProcessingStart()
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.ConnectServer]);
		m_mainCtrl.SetProcessBar(_1: true, 0f);
	}

	protected override void OnStreamingAssetsFilesProcessingStart()
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.BeginToProcessFiles]);
		m_mainCtrl.SetProcessBar(_1: true, 0.1f);
	}

	protected override void OnStreamingAssetsFilesProcessingEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnStreamingAssetsFilesProcessingEnd fail");
		}
		m_mainCtrl.SetProcessBar(_1: true, 0.15f);
		GC.Collect();
	}

	protected override bool OnUpdateAssetBundleDownloadUrl(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.HotFixServerAcquiredFailed]);
			m_mainCtrl.MsgBoxCtrl.Show(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.HotFixServerAcquiredFailed_QuitGame], Application.Quit, Application.Quit, 1);
		}
		return _1;
	}

	protected override void OnBundleDataLoadingStart()
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.BeginToLoadFiles]);
	}

	protected override void OnBundleDataLoadingEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnBundleDataLoadingEnd fail");
			m_mainCtrl.MsgBoxCtrl.Show(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.HotFixServerAcquiredFailed_QuitGame], Application.Quit, Application.Quit, 1);
		}
		GC.Collect();
		m_mainCtrl.SetProcessBar(_1: true, 0.2f);
	}

	protected override void NotifyUserDownloadAndWait(long _1)
	{
		float num = (float)_1 / 1048576f;
		if (num < 5f)
		{
			StartPreDownload();
			Singleton<SDKProxy>.Instance.Event(15);
			return;
		}
		m_mainCtrl.MsgBoxCtrl.Show(string.Format("{1}{0:N2}M{2}", num, m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.ExpectedDownload], m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.Data]), () =>
		{
			StartPreDownload();
			Singleton<SDKProxy>.Instance.Event(15);
		}, () =>
		{
			RefusePreDownload();
		}, 2);
	}

	protected override void OnAssetBundlePreUpdateingRefuse()
	{
		Application.Quit();
	}

	protected override void OnAssetBundlePreUpdateingStart()
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.BeginUpdateFiles]);
	}

	protected override void OnAssetBundlePreUpdateingEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnAssetBundlePreUpdateingEnd fail");
			m_mainCtrl.MsgBoxCtrl.Show(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.HotFixFailed_PlzRestart], Application.Quit, null, 1);
		}
		Singleton<SDKProxy>.Instance.Event(19);
		m_mainCtrl.SetProcessBar(_1: true, 0.3f);
		GC.Collect();
	}

	protected override void OnAssetBundleManifestLoadingStart()
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.BeginToLoadResFiles]);
		Singleton<SDKProxy>.Instance.Event(50);
	}

	protected override void OnAssetBundleManifestLoadingEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnAssetBundleManifestLoadingEnd fail");
		}
		ResourceManager.Instance.LoadResidentAssetBundle();
		ResourceManager.Instance.ShaderWarmup("shader_abs.b");
		m_mainCtrl.SetProcessBar(_1: true, 0.4f);
		GC.Collect();
	}

	protected override void OnLoadDynamicAssemblysStart()
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.BeginToProcessProgramFiles]);
	}

	protected override void OnLoadDynamicAssemblysEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnLoadDynamicAssemblysEnd fail");
		}
	}

	protected override void OnStartLuaManagerStart()
	{
	}

	protected override void OnStartLuaManagerEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnStartLuaManagerEnd fail");
		}
	}

	protected override void OnLoadConfigDataStart()
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.BeginToLoadConfigFiles]);
	}

	protected override void OnLoadConfigDataEnd(bool _1)
	{
		if (!_1)
		{
			m_mainCtrl.SetMsg("OnLoadConfigDataEnd fail");
		}
		m_mainCtrl.SetProcessBar(_1: true, 0.9f);
		Singleton<Loader>.Instance._0024mg("Assets/GameProject/RuntimeAssets/BTTree_ABS/", "bttree_abs.b");
		Debug.Log($"behaviac totalsignature={AgentMeta.TotalSignature}");
		Singleton<QualityManager>.CreateInstance();
		GC.Collect();
	}

	protected override void OnStartAudioManagerStart()
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.BeginToProcessAudioFiles]);
	}

	protected override void OnStartAudioManagerEnd(bool _1)
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.EndProcessAudioFiles]);
		m_mainCtrl.SetProcessBar(_1: true, 1f);
		GC.Collect();
	}

	protected override void OnStartHotfixManagerStart()
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.BeginToProcessHotfixFiles]);
	}

	protected override void OnStartHotfixManagerEnd(bool _1)
	{
		m_mainCtrl.SetMsg(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.EndProcessHotfixFiles]);
		m_mainCtrl.SetProcessBar(_1: true, 0.6f);
		GC.Collect();
	}

	protected override void LaunchLogin()
	{
		Singleton<TouchEffectSystem>.CreateInstance();
		NetWorkTransactionTask.EventReLoginBySession += ReLoginBySession;
		NetWorkTransactionTask.EventReturnToLoginUI += ReturnToLoginUI;
		NetWorkTransactionTask.EventShowUIWaiting += ShowUIWaiting;
		UIManager.Instance.EventReturnToLoginUI += ReturnToLoginUI;
		AudioPlayUtility.SetVolume(BlackJack.BJFramework.Runtime.AudioType.Sound, 0f);
		new HeartBeatTask().Start();
		Debug.Log($"[GameEntry]Version Data: {CommonUtility.GetVersionData()}");
		base.LaunchLogin();
		Resources.UnloadUnusedAssets();
		Singleton<SDKProxy>.Instance.Event(51);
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
		float num = 1048576f;
		float num2 = (float)ResourceManager.Instance.GetPreUpdateingDownloadedBytes() / num;
		float num3 = (float)ResourceManager.Instance.GetTotalPreUpdateingDownloadBytes() / num;
		m_mainCtrl.SetProcessBarTxt($"{num2:N2}M/{num3:N2}M");
	}

	protected override void UpdateView4AssetBundleManifestLoading()
	{
	}

	protected override void OnBasicVersionUnmatch()
	{
		m_mainCtrl.MsgBoxCtrl.Show(m_projectUGameEntryLoc[ProjectUGameEntryLoc_EText.GameUpdateOk_PlzRestart], Application.Quit, null, 1);
	}

	private void LoadSensitiveWord()
	{
		TextAsset textAsset = ResourceManager.Instance.LoadAssetSync<TextAsset>(msPath);
		if (textAsset == null)
		{
			Debug.LogError("Can't Load Sensitive Words Txt!! " + msPath);
			return;
		}
		textAsset.text.Split('|');
		ResourceManager.Instance.UnloadAsset(textAsset);
	}

	private static void ReLoginBySession(System.Action _1)
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(LoginUITask).Name, _1: false);
		if (uITaskBase != null && (uITaskBase.State == TaskState.Running || uITaskBase.State == TaskState.Init))
		{
			Debug.Log("ProjectUGameEntryUITask.ReLoginBySession already at login.");
			return;
		}
		ReloginBySessionUIIntent reloginBySessionUIIntent = new ReloginBySessionUIIntent(typeof(ReloginUITask).Name, _1);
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
