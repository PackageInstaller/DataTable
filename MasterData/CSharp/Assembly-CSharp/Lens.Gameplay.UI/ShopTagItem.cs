using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ShopTagItem : UIModule
{
	protected const string TXT_TITLE = "txt_title";

	protected const string IMG_TAG = "img_tag";

	protected const string ACTIVE_NORMAL = "active_normal";

	protected const string ACTIVE_SPECIAL = "active_special";

	protected const string COLOR_NORMAL_TAG_BG = "color_normalTagBg";

	protected const string IMG_SPECIAL_TAG = "img_specialTag";

	protected const string TXT_SPECIAL_TITLE = "txt_specialTitle";

	protected const string TXT_SPECIAL_TITLE_YE = "txt_specialTitleYe";

	protected const string ACTIVE_RED = "active_red";

	protected const string ACTIVE_YELLOW = "active_yellow";

	protected const string ACTIVE_SPECIAL_TITLE_SEC = "active_specialTitleSec";

	protected const string TXT_SPECIAL_TITLE_SEC = "txt_specialTitleSec";

	protected const string ACTIVE_SPECIAL_TITLE_YE_SEC = "active_specialTitleYeSec";

	protected const string TXT_SPECIAL_TITLE_YE_SEC = "txt_specialTitleYeSec";

	protected const string ACTIVE_IMG_TAG = "active_img_tag";

	protected const string ACTIVE_RECOMMEND = "active_recommend";

	protected const string ACTIVE_SP_TAG = "active_sp_tag";

	protected const string ACTIVE_SP_UE = "active_spUE";

	protected const string ACTIVE_DISCOUNT = "active_discount";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LImageBinderWrap<string> m_imgTag;

	protected GameObjectBinderWrapBool m_activeNormal;

	protected GameObjectBinderWrapBool m_activeSpecial;

	protected LImageBinderWrapColor m_colorNormalTagBg;

	protected LImageBinderWrap<string> m_imgSpecialTag;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpecialTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpecialTitleYe;

	protected GameObjectBinderWrapBool m_activeRed;

	protected GameObjectBinderWrapBool m_activeYellow;

	protected GameObjectBinderWrapBool m_activeSpecialTitleSec;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpecialTitleSec;

	protected GameObjectBinderWrapBool m_activeSpecialTitleYeSec;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSpecialTitleYeSec;

	protected LImageBinderWrapBool m_activeImgTag;

	protected GameObjectBinderWrapBool m_activeRecommend;

	protected LImageBinderWrapBool m_activeSpTag;

	protected GameObjectBinderWrapBool m_activeSpUe;

	protected GameObjectBinderWrapBool m_activeDiscount;

	protected const string CTRL_NORMAL_TAG_TYPE = "ctrl_normalTagType";

	protected const string CTRL_NORMAL_TAG = "ctrl_normalTag";

	protected const string CTRL_SP_TAG = "ctrl_spTag";

	protected LUIStateController m_ctrlNormalTagType;

	protected LStatusCtrl m_ctrlNormalTag;

	protected LStatusCtrl m_ctrlSpTag;

	public override void BindComponent()
	{
		base.BindComponent();
		m_ctrlNormalTagType = bind.GetComponent<LUIStateController>("ctrl_normalTagType");
		m_ctrlNormalTag = bind.GetComponent<LStatusCtrl>("ctrl_normalTag");
		m_ctrlSpTag = bind.GetComponent<LStatusCtrl>("ctrl_spTag");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_imgTag = new LImageBinderWrap<string>("img_tag", bind);
		m_activeNormal = new GameObjectBinderWrapBool("active_normal", bind);
		m_activeSpecial = new GameObjectBinderWrapBool("active_special", bind);
		m_colorNormalTagBg = new LImageBinderWrapColor("color_normalTagBg", bind);
		m_imgSpecialTag = new LImageBinderWrap<string>("img_specialTag", bind);
		m_txtSpecialTitle = new LTextMeshProUGUIBinderWrap<string>("txt_specialTitle", bind);
		m_txtSpecialTitleYe = new LTextMeshProUGUIBinderWrap<string>("txt_specialTitleYe", bind);
		m_activeRed = new GameObjectBinderWrapBool("active_red", bind);
		m_activeYellow = new GameObjectBinderWrapBool("active_yellow", bind);
		m_activeSpecialTitleSec = new GameObjectBinderWrapBool("active_specialTitleSec", bind);
		m_txtSpecialTitleSec = new LTextMeshProUGUIBinderWrap<string>("txt_specialTitleSec", bind);
		m_activeSpecialTitleYeSec = new GameObjectBinderWrapBool("active_specialTitleYeSec", bind);
		m_txtSpecialTitleYeSec = new LTextMeshProUGUIBinderWrap<string>("txt_specialTitleYeSec", bind);
		m_activeImgTag = new LImageBinderWrapBool("active_img_tag", bind);
		m_activeRecommend = new GameObjectBinderWrapBool("active_recommend", bind);
		m_activeSpTag = new LImageBinderWrapBool("active_sp_tag", bind);
		m_activeSpUe = new GameObjectBinderWrapBool("active_spUE", bind);
		m_activeDiscount = new GameObjectBinderWrapBool("active_discount", bind);
	}

	public override void Created()
	{
		m_activeNormal.Value = false;
		m_activeSpecial.Value = false;
		if (m_ctrlNormalTag != null)
		{
			m_ctrlNormalTag.Bind(bind);
		}
		if (m_ctrlSpTag != null)
		{
			m_ctrlSpTag.Bind(bind);
		}
		if (m_ctrlNormalTagType != null)
		{
			m_ctrlNormalTagType.Bind(bind);
		}
	}

	public void SetTagType(string tagType, string value = null, string timeLimit = null)
	{
		int num = tagType.ToInt();
		if (!string.IsNullOrEmpty(TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetData(num, showErrorTips: false).boardColor))
		{
			SetTypeNormal(num, value, timeLimit);
		}
		else
		{
			SetTypeSpecial(num, value);
		}
	}

	public void SetTagTxt(LangString text)
	{
		LTextMeshProUGUI lTextMeshProUGUI = bind.Get<LTextMeshProUGUI>("txt_title");
		if (lTextMeshProUGUI != null)
		{
			lTextMeshProUGUI.SetLangString(text);
		}
	}

	public void SetDiamondGiftTag(int type)
	{
		m_activeSpecial.Value = true;
		TDMallShopGoodsSuperscript tDMallShopGoodsSuperscript = default;
		if (type == 0)
		{
			tDMallShopGoodsSuperscript = TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetData(104, showErrorTips: false);
			m_txtSpecialTitle.Value = TDWordsTable.GetValue("ui_pageShop_recharge2");
			m_txtSpecialTitleYe.Value = TDWordsTable.GetValue("ui_pageShop_recharge2");
			m_txtSpecialTitleSec.Value = string.Empty;
			m_txtSpecialTitleYeSec.Value = string.Empty;
		}
		else
		{
			tDMallShopGoodsSuperscript = TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetData(103, showErrorTips: false);
			m_txtSpecialTitle.Value = TDWordsTable.GetValue("ui_pageShop_recharge3");
			m_txtSpecialTitleYe.Value = TDWordsTable.GetValue("ui_pageShop_recharge3");
			m_txtSpecialTitleSec.Value = string.Empty;
			m_txtSpecialTitleYeSec.Value = string.Empty;
		}
		m_imgSpecialTag.Value = tDMallShopGoodsSuperscript.boardPic[0];
		m_activeRed.Value = tDMallShopGoodsSuperscript.fontMaterial == 1;
		m_activeYellow.Value = tDMallShopGoodsSuperscript.fontMaterial == 2;
		m_ctrlNormalTag.ChangeStatus(0);
		m_ctrlSpTag.ChangeStatus(tDMallShopGoodsSuperscript.animationSwitch);
	}

	public void SetTypeNormal(int type = 1, string value = null, string timeLimit = null)
	{
		m_activeNormal.Value = false;
		m_activeNormal.Value = true;
		TDMallShopGoodsSuperscript data = TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetData(type, showErrorTips: false);
		string text = data.desc.value;
		if (!string.IsNullOrEmpty(value))
		{
			text = string.Format(data.desc.value, value);
		}
		if (!string.IsNullOrEmpty(timeLimit))
		{
			text = "<size=27>" + text + "</size><size=20>%(" + timeLimit + ")</size>";
		}
		else if (type == 102)
		{
			text += "%";
		}
		m_txtTitle.Value = text;
		m_imgTag.Value = data.boardPic[0];
		ColorUtility.TryParseHtmlString(data.boardColor, out var color);
		m_colorNormalTagBg.Value = color;
		m_ctrlNormalTag.ChangeStatus(data.animationSwitch);
		m_ctrlSpTag.ChangeStatus(0);
		m_ctrlNormalTagType.ChangeStatus(data.animationSwitch - 1);
	}

	public void SetTypeSpecial(int type = 1, string value = null)
	{
		m_activeSpecial.Value = true;
		TDMallShopGoodsSuperscript data = TDBaseTable<TDMallShopGoodsSuperscriptTable, TDMallShopGoodsSuperscript, int>.GetData(type, showErrorTips: false);
		bind.SetLangString("txt_specialTitle", data.desc, value);
		bind.SetLangString("txt_specialTitleYe", data.desc, value);
		m_imgSpecialTag.Value = data.boardPic[0];
		m_activeRed.Value = data.fontMaterial == 1;
		m_activeYellow.Value = data.fontMaterial == 2;
		if (data.seconddesc != null)
		{
			m_activeSpecialTitleSec.Value = data.fontMaterial == 1;
			m_activeSpecialTitleYeSec.Value = data.fontMaterial == 2;
			bind.SetLangString("txt_specialTitleSec", data.seconddesc, value);
			bind.SetLangString("txt_specialTitleYeSec", data.seconddesc, value);
		}
		m_ctrlSpTag.ChangeStatus(data.animationSwitch);
		m_ctrlNormalTag.ChangeStatus(0);
		m_ctrlNormalTagType.ChangeStatus(data.animationSwitch - 1);
	}
}
