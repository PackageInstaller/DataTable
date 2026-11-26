using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellRankRewardIconBag : UIModule
{
	protected const string ACTIVE_LOCK = "active_lock";

	protected GameObjectBinderWrapBool m_activeLock;

	protected const string CELL_ICON_BAG = "CELL_ICON_BAG";

	protected RectTransform m_cellIconBag;

	public TableComponent<CellIconBag> m_CellIconBag;

	public CellIconBag cellIconBag;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellIconBag = bind.GetComponent<RectTransform>("CELL_ICON_BAG");
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
	}

	public override void Created()
	{
		m_CellIconBag = AddComponent<TableComponent<CellIconBag>>();
		cellIconBag = m_CellIconBag.Spawn(m_cellIconBag.gameObject, 0);
	}

	public void RefreshLockState(bool isLock)
	{
		m_activeLock.Value = isLock;
	}
}
