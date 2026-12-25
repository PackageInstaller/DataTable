using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FestivalShiTangUITask(string p1) : UITask(p1)
{
	private FestivalShiTangUIController m_mainCtrl;

	private FestivalShiTangSceneController m_sceneCtrl;

	private List<ConfigDataUnrealSeaInfo> m_unrealSeaInfoList = new List<ConfigDataUnrealSeaInfo>();

	private int m_settingId;

	private int m_curSeaInfoIndex = -1;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FestivalShiTangUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2026Prefab_ABS/SpringFestival2026PlayUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FestivalShiTangSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/SandCastle01Series/Maps/Camp_ShiTang_ABS/Camp_ShiTang.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FestivalShiTangUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FestivalShiTangUIController"),
			m_ctrlName = "FestivalShiTangUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool IsActivityOpen(bool p1)
	{
		return FestivalSpUtils.CheckFestivalFunOpen(FestivalSubEntryParamInstance.ShiTang, p1);
	}

	public static bool HaveRedPoint()
	{
		int key = GameStaticVar.gamePlayer._0024zZD(FestivalSubEntryParamInstance.ShiTang.ActivityType)?._0024eke() ?? 0;
		ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(key, out var value);
		bool flag = CommonActivityAchievementUITask.HasRedPoint(value);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_ShiTang, flag ? 1 : 0);
		return flag;
	}

	public static bool StartUITask(UIIntent p1, Action p2 = null)
	{
		if (!IsActivityOpen(p1: true))
		{
			return false;
		}
		int p3 = GameStaticVar.gamePlayer._0024zZD(FestivalSubEntryParamInstance.ShiTang.ActivityType)?._0024eke() ?? 0;
		int settingId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p3);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(settingId);
		if (configDataUnrealSeaSetting == null)
		{
			Debug.LogError("FestivalShiTangUITask StartUITask settingId is invalid, activityId:" + p3);
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024Qae(configDataUnrealSeaSetting.StartID))
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaSetting.StartID);
			CompleteDialogSection(settingId, configDataUnrealSeaInfo, (bool flag) =>
			{
				if (flag)
				{
					StartUITaskInternal(p1, settingId, p2);
				}
			});
		}
		else
		{
			StartUITaskInternal(p1, settingId, p2);
		}
		return true;
	}

	protected static void StartUITaskInternal(UIIntent p1, int p2, Action p3 = null)
	{
		bool isTaskPipelineEnd = false;
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (p3 != null)
			{
				p3();
			}
			if (isTaskPipelineEnd)
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}
		}, FadeStyle.Black, 0f, 0f);
		Action<bool> p4 = (bool flag) =>
		{
			isTaskPipelineEnd = true;
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		};
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FestivalShiTangUITask).Name);
		uIIntentReturnable.SetParam("id", p2);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p4);
	}

	protected static void CompleteDialogSection(int p1, ConfigDataUnrealSeaInfo p2, Action<bool> p3)
	{
		if (p2 == null || p2.DialogSectionId == 0)
		{
			return;
		}
		ConfigDataUnrealSeaDialogSectionInfo conf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(p2.DialogSectionId);
		bool isComplete = GameStaticVar.gamePlayer._0024Qae(p2.ID);
		Action<int, int, List<BagItem>> sendMsgBack = (int num, int num2, List<BagItem> list) =>
		{
			if (num != 0)
			{
				TipWindowUITask.ShowTipWindow(num, TipWindowUITask.TipType.Normal);
			}
			else
			{
				if (list != null && list.Count > 0)
				{
					ShowRewardUITask.StartUITask(list);
				}
				if (p3 != null)
				{
					p3(num == 0);
				}
			}
		};
		Action<int> sendMsg = (int p4) =>
		{
			UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1).ActivityID, p4);
			unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = sendMsgBack;
			unRealSeaDialogueFinishNetTask.Start();
		};
		DialogUITask.StartDialogUITask(conf.DialogId, DialogCallType.Normal, (int num) =>
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(DialogUITask).Name);
			if (uITaskBase != null && uITaskBase.State != TaskState.Stopped)
			{
				if (!isComplete)
				{
					sendMsg(conf.ID);
				}
				else
				{
					sendMsgBack(0, conf.ID, null);
				}
			}
		});
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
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
		m_sceneCtrl.Clear();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FestivalShiTangUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_taskButton", OnTaskBtnClick);
			m_mainCtrl.SetButtonClickListener("m_startButton", OnStartBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnExplainBtnClick);
			m_mainCtrl.OnLevelClick = OnSeaItemClick;
			m_mainCtrl.OnLevelConfirmClick = OnSeaItemConfirmClick;
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (!(unitySceneLayer == null))
		{
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<FestivalShiTangSceneController>(unitySceneLayer.LayerCamera.gameObject);
			m_sceneCtrl.InitLayer(unitySceneLayer);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_unrealSeaInfoList.Clear();
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		m_settingId = uIIntentCustom.GetStructParam<int>("id");
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		for (int i = configDataUnrealSeaSetting.StartID; i <= configDataUnrealSeaSetting.EndID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			ConfigDataFestiveShiTang configDataFestiveShiTang = ConfigDataLoader.Instance.GetConfigDataFestiveShiTang(i);
			if (configDataUnrealSeaInfo != null && configDataFestiveShiTang != null)
			{
				m_unrealSeaInfoList.Add(configDataUnrealSeaInfo);
			}
		}
		AutoSelectNextSeaInfo();
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(p1: true));
		}
		HaveRedPoint();
		m_mainCtrl.UpdatePanel(flag, m_settingId, m_unrealSeaInfoList);
		m_mainCtrl.UpdateSelectLevel((m_curSeaInfoIndex >= 0) ? m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex) : null, flag);
	}

	private void OnExplainBtnClick(UIControllerBase p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(FestivalSubEntryParamInstance.ShiTang.ActivityType);
		FunctionDescUITask.StartTask((iLBOperationalActivityBase == null) ? null : ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(iLBOperationalActivityBase._0024eke()));
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetCloseUIProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnTaskBtnClick(UIControllerBase p1)
	{
		int key = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId)?.ActivityID ?? 0;
		Debug.Log("FestivalShiTangUITask.OnTaskBtnClick " + key);
		ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(key, out var value);
		CommonActivityAchievementUITask.StartUITask(m_currIntent, value, null, () =>
		{
			if (State == TaskState.Running)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private void OnStartBtnClick(UIControllerBase p1)
	{
		int p2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId)?.ActivityID ?? 0;
		if (IsActivityOpen(p1: true))
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex);
			if (!GameStaticVar.gamePlayer._0024Rae(p2, configDataUnrealSeaInfo.ID, out var p3))
			{
				CommonUtility.ShowErrorCodeStringInfo(p3);
				return;
			}
			PlayUIProcess(m_mainCtrl.GetPanelUIProcess());
			m_mainCtrl.UpdateContentPanel(configDataUnrealSeaInfo);
		}
	}

	private void OnSeaItemConfirmClick(ConfigDataUnrealSeaInfo p1)
	{
		Action sceneAction = () =>
		{
			UIManager.Instance.GlobalUIInputEnable("FestivalShiTangUITask", p2: false);
			m_sceneCtrl.ShowEffect(p1, () =>
			{
				UIManager.Instance.GlobalUIInputEnable("FestivalShiTangUITask", p2: true);
				PostDelayTimeExecuteAction(() =>
				{
					m_sceneCtrl.DespawnActors();
				}, 0.5f);
				CompleteDialogSection(m_settingId, p1, (bool flag) =>
				{
					if (flag)
					{
						AutoSelectNextSeaInfo();
						StartUpdatePipeLine();
					}
				});
			});
		};
		PlayUIProcess(m_mainCtrl.GetPanelUIProcess(p1: true), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			sceneAction();
			m_mainCtrl.m_contentPanelStateCtrl.SetActiveSafely(p2: false);
		});
	}

	private void OnSeaItemClick(ConfigDataUnrealSeaInfo p1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!GameStaticVar.gamePlayer._0024Rae(configDataUnrealSeaSetting.ActivityID, p1.ID, out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		int num = m_unrealSeaInfoList.IndexOf(p1);
		if (m_curSeaInfoIndex != num)
		{
			m_curSeaInfoIndex = num;
			m_mainCtrl.UpdateSelectLevel(p1, p2: false);
		}
	}

	private void AutoSelectNextSeaInfo()
	{
		int curSeaInfoIndex = -1;
		int p = 0;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		for (int i = 0; i < m_unrealSeaInfoList.Count; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = m_unrealSeaInfoList.get_Item(i);
			bool flag = GameStaticVar.gamePlayer._0024Rae(configDataUnrealSeaSetting.ActivityID, configDataUnrealSeaInfo.ID, out p);
			bool flag2 = GameStaticVar.gamePlayer._0024Qae(configDataUnrealSeaInfo.ID);
			if ((flag && !flag2) | flag2)
			{
				curSeaInfoIndex = i;
			}
			if (!flag)
			{
				break;
			}
		}
		m_curSeaInfoIndex = curSeaInfoIndex;
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BuYanChou");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
