using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class moduleAbbysBuffEditParams : UIOptions
{
	public int m_abbysLevel;

	public int m_abbysTeam;

	public Action m_closeAction;

	public override void OnReset()
	{
		base.OnReset();
		m_abbysLevel = 0;
		m_abbysTeam = -1;
		m_closeAction = null;
	}
}
