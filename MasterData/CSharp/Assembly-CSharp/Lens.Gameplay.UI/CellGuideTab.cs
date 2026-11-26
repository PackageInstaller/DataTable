using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellGuideTab : UIModule
{
	protected const string SELECT = "select";

	protected const string BTN_ON_CLICK = "btn_onClick";

	protected const string COLOR_ICON = "color_icon";

	protected const string UN_SELECT = "un_select";

	protected const string TXT_UN_SELECT_TAB_NAME = "txt_unSelectTabName";

	protected const string TXT_SELECT_TAB_NAME = "txt_selectTabName";

	protected const string COLOR_GREY_FG = "color_greyFg";

	protected const string IMG_ICON = "img_icon";

	protected const string COLOR_UNSELECT_TAB_NAME = "color_unselectTabName";

	protected const string COLOR_SELECT_TAB_NAME = "color_selectTabName";

	protected const string IMG_UNSELECT_ICON = "img_unselectIcon";

	protected GameObjectBinderWrapBool m_select;

	protected LButtonBinderWrap<UnityAction> m_btnOnClick;

	protected LImageBinderWrapColor m_colorIcon;

	protected GameObjectBinderWrapBool m_unSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnSelectTabName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectTabName;

	protected LImageBinderWrapColor m_colorGreyFg;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrapColor m_colorUnselectTabName;

	protected LTextMeshProUGUIBinderWrapColor m_colorSelectTabName;

	protected LImageBinderWrap<string> m_imgUnselectIcon;

	private CellGuideTabParam m_param;

	private UnityAction<CellGuideTabParam> m_onSelectTabClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_select = new GameObjectBinderWrapBool("select", bind);
		m_btnOnClick = new LButtonBinderWrap<UnityAction>("btn_onClick", bind);
		m_colorIcon = new LImageBinderWrapColor("color_icon", bind);
		m_unSelect = new GameObjectBinderWrapBool("un_select", bind);
		m_txtUnSelectTabName = new LTextMeshProUGUIBinderWrap<string>("txt_unSelectTabName", bind);
		m_txtSelectTabName = new LTextMeshProUGUIBinderWrap<string>("txt_selectTabName", bind);
		m_colorGreyFg = new LImageBinderWrapColor("color_greyFg", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_colorUnselectTabName = new LTextMeshProUGUIBinderWrapColor("color_unselectTabName", bind);
		m_colorSelectTabName = new LTextMeshProUGUIBinderWrapColor("color_selectTabName", bind);
		m_imgUnselectIcon = new LImageBinderWrap<string>("img_unselectIcon", bind);
	}

	public override void Created()
	{
		m_btnOnClick.Add = OnSelectClick;
	}

	public override void OnClose()
	{
		m_btnOnClick.Remove = OnSelectClick;
		base.OnClose();
	}

	public void OnRefresh(CellGuideTabParam param, int index, int selectId, UnityAction<CellGuideTabParam> onSelectTabClick)
	{
		m_param = param;
		m_param.index = index;
		SetTabName(param.category.name.value);
		m_imgIcon.Value = param.category.icon[0];
		m_imgUnselectIcon.Value = param.category.icon[0];
		SetClickCallback(onSelectTabClick);
		SetSelectVisual(selectId == m_param.id);
		if (index % 2 == 0)
		{
			ColorUtility.TryParseHtmlString("#D9C8BC", out var color);
			m_colorGreyFg.Value = color;
		}
		else
		{
			ColorUtility.TryParseHtmlString("#E9DECF", out var color2);
			m_colorGreyFg.Value = color2;
		}
	}

	public void SetSelectVisual(bool isSelect)
	{
		m_select.Value = isSelect;
		m_unSelect.Value = !isSelect;
		if (isSelect)
		{
			m_colorIcon.Value = Color.white;
			m_colorUnselectTabName.Value = Color.white;
			m_colorSelectTabName.Value = Color.white;
		}
		else
		{
			ColorUtility.TryParseHtmlString("#705f4f", out var color);
			ColorUtility.TryParseHtmlString("#7f7164", out var color2);
			m_colorIcon.Value = color;
			m_colorUnselectTabName.Value = color2;
			m_colorSelectTabName.Value = color2;
		}
	}

	public void SetSelectStatus(bool isSelect)
	{
		SetSelectVisual(isSelect);
		if (isSelect)
		{
			m_onSelectTabClick?.Invoke(m_param);
		}
	}

	private void OnSelectClick()
	{
		SetSelectStatus(isSelect: true);
	}

	private void SetClickCallback(UnityAction<CellGuideTabParam> onSelectTabClick)
	{
		m_onSelectTabClick = onSelectTabClick;
	}

	private void SetTabName(string tabName)
	{
		m_txtSelectTabName.Value = tabName;
		m_txtUnSelectTabName.Value = tabName;
	}
}
