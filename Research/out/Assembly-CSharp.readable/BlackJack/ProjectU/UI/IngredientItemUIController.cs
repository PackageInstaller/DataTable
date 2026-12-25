using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class IngredientItemUIController : UIControllerBase
{
	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	public void SetBg(string p1)
	{
		m_bg.sprite = AssetUtility.GetSprite(p1);
	}

	public void SetState(bool p1)
	{
		m_state.SetToUIStateExtra(p1 ? "Selected" : "Normal");
	}
}
