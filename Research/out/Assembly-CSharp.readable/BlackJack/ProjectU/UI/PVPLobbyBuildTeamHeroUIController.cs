using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyBuildTeamHeroUIController : PeakArenaBuildTeamHeroUIController
{
	[AutoBind("./ForbiddenTip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_forbiddenTipObj;

	public void UpdateForbidden(bool p1 = true)
	{
		if (!p1)
		{
			m_forbiddenTipObj.SetActiveSafely(p2: false);
		}
		else
		{
			m_forbiddenTipObj.SetActiveSafely(PVPLobbyBuildTeamUtils.IsForbiddenChar(m_charId));
		}
	}
}
