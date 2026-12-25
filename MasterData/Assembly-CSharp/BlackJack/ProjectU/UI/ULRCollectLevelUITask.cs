using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ULRCollectLevelUITask(string p1) : UITask(typeof(ULRCollectLevelUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		SelectCatalogue
	}

	private static string ParamKey_ActivityInfo = "ActivityInfo";

	private static string ParamKey_SettingId = "SettingId";

	private static string ParamKey_BoxId = "BoxId";

	private static string ParamKey_SelectCatalogueId = "SelectCatalogueId";

	private ULRCollectLevelUIController m_mainCtrl;

	private ILBOperationalActivityBase m_activityInfo;

	private int m_settingId;

	private int m_boxId;

	private int m_selectCatalogueId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ULRCollectLevelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MidAutumn_ABS/Mid2024AutumnUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ULRCollectLevelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectLevelUIController"),
			m_ctrlName = "ULRCollectLevelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ULRCollectLevelUITask StartUITaskByActivityId(int p1, UIIntent p2, int p3 = 0, Action p4 = null)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p1);
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p1);
		int boxIdByUnrealSeaSettingId = ULRCollectLevelUtils.GetBoxIdByUnrealSeaSettingId(unrealSeaSettingIdByActivityId);
		if (iLBOperationalActivityBase != null && unrealSeaSettingIdByActivityId != 0 && boxIdByUnrealSeaSettingId != 0)
		{
			return StartUITask(boxIdByUnrealSeaSettingId, unrealSeaSettingIdByActivityId, iLBOperationalActivityBase, p2, p3, p4);
		}
		return null;
	}

	public static ULRCollectLevelUITask StartUITaskByUnrealSeaSettingId(int p1, UIIntent p2, int p3 = 0, Action p4 = null)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1);
		if (configDataUnrealSeaSetting == null)
		{
			return null;
		}
		int activityID = configDataUnrealSeaSetting.ActivityID;
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(activityID);
		int boxIdByUnrealSeaSettingId = ULRCollectLevelUtils.GetBoxIdByUnrealSeaSettingId(p1);
		if (iLBOperationalActivityBase != null && boxIdByUnrealSeaSettingId != 0)
		{
			return StartUITask(boxIdByUnrealSeaSettingId, p1, iLBOperationalActivityBase, p2, p3, p4);
		}
		return null;
	}

	public static ULRCollectLevelUITask StartUITaskByBoxId(int p1, UIIntent p2, int p3 = 0, Action p4 = null)
	{
		ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(p1);
		if (configDataULRBoxInfo == null)
		{
			return null;
		}
		int relatedUnrealSeaSetting = configDataULRBoxInfo.GetRelatedUnrealSeaSetting();
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(relatedUnrealSeaSetting);
		if (configDataUnrealSeaSetting == null)
		{
			return null;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(configDataUnrealSeaSetting.ActivityID);
		if (iLBOperationalActivityBase != null)
		{
			return StartUITask(p1, relatedUnrealSeaSetting, iLBOperationalActivityBase, p2, p3, p4);
		}
		return null;
	}

	public static ULRCollectLevelUITask StartUITask(int p1, int p2, ILBOperationalActivityBase p3, UIIntent p4, int p5 = 0, Action p6 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p4, typeof(ULRCollectLevelUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, p3);
		uIIntentReturnable.SetParam(ParamKey_BoxId, p1);
		uIIntentReturnable.SetParam(ParamKey_SettingId, p2);
		uIIntentReturnable.SetParam(ParamKey_SelectCatalogueId, p5);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p6) as ULRCollectLevelUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.EventOnLevelItemClick -= OnFightButtonClick;
			m_mainCtrl.EventOnCatalogueClick -= OnCatalogueItemClick;
		}
		base.OnStop();
		UnRegisterNetEvent();
	}

	protected override void OnPause()
	{
		base.OnPause();
		UnRegisterNetEvent();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ULRCollectLevelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.EventOnLevelItemClick += OnFightButtonClick;
			m_mainCtrl.EventOnCatalogueClick += OnCatalogueItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_boxId, m_settingId, m_selectCatalogueId, m_activityInfo);
		}
		m_mainCtrl.UpdatePanel(m_selectCatalogueId);
		m_mainCtrl.UpdateRedPoint((m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume) && m_selectCatalogueId != 0);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SelectCatalogue))
		{
			EnableUIInput(p1: false, p2: false);
			m_mainCtrl.SetCatalogueItemToCenter(m_selectCatalogueId, () =>
			{
				EnableUIInput(p1: true, p2: true);
			});
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_selectCatalogueId == 0)
			{
				m_mainCtrl.HideCatalogueList();
				PostDelayTicksExecuteAction(m_mainCtrl.PlayShowUIState, 1uL);
			}
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		int dayOfYear = UnnaturalTimeCalculator._0024bNb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024yaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("ULRCollectLevelUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnCatalogueItemClick(int p1)
	{
		Debug.Log("ULRCollectLevelUITask.OnCatalogueItemClick");
		if (m_selectCatalogueId != 0)
		{
			if (!m_mainCtrl.GetSelectCatalogueItem(m_selectCatalogueId).IsDetailPanelShow)
			{
				EnableUIInput(p1: false, p2: false);
				m_mainCtrl.SetCatalogueItemToCenter(m_selectCatalogueId, () =>
				{
					EnableUIInput(p1: true, p2: true);
				});
			}
			PlayUIProcess(m_mainCtrl.GetCatalogueItemShowOrCloseUIProcess(m_selectCatalogueId));
			m_selectCatalogueId = 0;
		}
		else if (UnRealSeaUtil.CheckSectionOpen(m_activityInfo._0024eke(), p1, p3: true))
		{
			EnablePipelineStateMask(PipeLineStateMaskType.SelectCatalogue);
			m_selectCatalogueId = p1;
			StartUpdatePipeLine();
		}
	}

	private void OnFightButtonClick(bool p1, int p2, int p3, int p4)
	{
		Debug.Log("ULRCollectLevelUITask.OnFightButtonClick");
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(m_activityInfo._0024eke());
		if (activityInfo == null || !activityInfo._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		else if (p1)
		{
			DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p3).DialogId, DialogCallType.Normal, (int num) =>
			{
				OnDlgEnd(p3);
			});
			OnDialogShow();
		}
		else
		{
			int p5 = m_activityInfo._0024eke();
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p4);
			new UnRealSeaBattleReqNetTask(p5, configDataUnrealSeaLevelInfo).Start();
		}
	}

	private void RegisterNetEvent()
	{
		m_playerContext.EventOnUnrealSeaBattleStartAck += OnBattleStart;
	}

	private void UnRegisterNetEvent()
	{
		m_playerContext.EventOnUnrealSeaBattleStartAck -= OnBattleStart;
	}

	private void OnBattleStart(int p1, int p2, int p3)
	{
		int[] array = GameStaticVar.gamePlayer._0024lKd();
		array[3] = 1;
		GameStaticVar.gamePlayer._0024LKd(BattleType.BattleType_UnrealSea, array);
	}

	public void OnDlgEnd(int p1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(m_activityInfo._0024eke(), p1);
		unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = OnGetRwdAck;
		unRealSeaDialogueFinishNetTask.Start();
	}

	private void OnGetRwdAck(int p1, int p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			return;
		}
		if (p3.Count > 0)
		{
			ShowRewardUITask.StartUITask(p3);
		}
		OnDlgActionFinish(p2);
	}

	private void OnDlgActionFinish(int p1)
	{
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p1);
		if (configDataUnrealSeaDialogSectionInfo != null && configDataUnrealSeaDialogSectionInfo.CutInVideoId != 0)
		{
			ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaDialogSectionInfo.CutInVideoId);
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
		}
		StartUpdatePipeLine();
	}

	private void OnDialogShow()
	{
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_activityInfo = uIIntentCustom.GetClassParam<ILBOperationalActivityBase>(ParamKey_ActivityInfo);
			m_boxId = uIIntentCustom.GetStructParam<int>(ParamKey_BoxId);
			m_settingId = uIIntentCustom.GetStructParam<int>(ParamKey_SettingId);
			m_selectCatalogueId = uIIntentCustom.GetStructParam<int>(ParamKey_SelectCatalogueId);
			ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
			if (!string.IsNullOrEmpty(configDataUnrealSeaSetting.PrefabResPath))
			{
				m_layerDescArray[0].m_layerResPath = configDataUnrealSeaSetting.PrefabResPath;
			}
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

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_Yunjieyuedi");
	}
}
