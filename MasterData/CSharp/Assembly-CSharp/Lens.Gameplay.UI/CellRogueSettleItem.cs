using Azur.Gameplay.Rogue;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellRogueSettleItem : UIModule
{
	private const string CELL_CARP_ITEM = "cellCarpItem";

	private const string CELL_ROGUE_DRAGON_SMALL = "cellRogueDragonSmall";

	private UIBinding m_cellCarpItem;

	private UIBinding m_cellRogueDragonSmall;

	private PageRogueInsideCheckDragon.CellRogueUniversalCarpItem m_cellCarp;

	private CellRogueCommonTxtImg m_cellDragon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellCarpItem = bind.GetComponent<UIBinding>("cellCarpItem");
		m_cellRogueDragonSmall = bind.GetComponent<UIBinding>("cellRogueDragonSmall");
	}

	public override void Created()
	{
		m_cellCarp = AddModule<PageRogueInsideCheckDragon.CellRogueUniversalCarpItem, GameObject>(this, m_cellCarpItem.gameObject);
		m_cellDragon = AddModule<CellRogueCommonTxtImg, GameObject>(this, m_cellRogueDragonSmall.gameObject);
	}

	public void RefreshModule(int id, ERogueItemType type)
	{
		if (type == ERogueItemType.CarpItem)
		{
			m_cellCarp?.SetActive(isActive: true);
			m_cellDragon?.SetActive(isActive: false);
			m_cellCarp?.SetCarpId(id);
		}
		else
		{
			m_cellCarp?.SetActive(isActive: false);
			m_cellDragon?.SetActive(isActive: true);
			m_cellDragon?.SetDragonId(id);
		}
	}
}
