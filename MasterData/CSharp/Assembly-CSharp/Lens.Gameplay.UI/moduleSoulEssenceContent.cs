using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class moduleSoulEssenceContent : UIModule
{
	public class moduleSoulEssenceContentOptions : UIOptions
	{
		public string icon;

		public int star;

		public override void OnReset()
		{
			base.OnReset();
			icon = "";
			star = 0;
		}
	}

	private const string IMG_SOULESSENCE_ICON = "img_soulessenceIcon";

	private const string ICON_COLR = "iconColr";

	private LImageBinderWrap<string> m_imgSoulessenceIcon;

	private LImageBinderWrapColor m_iconColr;

	private LList m_soulEssenceStarList;

	private TableComponent<CellSoulEssenceStar> m_soulEssenceStarComp;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgSoulessenceIcon = new LImageBinderWrap<string>("img_soulessenceIcon", bind);
		m_iconColr = new LImageBinderWrapColor("iconColr", bind);
	}

	public override void Created()
	{
	}

	public void refreshView(moduleSoulEssenceContentOptions data)
	{
		m_imgSoulessenceIcon.Value = "";
		m_imgSoulessenceIcon.Value = data.icon ?? "";
	}

	public void SetIconColor(Color color)
	{
		m_iconColr.Value = color;
	}
}
