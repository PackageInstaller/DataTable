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

	public void Refresh(TaiWuXSHandBookInfo _1, TaiWuXiShuaiHandbookRewardState _1, int _1, int _1)
	{
		m_rewardInfo = _1;
		gameObject.SetActiveSafely(_1 != null);
		if (_1 == null)
		{
			RefreshProgress(0, 0, 0);
			return;
		}
		SetState(GetStateName(_1));
		if (m_thresholdText != null)
		{
			m_thresholdText.text = _1.XiShuaiNum.ToString();
		}
		RefreshProgress(_1, _1, _1.XiShuaiNum);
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

	private void SetState(string _1)
	{
		if (!(m_state == null) && !string.IsNullOrEmpty(_1) && m_state.GetUIStateDescByName(_1) != null)
		{
			m_state.SetToUIStateExtra(_1);
		}
	}

	private void RefreshProgress(int _1, int _1, int _1)
	{
		if (!(m_progressBar == null))
		{
			int num = _1 - _1;
			if (num <= 0)
			{
				m_progressBar.fillAmount = ((_1 >= _1 && _1 > 0) ? 1f : 0f);
			}
			else
			{
				m_progressBar.fillAmount = Mathf.Clamp01((float)(_1 - _1) / (float)num);
			}
		}
	}

	private static string GetStateName(TaiWuXiShuaiHandbookRewardState _1)
	{
		return _1 switch
		{
			TaiWuXiShuaiHandbookRewardState.CanReceive => "CanOpen", 
			TaiWuXiShuaiHandbookRewardState.Received => "Opened", 
			_ => "Normal", 
		};
	}
}
