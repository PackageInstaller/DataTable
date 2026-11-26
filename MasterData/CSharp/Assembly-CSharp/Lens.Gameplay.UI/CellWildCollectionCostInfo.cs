using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellWildCollectionCostInfo : UIModule
{
	protected const string RECT_ICON_BAG = "rectIconBag";

	protected RectTransform m_rectIconBag;

	private RewardData m_cacheInfo;

	private CellIconBag m_cellIconBag;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectIconBag = bind.GetComponent<RectTransform>("rectIconBag");
	}

	public override void Created()
	{
		m_cellIconBag = AddModule<CellIconBag, GameObject>(this, m_rectIconBag.gameObject);
	}

	public void SetData(RewardData itemInfo)
	{
		m_cacheInfo = itemInfo;
		RefreshInfo();
	}

	public void RefreshInfo()
	{
		if (m_cacheInfo.itemId != 0)
		{
			AzurWorld.ItemMgr.getItemConfig(m_cacheInfo.itemType, m_cacheInfo.itemId);
			int itemNum = AzurWorld.ItemMgr.GetItemNum(m_cacheInfo.itemType, m_cacheInfo.itemId);
			int itemNum2 = m_cacheInfo.itemNum;
			string text = DataNumUtil.GetNumString(itemNum) ?? "";
			if (itemNum < itemNum2)
			{
				text = GameUtil.FillColor(text, "#ff7070");
			}
			string itemTxt = text + "/" + DataNumUtil.GetNumString(itemNum2);
			m_cellIconBag.SetGeneralContentWithCustomNumText(m_cacheInfo.itemType, m_cacheInfo.itemId, itemTxt);
		}
	}
}
