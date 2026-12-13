using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessClickPos : ActionProcess
{
	public Grid2D m_pos;

	public Grid2D m_originPos;

	public ActorSkillBase m_skill;

	public readonly List<BattleGridInfo4Attack> m_skillAttackableGrid = new List<BattleGridInfo4Attack>();

	public ActionProcessClickPos(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ClickPos;
	}
}
