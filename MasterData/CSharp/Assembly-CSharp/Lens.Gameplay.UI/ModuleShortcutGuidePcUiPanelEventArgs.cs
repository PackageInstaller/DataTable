using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleShortcutGuidePcUiPanelEventArgs : BaseEventArgs
{
	public bool isLuaEvent;

	public LuaTable luaTable;

	public ShortcutGuidePcUIPanel m_shortcutGuidePcUiPanel;

	public override void OnReset()
	{
		base.OnReset();
		luaTable = null;
		m_shortcutGuidePcUiPanel = ShortcutGuidePcUIPanel.None;
	}
}
