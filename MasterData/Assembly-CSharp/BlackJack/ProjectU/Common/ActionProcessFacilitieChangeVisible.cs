using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessFacilitieChangeVisible : ActionProcess
{
	public bool IsVisible;

	public ActionProcessFacilitieChangeVisible(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_FacilitieChangeVisible;
	}
}
