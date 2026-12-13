using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FengShenRoundDayNoticeUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, Action<bool> _1 = null, string _1 = "")
	{
		if (FengShenGameUtil.CanOpen())
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FengShenRoundDayNoticeUITask).Name);
			uIIntentReturnable.SetParam("tag", _1);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
		bool flag = FengShenGameUtil.IsNextDayBattleDay();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(flag), _1: true, (UIProcess uIProcess, bool flag2) =>
		{
			if (flag2)
			{
				m_mainCtrl.ProgressTween();
			}
		});
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnConfirmBtnClick(UIControllerBase _1)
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}
}
