using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenRoundResultUITask(string p1) : UITask(p1)
{
	private FengShenRoundResultUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FengShenRoundResultUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/FengShenPrefab_ABS/FengShenRaidResultUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenRoundResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenRoundResultUIController"),
			m_ctrlName = "FengShenRoundResultUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, FengShenFinalStatisticsInfo p2, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FengShenRoundResultUITask).Name);
		uIIntentReturnable.SetParam("info", p2);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3);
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
			m_mainCtrl = m_uiCtrlArray[0] as FengShenRoundResultUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			FengShenFinalStatisticsInfo classParam = (m_currIntent as UIIntentCustom).GetClassParam<FengShenFinalStatisticsInfo>("info");
			bool p = classParam?.IsWin ?? false;
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(p));
			m_mainCtrl.UpdatePanel(classParam);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			FengShenGameMainUITask.StartUITask((m_currIntent as UIIntentReturnable).PrevTaskIntent, (bool flag) =>
			{
				PlayUIProcess(m_mainCtrl.GetCloseUIProcess(), p2: true, (UIProcess uIProcess, bool flag2) =>
				{
					Pause();
				});
			});
		}
		else
		{
			ReturnPrevUITask();
			PlayUIProcess(m_mainCtrl.GetCloseUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
			{
				Pause();
			});
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}
}
