using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessJump : ActionProcess
{
	public Grid2D m_destLocation;

	public bool m_cameraFocus;

	public ActionProcessJump(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Jump;
	}
}
