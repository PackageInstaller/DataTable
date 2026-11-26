using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class moduleCommonContent : UIModule
{
	private const string IMG_ICON_FILTER = "img_iconFilter";

	private const string IMG_ICON = "img_Icon";

	private LImageBinderWrap<string> m_imgIconFilter;

	private LImageBinderWrap<string> m_imgIcon;

	private LImage m_imgIconRaw;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIconFilter = new LImageBinderWrap<string>("img_iconFilter", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_Icon", bind);
		m_imgIconRaw = bind.GetComponent<LImage>("img_Icon");
	}

	public override void Created()
	{
	}

	public void refreshView(string icon, string iconFilter)
	{
		m_imgIcon.Value = "";
		m_imgIconFilter.Value = "";
		m_imgIcon.Value = icon;
		m_imgIconFilter.Value = iconFilter;
	}

	public void SetIconColor(Color color)
	{
		if (m_imgIconRaw != null)
		{
			m_imgIconRaw.color = color;
		}
	}
}
