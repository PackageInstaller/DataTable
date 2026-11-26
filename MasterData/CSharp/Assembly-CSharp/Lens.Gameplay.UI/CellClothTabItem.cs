using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellClothTabItem : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string TXT_NAME = "txt_name";

	private const string GO_SELECTED = "go_selected";

	private const string ON_CLICK_ITEM = "onClick_item";

	private const string ON_POINT_ENTER_ITEM = "onPointer_Enter_item";

	private const string IMG_ICON_SELECT = "img_icon_select";

	private const string TXT_NAME_SELECT = "txt_name_select";

	private const string GO_NORMAL = "go_normal";

	private const string BTN_SELECT = "btn_Select";

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private GameObjectBinderWrapBool m_goSelected;

	private LButtonBinderWrap<UnityAction> m_onClickItem;

	private LButtonBinderWrap<UnityAction> m_onHoverItem;

	private LImageBinderWrap<string> m_imgIconSelect;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameSelect;

	private GameObjectBinderWrapBool m_goNormal;

	private LButton m_btnSelect;

	private int m_TypeId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
		m_onClickItem = new LButtonBinderWrap<UnityAction>("onClick_item", bind);
		m_onHoverItem = new LButtonBinderWrap<UnityAction>("onPointer_Enter_item", bind);
		m_imgIconSelect = new LImageBinderWrap<string>("img_icon_select", bind);
		m_txtNameSelect = new LTextMeshProUGUIBinderWrap<string>("txt_name_select", bind);
		m_goNormal = new GameObjectBinderWrapBool("go_normal", bind);
		m_btnSelect = bind.GetComponent<LButton>("btn_Select");
	}

	public override void Created()
	{
		m_onClickItem.Add = OnClickItem;
		m_onHoverItem.Add = OnHoverItem;
	}

	private void OnClickItem()
	{
		if (parent is PageCustomClothes pageCustomClothes)
		{
			pageCustomClothes.SwitchTab(m_TypeId);
		}
	}

	private void OnHoverItem()
	{
		if (parent is PageCustomClothes pageCustomClothes)
		{
			pageCustomClothes.HoverTab(m_TypeId);
		}
	}

	public void SetData(int key)
	{
		TDClothingTab data = TDBaseTable<TDClothingTabTable, TDClothingTab, int>.GetData(key);
		m_TypeId = data.typeId;
		m_txtName.Value = data.name.ToString();
		m_txtNameSelect.Value = data.name.ToString();
		m_imgIcon.Value = data.icon;
		m_imgIconSelect.Value = data.iconSelected;
		m_goSelected.Value = false;
		m_goNormal.Value = true;
	}

	public void UpdateSelected(int typeId)
	{
		m_goSelected.Value = m_TypeId == typeId;
		m_goNormal.Value = m_TypeId != typeId;
	}

	public void TryClickBtn(int typeId)
	{
		if (m_TypeId == typeId)
		{
			m_btnSelect?.PerformClick();
		}
	}
}
