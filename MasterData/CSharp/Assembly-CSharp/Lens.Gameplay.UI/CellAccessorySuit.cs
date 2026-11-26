using Azur.Gameplay;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellAccessorySuit : UIModule
{
	protected const string COLOR_IMG_POINT = "color_imgPoint";

	protected const string ALPHA_CANVAS = "alpha_canvas";

	protected const string TXT_DESC = "txt_desc";

	protected const string COLOR_DESC = "color_desc";

	protected LImageBinderWrapColor m_colorImgPoint;

	protected CanvasGroupBinderWrapFloat m_alphaCanvas;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	protected LTextMeshProUGUIBinderWrapColor m_colorDesc;

	private static readonly Color s_activeColor = new Color(71f / 255f, 103f / 255f, 223f / 255f);

	private static readonly Color s_inactiveColor = new Color(79f / 255f, 82f / 255f, 93f / 255f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_colorImgPoint = new LImageBinderWrapColor("color_imgPoint", bind);
		m_alphaCanvas = new CanvasGroupBinderWrapFloat("alpha_canvas", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_colorDesc = new LTextMeshProUGUIBinderWrapColor("color_desc", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(string desc, float alphaCanvas = 1f, bool active = false)
	{
		m_txtDesc.Value = desc ?? string.Empty;
		m_alphaCanvas.Value = alphaCanvas;
		if ("pageAccessorySoulEssenceEquipment" != UIManager.GetTopPage(EUIGroup.Stack)?.name)
		{
			m_colorDesc.Value = s_inactiveColor;
		}
		else
		{
			m_colorDesc.Value = (active ? s_activeColor : s_inactiveColor);
		}
	}
}
