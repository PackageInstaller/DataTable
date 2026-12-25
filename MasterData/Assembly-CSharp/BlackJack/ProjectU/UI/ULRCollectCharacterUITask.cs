using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ULRCollectCharacterUITask(string p1) : UITask(typeof(ULRCollectCharacterUITask).Name)
{
	private static string ParamKey_BoxId = "BoxId";

	private static string ParamKey_LevelIdFormBattle = "LevelIdFormBattle";

	private int m_boxId;

	private int m_storyId;

	private int m_activityId;

	private int m_unrealSeaId;

	private int m_gaidenLevelId;

	private ULRCollectCharacterUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ULRCollectCharacterUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CollectionPrefab_ABS/CollectionEinherjarUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ULRCollectCharacterUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ULRCollectCharacterUIController"),
			m_ctrlName = "ULRCollectCharacterUIController"
		}
	};

	private int LevelIdFormBattle
	{
		get
		{
			if (m_currIntent is UIIntentCustom uIIntentCustom)
			{
				int structParam = uIIntentCustom.GetStructParam<int>(ParamKey_LevelIdFormBattle);
				uIIntentCustom.SetParam(ParamKey_LevelIdFormBattle, 0);
				return structParam;
			}
			return 0;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool IsOpen(int p1, bool p2 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_ULRCollectCharacter, out var _))
		{
			if (p2)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_ULRCollectCharacter);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_ULRCharacter, p2))
		{
			result = false;
		}
		ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(p1);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (configDataULRBoxInfo.BoxStory.BeginTime > currServerTime)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(7321, TipWindowUITask.TipType.Normal);
			}
			result = false;
		}
		return result;
	}

	public static ULRCollectCharacterUITask StartUITask(UIIntent p1, int p2, int p3 = 0)
	{
		if (!IsOpen(p2, p2: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(ULRCollectCharacterUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_BoxId, p2);
		uIIntentReturnable.SetParam(ParamKey_LevelIdFormBattle, p3);
		ULRCollectCharacterUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as ULRCollectCharacterUITask;
		if (obj == null)
		{
			Debug.LogError("start ULRCollectCharacterUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_pageTurnButton1", null);
			m_mainCtrl.SetButtonClickListener("m_pageTurnButton2", null);
			m_mainCtrl.EventOnLevelItemFightButtonClick -= OnFightButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ULRCollectCharacterUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_pageTurnButton1", OnPageTurnButtonClick);
			m_mainCtrl.SetButtonClickListener("m_pageTurnButton2", OnPageTurnButtonClick);
			m_mainCtrl.EventOnLevelItemFightButtonClick += OnFightButtonClick;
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
			ConfigDataULRBoxInfo configDataULRBoxInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(m_boxId);
			m_storyId = configDataULRBoxInfo.BoxStoryId;
			m_unrealSeaId = configDataULRBoxInfo.GetRelatedUnrealSeaSetting();
			ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_unrealSeaId);
			m_activityId = configDataUnrealSeaSetting.ActivityID;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_boxId, m_storyId, m_activityId, m_unrealSeaId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(LevelIdFormBattle);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("ULRCollectCharacterUITask.OnBackButtonClick");
		ReturnPrevUITask();
		Pause();
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("ULRCollectCharacterUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_ULRCollectCharacter);
	}

	private void OnPageTurnButtonClick(UIControllerBase p1)
	{
		Debug.Log("ULRCollectCharacterUITask.OnPageTurnButtonClick");
		PlayUIProcess(m_mainCtrl.GetPageTurnUIProcess());
	}

	private void OnFightButtonClick(bool p1, int p2, int p3, int p4)
	{
		Debug.Log("ULRCollectCharacterUITask.OnFightButtonClick");
		int p5 = 0;
		if (!GameStaticVar.gamePlayer._0024sae(m_activityId, p2, out p5))
		{
			TipWindowUITask.ShowTipWindow(p5, TipWindowUITask.TipType.Normal);
		}
		else if (p1)
		{
			ConfigDataUnrealSeaDialogSectionInfo configDataUnrealSeaDialogSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p3);
			if (configDataUnrealSeaDialogSectionInfo != null)
			{
				DialogUITask.StartDialogUITask(configDataUnrealSeaDialogSectionInfo.DialogId, DialogCallType.Normal, (int num) =>
				{
					UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(m_activityId, p3);
					unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = OnGetRwdAck;
					unRealSeaDialogueFinishNetTask.Start();
				});
			}
		}
		else
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p4);
			new UnRealSeaBattleReqNetTask(m_activityId, configDataUnrealSeaLevelInfo).Start();
		}
	}

	public void OnGetRwdAck(int p1, int p2, List<BagItem> p3)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = null;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_unrealSeaId);
		if (configDataUnrealSeaSetting.EndID == p2 && configDataUnrealSeaSetting.VideoEnd > 0)
		{
			configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaSetting.VideoEnd);
		}
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (p3.Count > 0)
				{
					ShowRewardUITask.StartUITask(p3);
				}
			});
		}
		else if (p3.Count > 0)
		{
			ShowRewardUITask.StartUITask(p3);
		}
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_boxId = uIIntentCustom.GetStructParam<int>(ParamKey_BoxId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
