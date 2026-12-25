using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BotGameBotUITask(string p1) : UITask(typeof(BotGameBotUITask).Name)
{
	private static string ParamKey_UserSummary = "UserSummary";

	private int m_maxCount;

	private int m_curCount;

	private UserSummary m_userSummary;

	private BotGameBotUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameBotUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuEntryUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameBotUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameBotUIController"),
			m_ctrlName = "BotGameBotUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BotGameBotUITask StartUITask(UserSummary p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BotGameBotUITask).Name);
		uIIntentCustom.SetParam(ParamKey_UserSummary, p1);
		BotGameBotUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as BotGameBotUITask;
		if (obj == null)
		{
			Debug.LogError("start BotGameBotUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_preButton", null);
			m_mainCtrl.SetButtonClickListener("m_nextButton", null);
			m_mainCtrl.SetButtonClickListener("m_botButton", null);
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BotGameBotUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_preButton", OnPreButtonClick);
			m_mainCtrl.SetButtonClickListener("m_nextButton", OnNextButtonClick);
			m_mainCtrl.SetButtonClickListener("m_botButton", OnBotButtonClick);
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
			Dictionary<string, int> myBotUserInfos = BotGameUtility.GetMyBotUserInfos();
			int value = 0;
			if (!myBotUserInfos.TryGetValue(m_userSummary.UserId, out value))
			{
				value = 0;
			}
			m_maxCount = BotGameUtility.GetLeftBotPointCount() + value;
			m_curCount = ((m_maxCount >= 1) ? value : 0);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_userSummary);
		}
		m_mainCtrl.UpdatePanel(m_curCount, m_maxCount);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameBotUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnPreButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameBotUITask.OnPreButtonClick");
		if (m_curCount > 0)
		{
			m_curCount--;
			StartUpdatePipeLine();
		}
	}

	private void OnNextButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameBotUITask.OnNextButtonClick");
		if (m_curCount < m_maxCount)
		{
			m_curCount++;
			StartUpdatePipeLine();
		}
	}

	private void OnBotButtonClick(UIControllerBase p1)
	{
		Debug.Log("BotGameBotUITask.OnBotButtonClick");
		BotGameBotNetTask botGameBotNetTask = new BotGameBotNetTask(m_userSummary.UserId, m_curCount);
		botGameBotNetTask.EventOnStop += (Task task) =>
		{
			OnBackButtonClick(null);
		};
		botGameBotNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_userSummary = uIIntentCustom.GetClassParam<UserSummary>(ParamKey_UserSummary);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
