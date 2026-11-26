using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellFurnitureTabItem : UIModule
{
	private const string ACTIVE_SELECT = "activeSelect";

	private const string TXT_NAME = "txtName";

	private const string BTN_TAB_CLICK = "btnTabClick";

	private GameObjectBinderWrapBool m_activeSelect;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LButtonBinderWrap<UnityAction> m_btnTabClick;

	public Action<int> onTabCallback;

	private int m_index;

	private int m_itemId;

	private bool m_isSelected;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSelect = new GameObjectBinderWrapBool("activeSelect", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_btnTabClick = new LButtonBinderWrap<UnityAction>("btnTabClick", bind);
	}

	public override void Created()
	{
		m_btnTabClick.Add = onClickTabItem;
	}

	private void onClickTabItem()
	{
		if (onTabCallback != null)
		{
			onTabCallback(m_itemId);
		}
	}

	public void SetContentData(int index, int itemId)
	{
		m_index = index;
		m_itemId = itemId;
		Refresh();
	}

	private void Refresh()
	{
		if (bind != null && m_itemId > 0)
		{
			m_txtName.Value = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_itemId).name.ToString();
			RefreshSelected();
		}
	}

	private void RefreshSelected()
	{
		if (bind != null)
		{
			m_activeSelect.Value = m_isSelected;
		}
	}

	public void SetSelected(bool isSelected)
	{
		m_isSelected = isSelected;
		RefreshSelected();
	}

	public int GetItemId()
	{
		return m_itemId;
	}

	public override void OnClose()
	{
		base.OnClose();
		onTabCallback = null;
	}
}
