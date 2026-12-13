using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;
using UnityEngine.Networking;

namespace BlackJack.ProjectU.UI;

public class ReloginUITask(string _1) : ReloginBySessionUITaskBase(_1)
{
	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ReloginUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/LoginUI/Prefab/ReloginUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ReloginUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ReloginUIController"),
			m_ctrlName = "ReloginUIController"
		}
	};

	private ReloginUIController m_reloginUIController;

	private bool m_isAutoRelogin;

	private static Action s_prevReloginSuccessCallBack;

	private static bool s_isEnable = true;

	private LoginUIServerInfo m_reloginUIServerInfo = new LoginUIServerInfo();

	private float m_retryDeltTime;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool Enable
	{
		get
		{
			return s_isEnable;
		}
		set
		{
			s_isEnable = value;
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		bool result = base.OnStart(_1, _1);
		if (!Enable)
		{
			Stop();
			return result;
		}
		if (_1 is ReloginBySessionUIIntent reloginBySessionUIIntent)
		{
			if (reloginBySessionUIIntent.m_onReloginSuccessCallBack != null)
			{
				if (reloginBySessionUIIntent.m_onReloginSuccessCallBack == s_prevReloginSuccessCallBack)
				{
					m_isAutoRelogin = false;
				}
			}
			else
			{
				m_isAutoRelogin = false;
			}
			s_prevReloginSuccessCallBack = reloginBySessionUIIntent.m_onReloginSuccessCallBack;
		}
		if (IsPVEBattle())
		{
			SetCurrentMode("TryToReconnectAutomatically");
			m_isAutoRelogin = true;
		}
		return result;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_reloginUIController == null)
		{
			if (m_uiCtrlArray.Length != 0)
			{
				m_reloginUIController = m_uiCtrlArray[0] as ReloginUIController;
			}
			if (m_reloginUIController != null)
			{
				m_reloginUIController.SetButtonClickListener("m_retryLoginButton", OnRetryLoginButtonClicked);
				m_reloginUIController.SetButtonClickListener("m_returnToLoginButton", OnReturnToLoginConfirmButtonClicked);
			}
			else
			{
				Debug.LogError("ReloginUIController is null");
			}
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_retryDeltTime > 0f)
		{
			m_retryDeltTime -= Time.deltaTime;
			m_retryDeltTime = ((m_retryDeltTime > 0f) ? m_retryDeltTime : 0f);
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 201);
	}

	protected override void UpdateView()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(LoginUITask).Name) != null)
		{
			SetCurrentMode("WaitReturnToLoginConfirm");
		}
		UIManager.Instance.GlobalUIInputClearForReLogin();
		switch (m_currMode)
		{
		case "WaitForReloginConfirm":
			if (m_isAutoRelogin)
			{
				m_isAutoRelogin = false;
				m_reloginUIController.ShowWaitForReloginProcessing();
				StartRelogin();
			}
			else
			{
				m_reloginUIController.ShowWaitForReloginConfirm();
				EnableUIInput(_1: true);
			}
			break;
		case "WaitForReloginProcessing":
			m_reloginUIController.ShowWaitForReloginProcessing();
			break;
		case "WaitReturnToLoginConfirm":
			m_reloginUIController.ShowWaitReturnToLoginConfirm();
			EnableUIInput(_1: true);
			break;
		case "TryToReconnectAutomatically":
			m_isAutoRelogin = false;
			m_reloginUIController.ShowWaitForReloginProcessing();
			StartRelogin();
			break;
		}
	}

	protected override void ShowErrorMsg(string _1)
	{
		Debug.LogError("ReloginUITask.ShowErrorMsg " + _1);
	}

	protected override void StartRelogin()
	{
		CheckServerMaitainState();
		base.StartRelogin();
	}

	private void CheckServerMaitainState()
	{
		string serverListUrlKey = Singleton<ServerSettingManager>.Instance.ServerListUrlKey;
		HttpRequest httpRequest = MonoSingleton<HttpManager>.Instance._0024Mob(Singleton<ServerSettingManager>.Instance.GetServerSettingInfoValue(serverListUrlKey), 5, _1: true);
		if (httpRequest != null)
		{
			MonoSingleton<HttpManager>.Instance._0024Nob(httpRequest, OnDownloadServerListSuccess);
		}
	}

	private void OnDownloadServerListSuccess(UnityWebRequest _1)
	{
		m_reloginUIServerInfo = new LoginUIServerInfo();
		m_reloginUIServerInfo.ParseServerList(_1.downloadHandler.text);
		ProjectUPlayerContext projectUPlayerContext = ((ProjectUGameManager)GameManager.Instance).PlayerContext as ProjectUPlayerContext;
		LoginUIServerInfo.ServerInfo serverInfo = m_reloginUIServerInfo.GetServerInfo(projectUPlayerContext.AreaId, projectUPlayerContext.ServerId);
		if (serverInfo != null && serverInfo.GetState() == LoginUIServerInfo.ServerInfo.State.Maintain)
		{
			CommonUtility.ShowErrorCodeMessageBox(-23, null);
		}
	}

	protected override void OnRetryLoginButtonClicked(UIControllerBase _1)
	{
		if (!(m_retryDeltTime > 0f))
		{
			m_retryDeltTime = 3f;
			base.OnRetryLoginButtonClicked(_1);
		}
	}

	protected override void OnReturnToLoginConfirmButtonClicked(UIControllerBase _1)
	{
		s_prevReloginSuccessCallBack = null;
		if (WorldMapTask.Instance() != null)
		{
			WorldMapTask.StopTask();
		}
		TaskManager.Instance.StopTaskWithTaskName(typeof(CaveRaidSceneTask).Name);
		TaskManager.Instance.StopTaskWithTaskName(typeof(TeamCampSceneTask).Name);
		CampMapTask.StopTask();
		TeamCampSceneTask.StopTask();
		CaveRaidSceneTask.StopTask();
		XuanYuanSwordMainSceneTask.StopTask();
		Singleton<BattleManager>.DestroyInstance();
		XianJianMapTask.StopTask();
		BaoQingTianMapTask.StopTask();
		ActivityCampMapTask.StopTask();
		WorldMapStrangeMapTask.StopTask();
		CommonUITask.CleanCacheSwitchUser();
		base.OnReturnToLoginConfirmButtonClicked(_1);
	}

	protected override void OnPlayerInfoInitEnd()
	{
		base.OnPlayerInfoInitEnd();
		Singleton<EventManager>.Instance._0024RNb(EventID.Reconnect_OnPlayerInfoInitEnd);
	}

	protected override bool OnLoginBySessionTokenAck(int _1)
	{
		if (_1 == 0)
		{
			HeartBeatTask heartBeatTask = TaskManager.Instance.FindTaskByName<HeartBeatTask>("HeartBeatTask");
			if (heartBeatTask == null)
			{
				heartBeatTask = new HeartBeatTask();
				heartBeatTask.Start();
			}
			heartBeatTask._0024Fob();
		}
		return base.OnLoginBySessionTokenAck(_1);
	}

	private bool IsPVEBattle()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (Singleton<ProjectUGameStateMachine>.Instance._0024dOb() == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			return !projectUPlayerContext.CurBattleIsOnline();
		}
		return false;
	}
}
