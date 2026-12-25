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

namespace BlackJack.ProjectU.UI;

public class UnrealSeaShenMoUITask(string p1) : UITask(typeof(UnrealSeaShenMoUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		SwitchScene
	}

	private static string ParamKey_ActivityInfo = "ActivityInfo";

	private static string ParamKey_ActivityId = "ActivityId";

	private static string ParamKey_SettingId = "SettingId";

	private static string ParamKey_UnrealSeaId = "UnrealSeaId";

	private ILBOperationalActivityBase m_activityInfo;

	private int m_activityId;

	private int m_settingId;

	private int m_preUnrealSeaId;

	private int m_unrealSeaId;

	private UnrealSeaShenMoUIController m_mainCtrl;

	private UnrealSeaShenMoSceneController m_sceneCtrl;

	private static string m_zhuanChangYouResPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX52_ABS/PlotFX/Prefab/Fx_yiyiUI_zhuanchang_you.prefab";

	private static string m_zhuanChangZuoResPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX52_ABS/PlotFX/Prefab/Fx_yiyiUI_zhuanchang_zuo.prefab";

	private static string m_sceneActorAppearResPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX52_ABS/PlotFX/Prefab/Fx_xiaosan_01.prefab";

	private static string m_sceneActorDisappearResPath = "Assets/GameProject/RuntimeAssets/FX/CommonFX/CommonFX52_ABS/PlotFX/Prefab/Fx_xiaosan_02.prefab";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "UnrealSeaShenMoUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/YiYiUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "UnrealSeaShenMoSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/IcePalace01Series/Maps/Camp_MohuaYY_ABS/Camp_MohuaYY.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnrealSeaShenMoUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnrealSeaShenMoUIController"),
			m_ctrlName = "UnrealSeaShenMoUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UnrealSeaShenMoUITask StartUITaskByActivityId(UIIntent p1, int p2, int p3 = 0, Action p4 = null, Action<bool> p5 = null)
	{
		ILBOperationalActivityBase p6 = GameStaticVar.gamePlayer._0024XZD(p2);
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p2);
		if (unrealSeaSettingIdByActivityId != 0)
		{
			return StartUITask(p1, unrealSeaSettingIdByActivityId, p6, p2, p3, p4, p5);
		}
		return null;
	}

	private static UnrealSeaShenMoUITask StartUITask(UIIntent p1, int p2, ILBOperationalActivityBase p3, int p4, int p5 = 0, Action p6 = null, Action<bool> p7 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(UnrealSeaShenMoUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, p3);
		uIIntentReturnable.SetParam(ParamKey_SettingId, p2);
		uIIntentReturnable.SetParam(ParamKey_UnrealSeaId, p5);
		uIIntentReturnable.SetParam(ParamKey_ActivityId, p4);
		UnrealSeaShenMoUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p6, p7) as UnrealSeaShenMoUITask;
		if (obj == null)
		{
			Debug.LogError("start UnrealSeaShenMoUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null, FadeStyle.Black, 0f);
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
		WorldMapUtil.ShowScene();
		EnableUIInput(p1: true, p2: true);
		Stop();
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_pvButton", null);
			m_mainCtrl.SetButtonClickListener("m_storeButton", null);
			m_mainCtrl.SetButtonClickListener("m_battleButton", null);
			m_mainCtrl.EventOnLevelItemClick -= OnLevelItemClick;
		}
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.Clear();
		}
		UnRegisterNetEvent();
		EnableUIInput(p1: true, p2: true);
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as UnrealSeaShenMoUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_pvButton", OnPvButtonClick);
			m_mainCtrl.SetButtonClickListener("m_storeButton", OnShopButtonClick);
			m_mainCtrl.SetButtonClickListener("m_battleButton", OnBattleButtonClick);
			m_mainCtrl.EventOnLevelItemClick += OnLevelItemClick;
			m_mainCtrl.InitFx(m_zhuanChangZuoResPath, m_zhuanChangYouResPath);
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (!(unitySceneLayer == null))
		{
			m_sceneCtrl = unitySceneLayer.gameObject.GetOrAddComponent<UnrealSeaShenMoSceneController>();
			m_sceneCtrl.SetSceneLayer(unitySceneLayer, m_sceneActorAppearResPath, m_sceneActorDisappearResPath);
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		if (!IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchScene))
		{
			return m_currPipeLineCtx.m_isInitPipeLine;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		if (m_currPipeLineCtx.m_isInitPipeLine)
		{
			list.Add(m_sceneActorAppearResPath);
			list.Add(m_sceneActorDisappearResPath);
			list.Add(m_zhuanChangYouResPath);
			list.Add(m_zhuanChangZuoResPath);
			list.Add("Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/YiYiClip.asset");
		}
		ConfigDataUnrealSeaShenMoUIComplement configDataUnrealSeaShenMoUIComplement = ConfigDataLoader.Instance.GetConfigDataUnrealSeaShenMoUIComplement(m_unrealSeaId);
		if (configDataUnrealSeaShenMoUIComplement != null)
		{
			ConfigDataTimeLineInfo configDataTimeLineInfo = ConfigDataLoader.Instance.GetConfigDataTimeLineInfo(configDataUnrealSeaShenMoUIComplement.TimeLineID);
			if (configDataTimeLineInfo != null)
			{
				list.Add(configDataTimeLineInfo.ResPath);
			}
			list.Add(configDataUnrealSeaShenMoUIComplement.ScreenSpaceDissolveSettingPath);
		}
		return list;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		EnablePipelineStateMask(PipeLineStateMaskType.SwitchScene);
		m_preUnrealSeaId = 0;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (configDataUnrealSeaSetting.StartID > m_unrealSeaId || configDataUnrealSeaSetting.EndID < m_unrealSeaId)
		{
			m_unrealSeaId = 0;
		}
		if (m_unrealSeaId != 0)
		{
			return;
		}
		m_unrealSeaId = configDataUnrealSeaSetting.StartID;
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			if (ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i) != null)
			{
				if (!CheckSectionOpen(m_activityId, i))
				{
					break;
				}
				m_unrealSeaId = i;
				if (!GameStaticVar.gamePlayer._0024Qae(i))
				{
					break;
				}
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			WorldMapUtil.HideScene();
			m_mainCtrl.InitPanel(m_activityId, m_settingId, m_activityInfo);
		}
		if (m_sceneCtrl != null && IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.SwitchScene))
		{
			EnableUIInput(p1: false, p2: false);
			m_sceneCtrl.SwitchScene(m_preUnrealSeaId, m_unrealSeaId, () =>
			{
				EnableUIInput(p1: true, p2: true);
			});
			m_mainCtrl.SwitchScene(m_preUnrealSeaId, m_unrealSeaId);
		}
		m_mainCtrl.UpdatePanel(m_activityInfo, m_unrealSeaId, m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		if (LocalUserConfig.Instance.Data.UnrealSeaShenMoPVPlayId != m_activityId)
		{
			PlayPv(() =>
			{
				LocalUserConfig.Instance.Data.UnrealSeaShenMoPVPlayId = m_activityId;
				LocalUserConfig.Instance.Save();
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			});
		}
		else
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (State == TaskState.Running && m_sceneCtrl != null)
		{
			m_sceneCtrl.OnTick();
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
		Debug.Log("UnrealSeaShenMoUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			WorldMapUtil.ShowScene();
			ReturnPrevUITask();
			Stop();
		});
	}

	private void OnBattleButtonClick(UIControllerBase p1)
	{
		Debug.Log("UnrealSeaShenMoUITask.OnBattleButtonClick");
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(m_unrealSeaId);
		if (configDataUnrealSeaInfo == null)
		{
			return;
		}
		if (configDataUnrealSeaInfo.DialogSectionId != 0)
		{
			DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(m_unrealSeaId).DialogId, DialogCallType.Normal, (int num) =>
			{
				OnDlgEnd(m_unrealSeaId);
			});
			return;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
		int activityId = m_activityId;
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
		UnRealSeaBattleReqNetTask unRealSeaBattleReqNetTask = new UnRealSeaBattleReqNetTask(activityId, configDataUnrealSeaLevelInfo);
		unRealSeaBattleReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is UnRealSeaBattleReqNetTask { IsNetworkError: false, Result: 0 })
			{
				BattleStaticVar.PreIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
			}
		};
		unRealSeaBattleReqNetTask.Start();
	}

	private void OnLevelItemClick(int p1)
	{
		Debug.Log("UnrealSeaShenMoUITask.OnLevelItemClick");
		if (m_unrealSeaId != p1 && CheckSectionOpen(m_activityId, p1, p3: true))
		{
			m_preUnrealSeaId = m_unrealSeaId;
			m_unrealSeaId = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchScene);
			StartUpdatePipeLine();
		}
	}

	private void OnPvButtonClick(UIControllerBase p1)
	{
		Debug.Log("UnrealSeaShenMoUITask.OnPvButtonClick");
		PlayPv();
	}

	private void OnShopButtonClick(UIControllerBase p1)
	{
		Debug.Log("UnrealSeaShenMoUITask.OnShopButtonClick");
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

	private bool CheckSectionOpen(int p1, int p2, bool p3 = false)
	{
		int p4 = 0;
		if (!GameStaticVar.gamePlayer._0024Rae(p1, p2, out p4))
		{
			if (p3)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p1);
				if (iLBOperationalActivityBase != null)
				{
					switch (p4)
					{
					case 7310:
					{
						DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
						DateTime dateTime = iLBOperationalActivityBase._0024Gke();
						ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p2);
						if (configDataUnrealSeaInfo.DaysSinceFuncOpen <= 0)
						{
							break;
						}
						DateTime p5 = dateTime.AddDays(configDataUnrealSeaInfo.DaysSinceFuncOpen);
						p5 = GameStaticVar.gamePlayer._0024FJD(p5);
						if (currServerTime < p5)
						{
							TimeSpan timeSpan = p5 - currServerTime;
							if (timeSpan.Days > 0)
							{
								TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterDays), timeSpan.Days + 1));
								return false;
							}
							if (timeSpan.Hours > 0)
							{
								TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterTip), string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XFormat_X_Hour), timeSpan.Hours)));
								return false;
							}
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterTip), string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Format_Minute), (timeSpan.Minutes <= 0) ? 1 : timeSpan.Minutes)));
							return false;
						}
						break;
					}
					case 7303:
						p4 = 7302;
						break;
					}
				}
				TipWindowUITask.ShowTipWindow(p4, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		return true;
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
			m_activityInfo = uIIntentCustom.GetClassParam<ILBOperationalActivityBase>(ParamKey_ActivityInfo);
			m_activityId = uIIntentCustom.GetStructParam<int>(ParamKey_ActivityId);
			m_settingId = uIIntentCustom.GetStructParam<int>(ParamKey_SettingId);
			m_unrealSeaId = uIIntentCustom.GetStructParam<int>(ParamKey_UnrealSeaId);
		}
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
}
