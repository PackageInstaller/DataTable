using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class ActionProcessTriggerBuffCastSkill : ActionProcessCastSkill, IActionProcessPretend
{
	private ActionProcessBufTriggerAnnounce m_process;

	public ActionProcess real => m_process;

	public int buffId => m_process.m_triggerBufId;

	public ActionProcessTriggerBuffCastSkill(ActionProcessBufTriggerAnnounce _1)
		: base(_1.m_id)
	{
		m_skillId = 8051;
		m_process = _1;
		m_owner = _1.m_owner;
	}
}
