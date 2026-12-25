using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameRecruitActorSuccessUITask(string p1) : UITask(typeof(SimulationGameRecruitActorSuccessUITask).Name)
{
	private SimulationGameRecruitActorSuccessUIController m_mainCtrl;

	private int m_actorId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SimulationGameRecruitActorSuccessUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoOB68Prefab_ABS/SanGuoGameGetOB68UIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SimulationGameRecruitActorSuccessUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SimulationGameRecruitActorSuccessUIController"),
			m_ctrlName = "SimulationGameRecruitActorSuccessUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SimulationGameRecruitActorSuccessUITask StartUITask(UIIntent p1, int p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "SimulationGameRecruitActorSuccessUITask");
		uIIntentReturnable.SetParam("ActorId", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is SimulationGameRecruitActorSuccessUITask result))
		{
			Debug.LogError("start SimulationGameRecruitActorSuccessUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as SimulationGameRecruitActorSuccessUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseBtnCb);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				m_mainCtrl.PlaySound();
			});
			LoadActorData();
		}
		m_mainCtrl.UpdateActorInfo(m_actorId);
	}

	protected override void PostUpdateView()
	{
	}

	protected override void OnReconnectInitEnd()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnCloseCb()
	{
		ReturnPrevUITask();
		AudioPlayUtility.StopAudio(AudioType.NpcSpeech);
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
		});
	}

	private void OnCloseBtnCb(UIControllerBase p1)
	{
		OnCloseCb();
	}

	private void LoadActorData()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			m_actorId = uIIntentCustom.GetStructParam<int>("ActorId");
		}
	}
}
