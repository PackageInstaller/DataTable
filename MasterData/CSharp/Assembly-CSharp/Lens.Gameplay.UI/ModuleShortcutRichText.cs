using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class ModuleShortcutRichText : UIModule
{
	protected const string SHORTCUT_RICH_TEXT = "shortcutRichText";

	protected LShortcutRichText m_shortcutRichText;

	private TableComponent<CellShortcutKey> m_keyModuleTable;

	public override void BindComponent()
	{
		base.BindComponent();
		m_shortcutRichText = bind.GetComponent<LShortcutRichText>("shortcutRichText");
	}

	public override void Created()
	{
		m_keyModuleTable = AddComponent<TableComponent<CellShortcutKey>>();
		m_shortcutRichText?.SetKeyModuleTable(m_keyModuleTable);
	}

	public void SetText(string raw)
	{
		m_shortcutRichText?.SetText(raw);
	}

	public override void OnClose()
	{
		m_shortcutRichText?.SetText(null);
		base.OnClose();
	}
}
