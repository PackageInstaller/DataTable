using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleGuideClickTipsBox : UIModule
{
	protected const string STAR_NODE = "starNode";

	protected const string STAR_ACNCHORED_POS = "starAcnchoredPos";

	protected const string TAB_DIRECTION = "tab_direction";

	protected const string LEFT_HEAD = "leftHead";

	protected const string RIGHT_HEAD = "rightHead";

	protected const string ARROW_ICON_ACTIVE = "arrowIconActive";

	protected const string DOT_ICON_ACTIVE = "dotIconActive";

	protected const string PROGRESS_LEFT = "progress_left";

	protected const string PROGRESS_RIGHT = "progress_right";

	protected const string PROGRESS_UP = "progress_up";

	protected const string PROGRESS_DOWN = "progress_down";

	protected const string PROGRESS_HEAD_LEFT = "progress_head_left";

	protected const string PROGRESS_HEAD_RIGHT = "progress_head_right";

	protected const string PROGRESS_NODE_ACTIVE_LEFT = "progressNodeActive_left";

	protected const string PROGRESS_NODE_ACTIVE_RIGHT = "progressNodeActive_right";

	protected const string PROGRESS_NODE_ACTIVE_UP = "progressNodeActive_up";

	protected const string PROGRESS_NODE_ACTIVE_DOWN = "progressNodeActive_down";

	protected const string PROGRESS_NODE_ACTIVE_HEAD_LEFT = "progressNodeActive_head_left";

	protected const string PROGRESS_NODE_ACTIVE_HEAD_RIGHT = "progressNodeActive_head_right";

	protected GameObjectBinderWrapBool m_starNode;

	protected RectTransformBinderWrapVector2 m_starAcnchoredPos;

	protected LTabGroupBinderWrapInt m_tabDirection;

	protected LImageBinderWrap<string> m_leftHead;

	protected LImageBinderWrap<string> m_rightHead;

	protected GameObjectBinderWrapBool m_arrowIconActive;

	protected GameObjectBinderWrapBool m_dotIconActive;

	protected LSliderBinderWrapFloat m_progressLeft;

	protected LSliderBinderWrapFloat m_progressRight;

	protected LSliderBinderWrapFloat m_progressUp;

	protected LSliderBinderWrapFloat m_progressDown;

	protected LSliderBinderWrapFloat m_progressHeadLeft;

	protected LSliderBinderWrapFloat m_progressHeadRight;

	protected GameObjectBinderWrapBool m_progressNodeActiveLeft;

	protected GameObjectBinderWrapBool m_progressNodeActiveRight;

	protected GameObjectBinderWrapBool m_progressNodeActiveUp;

	protected GameObjectBinderWrapBool m_progressNodeActiveDown;

	protected GameObjectBinderWrapBool m_progressNodeActiveHeadLeft;

	protected GameObjectBinderWrapBool m_progressNodeActiveHeadRight;

	protected const string SHORTCUT_RICH_TEXT = "shortcutRichText";

	protected LShortcutRichText m_shortcutRichText;

	private TableComponent<CellShortcutKey> m_keyTable;

	public override void BindComponent()
	{
		base.BindComponent();
		m_shortcutRichText = bind.GetComponent<LShortcutRichText>("shortcutRichText");
		m_starNode = new GameObjectBinderWrapBool("starNode", bind);
		m_starAcnchoredPos = new RectTransformBinderWrapVector2("starAcnchoredPos", bind);
		m_tabDirection = new LTabGroupBinderWrapInt("tab_direction", bind);
		m_leftHead = new LImageBinderWrap<string>("leftHead", bind);
		m_rightHead = new LImageBinderWrap<string>("rightHead", bind);
		m_arrowIconActive = new GameObjectBinderWrapBool("arrowIconActive", bind);
		m_dotIconActive = new GameObjectBinderWrapBool("dotIconActive", bind);
		m_progressLeft = new LSliderBinderWrapFloat("progress_left", bind);
		m_progressRight = new LSliderBinderWrapFloat("progress_right", bind);
		m_progressUp = new LSliderBinderWrapFloat("progress_up", bind);
		m_progressDown = new LSliderBinderWrapFloat("progress_down", bind);
		m_progressHeadLeft = new LSliderBinderWrapFloat("progress_head_left", bind);
		m_progressHeadRight = new LSliderBinderWrapFloat("progress_head_right", bind);
		m_progressNodeActiveLeft = new GameObjectBinderWrapBool("progressNodeActive_left", bind);
		m_progressNodeActiveRight = new GameObjectBinderWrapBool("progressNodeActive_right", bind);
		m_progressNodeActiveUp = new GameObjectBinderWrapBool("progressNodeActive_up", bind);
		m_progressNodeActiveDown = new GameObjectBinderWrapBool("progressNodeActive_down", bind);
		m_progressNodeActiveHeadLeft = new GameObjectBinderWrapBool("progressNodeActive_head_left", bind);
		m_progressNodeActiveHeadRight = new GameObjectBinderWrapBool("progressNodeActive_head_right", bind);
	}

	public override void Created()
	{
		m_keyTable = AddComponent<TableComponent<CellShortcutKey>>();
		m_shortcutRichText?.SetKeyModuleTable(m_keyTable);
	}

	public override void OnClose()
	{
		m_shortcutRichText?.SetText(null);
		base.OnClose();
	}

	public void SetTipText(string text)
	{
		m_shortcutRichText?.SetText(text ?? string.Empty);
	}

	public void SetStarNodeActive(bool active)
	{
		m_starNode.Value = active;
	}

	public void SetStarAnchoredPos(Vector2 pos)
	{
		m_starAcnchoredPos.Value = pos;
	}

	public void SetTabDirection(int direction)
	{
		m_tabDirection.Value = direction;
	}

	public void SetHeadIcon(string icon)
	{
		m_leftHead.Value = icon;
		m_rightHead.Value = icon;
	}

	public void SetArrowIconActive(bool active)
	{
		m_arrowIconActive.Value = active;
	}

	public void SetDotIconActive(bool active)
	{
		m_dotIconActive.Value = active;
	}

	public void SetProgressActive(bool active)
	{
		m_progressNodeActiveLeft.Value = active;
		m_progressNodeActiveRight.Value = active;
		m_progressNodeActiveUp.Value = active;
		m_progressNodeActiveDown.Value = active;
		m_progressNodeActiveHeadLeft.Value = active;
		m_progressNodeActiveHeadRight.Value = active;
	}

	public void SetProgressValue(float value)
	{
		m_progressLeft.Value = value;
		m_progressRight.Value = value;
		m_progressUp.Value = value;
		m_progressDown.Value = value;
		m_progressHeadLeft.Value = value;
		m_progressHeadRight.Value = value;
	}
}
