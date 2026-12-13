using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PVPLobbyBuildTeamHeroUIController : PeakArenaBuildTeamHeroUIController
{
	[AutoBind("./ForbiddenTip", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_forbiddenTipObj;

	public void UpdateForbidden(bool _1 = true)
	{
		if (!_1)
		{
			m_forbiddenTipObj.SetActiveSafely(_1: false);
		}
		else
		{
			m_forbiddenTipObj.SetActiveSafely(PVPLobbyBuildTeamUtils.IsForbiddenChar(m_charId));
		}
	}
}
