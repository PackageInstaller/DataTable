using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPlayDrama : ActionProcess
{
	public int m_actorId;

	public int m_dramaId;

	public bool m_isWithMove;

	public ActionProcessPlayDrama(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_PlayDrama;
	}
}
