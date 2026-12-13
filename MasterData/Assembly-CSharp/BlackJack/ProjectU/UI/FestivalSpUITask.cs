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

public class FestivalSpUITask(string _1) : UITask(typeof(FestivalSpUITask).Name)
{
	private FestivalSpUIController m_mainCtrl;

	private FestivalSpSceneController m_sceneCtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private ConfigDataFestiveValueInfo m_festiveValueConf;

	private CampTimeLinePlayer m_timeLinePlayer = new CampTimeLinePlayer();

	private string m_preSceneName = string.Empty;

	private LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "FestivalSpUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2025Prefab_ABS/SpringFestival2025MainUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "FestivalSceneUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LanZhou01Series/Maps/WenQuan01_ABS/WenQuanDaYuan01.unity"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FestivalSpUILayer",
			m_attachPath = "/",
			m_ctrlName = "FestivalSpUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FestivalSpUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, Action _1 = null)
	{
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, () =>
		{
			AudioPlayUtility.ClearMusicStack();
			WorldMapUtil.DestroyScene(false, false);
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FestivalSpUITask).Name);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, () =>
			{
				if (_1 != null)
				{
					_1();
				}
				UIUtility.UITaskLoadAllResCompleted(typeof(FestivalSpUITask));
				LoadingUITask.StopLoadingUITask();
			});
		});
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
		SetSceneActive(_1: true);
		return base.OnResume(_1, _1);
	}

	private void PlayBGM()
	{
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
			m_mainCtrl = m_uiCtrlArray[0] as FestivalSpUIController;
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
				m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<FestivalSpSceneController>(m_unitySceneLayer.gameObject);
				m_sceneCtrl.Init(m_unitySceneLayer);
			}
			Singleton<EventManager>.Instance._0024MNb(EventID.SpringFestival_RedPointUpdate, OnRedPointUpdate);
			UpdateTitlePos(0f);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventFunType -= MainCtrlOnEventFunType;
		}
		Singleton<EventManager>.Instance._0024pNb(EventID.SpringFestival_RedPointUpdate, OnRedPointUpdate);
	}

	private void MainCtrlOnEventFunType(FestivalUIItemBaseController _1)
	{
		FestivalSpUtils.JumpFestivalSubEntry(_1.EntryParam, this);
	}

	private void StartWordsAuspicious()
	{
		FestivalSpUtils.JumpFestivalSubEntry(FestivalSubEntryParamInstance.WordsAuspiciousV1, this);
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
		ShowPreRewardItem();
	}

	public bool StartReceiveReward(Action _1 = null)
	{
		if (!FestivalSpUtils.CanReceiveReward(out var _))
		{
			return false;
		}
		ILBSpringFestivalOperationalBase festivalInfo = FestivalSpUtils.GetFestivalInfo();
		if (festivalInfo == null)
		{
			return false;
		}
		int num = festivalInfo._0024gde();
		int maxLevel = ConfigDataFestiveValueInfo.GetMaxLevel(festivalInfo._0024fde());
		if (num < maxLevel)
		{
			StartSpringFestivalFestiveLevelRewardNetTask();
		}
		else
		{
			StartSpringFestivalDecorateBoxNetTask();
		}
		return true;
	}

	private void OnEnvelopeCb(UIControllerBase _1)
	{
		StartWordsAuspicious();
	}

	private void OnPreviewCb(UIControllerBase _1)
	{
		ShowPreRewardItem();
	}

	private void ShowPreRewardItem()
	{
		ILBSpringFestivalOperationalBase festivalInfo = FestivalSpUtils.GetFestivalInfo(_1: true);
		if (festivalInfo == null)
		{
			return;
		}
		int num = festivalInfo._0024gde();
		string text = "";
		Dictionary<int, ConfigDataFestiveValueInfo> allConfig = ConfigDataFestiveValueInfo.GetAllConfig(festivalInfo._0024fde());
		List<ShowRewardListInfo> list = new List<ShowRewardListInfo>();
		foreach (KeyValuePair<int, ConfigDataFestiveValueInfo> item2 in allConfig)
		{
			if (item2.Value.SpringFestivalId != festivalInfo._0024fde())
			{
				continue;
			}
			List<BagItem>  = new List<BagItem>();
			int num2 = 0;
			string name = item2.Value.Name;
			bool flag = false;
			if (item2.Value.FestiveValueRewards != 0)
			{
				num2 = item2.Value.FestiveValueRewards;
				flag = num > item2.Key;
				if (flag)
				{
					text = item2.Value.PageTitle;
				}
			}
			else
			{
				num2 = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(festivalInfo._0024fde()).DecorateBox;
				flag = false;
			}
			CommonLogicUtil.ConvertDropIdToBagItemBase(num2, out );
			ShowRewardListInfo item = new ShowRewardListInfo(, name, flag, item2.Value.Level);
			list.Add(item);
		}
		HotSpringSpectrumUITask.StartUITask(m_currIntent, list, text, CheckReloadScene);
	}

	private void OnRedPointUpdate()
	{
		if (State == TaskState.Running)
		{
			UpdateView();
		}
	}

	protected override void UpdateView()
	{
		bool flag = PlayTimeLine(() =>
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		});
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			Singleton<HappeningManager>.Instance.NextHappeningStep();
			if (!flag)
			{
				PlayUIProcess(m_mainCtrl.CreateUIProcess());
			}
		}
		FestivalUtility.UpdateRedPoint();
		m_mainCtrl.UpdateView();
	}

	protected override void PostUpdateView()
	{
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			ILBSpringFestivalOperationalBase festivalInfo = FestivalSpUtils.GetFestivalInfo();
			if (festivalInfo != null)
			{
				m_festiveValueConf = ConfigDataFestiveValueInfo.GetConfig(festivalInfo._0024fde(), festivalInfo._0024gde());
				m_preSceneName = m_festiveValueConf.ScenePath;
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

	public void SetSceneActive(bool _1)
	{
		foreach (GameObject unitySceneRootObj in m_unitySceneLayer.UnitySceneRootObjs)
		{
			unitySceneRootObj.SetActive(_1);
		}
		if (_1)
		{
			m_sceneCtrl.UpdateActorState();
		}
	}

	public void StartSpringFestivalFestiveLevelRewardNetTask()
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
					});
					Singleton<EventManager>.Instance._0024RNb(EventID.SpringFestival_SpringValueUpdate);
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

	private void CheckReloadScene()
	{
		ILBSpringFestivalOperationalBase festivalInfo = FestivalSpUtils.GetFestivalInfo();
		if (festivalInfo == null)
		{
			return;
		}
		ConfigDataFestiveValueInfo config = ConfigDataFestiveValueInfo.GetConfig(festivalInfo._0024fde(), festivalInfo._0024gde());
		if (m_preSceneName != config.ScenePath)
		{
			Stop();
			LoadingUITask.StartLoadingUITask(LoadingType.Normal, () =>
			{
				StartUITask((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null, () =>
				{
					LoadingUITask.StopLoadingUITask();
					UIUtility.UITaskLoadAllResCompleted(typeof(FestivalSpUITask));
				});
			});
			m_preSceneName = config.ScenePath;
		}
		else
		{
			UpdateView();
		}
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
					Singleton<EventManager>.Instance._0024RNb(EventID.SpringFestival_SpringValueUpdate);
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
