using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellScenarioEndlessTrialSaveIndex : UIModule
{
	protected const string TAB_ID = "tab_id";

	protected const string GO_NO_SELECT = "go_noSelect";

	protected const string GO_SELECT = "go_select";

	protected LTabItemBinderWrapInt m_tabId;

	protected GameObjectBinderWrapBool m_goNoSelect;

	protected GameObjectBinderWrapBool m_goSelect;

	private int _saveId;

	public int GetId => _saveId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabId = new LTabItemBinderWrapInt("tab_id", bind);
		m_goNoSelect = new GameObjectBinderWrapBool("go_noSelect", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
	}

	public override void Created()
	{
	}

	public void SetData(int saveId)
	{
		_saveId = saveId;
		m_tabId.Value = saveId;
	}

	public void RefreshShow(bool select)
	{
		m_goNoSelect.Value = !select;
		m_goSelect.Value = select;
	}
}
