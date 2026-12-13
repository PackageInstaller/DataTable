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
		m_emptyImage.SetActiveSafely(_1: false);
		m_bgIcon.SetActiveSafely(_1: false);
		m_heroIconImage.SetActiveSafely(_1: false);
		if (m_unknownImage != null)
		{
			m_unknownImage.SetActiveSafely(_1: true);
		}
	}

	public void SetIconBlack(bool _1)
	{
		if (!m_emptyImage.activeSelf)
		{
			m_stateCtrl.SetToUIStateExtra(_1 ? "Dark" : "Hero");
		}
	}
}
