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

public sealed class RiftMapUITask(string _1) : UITask(typeof(RiftMapUITask).Name)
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

	public static RiftMapUITask StartTaskWithCheck(UIIntent _1, ConfigDataRiftSectionInfo _1, bool _1 = false, Action _1 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return null;
		}
		if (!projectUPlayerContext.GamePlayer._0024pWD(_1.ID, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return null;
		}
		return StartTaskAndOpenStageInfoPanel(_1, _1.ChapterInfo, _1);
	}

	public static RiftMapUITask StartTask(UIIntent _1, ConfigDataRiftChapterInfo _1, ConfigDataRiftSectionInfo _1 = null, bool _1 = false, Action _1 = null, bool _1 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(RiftMapUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataRiftChapterInfo", _1);
		uIIntentReturnable.SetParam("ConfigDataRiftSectionInfo", _1);
		uIIntentReturnable.SetParam("ReturnToRift", _1);
		uIIntentReturnable.SetParam("showDesc", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is RiftMapUITask result))
		{
			Debug.LogError("start RiftMapUITask erroe! ");
			return null;
		}
		return result;
	}

	public static RiftMapUITask StartTaskAndOpenStageInfoPanel(UIIntent _1, ConfigDataRiftChapterInfo _1, ConfigDataRiftSectionInfo _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(RiftMapUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataRiftChapterInfo", _1);
		uIIntentReturnable.SetParam("ConfigDataRiftSectionInfo", _1);
		if (_1 != null)
		{
			uIIntentReturnable.SetParam("OpenStateInfoPanel", true);
		}
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is RiftMapUITask result))
		{
			Debug.LogError("start RiftMapUITask erroe! ");
			return null;
		}
		return result;
	}

	public static RiftMapUITask StartTaskFromItemGetApproach(UIIntent _1, ConfigDataRiftChapterInfo _1, ConfigDataRiftSectionInfo _1, ItemGetApproachData _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(RiftMapUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataRiftChapterInfo", _1);
		uIIntentReturnable.SetParam("ConfigDataRiftSectionInfo", _1);
		uIIntentReturnable.SetParam("OpenStateInfoPanel", true);
		uIIntentReturnable.SetParam("ApproachGetDataInfo", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is RiftMapUITask result))
		{
			Debug.LogError("start RiftMapUITask erroe! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1 as UIIntentCustom);
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Rift_OnSectionTypeDialogEnd, RiftMap_OnSectionTypeDialogEnd);
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1 as UIIntentCustom);
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_ShiZhiXi_0");
		return base.OnNewIntent(_1, _1);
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
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataRiftSectionInfo.RiftLevelInfo.DropId, out var );
			foreach (BagItem item in )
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
		Singleton<EventManager>.Instance._0024qNb(EventID.Rift_OnSectionTypeDialogEnd, RiftMap_OnSectionTypeDialogEnd);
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
		m_playerContext.GamePlayer._0024qOd(OnRemoveOperationalActivity);
	}

	private void RiftMap_OnShowStarReward(List<BagItem> _1)
	{
		PreviewRewardUITask.StartUITask(m_currIntent, _1);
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
		m_playerContext.GamePlayer._0024QOd(OnRemoveOperationalActivity);
	}

	protected override void UpdateView()
	{
		UpdateFromIntent(m_currIntent as UIIntentCustom);
		RiftChapterBehavieInfo riftChapterBehavieInfo = m_playerContext.GamePlayer._0024RZd(m_chapterInfo.ID);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_riftLevelDesc.HideDescView();
			m_mainCtrl.UpdateYongBingButton(m_chapterInfo.ID);
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), _1: true, UIProcessEnd);
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SectionDialogTypeEnd))
		{
			m_mainCtrl.UpdateAftListUpdate(m_chapterInfo, riftChapterBehavieInfo, m_sectionInfo);
			UIProcessEnd(null, _1: true);
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.GradeReward))
		{
			m_mainCtrl.SetRiftMapInfo(m_chapterInfo, riftChapterBehavieInfo);
			m_mainCtrl.UpdateTitle();
			m_mainCtrl.UpdateReward();
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ScetionRaid))
		{
			m_mainCtrl.SetRiftMapInfo(m_chapterInfo, riftChapterBehavieInfo);
			ShowDescView();
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.ShowSectionAndSectionInfo))
		{
			m_mainCtrl.UpdateView(m_chapterInfo, riftChapterBehavieInfo, m_sectionInfo);
			RiftLevelDescUIController_OnEnterBtnCb(m_sectionInfo.ID, m_sectionInfo.SectionContentType);
			ShowDescView();
		}
		else
		{
			m_mainCtrl.UpdateView(m_chapterInfo, riftChapterBehavieInfo, m_sectionInfo);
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

	private void UIProcessEnd(UIProcess _1, bool _1)
	{
		if (_1)
		{
			NewEventHintUIUtil.ShowRiftNewEvent(m_chapterInfo);
		}
	}

	private void OnQuitBtnCb(UIControllerBase _1)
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

	private void OnExplainBtnCb(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_RiftChapter);
	}

	private void OnQuickCb(UIControllerBase _1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void RiftLevelDescUIController_OnEnterBtnCb(int _1, RiftSectionContentType _1)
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
			int _2 = 0;
			if (!RiftUtils.IsNeedShowLevelDesc(_1, out _2))
			{
				if (RiftUnrealSeaUtil.IsNewChapterActivityChapter(_1) && _2 == 3311)
				{
					ConfigDataRiftSectionExtInfo configDataRiftSectionExtInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionExtInfo(_1);
					ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(configDataRiftSectionExtInfo.PreSection);
					TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CommonLevelUnlockTip), configDataRiftSectionInfo.Name));
				}
				else
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
				}
			}
			else if (_1 == RiftSectionContentType.RiftSectionContentType_Dialog)
			{
				(m_currIntent as UIIntentCustom).SetParam("ConfigDataRiftSectionInfo", m_mainCtrl.CurRiftSectionInfo);
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_Rift, _1);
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

	private void OnAddNewOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024QIe() != null && _1._0024qIe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"RiftMapUITask.OnAddNewOperationalActivity, id: {_1._0024pIe()}, type: MultiDrop");
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateMultiDropMark();
			}
		}
	}

	private void OnUpdateOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024QIe() != null && _1._0024qIe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"RiftMapUITask.OnUpdateOperationalActivity, id: {_1._0024pIe()}, type: MultiDrop");
			if (m_mainCtrl != null)
			{
				m_mainCtrl.UpdateMultiDropMark();
			}
		}
	}

	private void OnRemoveOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"RiftMapUITask.OnRemoveOperationalActivity, id: {_1._0024pIe()}, type: MultiDrop");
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

	private void UpdateFromIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_currPipeLineCtx = GetPipeLineCtx();
			m_chapterInfo = _1.GetClassParam<ConfigDataRiftChapterInfo>("ConfigDataRiftChapterInfo");
			m_sectionInfo = _1.GetClassParam<ConfigDataRiftSectionInfo>("ConfigDataRiftSectionInfo");
			if (_1.GetStructParam<bool>("OpenStateInfoPanel"))
			{
				EnablePipelineStateMask(PipeLineStateMaskType.ShowSectionAndSectionInfo);
				_1.SetParam("OpenStateInfoPanel", null);
			}
		}
	}

	private void InitFromIntent(UIIntentCustom _1)
	{
		UpdateFromIntent(_1);
	}

	private void ChangeChapter(ConfigDataRiftChapterInfo _1)
	{
		int _2 = 0;
		int num = _1?.ID ?? 0;
		if (!m_playerContext.GamePlayer._0024PWD(num, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		else if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam("ConfigDataRiftChapterInfo", _1);
			StartUpdatePipeLine();
		}
	}

	private void RiftMap_OnSectionTypeDialogEnd()
	{
		EnablePipelineStateMask(PipeLineStateMaskType.SectionDialogTypeEnd);
		StartUpdatePipeLine();
	}

	private void RiftMap_OnGradeReward(int _1, int _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024NWD(_1, _1, out _2))
		{
			EnablePipelineStateMask(PipeLineStateMaskType.GradeReward);
			StartUpdatePipeLine();
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		RiftChapterRewardGainNetTask riftChapterRewardGainNetTask = new RiftChapterRewardGainNetTask(_1, _1);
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

	private void RiftMap_OntBattleSectionRaid(int _1, int _1)
	{
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024OWD(_1, _1, out _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		else
		{
			StartRiftBattleSectionRaidNetTask(_1, _1);
		}
	}

	private void StartRiftBattleSectionRaidNetTask(int _1, int _1)
	{
		ItemGetApproachData itemGetApproachData = ((m_currIntent is UIIntentCustom uIIntentCustom) ? uIIntentCustom.GetClassParam<ItemGetApproachData>("ApproachGetDataInfo") : null);
		RiftUtils.StartRiftBattleSectionRaidNetTask(_1, _1, SweepSuccessCallBack, itemGetApproachData);
	}

	private void SweepSuccessCallBack()
	{
		EnablePipelineStateMask(PipeLineStateMaskType.ScetionRaid);
		StartUpdatePipeLine();
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}
}
