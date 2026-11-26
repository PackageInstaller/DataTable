using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellMountSnackItem : UIModule
{
	protected const string TXT_SATIETY = "txt_Satiety";

	protected LTextMeshProUGUIBinderWrap<string> m_txtSatiety;

	protected const string MODULE_BASIC_ITEM = "module_basicItem";

	public CellBasicItem m_basicItem;

	public Action<int, CellMountSnackItem> OnClickCallback;

	private int m_itemId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtSatiety = new LTextMeshProUGUIBinderWrap<string>("txt_Satiety", bind);
	}

	public override void Created()
	{
		m_basicItem = AddModule<CellBasicItem, GameObject>(this, bind.GetComponent<UIBinding>("module_basicItem").gameObject);
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void SetData(int itemId)
	{
		if (itemId > 0)
		{
			m_itemId = itemId;
			CellBasicItemParams data = new CellBasicItemParams
			{
				itemType = 3,
				itemId = itemId,
				itemNum = AzurWorld.BagMgr.getItemNumByItemId(itemId),
				callback = _OnBasicItemClick,
				noReddot = true,
				qualityLineActive = true
			};
			m_basicItem.SetDataContent(data, -1);
			TDFood data2 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId);
			m_txtSatiety.Value = $"+{data2.satietyScore}";
		}
	}

	private void _OnBasicItemClick(CellBasicItemParams data)
	{
		if (m_itemId > 0)
		{
			OnClickCallback?.Invoke(m_itemId, this);
		}
	}
}
