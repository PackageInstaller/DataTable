using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class cellSkillEntryItem : UIModule
{
	protected const string TXT_LV = "TXT_Lv";

	protected const string TXT_DESC = "TXT_Desc";

	protected const string COLOR_LV = "color_lv";

	protected const string COLOR_DESC = "color_desc";

	protected const string IMG_SEL = "img_sel";

	protected const string IMG_UNSEL = "img_unsel";

	protected const string ALPHA_ROOT = "alpha_root";

	protected const string COLOR_BG_NORMAL = "color_bg_normal";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLv;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrapColor m_colorLv;

	protected LTextMeshProUGUIBinderWrapColor m_colorDesc;

	protected GameObjectBinderWrapBool m_imgSel;

	protected GameObjectBinderWrapBool m_imgUnsel;

	protected CanvasGroupBinderWrapFloat m_alphaRoot;

	protected LImageBinderWrapColor m_colorBgNormal;

	protected const string SKILL_DESC_FONT_STYLE = "skill_desc_fontStyle";

	protected LTextMeshProUGUI m_skillDescFontStyle;

	private static List<Color> NormalColorList = new List<Color>
	{
		new Color32(104, 94, 83, byte.MaxValue),
		new Color32(197, 189, 181, 153),
		new Color32(79, 82, 93, byte.MaxValue)
	};

	private static List<Color> UpperColorList = new List<Color>
	{
		new Color32(39, 174, 137, byte.MaxValue),
		new Color32(203, 238, 223, byte.MaxValue),
		new Color32(39, 174, 137, byte.MaxValue)
	};

	private static List<Color> LowerColorList = new List<Color>
	{
		new Color32(185, 88, 79, byte.MaxValue),
		new Color32(238, 209, 203, byte.MaxValue),
		new Color32(229, 87, 69, byte.MaxValue)
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_skillDescFontStyle = bind.GetComponent<LTextMeshProUGUI>("skill_desc_fontStyle");
		m_txtLv = new LTextMeshProUGUIBinderWrap<string>("TXT_Lv", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("TXT_Desc", bind);
		m_colorLv = new LTextMeshProUGUIBinderWrapColor("color_lv", bind);
		m_colorDesc = new LTextMeshProUGUIBinderWrapColor("color_desc", bind);
		m_imgSel = new GameObjectBinderWrapBool("img_sel", bind);
		m_imgUnsel = new GameObjectBinderWrapBool("img_unsel", bind);
		m_alphaRoot = new CanvasGroupBinderWrapFloat("alpha_root", bind);
		m_colorBgNormal = new LImageBinderWrapColor("color_bg_normal", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(cellSkillEntryItemParams data)
	{
		m_txtLv.Value = $"lv.{data.skillLv}";
		m_txtDesc.Value = ((data.isUpper || data.isLower) ? data.originSkillDesc : data.skillDesc);
		m_imgSel.Value = data.bSel && !data.isUpper && !data.isLower;
		m_imgUnsel.Value = !m_imgSel.Value;
		if (m_imgSel.Value)
		{
			m_skillDescFontStyle.fontStyle |= FontStyles.Bold;
		}
		else
		{
			m_skillDescFontStyle.fontStyle &= ~FontStyles.Bold;
		}
		if (data.bLock && !data.isUpper && !data.isLower)
		{
			m_alphaRoot.Value = 0.6f;
		}
		else
		{
			m_alphaRoot.Value = 1f;
		}
		RefreshCompare(data.isLower, data.isUpper);
	}

	public void RefreshCompare(bool isLower, bool isUpper)
	{
		if (isLower)
		{
			m_colorLv.Value = LowerColorList.get_Item(0);
			m_colorBgNormal.Value = LowerColorList.get_Item(1);
			m_colorDesc.Value = LowerColorList.get_Item(2);
		}
		else if (isUpper)
		{
			m_colorLv.Value = UpperColorList.get_Item(0);
			m_colorBgNormal.Value = UpperColorList.get_Item(1);
			m_colorDesc.Value = UpperColorList.get_Item(2);
		}
		else
		{
			m_colorLv.Value = NormalColorList.get_Item(0);
			m_colorBgNormal.Value = NormalColorList.get_Item(1);
			m_colorDesc.Value = NormalColorList.get_Item(2);
		}
	}
}
