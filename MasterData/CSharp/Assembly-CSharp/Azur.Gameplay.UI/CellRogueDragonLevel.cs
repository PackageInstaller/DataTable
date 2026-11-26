using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellRogueDragonLevel : UIModule
{
	private const string GO_SELECTED = "go_selected";

	private const string IMG_ICON = "img_icon";

	private const string IMG_LEVEL = "img_level";

	private const string BTN_HIT = "btn_hit";

	private GameObjectBinderWrapBool m_goSelected;

	private LImageBinderWrap<string> m_imgIcon;

	private LImageBinderWrap<string> m_imgLevel;

	private LButtonBinderWrap<UnityAction> m_btnHit;

	private const string UI_GRAY = "uiGray";

	private UIDarkenSafeHelper m_uiGray;

	private CellRogueDragonLevelOptions m_params;

	private const string ROMA_IMG_MODEL = "UI/Atlas/Page/ActivityKiboBattle/tex_game_events_kiboduel_word_level_0{0}.png";

	public override void BindComponent()
	{
		base.BindComponent();
		m_uiGray = bind.GetComponent<UIDarkenSafeHelper>("uiGray");
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgLevel = new LImageBinderWrap<string>("img_level", bind);
		m_btnHit = new LButtonBinderWrap<UnityAction>("btn_hit", bind);
	}

	public override void Created()
	{
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public void RefreshByData(CellRogueDragonLevelOptions param)
	{
		m_params = param;
		RefreshUI();
	}

	private void RefreshUI()
	{
		m_imgIcon.Value = m_params.icon;
		m_imgLevel.Value = $"UI/Atlas/Page/ActivityKiboBattle/tex_game_events_kiboduel_word_level_0{m_params.level + 1}.png";
		if (m_params.unlocked)
		{
			m_uiGray.ResetColors();
		}
		else
		{
			m_uiGray.SetGray();
		}
	}

	public void RefreshSelected(int crtSelectedLevel)
	{
		m_goSelected.Value = crtSelectedLevel == m_params.level;
	}

	private void InitUIEvents()
	{
		m_btnHit.Add = OnClickCell;
	}

	private void OnClickCell()
	{
		if (!m_params.unlocked)
		{
			string value = TDWordsTable.GetValue("tips_rogue_dragon_notget_step");
			if (!string.IsNullOrEmpty(value))
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(value);
			}
		}
		else if (m_params.clickCallback != null)
		{
			m_params.clickCallback(m_params.level);
		}
	}
}
