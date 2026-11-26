using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPetSkillUp : UIModule
{
	protected const string BG_IMG_COLOR = "bgImgColor";

	protected const string BORDER_IMG_COLOR = "borderImgColor";

	protected const string SKILL_LV = "skillLv";

	protected const string SKILL_NEXT_LV = "skillNextLv";

	protected const string SKILL_NAME = "skillName";

	protected const string ITEM_ICON = "itemIcon";

	protected LImageBinderWrapColor m_bgImgColor;

	protected LImageBinderWrapColor m_borderImgColor;

	protected LTextMeshProUGUIBinderWrap<string> m_skillLv;

	protected LTextMeshProUGUIBinderWrap<string> m_skillNextLv;

	protected LTextMeshProUGUIBinderWrap<string> m_skillName;

	protected LImageBinderWrap<string> m_itemIcon;

	private static readonly Dictionary<int, string> SkillBorderIcon = new Dictionary<int, string>
	{
		{ 0, "#828282" },
		{ 1, "#fb7675" },
		{ 2, "#fd9c47" },
		{ 3, "#e5b933" },
		{ 4, "#5dca95" },
		{ 5, "#47cdc9" },
		{ 6, "#16d0ff" },
		{ 7, "#708bff" },
		{ 8, "#e2ca2a" },
		{ 9, "#9a76f5" }
	};

	private static readonly Color DefaultBgColor = new Color(1f, 1f, 1f, 0.84f);

	private static int PetSpecialSkill => TDGameTable.GetData("PET_SIGNATURESKILLLIST").intVal;

	public override void BindComponent()
	{
		base.BindComponent();
		m_bgImgColor = new LImageBinderWrapColor("bgImgColor", bind);
		m_borderImgColor = new LImageBinderWrapColor("borderImgColor", bind);
		m_skillLv = new LTextMeshProUGUIBinderWrap<string>("skillLv", bind);
		m_skillNextLv = new LTextMeshProUGUIBinderWrap<string>("skillNextLv", bind);
		m_skillName = new LTextMeshProUGUIBinderWrap<string>("skillName", bind);
		m_itemIcon = new LImageBinderWrap<string>("itemIcon", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(CellPetSkillUpParams data)
	{
		if (data != null)
		{
			m_skillLv.Value = data.skillLv ?? string.Empty;
			m_skillNextLv.Value = data.skillNextLv ?? string.Empty;
			m_skillName.Value = data.skillName ?? string.Empty;
			m_itemIcon.Value = data.itemIcon ?? string.Empty;
			RefreshColors(data);
		}
	}

	private void RefreshColors(CellPetSkillUpParams data)
	{
		Color borderColor = GetBorderColor(data.skillElement);
		m_borderImgColor.Value = borderColor;
		if (data.index == PetSpecialSkill)
		{
			Color value = borderColor;
			value.a = 0.7f;
			m_bgImgColor.Value = value;
		}
		else
		{
			m_bgImgColor.Value = DefaultBgColor;
		}
	}

	private static Color GetBorderColor(List<int> skillElement)
	{
		int key = ((skillElement != null && skillElement.Count > 0) ? skillElement.get_Item(0) : 0);
		if (!SkillBorderIcon.TryGetValue(key, out var value))
		{
			value = SkillBorderIcon.get_Item(0);
		}
		return LuaUtility.ParseHtmlStringColor(value);
	}
}
