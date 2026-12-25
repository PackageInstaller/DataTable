using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleDefendHeroIconUIController : SimpleHeroIconUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./UnknownImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unknownImage;

	public void UpdateUnknownIcon()
	{
		m_emptyImage.SetActiveSafely(p2: false);
		m_bgIcon.SetActiveSafely(p2: false);
		m_heroIconImage.SetActiveSafely(p2: false);
		if (m_unknownImage != null)
		{
			m_unknownImage.SetActiveSafely(p2: true);
		}
	}

	public void SetIconBlack(bool p1)
	{
		if (!m_emptyImage.activeSelf)
		{
			m_stateCtrl.SetToUIStateExtra(p1 ? "Dark" : "Hero");
		}
	}
}
