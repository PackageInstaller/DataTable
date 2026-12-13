using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenRoundResultUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, FengShenFinalStatisticsInfo _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FengShenRoundResultUITask).Name);
		uIIntentReturnable.SetParam("info", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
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
			bool flag = classParam?.IsWin ?? false;
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(flag));
			m_mainCtrl.UpdatePanel(classParam);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		if (FengShenGameUtil.CanOpen())
		{
			FengShenGameMainUITask.StartUITask((m_currIntent as UIIntentReturnable).PrevTaskIntent, delegate
			{
				PlayUIProcess(m_mainCtrl.GetCloseUIProcess(), _1: true, delegate
				{
					Pause();
				});
			});
		}
		else
		{
			ReturnPrevUITask();
			PlayUIProcess(m_mainCtrl.GetCloseUIProcess(), _1: true, delegate
			{
				Pause();
			});
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}
}
