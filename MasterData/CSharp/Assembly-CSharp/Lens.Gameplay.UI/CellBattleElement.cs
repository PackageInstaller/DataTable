using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellBattleElement : UIModule
{
	private const string ICON = "icon";

	private LImageBinderWrap<string> m_icon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_icon = new LImageBinderWrap<string>("icon", bind);
	}

	public override void Created()
	{
	}

	public void SetElement(int elementId)
	{
		TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(elementId);
		if (!(data == null))
		{
			m_icon.Value = data.petElem[0];
		}
	}
}
