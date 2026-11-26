using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class cell_section_littleTrans : UIModule
{
	protected const string ICON = "icon";

	protected const string TXT_INDEX = "txt_index";

	protected const string GO_LOCK = "go_lock";

	protected const string M_GO_CONTENT = "m_goContent";

	protected const string GO_EMPTY = "go_empty";

	protected const string GO_LINE = "go_line";

	protected const string GO_LOCKBG = "go_lockbg";

	protected const string GO_UNLOCKBG = "go_unlockbg";

	protected const string TXT_UNLOCK_INDEX = "txt_unlock_index";

	protected GameObjectBinderWrapBool m_icon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtIndex;

	protected GameObjectBinderWrapBool m_goLock;

	protected GameObjectBinderWrapBool m_mGoContent;

	protected GameObjectBinderWrapBool m_goEmpty;

	protected GameObjectBinderWrapBool m_goLine;

	protected GameObjectBinderWrapBool m_goLockbg;

	protected GameObjectBinderWrapBool m_goUnlockbg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnlockIndex;

	private static readonly string[] IndexTexts = new string[6] { "Ⅰ", "Ⅱ", "Ⅲ", "Ⅳ", "Ⅴ", "Ⅵ" };

	public override void BindComponent()
	{
		base.BindComponent();
		m_icon = new GameObjectBinderWrapBool("icon", bind);
		m_txtIndex = new LTextMeshProUGUIBinderWrap<string>("txt_index", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_mGoContent = new GameObjectBinderWrapBool("m_goContent", bind);
		m_goEmpty = new GameObjectBinderWrapBool("go_empty", bind);
		m_goLine = new GameObjectBinderWrapBool("go_line", bind);
		m_goLockbg = new GameObjectBinderWrapBool("go_lockbg", bind);
		m_goUnlockbg = new GameObjectBinderWrapBool("go_unlockbg", bind);
		m_txtUnlockIndex = new LTextMeshProUGUIBinderWrap<string>("txt_unlock_index", bind);
	}

	public override void Created()
	{
	}

	public void SetDataContent(MapExplorationTransferItemData data, int index = -1)
	{
		m_mGoContent.Value = true;
		m_goEmpty.Value = false;
		if (data == null)
		{
			data = new MapExplorationTransferItemData();
		}
		bool unlocked = data.Unlocked;
		m_icon.Value = unlocked;
		m_goLock.Value = !unlocked;
		m_goLockbg.Value = !unlocked;
		m_goUnlockbg.Value = unlocked;
		m_txtIndex.Value = GetIndexText(data.Index);
		m_txtUnlockIndex.Value = GetIndexText(data.Index);
	}

	public void SetEmptyPlaceholder()
	{
		m_mGoContent.Value = false;
		m_goEmpty.Value = true;
		m_goLockbg.Value = false;
		m_goUnlockbg.Value = false;
		m_txtIndex.Value = string.Empty;
		m_txtUnlockIndex.Value = string.Empty;
	}

	private static string GetIndexText(int index)
	{
		if (index <= 0)
		{
			return string.Empty;
		}
		int num = index - 1;
		if (num >= IndexTexts.Length)
		{
			return index.ToString();
		}
		return IndexTexts[num];
	}

	public void HideLine()
	{
		m_goLine.Value = false;
	}
}
