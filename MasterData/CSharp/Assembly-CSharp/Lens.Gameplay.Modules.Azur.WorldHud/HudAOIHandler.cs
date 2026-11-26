using Azur.Gameplay.GameEvent;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class HudAOIHandler
{
	private bool m_IsInAOI = true;

	private bool IsInAOI => m_IsInAOI;

	private bool CheckIsInAOI()
	{
		return true;
	}

	public void Update(float dtime)
	{
		bool flag = CheckIsInAOI();
		if (flag != m_IsInAOI)
		{
			m_IsInAOI = flag;
			AzurWorld.HUDMgr.Dispatch(EWorldHudEvent.AOIChange);
		}
	}
}
