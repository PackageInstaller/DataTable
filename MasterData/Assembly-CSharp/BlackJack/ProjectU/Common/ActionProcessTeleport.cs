using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessTeleport : ActionProcess
{
	public Grid2D m_destLocation;

	public bool m_cameraFocus;

	public ActionProcessTeleport(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Teleport;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, dest:{m_destLocation}";
	}
}
