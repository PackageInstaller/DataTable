using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cell_section_bigTrans : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string ICON = "icon";

	protected const string GO_UNLOCK = "go_unlock";

	protected const string GO_LOCK = "go_lock";

	protected const string GO_LOCKBG = "go_lockbg";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_icon;

	protected GameObjectBinderWrapBool m_goUnlock;

	protected GameObjectBinderWrapBool m_goLock;

	protected GameObjectBinderWrapBool m_goLockbg;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_icon = new GameObjectBinderWrapBool("icon", bind);
		m_goUnlock = new GameObjectBinderWrapBool("go_unlock", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_goLockbg = new GameObjectBinderWrapBool("go_lockbg", bind);
	}

	public override void Created()
	{
	}

	public void SetDataContent(MapExplorationTransferItemData data, int index = -1)
	{
		if (data == null)
		{
			data = new MapExplorationTransferItemData();
		}
		bool unlocked = data.Unlocked;
		m_txtName.Value = data.Name ?? string.Empty;
		m_icon.Value = unlocked;
		m_goUnlock.Value = unlocked;
		m_goLockbg.Value = !unlocked;
		m_goLock.Value = !unlocked;
	}
}
