using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellGiveGiftItem : UIModule
{
	private const string TEXT_FAVOUR_NUM = "text_favourNum";

	private const string GO_FAVOR = "go_favor";

	private const string CELL_ICON = "cellIcon";

	private LTextMeshProUGUIBinderWrap<string> m_textFavourNum;

	private GameObjectBinderWrapBool m_goFavor;

	private UIBindingBinderWrap<CellBasicItem> m_cellIcon;

	private const string ROOT = "root";

	private RectTransform m_root;

	public Action<int, RectTransform> m_callback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_root = bind.GetComponent<RectTransform>("root");
		m_textFavourNum = new LTextMeshProUGUIBinderWrap<string>("text_favourNum", bind);
		m_goFavor = new GameObjectBinderWrapBool("go_favor", bind);
		m_cellIcon = new UIBindingBinderWrap<CellBasicItem>("cellIcon", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellIcon.Dispose();
	}

	public override void Created()
	{
	}

	public void Refresh(CellGiveGiftItemParam data)
	{
		m_textFavourNum.Value = "+" + data.favourValue;
		m_goFavor.Value = data.bFavour == 1;
		m_callback = data.callback;
		m_cellIcon.Value.SetDataContent(new CellBasicItemParams
		{
			itemType = 3,
			itemId = data.itemId,
			itemNum = data.itemNum,
			noReddot = true,
			noTip = false,
			callback = OnClickCallBack
		}, -1);
	}

	public void OnClickCallBack(CellBasicItemParams cell)
	{
		m_callback(cell.itemId, m_root);
	}

	public void setSel(bool bSel)
	{
		m_cellIcon.Value.setSel(bSel);
	}
}
