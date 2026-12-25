using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPlayDrama : ActionProcess
{
	public int m_actorId;

	public int m_dramaId;

	public bool m_isWithMove;

	public ActionProcessPlayDrama(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_PlayDrama;
	}
}
