using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellBattlePassIconBag : UIModule
{
	private const string RECT_CELL_ICON_BAG = "rectCellIconBag";

	private RectTransform m_rectCellIconBag;

	private CellBasicItem m_cellItem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectCellIconBag = bind.GetComponent<RectTransform>("rectCellIconBag");
	}

	public override void Created()
	{
		m_cellItem = AddModule<CellBasicItem, GameObject>(this, m_rectCellIconBag.gameObject);
	}

	public void SetData(int type, int itemId, int num, bool showAccess = true)
	{
		m_cellItem.SetDataContent(new CellBasicItemParams
		{
			itemType = type,
			itemId = itemId,
			itemNum = num,
			noReddot = true,
			qualityLineActive = true,
			callback = (showAccess ? null : new Action<CellBasicItemParams>(OnClickHideAccess))
		}, -1);
	}

	private void OnClickHideAccess(CellBasicItemParams data)
	{
		LuaShitManager.L_ItemTplManager.DoAction<int, int, ulong, LuaTable, bool>("showInfoTip", data.itemType, data.itemId, data.guid, null, t5: true);
	}
}
