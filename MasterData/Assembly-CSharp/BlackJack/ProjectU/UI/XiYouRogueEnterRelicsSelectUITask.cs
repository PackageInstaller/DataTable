using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueEnterRelicsSelectUITask(string p1) : UITask(typeof(XiYouRogueEnterRelicsSelectUITask).Name)
{
	private XiYouRogueEnterRelicsSelectUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouRogueEnterRelicsSelectUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouChooseSpiritualMasterUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueEnterRelicsSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueEnterRelicsSelectUIController"),
			m_ctrlName = "XiYouRogueEnterRelicsSelectUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XiYouRogueEnterRelicsSelectUITask StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(XiYouRogueEnterRelicsSelectUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as XiYouRogueEnterRelicsSelectUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XiYouRogueEnterRelicsSelectUIController;
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_hintBtn", OnHintButtonClick);
			m_mainCtrl.SetButtonClickListener("m_startBtn", OnStartButtonClick);
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.UpdatePanelInfo(flag);
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnHintButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Xiyou);
	}

	private void OnStartButtonClick(UIControllerBase p1)
	{
		if (m_mainCtrl.SelectRefinerId <= 0 || m_mainCtrl.SelectRelicId <= 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XiYouRogueStartErrorTip1);
			return;
		}
		XiyouStartGameReqNetwork xiyouStartGameReqNetwork = new XiyouStartGameReqNetwork(XiYouRogueEnterUIUtil.GameId, m_mainCtrl.SelectRefinerId, m_mainCtrl.SelectRelicId, XiYouRogueEnterUIUtil.GetLocalGameDifficult());
		xiyouStartGameReqNetwork.EventOnStop += (Task task) =>
		{
			XiyouStartGameReqNetwork xiyouStartGameReqNetwork2 = task as XiyouStartGameReqNetwork;
			if (xiyouStartGameReqNetwork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(xiyouStartGameReqNetwork2.Result);
			}
			else
			{
				UIIntentReturnable returnIntent = (m_currIntent as UIIntentReturnable).PrevTaskIntent as UIIntentReturnable;
				CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
				{
					UIManager.Instance.StopUITask(typeof(XiYouRogueEnterUITask).Name);
					Stop();
					XiYouRogueUITask.StartUITask(returnIntent.PrevTaskIntent, p2: true, () =>
					{
						UIUtility.UITaskLoadAllResCompleted(typeof(XiYouRogueUITask));
					});
				});
			}
		};
		xiyouStartGameReqNetwork.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}
}
