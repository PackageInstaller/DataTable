using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellAccessoryProfession : UIModule
{
	protected const string TXT_TITLE = "txt_title";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_COLOR_TITLE = "txt_color_title";

	protected const string ACTIVE_SELF = "active_self";

	protected const string COLOR_ICON = "color_icon";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrapColor m_txtColorTitle;

	protected GameObjectBinderWrapBool m_activeSelf;

	protected LImageBinderWrapColor m_iconColor;

	private const string HtmlColorProfessionMatch = "#90ffaa";

	private int m_professionId;

	private Color NormalColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private Color MatchColor = ParseHtmlColor("#90ffaa", new Color(0.565f, 1f, 0.667f));

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtColorTitle = new LTextMeshProUGUIBinderWrapColor("txt_color_title", bind);
		m_activeSelf = new GameObjectBinderWrapBool("active_self", bind);
		m_iconColor = new LImageBinderWrapColor("color_icon", bind);
	}

	public override void Created()
	{
	}

	public void SetData(int professionId, bool isMatch = false)
	{
		TDProfession data = TDBaseTable<TDProfessionTable, TDProfession, int>.GetData(professionId);
		m_activeSelf.Value = data != null;
		if (!(data == null))
		{
			m_professionId = professionId;
			m_txtTitle.Value = data.name.ToString();
			m_imgIcon.Value = data.icon[0];
			m_txtColorTitle.Value = (isMatch ? MatchColor : NormalColor);
			m_iconColor.Value = (isMatch ? MatchColor : NormalColor);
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
