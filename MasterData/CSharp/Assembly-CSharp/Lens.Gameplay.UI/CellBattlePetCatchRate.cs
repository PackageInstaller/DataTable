using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellBattlePetCatchRate : UIModule
{
	protected enum CatchIndex
	{
		Base = 1,
		Hp,
		Graph,
		Food,
		NestCoop,
		Link,
		Guarantee
	}

	private const string BIND_TXT_BONUS_NAME = "txt_bonusName";

	private const string BIND_TXT_BONUS_NUM = "txt_bonusNum";

	private const string BIND_IMG_BONUS_ICON = "img_bonusIcon";

	private const string BIND_COLOR_ICON = "color_icon";

	private const string BIND_COLOR_BONUS_NAME = "color_bonusName";

	private const string BIND_COLOR_BONUS_NUM = "color_bonusNum";

	private const string BIND_RECTSIZE_LINE = "rectSize_line";

	private const string BIND_ACTIVE_RECOMMAND = "active_recommand";

	private static readonly Dictionary<int, string> IconMap = new Dictionary<int, string>
	{
		[1] = "UI/Icon/PetCatch/tex_starlink_lens_icon_3xjk.png",
		[2] = "UI/Icon/PetCatch/tex_starlink_lens_icon_3xl.png",
		[6] = "UI/Icon/PetCatch/tex_starlink_lens_icon_3lv.png",
		[3] = "UI/Icon/PetCatch/tex_starlink_lens_icon_3tj.png",
		[4] = "UI/Icon/PetCatch/tex_starlink_lens_icon_3ll.png",
		[7] = "UI/Icon/PetCatch/tex_starlink_lens_icon_3bd.png",
		[5] = "UI/Icon/PetCatch/tex_starlink_lens_icon_3bs.png"
	};

	protected static readonly Dictionary<int, string> ColorMap = new Dictionary<int, string>
	{
		[1] = "#91bfff",
		[2] = "#ffffff",
		[6] = "#ffffff",
		[3] = "#ffffff",
		[4] = "#ffffff",
		[7] = "#a2c9ff",
		[5] = "#ffffff"
	};

	protected static readonly Dictionary<int, string> BonusNameColorMap = new Dictionary<int, string> { [1] = "#91bfff" };

	protected static readonly Dictionary<int, string> BonusNumColorMap = new Dictionary<int, string> { [1] = "#91bfff" };

	protected static readonly Dictionary<int, float> AlphaMap = new Dictionary<int, float>
	{
		[1] = 0.8f,
		[2] = 0.8f,
		[6] = 0.8f,
		[3] = 0.8f,
		[4] = 0.8f,
		[7] = 1f,
		[5] = 0.8f
	};

	protected static readonly Dictionary<int, string> TxtKeyMap = new Dictionary<int, string>
	{
		[1] = "ui_starlink_catch_basic_factor",
		[2] = "ui_starlink_hp_factor",
		[6] = "ui_starlink_player_level_factor",
		[3] = "ui_starlink_iconography_factor",
		[4] = "ui_starlink_dishes_factor",
		[7] = "ui_starlink_guarantee_factor",
		[5] = "ui_starlink_nestcoop_factor"
	};

	private bool m_hideByEmpty;

	public override void Created()
	{
	}

	public virtual void RefreshInfo(BattleCatchRateInfo data)
	{
		if (data == null || data.petCatchRateIndex <= 0)
		{
			m_hideByEmpty = true;
			OnRefreshEmpty();
			return;
		}
		if (m_hideByEmpty)
		{
			m_hideByEmpty = false;
			OnEmptyToShow();
		}
		int petCatchRateIndex = data.petCatchRateIndex;
		string val = (IconMap.TryGetValue(petCatchRateIndex, out var value) ? value : string.Empty);
		string htmlString = (ColorMap.TryGetValue(petCatchRateIndex, out var value2) ? value2 : "#ffffff");
		float a = (AlphaMap.TryGetValue(petCatchRateIndex, out var value3) ? value3 : 1f);
		float petCatchRateValue = data.petCatchRateValue;
		string colorKey = ((petCatchRateValue < 0f) ? "#FF6D6D" : "#FFFFFF");
		string text = PetCatchRateDisplayUtil.FormatRateText(petCatchRateValue);
		Color color = Color.white;
		if (BonusNumColorMap.TryGetValue(petCatchRateIndex, out var value4) && ColorUtility.TryParseHtmlString(value4, out color))
		{
			bind.SetString("txt_bonusNum", text);
			color.a = a;
		}
		else
		{
			bind.SetString("txt_bonusNum", GameUtil.FillColor(text, colorKey));
			color = new Color(1f, 1f, 1f, a);
		}
		bind.SetColor("color_bonusNum", color);
		bind.SetString("img_bonusIcon", val);
		if (ColorUtility.TryParseHtmlString(htmlString, out var color2))
		{
			color2.a = 0.8f;
			bind.SetColor("color_icon", color2);
		}
		OnUpdateTextInfo(data);
		OnRefreshContent(data);
	}

	protected virtual void OnUpdateTextInfo(BattleCatchRateInfo data)
	{
	}

	protected virtual void OnRefreshContent(BattleCatchRateInfo data)
	{
	}

	protected virtual void OnRefreshEmpty()
	{
	}

	protected virtual void OnEmptyToShow()
	{
	}

	protected static Color GetBonusNameColor(int index, float alpha)
	{
		Color color = Color.white;
		if (BonusNameColorMap.TryGetValue(index, out var value) && ColorUtility.TryParseHtmlString(value, out color))
		{
			color.a = alpha;
			return color;
		}
		return new Color(1f, 1f, 1f, alpha);
	}
}
