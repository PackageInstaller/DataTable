using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PlayerPushSettingUITask(string p1) : UITask(typeof(PlayerPushSettingUITask).Name)
{
	private PlayerPushSettingUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PlayerPushSettingUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/PushJurisdictionPanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PlayerPushSettingUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerPushSettingUIController"),
			m_ctrlName = "PlayerPushSettingUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool IsShowPushBtn()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return false;
		}
		if (Application.platform != RuntimePlatform.Android && Application.platform != RuntimePlatform.IPhonePlayer)
		{
			return Application.platform.ToString().Contains("OpenHarmony");
		}
		return true;
	}

	public static PlayerPushSettingUITask StartTask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(PlayerPushSettingUITask).Name);
		if (!(UIManager.Instance.StartUITask(p) is PlayerPushSettingUITask result))
		{
			Debug.LogError("start PlayerPushSettingUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PlayerPushSettingUITask).Name, p2: false) is PlayerPushSettingUITask playerPushSettingUITask)
		{
			playerPushSettingUITask.Stop();
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnApplicationResumeNtf -= OnApplicationResumeNtf;
		}
		base.OnStop();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PlayerPushSettingUIController;
		m_mainCtrl.SetButtonClickListener("m_bgCloseBtn", CloseBtnCb);
		m_mainCtrl.SetButtonClickListener("m_closeBtn", CloseBtnCb);
		m_mainCtrl.SetButtonClickListener("m_okBtn", CloseBtnCb);
		m_mainCtrl.SetButtonClickListener("m_pushBtn", PushBtnCb);
		m_mainCtrl.SetButtonClickListener("m_rewardBtn", GetRewardBtnCb);
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnApplicationResumeNtf += OnApplicationResumeNtf;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mainCtrl.m_stateCtrl.SetToUIStateExtra("Show");
		}
		m_mainCtrl.UpdateView(PlayerPushSettingUIUtil.HaveOpenPushFlag(), PlayerPushSettingUIUtil.HaveGotReward());
	}

	private void CloseBtnCb(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			PlayerSettingUITask.StartTask(PlayerSettingUIController.SettingPanelType.Push);
		});
	}

	private void PushBtnCb(UIControllerBase p1)
	{
		Debug.Log("PlayerPushSettingUITask openAppSetting");
		PDSDK.Instance.openAppSetting();
	}

	private void GetRewardBtnCb(UIControllerBase p1)
	{
		GetPushRewardNetWork getPushRewardNetWork = new GetPushRewardNetWork();
		getPushRewardNetWork.EventOnStop += (Task task) =>
		{
			if (task is GetPushRewardNetWork getPushRewardNetWork2)
			{
				if (getPushRewardNetWork2.Result == 0)
				{
					ShowRewardUITask.StartUITask(getPushRewardNetWork2.m_rewards);
					CloseBtnCb(null);
				}
				else
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(getPushRewardNetWork2.Result);
				}
			}
		};
		getPushRewardNetWork.Start();
	}

	private void OnApplicationResumeNtf()
	{
		StartUpdatePipeLine();
	}
}
