using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class FestivalUITask(string _1) : UITask(typeof(FestivalUITask).Name)
{
	private FestivalUIController m_mainCtrl;

	private FestivalSceneController m_sceneCtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private ConfigDataFestiveValueInfo m_festiveValueConf;

	private CampTimeLinePlayer m_timeLinePlayer = new CampTimeLinePlayer();

	private LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "FestivalUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2026Prefab_ABS/SpringFestival2026MainUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "FestivalSceneUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LanZhou01Series/Maps/NewYear01_ABS/NewYearHouse01.unity"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FestivalUILayer",
			m_attachPath = "/",
			m_ctrlName = "FestivalUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FestivalUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITaskWithLevel(Action _1 = null)
	{
		StartUITaskWithNet(null, () =>
		{
			UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FestivalUITask).Name);
			FestivalLevelUITask.StartUITask(FestivalUtility.GetFestivalLevelInfo()._0024pIe(), uIIntentCustom);
		});
	}

	public static void StartUITaskWithNet(UIIntent _1, Action _1 = null, Action _1 = null)
	{
		List<string> list = new List<string>();
		foreach (ReceiveWordInfo item in GameStaticVar.gamePlayer._0024RuD())
		{
			if (item.m_source == ReceiveWordSource.Friend)
			{
				list.Add(item.m_friendUserId);
			}
		}
		GetUserSummaryNetTask getUserSummaryNetTask = new GetUserSummaryNetTask(list);
		getUserSummaryNetTask.EventOnStop += (Task task) =>
		{
			GetUserSummaryNetTask getUserSummaryNetTask2 = task as GetUserSummaryNetTask;
			if (getUserSummaryNetTask2.Result == 0)
			{
				FestivalStaticVar.AddReceiveWordUsers(getUserSummaryNetTask2.m_summaries);
				LoadingUITask.StartLoadingUITask(LoadingType.Normal, () =>
				{
					AudioPlayUtility.ClearMusicStack();
					WorldMapUtil.DestroyScene(false, false);
					CommonUITask.Instance.StartUnLoadUnUseAssetWithoutBundle(() =>
					{
						LoadEndAction(_1, _1);
					});
					if (_1 != null)
					{
						_1();
					}
				});
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(getUserSummaryNetTask2.Result);
			}
		};
		getUserSummaryNetTask.Start();
	}

	private static void LoadEndAction(UIIntent _1, Action _1)
	{
		StartUITask(_1, () =>
		{
			if (_1 != null)
			{
				_1();
			}
			LoadingUITask.StopLoadingUITask();
			UIUtility.UITaskLoadAllResCompleted(typeof(FestivalUITask));
		});
	}

	public static FestivalUITask StartUITask(UIIntent _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FestivalUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is FestivalUITask result))
		{
			Debug.LogError("start FestivalUITask error! ");
			return null;
		}
		if (CampMapTask.Instance != null)
		{
			CampMapTask.Instance.SetCameraEnable(_1: true);
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		PlayBGM();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.SpringFestival);
		}
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		PlayBGM();
		return base.OnResume(_1, _1);
	}

	private void PlayBGM()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_NewYearMap");
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.SpringFestival);
		}
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void StartLoadStaticRes()
	{
		if (m_festiveValueConf != null)
		{
			m_layerDescArray[1].m_layerResPath = m_festiveValueConf.ScenePath;
		}
		base.StartLoadStaticRes();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.Tick();
		}
		UpdateTitlePos(Time.deltaTime);
		m_timeLinePlayer.Update(null);
	}

	protected override void OnLoadStaticResCompleted()
	{
		base.OnLoadStaticResCompleted();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FestivalUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_backButton", Festival_EventOnClose);
				m_mainCtrl.SetButtonClickListener("m_headInfoGroup", OnGetBtnCb);
				m_mainCtrl.SetButtonClickListener("m_redEnvelopes", OnEnvelopeCb);
				m_mainCtrl.SetButtonClickListener("m_explainButton", OnPreviewCb);
				m_mainCtrl.EventFunType += MainCtrlOnEventFunType;
			}
			if (m_layerArray.Length > 1)
			{
				m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
				m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<FestivalSceneController>(m_unitySceneLayer.gameObject);
				m_sceneCtrl.Init(m_unitySceneLayer);
			}
			Singleton<EventManager>.Instance._0024qNb(EventID.SpringFestival_RedPointUpdate, OnRedPointUpdate);
			UpdateTitlePos(0f);
		}
	}

	private void PlayerContextOnEventOnWordsAuspiciousReceiveWordNtf(List<ReceiveWordInfo> _1)
	{
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_mainCtrl.EventFunType -= MainCtrlOnEventFunType;
		Singleton<EventManager>.Instance._0024SNb(EventID.SpringFestival_RedPointUpdate, OnRedPointUpdate);
	}

	private void MainCtrlOnEventFunType(FestivalUIItemBaseController _1)
	{
		FestivalSpUtils.JumpFestivalSubEntry(_1.EntryParam, this);
	}

	private void Festival_EventOnClose(UIControllerBase _1)
	{
		Stop();
		UIIntent retIntent = (m_currIntent as UIIntentReturnable)?.PrevTaskIntent;
		bool flag = retIntent == null || retIntent.TargetTaskName == typeof(WorldMapUITask).Name;
		WorldMapUtil.CreateCampScene(() =>
		{
			if (retIntent != null)
			{
				ReturnPrevUITask();
			}
		}, !flag, !flag);
	}

	private void OnGetBtnCb(UIControllerBase _1)
	{
		if (FestivalUtility.CanReceiveReward(out var _))
		{
			StartReceiveReward();
		}
	}

	private void StartReceiveReward()
	{
		ILBSpringFestivalOperationalBase festivalInfo = FestivalUtility.GetFestivalInfo();
		if (festivalInfo != null)
		{
			int num = festivalInfo._0024sje();
			int maxLevel = ConfigDataFestiveValueInfo.GetMaxLevel(festivalInfo._0024rje());
			if (num < maxLevel)
			{
				StartSpringFestivalFestiveLevelRewardNetTask();
			}
			else
			{
				StartSpringFestivalDecorateBoxNetTask();
			}
		}
	}

	private void OnEnvelopeCb(UIControllerBase _1)
	{
		FestivalSpUtils.JumpFestivalSubEntry(FestivalSubEntryParamInstance.WordsAuspiciousV1, this);
	}

	private void OnPreviewCb(UIControllerBase _1)
	{
		if (FestivalUtility.CanReceiveReward(out var _))
		{
			StartReceiveReward();
		}
		else
		{
			ShowPreRewardItem();
		}
	}

	private void ShowPreRewardItem()
	{
		ILBSpringFestivalOperationalBase festivalInfo = FestivalUtility.GetFestivalInfo();
		if (festivalInfo == null)
		{
			return;
		}
		int num = festivalInfo._0024sje();
		Dictionary<int, ConfigDataFestiveValueInfo> allConfig = ConfigDataFestiveValueInfo.GetAllConfig(festivalInfo._0024rje());
		List<ShowRewardListInfo> list = new List<ShowRewardListInfo>();
		foreach (KeyValuePair<int, ConfigDataFestiveValueInfo> item2 in allConfig)
		{
			List<BagItem>  = new List<BagItem>();
			int num2 = 0;
			string text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SpringFestivalTip6), item2.Key);
			bool flag = false;
			if (item2.Value.FestiveValueRewards != 0)
			{
				num2 = item2.Value.FestiveValueRewards;
				flag = num > item2.Key;
			}
			else
			{
				num2 = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(festivalInfo._0024rje()).DecorateBox;
				text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_SpringFestivalTip9);
				flag = false;
			}
			CommonLogicUtil.ConvertDropIdToBagItemBase(num2, out );
			ShowRewardListInfo item = new ShowRewardListInfo(, text, flag, 0);
			list.Add(item);
		}
		ShowRewardListUITask.StartUITask(list);
	}

	private void OnRedPointUpdate()
	{
		if (State == TaskState.Running)
		{
			FestivalUtility.StartGetFriendNetTask(() =>
			{
				UpdateView();
			});
		}
	}

	protected override void UpdateView()
	{
		bool flag = PlayTimeLine(() =>
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		});
		if ((m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine) && !flag)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_sceneCtrl.UpdateCharacter();
		FestivalUtility.UpdateRedPoint();
		m_mainCtrl.UpdateView();
		LocalUserConfig.Instance.Data.FestivalValueId = m_festiveValueConf.ID;
		LocalUserConfig.Instance.Save();
	}

	protected override void PostUpdateView()
	{
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			ILBSpringFestivalOperationalBase festivalInfo = FestivalUtility.GetFestivalInfo();
			if (festivalInfo != null)
			{
				m_festiveValueConf = ConfigDataFestiveValueInfo.GetConfig(festivalInfo._0024rje(), festivalInfo._0024sje());
			}
		}
	}

	public void UpdateTitlePos(float _1)
	{
		if (m_sceneCtrl == null)
		{
			return;
		}
		List<FestivalSubEntryParam> funDesc = m_sceneCtrl.GetFunDesc();
		if (funDesc.Count == 0 || m_sceneCtrl.CampCamera == null)
		{
			return;
		}
		foreach (FestivalUIItemController itemUICtrl in m_mainCtrl.m_itemUICtrls)
		{
			foreach (FestivalSubEntryParam item in funDesc)
			{
				if (item.Equals(itemUICtrl.EntryParam))
				{
					itemUICtrl.UpdateItemPos(_1, m_sceneCtrl.CampCamera, item.gameObject, 0f);
					break;
				}
			}
		}
		List<FestivalUIItemCharNameController> list = m_mainCtrl.m_charNamePool.GetList();
		List<GameObject> dummysTra = m_sceneCtrl.m_dummysTra;
		for (int i = 0; i < list.Count && i < dummysTra.Count; i++)
		{
			FestivalUIItemCharNameController festivalUIItemCharNameController = list.get_Item(i);
			GameObject gameObject = dummysTra.get_Item(i);
			if (festivalUIItemCharNameController.gameObject.activeInHierarchy)
			{
				festivalUIItemCharNameController.UpdateItemPos(_1, m_sceneCtrl.CampCamera, gameObject, 0f);
			}
		}
	}

	public Camera GetCampCamera()
	{
		return m_sceneCtrl.CampCamera;
	}

	public bool PlayTimeLine(Action _1)
	{
		if (!CanPlayTimeLine())
		{
			return false;
		}
		string startTimeline = m_festiveValueConf.StartTimeline;
		if (string.IsNullOrEmpty(startTimeline))
		{
			return true;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(startTimeline);
		if (asset != null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			m_mainCtrl.SetActiveSafely(_1: false);
			m_timeLinePlayer.PlayTimeLine(gameObject, _1: true, m_sceneCtrl.CampCamera.GetComponent<CinemachineBrain>(), () =>
			{
				m_mainCtrl.SetActiveSafely(_1: true);
				if (_1 != null)
				{
					_1();
				}
			}, null);
			return true;
		}
		return false;
	}

	private bool CanPlayTimeLine()
	{
		if (m_festiveValueConf == null || string.IsNullOrEmpty(m_festiveValueConf.StartTimeline))
		{
			return false;
		}
		if (m_festiveValueConf.ID > LocalUserConfig.Instance.Data.FestivalValueId)
		{
			return true;
		}
		return false;
	}

	private void StartSpringFestivalFestiveLevelRewardNetTask()
	{
		GetSpringFestivalFestiveLevelRewardNetTask getSpringFestivalFestiveLevelRewardNetTask = new GetSpringFestivalFestiveLevelRewardNetTask();
		getSpringFestivalFestiveLevelRewardNetTask.EventOnStop += (Task task) =>
		{
			if (task is GetSpringFestivalFestiveLevelRewardNetTask { IsNetworkError: false } getSpringFestivalFestiveLevelRewardNetTask2)
			{
				if (getSpringFestivalFestiveLevelRewardNetTask2.Result == 0)
				{
					ShowRewardUITask.StartUITask(getSpringFestivalFestiveLevelRewardNetTask2.m_rewardItems, _1: false, () =>
					{
						Stop();
						LoadingUITask.StartLoadingUITask(LoadingType.Normal, () =>
						{
							StartUITask((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null, () =>
							{
								LoadingUITask.StopLoadingUITask();
								UIUtility.UITaskLoadAllResCompleted(typeof(FestivalUITask));
							});
						});
					});
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(getSpringFestivalFestiveLevelRewardNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		getSpringFestivalFestiveLevelRewardNetTask.Start();
	}

	private void StartSpringFestivalDecorateBoxNetTask()
	{
		GetSpringFestivalDecorateBoxNetTask getSpringFestivalDecorateBoxNetTask = new GetSpringFestivalDecorateBoxNetTask();
		getSpringFestivalDecorateBoxNetTask.EventOnStop += (Task task) =>
		{
			if (task is GetSpringFestivalDecorateBoxNetTask { IsNetworkError: false } getSpringFestivalDecorateBoxNetTask2)
			{
				if (getSpringFestivalDecorateBoxNetTask2.Result == 0)
				{
					ShowRewardUITask.StartUITask(getSpringFestivalDecorateBoxNetTask2.m_rewardItems);
					StartUpdatePipeLine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(getSpringFestivalDecorateBoxNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ComposeItemNetTask is null or error !");
			}
		};
		getSpringFestivalDecorateBoxNetTask.Start();
	}
}
