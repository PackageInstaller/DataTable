using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class PriceUpDownCommonUI : UIModule
{
	private const string PERCENT = "percent";

	private const string ACTIVE_UP_IMG = "activeUpImg";

	private const string ACTIVE_DOWN_IMG = "activeDownImg";

	private const string ACTIVE_SHOW = "activeShow";

	private const string COLOR_PERCENT = "colorPercent";

	private LTextMeshProUGUIBinderWrap<string> m_percent;

	private GameObjectBinderWrapBool m_activeUpImg;

	private GameObjectBinderWrapBool m_activeDownImg;

	private GameObjectBinderWrapBool m_activeShow;

	private LTextMeshProUGUIBinderWrapColor m_colorPercent;

	private const string RedBGPath = "Assets/Arts/UI/Page/Common/tex_common_bar_red_s.png";

	private const string GreenBGPath = "Assets/Arts/UI/Page/Common/tex_common_bar_green_s_1.png";

	private const string GrayBGPath = "Assets/Arts/UI/Page/PetBox/tex_pet_frame_dqbg_s.png";

	public override void BindComponent()
	{
		base.BindComponent();
		m_percent = new LTextMeshProUGUIBinderWrap<string>("percent", bind);
		m_activeUpImg = new GameObjectBinderWrapBool("activeUpImg", bind);
		m_activeDownImg = new GameObjectBinderWrapBool("activeDownImg", bind);
		m_activeShow = new GameObjectBinderWrapBool("activeShow", bind);
		m_colorPercent = new LTextMeshProUGUIBinderWrapColor("colorPercent", bind);
	}

	public override void Created()
	{
	}

	public void Refresh(int percent)
	{
		bool flag = percent != 0;
		m_activeShow.Value = flag;
		if (flag)
		{
			m_percent.Value = $"{Mathf.Abs(percent)}%";
			Color color;
			if (percent > 0)
			{
				m_activeUpImg.Value = true;
				m_activeDownImg.Value = false;
				m_colorPercent.Value = (ColorUtility.TryParseHtmlString("#5E974D", out color) ? color : Color.white);
			}
			else
			{
				m_activeUpImg.Value = false;
				m_activeDownImg.Value = true;
				m_colorPercent.Value = (ColorUtility.TryParseHtmlString("#E0754F", out color) ? color : Color.white);
			}
		}
	}
}
