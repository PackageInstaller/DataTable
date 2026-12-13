using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessFacilitieChangeVisible : ActionProcess
{
	public bool IsVisible;

	public ActionProcessFacilitieChangeVisible(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_FacilitieChangeVisible;
	}
}
