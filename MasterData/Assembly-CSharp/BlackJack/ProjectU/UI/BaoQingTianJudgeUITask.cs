using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianJudgeUITask(string _1) : UITask(typeof(BaoQingTianJudgeUITask).Name)
{
	private BaoQingTianJudgeUIController m_mainUIController;

	private BaoQingTianJudgeBattleAnimUIController m_battleUIController;

	private BaoQIngTianJudgeYIYI3DController m_yiyiController;

	private BaoQingTianJudgeYIYIExpressionUIController m_yiyiExpressionUIController;

	private int m_currCaseId;

	private ConfigDataBaoQingTianCaseInfo m_currCaseInfo;

	private BaoQingTianQuestionUIController m_currQuestion;

	private List<ConfigDataBaoQingTianQuestionInfo> m_currQuestionInfoList = new List<ConfigDataBaoQingTianQuestionInfo>();

	private List<ConfigDataBaoQingTianQuestionClueInfo> m_currOptionInfoList = new List<ConfigDataBaoQingTianQuestionClueInfo>();

	private LayerDesc[] m_layerDescArray = new LayerDesc[4]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "BaoQingTianJudgeUILayer",
			m_layerResPath = ConstDefine.m_baoQingTianJudgeUIResPath
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "BaoQingTianJudgeBattleAnimUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/BaoQingTian_ABS/IllationUIPrefabnew.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "YIYI3DLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/BaoQingTian_ABS/BaoQingTianChar3D.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "YIYIExpressionUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/BaoQingTian_ABS/ExpressionEffectGroup.prefab"
		}
	};

	private UIControllerDesc[] m_uiControllerDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BaoQingTianJudgeUILayer",
			m_ctrlName = "BaoQingTianJudgeUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BaoQingTianJudgeUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "BaoQingTianJudgeBattleAnimUILayer",
			m_ctrlName = "BaoQingTianJudgeBattleAnimUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BaoQingTianJudgeBattleAnimUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "YIYI3DLayer",
			m_ctrlName = "BaoQIngTianJudgeYIYI3DController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BaoQIngTianJudgeYIYI3DController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "YIYIExpressionUILayer",
			m_ctrlName = "BaoQingTianJudgeYIYIExpressionUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BaoQingTianJudgeYIYIExpressionUIController")
		}
	};

	private const string s_caseId = "CaseId";

	private const string s_saveFailedTime = "Player:BaoQIngTianJudgeAnswerFailedTimes_Question_{0}_{1}";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiControllerDescArray;

	public static BaoQingTianJudgeUITask StartTask(UIIntent _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BaoQingTianJudgeUITask).Name);
		uIIntentReturnable.SetParam("CaseId", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, true) as BaoQingTianJudgeUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		AudioPlayUtility.PlaySoundIndependently("BGM_LowerBGM");
		return base.OnStart(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnPause()
	{
		ResetData();
		AudioPlayUtility.PlaySoundIndependently("BGM_ResetBGM");
		base.OnPause();
	}

	protected override void OnStop()
	{
		ResetData();
		AudioPlayUtility.PlaySoundIndependently("BGM_ResetBGM");
		base.OnStop();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		AudioPlayUtility.PlaySoundIndependently("BGM_LowerBGM");
		return base.OnResume(_1, _1);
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
		base.UpdateDataCache();
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_currCaseInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCaseInfo(m_currCaseId);
		foreach (KeyValuePair<int, ConfigDataBaoQingTianQuestionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBaoQingTianQuestionInfo())
		{
			if (item.Value.CaseId == m_currCaseId)
			{
				m_currQuestionInfoList.Add(item.Value);
			}
		}
		m_currOptionInfoList = new List<ConfigDataBaoQingTianQuestionClueInfo>();
		foreach (KeyValuePair<int, ConfigDataBaoQingTianQuestionClueInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataBaoQingTianQuestionClueInfo())
		{
			if (item2.Value.CaseId == m_currCaseId)
			{
				m_currOptionInfoList.Add(item2.Value);
			}
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		return base.CollectAllDynamicResForLoad();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_layerArray[3].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[3]);
		}
		if (m_layerArray[2].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[2]);
		}
		if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		UIUtility.SetLayerProperty(m_layerArray[0], 0);
		UIUtility.SetLayerProperty(m_layerArray[1], 1);
		UIUtility.SetLayerProperty(m_layerArray[2], 0);
		UIUtility.SetLayerProperty(m_layerArray[3], 1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		AddLogicEventListener();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		RemoveLogicEventListener();
		base.UnregisterPlayerContextEvents();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainUIController.InitOptions(m_currOptionInfoList, m_currCaseId);
			m_mainUIController.InitQuestions(m_currQuestionInfoList);
			m_layerArray[1].LayerPrefabRoot.SetActive(value: false);
			if (m_yiyiController != null && m_yiyiExpressionUIController != null)
			{
				m_mainUIController.SetYIYIController(m_yiyiController, m_yiyiExpressionUIController);
			}
		}
		m_mainUIController.UpdateOptions();
		m_mainUIController.UpdateQuestions();
		if (m_currQuestion == null)
		{
			m_currQuestion = m_mainUIController.GetQuestion();
		}
		if (m_currQuestion != null)
		{
			m_currQuestion.UpdateItem(_1: true);
			m_mainUIController.UpdateButtonAndTopTips(m_currQuestion);
		}
		else
		{
			Debug.LogError("BaoQingTianJudge Question IS NULL");
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUIController.CreateShowPanelState(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		SceneManager.Instance.PopLayer(m_layerArray[2]);
		PlayUIProcess(m_mainUIController.CreateShowPanelState(_1: false), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnHandScriptButtonClick(UIControllerBase _1)
	{
		OnBackButtonClick(null);
	}

	private void OnReviewButtonClick(UIControllerBase _1)
	{
		StartBattle();
	}

	private void OnOpenCountButtonClick(UIControllerBase _1)
	{
		StartBattle();
	}

	private void OnJudgeButtonClick(UIControllerBase _1)
	{
		List<int> list = new List<int>();
		foreach (BaoQingTianOptionUIController item in m_currQuestion.m_clue)
		{
			list.Add(item.ID);
		}
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024oiD(m_currCaseId, m_currQuestion.m_config.ID, list, out _2))
		{
			PlayJudgeResult(_1: false);
			return;
		}
		BaoQingTianQuestionCompleteNetTask baoQingTianQuestionCompleteNetTask = new BaoQingTianQuestionCompleteNetTask(m_currCaseId, m_currQuestion.m_config.ID, list);
		baoQingTianQuestionCompleteNetTask.EventOnStop += (Task task) =>
		{
			BaoQingTianQuestionCompleteNetTask baoQingTianQuestionCompleteNetTask2 = task as BaoQingTianQuestionCompleteNetTask;
			if (baoQingTianQuestionCompleteNetTask2 != null && baoQingTianQuestionCompleteNetTask2.Result == 0)
			{
				PlayJudgeResult(_1: true);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(baoQingTianQuestionCompleteNetTask2.Result);
			}
		};
		baoQingTianQuestionCompleteNetTask.Start();
	}

	private void OnExplainButtonClick(UIControllerBase _1)
	{
	}

	private void OnQuestionButtonClick(BaoQingTianQuestionUIController _1)
	{
		if (_1 != m_currQuestion)
		{
			m_currQuestion.UpdateItem(_1: false);
			m_currQuestion.RemoveAllOption();
			m_currQuestion = _1;
			m_currQuestion.UpdateItem(_1: true);
			m_mainUIController.UpdateButtonAndTopTips(m_currQuestion);
		}
	}

	private void OnOptionButtonClick(BaoQingTianOptionUIController _1)
	{
		if (m_currQuestion.IsContainsOption(_1))
		{
			m_currQuestion.RemoveOption(_1);
			m_mainUIController.UpdateButtonAndTopTips(m_currQuestion);
		}
		else if (m_currQuestion.m_clue.Count < m_currQuestion.m_config.AnswerList.Count)
		{
			m_currQuestion.AddOption(_1);
			m_mainUIController.UpdateButtonAndTopTips(m_currQuestion);
		}
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_currCaseId = uIIntentCustom.GetStructParam<int>("CaseId");
			Debug.Log("BaoQingTianJudge CaseId : " + m_currCaseId);
		}
	}

	private void ResetData()
	{
		m_currCaseId = 0;
		m_currCaseInfo = null;
		m_currQuestion = null;
		m_currQuestionInfoList.Clear();
		m_currOptionInfoList.Clear();
	}

	private void AddUIEventListener()
	{
		m_mainUIController = m_uiCtrlArray[0] as BaoQingTianJudgeUIController;
		if ((bool)m_mainUIController)
		{
			m_mainUIController.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainUIController.SetButtonClickListener("m_handScriptButton", OnHandScriptButtonClick);
			m_mainUIController.SetButtonClickListener("m_reviewGroup", OnReviewButtonClick);
			m_mainUIController.SetButtonClickListener("m_reasoningButton", OnJudgeButtonClick);
			m_mainUIController.SetButtonClickListener("m_explainButton", OnExplainButtonClick);
			m_mainUIController.SetButtonClickListener("m_openCountButton", OnOpenCountButtonClick);
			m_mainUIController.EventOnQuestionClick = OnQuestionButtonClick;
			m_mainUIController.EventOnOptionClick = OnOptionButtonClick;
		}
		m_battleUIController = m_uiCtrlArray[1] as BaoQingTianJudgeBattleAnimUIController;
		m_yiyiController = m_uiCtrlArray[2] as BaoQIngTianJudgeYIYI3DController;
		m_yiyiExpressionUIController = m_uiCtrlArray[3] as BaoQingTianJudgeYIYIExpressionUIController;
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainUIController)
		{
			m_mainUIController.EventOnQuestionClick = null;
			m_mainUIController.EventOnOptionClick = null;
		}
	}

	private void AddLogicEventListener()
	{
	}

	private void RemoveLogicEventListener()
	{
	}

	private void PlayDialog(bool _1)
	{
		EnableUIInput(_1: false);
		int num = 0;
		if (_1)
		{
			num = m_currQuestion.m_config.SuccessedDialogueId;
		}
		else
		{
			int failedTime = GetFailedTime(m_currQuestion.m_config.ID);
			if (failedTime < 3)
			{
				num = m_currQuestion.m_config.FailedOnceDialogueId;
				SaveFailedTime(m_currQuestion.m_config.ID, failedTime + 1);
			}
			else
			{
				num = m_currQuestion.m_config.FailedThriceTimesDialogueId;
			}
		}
		DialogUITask.StartDialogUITask(num, DialogCallType.Normal, delegate
		{
			m_mainUIController.SetOptionState();
			m_currQuestion.RemoveAllOption();
			m_currQuestion.UpdateItem(_1: true);
			m_mainUIController.UpdateButtonAndTopTips(m_currQuestion);
			EnableUIInput(_1: true);
			if (_1)
			{
				m_currQuestion = null;
				StartUpdatePipeLine();
			}
		});
	}

	private void StartBattle()
	{
		if (m_currCaseInfo == null)
		{
			return;
		}
		if (!GameStaticVar.gamePlayer._0024ZiD(m_currCaseInfo.EnergySuccess))
		{
			TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
			BuyEnergyUITask.StartUITask();
			return;
		}
		BaoQingTianCourtBattleStartNetTask baoQingTianCourtBattleStartNetTask = new BaoQingTianCourtBattleStartNetTask(m_currCaseInfo.ID);
		baoQingTianCourtBattleStartNetTask.EventOnStop += (Task task) =>
		{
			BaoQingTianCourtBattleStartNetTask baoQingTianCourtBattleStartNetTask2 = task as BaoQingTianCourtBattleStartNetTask;
			if (baoQingTianCourtBattleStartNetTask2 != null && baoQingTianCourtBattleStartNetTask2.Result == 0)
			{
				PlayUIProcess(m_battleUIController.CreateBattleStartUIProcess(), _1: true, delegate
				{
					m_layerArray[1].LayerPrefabRoot.SetActive(value: false);
					ConfigDataDialogueInfo configDataDialogueInfo = ConfigDataLoader.Instance.GetConfigDataDialogueInfo(m_currCaseInfo.DialogBeforBattleeId);
					Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_BaoQingTian, m_currCaseInfo.BattleSceneId, configDataDialogueInfo);
				});
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(baoQingTianCourtBattleStartNetTask2.Result);
			}
		};
		baoQingTianCourtBattleStartNetTask.Start();
	}

	private void PlayJudgeResult(bool _1)
	{
		UIProcess uIProcess = m_mainUIController.CreateJudgeResultState(_1);
		uIProcess.AddChild(m_currQuestion.CreateQuestionRightOrFalseEffect(_1));
		m_mainUIController.SetYIYIExpression(_1 ? BaoQingTianJudgeUIController.YIYIPlayState.Successed : BaoQingTianJudgeUIController.YIYIPlayState.Failed);
		m_yiyiController.SetYIYIState(_1 ? BaoQingTianJudgeUIController.YIYIPlayState.Successed : BaoQingTianJudgeUIController.YIYIPlayState.Failed);
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			PlayDialog(_1);
		});
	}

	private void SaveFailedTime(int _1, int _1)
	{
		PlayerPrefs.SetInt($"Player:BaoQIngTianJudgeAnswerFailedTimes_Question_{GameStaticVar.gamePlayer._0024ojD()}_{_1}", _1);
	}

	private int GetFailedTime(int _1)
	{
		return PlayerPrefs.GetInt($"Player:BaoQIngTianJudgeAnswerFailedTimes_Question_{GameStaticVar.gamePlayer._0024ojD()}_{_1}");
	}

	private void DeleteFailedTime(int _1)
	{
		PlayerPrefs.DeleteKey($"Player:BaoQIngTianJudgeAnswerFailedTimes_Question_{GameStaticVar.gamePlayer._0024ojD()}_{_1}");
	}
}
