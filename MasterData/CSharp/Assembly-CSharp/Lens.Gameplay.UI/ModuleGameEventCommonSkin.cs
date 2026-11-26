using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleGameEventCommonSkin : UIModule
{
	protected const string COLOR_TIME = "color_time";

	protected const string COLOR_DESC = "color_desc";

	protected const string COLOR_RWARD_SHOW = "color_rward_show";

	protected const string COLOR_JUMP = "color_jump";

	protected const string COLOR_TOP_BTN = "color_top_btn";

	protected const string COLOR_PTSHOP_BTN = "color_ptshop_btn";

	protected const string COLOR_TASK_BTN = "color_task_btn";

	protected const string TXT_TOP_BTN = "txt_top_btn";

	protected const string IMG_TOP_BTN = "img_top_btn";

	protected const string IMG_TOP_BTN_BG = "img_top_btn_bg";

	protected const string TXT_TASK_BTN = "txt_task_btn";

	protected const string IMG_TASK_BTN = "img_task_btn";

	protected const string IMG_TASK_BTN_BG = "img_task_btn_bg";

	protected const string TXT_PTSHOP_BTN = "txt_ptshop_btn";

	protected const string IMG_PTSHOP_BTN = "img_ptshop_btn";

	protected const string IMG_PTHSOP_BTN_BG = "img_pthsop_btn_bg";

	protected const string IMG_REWARD_TITLE = "img_reward_title";

	protected const string TXT_REWARD_TITLE = "txt_reward_title";

	protected const string IMG_GO_BTN_BG = "img_go_btn_bg";

	protected LTextMeshProUGUIBinderWrapColor m_colorTime;

	protected LTextMeshProUGUIBinderWrapColor m_colorDesc;

	protected LTextMeshProUGUIBinderWrapColor m_colorRwardShow;

	protected LTextMeshProUGUIBinderWrapColor m_colorJump;

	protected LTextMeshProUGUIBinderWrapColor m_colorPtshopBtn;

	protected LTextMeshProUGUIBinderWrapColor m_colorTaskBtn;

	protected LTextMeshProUGUIBinderWrapColor m_colorTopBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTopBtn;

	protected LImageBinderWrap<string> m_imgTopBtn;

	protected LImageBinderWrap<string> m_imgTopBtnBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTaskBtn;

	protected LImageBinderWrap<string> m_imgTaskBtn;

	protected LImageBinderWrap<string> m_imgTaskBtnBg;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPtshopBtn;

	protected LImageBinderWrap<string> m_imgPtshopBtn;

	protected LImageBinderWrap<string> m_imgPthsopBtnBg;

	protected LImageBinderWrap<string> m_imgRewardTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRewardTitle;

	protected LImageBinderWrap<string> m_imgGoBtnBg;

	public override void BindComponent()
	{
		base.BindComponent();
		m_colorTime = new LTextMeshProUGUIBinderWrapColor("color_time", bind);
		m_colorDesc = new LTextMeshProUGUIBinderWrapColor("color_desc", bind);
		m_colorRwardShow = new LTextMeshProUGUIBinderWrapColor("color_rward_show", bind);
		m_colorJump = new LTextMeshProUGUIBinderWrapColor("color_jump", bind);
		m_colorPtshopBtn = new LTextMeshProUGUIBinderWrapColor("color_ptshop_btn", bind);
		m_colorTaskBtn = new LTextMeshProUGUIBinderWrapColor("color_task_btn", bind);
		m_colorTopBtn = new LTextMeshProUGUIBinderWrapColor("color_top_btn", bind);
		m_txtTopBtn = new LTextMeshProUGUIBinderWrap<string>("txt_top_btn", bind);
		m_imgTopBtn = new LImageBinderWrap<string>("img_top_btn", bind);
		m_imgTopBtnBg = new LImageBinderWrap<string>("img_top_btn_bg", bind);
		m_txtTaskBtn = new LTextMeshProUGUIBinderWrap<string>("txt_task_btn", bind);
		m_imgTaskBtn = new LImageBinderWrap<string>("img_task_btn", bind);
		m_imgTaskBtnBg = new LImageBinderWrap<string>("img_task_btn_bg", bind);
		m_txtPtshopBtn = new LTextMeshProUGUIBinderWrap<string>("txt_ptshop_btn", bind);
		m_imgPtshopBtn = new LImageBinderWrap<string>("img_ptshop_btn", bind);
		m_imgPthsopBtnBg = new LImageBinderWrap<string>("img_pthsop_btn_bg", bind);
		m_imgRewardTitle = new LImageBinderWrap<string>("img_reward_title", bind);
		m_txtRewardTitle = new LTextMeshProUGUIBinderWrap<string>("txt_reward_title", bind);
		m_imgGoBtnBg = new LImageBinderWrap<string>("img_go_btn_bg", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void OnUpdateSkin(int actId)
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(actId);
		if (data.rewardShowIcon.Length != 0)
		{
			m_imgRewardTitle.Value = data.rewardShowIcon[0];
		}
		if (!string.IsNullOrEmpty(data.rewardShowTips.value))
		{
			m_txtRewardTitle.Value = data.rewardShowTips.value;
		}
		if (data.buttonIcon.Length != 0)
		{
			m_imgGoBtnBg.Value = data.buttonIcon[0];
		}
		if (data.paramIcon.Length != 0)
		{
			m_imgTopBtn.Value = data.paramIcon[0];
		}
		if (!string.IsNullOrEmpty(data.paramName.value))
		{
			m_txtTopBtn.Value = data.paramName.value;
		}
		if (data.ptShopIcon.Length != 0)
		{
			m_imgPtshopBtn.Value = data.ptShopIcon[0];
		}
		if (!string.IsNullOrEmpty(data.ptShopName.value))
		{
			m_txtPtshopBtn.Value = data.ptShopName.value;
		}
		if (data.taskIcon.Length != 0)
		{
			m_imgTaskBtn.Value = data.taskIcon[0];
		}
		if (!string.IsNullOrEmpty(data.taskName.value))
		{
			m_txtTaskBtn.Value = data.taskName.value;
		}
		if (!string.IsNullOrEmpty(data.timeRGB))
		{
			ColorUtility.TryParseHtmlString(data.timeRGB, out var color);
			m_colorTime.Value = color;
		}
		if (!string.IsNullOrEmpty(data.decRGB))
		{
			ColorUtility.TryParseHtmlString(data.decRGB, out var color2);
			m_colorDesc.Value = color2;
		}
		if (!string.IsNullOrEmpty(data.rewardShowRGB))
		{
			ColorUtility.TryParseHtmlString(data.rewardShowRGB, out var color3);
			m_colorRwardShow.Value = color3;
		}
		if (!string.IsNullOrEmpty(data.jumpRGB))
		{
			ColorUtility.TryParseHtmlString(data.jumpRGB, out var color4);
			m_colorJump.Value = color4;
		}
		if (!string.IsNullOrEmpty(data.ptTaskRGB))
		{
			ColorUtility.TryParseHtmlString(data.ptTaskRGB, out var color5);
			m_colorPtshopBtn.Value = color5;
			m_colorTaskBtn.Value = color5;
			m_colorTopBtn.Value = color5;
		}
	}
}
