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
using FixMath.NET;
using UnityEngine;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.UI;

public class LianYaoEntryUITask(string _1) : UITask(typeof(LianYaoEntryUITask).Name)
{
	private LianYaoEntryMainUIController m_mainUIController;

	private LianYaoBookUIController m_bookUIController;

	private MissionType m_currentMissionType;

	private bool m_isSelectChallengeMission;

	private List<ILBGamePlayerProcessingMissionBase> m_processingChallengeMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<int> m_challengeCompletedMissions = new List<int>();

	private List<ILBGamePlayerProcessingMissionBase> m_processingHandBookMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<int> m_handBookCompletedMissions = new List<int>();

	private readonly LayerDesc[] m_layers = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "LianYaoEntryMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/LianYaoMainPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "LianYaoBookUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XuanYuanJianPrefab_ABS/LianyaoBookUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "LianYaoEntryMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LianYaoEntryMainUIController"),
			m_ctrlName = "LianYaoEntryMainUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "LianYaoBookUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LianYaoBookUIController"),
			m_ctrlName = "LianYaoBookUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static LianYaoEntryUITask StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(LianYaoEntryUITask).Name);
		LianYaoEntryUITask lianYaoEntryUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as LianYaoEntryUITask;
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Humor_1");
		if (lianYaoEntryUITask == null)
		{
			Debug.LogError("start LianYaoEntryUITask Error!");
			return null;
		}
		return lianYaoEntryUITask;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainUIController = m_uiCtrlArray[0] as LianYaoEntryMainUIController;
			m_bookUIController = m_uiCtrlArray[1] as LianYaoBookUIController;
			if (m_mainUIController == null)
			{
				Debug.LogError("LianYaoEntryMainUIController is Null!");
			}
			else
			{
				RegisterListener();
			}
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		if (MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void ClearAllContextAndRes()
	{
		UnRegisterListener();
		base.ClearAllContextAndRes();
	}

	private void RegisterListener()
	{
		m_mainUIController.SetButtonClickListener("m_returnBtn", OnReturnBtnClick);
		m_mainUIController.SetButtonClickListener("m_startGameBtn", OnStartLianYaoGameBtnClick);
		m_mainUIController.SetButtonClickListener("m_gameIntroBtn", OnLianYaoGameIntroBtnClick);
		m_mainUIController.SetButtonClickListener("m_bookBtn", OnLianYaoBookBtnClick);
		m_mainUIController.SetButtonClickListener("m_rankBtn", OnRankListBtnClick);
		m_bookUIController.SetButtonClickListener("m_closeButton", OnLianYaoBookUICloseBtnClick);
		m_bookUIController.SetButtonClickListener("m_challengeBtn", OnLianYaoBookChallengeBtnClick);
		m_bookUIController.SetButtonClickListener("m_handBookBtn", OnLianYaoBookHandBookBtnClick);
		m_bookUIController.EventOnRewardBtnClick += OnGetMissionRewardBtnClick;
	}

	private void UnRegisterListener()
	{
		m_bookUIController.EventOnRewardBtnClick -= OnGetMissionRewardBtnClick;
	}

	protected override void UpdateView()
	{
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		if (pipeLineCtx.m_isTaskResume || pipeLineCtx.m_isInitPipeLine)
		{
			m_isSelectChallengeMission = true;
			PlayUIProcess(m_mainUIController.ShowMainUI(_1: true));
			m_bookUIController.m_mainUIState.SetToUIStateExtra("close", true);
		}
		LianYaoHelper.RefreshRedPoint();
	}

	private void OnReturnBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainUIController.ShowMainUI(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnStartLianYaoGameBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnStartLianYaoGameBtnClick");
		LianYaoGameUITask.StartUITask(RefineDemonGameInstance._0024ioc(GameStaticVar.gamePlayer, LianYaoHelper.GetEntryId(), new RandomFix64(new Fix64(UnityEngine.Random.Range(int.MinValue, int.MaxValue))), _1: false), m_currIntent, delegate
		{
			Pause();
		});
	}

	private void OnLianYaoGameIntroBtnClick(UIControllerBase _1)
	{
		try
		{
			string[] array = ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_LianYaoGuideInfoImage).Split('/');
			List<int> list = new List<int>();
			string[] array2 = array;
			foreach (string s in array2)
			{
				list.Add(int.Parse(s));
			}
			Singleton<EventManager>.Instance._0024sNb(EventID.GuideGraphicShow, list);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void OnLianYaoBookBtnClick(UIControllerBase _1)
	{
		m_isSelectChallengeMission = false;
		m_currentMissionType = MissionType.MissionType_RefineDemonInfo;
		m_bookUIController.SetToggleBtn(_1: false);
		UpdateMissionDataAndUI();
		PlayUIProcess(m_bookUIController.ShowMainUI(_1: true));
		GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_YunShan, YunShanBigMapUIUtil.EnterLianYaoDayRedPointParam);
		GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_YunShan, YunShanBigMapUIUtil.EnterLianYaoDayRedPointParam, GameStaticVar.playerContext.GetCurrServerTime().DayOfYear);
		LianYaoHelper.RefreshRedPoint();
	}

	private void OnLianYaoBookUICloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_bookUIController.ShowMainUI(_1: false));
	}

	private void OnLianYaoBookChallengeBtnClick(UIControllerBase _1)
	{
		m_bookUIController.SetToggleBtn(_1: true);
		m_currentMissionType = MissionType.MissionType_RefineDemonChallenge;
		m_isSelectChallengeMission = true;
		m_bookUIController.RefreshMissionScrollView(m_processingChallengeMissions, m_challengeCompletedMissions, m_currentMissionType);
	}

	private void OnLianYaoBookHandBookBtnClick(UIControllerBase _1)
	{
		m_bookUIController.SetToggleBtn(_1: false);
		m_currentMissionType = MissionType.MissionType_RefineDemonInfo;
		m_isSelectChallengeMission = false;
		m_bookUIController.RefreshMissionScrollView(m_processingHandBookMissions, m_handBookCompletedMissions, m_currentMissionType);
	}

	private void OnGetMissionRewardBtnClick(int _1)
	{
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2))
			{
				Debug.LogError("MissionCompletedConfirmReqNetTask == null");
			}
			else if (missionCompletedConfirmReqNetTask2.IsNetworkError)
			{
				Debug.LogError("MissionCompletedConfirmReqNetTask.IsNetworkError");
			}
			else if (missionCompletedConfirmReqNetTask2.Result == 0)
			{
				UpdateMissionDataAndUI(_1: false);
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnRankListBtnClick(UIControllerBase _1)
	{
		CommonActivityRankUITask.StartUITask(m_currIntent, RankingListType.RankingListType_YunShanRefineDemon, LianYaoHelper.GetEntryId(), (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void UpdateMissionDataAndUI(bool _1 = true)
	{
		RefreshMissionData(MissionType.MissionType_RefineDemonChallenge, m_processingChallengeMissions, m_challengeCompletedMissions);
		RefreshMissionData(MissionType.MissionType_RefineDemonInfo, m_processingHandBookMissions, m_handBookCompletedMissions);
		if (m_isSelectChallengeMission)
		{
			m_bookUIController.RefreshMissionScrollView(m_processingChallengeMissions, m_challengeCompletedMissions, MissionType.MissionType_RefineDemonChallenge, _1);
		}
		else
		{
			m_bookUIController.RefreshMissionScrollView(m_processingHandBookMissions, m_handBookCompletedMissions, MissionType.MissionType_RefineDemonInfo, _1);
		}
		LianYaoHelper.RefreshRedPoint();
	}

	private void RefreshMissionData(MissionType _1, List<ILBGamePlayerProcessingMissionBase> _1, List<int> _1)
	{
		_1.Clear();
		_1.Clear();
		int entryId = LianYaoHelper.GetEntryId();
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(entryId);
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = m_playerContext.GamePlayer._0024tRD();
		foreach (int item in (_1 == MissionType.MissionType_RefineDemonInfo) ? configDataRefineDemonEntryInfo.InfoMissions : configDataRefineDemonEntryInfo.ChallengeMissions)
		{
			if (m_playerContext.GamePlayer._0024ZRD(item))
			{
				_1.Add(item);
				continue;
			}
			foreach (ILBGamePlayerProcessingMissionBase item2 in enumerable)
			{
				if (item2._0024GBe() == item)
				{
					_1.Add(item2);
				}
			}
		}
	}
}
