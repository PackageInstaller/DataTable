using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiHandbookRewardItemUIController : UIControllerBase
{
	public Action<TaiWuXSHandBookInfo, GameObject> ActionOnClick;

	private const string StateNormal = "Normal";

	private const string StateCanOpen = "CanOpen";

	private const string StateOpened = "Opened";

	private TaiWuXSHandBookInfo m_rewardInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_state;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_thresholdText;

	[AutoBind("./ProgressBar", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_progressBar;

	public void Refresh(TaiWuXSHandBookInfo p1, TaiWuXiShuaiHandbookRewardState p2, int p3, int p4)
	{
		m_rewardInfo = p1;
		gameObject.SetActiveSafely(p1 != null);
		if (p1 == null)
		{
			RefreshProgress(0, 0, 0);
			return;
		}
		SetState(GetStateName(p2));
		if (m_thresholdText != null)
		{
			m_thresholdText.text = p1.XiShuaiNum.ToString();
		}
		RefreshProgress(p3, p4, p1.XiShuaiNum);
		if (m_button != null)
		{
			m_button.interactable = true;
		}
	}

	public override void Clear()
	{
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnClick);
		}
		ActionOnClick = null;
		m_rewardInfo = null;
		base.Clear();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_button != null)
		{
			m_button.onClick.AddListener(OnClick);
		}
	}

	private void OnClick()
	{
		if (m_rewardInfo != null)
		{
			ActionOnClick?.Invoke(m_rewardInfo, gameObject);
		}
	}

	private void SetState(string p1)
	{
		if (!(m_state == null) && !string.IsNullOrEmpty(p1) && m_state.GetUIStateDescByName(p1) != null)
		{
			m_state.SetToUIStateExtra(p1);
		}
	}

	private void RefreshProgress(int p1, int p2, int p3)
	{
		if (!(m_progressBar == null))
		{
			int num = p3 - p2;
			if (num <= 0)
			{
				m_progressBar.fillAmount = ((p1 >= p3 && p3 > 0) ? 1f : 0f);
			}
			else
			{
				m_progressBar.fillAmount = Mathf.Clamp01((float)(p1 - p2) / (float)num);
			}
		}
	}

	private static string GetStateName(TaiWuXiShuaiHandbookRewardState p1)
	{
		return p1 switch
		{
			TaiWuXiShuaiHandbookRewardState.CanReceive => "CanOpen", 
			TaiWuXiShuaiHandbookRewardState.Received => "Opened", 
			_ => "Normal", 
		};
	}
}
