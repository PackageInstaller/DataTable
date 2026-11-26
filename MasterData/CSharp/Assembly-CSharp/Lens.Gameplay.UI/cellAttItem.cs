using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class cellAttItem : UIModule
{
	protected const string TXT_DESC = "txt_desc";

	protected const string ALPHA_CANVAS = "alpha_canvas";

	protected const string TXT_NUMBER = "txt_number";

	protected const string ACTIVE_BG = "active_bg";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string ACTIVE_NUMBER = "active_number";

	protected const string ACTIVE_ELEM = "active_elem";

	protected const string MODULE_ELEM = "module_elem";

	protected const string ACTIVE_IMG_UP = "active_img_up";

	protected const string ACTIVE_IMG_DOWN = "active_img_down";

	protected const string TXT_UP = "txt_up";

	protected const string TXT_DOWN = "txt_down";

	protected const string ON_CLICK = "on_click";

	protected const string IMG_SKILL_ICON = "img_skillIcon";

	protected const string TXT_EXTRA_NUMBER = "txt_extraNumber";

	protected const string ACTIVE_EXTRA_NUMBER = "active_extraNumber";

	protected const string ACTIVE_ICON = "active_icon";

	protected const string ACTIVE_DETAIL = "active_detail";

	protected const string ON_CLICK_DETAIL = "on_click_detail";

	private const string PAGE_HEROPROPERTY = "pageHeroProperty";

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected CanvasGroupBinderWrapFloat m_alphaCanvas;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNumber;

	protected GameObjectBinderWrapBool m_activeBg;

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeNumber;

	protected GameObjectBinderWrapBool m_activeElem;

	protected UIBindingBinderWrap<CellHeroElement> m_moduleElem;

	protected GameObjectBinderWrapBool m_activeImgUp;

	protected GameObjectBinderWrapBool m_activeImgDown;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDown;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LImageBinderWrap<string> m_imgSkillIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtExtraNumber;

	protected GameObjectBinderWrapBool m_activeExtraNumber;

	protected GameObjectBinderWrapBool m_activeIcon;

	protected GameObjectBinderWrapBool m_activeDetail;

	protected LButtonBinderWrap<UnityAction> m_onClickDetail;

	protected const string BTN_DETAIL_RECT = "btnDetailRect";

	protected RectTransform m_btnDetailRect;

	private CellAttItemParams m_data;

	private Action<int, RectTransform> m_onClickDetailCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnDetailRect = bind.GetComponent<RectTransform>("btnDetailRect");
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_alphaCanvas = new CanvasGroupBinderWrapFloat("alpha_canvas", bind);
		m_txtNumber = new LTextMeshProUGUIBinderWrap<string>("txt_number", bind);
		m_activeBg = new GameObjectBinderWrapBool("active_bg", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeNumber = new GameObjectBinderWrapBool("active_number", bind);
		m_activeElem = new GameObjectBinderWrapBool("active_elem", bind);
		m_moduleElem = new UIBindingBinderWrap<CellHeroElement>("module_elem", bind, this);
		m_activeImgUp = new GameObjectBinderWrapBool("active_img_up", bind);
		m_activeImgDown = new GameObjectBinderWrapBool("active_img_down", bind);
		m_txtUp = new LTextMeshProUGUIBinderWrap<string>("txt_up", bind);
		m_txtDown = new LTextMeshProUGUIBinderWrap<string>("txt_down", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_imgSkillIcon = new LImageBinderWrap<string>("img_skillIcon", bind);
		m_txtExtraNumber = new LTextMeshProUGUIBinderWrap<string>("txt_extraNumber", bind);
		m_activeExtraNumber = new GameObjectBinderWrapBool("active_extraNumber", bind);
		m_activeIcon = new GameObjectBinderWrapBool("active_icon", bind);
		m_activeDetail = new GameObjectBinderWrapBool("active_detail", bind);
		m_onClickDetail = new LButtonBinderWrap<UnityAction>("on_click_detail", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleElem.Dispose();
	}

	public override void Created()
	{
		m_onClick.Add = OnClickItem;
		m_onClickDetail.Add = OnClickDetail;
	}

	public void Refresh(CellAttItemParams d, int index, Action<int, RectTransform> onClickDetail = null)
	{
		m_data = d;
		m_onClickDetailCallback = onClickDetail;
		m_txtDesc.Value = d.name;
		m_txtNumber.Value = d.baseNumber;
		if (d.extraNumber != "")
		{
			m_activeExtraNumber.Value = true;
			m_txtExtraNumber.Value = d.extraNumber;
		}
		else
		{
			m_activeExtraNumber.Value = false;
		}
		m_activeNumber.Value = d.showNumber;
		m_activeBg.Value = d.showBg;
		m_activeLock.Value = d.locked;
		m_alphaCanvas.Value = d.alphaCanvas;
		if (d.id >= 51 && d.id <= 60)
		{
			m_activeElem.Value = true;
			m_activeIcon.Value = false;
			TDElementType data = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(d.elemType, showErrorTips: false);
			m_moduleElem.Value.SetData(data);
		}
		else
		{
			m_activeElem.Value = false;
			m_activeIcon.Value = true;
			if (d.bSkill)
			{
				m_imgSkillIcon.Value = TDBaseTable<TDSkillEntryTable, TDSkillEntry, int>.GetData(d.id).icon[0];
			}
			else
			{
				m_imgSkillIcon.Value = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(d.id).icon[0];
			}
		}
		if (d.needCompare)
		{
			int num = d.previewSkillLv - d.skillLv;
			m_activeImgUp.Value = num > 0;
			m_activeImgDown.Value = num < 0;
			m_txtUp.Value = num.ToString();
			m_txtDown.Value = (-num).ToString();
		}
		else
		{
			m_activeImgUp.Value = false;
			m_activeImgDown.Value = false;
		}
		if (index % 2 == 0)
		{
			m_activeBg.Value = false;
		}
		else
		{
			m_activeBg.Value = true;
		}
		m_activeDetail.Value = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(d.id).infoDesc > 0;
		UpdateNavigationManagement();
	}

	public void OnClickItem()
	{
		if (m_data.bSkill)
		{
			PageSkillEntryTipsOptions pageSkillEntryTipsOptions = ClassManager.Get<PageSkillEntryTipsOptions>();
			pageSkillEntryTipsOptions.id = m_data.id;
			pageSkillEntryTipsOptions.skillEntryId = m_data.skillEntryId;
			pageSkillEntryTipsOptions.Lv = m_data.skillLv;
			pageSkillEntryTipsOptions.needCompare = m_data.needCompare;
			pageSkillEntryTipsOptions.previewSkillLv = m_data.previewSkillLv;
			pageSkillEntryTipsOptions.locked = m_data.locked;
			UIManager.Open("pageSkillEntryTips", pageSkillEntryTipsOptions);
		}
	}

	private void UpdateNavigationManagement()
	{
		if (GetParentPageName() == "pageHeroProperty" && m_onClick.bindData.obj is LButton lButton)
		{
			lButton.SetShouldBeManaged(shouldBeNavigated: false);
		}
	}

	public void OnClickDetail()
	{
		int infoDesc = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(m_data.id).infoDesc;
		if (infoDesc > 0)
		{
			m_onClickDetailCallback?.Invoke(infoDesc, m_btnDetailRect);
		}
	}
}
