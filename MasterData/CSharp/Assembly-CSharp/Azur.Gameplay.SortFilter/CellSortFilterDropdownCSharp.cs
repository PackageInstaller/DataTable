using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Azur.Gameplay.SortFilter;

public class CellSortFilterDropdownCSharp : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string GO_ACTIVE = "go_active";

	protected const string TXT_NAME_H = "txt_name_h";

	protected const string GO_NAME_H = "go_name_h";

	protected const string GO_NAME = "go_name";

	protected const string GO_LINE = "go_line";

	protected const string ON_CLICK_SELECT = "onClick_select";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_goActive;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameH;

	protected GameObjectBinderWrapBool m_goNameH;

	protected GameObjectBinderWrapBool m_goName;

	protected GameObjectBinderWrapBool m_goLine;

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	private CellSortFilterDropdownParams m_data;

	public int Key
	{
		get
		{
			if (m_data == null)
			{
				return 0;
			}
			return m_data.key;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goActive = new GameObjectBinderWrapBool("go_active", bind);
		m_txtNameH = new LTextMeshProUGUIBinderWrap<string>("txt_name_h", bind);
		m_goNameH = new GameObjectBinderWrapBool("go_name_h", bind);
		m_goName = new GameObjectBinderWrapBool("go_name", bind);
		m_goLine = new GameObjectBinderWrapBool("go_line", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnClick;
	}

	public void SetData(CellSortFilterDropdownParams data)
	{
		m_data = data ?? new CellSortFilterDropdownParams();
		m_txtName.Value = m_data.name;
		m_txtNameH.Value = m_data.name;
		m_goLine.Value = m_data.showLine;
		SetSelected(m_data.sel);
	}

	public void SetSelected(bool active)
	{
		if (m_data != null)
		{
			m_data.sel = active;
		}
		m_goActive.Value = active;
		m_goName.Value = active;
		m_goNameH.Value = !active;
	}

	private void OnClick()
	{
		if (m_data != null && m_data.selectable)
		{
			m_data.onClickSelect?.Invoke(m_data.key);
		}
	}
}
