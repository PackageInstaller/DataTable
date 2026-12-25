using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianJudgeUIController : UIControllerBase
{
	public enum YIYIPlayState
	{
		Normal,
		Filled,
		Successed,
		Failed,
		Completed
	}

	public BaoQIngTianJudgeYIYI3DController m_yiyiController;

	public BaoQingTianJudgeYIYIExpressionUIController m_yiyiExpressionController;

	public Action<BaoQingTianOptionUIController> EventOnOptionClick;

	public Action<BaoQingTianQuestionUIController> EventOnQuestionClick;

	private List<BaoQingTianQuestionUIController> m_questionControllerList = new List<BaoQingTianQuestionUIController>();

	private List<BaoQingTianOptionUIController> m_optionControllerList = new List<BaoQingTianOptionUIController>();

	private List<GameObject> m_questionGameObjects;

	private List<GameObject> m_optionGroupGameObjects;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_commonUIStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./HandScriptButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_handScriptButton;

	[AutoBind("./ReviewGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_reviewGroup;

	[AutoBind("./ReasoningButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_reasoningButton;

	[AutoBind("./OpenCountButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_openCountButton;

	[AutoBind("./UpGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_upGroup;

	[AutoBind("./UpGroup/TipsGroup/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_tipsText;

	[AutoBind("./UpGroup/TipsGroup/ProcessTips", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_processTips;

	[AutoBind("./UpGroup/TipsGroup/OpenCountTips", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_openCountTips;

	[AutoBind("./DownGroup/Question1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_question1;

	[AutoBind("./DownGroup/Question2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_question2;

	[AutoBind("./DownGroup/Question3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_question3;

	[AutoBind("./DownGroup/Question4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_question4;

	[AutoBind("./UpGroup/OptionGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_optionGroup1;

	[AutoBind("./UpGroup/OptionGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_optionGroup2;

	[AutoBind("./UpGroup/OptionGroup3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_optionGroup3;

	[AutoBind("./UpGroup/OptionGroup4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_optionGroup4;

	[AutoBind("./ExpressionEffectDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_expressionEffectDummy;

	[AutoBind("./ModelDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_modelDummy;

	[AutoBind("./UpGroup/OptionLizi", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_optionLizi;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_reviewGroup.gameObject.SetActiveSafely(p2: false);
		m_reasoningButton.gameObject.SetActiveSafely(p2: false);
		m_openCountButton.gameObject.SetActiveSafely(p2: false);
		m_tipsText.gameObject.SetActiveSafely(p2: false);
		m_processTips.gameObject.SetActiveSafely(p2: false);
		m_openCountTips.gameObject.SetActiveSafely(p2: false);
		m_questionGameObjects = new List<GameObject> { m_question1, m_question2, m_question3, m_question4 };
		m_optionGroupGameObjects = new List<GameObject> { m_optionGroup1, m_optionGroup2, m_optionGroup3, m_optionGroup4 };
	}

	public void SetYIYIController(BaoQIngTianJudgeYIYI3DController p1, BaoQingTianJudgeYIYIExpressionUIController p2)
	{
		m_yiyiController = p1;
		Camera componentInParent = gameObject.GetComponentInParent<Camera>();
		if (componentInParent != null)
		{
			Vector3 vector = componentInParent.WorldToScreenPoint(m_modelDummy.transform.position);
			p1.SetPosition(vector);
		}
		m_yiyiExpressionController = p2;
		if (m_yiyiExpressionController != null)
		{
			Vector3 vector2 = componentInParent.WorldToScreenPoint(m_expressionEffectDummy.transform.position);
			m_yiyiExpressionController.SetPosition(vector2);
		}
	}

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo[] p2 = new UIPlayingEffectInfo[2]
		{
			new UIPlayingEffectInfo(m_commonUIStateController, p1 ? "Show" : "close", p3: false, p4: true),
			new UIPlayingEffectInfo(m_upGroup, "Option")
		};
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, p2);
	}

	public UIProcess CreateJudgeResultState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_upGroup, p1 ? "Success" : "Defeat");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void SetYIYIExpression(YIYIPlayState p1)
	{
		if (m_yiyiExpressionController != null)
		{
			m_yiyiExpressionController.SetYIYIExpression(p1);
		}
	}

	public void SetOptionState()
	{
		m_upGroup.SetToUIStateExtra("Option");
	}

	public void InitOptions(List<ConfigDataBaoQingTianQuestionClueInfo> p1, int p2)
	{
		if (p2 <= 0)
		{
			return;
		}
		m_optionControllerList.Clear();
		BaoQingTianJudgeOptionIDParam[] componentsInChildren = m_upGroup.gameObject.GetComponentsInChildren<BaoQingTianJudgeOptionIDParam>(includeInactive: true);
		foreach (BaoQingTianJudgeOptionIDParam baoQingTianJudgeOptionIDParam in componentsInChildren)
		{
			ConfigDataBaoQingTianQuestionClueInfo configDataBaoQingTianQuestionClueInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianQuestionClueInfo(baoQingTianJudgeOptionIDParam.m_optionId);
			if (configDataBaoQingTianQuestionClueInfo != null && configDataBaoQingTianQuestionClueInfo.CaseId == p2)
			{
				BaoQingTianOptionUIController baoQingTianOptionUIController = GameObjectUtility.AddControllerToGameObject<BaoQingTianOptionUIController>(baoQingTianJudgeOptionIDParam.gameObject);
				m_optionControllerList.Add(baoQingTianOptionUIController);
				baoQingTianOptionUIController.UpdateItem(configDataBaoQingTianQuestionClueInfo, OnOptionClick, m_optionLizi);
			}
			else
			{
				baoQingTianJudgeOptionIDParam.SetActiveSafely(p2: false);
			}
		}
	}

	public void UpdateOptions()
	{
		foreach (BaoQingTianOptionUIController optionController in m_optionControllerList)
		{
			optionController.gameObject.SetActiveSafely(optionController.IsUnlock);
		}
	}

	public void InitQuestions(List<ConfigDataBaoQingTianQuestionInfo> p1)
	{
		m_questionControllerList.Clear();
		int i;
		for (i = 0; i < p1.Count && i < m_questionGameObjects.Count; i++)
		{
			BaoQingTianQuestionUIController baoQingTianQuestionUIController = GameObjectUtility.AddControllerToGameObject<BaoQingTianQuestionUIController>(m_questionGameObjects.get_Item(i));
			baoQingTianQuestionUIController.InitItem(p1.get_Item(i));
			m_questionControllerList.Add(baoQingTianQuestionUIController);
			baoQingTianQuestionUIController.SetButtonClickListener("m_buttonEx", OnQuestionClick);
			if (!baoQingTianQuestionUIController.IsComplete)
			{
				continue;
			}
			foreach (int answer in baoQingTianQuestionUIController.m_config.AnswerList)
			{
				BaoQingTianOptionUIController option = GetOption(answer);
				if ((bool)option)
				{
					baoQingTianQuestionUIController.AddOption(option);
				}
			}
		}
		for (; i < m_questionGameObjects.Count; i++)
		{
			m_questionGameObjects.get_Item(i).SetActiveSafely(p2: false);
		}
	}

	public void UpdateQuestions()
	{
		foreach (BaoQingTianQuestionUIController questionController in m_questionControllerList)
		{
			questionController.gameObject.SetActiveSafely(questionController.IsUnlock);
			questionController.UpdateItem(p1: false);
		}
	}

	public BaoQingTianQuestionUIController GetQuestion()
	{
		BaoQingTianQuestionUIController baoQingTianQuestionUIController = null;
		foreach (BaoQingTianQuestionUIController questionController in m_questionControllerList)
		{
			if (questionController.IsUnlock && !questionController.IsComplete)
			{
				baoQingTianQuestionUIController = questionController;
				break;
			}
		}
		if (baoQingTianQuestionUIController == null)
		{
			baoQingTianQuestionUIController = m_questionControllerList.Find((BaoQingTianQuestionUIController p1) => p1.IsComplete);
		}
		return baoQingTianQuestionUIController;
	}

	public void UpdateButtonAndTopTips(BaoQingTianQuestionUIController p1)
	{
		m_reviewGroup.gameObject.SetActiveSafely(p2: false);
		m_reasoningButton.gameObject.SetActiveSafely(p2: false);
		m_openCountButton.gameObject.SetActiveSafely(p2: false);
		m_tipsText.gameObject.SetActiveSafely(p2: false);
		m_processTips.gameObject.SetActiveSafely(p2: false);
		m_openCountTips.gameObject.SetActiveSafely(p2: false);
		SetYIYIExpression(YIYIPlayState.Normal);
		BaoQingTianCaseInfo baoQingTianCaseInfo = GameStaticVar.gamePlayer._0024PjD(p1.m_config.CaseId);
		if (baoQingTianCaseInfo != null && baoQingTianCaseInfo.IsCompletedCourtBattle && baoQingTianCaseInfo.Config.BattleSceneId != 0)
		{
			m_reviewGroup.gameObject.SetActiveSafely(p2: true);
			m_yiyiController.SetYIYIState(YIYIPlayState.Completed);
		}
		else if (IsAllQuestionComplete(baoQingTianCaseInfo))
		{
			if (baoQingTianCaseInfo != null && baoQingTianCaseInfo.Config.BattleSceneId != 0)
			{
				m_openCountTips.SetActiveSafely(p2: true);
				m_openCountButton.gameObject.SetActiveSafely(p2: true);
				m_yiyiController.SetYIYIState(YIYIPlayState.Completed);
			}
			else
			{
				m_yiyiController.SetYIYIState(YIYIPlayState.Completed);
			}
		}
		else if (p1.IsComplete)
		{
			m_yiyiController.SetYIYIState(YIYIPlayState.Normal);
		}
		else if (p1.m_clue.Count == p1.m_config.AnswerList.Count)
		{
			m_tipsText.gameObject.SetActiveSafely(p2: true);
			m_reasoningButton.gameObject.SetActiveSafely(p2: true);
			m_reasoningButton.gameObject.GetComponent<CommonUIStateController>().SetToUIStateExtra("Show");
			SetYIYIExpression(YIYIPlayState.Filled);
			m_yiyiController.SetYIYIState(YIYIPlayState.Filled);
		}
		else if (p1.m_clue.Count < p1.m_config.AnswerList.Count)
		{
			m_processTips.gameObject.SetActiveSafely(p2: true);
			m_processTips.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_BaoQingTianJudgeTip), UIUtility.GetChineseNumbers(p1.AnswerNum)) + $" {p1.m_clue.Count}/{p1.AnswerNum}";
			m_yiyiController.SetYIYIState(YIYIPlayState.Normal);
		}
		else
		{
			Debug.LogError("BaoQingTianJudge UpdateButton has other case");
		}
	}

	private bool IsAllQuestionComplete(BaoQingTianCaseInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (BaoQingTianQuestionUIController questionController in m_questionControllerList)
		{
			BaoQingTianQuestionInfo baoQingTianQuestionInfo = p1._0024cEb(questionController.m_config.ID);
			if (baoQingTianQuestionInfo == null || !baoQingTianQuestionInfo.IsCompleted)
			{
				return false;
			}
		}
		return true;
	}

	private BaoQingTianOptionUIController GetOption(int p1)
	{
		return m_optionControllerList.Find((BaoQingTianOptionUIController baoQingTianOptionUIController) => baoQingTianOptionUIController.ID == p1);
	}

	private void OnOptionClick(UIControllerBase p1)
	{
		BaoQingTianOptionUIController baoQingTianOptionUIController = p1 as BaoQingTianOptionUIController;
		if (baoQingTianOptionUIController != null && EventOnOptionClick != null)
		{
			EventOnOptionClick(baoQingTianOptionUIController);
		}
	}

	private void OnQuestionClick(UIControllerBase p1)
	{
		BaoQingTianQuestionUIController baoQingTianQuestionUIController = p1 as BaoQingTianQuestionUIController;
		if (baoQingTianQuestionUIController != null && EventOnQuestionClick != null)
		{
			EventOnQuestionClick(baoQingTianQuestionUIController);
		}
	}
}
