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

	public static SixXuanXuPeriodListUITask StartUITask(UIIntent _1 = null, Action<bool> _1 = null)
	{
		UIIntent uIIntent = ((_1 == null) ? new UIIntent(typeof(SixXuanXuPeriodListUITask).Name) : new UIIntentReturnable(_1, typeof(SixXuanXuPeriodListUITask).Name));
		return UIManager.Instance.StartUITask(uIIntent, _1: true, _1: false, null, _1) as SixXuanXuPeriodListUITask;
	}

	public SixXuanXuPeriodListUITask(string _1)
		: base(_1)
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
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			}
		}
	}

	private void OnEntryClick(ConfigDataSixXuanXuEntryInfo _1)
	{
		if (!SixXuanXuUtil.IsEntryOpen(_1))
		{
			return;
		}
		SixXuanXuMainUITask.StartUITask(m_currIntent, _1.ID, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnHelpButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SixXuanXu);
	}

	private void OnLeaderBoardClick(UIControllerBase _1)
	{
		SixXuanXuRankUITask.StartUITask(m_currIntent, 710001);
	}

	private void OnTaskClick(UIControllerBase _1)
	{
		SixXuanXuTaskUITask.StartUITask(m_currIntent, 710001);
	}

	private void OnSmallLevelClick(UIControllerBase _1)
	{
		SixXuanXuLevelDetailUITask.StartUITask(m_currIntent, 710001, 7100101);
	}

	private void OnBigLevelClick(UIControllerBase _1)
	{
		SixXuanXuLevelDetailUITask.StartUITask(m_currIntent, 710001, 7100103);
	}

	private void OnChallengeLevelClick(UIControllerBase _1)
	{
		SixXuanXuLevelDetailUITask.StartUITask(m_currIntent, 710001, 7101101);
	}
}
