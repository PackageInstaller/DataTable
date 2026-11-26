using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.Cell;

public class CellMapLimitInfo : UIModule
{
	protected const string TXT_LIMIT = "txt_limit";

	protected const string BTN_HELP = "btn_help";

	protected const string GO_HELP_INFO = "go_helpInfo";

	protected const string TXT_TIPS = "txt_tips";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLimit;

	protected LButtonBinderWrap<UnityAction> m_btnHelp;

	protected GameObjectBinderWrapBool m_goHelpInfo;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTips;

	protected const string RECT_HELP_INFO_BG = "rect_helpInfoBg";

	protected const string RECT_TIPS = "rect_tips";

	protected RectTransform m_rectHelpInfoBg;

	protected RectTransform m_rectTips;

	private int m_timerId;

	public Action<CellMapLimitInfo> OnHelpWillShow;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectHelpInfoBg = bind.GetComponent<RectTransform>("rect_helpInfoBg");
		m_rectTips = bind.GetComponent<RectTransform>("rect_tips");
		m_txtLimit = new LTextMeshProUGUIBinderWrap<string>("txt_limit", bind);
		m_btnHelp = new LButtonBinderWrap<UnityAction>("btn_help", bind);
		m_goHelpInfo = new GameObjectBinderWrapBool("go_helpInfo", bind);
		m_txtTips = new LTextMeshProUGUIBinderWrap<string>("txt_tips", bind);
	}

	public override void Created()
	{
		m_btnHelp.Add = ShowHelpTips;
		HideHelpInfo();
	}

	public override void Destroy()
	{
		m_btnHelp.Remove = ShowHelpTips;
		OnHelpWillShow = null;
		StopHelpTimer();
		base.Destroy();
	}

	public void SetVisible(bool visible)
	{
		gameObject.SetActive(visible);
		if (!visible)
		{
			HideHelpInfo();
		}
	}

	public void SetLimitText(string limitText)
	{
		m_txtLimit.Value = limitText;
	}

	public void SetTipsText(string tipsText)
	{
		m_txtTips.Value = tipsText;
	}

	public void HideHelpInfo()
	{
		m_goHelpInfo.Value = false;
		StopHelpTimer();
	}

	private void ShowHelpTips()
	{
		if (!m_goHelpInfo.Value)
		{
			OnHelpWillShow?.Invoke(this);
		}
		m_goHelpInfo.Value = !m_goHelpInfo.Value;
		StopHelpTimer();
		if (m_goHelpInfo.Value)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectTips);
			m_rectHelpInfoBg.sizeDelta = new Vector2(m_rectHelpInfoBg.sizeDelta.x, m_rectTips.sizeDelta.y + 10f);
			m_timerId = TimerMgr.instance.Once((float _) =>
			{
				m_goHelpInfo.Value = false;
			}, 3f);
		}
	}

	private void StopHelpTimer()
	{
		if (TimerMgr.instance.Find(m_timerId))
		{
			TimerMgr.instance.Stop(m_timerId);
			m_timerId = 0;
		}
	}
}
