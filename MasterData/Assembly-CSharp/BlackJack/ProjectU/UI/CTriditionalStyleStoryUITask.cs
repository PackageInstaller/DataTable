using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStoryUITask(string _1) : UITask(typeof(CTriditionalStyleStoryUITask).Name)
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

	public static bool UpdateRedPoint(int _1)
	{
		bool flag = UnRealSeaManualUITask.HasCanStartLevel(_1);
		CTriditionalStyleUtil.UpdateRedPoint();
		int num = Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_CTriditionalStyle);
		if (!flag)
		{
			return num > 0;
		}
		return true;
	}

	public static CTriditionalStyleStoryUITask StartUITaskByActivityId(UIIntent _1, int _1, int _1 = 0, Action _1 = null, Action<bool> _1 = null)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(_1);
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		if (unrealSeaSettingIdByActivityId != 0)
		{
			return StartUITask(_1, unrealSeaSettingIdByActivityId, iLBOperationalActivityBase, _1, _1, _1, _1);
		}
		return null;
	}

	private static CTriditionalStyleStoryUITask StartUITask(UIIntent _1, int _1, ILBOperationalActivityBase _1, int _1, int _1 = 0, Action _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CTriditionalStyleStoryUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, _1);
		uIIntentReturnable.SetParam(ParamKey_ActivityId, _1);
		uIIntentReturnable.SetParam(ParamKey_SettingId, _1);
		uIIntentReturnable.SetParam(ParamKey_LevelId, _1);
		CTriditionalStyleStoryUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) as CTriditionalStyleStoryUITask;
		if (obj == null)
		{
			Debug.LogError("start CTriditionalStyleStoryUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null, FadeStyle.Black, 0f);
		RegisterNetEvent();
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

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_storeButton", null);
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
			bool flag = GameStaticVar.gamePlayer._0024ozD(m_selectLevelId);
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
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, OnShowProcessEnd);
			});
		}
		else
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, OnShowProcessEnd);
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
		Debug.Log("CTriditionalStyleStoryUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			WorldMapUtil.ShowScene();
			ReturnPrevUITask(Stop);
		});
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnDescButtonClick");
		ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(m_activityId);
		if (configDataOperationalActivityDescription != null)
		{
			FunctionDescUITask.StartTask(configDataOperationalActivityDescription);
		}
	}

	private void OnShopButtonClick(UIControllerBase _1)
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

	private void OnPvButtonClick(UIControllerBase _1)
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnPvButtonClick");
		PlayPv();
	}

	private void OnBattleButtonClick(UIControllerBase _1)
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnBattleButtonClick");
		if (m_selectLevelId == 0)
		{
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(m_selectLevelId);
		int activityId = m_activityId;
		UnRealSeaBattleReqNetTask netTask = new UnRealSeaBattleReqNetTask(activityId, configDataUnrealSeaLevelInfo);
		netTask.EventOnStop += delegate
		{
			UnRealSeaBattleReqNetTask unRealSeaBattleReqNetTask = netTask;
			if (unRealSeaBattleReqNetTask != null && unRealSeaBattleReqNetTask.Result == 0 && m_currIntent is UIIntentReturnable uIIntentReturnable)
			{
				BattleStaticVar.PreIntent = uIIntentReturnable.PrevTaskIntent;
			}
		};
		netTask.Start();
	}

	private void OnLevelItemClick(int _1, int _1)
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnLevelItemClick");
		if (m_mapPointId == _1 && m_selectLevelId == _1)
		{
			OnBgClick();
			return;
		}
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1);
		if (UnRealSeaUtil.CheckSectionOpen(m_activityId, configDataUnrealSeaLevelInfo.Belong.Belong.ID, _1: true))
		{
			if (m_mapPointId != _1)
			{
				EnablePipelineStateMask(PipeLineStateMaskType.SwitchScene);
			}
			m_mapPointId = _1;
			m_selectLevelId = _1;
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

	private void OnChallengeButtonClick(UIControllerBase _1)
	{
		Debug.Log("CTriditionalStyleStoryUITask.OnChallengeButtonClick");
		if (CTriditionalStyleUtil.IsFuncOpen(_1: true))
		{
			CTriditionalStyleMainUITask.StartUITask(m_currIntent, GameStaticVar.gamePlayer._0024clD().ID, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(CTriditionalStyleMainUITask));
				Stop();
			});
		}
	}

	private void OnShowProcessEnd(UIProcess _1, bool _1)
	{
		if (!_1 || m_selectLevelId != 0)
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
				if (!GameStaticVar.gamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID))
				{
					return configDataUnrealSeaLevelInfo.ID;
				}
				configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
			}
		}
		return m_selectLevelId;
	}

	public void OnDlgEnd(int _1)
	{
		UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(m_activityId, _1);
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

	private bool CheckActivityCanShow()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(m_activityId);
		int num;
		if (activityInfo != null)
		{
			num = (activityInfo._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()) ? 1 : 0);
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

	private void PlayPv(Action _1 = null)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting == null)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(configDataUnrealSeaSetting.Video);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, () =>
			{
				if (_1 != null)
				{
					_1();
				}
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_ZhaoYun");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
