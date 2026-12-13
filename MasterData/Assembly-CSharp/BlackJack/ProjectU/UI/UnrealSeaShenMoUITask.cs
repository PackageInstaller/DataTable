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

public class UnrealSeaShenMoUITask(string _1) : UITask(typeof(UnrealSeaShenMoUITask).Name)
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

	public static UnrealSeaShenMoUITask StartUITaskByActivityId(UIIntent _1, int _1, int _1 = 0, Action _1 = null, Action<bool> _1 = null)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(_1);
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		if (unrealSeaSettingIdByActivityId != 0)
		{
			return StartUITask(_1, unrealSeaSettingIdByActivityId, iLBOperationalActivityBase, _1, _1, _1, _1);
		}
		return null;
	}

	private static UnrealSeaShenMoUITask StartUITask(UIIntent _1, int _1, ILBOperationalActivityBase _1, int _1, int _1 = 0, Action _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(UnrealSeaShenMoUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_ActivityInfo, _1);
		uIIntentReturnable.SetParam(ParamKey_SettingId, _1);
		uIIntentReturnable.SetParam(ParamKey_UnrealSeaId, _1);
		uIIntentReturnable.SetParam(ParamKey_ActivityId, _1);
		UnrealSeaShenMoUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) as UnrealSeaShenMoUITask;
		if (obj == null)
		{
			Debug.LogError("start UnrealSeaShenMoUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null, FadeStyle.Black, 0f);
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnPause()
	{
		base.OnPause();
		WorldMapUtil.ShowScene();
		EnableUIInput(true, true);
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
		EnableUIInput(true, true);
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
				if (!GameStaticVar.gamePlayer._0024OzD(i))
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
			EnableUIInput(false, false);
			m_sceneCtrl.SwitchScene(m_preUnrealSeaId, m_unrealSeaId, () =>
			{
				EnableUIInput(true, true);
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
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			});
		}
		else
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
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
		int dayOfYear = UnnaturalTimeCalculator._0024vMb(m_playerContext.GetCurrServerTime()).DayOfYear;
		if (!m_playerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear))
		{
			m_playerContext.GamePlayer._0024wzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward);
			m_playerContext.GamePlayer._0024Xzd(GameFunctionType.GameFunctionType_UnrealSeaStarReward, dayOfYear);
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("UnrealSeaShenMoUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			WorldMapUtil.ShowScene();
			ReturnPrevUITask();
			Stop();
		});
	}

	private void OnBattleButtonClick(UIControllerBase _1)
	{
		Debug.Log("UnrealSeaShenMoUITask.OnBattleButtonClick");
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(m_unrealSeaId);
		if (configDataUnrealSeaInfo == null)
		{
			return;
		}
		if (configDataUnrealSeaInfo.DialogSectionId != 0)
		{
			DialogUITask.StartDialogUITask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(m_unrealSeaId).DialogId, DialogCallType.Normal, delegate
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

	private void OnLevelItemClick(int _1)
	{
		Debug.Log("UnrealSeaShenMoUITask.OnLevelItemClick");
		if (m_unrealSeaId != _1 && CheckSectionOpen(m_activityId, _1, _1: true))
		{
			m_preUnrealSeaId = m_unrealSeaId;
			m_unrealSeaId = _1;
			EnablePipelineStateMask(PipeLineStateMaskType.SwitchScene);
			StartUpdatePipeLine();
		}
	}

	private void OnPvButtonClick(UIControllerBase _1)
	{
		Debug.Log("UnrealSeaShenMoUITask.OnPvButtonClick");
		PlayPv();
	}

	private void OnShopButtonClick(UIControllerBase _1)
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

	private bool CheckSectionOpen(int _1, int _1, bool _1 = false)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024PzD(_1, _1, out _2))
		{
			if (_1)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(_1);
				if (iLBOperationalActivityBase != null)
				{
					switch (_2)
					{
					case 7310:
					{
						DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
						DateTime dateTime = iLBOperationalActivityBase._0024RIe();
						ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
						if (configDataUnrealSeaInfo.DaysSinceFuncOpen <= 0)
						{
							break;
						}
						DateTime dateTime2 = dateTime.AddDays(configDataUnrealSeaInfo.DaysSinceFuncOpen);
						dateTime2 = GameStaticVar.gamePlayer._0024DID(dateTime2);
						if (currServerTime < dateTime2)
						{
							TimeSpan timeSpan = dateTime2 - currServerTime;
							if (timeSpan.Days > 0)
							{
								TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityUnLockAfterDays), timeSpan.Days + 1));
								return false;
							}
							if (timeSpan.Hours > 0)
							{
								TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityUnLockAfterTip), string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XFormat_X_Hour), timeSpan.Hours)));
								return false;
							}
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityUnLockAfterTip), string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_Format_Minute), (timeSpan.Minutes <= 0) ? 1 : timeSpan.Minutes)));
							return false;
						}
						break;
					}
					case 7303:
						_2 = 7302;
						break;
					}
				}
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			}
			return false;
		}
		return true;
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

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
