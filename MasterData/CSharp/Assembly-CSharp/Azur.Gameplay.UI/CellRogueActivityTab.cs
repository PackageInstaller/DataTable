using System;
using Azur.Gameplay.Rogue;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellRogueActivityTab : UIModule
{
	private const string GO_PASSED = "go_passed";

	private const string GO_LOCK = "go_lock";

	private const string GO_UNSELECTED = "go_unselected";

	private const string TXT_UNSELECTED = "txt_unselected";

	private const string GO_SELECTED = "go_selected";

	private const string TXT_SELECTED = "txt_selected";

	private const string HIT = "hit";

	private const string GO_DOT = "go_dot";

	private const string COLOR_SELECT = "color_select";

	private const string COLOR_SELECT_NUM = "color_select_num";

	private const string COLOR_SELECT_TXT = "color_select_txt";

	private GameObjectBinderWrapBool m_goPassed;

	private GameObjectBinderWrapBool m_goLock;

	private GameObjectBinderWrapBool m_goUnselected;

	private LTextMeshProUGUIBinderWrap<string> m_txtUnselected;

	private GameObjectBinderWrapBool m_goSelected;

	private LTextMeshProUGUIBinderWrap<string> m_txtSelected;

	private LButtonBinderWrap<UnityAction> m_hit;

	private GameObjectBinderWrapBool m_goDot;

	private LImageBinderWrapColor m_colorSelect;

	private LTextMeshProUGUIBinderWrapColor m_colorSelectNum;

	private LTextMeshProUGUIBinderWrapColor m_colorSelectTxt;

	private RogueChallengeTurnData m_data;

	private Action<RogueChallengeTurnData> m_onClickTab;

	private Color m_selectIconColor = new Color(0.76f, 0.57f, 0.38f, 1f);

	private Color m_selectTxtColor = new Color(1f, 0.97f, 0.905f, 0.5f);

	private Color m_selectNumColor = new Color(0.95f, 0.8f, 0.63f, 1f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_goPassed = new GameObjectBinderWrapBool("go_passed", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_goUnselected = new GameObjectBinderWrapBool("go_unselected", bind);
		m_txtUnselected = new LTextMeshProUGUIBinderWrap<string>("txt_unselected", bind);
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
		m_txtSelected = new LTextMeshProUGUIBinderWrap<string>("txt_selected", bind);
		m_hit = new LButtonBinderWrap<UnityAction>("hit", bind);
		m_goDot = new GameObjectBinderWrapBool("go_dot", bind);
		m_colorSelect = new LImageBinderWrapColor("color_select", bind);
		m_colorSelectNum = new LTextMeshProUGUIBinderWrapColor("color_select_num", bind);
		m_colorSelectTxt = new LTextMeshProUGUIBinderWrapColor("color_select_txt", bind);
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

	private void InitUIEvents()
	{
		m_hit.Add = OnClickTab;
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (options is CellRogueActivityTabOptions cellRogueActivityTabOptions)
		{
			m_data = cellRogueActivityTabOptions.data;
			m_onClickTab = cellRogueActivityTabOptions.onClickTab;
		}
	}

	public void RefreshUI()
	{
		m_goPassed.Value = m_data.passed;
		m_goLock.Value = !m_data.unlocked;
		string value = DataConst.Number2Roma.get_Item(m_data.cfg.difficulty);
		m_txtSelected.Value = value;
		m_txtUnselected.Value = value;
	}

	public void RefreshSelected(RogueChallengeTurnData data)
	{
		if (data != null)
		{
			m_goSelected.Value = m_data?.cfg.id == data?.cfg.id;
			m_goUnselected.Value = m_data?.cfg.id != data?.cfg.id;
		}
	}

	public void SetSavePoint(RogueChallengeTurnData data)
	{
		if (data != null && m_data?.cfg.id == data?.cfg.id)
		{
			m_colorSelect.Value = m_selectIconColor;
			m_colorSelectNum.Value = m_selectNumColor;
			m_colorSelectTxt.Value = m_selectTxtColor;
		}
	}

	private void OnClickTab()
	{
		m_onClickTab?.Invoke(m_data);
	}

	public void SetDotsShow(bool isShow)
	{
		m_goDot.Value = isShow;
	}
}
