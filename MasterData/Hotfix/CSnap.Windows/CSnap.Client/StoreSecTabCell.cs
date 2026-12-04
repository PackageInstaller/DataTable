using System.Collections;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class StoreSecTabCell : AUISelectLoopCell
{
	public GameObject normalRoot;

	public GameObject isOnRoot;

	public UITextMeshPro normalText;

	public UITextMeshPro isOnText;

	private int m_shopId;

	public override void OnInitCell()
	{
		base.OnInitCell();
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		m_shopId = (int)dataList.get_Item(index);
		ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(m_shopId);
		normalText.SetText((ulong)shopList.ShopDec);
		isOnText?.SetText((ulong)shopList.ShopDec);
		bool selected = _selectHandler.CheckIsSelect(index);
		SetSelected(selected);
	}

	public override void OnClick()
	{
		base.OnClick();
	}

	public override void OnSelected(bool isSelect)
	{
		base.OnSelected(isSelect);
		SetSelected(isSelect);
	}

	private void SetSelected(bool isSelect)
	{
		if (normalRoot != null)
		{
			UIUtils.SetActive(normalRoot, !isSelect);
		}
		if (isOnRoot != null)
		{
			UIUtils.SetActive(isOnRoot, isSelect);
		}
	}
}
