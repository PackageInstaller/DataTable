using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FengShenRoundDayNoticeUITask(string p1) : UITask(p1)
{
	private FengShenRoundDayNoticeUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FengShenRoundDayNoticeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenChangeDayUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenRoundDayNoticeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenRoundDayNoticeUIController"),
			m_ctrlName = "FengShenRoundDayNoticeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action<bool> p2 = null, string p3 = "")
	{
		if (FengShenGameUtil.CanOpen())
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FengShenRoundDayNoticeUITask).Name);
			uIIntentReturnable.SetParam("tag", p3);
			UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p2);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FengShenRoundDayNoticeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmBtn", OnConfirmBtnClick);
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel();
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		bool p = FengShenGameUtil.IsNextDayBattleDay();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				m_mainCtrl.ProgressTween();
			}
		});
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnConfirmBtnClick(UIControllerBase p1)
	{
		new FengShenIntoNextDayNetWork().Send((FengShenIntoNextDayNetWork fengShenIntoNextDayNetWork) =>
		{
			if (fengShenIntoNextDayNetWork.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(fengShenIntoNextDayNetWork.Result);
				OnBackButtonClick(null);
			}
			else
			{
				FengShenGameTaskSequenceUtil.StopTask("FengShenRoundDayNoticeUITask", (m_currIntent as UIIntentReturnable).PrevTaskIntent);
			}
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}
}
