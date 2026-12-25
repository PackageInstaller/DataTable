using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FengShenSelectAssistUITask(string p1) : UITask(p1)
{
	private FengShenSelectAssistUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FengShenSelectAssistUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengshenSelectZhuZhanUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenSelectAssistUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenSelectAssistUIController"),
			m_ctrlName = "FengShenSelectAssistUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		if (FengShenGameUtil.CanOpen())
		{
			UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(FengShenSelectAssistUITask).Name);
			UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2);
		}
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
			m_mainCtrl = m_uiCtrlArray[0] as FengShenSelectAssistUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_selectBtn", OnConfirmBtnClick);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		if ((m_currIntent as UIIntentReturnable).PrevTaskIntent != null)
		{
			ReturnPrevUITask();
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnConfirmBtnClick(UIControllerBase p1)
	{
		int charId = m_mainCtrl.AssistCharId;
		new FengShenSelectAssistNetWork(charId).Send((FengShenSelectAssistNetWork fengShenSelectAssistNetWork) =>
		{
			if (fengShenSelectAssistNetWork.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(fengShenSelectAssistNetWork.Result);
				StartUpdatePipeLine();
			}
			else
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(charId);
				if (configDataCharacterInfo != null)
				{
					TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_FengShenTip9.GetString(), ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey)));
				}
				OnBackButtonClick(null);
				FengShenGameTaskSequenceUtil.StopTask("FengShenSelectAssistUITask", null);
			}
		});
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
