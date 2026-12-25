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

public class LianYaoEntryUITask(string p1) : UITask(typeof(LianYaoEntryUITask).Name)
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

	public static LianYaoEntryUITask StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(LianYaoEntryUITask).Name);
		LianYaoEntryUITask lianYaoEntryUITask = UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as LianYaoEntryUITask;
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
			PlayUIProcess(m_mainUIController.ShowMainUI(p1: true));
			m_bookUIController.m_mainUIState.SetToUIStateExtra("close", p2: true);
		}
		LianYaoHelper.RefreshRedPoint();
	}

	private void OnReturnBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainUIController.ShowMainUI(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnStartLianYaoGameBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnStartLianYaoGameBtnClick");
		LianYaoGameUITask.StartUITask(RefineDemonGameInstance._0024uSc(GameStaticVar.gamePlayer, LianYaoHelper.GetEntryId(), new RandomFix64(new Fix64(UnityEngine.Random.Range(int.MinValue, int.MaxValue))), p4: false), m_currIntent, (bool flag) =>
		{
			Pause();
		});
	}

	private void OnLianYaoGameIntroBtnClick(UIControllerBase p1)
	{
		try
		{
			string[] array = ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_LianYaoGuideInfoImage).Split('/');
			List<int> list = new List<int>();
			string[] array2 = array;
			foreach (string s in array2)
			{
				list.Add(int.Parse(s));
			}
			Singleton<EventManager>.Instance._0024BOb(EventID.GuideGraphicShow, list);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void OnLianYaoBookBtnClick(UIControllerBase p1)
	{
		m_isSelectChallengeMission = false;
		m_currentMissionType = MissionType.MissionType_RefineDemonInfo;
		m_bookUIController.SetToggleBtn(p1: false);
		UpdateMissionDataAndUI();
		PlayUIProcess(m_bookUIController.ShowMainUI(p1: true));
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_YunShan, YunShanBigMapUIUtil.EnterLianYaoDayRedPointParam);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_YunShan, YunShanBigMapUIUtil.EnterLianYaoDayRedPointParam, GameStaticVar.playerContext.GetCurrServerTime().DayOfYear);
		LianYaoHelper.RefreshRedPoint();
	}

	private void OnLianYaoBookUICloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_bookUIController.ShowMainUI(p1: false));
	}

	private void OnLianYaoBookChallengeBtnClick(UIControllerBase p1)
	{
		m_bookUIController.SetToggleBtn(p1: true);
		m_currentMissionType = MissionType.MissionType_RefineDemonChallenge;
		m_isSelectChallengeMission = true;
		m_bookUIController.RefreshMissionScrollView(m_processingChallengeMissions, m_challengeCompletedMissions, m_currentMissionType);
	}

	private void OnLianYaoBookHandBookBtnClick(UIControllerBase p1)
	{
		m_bookUIController.SetToggleBtn(p1: false);
		m_currentMissionType = MissionType.MissionType_RefineDemonInfo;
		m_isSelectChallengeMission = false;
		m_bookUIController.RefreshMissionScrollView(m_processingHandBookMissions, m_handBookCompletedMissions, m_currentMissionType);
	}

	private void OnGetMissionRewardBtnClick(int p1)
	{
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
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
				UpdateMissionDataAndUI(p1: false);
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnRankListBtnClick(UIControllerBase p1)
	{
		CommonActivityRankUITask.StartUITask(m_currIntent, RankingListType.RankingListType_YunShanRefineDemon, LianYaoHelper.GetEntryId(), (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void UpdateMissionDataAndUI(bool p1 = true)
	{
		RefreshMissionData(MissionType.MissionType_RefineDemonChallenge, m_processingChallengeMissions, m_challengeCompletedMissions);
		RefreshMissionData(MissionType.MissionType_RefineDemonInfo, m_processingHandBookMissions, m_handBookCompletedMissions);
		if (m_isSelectChallengeMission)
		{
			m_bookUIController.RefreshMissionScrollView(m_processingChallengeMissions, m_challengeCompletedMissions, MissionType.MissionType_RefineDemonChallenge, p1);
		}
		else
		{
			m_bookUIController.RefreshMissionScrollView(m_processingHandBookMissions, m_handBookCompletedMissions, MissionType.MissionType_RefineDemonInfo, p1);
		}
		LianYaoHelper.RefreshRedPoint();
	}

	private void RefreshMissionData(MissionType p1, List<ILBGamePlayerProcessingMissionBase> p2, List<int> p3)
	{
		p2.Clear();
		p3.Clear();
		int entryId = LianYaoHelper.GetEntryId();
		ConfigDataRefineDemonEntryInfo configDataRefineDemonEntryInfo = ConfigDataLoader.Instance.GetConfigDataRefineDemonEntryInfo(entryId);
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = m_playerContext.GamePlayer._0024MyD();
		foreach (int item in (p1 == MissionType.MissionType_RefineDemonInfo) ? configDataRefineDemonEntryInfo.InfoMissions : configDataRefineDemonEntryInfo.ChallengeMissions)
		{
			if (m_playerContext.GamePlayer._0024tyD(item))
			{
				p3.Add(item);
				continue;
			}
			foreach (ILBGamePlayerProcessingMissionBase item2 in enumerable)
			{
				if (item2._0024Hje() == item)
				{
					p2.Add(item2);
				}
			}
		}
	}
}
