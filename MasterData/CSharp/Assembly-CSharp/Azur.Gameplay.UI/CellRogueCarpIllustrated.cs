using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellRogueCarpIllustrated : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string GO_SELECTED = "go_selected";

	private const string TXT_NAME = "txt_name";

	private const string BTN_HIT = "btn_hit";

	private const string GO_NAME = "go_name";

	private LImageBinderWrap<string> m_imgIcon;

	private GameObjectBinderWrapBool m_goSelected;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LButtonBinderWrap<UnityAction> m_btnHit;

	private GameObjectBinderWrapBool m_goName;

	private const string TSF_TIPS_POS = "tsf_tipsPos";

	private RectTransform m_tsfTipsPos;

	private CellRogueCarpIllustratedOptions m_params;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tsfTipsPos = bind.GetComponent<RectTransform>("tsf_tipsPos");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_goSelected = new GameObjectBinderWrapBool("go_selected", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_btnHit = new LButtonBinderWrap<UnityAction>("btn_hit", bind);
		m_goName = new GameObjectBinderWrapBool("go_name", bind);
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
		m_btnHit.Add = OnClickCell;
	}

	public void RefreshByData(CellRogueCarpIllustratedOptions param)
	{
		m_params = param;
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (m_params != null)
		{
			m_goName.Value = m_params.isShowName;
			if (m_params.isShowName)
			{
				m_txtName.Value = m_params.cfg.name.value;
			}
			m_imgIcon.Value = m_params.cfg.littleicon[0];
		}
	}

	public void RefreshSelected(int id)
	{
		m_goSelected.Value = m_params.cfg.id == id;
	}

	private void OnClickCell()
	{
		if (m_params.m_action != null)
		{
			m_params.m_action(m_params.cfg, m_tsfTipsPos.position);
		}
	}
}
