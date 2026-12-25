using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianQuestionUIController : UIControllerBase
{
	public enum State
	{
		Normal,
		Right,
		False,
		Fixed
	}

	private string m_randomIndex = "0";

	public List<BaoQingTianOptionUIController> m_clue = new List<BaoQingTianOptionUIController>();

	public List<CommonUIStateController> m_commonUIStateControllerList = new List<CommonUIStateController>();

	public ConfigDataBaoQingTianQuestionInfo m_config;

	public State m_state;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_commonUIStateController;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_buttonEx;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	[AutoBind("./ProcessGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_processGroup;

	[AutoBind("./ProcessGroup/AnswerText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_answerText;

	[AutoBind("./ProcessGroup/TaskPointsGroup/TaskPoint1", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_taskPoint1;

	[AutoBind("./ProcessGroup/TaskPointsGroup/TaskPoint2", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_taskPoint2;

	[AutoBind("./ProcessGroup/TaskPointsGroup/TaskPoint3", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_taskPoint3;

	public bool IsUnlock
	{
		get
		{
			BaoQingTianCaseInfo baoQingTianCaseInfo = GameStaticVar.gamePlayer._0024PjD(m_config.CaseId);
			if (baoQingTianCaseInfo == null)
			{
				return false;
			}
			return baoQingTianCaseInfo._0024cEb(m_config.ID) != null;
		}
	}

	public bool IsAnswerRight
	{
		get
		{
			bool flag = true;
			foreach (BaoQingTianOptionUIController item in m_clue)
			{
				flag &= m_config.AnswerList.Contains(item.ID);
			}
			return flag;
		}
	}

	public bool IsComplete
	{
		get
		{
			BaoQingTianCaseInfo baoQingTianCaseInfo = ((GameStaticVar.gamePlayer != null) ? GameStaticVar.gamePlayer._0024PjD(m_config.CaseId) : null);
			if (baoQingTianCaseInfo == null)
			{
				return false;
			}
			if (baoQingTianCaseInfo._0024cEb(m_config.ID) == null)
			{
				return false;
			}
			return baoQingTianCaseInfo._0024cEb(m_config.ID).IsCompleted;
		}
	}

	public int AnswerNum => m_config.AnswerList.Count;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public UIProcess CreateQuestionRightOrFalseEffect(bool p1)
	{
		UIPlayingEffectInfo[] p2 = new UIPlayingEffectInfo[1]
		{
			new UIPlayingEffectInfo(m_processGroup, p1 ? "Right" : "False")
		};
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, p2);
	}

	public void UpdateItem(bool p1)
	{
		if (IsUnlock)
		{
			m_commonUIStateController.SetToUIStateExtra(p1 ? ("Light" + m_randomIndex) : ("Dark" + m_randomIndex));
			if (IsComplete)
			{
				m_processGroup.SetToUIStateExtra("Fixed");
				m_clue.Clear();
			}
			else if (p1)
			{
				m_processGroup.SetToUIStateExtra("Normal");
			}
			else
			{
				m_processGroup.SetToUIStateExtra("CanClick");
			}
			int i;
			for (i = 0; i < m_clue.Count; i++)
			{
				m_commonUIStateControllerList.get_Item(i).SetToUIStateExtra("Fixed");
			}
			for (; i < AnswerNum; i++)
			{
				m_commonUIStateControllerList.get_Item(i).SetToUIStateExtra(p1 ? "Light" : "Dark");
			}
		}
	}

	public void InitItem(ConfigDataBaoQingTianQuestionInfo p1)
	{
		m_config = p1;
		m_text.text = ConfigDataUtils._0024Shb(p1.ContentStrKey);
		m_answerText.text = ConfigDataUtils._0024Shb(p1.SuccessedStrKey);
		m_randomIndex = (Random.Range(0, 10) % 2).ToString();
		m_clue.Clear();
		m_commonUIStateControllerList.Clear();
		m_commonUIStateControllerList.Add(m_taskPoint1);
		m_commonUIStateControllerList.Add(m_taskPoint2);
		m_commonUIStateControllerList.Add(m_taskPoint3);
		for (int i = 0; i < m_commonUIStateControllerList.Count; i++)
		{
			m_commonUIStateControllerList.get_Item(i).gameObject.SetActiveSafely(p2: false);
		}
		for (int j = 0; j < p1.AnswerList.Count && j < m_commonUIStateControllerList.Count; j++)
		{
			m_commonUIStateControllerList.get_Item(j).gameObject.SetActiveSafely(p2: true);
			m_commonUIStateControllerList.get_Item(j).SetToUIStateExtra("Dark");
		}
	}

	public bool IsContainsOption(BaoQingTianOptionUIController p1)
	{
		return m_clue.Contains(p1);
	}

	public void AddOption(BaoQingTianOptionUIController p1)
	{
		if (!IsComplete && !m_clue.Contains(p1) && m_config.AnswerList.Count > m_clue.Count)
		{
			m_clue.Add(p1);
			p1.OnClick(p1: true, IsComplete);
			m_commonUIStateControllerList.get_Item(m_clue.Count - 1).SetToUIStateExtra("Fixed");
		}
	}

	public void RemoveOption(BaoQingTianOptionUIController p1)
	{
		if (!IsComplete && m_clue.Contains(p1))
		{
			m_clue.Remove(p1);
			p1.OnClick(p1: false, IsComplete);
			m_commonUIStateControllerList.get_Item(m_clue.Count).SetToUIStateExtra("Light");
		}
	}

	public void RemoveAllOption()
	{
		foreach (BaoQingTianOptionUIController item in m_clue)
		{
			item.OnClick(p1: false, p2: false);
		}
		m_clue.Clear();
		for (int i = 0; i < AnswerNum; i++)
		{
			m_commonUIStateControllerList.get_Item(i).SetToUIStateExtra("Dark");
		}
	}

	private bool IsQuestionUnlock(ConfigDataBaoQingTianQuestionInfo p1)
	{
		int p2 = 0;
		return (byte)(1u & (GameStaticVar.gamePlayer._0024cQD(p1.UnlockCond, out p2) ? 1u : 0u)) != 0;
	}
}
