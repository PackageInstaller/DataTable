using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTreeUITask(string _1) : UITask(typeof(FlopGameTalentTreeUITask).Name)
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

	public static bool StartUITask(UIIntent _1, Action _1 = null)
	{
		string name = typeof(FlopGameTalentTreeUITask).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is FlopGameTalentTreeUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[FlopGameTalentTreeUITask] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameTalentTreeUITask] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[FlopGameTalentTreeUITask] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[FlopGameTalentTreeUITask] {_1}");
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1, _1: true);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitData(_1, _1: false);
		HandleUIAudio();
		return base.OnResume(_1, _1);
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
		m_playerContext.GamePlayer._0024hkd(OnEventGetBagItem, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024hkd(OnEventGetBagItem, ItemType.ItemType_Currency, 0);
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.EventOnNodeViewClick -= OnNodeViewClickEvent;
		}
		m_playerContext.GamePlayer._0024Hkd(OnEventGetBagItem, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024Hkd(OnEventGetBagItem, ItemType.ItemType_Currency, 0);
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
		}
		RefreshViews();
	}

	public void OnCloseBtnClick(UIControllerBase _1)
	{
		Quit();
	}

	public void OnExplainBtnClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_TearlessGateTalentTree);
	}

	public void OnEventGetBagItem(BagItem _1)
	{
		RefreshViews();
		if ((bool)m_detailUICtrl && m_detailUICtrl.gameObject.activeSelf)
		{
			m_detailUICtrl.Refresh(m_detailUICtrl.FacultyCfg);
		}
	}

	public void OnNodeViewClickEvent(FlopGameTalentTreeNodeView _1)
	{
		OpenDetailPanel(_1.FacultyCfg);
	}

	public void OnDetailUICloseBtnClick(UIControllerBase _1)
	{
		CloseDetailPanel();
	}

	public void OnStudyBtnClick(UIControllerBase _1)
	{
		if (m_selectedFacultyCfg != null)
		{
			int iD = m_selectedFacultyCfg.ID;
			bool flag = m_playerContext.GamePlayer._0024zyd(iD, out var _2);
			Log($"Click study FacultyId {iD}, canStudy code {_2}");
			if (!flag)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
				return;
			}
			TearlessGateFacultyStudyNetTask tearlessGateFacultyStudyNetTask = new TearlessGateFacultyStudyNetTask(iD);
			tearlessGateFacultyStudyNetTask.EventOnStop += OnFacultyStudyNetTaskStopEvent;
			tearlessGateFacultyStudyNetTask.Start();
		}
	}

	public void OnFacultyStudyNetTaskStopEvent(Task _1)
	{
		if (_1 is TearlessGateFacultyStudyNetTask { IsNetworkError: false, Result: var result } tearlessGateFacultyStudyNetTask)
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
		m_playerContext.GamePlayer._0024Hkd(OnEventGetBagItem, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024hkd(OnEventGetBagItem, ItemType.ItemType_Item, 0);
		m_playerContext.GamePlayer._0024Hkd(OnEventGetBagItem, ItemType.ItemType_Currency, 0);
		m_playerContext.GamePlayer._0024hkd(OnEventGetBagItem, ItemType.ItemType_Currency, 0);
	}

	public void InitData(UIIntent _1, bool _1)
	{
		m_selectedFacultyCfg = null;
	}

	public void Quit()
	{
		UIProcess uIProcess = m_uiCtrl.CreateUIProcess(_1: false);
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void OpenDetailPanel(ConfigDataTearlessGateFacultyInfo _1, bool _1 = true)
	{
		m_selectedFacultyCfg = _1;
		RefreshNodeViews();
		m_detailUICtrl.SetActive(_1: true, _1);
		m_detailUICtrl.Refresh(_1);
	}

	public void CloseDetailPanel(bool _1 = true)
	{
		m_selectedFacultyCfg = null;
		RefreshNodeViews();
		m_detailUICtrl.SetActive(_1: false, _1);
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
			int num = m_playerContext.GamePlayer._0024QWD();
			m_uiCtrl.RefreshLevelLine(num);
			m_uiCtrl.SetLevelText(num.ToString());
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
