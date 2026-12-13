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

public class FestivalShiTangUITask(string _1) : UITask(_1)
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

	public static bool IsActivityOpen(bool _1)
	{
		return FestivalSpUtils.CheckFestivalFunOpen(FestivalSubEntryParamInstance.ShiTang, _1);
	}

	public static bool HaveRedPoint()
	{
		int key = GameStaticVar.gamePlayer._0024FTD(FestivalSubEntryParamInstance.ShiTang.ActivityType)?._0024dCe() ?? 0;
		ConfigDataLoader.Instance.GetAllRelatedActivityMissions().TryGetValue(key, out var value);
		bool flag = CommonActivityAchievementUITask.HasRedPoint(value);
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_ShiTang, flag ? 1 : 0);
		return flag;
	}

	public static bool StartUITask(UIIntent _1, Action _1 = null)
	{
		if (!IsActivityOpen(_1: true))
		{
			return false;
		}
		int num = GameStaticVar.gamePlayer._0024FTD(FestivalSubEntryParamInstance.ShiTang.ActivityType)?._0024dCe() ?? 0;
		int settingId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(num);
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(settingId);
		if (configDataUnrealSeaSetting == null)
		{
			Debug.LogError("FestivalShiTangUITask StartUITask settingId is invalid, activityId:" + num);
			return false;
		}
		if (!GameStaticVar.gamePlayer._0024xTD(configDataUnrealSeaSetting.StartID))
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(configDataUnrealSeaSetting.StartID);
			CompleteDialogSection(settingId, configDataUnrealSeaInfo, (bool flag) =>
			{
				if (flag)
				{
					StartUITaskInternal(_1, settingId, _1);
				}
			});
		}
		else
		{
			StartUITaskInternal(_1, settingId, _1);
		}
		return true;
	}

	protected static void StartUITaskInternal(UIIntent _1, int _1, Action _1 = null)
	{
		bool isTaskPipelineEnd = false;
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			if (_1 != null)
			{
				_1();
			}
			if (isTaskPipelineEnd)
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			}
		}, FadeStyle.Black, 0f, 0f);
		Action<bool> action = delegate
		{
			isTaskPipelineEnd = true;
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		};
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FestivalShiTangUITask).Name);
		uIIntentReturnable.SetParam("id", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, action);
	}

	protected static void CompleteDialogSection(int _1, ConfigDataUnrealSeaInfo _1, Action<bool> _1)
	{
		if (_1 == null || _1.DialogSectionId == 0)
		{
			return;
		}
		ConfigDataUnrealSeaDialogSectionInfo conf = ConfigDataLoader.Instance.GetConfigDataUnrealSeaDialogSectionInfo(_1.DialogSectionId);
		bool isComplete = GameStaticVar.gamePlayer._0024xTD(_1.ID);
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
				if (_1 != null)
				{
					_1(num == 0);
				}
			}
		};
		Action<int> sendMsg = (int num) =>
		{
			UnRealSeaDialogueFinishNetTask unRealSeaDialogueFinishNetTask = new UnRealSeaDialogueFinishNetTask(ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1).ActivityID, num);
			unRealSeaDialogueFinishNetTask.EventOnUnrealSeaDlgRecRewardAck = sendMsgBack;
			unRealSeaDialogueFinishNetTask.Start();
		};
		DialogUITask.StartDialogUITask(conf.DialogId, DialogCallType.Normal, delegate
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

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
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
			PlayUIProcess(m_mainCtrl.GetShowUIProcess(_1: true));
		}
		HaveRedPoint();
		m_mainCtrl.UpdatePanel(flag, m_settingId, m_unrealSeaInfoList);
		m_mainCtrl.UpdateSelectLevel((m_curSeaInfoIndex >= 0) ? m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex) : null, flag);
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(FestivalSubEntryParamInstance.ShiTang.ActivityType);
		FunctionDescUITask.StartTask((iLBOperationalActivityBase == null) ? null : ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(iLBOperationalActivityBase._0024dCe()));
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_mainCtrl.GetCloseUIProcess(), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnTaskBtnClick(UIControllerBase _1)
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

	private void OnStartBtnClick(UIControllerBase _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId)?.ActivityID ?? 0;
		if (IsActivityOpen(_1: true))
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = m_unrealSeaInfoList.get_Item(m_curSeaInfoIndex);
			if (!GameStaticVar.gamePlayer._0024yTD(num, configDataUnrealSeaInfo.ID, out var _2))
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return;
			}
			PlayUIProcess(m_mainCtrl.GetPanelUIProcess());
			m_mainCtrl.UpdateContentPanel(configDataUnrealSeaInfo);
		}
	}

	private void OnSeaItemConfirmClick(ConfigDataUnrealSeaInfo _1)
	{
		Action sceneAction = () =>
		{
			UIManager.Instance.GlobalUIInputEnable("FestivalShiTangUITask", _1: false);
			m_sceneCtrl.ShowEffect(_1, () =>
			{
				UIManager.Instance.GlobalUIInputEnable("FestivalShiTangUITask", _1: true);
				PostDelayTimeExecuteAction(() =>
				{
					m_sceneCtrl.DespawnActors();
				}, 0.5f);
				CompleteDialogSection(m_settingId, _1, (bool flag) =>
				{
					if (flag)
					{
						AutoSelectNextSeaInfo();
						StartUpdatePipeLine();
					}
				});
			});
		};
		PlayUIProcess(m_mainCtrl.GetPanelUIProcess(_1: true), _1: true, delegate
		{
			sceneAction();
			m_mainCtrl.m_contentPanelStateCtrl.SetActiveSafely(_1: false);
		});
	}

	private void OnSeaItemClick(ConfigDataUnrealSeaInfo _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		if (!GameStaticVar.gamePlayer._0024yTD(configDataUnrealSeaSetting.ActivityID, _1.ID, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		int num = m_unrealSeaInfoList.IndexOf(_1);
		if (m_curSeaInfoIndex != num)
		{
			m_curSeaInfoIndex = num;
			m_mainCtrl.UpdateSelectLevel(_1, _1: false);
		}
	}

	private void AutoSelectNextSeaInfo()
	{
		int curSeaInfoIndex = -1;
		int  = 0;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(m_settingId);
		for (int i = 0; i < m_unrealSeaInfoList.Count; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = m_unrealSeaInfoList.get_Item(i);
			bool flag = GameStaticVar.gamePlayer._0024yTD(configDataUnrealSeaSetting.ActivityID, configDataUnrealSeaInfo.ID, out );
			bool flag2 = GameStaticVar.gamePlayer._0024xTD(configDataUnrealSeaInfo.ID);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_BuYanChou");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
