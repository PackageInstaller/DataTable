using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellSortFilterOption : UIModule
{
	protected const string ACTIVE_ON = "active_on";

	protected const string ACTIVE_OFF = "active_off";

	protected const string TXT_NAME_ON = "txt_name_on";

	protected const string TXT_NAME_OFF = "txt_name_off";

	protected const string ON_CLICK = "on_click";

	protected GameObjectBinderWrapBool m_activeOn;

	protected GameObjectBinderWrapBool m_activeOff;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameOff;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	private Action<EAccessorySoulEssenceSortOrder> m_onClickAction;

	private EAccessorySoulEssenceSortOrder m_sortType;

	private CellSortFilterOptionParams m_params;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeOn = new GameObjectBinderWrapBool("active_on", bind);
		m_activeOff = new GameObjectBinderWrapBool("active_off", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txt_name_on", bind);
		m_txtNameOff = new LTextMeshProUGUIBinderWrap<string>("txt_name_off", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
	}

	public override void Created()
	{
		m_onClick.Add = _OnClick;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_onClick.Remove = _OnClick;
	}

	public void SetOptionData(EAccessorySoulEssenceSortOrder sortOrder, Action<EAccessorySoulEssenceSortOrder> clickAction, bool isSoulEssence = false)
	{
		m_txtNameOn.Value = TDWordsTable.GetValue(((sortOrder == EAccessorySoulEssenceSortOrder.recommend) & isSoulEssence) ? "ui_accessory_filter_text_6" : $"ui_accessory_filter_text_{(int)sortOrder}");
		m_txtNameOff.Value = m_txtNameOn.Value;
		m_sortType = sortOrder;
		m_onClickAction = clickAction;
	}

	public void SetParams(CellSortFilterOptionParams param)
	{
		if (param != null)
		{
			m_txtNameOn.Value = param.name;
			m_txtNameOff.Value = param.name;
			m_params = param;
			m_activeOff.Value = true;
			m_activeOn.Value = false;
		}
	}

	public void SetSelect(bool select)
	{
		m_activeOn.Value = select;
		m_activeOff.Value = !select;
	}

	public void SetActiveSortType(EAccessorySoulEssenceSortOrder sortOrder)
	{
		m_activeOn.Value = m_sortType == sortOrder;
		m_activeOff.Value = m_sortType != sortOrder;
	}

	private void _OnClick()
	{
		m_onClickAction?.Invoke(m_sortType);
		if (m_params != null)
		{
			m_params.OnClick?.Invoke(m_params.index);
		}
	}
}
