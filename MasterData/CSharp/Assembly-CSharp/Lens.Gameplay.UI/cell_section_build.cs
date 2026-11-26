using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cell_section_build : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string TXT_DESC = "txt_desc";

	protected const string GO_FINISH = "go_finish";

	protected const string GO_UNLOCK = "go_unlock";

	protected const string GO_UNLOCK_NAME = "go_unlock_name";

	protected const string TXT_UNLOCK_NAME = "txt_unlock_name";

	protected const string TXT_LOCK_NAME = "txt_lock_name";

	protected const string GO_LOCK = "go_lock";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected GameObjectBinderWrapBool m_goFinish;

	protected GameObjectBinderWrapBool m_goUnlock;

	protected GameObjectBinderWrapBool m_goUnlockName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnlockName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLockName;

	protected GameObjectBinderWrapBool m_goLock;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_goFinish = new GameObjectBinderWrapBool("go_finish", bind);
		m_goUnlock = new GameObjectBinderWrapBool("go_unlock", bind);
		m_goUnlockName = new GameObjectBinderWrapBool("go_unlock_name", bind);
		m_txtUnlockName = new LTextMeshProUGUIBinderWrap<string>("txt_unlock_name", bind);
		m_txtLockName = new LTextMeshProUGUIBinderWrap<string>("txt_lock_name", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
	}

	public override void Created()
	{
	}

	public void SetDataContent(MapExplorationCommonItemData data, int index = -1)
	{
		if (data == null)
		{
			data = new MapExplorationCommonItemData();
		}
		m_imgIcon.Value = data.IconPath ?? string.Empty;
		m_txtDesc.Value = data.TipsText ?? string.Empty;
		m_txtUnlockName.Value = data.Name ?? string.Empty;
		m_txtLockName.Value = data.Name ?? string.Empty;
		m_goFinish.Value = data.Finished;
		m_goUnlock.Value = !data.Finished;
		m_goUnlockName.Value = data.Unlocked;
		m_goLock.Value = !data.Unlocked;
	}
}
