using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTreeUITask(string p1) : UITask(typeof(FlopGameTalentTreeUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameTalentTreeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsSkillTreePrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameTalentTreeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameTalentTreeUICtrl"),
			m_ctrlName = "FlopGameTalentTreeUICtrl"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameTalentTreeUILayer",
			m_attachPath = "./Root/StarDetaillPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameTalentTreeDetailUICtrl"),
			m_ctrlName = "FlopGameTalentTreeDetailUICtrl"
		}
	};

	public FlopGameTalentTreeUICtrl m_uiCtrl;

	public FlopGameTalentTreeDetailUICtrl m_detailUICtrl;

	public ConfigDataTearlessGateFacultyInfo m_selectedFacultyCfg;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartUITask(UIIntent p1, Action p2 = null)
	{
		string name = typeof(FlopGameTalentTreeUITask).Name;
		UIIntentReturnable p3 = new UIIntentReturnable(p1, name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is FlopGameTalentTreeUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[FlopGameTalentTreeUITask] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameTalentTreeUITask] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[FlopGameTalentTreeUITask] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[FlopGameTalentTreeUITask] {p1}");
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData(p1, p2: true);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitData(p1, p2: false);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (KeyValuePair<int, ConfigDataTearlessGateFacultyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFacultyInfo())
		{
			CollectSprite(m_assets, item.Value.Icon);
		}
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as FlopGameTalentTreeUICtrl;
		m_uiCtrl.SetButtonClickListener("m_btnBack", OnCloseBtnClick);
		m_uiCtrl.SetButtonClickListener("m_btnExplain", OnExplainBtnClick);
		m_uiCtrl.EventOnNodeViewClick += OnNodeViewClickEvent;
		m_detailUICtrl = m_uiCtrlArray[1] as FlopGameTalentTreeDetailUICtrl;
		m_detailUICtrl.SetButtonClickListener("m_btnBg", OnDetailUICloseBtnClick);
		m_detailUICtrl.SetButtonClickListener("m_btnStudy", OnStudyBtnClick);
		m_playerContext.GamePlayer._0024mPd(OnEventGetBagItem, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024mPd(OnEventGetBagItem, ItemType.ItemType_Currency, 0);
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.EventOnNodeViewClick -= OnNodeViewClickEvent;
		}
		m_playerContext.GamePlayer._0024MPd(OnEventGetBagItem, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024MPd(OnEventGetBagItem, ItemType.ItemType_Currency, 0);
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true));
		}
		RefreshViews();
	}

	public void OnCloseBtnClick(UIControllerBase p1)
	{
		Quit();
	}

	public void OnExplainBtnClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TearlessGateTalentTree);
	}

	public void OnEventGetBagItem(BagItem p1)
	{
		RefreshViews();
		if ((bool)m_detailUICtrl && m_detailUICtrl.gameObject.activeSelf)
		{
			m_detailUICtrl.Refresh(m_detailUICtrl.FacultyCfg);
		}
	}

	public void OnNodeViewClickEvent(FlopGameTalentTreeNodeView p1)
	{
		OpenDetailPanel(p1.FacultyCfg);
	}

	public void OnDetailUICloseBtnClick(UIControllerBase p1)
	{
		CloseDetailPanel();
	}

	public void OnStudyBtnClick(UIControllerBase p1)
	{
		if (m_selectedFacultyCfg != null)
		{
			int iD = m_selectedFacultyCfg.ID;
			bool flag = m_playerContext.GamePlayer._0024leD(iD, out var p2);
			Log($"Click study FacultyId {iD}, canStudy code {p2}");
			if (!flag)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
				return;
			}
			TearlessGateFacultyStudyNetTask tearlessGateFacultyStudyNetTask = new TearlessGateFacultyStudyNetTask(iD);
			tearlessGateFacultyStudyNetTask.EventOnStop += OnFacultyStudyNetTaskStopEvent;
			tearlessGateFacultyStudyNetTask.Start();
		}
	}

	public void OnFacultyStudyNetTaskStopEvent(Task p1)
	{
		if (p1 is TearlessGateFacultyStudyNetTask { IsNetworkError: false, Result: var result } tearlessGateFacultyStudyNetTask)
		{
			if (result == 0)
			{
				int facultyId = tearlessGateFacultyStudyNetTask.FacultyId;
				RefreshViews();
				FlopGameTalentTreeNodeView flopGameTalentTreeNodeView = m_uiCtrl.FindNodeViewById(facultyId);
				if ((bool)flopGameTalentTreeNodeView)
				{
					flopGameTalentTreeNodeView.PlayActiveEffect();
				}
				if ((bool)m_detailUICtrl && m_detailUICtrl.gameObject.activeSelf)
				{
					m_detailUICtrl.Refresh(m_detailUICtrl.FacultyCfg);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(result);
			}
		}
		else
		{
			Log("TearlessGateFacultyStudyNetTask IsNetworkError!");
		}
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
		Log("OnReconnect");
		m_playerContext.GamePlayer._0024MPd(OnEventGetBagItem, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024mPd(OnEventGetBagItem, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024MPd(OnEventGetBagItem, ItemType.ItemType_Currency, 0);
		m_playerContext.GamePlayer._0024mPd(OnEventGetBagItem, ItemType.ItemType_Currency, 0);
	}

	public void InitData(UIIntent p1, bool p2)
	{
		m_selectedFacultyCfg = null;
	}

	public void Quit()
	{
		UIProcess p = m_uiCtrl.CreateUIProcess(p1: false);
		PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void OpenDetailPanel(ConfigDataTearlessGateFacultyInfo p1, bool p2 = true)
	{
		m_selectedFacultyCfg = p1;
		RefreshNodeViews();
		m_detailUICtrl.SetActive(p1: true, p2);
		m_detailUICtrl.Refresh(p1);
	}

	public void CloseDetailPanel(bool p1 = true)
	{
		m_selectedFacultyCfg = null;
		RefreshNodeViews();
		m_detailUICtrl.SetActive(p1: false, p1);
	}

	public void RefreshViews()
	{
		RefreshCurrency();
		RefreshLevelInfos();
		RefreshNodeViews();
	}

	public void RefreshCurrency()
	{
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.RefreshCurrency();
		}
	}

	public void RefreshLevelInfos()
	{
		if ((bool)m_uiCtrl)
		{
			int p = m_playerContext.GamePlayer._0024kde();
			m_uiCtrl.RefreshLevelLine(p);
			m_uiCtrl.SetLevelText(p.ToString());
		}
	}

	public void RefreshNodeViews()
	{
		if (!m_uiCtrl)
		{
			return;
		}
		foreach (FlopGameTalentTreeNodeView nodeViews in m_uiCtrl.m_nodeViewsList)
		{
			nodeViews.Refresh(m_selectedFacultyCfg != null && m_selectedFacultyCfg.ID == nodeViews.FacultyId);
		}
	}

	private void HandleUIAudio()
	{
	}
}
