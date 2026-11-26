using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAccessorySubAtt : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_LEVEL = "txt_level";

	protected const string ACTIVE_SINGLE_BG = "active_singleBg";

	protected const string ACTIVE_DOUBLE_BG = "active_doubleBg";

	protected const string IMG_SINGLE_BG = "img_singleBg";

	protected const string IMG_DOUBLE_BG = "img_doubleBg";

	protected const string ACTIVE_SINGLE_MASK = "active_singleMask";

	protected const string ACTIVE_DOUBLE_MASK = "active_doubleMask";

	protected const string GO_LAYOUT = "go_layout";

	protected const string IMG_ICON = "img_Icon";

	protected const string BTN_ENTER = "btn_enter";

	protected const string BTN_LEAVE = "btn_leave";

	protected const string BTN_CLICK = "btn_click";

	protected const string TXT_STAR_LEVEL = "txt_starLevel";

	protected const string ACTIVE_NEXT_LV = "active_next_lv";

	protected const string TXT_NEXT_BASE_LV = "txt_next_base_lv";

	protected const string TXT_NEXT_LV = "txt_next_lv";

	protected const string ACTIVE_LAST_LV = "active_last_lv";

	protected const string TXT_LAST_BASE_LV = "txt_last_base_lv";

	protected const string TXT_LAST_LV = "txt_last_lv";

	protected const string ACTIVE_MAX = "active_max";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected GameObjectBinderWrapBool m_activeSingleBg;

	protected GameObjectBinderWrapBool m_activeDoubleBg;

	protected LImageBinderWrap<string> m_imgSingleBg;

	protected LImageBinderWrap<string> m_imgDoubleBg;

	protected GameObjectBinderWrapBool m_activeSingleMask;

	protected GameObjectBinderWrapBool m_activeDoubleMask;

	protected GameObjectBinderWrapBool m_goLayout;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LButtonBinderWrap<UnityAction> m_btnEnter;

	protected LButtonBinderWrap<UnityAction> m_btnLeave;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected LTextMeshProUGUIBinderWrap<string> m_txtStarLevel;

	protected GameObjectBinderWrapBool m_activeNextLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextBaseLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNextLv;

	protected GameObjectBinderWrapBool m_activeLastLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLastBaseLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLastLv;

	protected GameObjectBinderWrapBool m_activeMax;

	private const int SINGLE_LINE_NAME_LENGTH = 13;

	private const int SINGLE_LINE_NAME_LENGTH_WITH_MAX = 7;

	private const string IMG_SINGLE_BG_NORMAL = "Assets/Arts/UI/Page/Accessory/tex_accessory_bg_attribute_11.png";

	private const string IMG_DOUBLE_BG_NORMAL = "Assets/Arts/UI/Page/Accessory/tex_accessory_bg_attribute_07.png";

	private const string IMG_SINGLE_BG_SELECTED = "Assets/Arts/UI/Page/Accessory/tex_accessory_bg_attribute_09.png";

	private const string IMG_DOUBLE_BG_SELECTED = "Assets/Arts/UI/Page/Accessory/tex_accessory_bg_attribute_06.png";

	private Action m_OnClickItem;

	private bool m_isSingleLine;

	private bool m_isLock;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_activeSingleBg = new GameObjectBinderWrapBool("active_singleBg", bind);
		m_activeDoubleBg = new GameObjectBinderWrapBool("active_doubleBg", bind);
		m_imgSingleBg = new LImageBinderWrap<string>("img_singleBg", bind);
		m_imgDoubleBg = new LImageBinderWrap<string>("img_doubleBg", bind);
		m_activeSingleMask = new GameObjectBinderWrapBool("active_singleMask", bind);
		m_activeDoubleMask = new GameObjectBinderWrapBool("active_doubleMask", bind);
		m_goLayout = new GameObjectBinderWrapBool("go_layout", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_Icon", bind);
		m_btnEnter = new LButtonBinderWrap<UnityAction>("btn_enter", bind);
		m_btnLeave = new LButtonBinderWrap<UnityAction>("btn_leave", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_txtStarLevel = new LTextMeshProUGUIBinderWrap<string>("txt_starLevel", bind);
		m_activeNextLv = new GameObjectBinderWrapBool("active_next_lv", bind);
		m_txtNextBaseLv = new LTextMeshProUGUIBinderWrap<string>("txt_next_base_lv", bind);
		m_txtNextLv = new LTextMeshProUGUIBinderWrap<string>("txt_next_lv", bind);
		m_activeLastLv = new GameObjectBinderWrapBool("active_last_lv", bind);
		m_txtLastBaseLv = new LTextMeshProUGUIBinderWrap<string>("txt_last_base_lv", bind);
		m_txtLastLv = new LTextMeshProUGUIBinderWrap<string>("txt_last_lv", bind);
		m_activeMax = new GameObjectBinderWrapBool("active_max", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
		m_btnEnter.Add = OnBtnEnter;
		m_btnLeave.Add = OnBtnLeave;
	}

	public override void Destroy()
	{
		base.Destroy();
		m_btnClick.Remove = OnBtnClick;
		m_btnEnter.Remove = OnBtnEnter;
		m_btnLeave.Remove = OnBtnLeave;
	}

	private void OnBtnClick()
	{
		m_OnClickItem?.Invoke();
	}

	private void OnBtnEnter()
	{
		if (!m_isLock)
		{
			RefreshNameLineBg(selected: true);
		}
	}

	private void OnBtnLeave()
	{
		if (!m_isLock)
		{
			RefreshNameLineBg(selected: false);
		}
	}

	public void InitCell(CellAccessorySubAttParams data)
	{
		int maxSkillLv = TDSkillEntryTable.GetMaxSkillLv(data.skillEntryId);
		data.level = Math.Min(data.level, maxSkillLv);
		data.previewSkillLv = Math.Min(data.previewSkillLv, maxSkillLv);
		m_txtName.Value = data.name;
		m_imgIcon.Value = data.skillIconPath;
		m_txtLevel.Value = $"Lv.{data.level}";
		m_goLayout.Value = data.isLock;
		m_txtStarLevel.Value = data.star.ToString();
		if (data.needCompare && data.previewSkillLv > data.level)
		{
			m_activeNextLv.Value = true;
			m_activeLastLv.Value = false;
			m_txtNextBaseLv.Value = $"Lv.{data.previewSkillLv}";
			m_txtNextLv.Value = (data.previewSkillLv - data.level).ToString();
		}
		else if (data.needCompare && data.previewSkillLv < data.level)
		{
			m_activeNextLv.Value = false;
			m_activeLastLv.Value = true;
			m_txtLastBaseLv.Value = $"Lv.{data.previewSkillLv}";
			m_txtLastLv.Value = (data.level - data.previewSkillLv).ToString();
		}
		else
		{
			m_activeNextLv.Value = false;
			m_activeLastLv.Value = false;
		}
		bool flag = (data.needCompare ? (data.previewSkillLv == maxSkillLv) : (data.level == maxSkillLv));
		m_activeMax.Value = flag;
		RefreshNameLineStyle(data.name, flag, data.isLock);
		m_OnClickItem = () =>
		{
			PageSkillEntryTipsOptions pageSkillEntryTipsOptions = ClassManager.Get<PageSkillEntryTipsOptions>();
			pageSkillEntryTipsOptions.id = data.id;
			pageSkillEntryTipsOptions.skillEntryId = data.skillEntryId;
			pageSkillEntryTipsOptions.Lv = data.level;
			pageSkillEntryTipsOptions.needCompare = data.needCompare;
			pageSkillEntryTipsOptions.previewSkillLv = data.previewSkillLv;
			pageSkillEntryTipsOptions.locked = data.isLock;
			UIManager.Open("pageSkillEntryTips", pageSkillEntryTipsOptions);
		};
	}

	private void RefreshNameLineStyle(string name, bool activeMax, bool isLock)
	{
		m_isLock = isLock;
		int num = (activeMax ? 7 : 13);
		m_isSingleLine = (name ?? string.Empty).Length <= num;
		m_activeSingleBg.Value = m_isSingleLine;
		m_activeDoubleBg.Value = !m_isSingleLine;
		m_activeSingleMask.Value = m_isSingleLine & isLock;
		m_activeDoubleMask.Value = !m_isSingleLine & isLock;
		RefreshNameLineBg(selected: false);
	}

	private void RefreshNameLineBg(bool selected)
	{
		m_imgSingleBg.Value = (selected ? "Assets/Arts/UI/Page/Accessory/tex_accessory_bg_attribute_09.png" : "Assets/Arts/UI/Page/Accessory/tex_accessory_bg_attribute_11.png");
		m_imgDoubleBg.Value = (selected ? "Assets/Arts/UI/Page/Accessory/tex_accessory_bg_attribute_06.png" : "Assets/Arts/UI/Page/Accessory/tex_accessory_bg_attribute_07.png");
	}
}
