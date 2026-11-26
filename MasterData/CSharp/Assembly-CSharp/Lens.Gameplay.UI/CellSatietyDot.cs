using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellSatietyDot : UIModule
{
	private const string ACTIVE_WHITE = "active_white";

	private const string ACTIVE_BLACK = "active_black";

	private GameObjectBinderWrapBool m_activeWhite;

	private GameObjectBinderWrapBool m_activeBlack;

	private CellSatietyDotParams m_data;

	private int m_itemIndex => m_data?.itemIndex ?? 0;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeWhite = new GameObjectBinderWrapBool("active_white", bind);
		m_activeBlack = new GameObjectBinderWrapBool("active_black", bind);
	}

	public override void Created()
	{
	}

	public void SetDataContent(CellSatietyDotParams data)
	{
		if (data != null)
		{
			m_data = data;
			RefreshIsWhiteDot(m_data.isWhite);
		}
	}

	public void RefreshIsWhiteDot(bool isWhite)
	{
		m_activeWhite.Value = isWhite;
		m_activeBlack.Value = !isWhite;
	}

	public int GetItemIndex()
	{
		return m_itemIndex;
	}
}
