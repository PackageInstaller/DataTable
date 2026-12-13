using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SkillDescFormatItemUIController : UIControllerBase
{
	public Action<string, string> EventOnLinkTextClick;

	[AutoBind("./Title", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_titleState;

	[AutoBind("./Title/NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	private UnderscoreLinkText m_descText;

	private VerticalLayoutGroup m_layoutGroup;

	private int m_titlePaddingTop;

	public void UpdateView(SkillFormatInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		bool flag = !string.IsNullOrEmpty(_1.m_title);
		if (m_titleState != null)
		{
			m_titleState.gameObject.SetActiveSafely(flag);
			if (flag)
			{
				m_titleState.SetToUIStateExtra(GetFormatTitleState(_1.m_formatType));
			}
		}
		if (m_layoutGroup != null)
		{
			m_layoutGroup.padding.top = (flag ? m_titlePaddingTop : 0);
		}
		if (m_nameText != null)
		{
			m_nameText.text = _1.m_title;
		}
		if (m_descText != null)
		{
			m_descText.SetContentText(_1.m_desc);
		}
		gameObject.SetActiveSafely(_1: true);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_layoutGroup = GetComponent<VerticalLayoutGroup>();
		if (m_layoutGroup != null)
		{
			m_titlePaddingTop = m_layoutGroup.padding.top;
		}
		if (m_descText != null)
		{
			m_descText.OnLinkClick.RemoveAllListeners();
			m_descText.OnLinkClick.AddListener(OnContentLinkTextClick);
		}
	}

	private string GetFormatTitleState(SkillFormatType _1)
	{
		switch (_1)
		{
		case SkillFormatType.Positive:
			return "Red";
		case SkillFormatType.Passive:
		case SkillFormatType.Collective:
		case SkillFormatType.Assist:
			return "Blue";
		default:
			return "Yellow";
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (EventOnLinkTextClick != null)
		{
			EventOnLinkTextClick(_1, _1);
		}
	}
}
