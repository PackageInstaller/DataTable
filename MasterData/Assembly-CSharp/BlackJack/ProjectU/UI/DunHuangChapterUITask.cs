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

public class DunHuangChapterUITask(string _1) : UITask(typeof(DunHuangChapterUITask).Name)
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

	public static DunHuangChapterUITask StartUITask(UIIntent _1, int _1 = 0, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(DunHuangChapterUITask).Name);
		uIIntentReturnable.SetParam(InitStrKey, true);
		uIIntentReturnable.SetParam(s_unrealSeaInfoIdParam, _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) is DunHuangChapterUITask result))
		{
			Debug.LogError("start DunHuangChapterUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_stateMask |= StateMask.Init;
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JiuSeLu");
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_JiuSeLu");
		return base.OnResume(_1, _1);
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
			if (configDataUnrealSeaInfo != null && CheckLevel(configDataUnrealSeaInfo, _1: false))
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
		PlayUIProcess(m_mainCtrl.ShowMainUI(_1: true));
		RefreshChapterAndStageUI(m_currentChapterIndex, m_currentStageIndex, _1: true);
		m_bguiController.PlayCurrentMuralFillColorAnim();
	}

	private void OnBackBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnBackBtnClick");
		PlayUIProcess(m_mainCtrl.ShowMainUI(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnFirstChapterBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnFirstChapterBtnClick");
		if (m_currentChapterIndex == 1)
		{
			return;
		}
		int _2 = 0;
		DunHuangHelper.GetFirstStageIndexByChapterIndex(1, out _2);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_2);
		if (configDataUnrealSeaInfo != null)
		{
			if (CheckLevel(configDataUnrealSeaInfo, _1: true))
			{
				RefreshChapterAndStageUI(1, DunHuangHelper.GetFirstStageIndexByChapterIndex(1, out _2));
			}
		}
		else
		{
			Debug.LogError("OnFirstChapterBtnClick can not find firstLevelConfig");
		}
	}

	private void OnSecondChapterBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnSecondChapterBtnClick");
		if (m_currentChapterIndex == 2)
		{
			return;
		}
		int _2 = 0;
		DunHuangHelper.GetFirstStageIndexByChapterIndex(2, out _2);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_2);
		if (configDataUnrealSeaInfo != null)
		{
			if (CheckLevel(configDataUnrealSeaInfo, _1: true))
			{
				RefreshChapterAndStageUI(2, DunHuangHelper.GetFirstStageIndexByChapterIndex(2, out _2));
			}
		}
		else
		{
			Debug.LogError("OnSecondChapterBtnClick can not find firstLevelConfig");
		}
	}

	private void OnThirdChapterBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnThirdChapterBtnClick");
		if (m_currentChapterIndex == 3)
		{
			return;
		}
		int _2 = 0;
		DunHuangHelper.GetFirstStageIndexByChapterIndex(3, out _2);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_2);
		if (configDataUnrealSeaInfo != null)
		{
			if (CheckLevel(configDataUnrealSeaInfo, _1: true))
			{
				RefreshChapterAndStageUI(3, DunHuangHelper.GetFirstStageIndexByChapterIndex(3, out _2));
			}
		}
		else
		{
			Debug.LogError("OnThirdChapterBtnClick can not find firstLevelConfig");
		}
	}

	private void OnChapterStageBtnClick(int _1, int _1)
	{
		Debug.Log($"OnChapterStageBtnClick chapterIndex:{_1.ToString()} stageIndex:{_1.ToString()}");
		ConfigDataUnrealSeaInfo unrealSeaInfo = DunHuangHelper.GetUnrealSeaInfo(_1, _1);
		if (unrealSeaInfo != null && CheckLevel(unrealSeaInfo, _1: true))
		{
			RefreshChapterAndStageUI(_1, _1);
		}
	}

	private void OnQiChengBtnClick(UIControllerBase _1)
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

	private void OnRepairBtnClick(UIControllerBase _1)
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

	private void RefreshChapterAndStageUI(int _1, int _1, bool _1 = false)
	{
		m_currentChapterIndex = _1;
		m_currentStageIndex = _1;
		m_mainCtrl.RefreshUI(m_currentChapterIndex, m_currentStageIndex);
		RefreshChapterNameUI(_1, _1);
		ShowMuralArea(_1, _1, _1);
	}

	private void ShowMuralArea(int _1, int _1, bool _1 = false)
	{
		ConfigDataDunHuangUIComplement dunHuangUIConfig = DunHuangHelper.GetDunHuangUIConfig(_1, _1);
		if (dunHuangUIConfig == null)
		{
			Debug.LogError("ShowMuralArea uiConfig==null ");
		}
		else if (dunHuangUIConfig.IsFullImage)
		{
			m_bguiController.ShowBigMural(dunHuangUIConfig.FullImageID, _1);
		}
		else
		{
			m_bguiController.ShowMuralArea(dunHuangUIConfig.ImageID, _1);
		}
	}

	private void RefreshChapterNameUI(int _1, int _1)
	{
		ConfigDataDunHuangUIComplement dunHuangUIConfig = DunHuangHelper.GetDunHuangUIConfig(_1, _1);
		if (dunHuangUIConfig == null)
		{
			Debug.LogError("ShowMuralArea uiConfig==null ");
			return;
		}
		m_mainCtrl.m_chapterNametext.text = ConfigDataUtils._0024kGb(dunHuangUIConfig.ChapterNameStrKey);
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(dunHuangUIConfig.ID);
		if (((configDataUnrealSeaInfo != null) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId) : null) == null)
		{
			Debug.LogError("ShowMuralArea battleSectionConfig==null ");
			return;
		}
		m_mainCtrl.m_levelNameText.text = ConfigDataUtils._0024kGb(dunHuangUIConfig.NameStrKey);
		RefreshLiChengEnengyButton(configDataUnrealSeaInfo);
	}

	private void RefreshLiChengEnengyButton(ConfigDataUnrealSeaInfo _1)
	{
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId);
		m_mainCtrl.m_energy.SetActiveSafely(_1: false);
		if (configDataUnrealSeaBattleSectionInfo != null)
		{
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
			if (configDataUnrealSeaLevelInfo != null && !GameStaticVar.gamePlayer._0024WTD(configDataUnrealSeaLevelInfo.ID))
			{
				m_mainCtrl.m_energy.SetActiveSafely(_1: true);
				m_mainCtrl.m_energyValueText.text = configDataUnrealSeaLevelInfo.FirstEnergySuccess.ToString();
			}
		}
	}

	private void OnEnterSection(ConfigDataUnrealSeaInfo _1)
	{
		if (!CheckLevel(_1, _1: true))
		{
			return;
		}
		if (_1.DialogSectionId != 0)
		{
			DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1.DialogSectionId).DialogId, DialogCallType.Normal, delegate
			{
				OnDlgEnd(_1.DialogSectionId);
			});
			OnDialogShow();
			return;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		if (configDataUnrealSeaLevelInfo.Next != 0 && m_playerContext.GamePlayer._0024WTD(configDataUnrealSeaLevelInfo.ID))
		{
			DunHuangEventListUITask.StartTask(configDataUnrealSeaBattleSectionInfo, OperationalActivityType.OperationalActivityType_DunHuang);
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		StartLevel(configDataUnrealSeaLevelInfo2);
	}

	public void OnDlgEnd(int _1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(DunHuangHelper.GetActivityInfo()._0024dCe(), _1);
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

	private bool CheckLevel(ConfigDataUnrealSeaInfo _1, bool _1)
	{
		int _2 = 0;
		if (GameStaticVar.gamePlayer._0024yTD(DunHuangHelper.GetActivityInfo()._0024dCe(), _1.ID, out _2))
		{
			return true;
		}
		if (_1)
		{
			switch (_2)
			{
			case 7310:
			{
				TimeSpan timeSpan = TimeSpan.Zero;
				if (_1.DaysSinceFuncOpen != 0)
				{
					DateTime dateTime = DunHuangHelper.GetActivityInfo()._0024FCe();
					DateTime dateTime2 = GameStaticVar.gamePlayer._0024Jpd();
					DateTime dateTime3 = dateTime.AddDays(_1.DaysSinceFuncOpen);
					DateTime dateTime4 = GameStaticVar.gamePlayer._0024fDD(dateTime3);
					if (dateTime2 < dateTime4)
					{
						timeSpan = dateTime4 - dateTime2;
					}
					string arg = UIUtility.TimeSpanToString(timeSpan);
					arg = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ChasmBossUnlock2), arg);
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

	public void StartLevel(ConfigDataUnrealSeaLevelInfo _1)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, _1.BattleSceneId))
		{
			return;
		}
		ILBOperationalActivityBase activityInfo = DunHuangHelper.GetActivityInfo();
		if (activityInfo != null)
		{
			if (activityInfo._0024iCe(GameStaticVar.playerContext.GetCurrServerTime()))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			else if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024bDD(GameStaticVar.gamePlayer._0024WTD(_1.ID) ? _1.EnergySuccess : _1.FirstEnergySuccess))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				new UnRealSeaBattleReqNetTask(activityInfo._0024dCe(), _1).Start();
			}
		}
	}
}
