using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SeasoningItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_icon;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_state.SetToUIStateExtra("Empty");
	}

	public void UpdateSeasoning(ConfigDataCookingSeasoningInfo p1, bool p2)
	{
		m_state.SetToUIStateExtra(p2 ? "Selected" : "Error");
		m_icon.sprite = AssetUtility.GetSprite(p1.SeasoningImagePath);
	}

	public void UpdateSilhouetteSeasoning(ConfigDataCookingSeasoningInfo p1)
	{
		m_state.SetToUIStateExtra("Normal");
		m_icon.sprite = AssetUtility.GetSprite(p1.SilhouetteImagePath);
	}
}
