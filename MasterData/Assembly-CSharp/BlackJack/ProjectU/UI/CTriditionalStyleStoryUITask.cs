using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStoryUITask(string p1) : UITask(typeof(CTriditionalStyleStoryUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		SwitchScene
	}

	private static string ParamKey_ActivityInfo = "ActivityInfo";

	private static string ParamKey_ActivityId = "ActivityId";

	private static string ParamKey_SettingId = "SettingId";

	private static string ParamKey_LevelId = "LevelId";

	private ILBOperationalActivityBase m_activityInfo;

	private int m_activityId;

	private int m_settingId;

	private int m_mapPointId;

	private int m_selectLevelId;

	private float m_tickCounter;

	private CTriditionalStyleStoryUIController m_mainCtrl;

	private CTriditionalStyleStorySceneController m_sceneCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "CTriditionalStyleStoryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoPrefab_ABS/SanGuoMainUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CTriditionalStyleSceneUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/ChangQiangYingYueSeries/Map/ChangQiangYingYue.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CTriditionalStyleStoryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CTriditionalStyleStoryUIController"),
			m_ctrlName = "CTriditionalStyleStoryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool UpdateRedPoint(int p1)
	{
		bool flag = UnRealSeaManualUITask.HasCanStartLevel(p1);
		CTriditionalStyleUtil.UpdateRedPoint();
		int num = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_CTriditionalStyle);
		if (!flag)
		{
			return num > 0;
		}
		return true;
	}

	public static CTriditionalStyleStoryUITask StartUITaskByActivityId(UIIntent p1, int p2, int p3 = 0, Action p4 = null, Action<bool> p5 = null)
	{
		ILBOperationalActivityBase p6 = GameStaticVar.gamePlayer._0024XZD(p2);
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p2);
		if (unrealSeaSettingIdByActivityId != 0)
		{
			return StartUITask(p1, unrealSeaSettingIdByActivityId, p6, p2, p3, p4, p5);
		}
		return null;
	}

	private static CTriditionalStyleStoryUITask StartUITask(UIIntent p1, int p2, ILBOperationalActivityBase p3, int p4, int p5 = 0, Action p6 = null, Action<bool> p7 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CTriditionalStyleStoryUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, p3);
		uIIntentReturnable.SetParam(ParamKey_ActivityId, p4);
		uIIntentReturnable.SetParam(ParamKey_SettingId, p2);
		uIIntentReturnable.SetParam(ParamKey_LevelId, p5);
		CTriditionalStyleStoryUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p6, p7) as CTriditionalStyleStoryUITask;
		if (obj == null)
		{
			Debug.LogError("start CTriditionalStyleStoryUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null, FadeStyle.Black, 0f);
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_storeButton", null);
			m_mainCtrl.SetButtonClickListener("m_cardButton", null);
			m_mainCtrl.SetButtonClickListener("m_activityButton", null);
			m_mainCtrl.SetButtonClickListener("m_fightButton", null);
			m_mainCtrl.SetButtonClickListener("m_pvButton", null);
			m_mainCtrl.EventOnLevelItemClick -= OnLevelItemClick;
		}
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.EventOnBgClick -= OnBgClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CTriditionalStyleStoryUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_storeButton", OnShopButtonClick);
			m_mainCtrl.SetButtonClickListener("m_cardButton", OnCardButtonClick);
			m_mainCtrl.SetButtonClickListener("m_activityButton", OnChallengeButtonClick);
			m_mainCtrl.SetButtonClickListener("m_fightButton", OnBattleButtonClick);
			m_mainCtrl.SetButtonClickListener("m_pvButton", OnPvButtonClick);
			m_mainCtrl.EventOnLevelItemClick += OnLevelItemClick;
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (unitySceneLayer != null)
		{
			m_sceneCtrl = unitySceneLayer.gameObject.GetOrAddComponent<CTriditionalStyleStorySceneController>();
			if (m_sceneCtrl != null)
			{
				m_sceneCtrl.SetSceneLayer(unitySceneLayer, m_settingId);
				m_sceneCtrl.EventOnBgClick += OnBgClick;
			}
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
			ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_selectLevelId);
			ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement configDataUnrealSeaCTriditionalStyleLevelUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(m_selectLevelId);
			bool flag = GameStaticVar.gamePlayer._0024qae(m_selectLevelId);
			bool flag2 = false;
			if (flag)
			{
				flag2 = GetFirstUnCompletedLevel() != m_selectLevelId;
			}
			if ((configDataUnrealSeaLevelInfo == null || configDataUnrealSeaCTriditionalStyleLevelUIComplement == null) | flag2)
			{
				m_mapPointId = 0;
				m_selectLevelId = 0;
			}
			else
			{
				m_mapPointId = configDataUnrealSeaCTriditionalStyleLevelUIComplement.MapPointId;
			}
			m_tickCounter = 1f;
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!(m_mainCtrl == null))
		{
			m_tickCounter -= Time.unscaledDeltaTime;
			if (m_tickCounter <= 0f)
			{
				m_tickCounter = 1f;
				m_mainCtrl.RefreshCardButton(OperateActivityUIUtil.GetActivityInfo(m_activityId));
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			WorldMapUtil.HideScene();
			m_mainCtrl.InitPanel(m_settingId, m_selectLevelId, m_activityId, m_activityInfo, m_sceneCtrl.GetCamera(), m_sceneCtrl.GetLevelRootDic(), m_sceneCtrl.GetChallengeEntryHudRoot());
			m_sceneCtrl.UpdateSceneFx();
			m_mainCtrl.UpdateEventTip(m_settingId, m_sceneCtrl.GetEventRootDic());
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchScene))
		{
			m_sceneCtrl.SwitchScene(m_mapPointId);
		}
		m_mainCtrl.UpdatePanel(m_activityInfo, m_mapPointId, m_selectLevelId, m_sceneCtrl.GetCharacterRoot(m_mapPointId));
		m_mainCtrl.RefreshCardButton(OperateActivityUIUtil.GetActivityInfo(m_activityId));
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		if (LocalUserConfig.Instance.Data.CTriditionalStyleStoryPVPlayId != m_activityId)
		{
			PlayPv(() =>
			{
				LocalUserConfig.Instance.Data.CTriditionalStyleStoryPVPlayId = m_activityId;
				LocalUserConfig.Instance.Save();
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, OnShowProcessEnd);
			});
		}
		else
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true), p2: true, OnShowProcessEnd);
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
		Debug.Log("CTriditionalStyleStoryUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			WorldMapUtil.ShowScene();
			ReturnPrevUITask(Stop);
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnDescButtonClick");
		ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(m_activityId);
		if (configDataOperationalActivityDescription != null)
		{
			FunctionDescUITask.StartTask(configDataOperationalActivityDescription);
		}
	}

	private void OnShopButtonClick(UIControllerBase p1)
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnShopButtonClick");
		if (!CheckActivityCanShow())
		{
			return;
		}
		int? storeId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(m_activityId);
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

	private void OnCardButtonClick(UIControllerBase p1)
	{
		if (CheckActivityCanShow())
		{
			OperateActivityUIUtil.JumpToSelectCard(m_activityInfo._0024fke(), m_currIntent, Pause, m_activityInfo._0024eke());
		}
	}

	private void OnPvButtonClick(UIControllerBase p1)
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnPvButtonClick");
		PlayPv();
	}

	private void OnBattleButtonClick(UIControllerBase p1)
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnBattleButtonClick");
		if (m_selectLevelId == 0)
		{
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_selectLevelId);
		int activityId = m_activityId;
		UnRealSeaBattleReqNetTask netTask = new UnRealSeaBattleReqNetTask(activityId, configDataUnrealSeaLevelInfo);
		netTask.EventOnStop += (Task task) =>
		{
			UnRealSeaBattleReqNetTask unRealSeaBattleReqNetTask = netTask;
			if (unRealSeaBattleReqNetTask != null && unRealSeaBattleReqNetTask.Result == 0 && m_currIntent is UIIntentReturnable uIIntentReturnable)
			{
				BattleStaticVar.PreIntent = uIIntentReturnable.PrevTaskIntent;
			}
		};
		netTask.Start();
	}

	private void OnLevelItemClick(int p1, int p2)
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnLevelItemClick");
		if (m_mapPointId == p1 && m_selectLevelId == p2)
		{
			OnBgClick();
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p2);
		if (UnRealSeaUtil.CheckSectionOpen(m_activityId, configDataUnrealSeaLevelInfo.Belong.Belong.ID, p3: true))
		{
			if (m_mapPointId != p1)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.SwitchScene);
			}
			m_mapPointId = p1;
			m_selectLevelId = p2;
			StartUpdatePipeLine();
		}
	}

	private void OnBgClick()
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnBgClick");
		if (m_mapPointId != 0)
		{
			m_mapPointId = 0;
			m_selectLevelId = 0;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchScene);
			StartUpdatePipeLine();
		}
	}

	private void OnChallengeButtonClick(UIControllerBase p1)
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnChallengeButtonClick");
		if (CTriditionalStyleUtil.IsFuncOpen(p1: true))
		{
			CTriditionalStyleMainUITask.StartUITask(m_currIntent, GameStaticVar.gamePlayer._0024emD().ID, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(CTriditionalStyleMainUITask));
				Stop();
			});
		}
	}

	private void OnShowProcessEnd(UIProcess p1, bool p2)
	{
		if (!p2 || m_selectLevelId != 0)
		{
			return;
		}
		int id = GetFirstUnCompletedLevel();
		ConfigDataUnrealSeaCTriditionalStyleLevelUIComplement extraInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(id);
		if (extraInfo != null)
		{
			ExecAfterTicks(() =>
			{
				OnLevelItemClick(extraInfo.MapPointId, id);
			}, 1uL);
		}
	}

	private int GetFirstUnCompletedLevel()
	{
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_selectLevelId);
		ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(m_selectLevelId);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			if (configDataUnrealSeaInfo.BattleSectionId == 0)
			{
				continue;
			}
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
			configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
			while (configDataUnrealSeaLevelInfo != null)
			{
				if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaCTriditionalStyleLevelUIComplement(configDataUnrealSeaLevelInfo.ID) == null)
				{
					configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
					continue;
				}
				if (!GameStaticVar.gamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID))
				{
					return configDataUnrealSeaLevelInfo.ID;
				}
				configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
			}
		}
		return m_selectLevelId;
	}

	public void OnDlgEnd(int p1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(m_activityId, p1);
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

	private bool CheckActivityCanShow()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(m_activityId);
		int num;
		if (activityInfo != null)
		{
			num = (activityInfo._0024kke(GameStaticVar.playerContext.GetCurrServerTime()) ? 1 : 0);
			if (num != 0)
			{
				goto IL_0030;
			}
		}
		else
		{
			num = 0;
		}
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		goto IL_0030;
		IL_0030:
		return (byte)num != 0;
	}

	private void PlayPv(Action p1 = null)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting == null)
		{
			if (p1 != null)
			{
				p1();
			}
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaSetting.Video);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (p1 != null)
				{
					p1();
				}
			});
		}
		else if (p1 != null)
		{
			p1();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_settingId = uIIntentCustom.GetStructParam<int>(ParamKey_SettingId);
			m_activityId = uIIntentCustom.GetStructParam<int>(ParamKey_ActivityId);
			m_selectLevelId = uIIntentCustom.GetStructParam<int>(ParamKey_LevelId);
			m_activityInfo = uIIntentCustom.GetClassParam<ILBOperationalActivityBase>(ParamKey_ActivityInfo);
		}
		EnablePipelineStateMask(PipeLineStateMaskType.SwitchScene);
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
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
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_ZhaoYun");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
