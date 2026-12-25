using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessJump : ActionProcess
{
	public Grid2D m_destLocation;

	public bool m_cameraFocus;

	public ActionProcessJump(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_Jump;
	}
}
