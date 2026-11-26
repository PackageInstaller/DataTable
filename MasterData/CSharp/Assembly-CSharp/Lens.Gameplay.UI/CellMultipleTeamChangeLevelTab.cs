using System;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMultipleTeamChangeLevelTab : UIModule
{
	private const string ACTIVE_SELECT = "active_select";

	private const string ON_CLICK = "on_click";

	private const string ACTIVE_NORMAL = "active_normal";

	private const string TEXT_NORMAL_NAME = "text_normal_name";

	private const string TEXT_SELECT_NAME = "text_select_name";

	private GameObjectBinderWrapBool m_activeSelect;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private GameObjectBinderWrapBool m_activeNormal;

	private LTextMeshProUGUIBinderWrap<string> m_textNormalName;

	private LTextMeshProUGUIBinderWrap<string> m_textSelectName;

	private int m_index;

	private string m_name;

	private Action<int> m_onSelect;

	private bool m_selected;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_activeNormal = new GameObjectBinderWrapBool("active_normal", bind);
		m_textNormalName = new LTextMeshProUGUIBinderWrap<string>("text_normal_name", bind);
		m_textSelectName = new LTextMeshProUGUIBinderWrap<string>("text_select_name", bind);
	}

	public override void Created()
	{
		m_onClick.Add = _OnClick;
	}

	public override void OnClose()
	{
		m_onClick.Remove = _OnClick;
		base.OnClose();
	}

	public void Refresh(string name, int index, Action<int> onSelect)
	{
		m_name = name;
		m_index = index;
		m_onSelect = onSelect;
		m_textNormalName.Value = name;
		m_textSelectName.Value = name;
	}

	public void SetSelect(bool selected)
	{
		m_selected = selected;
		m_activeNormal.Value = !selected;
		m_activeSelect.Value = selected;
	}

	private void _OnClick()
	{
		if (!m_selected)
		{
			m_onSelect?.Invoke(m_index);
		}
	}
}
