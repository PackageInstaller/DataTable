using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GreenSnakeUITask(string _1) : UITask(typeof(GreenSnakeUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		PageChange
	}

	private int m_preChapterId;

	public static int m_staticNodeId;

	private int m_levelId;

	private GreenSnakeUIController m_mainCtrl;

	private PlayerCurrencyUIController m_currencyUICtrl;

	private ILBOperationalActivityBase m_activityInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GreenSnakeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/QingShe_ABS/QingSheBGPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GreenSnakeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GreenSnakeUIController"),
			m_ctrlName = "GreenSnakeUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GreenSnakeUILayer",
			m_attachPath = "./PlayerCurrency",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GreenSnakeUITask StartTask(UIIntent _1, int _1 = 0, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GreenSnakeUITask).Name);
		uIIntentReturnable.SetParam("LevelId", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is GreenSnakeUITask result))
		{
			Debug.LogError("start GreenSnakeUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GreenSnakeUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackClick);
			m_mainCtrl.SetButtonClickListener("m_transmigrationButton", OnEnterCb);
			m_mainCtrl.SetButtonClickListener("m_inButton", OnInCb);
			m_mainCtrl.SetButtonClickListener("m_magnifyButton", OnWatchCb);
			m_mainCtrl.SetButtonClickListener("m_onceAgainButton", OnPageChgCb);
		}
		m_currencyUICtrl = m_uiCtrlArray[1] as PlayerCurrencyUIController;
		if (m_currencyUICtrl != null)
		{
			m_currencyUICtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
			m_currencyUICtrl.m_belongTask = this;
		}
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMapStepDialogBeforeStart, OnDialogShow);
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMapStepDialogAfterStart, OnDialogShow);
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMapStepDialogAfterEnd, OnDialogAfterEnd);
		Singleton<EventManager>.Instance._0024qNb(EventID.WorldMap_OnLoadStateEnd, OnLoadStateEnd);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_mainCtrl.EventOnClick -= OnEnterSection;
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMapStepDialogBeforeStart, OnDialogShow);
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMapStepDialogAfterStart, OnDialogShow);
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMapStepDialogAfterEnd, OnDialogAfterEnd);
		Singleton<EventManager>.Instance._0024SNb(EventID.WorldMap_OnLoadStateEnd, OnLoadStateEnd);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		GreenSnakeUtils.UpdateRedPoint();
		if (!GreenSnakeUtils.IsActivityOpen())
		{
			Debug.LogError("in green Snake is closed ");
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.PageChange))
		{
			m_mainCtrl.m_isPlayPageAni = true;
			m_mainCtrl.PlayChapterAni(m_preChapterId, 0, _1: false);
			m_preChapterId = 0;
			LockUITask.ShowLockUI(LockUIType.GameLock);
			SetViewActive(_1: false);
			Singleton<TimerManager>.Instance.Start(1.16f, () =>
			{
				m_mainCtrl.PlayPassAnimation();
				Singleton<TimerManager>.Instance.Start(1.4f, () =>
				{
					m_mainCtrl.SetPassSpineActive(_1: false);
					SetViewActive(_1: true);
					m_mainCtrl.UpdatePageChg();
				});
			});
		}
		else
		{
			m_mainCtrl.UpdateView(m_activityInfo, m_levelId);
			m_levelId = 0;
		}
	}

	public void SetViewActive(bool _1)
	{
		if (_1)
		{
			m_mainCtrl.m_magnify.SetToUIStateExtra("In", _1: false, _1: true, delegate
			{
			});
			m_mainCtrl.UpdateOnceAgainBtn();
			return;
		}
		m_mainCtrl.m_magnify.SetToUIStateExtra("Out", _1: false, _1: true, delegate
		{
			m_mainCtrl.m_inButton.SetActiveSafely(_1: false);
		});
		m_mainCtrl.m_onceAgainButton.SetActiveSafely(_1: false);
	}

	private void OnBackClick(UIControllerBase _1)
	{
		if (m_mainCtrl.m_curItemCtrl != null)
		{
			m_staticNodeId = m_mainCtrl.m_curItemCtrl.ConfSeaInfo.ID;
		}
		Stop();
		ReturnPrevUITask();
	}

	private void OnPageChgCb(UIControllerBase _1)
	{
		if (m_mainCtrl.m_curChapterType == UnrealSeaNodeChapterType.UnrealSeaNodeChapterType_ShangTie)
		{
			MessageBox.Show(StringTableId.StringTableId_QingSheReplayTips1, () =>
			{
				m_preChapterId = m_mainCtrl.m_curItemCtrl.ConfSeaInfo.ID;
				EnablePipelineStateMask(PipeLineStateMaskType.PageChange);
				StartUpdatePipeLine();
				AudioPlayUtility.PlaySoundIndependently("ENV_SceneObject_Baisheillation_Transition_Graphic_Prefab");
			}, null);
		}
		else
		{
			m_preChapterId = m_mainCtrl.m_curItemCtrl.ConfSeaInfo.ID;
			EnablePipelineStateMask(PipeLineStateMaskType.PageChange);
			StartUpdatePipeLine();
			AudioPlayUtility.PlaySoundIndependently("ENV_SceneObject_Baisheillation_Transition_Graphic_Prefab");
		}
	}

	private void OnWatchCb(UIControllerBase _1)
	{
		m_mainCtrl.m_magnify.SetToUIStateExtra("Out");
	}

	private void OnInCb(UIControllerBase _1)
	{
		SetViewActive(_1: true);
	}

	private void OnEnterCb(UIControllerBase _1)
	{
		if (!(m_mainCtrl.m_curItemCtrl == null))
		{
			OnEnterSection(m_mainCtrl.m_curItemCtrl.ConfSeaInfo);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_levelId = uIIntentCustom.GetStructParam<int>("LevelId");
		}
		m_activityInfo = GreenSnakeUtils.GetSnakeActivityInfo();
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianYingMiaoHui");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
	}

	private void OnEnterSection(ConfigDataUnrealSeaInfo _1)
	{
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
		if (configDataUnrealSeaLevelInfo.Next != 0 && m_playerContext.GamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID))
		{
			GreenSnakeEventListUITask.StartTask(configDataUnrealSeaBattleSectionInfo, OperationalActivityType.OperationalActivityType_GreenSnake);
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		StartLevel(configDataUnrealSeaLevelInfo2);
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
		m_mainCtrl.ClearCharActor();
		SetViewActive(_1: true);
		StartUpdatePipeLine();
		HandleUIAudio();
	}

	private void OnDialogShow()
	{
		m_mainCtrl.PlayCharActor();
		SetViewActive(_1: false);
	}

	private void OnDialogAfterEnd()
	{
		m_mainCtrl.ClearCharActor();
		SetViewActive(_1: true);
		HandleUIAudio();
	}

	private void OnLoadStateEnd()
	{
		if (GreenSnakeUtils.IsEffectActivityOpen())
		{
			m_mainCtrl.OnceAgainShowEff();
		}
	}

	public void StartLevel(ConfigDataUnrealSeaLevelInfo _1)
	{
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, _1.BattleSceneId))
		{
			if (!GreenSnakeUtils.IsActivityOpen())
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			else if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024ZiD(_1.EnergySuccess))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				new UnRealSeaBattleReqNetTask(m_activityInfo._0024pIe(), _1).Start();
			}
		}
	}

	public void OnSweep(ConfigDataUnrealSeaLevelInfo _1)
	{
		if (OperateActivityUIUtil.IsPastActivity(m_activityInfo._0024pIe()))
		{
			return;
		}
		int _2;
		if (!GreenSnakeUtils.IsActivityOpen())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		else if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024vzD(m_activityInfo._0024pIe(), _1.ID, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			if (_2 == 2005)
			{
				BuyEnergyUITask.StartUITask();
			}
		}
		else
		{
			UnRealSeaBattleSweepReqNetTask unRealSeaBattleSweepReqNetTask = new UnRealSeaBattleSweepReqNetTask(m_activityInfo._0024pIe(), _1);
			unRealSeaBattleSweepReqNetTask.EventOnUnrealSeaDlgRecRewardAck = OnRecSweepAck;
			unRealSeaBattleSweepReqNetTask.Start();
		}
	}

	public void OnRecSweepAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 == 0)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
		}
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
