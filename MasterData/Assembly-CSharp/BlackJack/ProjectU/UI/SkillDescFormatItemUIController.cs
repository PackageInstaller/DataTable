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

	public void UpdateView(SkillFormatInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		bool flag = !string.IsNullOrEmpty(p1.m_title);
		if (m_titleState != null)
		{
			m_titleState.gameObject.SetActiveSafely(flag);
			if (flag)
			{
				m_titleState.SetToUIStateExtra(GetFormatTitleState(p1.m_formatType));
			}
		}
		if (m_layoutGroup != null)
		{
			m_layoutGroup.padding.top = (flag ? m_titlePaddingTop : 0);
		}
		if (m_nameText != null)
		{
			m_nameText.text = p1.m_title;
		}
		if (m_descText != null)
		{
			m_descText.SetContentText(p1.m_desc);
		}
		gameObject.SetActiveSafely(p2: true);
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

	private string GetFormatTitleState(SkillFormatType p1)
	{
		switch (p1)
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

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (EventOnLinkTextClick != null)
		{
			EventOnLinkTextClick(p1, p2);
		}
	}
}
