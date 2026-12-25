using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class JianghuCollectLimitInfoTipUITask(string p1) : UITask(typeof(JianghuCollectLimitInfoTipUITask).Name)
{
	private JianghuCollectLimitInfoTipUIController m_mainCtrl;

	private CliqueChallengeCollectLimitOpenInfo m_openInfo;

	private float m_tickCounter;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JianghuCollectLimitInfoTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/ShenYunUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JianghuCollectLimitInfoTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JianghuCollectLimitInfoTipUIController"),
			m_ctrlName = "JianghuCollectLimitInfoTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static JianghuCollectLimitInfoTipUITask StartUITask()
	{
		if (JianghuPracticeUtil.GetLimitOpenInfo() == null)
		{
			return null;
		}
		UIIntent p = new UIIntent(typeof(JianghuCollectLimitInfoTipUITask).Name);
		JianghuCollectLimitInfoTipUITask obj = UIManager.Instance.StartUITask(p) as JianghuCollectLimitInfoTipUITask;
		if (obj == null)
		{
			Debug.LogError("start JianghuCollectLimitInfoTipUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JianghuCollectLimitInfoTipUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_openInfo = JianghuPracticeUtil.GetLimitOpenInfo();
		}
		m_tickCounter = 1f;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_openInfo);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (State == TaskState.Running && !m_currPipeLineCtx.m_isRuning && m_mainCtrl != null)
		{
			m_tickCounter -= Time.unscaledDeltaTime;
			if (m_tickCounter < 0f)
			{
				m_mainCtrl.UpdatePanel(m_openInfo);
				m_tickCounter = 1f;
			}
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("JianghuCollectLimitInfoTipUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
