using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuTaskUITask : UITask
{
	public const string ParamKey_EntryId = "EntryId";

	public const string ParamKey_ActionOnGetReward = "ActionOnGetReward";

	private SixXuanXuTaskUIController m_mainCtrl;

	private ConfigDataSixXuanXuEntryInfo m_entryConfig;

	private int m_entryId;

	private Action m_actionOnGetReward;

	private bool m_isNeedResetScrollPosition = true;

	private SixXuanXuTaskTabType m_selectedTabType;

	private List<int> m_limitedMissionIds = new List<int>();

	private List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<ConfigDataMissionInfo> m_completedMissionList = new List<ConfigDataMissionInfo>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SixXuanXuTaskUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoXuanXuRewardUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SixXuanXuTaskUILayer",
			m_attachPath = "./",
			m_ctrlName = "SixXuanXuTaskUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SixXuanXuTaskUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, int p2, Action<bool> p3 = null, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SixXuanXuTaskUITask).Name);
		uIIntentReturnable.SetParam("EntryId", p2);
		uIIntentReturnable.SetParam("ActionOnGetReward", p4);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3);
	}

	public SixXuanXuTaskUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1, p2: true);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1, p2: false);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SixXuanXuTaskUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.EventOnTabChanged += OnTabChanged;
			m_mainCtrl.EventOnGetRewardButtonClick += OnGetRewardButtonClick;
		}
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.EventOnTabChanged -= OnTabChanged;
			m_mainCtrl.EventOnGetRewardButtonClick -= OnGetRewardButtonClick;
		}
		m_actionOnGetReward = null;
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		RefreshData();
	}

	protected override void UpdateView()
	{
		RefreshMainView(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
	}

	private void InitPipeLineCtx(UIIntent p1, bool p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>("EntryId");
			if (p2 || m_entryId != structParam)
			{
				m_selectedTabType = SixXuanXuTaskTabType.Limited;
				m_isNeedResetScrollPosition = true;
			}
			m_entryId = structParam;
			m_actionOnGetReward = uIIntentCustom.GetClassParam<Action>("ActionOnGetReward");
		}
	}

	private void RefreshData()
	{
		m_entryConfig = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(m_entryId);
		m_limitedMissionIds = SixXuanXuUtil.GetLimitedMissionIds(m_entryConfig);
		RefreshCurrentMissionList();
	}

	private void RefreshCurrentMissionList()
	{
		CommonActivityAchievementUITask.GetMissionList(m_limitedMissionIds, ref m_processingMissions, ref m_completedMissionList);
	}

	private void RefreshMainView(bool p1)
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdateTabView(m_entryConfig);
			m_mainCtrl.UpdateMissionList(m_processingMissions, m_completedMissionList, m_isNeedResetScrollPosition);
			m_isNeedResetScrollPosition = false;
			if (p1)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			}
		}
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

	private void OnTabChanged(SixXuanXuTaskTabType p1)
	{
		if (m_selectedTabType != p1)
		{
			m_selectedTabType = p1;
			m_isNeedResetScrollPosition = true;
			RefreshCurrentMissionList();
			RefreshMainView(p1: false);
		}
	}

	private void OnGetRewardButtonClick(int p1)
	{
		CommonActivityAchievementUITask.GetMissionReward(p1, (bool flag) =>
		{
			if (flag)
			{
				m_isNeedResetScrollPosition = false;
				StartUpdatePipeLine();
				if (m_actionOnGetReward != null)
				{
					m_actionOnGetReward();
				}
			}
		});
	}
}
