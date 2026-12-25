using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.UI;

public sealed class RiftMapUITask(string p1) : UITask(typeof(RiftMapUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		SectionDialogTypeEnd,
		GradeReward,
		ScetionRaid,
		ShowSectionAndSectionInfo
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RiftMapUILayer",
			m_layerResPath = ConstDefine.m_riftWorldChapterPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[3]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RiftMapUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RiftMapUIController"),
			m_ctrlName = "RiftMapUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "RiftMapUILayer",
			m_attachPath = "./StageInfoPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RiftLevelDescUIController"),
			m_ctrlName = "RiftLevelDescUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "RiftMapUILayer",
			m_attachPath = "./PlayerCurrency",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	private RiftMapUIController m_mainCtrl;

	private RiftLevelDescUIController m_riftLevelDesc;

	private PlayerCurrencyUIController m_playerCurrency;

	private ConfigDataRiftChapterInfo m_chapterInfo;

	private ConfigDataRiftSectionInfo m_sectionInfo;

	private const string OpenStateInfoPanel = "OpenStateInfoPanel";

	private const string ApproachGetDataInfo = "ApproachGetDataInfo";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RiftMapUITask StartTaskWithCheck(UIIntent p1, ConfigDataRiftSectionInfo p2, bool p3 = false, Action p4 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return null;
		}
		if (!projectUPlayerContext.GamePlayer._0024rXD(p2.ID, out var p5))
		{
			CommonUtility.ShowErrorCodeStringInfo(p5);
			return null;
		}
		return StartTaskAndOpenStageInfoPanel(p1, p2.ChapterInfo, p2);
	}

	public static RiftMapUITask StartTask(UIIntent p1, ConfigDataRiftChapterInfo p2, ConfigDataRiftSectionInfo p3 = null, bool p4 = false, Action p5 = null, bool p6 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(RiftMapUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataRiftChapterInfo", p2);
		uIIntentReturnable.SetParam("ConfigDataRiftSectionInfo", p3);
		uIIntentReturnable.SetParam("ReturnToRift", p4);
		uIIntentReturnable.SetParam("showDesc", p6);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p5) is RiftMapUITask result))
		{
			Debug.LogError("start RiftMapUITask erroe! ");
			return null;
		}
		return result;
	}

	public static RiftMapUITask StartTaskAndOpenStageInfoPanel(UIIntent p1, ConfigDataRiftChapterInfo p2, ConfigDataRiftSectionInfo p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(RiftMapUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataRiftChapterInfo", p2);
		uIIntentReturnable.SetParam("ConfigDataRiftSectionInfo", p3);
		if (p3 != null)
		{
			uIIntentReturnable.SetParam("OpenStateInfoPanel", true);
		}
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is RiftMapUITask result))
		{
			Debug.LogError("start RiftMapUITask erroe! ");
			return null;
		}
		return result;
	}

	public static RiftMapUITask StartTaskFromItemGetApproach(UIIntent p1, ConfigDataRiftChapterInfo p2, ConfigDataRiftSectionInfo p3, ItemGetApproachData p4)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(RiftMapUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataRiftChapterInfo", p2);
		uIIntentReturnable.SetParam("ConfigDataRiftSectionInfo", p3);
		uIIntentReturnable.SetParam("OpenStateInfoPanel", true);
		uIIntentReturnable.SetParam("ApproachGetDataInfo", p4);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is RiftMapUITask result))
		{
			Debug.LogError("start RiftMapUITask erroe! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1 as UIIntentCustom);
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Rift_OnSectionTypeDialogEnd, RiftMap_OnSectionTypeDialogEnd);
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1 as UIIntentCustom);
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		return base.OnNewIntent(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (int riftSectionId in m_chapterInfo.RiftSectionIds)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(riftSectionId);
			if (configDataRiftSectionInfo != null && !string.IsNullOrEmpty(configDataRiftSectionInfo.Image))
			{
				list.Add(configDataRiftSectionInfo.Image);
			}
			if (configDataRiftSectionInfo == null || configDataRiftSectionInfo.RiftLevelInfo == null)
			{
				continue;
			}
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataRiftSectionInfo.RiftLevelInfo.DropId, out var p);
			foreach (BagItem item in p)
			{
				string itemIcon = UIUtility.GetItemIcon(item.m_itemId, item.m_type);
				if (string.IsNullOrEmpty(itemIcon))
				{
					list.Add(itemIcon);
				}
			}
		}
		if (!string.IsNullOrEmpty(m_chapterInfo.ChapterMapPrefabName))
		{
			list.Add(m_chapterInfo.ChapterMapPrefabName);
		}
		foreach (KeyValuePair<int, ConfigDataRiftBookInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataRiftBookInfo())
		{
			list.Add(item2.Value.LogoImage);
		}
		return list;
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
		m_mainCtrl = m_uiCtrlArray[0] as RiftMapUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnQuitBtnCb);
			m_mainCtrl.SetButtonClickListener("m_ExplainButton", OnExplainBtnCb);
			m_mainCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
			m_mainCtrl.EventOnGetGradeReward += RiftMap_OnGradeReward;
			m_mainCtrl.EventOnEnterCb += RiftLevelDescUIController_OnEnterBtnCb;
			m_mainCtrl.EventOnChangeChapter += ChangeChapter;
			m_mainCtrl.EventOnShowStarReward += RiftMap_OnShowStarReward;
		}
		m_riftLevelDesc = m_uiCtrlArray[1] as RiftLevelDescUIController;
		if (m_riftLevelDesc != null)
		{
			m_riftLevelDesc.EventOnRaidRiftLevel += RiftMap_OntBattleSectionRaid;
			m_riftLevelDesc.EventOnAttackCb += RiftLevelDescUIController_OnEnterBtnCb;
		}
		Singleton<EventManager>.Instance._0024wob(EventID.Rift_OnSectionTypeDialogEnd, RiftMap_OnSectionTypeDialogEnd);
		m_playerCurrency = m_uiCtrlArray[2] as PlayerCurrencyUIController;
		if (null != m_playerCurrency)
		{
			m_playerCurrency.InitCurrencyInfo(ShowCurrencyType.Energy);
			m_playerCurrency.m_belongTask = this;
		}
		RegisterListeners();
	}

	private void RegisterListeners()
	{
		m_playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
		m_playerContext.EventOnAddNewOperationalActivityNtf += OnAddNewOperationalActivity;
		m_playerContext.EventOnOperationalActivityUpdateNtf += OnUpdateOperationalActivity;
		m_playerContext.GamePlayer._0024sPd(OnRemoveOperationalActivity);
	}

	private void RiftMap_OnShowStarReward(List<BagItem> p1)
	{
		PreviewRewardUITask.StartUITask(m_currIntent, p1);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnGetGradeReward -= RiftMap_OnGradeReward;
			m_mainCtrl.EventOnEnterCb -= RiftLevelDescUIController_OnEnterBtnCb;
			m_mainCtrl.EventOnChangeChapter -= ChangeChapter;
			m_mainCtrl.EventOnShowStarReward -= RiftMap_OnShowStarReward;
		}
		if (m_riftLevelDesc != null)
		{
			m_riftLevelDesc.EventOnRaidRiftLevel -= RiftMap_OntBattleSectionRaid;
			m_riftLevelDesc.EventOnAttackCb -= RiftLevelDescUIController_OnEnterBtnCb;
		}
		UnRegisterListeners();
	}

	private void UnRegisterListeners()
	{
		m_playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
		m_playerContext.EventOnAddNewOperationalActivityNtf -= OnAddNewOperationalActivity;
		m_playerContext.EventOnOperationalActivityUpdateNtf -= OnUpdateOperationalActivity;
		m_playerContext.GamePlayer._0024SPd(OnRemoveOperationalActivity);
	}

	protected override void UpdateView()
	{
		UpdateFromIntent(m_currIntent as UIIntentCustom);
		RiftChapterBehavieInfo p = m_playerContext.GamePlayer._0024TAD(m_chapterInfo.ID);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_riftLevelDesc.HideDescView();
			m_mainCtrl.UpdateYongBingButton(m_chapterInfo.ID);
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), p2: true, UIProcessEnd);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SectionDialogTypeEnd))
		{
			m_mainCtrl.UpdateAftListUpdate(m_chapterInfo, p, m_sectionInfo);
			UIProcessEnd(null, p2: true);
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.GradeReward))
		{
			m_mainCtrl.SetRiftMapInfo(m_chapterInfo, p);
			m_mainCtrl.UpdateTitle();
			m_mainCtrl.UpdateReward();
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ScetionRaid))
		{
			m_mainCtrl.SetRiftMapInfo(m_chapterInfo, p);
			ShowDescView();
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowSectionAndSectionInfo))
		{
			m_mainCtrl.UpdateView(m_chapterInfo, p, m_sectionInfo);
			RiftLevelDescUIController_OnEnterBtnCb(m_sectionInfo.ID, m_sectionInfo.SectionContentType);
			ShowDescView();
		}
		else
		{
			m_mainCtrl.UpdateView(m_chapterInfo, p, m_sectionInfo);
		}
		m_mainCtrl.UpdateMultiDropMark();
		if (null != m_playerCurrency)
		{
			m_playerCurrency.UpdatePlayerResource();
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void UIProcessEnd(UIProcess p1, bool p2)
	{
		if (p2)
		{
			NewEventHintUIUtil.ShowRiftNewEvent(m_chapterInfo);
		}
	}

	private void OnQuitBtnCb(UIControllerBase p1)
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(RiftUITask).Name);
		bool structParam = (m_currIntent as UIIntentCustom).GetStructParam<bool>("ReturnToRift");
		Stop();
		WorldMapUITask worldMapUITask = UIManager.Instance.FindUITaskWithName(typeof(WorldMapUITask).Name) as WorldMapUITask;
		if (structParam && uITaskBase == null && worldMapUITask != null)
		{
			RiftUITask.StartTask(worldMapUITask.CurrentIntent);
		}
		else
		{
			ReturnPrevUITask();
		}
	}

	private void OnExplainBtnCb(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_RiftChapter);
	}

	private void OnQuickCb(UIControllerBase p1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void RiftLevelDescUIController_OnEnterBtnCb(int p1, RiftSectionContentType p2)
	{
		if (m_mainCtrl.CurRiftSectionInfo == null)
		{
			Debug.LogError("in OnEnterBtnCb, CurRiftSectionInfo is null; ");
		}
		else
		{
			if (m_mainCtrl.CurRiftSectionInfo.RiftLevelInfo != null && UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, m_mainCtrl.CurRiftSectionInfo.RiftLevelInfo.BattleSceneId))
			{
				return;
			}
			int p3 = 0;
			if (!RiftUtils.IsNeedShowLevelDesc(p1, out p3))
			{
				if (RiftUnrealSeaUtil.IsNewChapterActivityChapter(p1) && p3 == 3311)
				{
					ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(p1);
					ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(configDataRiftSectionExtInfo.PreSection);
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CommonLevelUnlockTip), configDataRiftSectionInfo.Name));
				}
				else
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(p3);
				}
			}
			else if (p2 == RiftSectionContentType.RiftSectionContentType_Dialog)
			{
				(m_currIntent as UIIntentCustom).SetParam("ConfigDataRiftSectionInfo", m_mainCtrl.CurRiftSectionInfo);
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_Rift, p1);
			}
			else
			{
				ShowDescView();
			}
		}
	}

	private void OnDailyRefreshNtf()
	{
		Debug.Log("RiftMapUITask.OnDailyRefreshNtf");
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateMultiDropMark();
		}
	}

	private void OnAddNewOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024Fke() != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"RiftMapUITask.OnAddNewOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateMultiDropMark();
			}
		}
	}

	private void OnUpdateOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024Fke() != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"RiftMapUITask.OnUpdateOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateMultiDropMark();
			}
		}
	}

	private void OnRemoveOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"RiftMapUITask.OnRemoveOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateMultiDropMark();
			}
		}
	}

	public void ShowDescView()
	{
		ConfigDataRiftSectionInfo curRiftSectionInfo = m_mainCtrl.CurRiftSectionInfo;
		RiftMapItemBaseController curRiftSectionItem = m_mainCtrl.CurRiftSectionItem;
		if (curRiftSectionItem == null)
		{
			Debug.LogError("in ShowDescView, get desc error !");
		}
		else
		{
			m_riftLevelDesc.ShowDescView(curRiftSectionInfo, curRiftSectionItem.SectionBehavieInfo);
		}
	}

	private void UpdateFromIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_currPipeLineCtx = GetPipeLineCtx();
			m_chapterInfo = p1.GetClassParam<ConfigDataRiftChapterInfo>("ConfigDataRiftChapterInfo");
			m_sectionInfo = p1.GetClassParam<ConfigDataRiftSectionInfo>("ConfigDataRiftSectionInfo");
			if (p1.GetStructParam<bool>("OpenStateInfoPanel"))
			{
				EnablePipelineStateMask(PipeLineStateMaskType.ShowSectionAndSectionInfo);
				p1.SetParam("OpenStateInfoPanel", null);
			}
		}
	}

	private void InitFromIntent(UIIntentCustom p1)
	{
		UpdateFromIntent(p1);
	}

	private void ChangeChapter(ConfigDataRiftChapterInfo p1)
	{
		int p2 = 0;
		int p3 = p1?.ID ?? 0;
		if (!m_playerContext.GamePlayer._0024RXD(p3, out p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
		}
		else if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("ConfigDataRiftChapterInfo", p1);
			StartUpdatePipeLine();
		}
	}

	private void RiftMap_OnSectionTypeDialogEnd()
	{
		EnablePipelineStateMask(PipeLineStateMaskType.SectionDialogTypeEnd);
		StartUpdatePipeLine();
	}

	private void RiftMap_OnGradeReward(int p1, int p2)
	{
		int p3 = 0;
		if (!m_playerContext.GamePlayer._0024PXD(p1, p2, out p3))
		{
			EnablePipelineStateMask(PipeLineStateMaskType.GradeReward);
			StartUpdatePipeLine();
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		RiftChapterRewardGainNetTask riftChapterRewardGainNetTask = new RiftChapterRewardGainNetTask(p1, p2);
		riftChapterRewardGainNetTask.EventOnStop += (Task task) =>
		{
			RiftChapterRewardGainNetTask riftChapterRewardGainNetTask2 = task as RiftChapterRewardGainNetTask;
			if (riftChapterRewardGainNetTask2.result == 0)
			{
				ShowRewardUITask.StartUITask(riftChapterRewardGainNetTask2.BagItems);
				EnablePipelineStateMask(PipeLineStateMaskType.GradeReward);
				StartUpdatePipeLine();
			}
			else
			{
				EnablePipelineStateMask(PipeLineStateMaskType.GradeReward);
				StartUpdatePipeLine();
				CommonUtility.ShowErrorCodeStringInfo(riftChapterRewardGainNetTask2.result);
			}
		};
		riftChapterRewardGainNetTask.Start();
	}

	private void RiftMap_OntBattleSectionRaid(int p1, int p2)
	{
		int p3 = 0;
		if (!m_playerContext.GamePlayer._0024QXD(p1, p2, out p3))
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
		}
		else
		{
			StartRiftBattleSectionRaidNetTask(p1, p2);
		}
	}

	private void StartRiftBattleSectionRaidNetTask(int p1, int p2)
	{
		ItemGetApproachData p3 = ((m_currIntent is UIIntentCustom uIIntentCustom) ? uIIntentCustom.GetClassParam<ItemGetApproachData>("ApproachGetDataInfo") : null);
		RiftUtils.StartRiftBattleSectionRaidNetTask(p1, p2, SweepSuccessCallBack, p3);
	}

	private void SweepSuccessCallBack()
	{
		EnablePipelineStateMask(PipeLineStateMaskType.ScetionRaid);
		StartUpdatePipeLine();
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}
}
