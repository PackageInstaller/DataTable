using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessFacilitieVanish : ActionProcess
{
	public enum VanishType
	{
		Retreat,
		Visible
	}

	public VanishType m_vanishType;

	public ActionProcessFacilitieVanish(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_FacilitieVanish;
	}
}
