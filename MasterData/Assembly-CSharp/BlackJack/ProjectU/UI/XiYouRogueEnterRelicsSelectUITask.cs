using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueEnterRelicsSelectUITask(string _1) : UITask(typeof(XiYouRogueEnterRelicsSelectUITask).Name)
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

	public static XiYouRogueEnterRelicsSelectUITask StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouRogueEnterRelicsSelectUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as XiYouRogueEnterRelicsSelectUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnHintButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Xiyou);
	}

	private void OnStartButtonClick(UIControllerBase _1)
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
					XiYouRogueUITask.StartUITask(returnIntent.PrevTaskIntent, _1: true, () =>
					{
						UIUtility.UITaskLoadAllResCompleted(typeof(XiYouRogueUITask));
					});
				});
			}
		};
		xiyouStartGameReqNetwork.Start();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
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
