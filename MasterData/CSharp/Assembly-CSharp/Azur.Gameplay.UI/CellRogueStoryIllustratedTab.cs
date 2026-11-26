using System;
using Azur.Gameplay.Rogue;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellRogueStoryIllustratedTab : UIModule
{
	private const string GO_SELECTED = "go_selected";

	private const string GO_UNLOCKED = "go_unlocked";

	private const string TXT_SELECTED_TITLE = "txt_selectedTitle";

	private const string TXT_COMMON_TITLE = "txt_commonTitle";

	private const string CLICK = "click";

	private GameObjectBinderWrapBool m_goSelected;

	private GameObjectBinderWrapBool m_goUnlocked;

	private LTextMeshProUGUIBinderWrap<string> m_txtSelectedTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtCommonTitle;

	private LButtonBinderWrap<UnityAction> m_click;

	private Action<RogueStoryIllustrated> m_onClick;

	private RogueStoryIllustrated m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
		m_goUnlocked = new GameObjectBinderWrapBool("go_unlocked", bind);
		m_txtSelectedTitle = new LTextMeshProUGUIBinderWrap<string>("txt_selectedTitle", bind);
		m_txtCommonTitle = new LTextMeshProUGUIBinderWrap<string>("txt_commonTitle", bind);
		m_click = new LButtonBinderWrap<UnityAction>("click", bind);
	}

	public override void Created()
	{
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void InitUIEvents()
	{
		m_click.Add = OnClicked;
	}

	public void RefreshByData(CellRogueStoryIllustratedTabOptions param)
	{
		m_data = param.data;
		m_onClick = param.onClick;
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (m_data != null)
		{
			m_txtCommonTitle.Value = m_data.cfg.gathertitle.value;
			m_txtSelectedTitle.Value = m_data.cfg.gathertitle.value;
			m_goUnlocked.Value = !m_data.hasUnlocked;
		}
	}

	public void RefreshSelected(int id)
	{
		if (m_data != null)
		{
			bool value = id == m_data.cfg.id;
			m_goSelected.Value = value;
		}
	}

	private void OnClicked()
	{
		if (m_data != null)
		{
			m_onClick?.Invoke(m_data);
		}
	}
}
