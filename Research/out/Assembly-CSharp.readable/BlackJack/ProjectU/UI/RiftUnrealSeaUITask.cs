using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class RiftUnrealSeaUITask(string p1) : UITask(typeof(RiftUnrealSeaUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		SelectCatalogue
	}

	private static string ParamKey_ActivityInfo = "ActivityInfo";

	private static string ParamKey_RiftUnrealSeaId = "RiftUnrealSeaId";

	private static string ParamKey_SelectChapterId = "SelectChapterId";

	private static string ParamKey_SelectLevelId = "SelectLevelId";

	private RiftUnrealSeaUIController m_mainCtrl;

	private ILBOperationalActivityBase m_activityInfo;

	private int m_riftUnrealSeaId;

	private int m_selectChapterId;

	private int m_selectLevelId;

	private int m_totalAchCount;

	private int m_compAchCount;

	private List<int> m_selectLevelList = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RiftUnrealSeaUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/HuanShenJieUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RiftUnrealSeaUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RiftUnrealSeaUIController"),
			m_ctrlName = "RiftUnrealSeaUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RiftUnrealSeaUITask StartUITaskByActivityId(int p1, UIIntent p2, int p3 = 0, Action p4 = null)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p1);
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = GameStaticVar.gamePlayer._0024wXD();
		int num = 0;
		if (configDataRiftUnrealSeaInfo != null)
		{
			num = configDataRiftUnrealSeaInfo.ID;
		}
		if (iLBOperationalActivityBase != null && num != 0)
		{
			return StartUITask(num, iLBOperationalActivityBase, p2, p3, 0, p4);
		}
		return null;
	}

	public static RiftUnrealSeaUITask StartUITaskByUnrealSeaSettingId(int p1, UIIntent p2, int p3 = 0, int p4 = 0, Action p5 = null)
	{
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaInfo(p1);
		if (configDataRiftUnrealSeaInfo == null)
		{
			return null;
		}
		int activityID = configDataRiftUnrealSeaInfo.ActivityID;
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(activityID);
		if (iLBOperationalActivityBase != null)
		{
			return StartUITask(p1, iLBOperationalActivityBase, p2, p3, p4, p5);
		}
		return null;
	}

	public static RiftUnrealSeaUITask StartUITask(int p1, ILBOperationalActivityBase p2, UIIntent p3, int p4 = 0, int p5 = 0, Action p6 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(RiftUnrealSeaUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, p2);
		uIIntentReturnable.SetParam(ParamKey_RiftUnrealSeaId, p1);
		uIIntentReturnable.SetParam(ParamKey_SelectChapterId, p4);
		uIIntentReturnable.SetParam(ParamKey_SelectLevelId, p5);
		EquipSeparatorWrapper.SendEnterEquipSeparator(ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaInfo(p1).EquipSeparatorType);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p6) as RiftUnrealSeaUITask;
	}

	public static bool HasRedPoint(int p1)
	{
		if (StrangeMazeUtil.HasExchangeNewGood(p1))
		{
			return true;
		}
		foreach (ConfigDataRiftUnrealSeaChapterInfo value in ConfigDataLoader.Instance.GetAllConfigDataRiftUnrealSeaChapterInfo().Values)
		{
			ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaInfo(value.EntryId);
			if (configDataRiftUnrealSeaInfo != null && value.EntryId == configDataRiftUnrealSeaInfo.ActivityID)
			{
				bool flag = RiftUnrealSeaUtil.IsChapterUnlock(p1, value.ID);
				bool flag2 = RiftUnrealSeaUtil.IsChapterPass(value.ID);
				if (flag && !flag2)
				{
					return true;
				}
			}
		}
		return false;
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
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", null);
			m_mainCtrl.SetButtonClickListener("m_activityJumpButton", null);
			m_mainCtrl.SetButtonClickListener("m_yongbingButton", null);
			m_mainCtrl.SetButtonClickListener("m_yongbingBgButton", null);
			m_mainCtrl.SetButtonClickListener("m_shopButton", null);
			m_mainCtrl.SetButtonClickListener("m_reviewButton", null);
			m_mainCtrl.EventOnLevelItemClick -= OnFightButtonClick;
			m_mainCtrl.EventOnChapterClick -= OnChapterItemClick;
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
			m_mainCtrl = m_uiCtrlArray[0] as RiftUnrealSeaUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipSeparatorButton", OnEquipSeparatorBtnClick);
			m_mainCtrl.SetButtonClickListener("m_activityJumpButton", OnActivityJumpClick);
			m_mainCtrl.SetButtonClickListener("m_yongbingButton", OnYongBingButtonClick);
			m_mainCtrl.SetButtonClickListener("m_shopButton", OnShopButtonClick);
			m_mainCtrl.SetButtonClickListener("m_reviewButton", OnReviewButtonClick);
			m_mainCtrl.EventOnLevelItemClick += OnFightButtonClick;
			m_mainCtrl.EventOnChapterClick += OnChapterItemClick;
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
			UpdateAchData();
		}
		m_selectLevelList.Clear();
		m_selectLevelList.AddRange(RiftUnrealSeaUtil.GetChapterLevelList(m_selectChapterId));
	}

	private void UpdateAchData()
	{
		m_totalAchCount = 0;
		m_compAchCount = 0;
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaInfo(m_riftUnrealSeaId);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		list.AddRange(configDataRiftUnrealSeaInfo.Chapters);
		list.AddRange(configDataRiftUnrealSeaInfo.HardChapters);
		list.AddRange(configDataRiftUnrealSeaInfo.RealChapters);
		foreach (int item in list)
		{
			ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(item);
			list2.AddRange(configDataRiftChapterInfo.RiftSectionIds);
		}
		List<int> list3 = GameStaticVar.gamePlayer._0024sKd();
		foreach (int item2 in list2)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(item2);
			if (configDataRiftSectionInfo.RiftLevelId == 0)
			{
				continue;
			}
			ConfigDataRiftLevelInfo configDataRiftLevelInfo = ConfigDataLoader.Instance.GetConfigDataRiftLevelInfo(configDataRiftSectionInfo.RiftLevelId);
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataRiftLevelInfo.BattleSceneId);
			m_totalAchCount += configDataBattleSceneInfo.BattleAchievementIds.Count;
			foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
			{
				if (list3.Contains(battleAchievementId))
				{
					m_compAchCount++;
				}
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_riftUnrealSeaId, m_selectChapterId, m_activityInfo);
		}
		m_mainCtrl.UpdatePanel(m_activityInfo._0024eke(), m_riftUnrealSeaId, m_selectChapterId, m_selectLevelId, m_selectLevelList, m_totalAchCount, m_compAchCount, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		m_mainCtrl.UpdateRedPoint((m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume) && m_selectChapterId != 0);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SelectCatalogue))
		{
			EnableUIInput(p1: false, p2: false);
			m_mainCtrl.SetChapterItemToCenter(m_selectChapterId, () =>
			{
				EnableUIInput(p1: true, p2: true);
			});
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_selectChapterId == 0)
			{
				m_mainCtrl.HideCatalogueList();
				PostDelayTicksExecuteAction(m_mainCtrl.PlayShowUIState, 1uL);
			}
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void PostUpdateView()
	{
		m_selectLevelId = 0;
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
		Debug.Log("RiftUnrealSeaUITask.OnBackButtonClick");
		ReturnPrevUITask((bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnChapterItemClick(int p1)
	{
		Debug.Log("RiftUnrealSeaUITask.OnChapterItemClick");
		if (m_selectChapterId == p1)
		{
			m_selectChapterId = 0;
			StartUpdatePipeLine();
		}
		else if (RiftUnrealSeaUtil.IsChapterUnlock(m_activityInfo._0024eke(), p1, p3: true))
		{
			EnablePipelineStateMask(PipeLineStateMaskType.SelectCatalogue);
			m_selectChapterId = p1;
			StartUpdatePipeLine();
		}
	}

	private void OnFightButtonClick(int p1, int p2, int p3)
	{
		Debug.Log("RiftUnrealSeaUITask.OnFightButtonClick");
		if (m_activityInfo == null || !m_activityInfo._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		int p4 = 0;
		GameStaticVar.gamePlayer._0024xXD(p3, out p4);
		if (p4 != 0)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p4);
			return;
		}
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p3);
		if (configDataRiftSectionInfo.RiftLevelId == 0)
		{
			Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_Rift, p3);
		}
		else if (configDataRiftSectionInfo.RiftLevelInfo == null || !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId))
		{
			Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_Rift, p3);
			BattleStaticVar.PreIntent = m_currIntent;
		}
	}

	private void OnShopButtonClick(UIControllerBase p1)
	{
		Debug.Log("RiftUnrealSeaUITask.OnShopButtonClick");
		int? storeId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(m_activityInfo._0024eke());
		if (!storeId.HasValue)
		{
			Debug.LogError("ActivityStoreExchangeUITask storeId is null !");
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			ActivityStoreExchangeUITask.StartTask(storeId.Value, m_currIntent, () =>
			{
				Pause();
				UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
			});
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("RiftUnrealSeaUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_RiftUnrealSea);
	}

	private void OnEquipSeparatorBtnClick(UIControllerBase p1)
	{
		Debug.Log("RiftUnrealSeaUITask.OnEquipSeparatorBtnClick");
		if (m_activityInfo._0024jke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		EquipSeparatorMainUITask.StartUITask(ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaInfo(m_riftUnrealSeaId).EquipSeparatorType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnReviewButtonClick(UIControllerBase p1)
	{
		Debug.Log("RiftUnrealSeaUITask.OnReviewButtonClick");
		ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaInfo(m_riftUnrealSeaId);
		ConfigDataRiftBookInfo configDataRiftBookInfo = ConfigDataLoader.Instance.GetConfigDataRiftBookInfo(configDataRiftUnrealSeaInfo.RiftReviewBookId);
		if (configDataRiftBookInfo != null)
		{
			RiftUITask.StartTask(m_currIntent, configDataRiftBookInfo.Chapters.get_Item(0), () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(RiftUITask));
				Pause();
			});
		}
	}

	private void OnYongBingButtonClick(UIControllerBase p1)
	{
		Debug.Log("RiftUnrealSeaUITask.OnYongBingButtonClick");
		RiftYongBingPanelUITask.StartUITask(new Vector2(0.3f, -1.3f), m_mainCtrl.m_yongbingButton.gameObject);
	}

	private void OnActivityJumpClick(UIControllerBase p1)
	{
		Debug.Log("RiftUnrealSeaUITask.OnActivityJumpClick");
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_RiftNewChapter);
		if (iLBOperationalActivityBase != null)
		{
			OperateActivityUITask.StartTask(m_currIntent, iLBOperationalActivityBase, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(OperateActivityUITask));
				Pause();
			});
		}
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.Rift_OnSectionTypeDialogEnd, OnDialogEnd);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Rift_OnSectionTypeDialogEnd, OnDialogEnd);
	}

	private void OnDialogEnd()
	{
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_activityInfo = uIIntentCustom.GetClassParam<ILBOperationalActivityBase>(ParamKey_ActivityInfo);
			m_riftUnrealSeaId = uIIntentCustom.GetStructParam<int>(ParamKey_RiftUnrealSeaId);
			m_selectChapterId = uIIntentCustom.GetStructParam<int>(ParamKey_SelectChapterId);
			m_selectLevelId = uIIntentCustom.GetStructParam<int>(ParamKey_SelectLevelId);
			ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_riftUnrealSeaId);
			if (!string.IsNullOrEmpty(configDataUnrealSeaSetting.PrefabResPath))
			{
				m_layerDescArray[0].m_layerResPath = configDataUnrealSeaSetting.PrefabResPath;
			}
			ConfigDataRiftUnrealSeaInfo configDataRiftUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataRiftUnrealSeaInfo(m_riftUnrealSeaId);
			if (configDataRiftUnrealSeaInfo.PrefabPath != string.Empty)
			{
				m_layerDescArray[0].m_layerResPath = configDataRiftUnrealSeaInfo.PrefabPath;
			}
			uIIntentCustom.SetParam(ParamKey_SelectLevelId, 0);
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
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_HuanShenJie");
	}
}
