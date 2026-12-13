using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ULRCollectLevelUITask(string _1) : UITask(typeof(ULRCollectLevelUITask).Name)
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

	public static ULRCollectLevelUITask StartUITaskByActivityId(int _1, UIIntent _1, int _1 = 0, Action _1 = null)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(_1);
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		int boxIdByUnrealSeaSettingId = ULRCollectLevelUtils.GetBoxIdByUnrealSeaSettingId(unrealSeaSettingIdByActivityId);
		if (iLBOperationalActivityBase != null && unrealSeaSettingIdByActivityId != 0 && boxIdByUnrealSeaSettingId != 0)
		{
			return StartUITask(boxIdByUnrealSeaSettingId, unrealSeaSettingIdByActivityId, iLBOperationalActivityBase, _1, _1, _1);
		}
		return null;
	}

	public static ULRCollectLevelUITask StartUITaskByUnrealSeaSettingId(int _1, UIIntent _1, int _1 = 0, Action _1 = null)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		if (configDataUnrealSeaSetting == null)
		{
			return null;
		}
		int activityID = configDataUnrealSeaSetting.ActivityID;
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(activityID);
		int boxIdByUnrealSeaSettingId = ULRCollectLevelUtils.GetBoxIdByUnrealSeaSettingId(_1);
		if (iLBOperationalActivityBase != null && boxIdByUnrealSeaSettingId != 0)
		{
			return StartUITask(boxIdByUnrealSeaSettingId, _1, iLBOperationalActivityBase, _1, _1, _1);
		}
		return null;
	}

	public static ULRCollectLevelUITask StartUITaskByBoxId(int _1, UIIntent _1, int _1 = 0, Action _1 = null)
	{
		ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(_1);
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
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(configDataUnrealSeaSetting.ActivityID);
		if (iLBOperationalActivityBase != null)
		{
			return StartUITask(_1, relatedUnrealSeaSetting, iLBOperationalActivityBase, _1, _1, _1);
		}
		return null;
	}

	public static ULRCollectLevelUITask StartUITask(int _1, int _1, ILBOperationalActivityBase _1, UIIntent _1, int _1 = 0, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ULRCollectLevelUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, _1);
		uIIntentReturnable.SetParam(ParamKey_BoxId, _1);
		uIIntentReturnable.SetParam(ParamKey_SettingId, _1);
		uIIntentReturnable.SetParam(ParamKey_SelectCatalogueId, _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as ULRCollectLevelUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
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
			EnableUIInput(false, false);
			m_mainCtrl.SetCatalogueItemToCenter(m_selectCatalogueId, () =>
			{
				EnableUIInput(true, true);
			});
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_selectCatalogueId == 0)
			{
				m_mainCtrl.HideCatalogueList();
				PostDelayTicksExecuteAction(m_mainCtrl.PlayShowUIState, 1uL);
			}
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		int dayOfYear = UnnaturalTimeCalculator._0024vMb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024wzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("ULRCollectLevelUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnCatalogueItemClick(int _1)
	{
		Debug.Log("ULRCollectLevelUITask.OnCatalogueItemClick");
		if (m_selectCatalogueId != 0)
		{
			if (!m_mainCtrl.GetSelectCatalogueItem(m_selectCatalogueId).IsDetailPanelShow)
			{
				EnableUIInput(false, false);
				m_mainCtrl.SetCatalogueItemToCenter(m_selectCatalogueId, () =>
				{
					EnableUIInput(true, true);
				});
			}
			PlayUIProcess(m_mainCtrl.GetCatalogueItemShowOrCloseUIProcess(m_selectCatalogueId));
			m_selectCatalogueId = 0;
		}
		else if (UnRealSeaUtil.CheckSectionOpen(m_activityInfo._0024pIe(), _1, _1: true))
		{
			EnablePipelineStateMask(PipeLineStateMaskType.SelectCatalogue);
			m_selectCatalogueId = _1;
			StartUpdatePipeLine();
		}
	}

	private void OnFightButtonClick(bool _1, int _1, int _1, int _1)
	{
		Debug.Log("ULRCollectLevelUITask.OnFightButtonClick");
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(m_activityInfo._0024pIe());
		if (activityInfo == null || !activityInfo._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		else if (_1)
		{
			DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1).DialogId, DialogCallType.Normal, delegate
			{
				OnDlgEnd(_1);
			});
			OnDialogShow();
		}
		else
		{
			int num = m_activityInfo._0024pIe();
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
			new UnRealSeaBattleReqNetTask(num, configDataUnrealSeaLevelInfo).Start();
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

	private void OnBattleStart(int _1, int _1, int _1)
	{
		int[] array = GameStaticVar.gamePlayer._0024jJd();
		array[3] = 1;
		GameStaticVar.gamePlayer._0024JJd(BattleType.BattleType_UnrealSea, array);
	}

	public void OnDlgEnd(int _1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(m_activityInfo._0024pIe(), _1);
		unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = OnGetRwdAck;
		unRealSeaDialogueFinishNetTask.Start();
	}

	private void OnGetRwdAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
			return;
		}
		if (_1.Count > 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		OnDlgActionFinish(_1);
	}

	private void OnDlgActionFinish(int _1)
	{
		ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_Yunjieyuedi");
	}
}
