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
		m_reviewGroup.gameObject.SetActiveSafely(_1: false);
		m_reasoningButton.gameObject.SetActiveSafely(_1: false);
		m_openCountButton.gameObject.SetActiveSafely(_1: false);
		m_tipsText.gameObject.SetActiveSafely(_1: false);
		m_processTips.gameObject.SetActiveSafely(_1: false);
		m_openCountTips.gameObject.SetActiveSafely(_1: false);
		m_questionGameObjects = new List<GameObject> { m_question1, m_question2, m_question3, m_question4 };
		m_optionGroupGameObjects = new List<GameObject> { m_optionGroup1, m_optionGroup2, m_optionGroup3, m_optionGroup4 };
	}

	public void SetYIYIController(BaoQIngTianJudgeYIYI3DController _1, BaoQingTianJudgeYIYIExpressionUIController _1)
	{
		m_yiyiController = _1;
		Camera componentInParent = gameObject.GetComponentInParent<Camera>();
		if (componentInParent != null)
		{
			Vector3 vector = componentInParent.WorldToScreenPoint(m_modelDummy.transform.position);
			_1.SetPosition(vector);
		}
		m_yiyiExpressionController = _1;
		if (m_yiyiExpressionController != null)
		{
			Vector3 vector2 = componentInParent.WorldToScreenPoint(m_expressionEffectDummy.transform.position);
			m_yiyiExpressionController.SetPosition(vector2);
		}
	}

	public UIProcess CreateShowPanelState(bool _1)
	{
		UIPlayingEffectInfo[] array = new UIPlayingEffectInfo[2]
		{
			new UIPlayingEffectInfo(m_commonUIStateController, _1 ? "Show" : "close", false, true),
			new UIPlayingEffectInfo(m_upGroup, "Option")
		};
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, array);
	}

	public UIProcess CreateJudgeResultState(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_upGroup, _1 ? "Success" : "Defeat");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void SetYIYIExpression(YIYIPlayState _1)
	{
		if (m_yiyiExpressionController != null)
		{
			m_yiyiExpressionController.SetYIYIExpression(_1);
		}
	}

	public void SetOptionState()
	{
		m_upGroup.SetToUIStateExtra("Option");
	}

	public void InitOptions(List<ConfigDataBaoQingTianQuestionClueInfo> _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		m_optionControllerList.Clear();
		BaoQingTianJudgeOptionIDParam[] componentsInChildren = m_upGroup.gameObject.GetComponentsInChildren<BaoQingTianJudgeOptionIDParam>(includeInactive: true);
		foreach (BaoQingTianJudgeOptionIDParam baoQingTianJudgeOptionIDParam in componentsInChildren)
		{
			ConfigDataBaoQingTianQuestionClueInfo configDataBaoQingTianQuestionClueInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianQuestionClueInfo(baoQingTianJudgeOptionIDParam.m_optionId);
			if (configDataBaoQingTianQuestionClueInfo != null && configDataBaoQingTianQuestionClueInfo.CaseId == _1)
			{
				BaoQingTianOptionUIController baoQingTianOptionUIController = GameObjectUtility.AddControllerToGameObject<BaoQingTianOptionUIController>(baoQingTianJudgeOptionIDParam.gameObject);
				m_optionControllerList.Add(baoQingTianOptionUIController);
				baoQingTianOptionUIController.UpdateItem(configDataBaoQingTianQuestionClueInfo, OnOptionClick, m_optionLizi);
			}
			else
			{
				baoQingTianJudgeOptionIDParam.SetActiveSafely(_1: false);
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

	public void InitQuestions(List<ConfigDataBaoQingTianQuestionInfo> _1)
	{
		m_questionControllerList.Clear();
		int i;
		for (i = 0; i < _1.Count && i < m_questionGameObjects.Count; i++)
		{
			BaoQingTianQuestionUIController baoQingTianQuestionUIController = GameObjectUtility.AddControllerToGameObject<BaoQingTianQuestionUIController>(m_questionGameObjects.get_Item(i));
			baoQingTianQuestionUIController.InitItem(_1.get_Item(i));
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
			m_questionGameObjects.get_Item(i).SetActiveSafely(_1: false);
		}
	}

	public void UpdateQuestions()
	{
		foreach (BaoQingTianQuestionUIController questionController in m_questionControllerList)
		{
			questionController.gameObject.SetActiveSafely(questionController.IsUnlock);
			questionController.UpdateItem(_1: false);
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
			baoQingTianQuestionUIController = m_questionControllerList.Find((BaoQingTianQuestionUIController baoQingTianQuestionUIController2) => baoQingTianQuestionUIController2.IsComplete);
		}
		return baoQingTianQuestionUIController;
	}

	public void UpdateButtonAndTopTips(BaoQingTianQuestionUIController _1)
	{
		m_reviewGroup.gameObject.SetActiveSafely(_1: false);
		m_reasoningButton.gameObject.SetActiveSafely(_1: false);
		m_openCountButton.gameObject.SetActiveSafely(_1: false);
		m_tipsText.gameObject.SetActiveSafely(_1: false);
		m_processTips.gameObject.SetActiveSafely(_1: false);
		m_openCountTips.gameObject.SetActiveSafely(_1: false);
		SetYIYIExpression(YIYIPlayState.Normal);
		BaoQingTianCaseInfo baoQingTianCaseInfo = GameStaticVar.gamePlayer._0024NiD(_1.m_config.CaseId);
		if (baoQingTianCaseInfo != null && baoQingTianCaseInfo.IsCompletedCourtBattle && baoQingTianCaseInfo.Config.BattleSceneId != 0)
		{
			m_reviewGroup.gameObject.SetActiveSafely(_1: true);
			m_yiyiController.SetYIYIState(YIYIPlayState.Completed);
		}
		else if (IsAllQuestionComplete(baoQingTianCaseInfo))
		{
			if (baoQingTianCaseInfo != null && baoQingTianCaseInfo.Config.BattleSceneId != 0)
			{
				m_openCountTips.SetActiveSafely(_1: true);
				m_openCountButton.gameObject.SetActiveSafely(_1: true);
				m_yiyiController.SetYIYIState(YIYIPlayState.Completed);
			}
			else
			{
				m_yiyiController.SetYIYIState(YIYIPlayState.Completed);
			}
		}
		else if (_1.IsComplete)
		{
			m_yiyiController.SetYIYIState(YIYIPlayState.Normal);
		}
		else if (_1.m_clue.Count == _1.m_config.AnswerList.Count)
		{
			m_tipsText.gameObject.SetActiveSafely(_1: true);
			m_reasoningButton.gameObject.SetActiveSafely(_1: true);
			m_reasoningButton.gameObject.GetComponent<CommonUIStateController>().SetToUIStateExtra("Show");
			SetYIYIExpression(YIYIPlayState.Filled);
			m_yiyiController.SetYIYIState(YIYIPlayState.Filled);
		}
		else if (_1.m_clue.Count < _1.m_config.AnswerList.Count)
		{
			m_processTips.gameObject.SetActiveSafely(_1: true);
			m_processTips.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BaoQingTianJudgeTip), UIUtility.GetChineseNumbers(_1.AnswerNum)) + $" {_1.m_clue.Count}/{_1.AnswerNum}";
			m_yiyiController.SetYIYIState(YIYIPlayState.Normal);
		}
		else
		{
			Debug.LogError("BaoQingTianJudge UpdateButton has other case");
		}
	}

	private bool IsAllQuestionComplete(BaoQingTianCaseInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (BaoQingTianQuestionUIController questionController in m_questionControllerList)
		{
			BaoQingTianQuestionInfo baoQingTianQuestionInfo = _1._0024WDb(questionController.m_config.ID);
			if (baoQingTianQuestionInfo == null || !baoQingTianQuestionInfo.IsCompleted)
			{
				return false;
			}
		}
		return true;
	}

	private BaoQingTianOptionUIController GetOption(int _1)
	{
		return m_optionControllerList.Find((BaoQingTianOptionUIController baoQingTianOptionUIController) => baoQingTianOptionUIController.ID == _1);
	}

	private void OnOptionClick(UIControllerBase _1)
	{
		BaoQingTianOptionUIController baoQingTianOptionUIController = _1 as BaoQingTianOptionUIController;
		if (baoQingTianOptionUIController != null && EventOnOptionClick != null)
		{
			EventOnOptionClick(baoQingTianOptionUIController);
		}
	}

	private void OnQuestionClick(UIControllerBase _1)
	{
		BaoQingTianQuestionUIController baoQingTianQuestionUIController = _1 as BaoQingTianQuestionUIController;
		if (baoQingTianQuestionUIController != null && EventOnQuestionClick != null)
		{
			EventOnQuestionClick(baoQingTianQuestionUIController);
		}
	}
}
