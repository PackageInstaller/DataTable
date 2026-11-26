using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellNestCoopRewardIconBag : UIModule
{
	private const string CELL_ICON_BAG = "CELL_ICON_BAG";

	private RectTransform m_rectTransform;

	public TableComponent<CellIconBag> m_cellIconBag;

	public CellIconBag cellIconBag;

	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
		m_rectTransform = bind.GetComponent<RectTransform>("CELL_ICON_BAG");
		m_cellIconBag = AddComponent<TableComponent<CellIconBag>>();
		cellIconBag = m_cellIconBag.Spawn(m_rectTransform.gameObject, 0);
	}
}
