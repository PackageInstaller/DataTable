using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuPeriodListUITask : UITask
{
	private SixXuanXuPeriodListUIController m_mainCtrl;

	private IEnumerable<ConfigDataSixXuanXuEntryInfo> m_entryConfigs = new List<ConfigDataSixXuanXuEntryInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SixXuanXuPeriodListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanXuUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SixXuanXuPeriodListUILayer",
			m_attachPath = "./",
			m_ctrlName = "SixXuanXuPeriodListUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SixXuanXuPeriodListUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SixXuanXuPeriodListUITask StartUITask(UIIntent p1 = null, Action<bool> p2 = null)
	{
		UIIntent p3 = ((p1 == null) ? new UIIntent(typeof(SixXuanXuPeriodListUITask).Name) : new UIIntentReturnable(p1, typeof(SixXuanXuPeriodListUITask).Name));
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as SixXuanXuPeriodListUITask;
	}

	public SixXuanXuPeriodListUITask(string p1)
		: base(p1)
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SixXuanXuPeriodListUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEntryClick += OnEntryClick;
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_helpButton", OnHelpButtonClick);
			m_mainCtrl.SetButtonClickListener("m_leaderBoardBtn", OnLeaderBoardClick);
			m_mainCtrl.SetButtonClickListener("m_taskBtn", OnTaskClick);
			m_mainCtrl.SetButtonClickListener("m_smallLevelBtn", OnSmallLevelClick);
			m_mainCtrl.SetButtonClickListener("m_bigLevelBtn", OnBigLevelClick);
			m_mainCtrl.SetButtonClickListener("m_challengeLevelBtn", OnChallengeLevelClick);
		}
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEntryClick -= OnEntryClick;
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_helpButton", null);
		}
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_entryConfigs = SixXuanXuUtil.GetEntryConfigs();
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdateEntryList(m_entryConfigs);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			}
		}
	}

	private void OnEntryClick(ConfigDataSixXuanXuEntryInfo p1)
	{
		if (!SixXuanXuUtil.IsEntryOpen(p1))
		{
			return;
		}
		SixXuanXuMainUITask.StartUITask(m_currIntent, p1.ID, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		}, p4: true);
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnHelpButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SixXuanXu);
	}

	private void OnLeaderBoardClick(UIControllerBase p1)
	{
		SixXuanXuRankUITask.StartUITask(m_currIntent, 710001);
	}

	private void OnTaskClick(UIControllerBase p1)
	{
		SixXuanXuTaskUITask.StartUITask(m_currIntent, 710001);
	}

	private void OnSmallLevelClick(UIControllerBase p1)
	{
		SixXuanXuLevelDetailUITask.StartUITask(m_currIntent, 710001, 7100101);
	}

	private void OnBigLevelClick(UIControllerBase p1)
	{
		SixXuanXuLevelDetailUITask.StartUITask(m_currIntent, 710001, 7100103);
	}

	private void OnChallengeLevelClick(UIControllerBase p1)
	{
		SixXuanXuLevelDetailUITask.StartUITask(m_currIntent, 710001, 7101101);
	}
}
