using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellFilterSortDropDown : UIModule
{
	protected const string ON_CLICK_SELECT = "onClick_select";

	protected const string ACTIVE_SEL = "active_sel";

	protected const string TXT_SELNAME = "txt_selname";

	protected const string TXT_UNSELNAME = "txt_unselname";

	protected const string ACTIVE_UNSEL = "active_unsel";

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	protected GameObjectBinderWrapBool m_activeSel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelname;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnselname;

	protected GameObjectBinderWrapBool m_activeUnsel;

	private CellFilterSortDropDownParams m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
		m_activeSel = new GameObjectBinderWrapBool("active_sel", bind);
		m_txtSelname = new LTextMeshProUGUIBinderWrap<string>("txt_selname", bind);
		m_txtUnselname = new LTextMeshProUGUIBinderWrap<string>("txt_unselname", bind);
		m_activeUnsel = new GameObjectBinderWrapBool("active_unsel", bind);
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnClickSelect;
	}

	public void Refresh(CellFilterSortDropDownParams data)
	{
		m_txtSelname.Value = data.name;
		m_txtUnselname.Value = data.name;
		m_data = data ?? new CellFilterSortDropDownParams();
		SetActive(m_data.sel);
	}

	public void SetActive(bool active)
	{
		if (m_data != null)
		{
			m_data.sel = active;
		}
		m_activeSel.Value = active;
	}

	private void OnClickSelect()
	{
		if (m_data != null && m_data.selectable)
		{
			m_data.onClickSelect?.Invoke(m_data.key);
		}
	}
}
