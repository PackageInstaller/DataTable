using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessShowExtraHpBarEfx : ActionProcess
{
	public bool m_isShow;

	public ActionProcessShowExtraHpBarEfx(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ShowExtraHpBarEfx;
	}
}
