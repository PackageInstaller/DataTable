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

	public ActionProcessFacilitieVanish(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_FacilitieVanish;
	}
}
