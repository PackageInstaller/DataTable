using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class SoulArrangeUITask(string p1) : UITask(typeof(SoulArrangeUITask).Name)
{
	public enum PipeLineStateMaskType
	{
		SoulInsert
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulArrangeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/SoulArrangeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulArrangeUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulArrangeUIController"),
			m_ctrlName = "SoulArrangeUIController"
		}
	};

	public SoulArrangeUIController m_mainCtrl;

	private bool m_openDissolve;

	public const string ParamKeyWeaponInfo = "WeaponInfo";

	public const string ParamKeySlotIndex = "SlotIndex";

	public const string ParamChrList = "CharLst";

	public const string ParamOpenDissolve = "OpenDissolve";

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulArrangeUITask StartTask(UIIntent p1, bool p2 = false, bool p3 = true, Action<bool> p4 = null)
	{
		AudioPlayUtility.PlaySoundIndependently("UI_Character_BingRen_ZhuhunWin_Open");
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SoulArrangeUITask).Name);
		uIIntentReturnable.SetParam("CharLst", p3);
		uIIntentReturnable.SetParam("OpenDissolve", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4) is SoulArrangeUITask result))
		{
			Debug.LogError("start SoulArrangeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		RegisterEvent();
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
		RegisterEvent();
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	private void ExtractParam(UIIntent p1)
	{
		if (p1 is UIIntentCustom)
		{
			m_openDissolve = ((UIIntentCustom)p1).GetStructParam<bool>("OpenDissolve");
			((UIIntentCustom)p1).RemoveParam("OpenDissolve");
		}
	}

	public void RegisterEvent()
	{
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		PlayerContext.EventOnPlayerInfoInitEnd += PlayerContext_OnPlayerInfoInitEnd;
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnItemChangeCb);
		PlayerContext.EventOnSetItemPreDiscardAck += PlayerContext_OnSetItemPreDiscardAck;
		PlayerContext.EventOnLockItemAck += PlayerContext_OnSetItemLockAck;
		PlayerContext.EventOnSoulLabelAck += PlayerContext_OnSoulLabelAck;
	}

	public void UnRegisterEvent()
	{
		PlayerContext.EventOnSetItemPreDiscardAck -= PlayerContext_OnSetItemPreDiscardAck;
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnItemChangeCb);
		PlayerContext.EventOnPlayerInfoInitEnd -= PlayerContext_OnPlayerInfoInitEnd;
		PlayerContext.EventOnLockItemAck -= PlayerContext_OnSetItemLockAck;
		PlayerContext.EventOnSoulLabelAck -= PlayerContext_OnSoulLabelAck;
	}

	private void PlayerContext_OnPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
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
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (BagItem item in m_playerContext.GamePlayer._0024Tud<BagItem>(ItemType.ItemType_Soul))
		{
			CollectSprite(list, UIUtility.GetItemIcon(item.m_itemId, item.m_type));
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

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBackCb -= SoulInsetUIController_OnBack;
			Singleton<FunctionOpenManager>.Instance.DelTaskFromOpenManager(m_mainCtrl.gameObject);
			m_mainCtrl.EventOnLockCb -= SoulArrangeCtrl_OnLock;
			m_mainCtrl.EventOnDiscardCb -= SoulArrangeCtrl_OnDiscard;
			m_mainCtrl.EventOnLabelCb -= SoulArrangeCtrl_OnLabel;
			SoulArrangeUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnWatchSoulGetApproach = (Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>)Delegate.Remove(mainCtrl.EventOnWatchSoulGetApproach, new Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>(OnWatchSoulGetApproach));
		}
		base.ClearAllContextAndRes();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulArrangeUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnBackCb += SoulInsetUIController_OnBack;
				m_mainCtrl.SetButtonClickListener("m_ExplainButton", SoulArrangeCtrl_OnExplain);
				m_mainCtrl.SetButtonClickListener("m_managePlanBtn", SoulArrangeCtrl_OnPlanManage);
				m_mainCtrl.SetButtonClickListener("m_mergeButton", OnMerge);
				m_mainCtrl.SetButtonClickListener("m_dissolveButton", OnDissolve);
				m_mainCtrl.SetButtonClickListener("m_storeButton", OnStore);
				m_mainCtrl.SetButtonClickListener("m_refineButton", OnRefine);
				m_mainCtrl.BelongTask = this;
				m_mainCtrl.EventOnLockCb += SoulArrangeCtrl_OnLock;
				m_mainCtrl.EventOnDiscardCb += SoulArrangeCtrl_OnDiscard;
				m_mainCtrl.EventOnLabelCb += SoulArrangeCtrl_OnLabel;
				m_mainCtrl.EventOnSavePlanCb += SoulArrangeCtrlSavePlan;
				m_mainCtrl.EventOnImportFilterPlanCb += soulArrangeCtrlImportPlan;
				SoulArrangeUIController mainCtrl = m_mainCtrl;
				mainCtrl.EventOnWatchSoulGetApproach = (Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>)Delegate.Combine(mainCtrl.EventOnWatchSoulGetApproach, new Action<ConfigDataSoulSuitInfo, List<SoulItemInfo>>(OnWatchSoulGetApproach));
				Singleton<FunctionOpenManager>.Instance.AddTaskToOpenManager(m_mainCtrl.gameObject);
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom)
		{
			SoulIntensifyUITask.UpdateSoulLvLimit();
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				m_mainCtrl.UpdateView();
				Singleton<FunctionOpenManager>.Instance.RefreshUI(m_mainCtrl.gameObject.name);
			}
			else
			{
				m_mainCtrl.UpdateView(p1: false);
			}
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		if (m_openDissolve && m_mainCtrl != null)
		{
			m_openDissolve = false;
			OnDissolve(null);
		}
	}

	private void PlayerContext_OnSetItemPreDiscardAck(int p1, IEnumerable<long> p2, bool p3)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateButtonGroupState();
			m_mainCtrl.UpdateFilterPlansTogglePlanel();
		}
	}

	private void PlayerContext_OnSetItemLockAck(int p1, IEnumerable<long> p2)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateFilterPlansTogglePlanel();
		}
	}

	private void PlayerContext_OnSoulLabelAck(int p1, int p2, IEnumerable<long> p3)
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateFilterPlansTogglePlanel();
		}
	}

	private void SoulInsetUIController_OnBack()
	{
		m_mainCtrl.CleanCache();
		Pause();
		ReturnPrevUITask();
	}

	private void SoulArrangeCtrl_OnExplain(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_SoulArrage);
	}

	private void soulArrangeCtrlImportPlan(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			CommonUtility.ShowErrorCodeStringInfo(9025);
			return;
		}
		SoulFilterPlanGetExportInfoNetWork soulFilterPlanGetExportInfoNetWork = new SoulFilterPlanGetExportInfoNetWork(p1);
		soulFilterPlanGetExportInfoNetWork.EventOnStop += (Task task) =>
		{
			SoulFilterPlanGetExportInfoNetWork soulFilterPlanGetExportInfoNetWork2 = task as SoulFilterPlanGetExportInfoNetWork;
			if (soulFilterPlanGetExportInfoNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(soulFilterPlanGetExportInfoNetWork2.Result);
			}
			else
			{
				SoulFilterPlanImportUITask.StartUITask(m_currIntent, soulFilterPlanGetExportInfoNetWork2.PlayerInfo, soulFilterPlanGetExportInfoNetWork2.SharePlans);
			}
		};
		soulFilterPlanGetExportInfoNetWork.Start();
	}

	private void SoulArrangeCtrl_OnPlanRecommand(UIControllerBase p1)
	{
	}

	private void SoulArrangeCtrl_OnPlanManage(UIControllerBase p1)
	{
		int p2 = ((m_mainCtrl.SelectFilterPlansIdx.Count > 0) ? m_mainCtrl.SelectFilterPlansIdx.get_Item(m_mainCtrl.SelectFilterPlansIdx.Count - 1) : 0);
		SoulFilterPlanManageUITask.StartUITask(m_currIntent, ENSoulFilterPlanManageUITaskView.plans, null, p2);
	}

	private void SoulArrangeCtrlSavePlan(SoulFilterPlanUIData p1)
	{
		if (!SoulFilterPlanFilterUIUtil.IsSoulFilterPlanFull(1))
		{
			SoulFilterPlanManageUITask.StartUITask(m_currIntent, ENSoulFilterPlanManageUITaskView.savePlan, p1);
		}
	}

	private void OnDissolve(UIControllerBase p1)
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulDecompose))
		{
			SoulDissolveUITask.StartTask(CurrentIntent);
		}
	}

	private void OnMerge(UIControllerBase p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulMerge) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulRemakeFunc))
		{
			return;
		}
		SoulMergeUITask.StartTask(CurrentIntent, SoulMergeUITask.SoulMergeUIType.Merge, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnRefine(UIControllerBase p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_SoulPropRefine) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_SoulPropRefine))
		{
			return;
		}
		SoulPropRefineUITask.StartTask(0L, CurrentIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnStore(UIControllerBase p1)
	{
		StoreUITask.StartUITask(StoreId.StoreId_SoulStone, () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(StoreUITask));
			Pause();
		}, CurrentIntent);
	}

	private void SoulArrangeCtrl_OnLock(bool p1)
	{
		List<long> selIds = m_mainCtrl.GetSelIds;
		if (selIds == null || selIds.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulArrangeTip1);
			return;
		}
		if (!m_playerContext.GamePlayer._0024GID(selIds, p1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulArrangeTip7);
			return;
		}
		MessageBox.Show(p1 ? StringTableId.StringTableId_SoulArrangeTip13 : StringTableId.StringTableId_SoulArrangeTip14, () =>
		{
			StartLockNetTask(selIds, p1);
		}, null);
	}

	private void StartLockNetTask(List<long> p1, bool p2)
	{
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(p1, p2);
		itemLockNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLockNetTask { IsNetworkError: false } itemLockNetTask2)
			{
				if (itemLockNetTask2.Result == 0)
				{
					BagUtilty.ShowLockTip(ItemType.ItemType_Soul, p2);
					m_mainCtrl.CancelAllItem();
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemLockNetTask2.Result);
					StartUpdatePipeLine();
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		itemLockNetTask.Start();
	}

	private void SoulArrangeCtrl_OnDiscard(bool p1)
	{
		List<long> selIds = m_mainCtrl.GetSelIds;
		if (selIds == null || selIds.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulArrangeTip1);
			return;
		}
		if (!m_playerContext.GamePlayer._0024cjD(selIds, p1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulArrangeTip6);
			return;
		}
		MessageBox.Show(p1 ? StringTableId.StringTableId_SoulArrangeTip11 : StringTableId.StringTableId_SoulArrangeTip12, () =>
		{
			StartDiscardNetTask(selIds, p1);
		}, null);
	}

	private void StartDiscardNetTask(List<long> p1, bool p2)
	{
		ItemDiscardNetTask itemDiscardNetTask = new ItemDiscardNetTask(p1, p2);
		itemDiscardNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemDiscardNetTask { IsNetworkError: false } itemDiscardNetTask2)
			{
				if (itemDiscardNetTask2.Result == 0)
				{
					TipWindowUITask.ShowTipWindow(itemDiscardNetTask2.m_isDiscard ? ConfigDataUtils._0024thb(StringTableId.StringTableId_BagDisCardTip1) : ConfigDataUtils._0024thb(StringTableId.StringTableId_BagDisCardTip2));
					m_mainCtrl.CancelAllItem();
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemDiscardNetTask2.Result);
					StartUpdatePipeLine();
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		itemDiscardNetTask.Start();
	}

	private void SoulArrangeCtrl_OnLabel(int p1)
	{
		List<long> getSelIds = m_mainCtrl.GetSelIds;
		if (getSelIds == null || getSelIds.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulArrangeTip1);
			return;
		}
		ItemLabelNetTask itemLabelNetTask = new ItemLabelNetTask(getSelIds, p1);
		itemLabelNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLabelNetTask { IsNetworkError: false } itemLabelNetTask2)
			{
				if (itemLabelNetTask2.Result == 0)
				{
					TipWindowUITask.ShowTipWindow((p1 != 0) ? StringTableId.StringTableId_SoulArrangeTip5 : StringTableId.StringTableId_SoulArrangeTip15);
					m_mainCtrl.CancelAllItem();
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemLabelNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		itemLabelNetTask.Start();
	}

	private void OnItemChangeCb()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateButtonGroupState();
			m_mainCtrl.RefreshFilterContent();
		}
	}

	private void OnWatchSoulGetApproach(ConfigDataSoulSuitInfo p1, List<SoulItemInfo> p2)
	{
		TongHunGetApproachUITask.StartUITask(p1, CurrentIntent, p2);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Character_0");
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
