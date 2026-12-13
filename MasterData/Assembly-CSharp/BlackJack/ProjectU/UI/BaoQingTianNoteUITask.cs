using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianNoteUITask(string _1) : UITask(_1)
{
	protected enum PipeLineStateMaskType
	{
		ChangeMode
	}

	private int m_curCaseId;

	private int m_characterId;

	private List<int> m_caseIdList;

	private List<int> m_characterIdList = new List<int>();

	private BaoQingTianNoteUIController m_mainCtrl;

	private BaoQingTianPersonageNoteUIController m_personageNoteUICtrl;

	private BaoQingTianCaseNoteUIController m_caseNoteUICtrl;

	private const string m_caseModeName = "CaseMode";

	private const string m_personageModeName = "PersonageMode";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BaoQingTianNoteUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/BaoQingTian_ABS/FileUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BaoQingTianNoteUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BaoQingTianNoteUIController"),
			m_ctrlName = "BaoQingTianNoteUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "BaoQingTianNoteUILayer",
			m_attachPath = "./Book/Detail1",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BaoQingTianPersonageNoteUIController"),
			m_ctrlName = "BaoQingTianPersonageNoteUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "BaoQingTianNoteUILayer",
			m_attachPath = "./Book/Detail2",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BaoQingTianCaseNoteUIController"),
			m_ctrlName = "BaoQingTianCaseNoteUIController"
		}
	};

	public static string TaskName = "BaoQingTianNoteUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UITaskBase StartUITask(UIIntent _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BaoQingTianNote, _1: false))
		{
			return null;
		}
		if (GameStaticVar.gamePlayer._0024OdD() == 0)
		{
			return null;
		}
		if (BaoQTUtilty.GetCurCase() == 0)
		{
			Debug.Log("BaoQingTianClueNoteUITask.StartUITask no running case");
			TipWindowUITask.ShowTipWindow(11000, TipWindowUITask.TipType.Normal);
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is BaoQingTianNoteUITask result))
		{
			Debug.LogError("BaoQingTianNoteUITask.StartUITask start fail");
			return null;
		}
		return result;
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

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_gotoClueButton", null);
			m_mainCtrl.SetButtonClickListener("m_casePanelButton", null);
			m_mainCtrl.SetButtonClickListener("m_personagePanelButton", null);
		}
		if (m_personageNoteUICtrl != null)
		{
			m_personageNoteUICtrl.EventOnPersonageItemClick -= OnPersonageItemClick;
		}
		if (m_caseNoteUICtrl != null)
		{
			m_caseNoteUICtrl.EventOnCaseDescRecallButtonClick -= OnCaseDescRecallButtonClick;
			m_caseNoteUICtrl.EventOnCaseItemClick -= OnCaseItemClick;
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BaoQingTianNoteUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_personageNoteUICtrl = m_uiCtrlArray[1] as BaoQingTianPersonageNoteUIController;
		}
		if (m_uiCtrlArray.Length > 2)
		{
			m_caseNoteUICtrl = m_uiCtrlArray[2] as BaoQingTianCaseNoteUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_gotoClueButton", OnGoToClueNoteButtonClick);
			m_mainCtrl.SetButtonClickListener("m_casePanelButton", OnCasePanelButtonClick);
			m_mainCtrl.SetButtonClickListener("m_personagePanelButton", OnPersonagePanelButtonClick);
		}
		if (m_personageNoteUICtrl != null)
		{
			m_personageNoteUICtrl.EventOnPersonageItemClick += OnPersonageItemClick;
		}
		if (m_caseNoteUICtrl != null)
		{
			m_caseNoteUICtrl.EventOnCaseDescRecallButtonClick += OnCaseDescRecallButtonClick;
			m_caseNoteUICtrl.EventOnCaseItemClick += OnCaseItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		ConfigDataBaoQingTianActivityInfo configDataBaoQingTianActivityInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianActivityInfo(GameStaticVar.gamePlayer._0024OdD());
		m_caseIdList = configDataBaoQingTianActivityInfo.CaseList;
		m_curCaseId = BaoQTUtilty.GetFistUnlockCase();
		List<int> list = new List<int>();
		foreach (int caseId in m_caseIdList)
		{
			ConfigDataBaoQingTianCaseInfo configDataBaoQingTianCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(caseId);
			list.AddRange(configDataBaoQingTianCaseInfo.CharacterList);
		}
		m_characterIdList.Clear();
		foreach (int item in list)
		{
			ConfigDataBaoQingTianCharacterInfo configDataBaoQingTianCharacterInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCharacterInfo(item);
			if (GameStaticVar.gamePlayer._0024kkD(configDataBaoQingTianCharacterInfo.UnlockCond, out var _))
			{
				m_characterIdList.Add(item);
			}
		}
		m_characterId = ((m_characterIdList.Count > 0) ? m_characterIdList.get_Item(0) : 0);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_caseNoteUICtrl.InitCaseList(m_caseIdList);
		}
		m_mainCtrl.UpdatePanel(m_currMode == "PersonageMode");
		switch (m_currMode)
		{
		case "CaseMode":
			BaoQTUtilty.GetCaseInfo(m_curCaseId);
			m_caseNoteUICtrl.UpdatePanel(m_curCaseId, BaoQTUtilty.GetCaseDesList(m_curCaseId));
			break;
		case "PersonageMode":
			m_personageNoteUICtrl.UpdateDetailPanel(m_characterId);
			m_personageNoteUICtrl.UpdatePersonagePanel(m_characterIdList, BaoQTUtilty.GetCharacterReadList(), m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
			break;
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.SetBookState(m_currMode == "PersonageMode");
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ChangeMode))
		{
			PlayUIProcess(m_mainCtrl.GetModeChangeUIProcess(m_currMode == "PersonageMode"));
		}
	}

	protected override void UpdateViewEnd()
	{
		if (m_currMode == "CaseMode")
		{
			List<int> caseDesList = BaoQTUtilty.GetCaseDesList(m_curCaseId);
			List<int> caseDescReadList = BaoQTUtilty.GetCaseDescReadList(m_curCaseId);
			if (caseDesList.Count != caseDescReadList.Count)
			{
				BaoQTUtilty.SetCaseDescReadList(m_curCaseId, caseDesList);
			}
		}
		else if (m_currMode == "PersonageMode")
		{
			List<int> characterReadList = BaoQTUtilty.GetCharacterReadList();
			characterReadList.Add(m_characterId);
			BaoQTUtilty.SetCharacterReadList(characterReadList);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("BaoQingTianNoteUITask.OnBackButtonClick");
		ReturnPrevUITask();
		Pause();
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("BaoQingTianNoteUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_ClimbTowerTalent);
	}

	private void OnPersonageItemClick(int _1)
	{
		Debug.Log("BaoQingTianNoteUITask.OnPersonageItemClick");
		m_characterId = _1;
		StartUpdatePipeLine();
	}

	private void OnCaseItemClick(int _1)
	{
		Debug.Log("BaoQingTianNoteUITask.OnCaseItemClick");
		if (m_curCaseId != _1)
		{
			m_curCaseId = _1;
			StartUpdatePipeLine();
		}
	}

	private void OnCaseDescRecallButtonClick(int _1)
	{
		Debug.Log("BaoQingTianNoteUITask.OnCaseDescRecallButtonClick");
		ConfigDataBaoQingTianCaseDescriptInfo caseDescConfig = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseDescriptInfo(_1);
		int wayPointId = caseDescConfig.WayPointId;
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(wayPointId);
		if (configDataWayPointEventInfo != null)
		{
			int wayPointId2 = configDataWayPointEventInfo.GetWayPointId();
			WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024KrD(wayPointId2);
			WayPointEventInfo info = new WayPointEventInfo(wayPointId, wayPointInfo);
			Singleton<HappeningManager>.Instance.Happening.InitWayPointInfo(BattleType.BattleType_WayPointEvent, info, wayPointInfo, null, info.m_battleSceneId);
			MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_EventReviewTip1), ConfigDataUtils._0024kGb(configDataWayPointEventInfo.NameStrKey)), () =>
			{
				PlayVideo(caseDescConfig.VideoId, () =>
				{
					Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_WayPointEvent, info.m_battleSceneId, info.m_dialogInfoBefore);
				});
			}, null);
		}
		else
		{
			PlayVideo(caseDescConfig.VideoId, null);
		}
	}

	private void PlayVideo(int _1, Action _1)
	{
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(_1);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	private void OnGoToClueNoteButtonClick(UIControllerBase _1)
	{
		Debug.Log("BaoQingTianNoteUITask.OnGoToClueNoteButtonClick");
		BaoQingTianClueNoteUITask.StartUITask(m_currIntent);
		Pause();
	}

	private void OnCasePanelButtonClick(UIControllerBase _1)
	{
		Debug.Log("BaoQingTianNoteUITask.OnCasePanelButtonClick");
		if (!(m_currMode == "CaseMode"))
		{
			m_currMode = "CaseMode";
			EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
			StartUpdatePipeLine();
		}
	}

	private void OnPersonagePanelButtonClick(UIControllerBase _1)
	{
		Debug.Log("BaoQingTianNoteUITask.OnCasePanelButtonClick");
		if (!(m_currMode == "PersonageMode"))
		{
			m_currMode = "PersonageMode";
			EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
			StartUpdatePipeLine();
		}
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
		m_currMode = "CaseMode";
		EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
	}

	private void SwitchMode(string _1, bool _1 = false)
	{
		if (!(m_currMode == _1) || _1)
		{
			EnablePipelineStateMask(PipeLineStateMaskType.ChangeMode);
			m_currMode = _1;
			StartUpdatePipeLine();
		}
	}
}
