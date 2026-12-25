using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianClueNoteUITask(string p1) : UITask(p1)
{
	protected enum PipeLineStateMaskType
	{
		ChangeCase,
		ChangePage
	}

	private int m_caseId;

	private int m_pageIndex;

	private int m_clueProcess;

	private List<int> m_caseIdList;

	private BaoQingTianClueNoteUIController m_mainCtrl;

	private const string ParamKey_CaseId = "CaseId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BaoQingTianClueNoteUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/BaoQingTian_ABS/HandScriptUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BaoQingTianClueNoteUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BaoQingTianClueNoteUIController"),
			m_ctrlName = "BaoQingTianClueNoteUIController"
		}
	};

	public static string TaskName = "BaoQingTianClueNoteUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UITaskBase StartUITask(UIIntent p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BaoQingTianClueNote, p2: false))
		{
			Debug.Log("BaoQingTianClueNoteUITask.StartUITask function gmt close");
			return null;
		}
		if (GameStaticVar.gamePlayer._0024pjD() == 0)
		{
			Debug.Log("BaoQingTianClueNoteUITask.StartUITask no activity");
			return null;
		}
		int curCase = BaoQTUtilty.GetCurCase();
		if (curCase == 0)
		{
			Debug.Log("BaoQingTianClueNoteUITask.StartUITask no running case");
			TipWindowUITask.ShowTipWindow(11000, TipWindowUITask.TipType.Normal);
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam("CaseId", curCase);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is BaoQingTianClueNoteUITask result))
		{
			Debug.LogError("BaoQingTianClueNoteUITask.StartUITask start fail");
			return null;
		}
		return result;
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

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BaoQingTianClueNoteUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_ratiocinateButton", OnRatiocinateButtonClick);
			m_mainCtrl.SetButtonClickListener("m_nextPageButton", OnNextPageButtonClick);
			m_mainCtrl.SetButtonClickListener("m_prePageButton", OnPrePageButtonClick);
			m_mainCtrl.EventOnCaseTabClick += OnCaseItemClick;
			m_mainCtrl.EventOnClueItemClick += OnClueItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(m_playerContext.GamePlayer._0024pjD());
			m_caseIdList = ((configDataBaoQingTianActivityInfo != null) ? configDataBaoQingTianActivityInfo.CaseList : new List<int>());
		}
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeCase))
		{
			return;
		}
		List<int> caseNoteIdList = BaoQTUtilty.GetCaseNoteIdList(m_caseId);
		m_clueProcess = 0;
		foreach (int item in caseNoteIdList)
		{
			ConfigDataBaoQingTianNoteInfo configDataBaoQingTianNoteInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianNoteInfo(item);
			m_clueProcess += configDataBaoQingTianNoteInfo.ProcessCount;
		}
		m_pageIndex = 1;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitCasePanel(m_caseIdList);
		}
		m_mainCtrl.UpdateCasePanel(m_caseId);
		m_mainCtrl.UpdateCluePanel(m_caseId, m_pageIndex, m_clueProcess);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, (UIProcess p1, bool p2) =>
			{
				m_mainCtrl.PlayUnlockAni();
			});
		}
		else
		{
			m_mainCtrl.PlayUnlockAni();
		}
	}

	public void OnRebindClueItemComp()
	{
		m_mainCtrl.InitClueItemParam();
		StartUpdatePipeLine();
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("BaoQingTianClueNoteUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("BaoQingTianClueNoteUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_ClimbTowerTalent);
	}

	private void OnClueItemClick(int p1)
	{
		Debug.Log("BaoQingTianClueNoteUITask.OnClueItemClick");
		if (p1 != 0)
		{
			DialogUITask.StartDialogUITask(p1);
		}
	}

	private void OnCaseItemClick(int p1)
	{
		Debug.Log("BaoQingTianClueNoteUITask.OnCaseItemClick");
		m_caseId = p1;
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeCase);
		StartUpdatePipeLine();
	}

	private void OnNextPageButtonClick(UIControllerBase p1)
	{
		Debug.Log("BaoQingTianClueNoteUITask.OnNextPageButtonClick");
		if (m_mainCtrl.CanChangePage(1))
		{
			m_pageIndex++;
			EnablePipelineStateMask(PipeLineStateMaskType.ChangePage);
			StartUpdatePipeLine();
		}
	}

	private void OnPrePageButtonClick(UIControllerBase p1)
	{
		Debug.Log("BaoQingTianClueNoteUITask.OnPrePageButtonClick");
		if (m_mainCtrl.CanChangePage(-1))
		{
			m_pageIndex--;
			EnablePipelineStateMask(PipeLineStateMaskType.ChangePage);
			StartUpdatePipeLine();
		}
	}

	private void OnRatiocinateButtonClick(UIControllerBase p1)
	{
		Debug.Log("BaoQingTianClueNoteUITask.OnRatiocinateButtonClick");
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		UIIntent uIIntent = uIIntentReturnable?.PrevTaskIntent;
		if (uIIntentReturnable != null && uIIntent.TargetTaskName == typeof(BaoQingTianJudgeUITask).ToString())
		{
			OnBackButtonClick(null);
		}
		else if (GameStaticVar.gamePlayer._0024PjD(m_caseId) != null && GameStaticVar.gamePlayer._0024PjD(m_caseId).QuestionInfos.Count > 0)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
			{
				BaoQingTianJudgeUITask.StartTask(m_currIntent, m_caseId);
				Pause();
			});
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(11001);
		}
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_caseId = uIIntentCustom.GetStructParam<int>("CaseId");
		}
		m_pageIndex = 1;
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeCase);
		EnablePipelineStateMask(PipeLineStateMaskType.ChangePage);
	}
}
