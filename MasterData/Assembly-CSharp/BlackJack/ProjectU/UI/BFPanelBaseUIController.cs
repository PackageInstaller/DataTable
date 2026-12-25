using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BFPanelBaseUIController : MonoBehaviour
{
	public Action<ConfigDataBackFlowActivity, ActivityParam> m_onPanelItemClickCb;

	public Action<ConfigDataBackFlowActivity> m_onPanelExplainClickCb;

	public Action<ConfigDataBackFlowActivity, int> m_onTaskMissionClick;

	public Action<ConfigDataBackFlowActivity, int> m_onTaskScoreItemClick;

	protected CanvasGroup m_canvasGroup;

	public ButtonEx m_explainBtn;

	public ConfigDataBackFlowActivity ActivityInfo { get; set; }

	private void Awake()
	{
		OnInit();
	}

	public virtual void OpenInfo(ConfigDataBackFlowActivity p1)
	{
		ActivityInfo = p1;
		m_canvasGroup.alpha = 1f;
		m_canvasGroup.blocksRaycasts = true;
		UpdateInfo(p1);
	}

	public virtual void CloseInfo()
	{
		m_canvasGroup.alpha = 0f;
		m_canvasGroup.blocksRaycasts = false;
	}

	public virtual void UpdateInfo(ConfigDataBackFlowActivity p1)
	{
		if (ActivityInfo != p1)
		{
			Debug.LogWarning("Update Wrong Info???");
		}
	}

	protected virtual void OnInit()
	{
		m_canvasGroup = transform.gameObject.GetOrAddComponent<CanvasGroup>();
		m_explainBtn = transform.Find("ExplainButton").GetComponent<ButtonEx>();
		if (null != m_explainBtn)
		{
			m_explainBtn.OnClick.AddListener(OnExplainBtnClick);
		}
	}

	private void OnExplainBtnClick()
	{
		if (m_onPanelExplainClickCb != null)
		{
			m_onPanelExplainClickCb(ActivityInfo);
		}
	}
}
