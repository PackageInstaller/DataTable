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

	public static void StartUITask(UIIntent _1, int _1, Action<bool> _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SixXuanXuTaskUITask).Name);
		uIIntentReturnable.SetParam("EntryId", _1);
		uIIntentReturnable.SetParam("ActionOnGetReward", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
	}

	public SixXuanXuTaskUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1, _1: true);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1, _1: false);
		return base.OnResume(_1, _1);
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

	private void InitPipeLineCtx(UIIntent _1, bool _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>("EntryId");
			if (_1 || m_entryId != structParam)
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

	private void RefreshMainView(bool _1)
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdateTabView(m_entryConfig);
			m_mainCtrl.UpdateMissionList(m_processingMissions, m_completedMissionList, m_isNeedResetScrollPosition);
			m_isNeedResetScrollPosition = false;
			if (_1)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			}
		}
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

	private void OnTabChanged(SixXuanXuTaskTabType _1)
	{
		if (m_selectedTabType != _1)
		{
			m_selectedTabType = _1;
			m_isNeedResetScrollPosition = true;
			RefreshCurrentMissionList();
			RefreshMainView(_1: false);
		}
	}

	private void OnGetRewardButtonClick(int _1)
	{
		CommonActivityAchievementUITask.GetMissionReward(_1, (bool flag) =>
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
