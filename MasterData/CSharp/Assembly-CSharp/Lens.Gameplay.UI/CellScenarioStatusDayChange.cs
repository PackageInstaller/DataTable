using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellScenarioStatusDayChange : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
	}

	public override void Created()
	{
	}

	public void Init(int id)
	{
		TDGameEventsCulStatus data = TDBaseTable<TDGameEventsCulStatusTable, TDGameEventsCulStatus, int>.GetData(id);
		if (data != null)
		{
			m_txtName.Value = data.statusName.value;
		}
	}
}
