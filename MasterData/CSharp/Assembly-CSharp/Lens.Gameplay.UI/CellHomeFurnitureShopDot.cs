using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellHomeFurnitureShopDot : UIModule
{
	protected const string ACTIVE_SELECT = "activeSelect";

	protected const string ACTIVE_UN_SELECT = "activeUnSelect";

	protected const string ACTIVE_LINE = "active_line";

	protected GameObjectBinderWrapBool m_activeSelect;

	protected GameObjectBinderWrapBool m_activeUnSelect;

	protected GameObjectBinderWrapBool m_activeLine;

	private int m_index;

	private bool m_isSelected;

	public int Index => m_index;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSelect = new GameObjectBinderWrapBool("activeSelect", bind);
		m_activeUnSelect = new GameObjectBinderWrapBool("activeUnSelect", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
	}

	public override void Created()
	{
	}

	public void SetCellData(int index, bool isSelected, bool isLastIndex = false)
	{
		m_index = index;
		SetSelected(isSelected);
		m_activeLine.Value = false;
	}

	public void SetSelected(bool isSelected)
	{
		m_isSelected = isSelected;
		RefreshSelected();
	}

	private void RefreshSelected()
	{
		if (bind != null)
		{
			m_activeSelect.Value = m_isSelected;
			m_activeUnSelect.Value = !m_isSelected;
		}
	}
}
