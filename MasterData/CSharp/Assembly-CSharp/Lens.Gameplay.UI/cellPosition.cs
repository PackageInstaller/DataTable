using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class cellPosition : UIModule
{
	protected const string IMG_PROFESSION = "img_profession";

	protected const string COLOR_PROFESSION = "color_profession";

	protected LImageBinderWrap<string> m_imgProfession;

	protected LImageBinderWrapColor m_colorProfession;

	private const string HtmlColorProfessionMatch = "#90ffaa";

	private static readonly Color s_colorMatch = ParseHtmlColor("#90ffaa", new Color(0.565f, 1f, 0.667f));

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgProfession = new LImageBinderWrap<string>("img_profession", bind);
		m_colorProfession = new LImageBinderWrapColor("color_profession", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(int weaponPos, ulong heroGuid)
	{
		TDProfession data = TDBaseTable<TDProfessionTable, TDProfession, int>.GetData(weaponPos);
		if (data.icon != null && data.icon.Length != 0)
		{
			m_imgProfession.Value = data.icon[0];
		}
		if (heroGuid == 0L)
		{
			m_colorProfession.Value = Color.white;
			return;
		}
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero == null)
		{
			m_colorProfession.Value = Color.white;
		}
		else if (TDBaseTable<TDHeroTable, TDHero, int>.GetData(hero.configId).position == weaponPos)
		{
			m_colorProfession.Value = s_colorMatch;
		}
		else
		{
			m_colorProfession.Value = Color.white;
		}
	}

	private static Color ParseHtmlColor(string htmlColor, Color fallback)
	{
		if (string.IsNullOrEmpty(htmlColor))
		{
			return fallback;
		}
		if (!ColorUtility.TryParseHtmlString(htmlColor.StartsWith("#") ? htmlColor : ("#" + htmlColor), out var color))
		{
			return fallback;
		}
		return color;
	}
}
