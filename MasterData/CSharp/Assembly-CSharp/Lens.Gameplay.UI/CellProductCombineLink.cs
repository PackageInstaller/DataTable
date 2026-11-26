using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellProductCombineLink : UIModule
{
	protected const string GO_SELECTED = "go_selected";

	protected const string GO_NEXT = "go_next";

	protected const string IMG_ICON = "img_icon";

	protected const string IMG_QUALITY = "img_quality";

	protected const string ON_CLICK_SELECT = "onClick_select";

	protected GameObjectBinderWrapBool m_goSelected;

	protected GameObjectBinderWrapBool m_goNext;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LImageBinderWrap<string> m_imgQuality;

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	protected const string ANI_CELL_LINK_JUMP = "ani_cellLinkJump";

	protected Animation m_aniCellLinkJump;

	private const string DarkBgPath = "Assets/ResourcesAssets/UI/Atlas/CommonItem/tex_common_bg_quality_dark_0{0}.png";

	private const string AnimLinkJumpSelected = "anim_product_cell_linkjump_selected";

	private const string AnimLinkJumpIn = "anim_product_cell_linkjump_in";

	private ProductCombineLinkNode m_data;

	private bool m_isLast;

	private int m_currentSelectItemId;

	public Action<ProductCombineLinkNode> OnClickCombineLink;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
		m_goNext = new GameObjectBinderWrapBool("go_next", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgQuality = new LImageBinderWrap<string>("img_quality", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
		m_aniCellLinkJump = bind.GetComponent<Animation>("ani_cellLinkJump");
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnClickSelect;
	}

	public override void OnClose()
	{
		m_onClickSelect.Remove = OnClickSelect;
		base.OnClose();
	}

	public void SetData(ProductCombineLinkNode data, bool isLast, int currentSelectItemId)
	{
		m_data = data;
		m_isLast = isLast;
		m_currentSelectItemId = currentSelectItemId;
		Refresh();
	}

	private void Refresh()
	{
		if (m_data != null)
		{
			int itemID = m_data.ItemID;
			int itemType = ((m_data.ItemType == 0) ? 3 : m_data.ItemType);
			m_imgIcon.Value = WorldAdapter.GetIcon(itemType, itemID);
			int itemQuality = WorldAdapter.GetItemQuality(itemType, itemID);
			m_imgQuality.Value = $"Assets/ResourcesAssets/UI/Atlas/CommonItem/tex_common_bg_quality_dark_0{(itemQuality + 1).ToString()}.png";
			SetSelect(m_currentSelectItemId == itemID);
			if ((bool)m_aniCellLinkJump)
			{
				m_aniCellLinkJump.Play(m_isLast ? "anim_product_cell_linkjump_selected" : "anim_product_cell_linkjump_in");
			}
		}
	}

	public void SetSelect(bool select)
	{
		m_goSelected.Value = select;
		m_goNext.Value = !select;
	}

	private void OnClickSelect()
	{
		if (m_data != null && m_currentSelectItemId != m_data.ItemID)
		{
			OnClickCombineLink?.Invoke(m_data);
		}
	}
}
