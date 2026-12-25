using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DunHuangChapterUITask(string p1) : UITask(typeof(DunHuangChapterUITask).Name)
{
	[Flags]
	private enum StateMask
	{
		None = 0,
		Init = 2
	}

	private int m_currentChapterIndex = 1;

	private int m_currentStageIndex = 1;

	private DunHuangChapterUIController m_mainCtrl;

	private FillColorBGUIController m_bguiController;

	private FillColorShareUIController m_shareUIController;

	private StateMask m_stateMask;

	private static string InitStrKey = "InitStrKey";

	private static string s_unrealSeaInfoIdParam = "UnrealSeaInfoParam";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "DunHuangChapterUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangChapterUIPrefab.prefab",
			m_isUILayer = true,
			m_index = 0
		},
		new LayerDesc
		{
			m_layerName = "DunHuangChapterBGUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DunHuangPrefab_ABS/DunHuangBGUIPrefab.prefab",
			m_isUILayer = true,
			m_index = 1
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DunHuangChapterUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DunHuangChapterUIController"),
			m_ctrlName = "DunHuangChapterUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "DunHuangChapterBGUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FillColorBGUIController"),
			m_ctrlName = "FillColorBGUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DunHuangChapterUITask StartUITask(UIIntent p1, int p2 = 0, Action<bool> p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(DunHuangChapterUITask).Name);
		uIIntentReturnable.SetParam(InitStrKey, true);
		uIIntentReturnable.SetParam(s_unrealSeaInfoIdParam, p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3) is DunHuangChapterUITask result))
		{
			Debug.LogError("start DunHuangChapterUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_stateMask |= StateMask.Init;
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JiuSeLu");
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JiuSeLu");
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		if (MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as DunHuangChapterUIController;
			m_bguiController = m_uiCtrlArray[1] as FillColorBGUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackBtnClick);
			m_mainCtrl.SetButtonClickListener("m_firstChapter", OnFirstChapterBtnClick);
			m_mainCtrl.SetButtonClickListener("m_secondChapter", OnSecondChapterBtnClick);
			m_mainCtrl.SetButtonClickListener("m_thirdChapter", OnThirdChapterBtnClick);
			m_mainCtrl.EventOnStageBtnClick += OnChapterStageBtnClick;
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackBtnClick);
			m_mainCtrl.SetButtonClickListener("m_qiChengButton", OnQiChengBtnClick);
			m_mainCtrl.SetButtonClickListener("m_repairBtn", OnRepairBtnClick);
		}
		if (m_bguiController != null)
		{
			m_bguiController.Init(FillColorWallPaintingUIController.MuralMode.ChapterPreview);
		}
	}

	protected override void UpdateView()
	{
		GetPipeLineCtx();
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		if (uIIntentReturnable.GetStructParam<bool>(InitStrKey))
		{
			m_stateMask |= StateMask.Init;
			uIIntentReturnable.SetParam(InitStrKey, false);
		}
		if ((m_stateMask & StateMask.Init) != 0)
		{
			Debug.LogError("UpdateView Init");
			int structParam = uIIntentReturnable.GetStructParam<int>(s_unrealSeaInfoIdParam);
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(structParam);
			if (configDataUnrealSeaInfo != null && CheckLevel(configDataUnrealSeaInfo, p2: false))
			{
				DunHuangHelper.GetIndexByUnrealSeaInfoId(structParam, out m_currentChapterIndex, out m_currentStageIndex);
			}
			else
			{
				m_currentChapterIndex = 1;
				m_currentStageIndex = 1;
			}
		}
		m_stateMask = StateMask.None;
		m_mainCtrl.InitUIState();
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: true));
		RefreshChapterAndStageUI(m_currentChapterIndex, m_currentStageIndex, p3: true);
		m_bguiController.PlayCurrentMuralFillColorAnim();
	}

	private void OnBackBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnBackBtnClick");
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnFirstChapterBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnFirstChapterBtnClick");
		if (m_currentChapterIndex == 1)
		{
			return;
		}
		int p2 = 0;
		DunHuangHelper.GetFirstStageIndexByChapterIndex(1, out p2);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p2);
		if (configDataUnrealSeaInfo != null)
		{
			if (CheckLevel(configDataUnrealSeaInfo, p2: true))
			{
				RefreshChapterAndStageUI(1, DunHuangHelper.GetFirstStageIndexByChapterIndex(1, out p2));
			}
		}
		else
		{
			Debug.LogError("OnFirstChapterBtnClick can not find firstLevelConfig");
		}
	}

	private void OnSecondChapterBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnSecondChapterBtnClick");
		if (m_currentChapterIndex == 2)
		{
			return;
		}
		int p2 = 0;
		DunHuangHelper.GetFirstStageIndexByChapterIndex(2, out p2);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p2);
		if (configDataUnrealSeaInfo != null)
		{
			if (CheckLevel(configDataUnrealSeaInfo, p2: true))
			{
				RefreshChapterAndStageUI(2, DunHuangHelper.GetFirstStageIndexByChapterIndex(2, out p2));
			}
		}
		else
		{
			Debug.LogError("OnSecondChapterBtnClick can not find firstLevelConfig");
		}
	}

	private void OnThirdChapterBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnThirdChapterBtnClick");
		if (m_currentChapterIndex == 3)
		{
			return;
		}
		int p2 = 0;
		DunHuangHelper.GetFirstStageIndexByChapterIndex(3, out p2);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p2);
		if (configDataUnrealSeaInfo != null)
		{
			if (CheckLevel(configDataUnrealSeaInfo, p2: true))
			{
				RefreshChapterAndStageUI(3, DunHuangHelper.GetFirstStageIndexByChapterIndex(3, out p2));
			}
		}
		else
		{
			Debug.LogError("OnThirdChapterBtnClick can not find firstLevelConfig");
		}
	}

	private void OnChapterStageBtnClick(int p1, int p2)
	{
		Debug.Log($"OnChapterStageBtnClick chapterIndex:{p1.ToString()} stageIndex:{p2.ToString()}");
		ConfigDataUnrealSeaInfo unrealSeaInfo = DunHuangHelper.GetUnrealSeaInfo(p1, p2);
		if (unrealSeaInfo != null && CheckLevel(unrealSeaInfo, p2: true))
		{
			RefreshChapterAndStageUI(p1, p2);
		}
	}

	private void OnQiChengBtnClick(UIControllerBase p1)
	{
		Debug.Log($"OnQiChengBtnClick  chapterIndex:{m_currentChapterIndex} stageIndex:{m_currentStageIndex}");
		ConfigDataUnrealSeaInfo unrealSeaInfo = DunHuangHelper.GetUnrealSeaInfo(m_currentChapterIndex, m_currentStageIndex);
		if (unrealSeaInfo == null)
		{
			if (DunHuangHelper.GetActivityInfo() == null)
			{
				CommonUtility.ShowErrorCodeStringInfo(6916);
			}
			Debug.LogError($"OnQiChengBtnClick can not find UnrealSeaInfo  chapterIndex:{m_currentChapterIndex} stageIndex:{m_currentStageIndex}");
		}
		else
		{
			OnEnterSection(unrealSeaInfo);
		}
	}

	private void OnRepairBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnRepairBtnClick");
		FillColorMainUITask.StartUITask(CurrentIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void RefreshChapterAndStageUI(int p1, int p2, bool p3 = false)
	{
		m_currentChapterIndex = p1;
		m_currentStageIndex = p2;
		m_mainCtrl.RefreshUI(m_currentChapterIndex, m_currentStageIndex);
		RefreshChapterNameUI(p1, p2);
		ShowMuralArea(p1, p2, p3);
	}

	private void ShowMuralArea(int p1, int p2, bool p3 = false)
	{
		ConfigDataDunHuangUIComplement dunHuangUIConfig = DunHuangHelper.GetDunHuangUIConfig(p1, p2);
		if (dunHuangUIConfig == null)
		{
			Debug.LogError("ShowMuralArea uiConfig==null ");
		}
		else if (dunHuangUIConfig.IsFullImage)
		{
			m_bguiController.ShowBigMural(dunHuangUIConfig.FullImageID, p3);
		}
		else
		{
			m_bguiController.ShowMuralArea(dunHuangUIConfig.ImageID, p3);
		}
	}

	private void RefreshChapterNameUI(int p1, int p2)
	{
		ConfigDataDunHuangUIComplement dunHuangUIConfig = DunHuangHelper.GetDunHuangUIConfig(p1, p2);
		if (dunHuangUIConfig == null)
		{
			Debug.LogError("ShowMuralArea uiConfig==null ");
			return;
		}
		m_mainCtrl.m_chapterNametext.text = ConfigDataUtils._0024Shb(dunHuangUIConfig.ChapterNameStrKey);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(dunHuangUIConfig.ID);
		if (((configDataUnrealSeaInfo != null) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId) : null) == null)
		{
			Debug.LogError("ShowMuralArea battleSectionConfig==null ");
			return;
		}
		m_mainCtrl.m_levelNameText.text = ConfigDataUtils._0024Shb(dunHuangUIConfig.NameStrKey);
		RefreshLiChengEnengyButton(configDataUnrealSeaInfo);
	}

	private void RefreshLiChengEnengyButton(ConfigDataUnrealSeaInfo p1)
	{
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.BattleSectionId);
		m_mainCtrl.m_energy.SetActiveSafely(p2: false);
		if (configDataUnrealSeaBattleSectionInfo != null)
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
			if (configDataUnrealSeaLevelInfo != null && !GameStaticVar.gamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID))
			{
				m_mainCtrl.m_energy.SetActiveSafely(p2: true);
				m_mainCtrl.m_energyValueText.text = configDataUnrealSeaLevelInfo.FirstEnergySuccess.ToString();
			}
		}
	}

	private void OnEnterSection(ConfigDataUnrealSeaInfo p1)
	{
		if (!CheckLevel(p1, p2: true))
		{
			return;
		}
		if (p1.DialogSectionId != 0)
		{
			DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p1.DialogSectionId).DialogId, DialogCallType.Normal, (int num) =>
			{
				OnDlgEnd(p1.DialogSectionId);
			});
			OnDialogShow();
			return;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.BattleSectionId);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		if (configDataUnrealSeaLevelInfo.Next != 0 && m_playerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID))
		{
			DunHuangEventListUITask.StartTask(configDataUnrealSeaBattleSectionInfo, OperationalActivityType.OperationalActivityType_DunHuang);
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		StartLevel(configDataUnrealSeaLevelInfo2);
	}

	public void OnDlgEnd(int p1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(DunHuangHelper.GetActivityInfo()._0024eke(), p1);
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

	private bool CheckLevel(ConfigDataUnrealSeaInfo p1, bool p2)
	{
		int p3 = 0;
		if (GameStaticVar.gamePlayer._0024Rae(DunHuangHelper.GetActivityInfo()._0024eke(), p1.ID, out p3))
		{
			return true;
		}
		if (p2)
		{
			switch (p3)
			{
			case 7310:
			{
				TimeSpan p4 = TimeSpan.Zero;
				if (p1.DaysSinceFuncOpen != 0)
				{
					DateTime dateTime = DunHuangHelper.GetActivityInfo()._0024Gke();
					DateTime dateTime2 = GameStaticVar.gamePlayer._0024PUd();
					DateTime p5 = dateTime.AddDays(p1.DaysSinceFuncOpen);
					DateTime dateTime3 = GameStaticVar.gamePlayer._0024FJD(p5);
					if (dateTime2 < dateTime3)
					{
						p4 = dateTime3 - dateTime2;
					}
					string arg = UIUtility.TimeSpanToString(p4);
					arg = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ChasmBossUnlock2), arg);
					TipWindowUITask.ShowTipWindow(arg);
				}
				break;
			}
			case 7303:
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_OldRegionTip1);
				break;
			default:
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc05);
				break;
			}
		}
		return false;
	}

	public void StartLevel(ConfigDataUnrealSeaLevelInfo p1)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, p1.BattleSceneId))
		{
			return;
		}
		ILBOperationalActivityBase activityInfo = DunHuangHelper.GetActivityInfo();
		if (activityInfo != null)
		{
			if (activityInfo._0024jke(GameStaticVar.playerContext.GetCurrServerTime()))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			else if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024BJD(GameStaticVar.gamePlayer._0024qae(p1.ID) ? p1.EnergySuccess : p1.FirstEnergySuccess))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				new UnRealSeaBattleReqNetTask(activityInfo._0024eke(), p1).Start();
			}
		}
	}
}
